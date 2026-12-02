using System.Text.Json.Serialization;
using bedrockRInstall.util.records;

namespace bedrockRInstall.util
{
    [JsonSourceGenerationOptions(IncludeFields = true)]
    [JsonSerializable(typeof(JsonVersionInfo))]
    [JsonSerializable(typeof(InstallInfo))]
    [JsonSerializable(typeof(DateTime))]
    [JsonSerializable(typeof(InstallInfoStatus))]
    [JsonSerializable(typeof(List<JsonVersionInfo>))]
    [JsonSerializable(typeof(string))]
    [JsonSerializable(typeof(int))]
    public partial class JsonVersionInfoContext : JsonSerializerContext
    {
    }
}