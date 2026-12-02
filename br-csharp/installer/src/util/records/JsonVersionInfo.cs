using System.Text.Json.Serialization;

namespace bedrockRInstall.util.records
{
    public record JsonVersionInfo
    {

        [JsonPropertyName("version")]
        public required string Version;
        [JsonPropertyName("numVer")]
        public required int NumericVersion;
        [JsonPropertyName("winVer")]
        public required string SemVersion;
        [JsonPropertyName("jdkLevel")]
        public required int JdkLevel;
        [JsonPropertyName("installerVer")]
        public required int InstallerVersion;
    }
}