using System.Diagnostics;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using bedrockRInstall.exceptions;
using bedrockRInstall.util;
using bedrockRInstall.util.records;
using Eto.Drawing;
using Eto.Forms;
using Microsoft.Win32;
using WindowsShortcutFactory;
using Application = Eto.Forms.Application;
using Color = Eto.Drawing.Color;
using DateTime = System.DateTime;
using DialogResult = Eto.Forms.DialogResult;
using FileUtils = bedrockRInstall.util.FileUtils;
using HorizontalAlignment = Eto.Forms.HorizontalAlignment;
using Label = Eto.Forms.Label;
using MessageBox = Eto.Forms.MessageBox;
using MessageBoxButtons = Eto.Forms.MessageBoxButtons;
using MessageBoxDefaultButton = Eto.Forms.MessageBoxDefaultButton;
using Orientation = Eto.Forms.Orientation;
using Process = System.Diagnostics.Process;
using ProgressBar = Eto.Forms.ProgressBar;
using Thread = System.Threading.Thread;

namespace bedrockRInstall.ui;

public class InstallingForm : Dialog
{
    public readonly JsonVersionInfo Installing;
    public readonly TextArea LogTextArea;

    protected volatile ProgressBar progress = new()
    {
        Indeterminate = true,
        Width = 400,
        Style = "bedrockR",
        BackgroundColor = Color.FromRgb(0x4a4a4a)
    };

    protected volatile Label stepText = new()
    {
        Text = "Starting install...",
        Style = "bedrockR"
    };

    public InstallingForm(JsonVersionInfo installing, DirectoryInfo tempDir)
    {
        Installing = installing;
        Title = "Installing " + Installing.Version + "...";
        Resizable = false;
        ClientSize = new Size(400, 300);
        BackgroundColor = Installer.Bg;

        StackLayout lay = new()
        {
            Orientation = Orientation.Vertical,
            HorizontalContentAlignment = HorizontalAlignment.Center,
            Spacing = 10
        };

        var logoImg = new ImageView
        {
            Image = new Bitmap(FileUtils.GetFile("ui.BrandingFullWShadow.png")).WithSize(500, 130),
            Width = 300,
            Style = "bedrockR"
        };


        LogTextArea = new TextArea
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

        var worker = new Thread(() =>
        {
            try
            {
                Install();
                Step("Complete!", "<");
                Application.Instance.Invoke(() =>
                {
                    var res = MessageBox.Show(this, "Installation finished! Do you want to launch bedrockR?",
                        "Complete",
                        MessageBoxButtons.YesNo);
                    if (res == DialogResult.Yes)
                    {
                        var startInfo = new ProcessStartInfo
                        {
                            FileName = @"C:\Program Files\bedrockR\bedrockR.exe",
                            ArgumentList = { "-after-install" }
                        };
                        Process.Start(startInfo);
                    }

                    Application.Instance.Quit();
                });
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                Application.Instance.Invoke(() =>
                {
                    MessageBox.Show(this, "Failed to install bedrockR.\n" + e, "Complete",
                        MessageBoxButtons.OK, MessageBoxType.Error);
                    Application.Instance.Quit();
                });
            }
        });
        worker.Start();
        Installer.Center(this);
    }

    public static void Install(Control owner, JsonVersionInfo verInfo)
    {
        if (verInfo.InstallerVersion > FileUtils.installerVer)
            MessageBox.Show(
                $"Bundle data invalid. This version of the installer doesn't support the bundle data. (this installer is version {FileUtils.installerVer}, bundle is {verInfo.InstallerVersion}",
                MessageBoxButtons.OK, MessageBoxType.Error, MessageBoxDefaultButton.OK);

        new InstallingForm(verInfo, Directory.CreateTempSubdirectory("brinstall")).ShowModal(owner);
    }

    public void Step(string text, string simplerText = "")
    {
        Application.Instance.Invoke(() =>
        {
            if (simplerText == "") simplerText = text;
            else if (simplerText == "<") stepText.Text = text;
            else stepText.Text = simplerText;
            LogTextArea.Text += "\n>";
            LogTextArea.Text += text;
            LogTextArea.ScrollToEnd();
            Console.WriteLine(text);
        });
    }

    public void Install()
    {
        InstallFiles();
    }

    protected void InstallFiles()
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

        if (!InstallCheck(bundleInfo)) return;

        var installFolder = Directory.CreateDirectory(@"C:\Program Files\bedrockR");
        var jdkDir = installFolder.CreateSubdirectory("jdk");
        var jarDir = installFolder.CreateSubdirectory("bin");
        var otherDir = installFolder.CreateSubdirectory("etc");
        var tempDir = installFolder.CreateSubdirectory("temp");
        using var installInfo = File.Create($@"{installFolder.FullName}\.installinfo");
        var exeLoc = $@"{installFolder.FullName}\bedrockR.exe";
        Step("Created install folders");
        var installInfoRec =
            new InstallInfo(DateTime.Now, InstallInfoStatus.InProgress, FileUtils.installerVer, bundleInfo);
        installInfo.Write(Encoding.UTF8.GetBytes(FileUtils.Json(installInfoRec, JsonContext.Default.InstallInfo)));
        installInfo.Close();
        Step("Created install info.", "<");

        try
        {
            FileUtils.CopyOut("bootstrap.bootstrap.exe", exeLoc);
        }
        catch (NoResource e)
        {
            Application.Instance.Invoke(() =>
                MessageBox.Show(this, "Couldn't find bootstrap.exe inside bundled resources. Did you publish it?"));
            Console.WriteLine(e);
            return;
        }

        Step("Extracting JDK...");
        ZipFile.ExtractToDirectoryAsync(FileUtils.GetFile("bundle.jdk.zip"), jdkDir.FullName);
        Step("Extracted JDK.", "<");

        Step("Extracting bedrockR...");
        FileUtils.CopyOut("bundle.bedrockR.jar", @$"{jarDir.FullName}\bedrockR.jar");
        Step("Extracted bedrockR.", "<");

        tempDir.Delete(true);

        InstallRegistry(bundleInfo, installFolder);
        InstallShortcuts(exeLoc);
        
        //set the install info again 
        using var installInfo2 = File.Open($@"{installFolder.FullName}\.installinfo", FileMode.Truncate);
        var installInfoFinal =
            new InstallInfo(DateTime.Now, InstallInfoStatus.Done, FileUtils.installerVer, bundleInfo);
        installInfo2.Write(Encoding.UTF8.GetBytes(FileUtils.Json(installInfoFinal, JsonContext.Default.InstallInfo)));
        installInfo2.Close();
        Step("Finished.");
    }

    protected void InstallRegistry(JsonVersionInfo versionInfo, DirectoryInfo installedDir)
    {
        long estimatedSize = 0;
        foreach (var file in installedDir.GetFiles("*", SearchOption.AllDirectories))
        {
            estimatedSize += file.Length / 1024;
        }

        Step("Adding registry entries...");
        Step("└─ Adding uninstall entry...");
        var uninstallFolderKey =
            Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\", true);
        uninstallFolderKey.CreateSubKey("bedrockR");
        using var uninstallKey = uninstallFolderKey.OpenSubKey("bedrockR", true);
        uninstallKey.SetValue("Comments", $"bedrockR {versionInfo.Version} ({versionInfo.SemVersion}) (New Installer)",
            RegistryValueKind.String);
        uninstallKey.SetValue("Contact", "xFN10x", RegistryValueKind.String);
        uninstallKey.SetValue("DisplayName", "bedrockR", RegistryValueKind.String);
        uninstallKey.SetValue("DisplayIcon", $@"{installedDir.FullName}\bedrockR.exe", RegistryValueKind.String);
        uninstallKey.SetValue("DisplayVersion", $"{versionInfo.Version} ({versionInfo.SemVersion})",
            RegistryValueKind.String);
        uninstallKey.SetValue("EstimatedSize", estimatedSize, RegistryValueKind.DWord);
        //TODO: make this a page on the new site
        uninstallKey.SetValue("HelpLink", "");
        var now = DateTime.Now;
        uninstallKey.SetValue("InstallDate", $"{now.Year}{now.Month}{now.Day}", RegistryValueKind.String);
        uninstallKey.SetValue("InstallLocation", $"{installedDir.FullName}", RegistryValueKind.String);
        uninstallKey.SetValue("Language", 0x1009 /*en-ca*/, RegistryValueKind.DWord);
        uninstallKey.SetValue("NoModify", 1, RegistryValueKind.DWord);
        uninstallKey.SetValue("Publisher", "xFN10x", RegistryValueKind.String);
        uninstallKey.SetValue("UninstallString", $"{@"%ProgramFiles%\bedrockR\bedrockR.exe"} -uninstall",
            RegistryValueKind.String);
        uninstallKey.SetValue("URLInfoAbout", "https://github.com/xFN10x/bedrockR", RegistryValueKind.String);
        uninstallKey.SetValue("URLUpdateInfo", $"https://github.com/xFN10x/bedrockR/releases/tag/{versionInfo.Version}",
            RegistryValueKind.String);
        var versionNumbers = versionInfo.SemVersion.Split(".");
        byte major;
        byte minor;
        ushort patch;
        byte.TryParse(versionNumbers[0], out major);
        byte.TryParse(versionNumbers[1], out minor);
        ushort.TryParse(versionNumbers[2], out patch);
        uint trueNumVersion = 0x0000_0000; //0x00000000 | major | (minor >> 2) | (patch >> 4);
        trueNumVersion |= major;
        trueNumVersion <<= 16;
        trueNumVersion |= minor;
        trueNumVersion <<= 8;
        trueNumVersion |= patch;
        trueNumVersion <<= 8;

        Step($"└── Resolved SemVer to ${trueNumVersion:x8}");
        uninstallKey.SetValue("Version", trueNumVersion, RegistryValueKind.DWord);
        uninstallKey.SetValue("VersionMajor", major, RegistryValueKind.DWord);
        uninstallKey.SetValue("VersionMinor", minor, RegistryValueKind.DWord);

        Step("└─ Creating file associations...");
        var fileAssoJson = JsonNode.Parse(FileUtils.GetFile("fileAsso.json"));
        foreach (var node in fileAssoJson.AsArray())
        {
            if (node == null) continue;
            var exeDir = $@"{installedDir.FullName}\bedrockR.exe";

            var obj = node.AsObject();
            obj.TryGetPropertyValue("extension", out var extension);
            obj.TryGetPropertyValue("description", out var description);
            obj.TryGetPropertyValue("openText", out var openText);
            obj.TryGetPropertyValue("option", out var option);
            obj.TryGetPropertyValue("mime-type", out var mimeType);
            obj.TryGetPropertyValue("real-type", out var realType);
            obj.TryGetPropertyValue("icon", out var icon);
            var classKeyName = $"bedrockR.{extension.GetValue<string>()}";
            var classKey = Registry.ClassesRoot.CreateSubKey(classKeyName);
            classKey.SetValue(null, description.GetValue<string>(), RegistryValueKind.String);
            classKey.CreateSubKey("DefaultIcon").SetValue(null, $"\"{exeDir}\",{icon.GetValue<int>()}");
            var openKey = classKey.CreateSubKey("Shell")
                .CreateSubKey("Open");
            openKey.SetValue(null, openText, RegistryValueKind.String);
            openKey.CreateSubKey("Command")
                .SetValue(null, $"\"{exeDir}\" {option} \"%1\"");
            Step($"└── Created class key ({description}) registry entries 1/2...");

            var extensionKey = Registry.ClassesRoot.CreateSubKey($".{extension.GetValue<string>()}");
            extensionKey.SetValue(null, classKeyName);
            extensionKey.SetValue("Content Type", mimeType.GetValue<string>());
            if (realType != null)
                extensionKey.SetValue("PerceivedType", realType.GetValue<string>());
            Step($"└── Created file extension ({description}) registry entries 2/2...");
        }
    }

    protected void InstallShortcuts(string shortcutPath)
    {
        Step("Creating shortcuts...", "<");
        Application.Instance.Invoke(() =>
        {
            if (MessageBox.Show(this, "Do you want to create a start menu shortcut?", MessageBoxButtons.YesNo,
                    MessageBoxType.Question) == DialogResult.Yes)
            {
                var startMenuShortcut = new WindowsShortcut();
                startMenuShortcut.Path = shortcutPath;

                var shortcutLoc =
                    @$"{Environment.GetFolderPath(Environment.SpecialFolder.StartMenu)}\Programs\xFN10x\bedrockR\";
                if (Directory.Exists(shortcutLoc)) Directory.Delete(shortcutLoc, true);
                Directory.CreateDirectory(shortcutLoc);
                Console.WriteLine($"Saving start menu shortcut at: {shortcutLoc}");
                startMenuShortcut.Save(shortcutLoc + "bedrockR.lnk");
                Step("Created start menu shortcut.");
            }

            if (MessageBox.Show(this, "Do you want to create a desktop shortcut?", MessageBoxButtons.YesNo,
                    MessageBoxType.Question) == DialogResult.Yes)
            {
                var desktopShortcut = new WindowsShortcut();
                desktopShortcut.Path = shortcutPath;
                var shortcutLoc = @$"{Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)}\";
                desktopShortcut.Save(shortcutLoc + "bedrockR.lnk");
                Step("Created desktop shortcut.");
            }
        });
    }

    protected bool InstallCheck(JsonVersionInfo bundleInfo)
    {
        Step("Checking for existing installation...");
        if (Directory.Exists(@"C:\Program Files\bedrockR"))
        {
            Step("Install Dir exists...");
            if (File.Exists(@"C:\Program Files\bedrockR\.installinfo"))
            {
                //install folder exists
                InstallInfo? ii = null;
                try
                {
                    using var str = File.OpenRead(@"C:\Program Files\bedrockR\.installinfo");
                    ii = JsonSerializer.Deserialize(str,
                        JsonContext.Default.InstallInfo);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }

                if (ii == null)
                    //installinfo isn't here
                {
                    Application.Instance.Invoke(() =>
                    {
                        var result = MessageBox.Show(
                            "The installation folder already exists. Continue with install?",
                            "Install Directory already exists.", MessageBoxButtons.YesNo, MessageBoxType.Question);
                        if (result == DialogResult.No) return false;
                        return true;
                    });
                }
                else if (ii.Status == InstallInfoStatus.Done)
                {
                    //installinfo is here, and its marked as done
                    if (ii.BundleData.NumericVersion == bundleInfo.NumericVersion)
                        Application.Instance.Invoke(() =>
                        {
                            var result = MessageBox.Show(
                                "A complete install of this version is already present. Replace it?",
                                "Install present", MessageBoxButtons.YesNo, MessageBoxType.Question);
                            if (result == DialogResult.No) return false;
                            Directory.Delete(@"C:\Program Files\bedrockR\", true);
                            return true;
                        });
                    else if (ii.BundleData.NumericVersion > bundleInfo.NumericVersion)
                        Application.Instance.Invoke(() =>
                        {
                            var result = MessageBox.Show(
                                "A complete install of a newer version is already present. Replace it?",
                                "Install present", MessageBoxButtons.YesNo, MessageBoxType.Question,
                                MessageBoxDefaultButton.No);
                            if (result == DialogResult.No) return false;
                            Directory.Delete(@"C:\Program Files\bedrockR\", true);
                            return true;
                        });
                    else if (ii.BundleData.NumericVersion < bundleInfo.NumericVersion)
                        Application.Instance.Invoke(() =>
                        {
                            var result = MessageBox.Show(
                                "An older version is already installed. You should use the bedrockR Updater to update it. Install anyways?",
                                "Install present", MessageBoxButtons.YesNo, MessageBoxType.Question,
                                MessageBoxDefaultButton.No);
                            if (result == DialogResult.No) return false;
                            Directory.Delete(@"C:\Program Files\bedrockR\", true);
                            return true;
                        });
                }
            }
            else
            {
                //installinfo isn't here
                Application.Instance.Invoke(() =>
                {
                    var result = MessageBox.Show(
                        "The installation folder already exists, but doesn't seem to have any info. Continue with install?",
                        "Install Directory already exists.", MessageBoxButtons.YesNo, MessageBoxType.Question);
                    if (result == DialogResult.No) return false;
                    return true;
                });
            }
        }

        return true;
    }
}