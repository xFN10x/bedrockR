using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Meziantou.Framework.Win32;
using Microsoft.Win32;

namespace bootstrap;

[SupportedOSPlatform("windows")]
public class WinBoostrap : AbstractBoostrap
{
    #region Native Constants

    private static readonly uint MB_OK = 0x00000000;
    private static readonly uint MB_OKCANCEL = 0x00000001;
    private static readonly uint MB_ABORTRETRYIGNORE = 0x00000002;
    private static readonly uint MB_YESNOCANCEL = 0x00000003;
    private static readonly uint MB_YESNO = 0x00000004;
    private static readonly uint MB_RETRYCANCEL = 0x00000005;
    private static readonly uint MB_CANCELTRYCONTINUE = 0x00000006;
    private static readonly uint MB_HELP = 0x00004000;

    private static readonly uint MB_ICONHAND = 0x00000010;
    private static readonly uint MB_ICONSTOP = 0x00000010;
    private static readonly uint MB_ICONERROR = 0x00000010;
    private static readonly uint MB_ICONQUESTION = 0x00000020;
    private static readonly uint MB_ICONEXCLAMATION = 0x00000030;
    private static readonly uint MB_ICONWARNING = 0x00000030;
    private static readonly uint MB_ICONASTERISK = 0x00000040;
    private static readonly uint MB_ICONINFORMATION = 0x00000040;
    private static readonly uint MB_USERICON = 0x00000080;

    private static readonly uint MB_DEFBUTTON1 = 0x00000000;
    private static readonly uint MB_DEFBUTTON2 = 0x00000100;
    private static readonly uint MB_DEFBUTTON3 = 0x00000200;
    private static readonly uint MB_DEFBUTTON4 = 0x00000300;

    private static readonly uint MB_APPLMODAL = 0x00000000;
    private static readonly uint MB_SYSTEMMODAL = 0x00001000;
    private static readonly uint MB_TASKMODAL = 0x00002000;

    private static readonly uint MB_NOFOCUS = 0x00008000;
    private static readonly uint MB_SETFOREGROUND = 0x00010000;
    private static readonly uint MB_DEFAULT_DESKTOP_ONLY = 0x00020000;
    private static readonly uint MB_TOPMOST = 0x00040000;
    private static readonly uint MB_RIGHT = 0x00080000;
    private static readonly uint MB_RTLREADING = 0x00100000;
    private static readonly uint MB_SERVICE_NOTIFICATION = 0x00200000;
    private static readonly uint MB_SERVICE_NOTIFICATION_NT3X = 0x00040000;

    private static readonly uint MB_TYPEMASK = 0x0000000F;
    private static readonly uint MB_ICONMASK = 0x000000F0;
    private static readonly uint MB_DEFMASK = 0x00000F00;
    private static readonly uint MB_MODEMASK = 0x00003000;
    private static readonly uint MB_MISCMASK = 0x0000C000;

    private static readonly int IDOK = 1;
    private static readonly int IDCANCEL = 2;
    private static readonly int IDABORT = 3;
    private static readonly int IDRETRY = 4;
    private static readonly int IDIGNORE = 5;
    private static readonly int IDYES = 6;
    private static readonly int IDNO = 7;
    private static readonly int IDCLOSE = 8;
    private static readonly int IDHELP = 9;
    private static readonly int IDTRYAGAIN = 10;
    private static readonly int IDCONTINUE = 11;
    private static readonly int IDTIMEOUT = 32000;

    #endregion

    [DllImport("user32.dll", EntryPoint = "MessageBoxA")]
    static extern int MessageBoxA(
        IntPtr hWnd,
        string lpText,
        string lpCaption,
        uint uType
    );

    private static readonly string DefaultPath = @"C:\Program Files\bedrockR";
    private static readonly JobObject MainJob = new JobObject();
    
    public override int ShowMsgBox(string title, string msg, int type, int choices)
    {
        return MessageBoxA(IntPtr.Zero, msg, title, (uint)type | (uint)choices);
    }

    public new int Uninstall()
    {
        var uninstall = true;
        if (!args.Contains("-uninstallskip"))
        {
            var respo = MessageBoxA(IntPtr.Zero,
                "Are you sure you want to uninstall bedrockR?",
                "Uninstall bedrockR?", MB_YESNO | MB_ICONQUESTION | MB_SYSTEMMODAL);
            uninstall = respo == IDYES;
        }

        if (uninstall)
        {
            //check if admin
            if (!UACHelper.UACHelper.IsElevated)
            {
                Console.WriteLine("Relaunching as admin...");

                var proccessifno = new ProcessStartInfo
                {
                    FileName = Environment
                        .ProcessPath, // Use Assembly.GetExecutingAssembly().Location for older .NET Framework
                    UseShellExecute = true,
                };
                proccessifno.ArgumentList.Add("-uninstallskip");
                foreach (var arg in args)
                {
                    proccessifno.ArgumentList.Add(arg);
                }

                UACHelper.UACHelper.StartElevated(proccessifno);
                return 0;
            }

            //remove files
            if (Directory.GetCurrentDirectory() != DefaultPath)
            {
                var respo2 = MessageBoxA(IntPtr.Zero,
                    $"The installation path is not the default path. Are you sure you want this directory ({Directory.GetCurrentDirectory()}) to be deleted?",
                    "Confirm", MB_OKCANCEL | MB_ICONWARNING | MB_SYSTEMMODAL);
                if (respo2 != MB_OK) return 0;
            }

            var deleteInstallFolderProInfo = new ProcessStartInfo
            {
                FileName = "cmd.exe",
                ArgumentList = { "/c", "rmdir", "/s", "/q", Directory.GetCurrentDirectory() },
                UseShellExecute = true
            };
            //Directory.Delete(Directory.GetCurrentDirectory(), true);
            //remove shortcuts
            var desktopSP = @$"{Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)}\bedrockR.lnk";
            var startMenuSP =
                @$"{Environment.GetFolderPath(Environment.SpecialFolder.StartMenu)}\Programs\xFN10x\bedrockR\";
            if (File.Exists(desktopSP)) File.Delete(desktopSP);
            if (Directory.Exists(startMenuSP)) Directory.Delete(startMenuSP, true);
            //remove registry uninstall 
            var uninstallEntry = /*local machine*/@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\bedrockR";
            Registry.LocalMachine.DeleteSubKey(uninstallEntry, false);
            //remove file associations

            Process.Start(deleteInstallFolderProInfo);
            MessageBoxA(IntPtr.Zero,
                "bedrockR has been uninstalled.",
                "aww", MB_OK | MB_ICONINFORMATION | MB_SYSTEMMODAL);
        }

        return 0;
    }

    public override int StartNormal()
    {
        MainJob.SetLimits(new JobObjectLimits
        {
            Flags = JobObjectLimitFlags.DieOnUnhandledException |
                    JobObjectLimitFlags.KillOnJobClose,
        });

        using var currentProcess = Process.GetCurrentProcess();
        MainJob.AssignProcess(currentProcess);

        Console.WriteLine("bedrockR Bootstrap is ready.");
        
        return StartJava();
    }

    // public new int StartUpdate()
    // {
    //     throw new NotImplementedException();
    // }

    public override string GetExecutableDirectory()
    {
        return Path.GetDirectoryName(Environment.ProcessPath) ?? DefaultPath;
    }

    public override string GetDebuggingDirectory()
    {
        return DefaultPath;
    }

    public override void OnJavaNonZeroExit(int exit)
    {
        var respo = ShowMsgBox($"bedrockR exited with non-zero code {exit}",
            "bedrockR exited with a non-zero exit code. You should report this issue on Github https://github.com/xFN10x/bedrockR/issues.\n\nDo you want to open the logs to see a more detailed error?",
            MSG_BOX_TYPE_ERROR, MSG_BOX_CHOICES_OK);
        if (respo == MSG_BOX_RESP_OK)
        {
            //get latest log
            var logsDir = @"%USERPROFILE%\.bedrockR\logs";
            Dictionary<DateTime, string> logs = new();
            foreach (var file in Directory.GetFiles(Environment.ExpandEnvironmentVariables(logsDir), "*.log"))
            {
                logs.Add(File.GetCreationTime(file), file);
            }

            Process.Start(new ProcessStartInfo("notepad.exe", logs.Values.Last()));
        }
    }

    public override void OnJavaStart(Process proc)
    {
        MainJob.AssignProcess(proc);
    }
}