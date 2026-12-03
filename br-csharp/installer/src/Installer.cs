using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using bedrockRInstall.ui;
using bedrockRInstall.util;
using Eto;
using Eto.Drawing;
using Eto.Forms;
using Eto.Wpf.Forms.Controls;
using Application = Eto.Forms.Application;
using Button = Eto.Forms.Button;
using Color = Eto.Drawing.Color;
using Colors = Eto.Drawing.Colors;
using Control = System.Windows.Controls.Control;
using Font = Eto.Drawing.Font;
using HorizontalAlignment = Eto.Forms.HorizontalAlignment;
using MessageBox = Eto.Forms.MessageBox;
using Orientation = Eto.Forms.Orientation;
using Padding = Eto.Drawing.Padding;
using Point = Eto.Drawing.Point;
using Size = Eto.Drawing.Size;
using Style = System.Windows.Style;
using VerticalAlignment = System.Windows.VerticalAlignment;
using Window = Eto.Forms.Window;

namespace bedrockRInstall;

public class Installer : Form
{
    public static Color Bg = Color.FromRgb(0x202020);
    public static Color ControlBg = Color.FromRgb(0x343434);
    public static Color Accent = Color.FromRgb(0x4CFF00);

    //public static HttpClient Client = new();
    public static Font MainFont = Font.FromStream(FileUtils.GetFile("ui.newFont.otf"), 10);
    public static Font MainFontHeader = Font.FromStream(FileUtils.GetFile("ui.newFont.otf"), 20);

    public Installer()
    {
        Title = "bedrockR Installer";
        Resizable = false;
        ClientSize = new Size(500, 200);
        BackgroundColor = Bg;

        var logoImg = new ImageView
        {
            Image = new Bitmap(FileUtils.GetFile("ui.title.png")).WithSize(500, 130)
        };

        var main = new StackLayout
        {
            Orientation = Orientation.Vertical, HorizontalContentAlignment = HorizontalAlignment.Center
        };
        var top = new StackLayout { Orientation = Orientation.Horizontal };
        var bottom = new StackLayout { Orientation = Orientation.Horizontal };

        var bundledInfo = FileUtils.GetBundledVersionInfo();

        if (bundledInfo == null)
        {
            MessageBox.Show("No bundled info.", MessageBoxType.Error);
            //Application.Instance.Quit();
            return;
        }

        var installBundledButton =
            new Button((sender, args) => InstallingForm.Install(FileUtils.GetBundledVersionInfo()))
                { Style = "bedrockR" };
        installBundledButton.Text = "Install " + bundledInfo.Version;

        main.Items.Add(top);
        main.Items.Add(bottom);

        top.Items.Add(logoImg);

        bottom.Padding = new Padding(10, 40);
        bottom.Spacing = 10;
        bottom.Items.Add(installBundledButton);

        Content = main;
        Center(this);
    }
    //public HttpRequestMessage OnlineReq = new(HttpMethod.Get, "http://clients3.google.com/generate_204");

    public static System.Windows.Media.Color EtoColorToWpf(Color c)
    {
        return System.Windows.Media.Color.FromArgb((byte)(c.A * 255), (byte)(c.R * 255), (byte)(c.G * 255),
            (byte)(c.B * 255));
    }

    public static void Center(Window window)
    {
        window.UpdateLayout();
        var screenSize = window.Screen.WorkingArea;
        var screenW = screenSize.Size.Width;
        var screenH = screenSize.Size.Height;
        float windowW = window.ClientSize.Width;
        float windowH = window.ClientSize.Height;

        var posX = screenW / 2f - windowW / 2f;
        var posY = screenH / 2f - windowH / 2f;

        window.Location = new Point((int)posX, (int)posY);
    }

    [STAThread]
    public static void Main(string[] args)
    {
        var application = new Application(Platform.Detect);
        SetupStyle();
        if (!OperatingSystem.IsWindows())
        {
            MessageBox.Show(
                "The bedrockR installer is only designed for Windows. Please use your Linux Distro's package manager to install bedrockR.",
                "Error", MessageBoxButtons.OK, MessageBoxType.Error);
            return;
        }

        //check if admin
        //TODO: add uac helper
        if (!UACHelper.UACHelper.IsElevated)
        {
            Console.WriteLine("Relaunching as admin...");

            var proccessifno = new ProcessStartInfo
            {
                FileName = Environment
                    .ProcessPath, // Use Assembly.GetExecutingAssembly().Location for older .NET Framework
                UseShellExecute = true
            };
            UACHelper.UACHelper.StartElevated(proccessifno);
            return;
        }

        application.Run(new Installer());
    }

    public static void SetupStyle()
    {
        Eto.Style.Add<TextControl>("bedrockR", con =>
        {
            con.TextColor = Colors.White;
            con.Font = MainFont;
        });

        Eto.Style.Add<Button>("bedrockR", con =>
        {
            var cont = con.ControlObject as EtoButton;
            if (cont == null) return;
            var bgBrush = new SolidColorBrush(EtoColorToWpf(ControlBg));
            var normalBorderBrush = new SolidColorBrush(EtoColorToWpf(Color.FromRgb(0x3E3E3E)));
            var selectedBorderBrush = new SolidColorBrush(EtoColorToWpf(Accent));
            con.TextColor = Colors.White;
            con.Font = MainFont;
            var focausedTrigger = new Trigger
                { Property = UIElement.IsFocusedProperty, Value = true };
            focausedTrigger.Setters.Add(new Setter(Control.BorderThicknessProperty,
                new Thickness(1)));
            focausedTrigger.Setters.Add(new Setter(Control.BorderBrushProperty,
                selectedBorderBrush));

            var mouseOverTrigger = new Trigger
                { Property = UIElement.IsMouseOverProperty, Value = true };
            mouseOverTrigger.Setters.Add(new Setter(Control.BorderThicknessProperty,
                new Thickness(2)));
            mouseOverTrigger.Setters.Add(new Setter(Control.BorderBrushProperty,
                selectedBorderBrush));

            var style = new Style(typeof(EtoButton));

            var borderFactory = new FrameworkElementFactory(typeof(Border));

            borderFactory.SetValue(
                Border.BackgroundProperty,
                new TemplateBindingExtension(Border.BackgroundProperty));

            borderFactory.SetValue(
                Border.BorderBrushProperty,
                new TemplateBindingExtension(Border.BorderBrushProperty));

            borderFactory.SetValue(
                Border.BorderThicknessProperty,
                new TemplateBindingExtension(Border.BorderThicknessProperty));

            borderFactory.SetValue(
                Border.PaddingProperty,
                new TemplateBindingExtension(Border.PaddingProperty));


            var contentPresenter = new FrameworkElementFactory(typeof(ContentPresenter));

            contentPresenter.SetValue(
                Border.PaddingProperty,
                new TemplateBindingExtension(Border.PaddingProperty));

            contentPresenter.SetValue(
                FrameworkElement.HorizontalAlignmentProperty,
                System.Windows.HorizontalAlignment.Center);

            contentPresenter.SetValue(
                FrameworkElement.VerticalAlignmentProperty,
                VerticalAlignment.Center);

            contentPresenter.SetValue(
                FrameworkElement.MarginProperty,
                new TemplateBindingExtension(FrameworkElement.MarginProperty));


            borderFactory.AppendChild(contentPresenter);

            var template = new ControlTemplate(typeof(System.Windows.Controls.Button))
            {
                VisualTree = borderFactory
            };

            style.Setters.Add(new Setter(
                Control.TemplateProperty,
                template));

            style.Setters.Add(new Setter(Control.ForegroundProperty,
                new SolidColorBrush(System.Windows.Media.Colors.White)));
            style.Setters.Add(new Setter(Control.BackgroundProperty,
                new SolidColorBrush(EtoColorToWpf(ControlBg))));
            style.Setters.Add(new Setter(Control.BorderBrushProperty, normalBorderBrush));
            style.Setters.Add(new Setter(FrameworkElement.MarginProperty, new Thickness(2)));
            style.Setters.Add(new Setter(Border.PaddingProperty, new Thickness(5)));

            style.Triggers.Add(focausedTrigger);
            style.Triggers.Add(mouseOverTrigger);

            cont.Style = style;

            //cont.MouseEnter += (s, e) =>
            //{
            //    Console.WriteLine("grsvbed");
            //    cont.BorderBrush = selectedBorderBrush;
            //    cont.BorderThickness = new Thickness(1);
            //};

            //    cont.MouseLeave += (s, e) =>
            //    {
            //        Console.WriteLine("grsvbed");
            //        cont.BorderBrush = normalBorderBrush;

            //    };

            //    cont.MouseDown += (s, e) =>
            //    {
            //        //Console.WriteLine("down");
            //        cont.SetValue(System.Windows.Controls.Control.BackgroundProperty, normalBorderBrush);
            //    };

            //    cont.MouseUp += (s, e) =>
            //    {
            //        cont.SetValue(System.Windows.Controls.Control.BackgroundProperty, bgBrush);
            //    };
        });
    }
}