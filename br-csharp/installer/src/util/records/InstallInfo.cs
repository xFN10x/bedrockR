namespace bedrockRInstall.util.records;

public record InstallInfo(
    DateTime InstallTime,
    InstallInfoStatus Status,
    int InstallerVer,
    JsonVersionInfo BundleData,
    string Detail = "installed");

public enum InstallInfoStatus
{
    Done,
    InProgress,
    Updating
}