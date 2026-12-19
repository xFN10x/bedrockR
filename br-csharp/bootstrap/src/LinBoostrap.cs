using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text;

namespace bootstrap;

public class LinBoostrap : AbstractBoostrap
{
    public override int ShowMsgBox(string title, string msg, int type, int choices)
    {
        throw new NotImplementedException();
    }

    public new int Uninstall()
    {
        // var uninstall = true;
        // if (!args.Contains("-uninstallskip"))
        // {
        //     var respo = MessageBoxA(IntPtr.Zero,
        //         "Are you sure you want to uninstall bedrockR?",
        //         "Uninstall bedrockR?", MB_YESNO | MB_ICONQUESTION | MB_SYSTEMMODAL);
        //     uninstall = respo == IDYES;
        // }
        //
        // if (uninstall)
        // {
        //     //check if admin
        //     if (!UACHelper.UACHelper.IsElevated)
        //     {
        //         Console.WriteLine("Relaunching as admin...");
        //
        //         var proccessifno = new ProcessStartInfo
        //         {
        //             FileName = Environment
        //                 .ProcessPath, // Use Assembly.GetExecutingAssembly().Location for older .NET Framework
        //             UseShellExecute = true,
        //         };
        //         proccessifno.ArgumentList.Add("-uninstallskip");
        //         foreach (var arg in args)
        //         {
        //             proccessifno.ArgumentList.Add(arg);
        //         }
        //
        //         UACHelper.UACHelper.StartElevated(proccessifno);
        //         return 0;
        //     }
        //
        //     //remove files
        //     if (Directory.GetCurrentDirectory() != DefaultPath)
        //     {
        //         var respo2 = MessageBoxA(IntPtr.Zero,
        //             $"The installation path is not the default path. Are you sure you want this directory ({Directory.GetCurrentDirectory()}) to be deleted?",
        //             "Confirm", MB_OKCANCEL | MB_ICONWARNING | MB_SYSTEMMODAL);
        //         if (respo2 != MB_OK) return 0;
        //     }
        //
        //     var deleteInstallFolderProInfo = new ProcessStartInfo
        //     {
        //         FileName = "cmd.exe",
        //         ArgumentList = { "/c", "rmdir", "/s", "/q", Directory.GetCurrentDirectory() },
        //         UseShellExecute = true
        //     };
        //     //Directory.Delete(Directory.GetCurrentDirectory(), true);
        //     //remove shortcuts
        //     var desktopSP = @$"{Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)}\bedrockR.lnk";
        //     var startMenuSP =
        //         @$"{Environment.GetFolderPath(Environment.SpecialFolder.StartMenu)}\Programs\xFN10x\bedrockR\";
        //     if (File.Exists(desktopSP)) File.Delete(desktopSP);
        //     if (Directory.Exists(startMenuSP)) Directory.Delete(startMenuSP, true);
        //     //remove registry uninstall 
        //     var uninstallEntry = /*local machine*/@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\bedrockR";
        //     Registry.LocalMachine.DeleteSubKey(uninstallEntry, false);
        //     //remove file associations
        //
        //     Process.Start(deleteInstallFolderProInfo);
        //     MessageBoxA(IntPtr.Zero,
        //         "bedrockR has been uninstalled.",
        //         "aww", MB_OK | MB_ICONINFORMATION | MB_SYSTEMMODAL);
        // }
        //
        // return 0;
        throw new NotImplementedException();
    }

    public override int StartNormal()
    {
        Console.WriteLine("bedrockR Bootstrap is ready.");
        
        return StartJava();
    }

    // public new int StartUpdate()
    // {
    //     throw new NotImplementedException();
    // }

    public override string GetExecutableDirectory()
    {
        return Path.GetDirectoryName(Environment.ProcessPath);
    }

    public override string GetDebuggingDirectory()
    {
        throw new NotImplementedException();
    }

    public override void OnJavaNonZeroExit(int exit)
    {
        var respo = ShowMsgBox($"bedrockR exited with non-zero code {exit}",
            "bedrockR exited with a non-zero exit code. You should report this issue on Github https://github.com/xFN10x/bedrockR/issues.\n\nDo you want to open the logs to see a more detailed error?",
            MSG_BOX_TYPE_ERROR, MSG_BOX_CHOICES_OK);
    }

    public override void OnJavaStart(Process proc)
    {
    }
}