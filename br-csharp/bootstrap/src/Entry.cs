namespace bootstrap;

public class Entry
{
    public static int Main(string[] args)
    {
        #if WINDOWS
        WinBoostrap bootstrap = new WinBoostrap();
        #elif LINUX
        LinBoostrap bootstrap = new LinBoostrap();
        #endif
        bootstrap.args = args;
        //return -1 if error,
        //return 0 if normal start
        //return 1 if update start
        //return 2 if uninstall start
        int argsHandle = bootstrap.HandleArguments();
        if (argsHandle != -1)
        {
            Console.WriteLine("Failed to handle arguments.");
            return -1;
        }
        int checkFiles = bootstrap.CheckFiles();
        if (checkFiles != -1)
        {
            Console.WriteLine("Failed to check files.");
            return -1;
        }

        int returnCode = argsHandle switch
        {
            1 => bootstrap.StartUpdate(),
            2 => bootstrap.Uninstall(),
            _ => bootstrap.StartNormal(),
        };
        return returnCode;
    }
}