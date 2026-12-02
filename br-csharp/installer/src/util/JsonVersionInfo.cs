using System.Text.Json.Serialization;

namespace bedrockRInstall.util
{
    public class JsonVersionInfo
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

        public override bool Equals(object? obj)
        {
            if (obj is JsonVersionInfo info)
                return Version.Equals(info?.Version);
            return base.Equals(obj);
        }
    }
}