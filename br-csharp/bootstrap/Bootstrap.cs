using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using Meziantou.Framework.Win32;

//region
uint MB_OK = 0x00000000;
uint MB_OKCANCEL = 0x00000001;
uint MB_ABORTRETRYIGNORE = 0x00000002;
uint MB_YESNOCANCEL = 0x00000003;
uint MB_YESNO = 0x00000004;
uint MB_RETRYCANCEL = 0x00000005;
uint MB_CANCELTRYCONTINUE = 0x00000006;
uint MB_HELP = 0x00004000;

uint MB_ICONHAND = 0x00000010;
uint MB_ICONSTOP = 0x00000010;
uint MB_ICONERROR = 0x00000010;
uint MB_ICONQUESTION = 0x00000020;
uint MB_ICONEXCLAMATION = 0x00000030;
uint MB_ICONWARNING = 0x00000030;
uint MB_ICONASTERISK = 0x00000040;
uint MB_ICONINFORMATION = 0x00000040;
uint MB_USERICON = 0x00000080;

uint MB_DEFBUTTON1 = 0x00000000;
uint MB_DEFBUTTON2 = 0x00000100;
uint MB_DEFBUTTON3 = 0x00000200;
uint MB_DEFBUTTON4 = 0x00000300;

uint MB_APPLMODAL = 0x00000000;
uint MB_SYSTEMMODAL = 0x00001000;
uint MB_TASKMODAL = 0x00002000;

uint MB_NOFOCUS = 0x00008000;
uint MB_SETFOREGROUND = 0x00010000;
uint MB_DEFAULT_DESKTOP_ONLY = 0x00020000;
uint MB_TOPMOST = 0x00040000;
uint MB_RIGHT = 0x00080000;
uint MB_RTLREADING = 0x00100000;
uint MB_SERVICE_NOTIFICATION = 0x00200000;
uint MB_SERVICE_NOTIFICATION_NT3X = 0x00040000;

uint MB_TYPEMASK = 0x0000000F;
uint MB_ICONMASK = 0x000000F0;
uint MB_DEFMASK = 0x00000F00;
uint MB_MODEMASK = 0x00003000;
uint MB_MISCMASK = 0x0000C000;

int IDOK = 1;
int IDCANCEL = 2;
int IDABORT = 3;
int IDRETRY = 4;
int IDIGNORE = 5;
int IDYES = 6;
int IDNO = 7;
int IDCLOSE = 8;
int IDHELP = 9;
int IDTRYAGAIN = 10;
int IDCONTINUE = 11;
int IDTIMEOUT = 32000;
//endregion

[DllImport("user32.dll", EntryPoint = "MessageBoxA")]
static extern int MessageBoxA(
    IntPtr hWnd,
    string lpText,
    string lpCaption,
    uint uType
);

using var mainJob = new JobObject();
mainJob.SetLimits(new JobObjectLimits
{
    Flags = JobObjectLimitFlags.DieOnUnhandledException |
            JobObjectLimitFlags.KillOnJobClose,
});

using var currentProcess = Process.GetCurrentProcess();
mainJob.AssignProcess(currentProcess);

var defaultPath = @"C:\Program Files\bedrockR";
Directory.SetCurrentDirectory(Path.GetDirectoryName(Environment.ProcessPath) ?? defaultPath);
Console.WriteLine("bedrockR Bootstrap is ready.");

#region Argument Handling

if (args.Contains("-test"))
    MessageBoxA(IntPtr.Zero, "The bedrockR bootstrap is working!", "", MB_OK | MB_ICONEXCLAMATION | MB_SYSTEMMODAL);
if (args.Contains("-detached")) Directory.SetCurrentDirectory(defaultPath);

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

#region Check for Files

if (!File.Exists("bin/bedrockR.jar"))
{
    MessageBoxA(IntPtr.Zero,
        "bedrockR Jar not found. The installation may be broken. Make sure to sure -detached when debugging.", $"Error",
        MB_OK | MB_ICONERROR | MB_SYSTEMMODAL);
    return -1;
}

if (!File.Exists("jdk/bin/java.exe"))
{
    MessageBoxA(IntPtr.Zero, "JDK not found. Please reinstall bedrockR.", $"Error",
        MB_OK | MB_ICONERROR | MB_SYSTEMMODAL);
    return -1;
}

#endregion

var progArgStr = $"-jar bin/bedrockR.jar {string.Join(" ",progArgs.ToArray())}";
var javaStartInfo = new ProcessStartInfo(@"jdk\bin\javaw.exe",progArgStr)
{
    WorkingDirectory = Directory.GetCurrentDirectory(),
    CreateNoWindow = true,
    StandardOutputEncoding = Encoding.UTF8,
    RedirectStandardOutput = true,
    UseShellExecute = false
};

#region Manage JVM
Console.WriteLine($"Launching JVM with args: {progArgStr}");
var process = Process.Start(javaStartInfo);
if (process == null) return -1;
mainJob.AssignProcess(process);
while (!process.HasExited)
{
    var character = process.StandardOutput.Read();
    if (character != -1)
        Console.Write((char)character);
}

Console.WriteLine($"\nJava VM exited with code {process.ExitCode}");
if (process.ExitCode != 0)
{
    var respo = MessageBoxA(IntPtr.Zero,
        "bedrockR exited with a non-zero exit code. You should report this issue on Github https://github.com/xFN10x/bedrockR/issues.\n\nDo you want to open the logs to see a more detailed error?",
        $"bedrockR exited with non-zero code {process.ExitCode}", MB_YESNO | MB_ICONERROR | MB_SYSTEMMODAL);
    if (respo == IDYES)
    {
        //get latest log
        var logsDir = @"%USERPROFILE%\.bedrockR\logs";
        Dictionary<DateTime, string> logs = new();
        foreach (var file in Directory.GetFiles(Environment.ExpandEnvironmentVariables(logsDir), "*.log"))
        {
            logs.Add(File.GetCreationTime(file), file);
        }

        Process.Start(new ProcessStartInfo(@"notepad.exe", logs.Values.Last()));
    }
}
#endregion
return process.ExitCode;