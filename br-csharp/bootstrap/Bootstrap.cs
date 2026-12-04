using System.Diagnostics;
using System.Text;
using Meziantou.Framework.Win32;

using var mainJob = new JobObject();
mainJob.SetLimits(new JobObjectLimits
{
    Flags = JobObjectLimitFlags.DieOnUnhandledException |
            JobObjectLimitFlags.KillOnJobClose,
});

using var javaJob = new JobObject();
javaJob.SetLimits(new JobObjectLimits
{
    Flags = JobObjectLimitFlags.DieOnUnhandledException |
            JobObjectLimitFlags.KillOnJobClose,
});

using var currentProcess = Process.GetCurrentProcess();
mainJob.AssignProcess(currentProcess);
Console.WriteLine("bedrockR Bootstrap is ready.");
if (args.Contains("-test")) MessageBox.Show("The bedrockR bootstrap is working!");
if (args.Contains("-detached")) Directory.SetCurrentDirectory(@"C:\Program Files\bedrockR");

var javaStartInfo = new ProcessStartInfo(@"jdk\bin\javaw.exe", "-jar bin/bedrockR.jar")
{
    WorkingDirectory = Directory.GetCurrentDirectory(),
    CreateNoWindow = true,
    StandardOutputEncoding = Encoding.UTF8,
    RedirectStandardOutput = true,
    UseShellExecute = false
};
Console.WriteLine("Launching JVM...");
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
    var respo = MessageBox.Show("bedrockR exited with a non-zero exit code. You should report this issue on Github https://github.com/xFN10x/bedrockR/issues.\n\nDo you want to open the logs to see a more detailed error?", $"bedrockR exited with non-zero code {process.ExitCode}", MessageBoxButtons.YesNo, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
    if (respo == DialogResult.Yes)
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
return process.ExitCode;
