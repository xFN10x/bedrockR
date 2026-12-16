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
    
    public abstract int ShowMsgBox(string title, string msg, int type, int choices);
    
    public abstract int Uninstall();
    public abstract int StartNormal();
    public abstract int StartUpdate();

    public JsonNode? GetInstallnfo()
    {
        var exeFolder = Path.GetDirectoryName(Environment.ProcessPath);
        if (exeFolder == null) return null;
        var installInfoFile = $"{exeFolder}/.installinfo";

        return null;
    }
}