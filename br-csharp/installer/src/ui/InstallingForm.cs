using System.IO.Compression;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;
using bedrockRInstall.util;
using Eto.Drawing;
using Eto.Forms;
using Gdk;
using System.Xml;
using bedrockRInstall.exceptions;
using bedrockRInstall.util.records;
using Application = Eto.Forms.Application;
using Color = Eto.Drawing.Color;
using HorizontalAlignment = Eto.Forms.HorizontalAlignment;
using Label = Eto.Forms.Label;
using MessageBox = Eto.Forms.MessageBox;
using MessageBoxButtons = Eto.Forms.MessageBoxButtons;
using MessageBoxDefaultButton = Eto.Forms.MessageBoxDefaultButton;
using Orientation = Eto.Forms.Orientation;
using ProgressBar = Eto.Forms.ProgressBar;

namespace bedrockRInstall.ui;

public class InstallingForm : Dialog
{
    public readonly TextArea LogTextArea;
    public static void Install(JsonVersionInfo verInfo)
    {
        if (verInfo.InstallerVersion > FileUtils.installerVer)
        {
            MessageBox.Show($"Bundle data invalid. This version of the installer doesn't support the bundle data. (this installer is version {FileUtils.installerVer}, bundle is {verInfo.InstallerVersion}",
                MessageBoxButtons.OK, MessageBoxType.Error, MessageBoxDefaultButton.OK);
        }

        new InstallingForm(verInfo, Directory.CreateTempSubdirectory("brinstall")).ShowModal();
    }

    public readonly JsonVersionInfo Installing;
    protected volatile Label stepText = new()
    {
        Text = "Starting install...",
        Style = "bedrockR",
    };

    protected volatile ProgressBar progress = new()
    {
        Indeterminate = true,
        Width = 400,
        Style = "bedrockR",
        BackgroundColor = Color.FromRgb(0x4a4a4a)
    };

    public InstallingForm(JsonVersionInfo installing, DirectoryInfo tempDir)
    {
        Installing = installing;
        Title = "Installing " + Installing.Version + "...";
        Resizable = false;
        ClientSize = new Eto.Drawing.Size(400, 300);
        BackgroundColor = Installer.Bg;

        StackLayout lay = new()
        {
            Orientation = Orientation.Vertical,
            HorizontalContentAlignment = HorizontalAlignment.Center,
            Spacing = 10
        };

        var logoImg = new ImageView
        {
            Image = new Eto.Drawing.Bitmap(FileUtils.GetFile("ui.BrandingFullWShadow.png")).WithSize(500, 130),
            Width = 300,
            Style = "bedrockR",
        };



        LogTextArea = new TextArea()
        {
            Enabled = false,
            Width = 390,
            Height = 145,
            Text = "test\ntest",
            TextColor = Colors.White,
            BackgroundColor = Color.FromRgb(0x4a4a4a)
        };

        lay.Items.Add(logoImg);
        lay.Items.Add(stepText);
        lay.Items.Add(progress);
        lay.Items.Add(LogTextArea);

        Content = lay;

        Thread worker = new Thread(Install);
        worker.Start();
        Installer.Center(this);
    }

    public void Step(string text, string simplerText = "")
    {
        Application.Instance.Invoke(() =>
        {
            if (simplerText == "") simplerText = text;
            else if (simplerText == "<") stepText.Text = simplerText;
            else stepText.Text = simplerText;
            LogTextArea.Text += "\n>";
            LogTextArea.Text += text;
            LogTextArea.ScrollToEnd();
            Console.WriteLine(text);
        });
    }

    public void Install()
    {
        Step("Extracting bundle info...", "<");
        var bundleInfo = FileUtils.GetBundledVersionInfo();
        Step($"""
            Bundle info:
             │    bedrockR Version: {bundleInfo.Version}
             │        ├─ Numeric: {bundleInfo.NumericVersion}
             │        └─ Sematic Version: {bundleInfo.SemVersion}
             ├──  Java Level: {bundleInfo.JdkLevel}
             └──  Installer Format: {bundleInfo.InstallerVersion} (current: {FileUtils.installerVer})
            """.Trim());
        var installFolder = Directory.CreateDirectory(@"C:\Program Files\bedrockR");
        var jdkDir = installFolder.CreateSubdirectory("jdk");
        var jarDir = installFolder.CreateSubdirectory("bin");
        var otherDir = installFolder.CreateSubdirectory("etc");
        var tempDir = installFolder.CreateSubdirectory("temp");
        var installInfo = File.Create($@"{installFolder.FullName}\.installinfo");
        Step("Created install folders");
        var installInfoRec =
            new InstallInfo(DateTime.Now, InstallInfoStatus.InProgress, FileUtils.installerVer, bundleInfo);
        installInfo.Write(Encoding.UTF8.GetBytes(FileUtils.Json(installInfoRec, JsonContext.Default.InstallInfo)));
        Step("Created install info.", "<");

        try
        {
            FileUtils.CopyOut("bootstrap.bootstrap.exe", $@"{installFolder.FullName}\bedrockR.exe");
        }
        catch (NoResource e)
        {
            MessageBox.Show("Couldn't find bootstrap.exe inside bundled resources. Did you publish it?");
            Console.WriteLine(e);
            return;
        }
        
        Step("Extracting JDK...", "<");
        ZipFile.ExtractToDirectoryAsync(FileUtils.GetFile("bundle.jdk.zip"), jdkDir.FullName);
        Step("Extracted JDK.");

    }
}