namespace bedrockRInstall.util.records;

public record InstallInfo(DateTime installTime, InstallInfoStatus status, int installerVer, JsonVersionInfo bundleData);

public enum InstallInfoStatus
{
    Done,
    InProgress,
    Updating,
}