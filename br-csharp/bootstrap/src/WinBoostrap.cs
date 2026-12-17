using System.Runtime.InteropServices;

namespace bootstrap;


public class WinBoostrap : AbstractBoostrap
{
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

    [DllImport("user32.dll", EntryPoint = "MessageBoxA")]
    static extern int MessageBoxA(
        IntPtr hWnd,
        string lpText,
        string lpCaption,
        uint uType
    );
    
    public override int ShowMsgBox(string title, string msg, int type, int choices)
    {
        return MessageBoxA(IntPtr.Zero, msg, title, (uint)type | (uint)choices);
    }

    public override int Uninstall()
    {
        throw new NotImplementedException();
    }

    public override int StartNormal()
    {
        throw new NotImplementedException();
    }

    public override int StartUpdate()
    {
        throw new NotImplementedException();
    }
}