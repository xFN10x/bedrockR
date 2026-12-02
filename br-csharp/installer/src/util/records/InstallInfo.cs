namespace bedrockRInstall.util.records;

public record InstallInfo(DateTime InstallTime, InstallInfoStatus Status, int InstallerVer, JsonVersionInfo BundleData);

public enum InstallInfoStatus
{
    Done,
    InProgress,
    Updating,
}