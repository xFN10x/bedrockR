using System.Text.Json.Serialization;

namespace bedrockRInstall.util.records;

public record JsonVersionInfo
{
    [JsonPropertyName("installerVer")] public required int InstallerVersion;

    [JsonPropertyName("jdkLevel")] public required int JdkLevel;

    [JsonPropertyName("numVer")] public required int NumericVersion;

    [JsonPropertyName("winVer")] public required string SemVersion;

    [JsonPropertyName("version")] public required string Version;
}