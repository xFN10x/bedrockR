using System.Diagnostics;
using System.Text;
using System.Text.Json.Nodes;

namespace bootstrap;

public abstract class AbstractBoostrap
{
    public static readonly int MSG_BOX_TYPE_QUESTION = 0;
    public static readonly int MSG_BOX_TYPE_NOTE = 1;
    public static readonly int MSG_BOX_TYPE_ERROR = 2;
    public static readonly int MSG_BOX_TYPE_WARNING = 3;
    public static readonly int MSG_BOX_CHOICES_OK = 0;
    public static readonly int MSG_BOX_CHOICES_OKC = 1;
    public static readonly int MSG_BOX_CHOICES_YN = 2;
    public static readonly int MSG_BOX_CHOICES_YNC = 3;
    
    public static readonly int MSG_BOX_RESP_OK = 0;
    public static readonly int MSG_BOX_RESP_CANCEL = 1;
    public static readonly int MSG_BOX_RESP_YES = 2;
    public static readonly int MSG_BOX_RESP_NO = 3;

    public enum InstallType
    {
        INSTALLED,
        PORTABLE,
        UNKNOWN
    }

    public abstract int ShowMsgBox(string title, string msg, int type, int choices);

    public int Uninstall()
    {
        ShowMsgBox("Error",
            "This installation of bedrockR cannot be uninstalled. If you know this version was installed with the installer, please report this on the Github.",
            MSG_BOX_TYPE_ERROR, MSG_BOX_CHOICES_OK);
        return -1;
    }
    public abstract int StartNormal();
    public int StartUpdate()
    {
        ShowMsgBox("Error",
            "This installation of bedrockR cannot be updated. If you know this version was installed with the installer, please report this on the Github.",
            MSG_BOX_TYPE_ERROR, MSG_BOX_CHOICES_OK);
        return -1;
    }
    public abstract string GetExecutableDirectory();
    public abstract string GetDebuggingDirectory();
    public abstract void OnJavaNonZeroExit(int exit);
    public abstract void OnJavaStart(Process proc);
    public string[] args;

    public int HandleArguments()
    {
        if (args.Contains("-test"))
            ShowMsgBox("", "The bedrockR bootstrap is working!", MSG_BOX_TYPE_NOTE, MSG_BOX_CHOICES_OK);
        if (args.Contains("-detached")) Directory.SetCurrentDirectory(GetDebuggingDirectory());
        return 0;
    }
    public int StartJava()
    {
        //Handle Args
        #region Argument Handling

        var progArgs = new List<string>();
        bool passTheRestToJava = false;
        foreach (var arg in args)
        {
            int i = args.IndexOf(arg);
            if (arg.StartsWith("--") || passTheRestToJava)
            {
                passTheRestToJava = true;
                progArgs.Add(arg);
            }
        }

        #endregion

        var javaStartInfo = new ProcessStartInfo(@"jdk\bin\javaw.exe", "-jar bin/bedrockR.jar")
        {
            WorkingDirectory = Directory.GetCurrentDirectory(),
            CreateNoWindow = true,
            StandardOutputEncoding = Encoding.UTF8,
            RedirectStandardOutput = true,
            UseShellExecute = false
        };

        foreach (var progArg in progArgs)
        {
            javaStartInfo.ArgumentList.Add(progArg);
        }
        //Start JDK
        
        Console.WriteLine("Launching JVM...");
        var process = Process.Start(javaStartInfo);
        if (process == null) return -1;
        OnJavaStart(process);
        while (!process.HasExited)
        {
            var character = process.StandardOutput.Read();
            if (character != -1)
                Console.Write((char)character);
        }

        Console.WriteLine($"\nJava VM exited with code {process.ExitCode}");
        if (process.ExitCode != 0)
        {
            OnJavaNonZeroExit(process.ExitCode);
        }

        return process.ExitCode;
    }
    

    public int CheckFiles()
    {
        Directory.SetCurrentDirectory(GetExecutableDirectory());

        if (!File.Exists("bin/bedrockR.jar"))
        {
            ShowMsgBox("Error",
                "bedrockR Jar not found. The installation may be broken. Make sure to sure -detached when debugging.",
                MSG_BOX_TYPE_ERROR,MSG_BOX_CHOICES_OK);
            return -1;
        }

        if (!File.Exists("jdk/bin/java.exe"))
        {
            ShowMsgBox("Error", "JDK not found. Please reinstall bedrockR.",
                MSG_BOX_TYPE_ERROR,MSG_BOX_CHOICES_OK);
            return -1;
        }

        return 0;
    }

    public static JsonObject? GetInstallInfo()
    {
        var exeFolder = Path.GetDirectoryName(Environment.ProcessPath);
        if (exeFolder == null) return null;
        var installInfoFile = $"{exeFolder}/.installinfo";
        return JsonNode.Parse(installInfoFile) as JsonObject;
    }

    public static InstallType GetInstallType()
    {
        var installInfo = GetInstallInfo();
        if (installInfo == null) return InstallType.UNKNOWN;

        installInfo.TryGetPropertyValue("Detail", out var detail);
        if (detail == null) return InstallType.UNKNOWN;

        switch (detail.GetValue<string>())
        {
            case "installed":
                return InstallType.INSTALLED;

            case "portable":
                return InstallType.PORTABLE;

            default:
                return InstallType.UNKNOWN;
        }
    }
}