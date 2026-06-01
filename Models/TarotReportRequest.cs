using System.Text.Json.Serialization;

namespace TarologMAUI.Models;

public sealed class TarotReportRequest
{
    [JsonPropertyName("spread_type")]
    public string SpreadType { get; set; } = "three_card";

    [JsonPropertyName("life_area")]
    public string LifeArea { get; set; } = "general";

    [JsonPropertyName("interpretation_depth")]
    public string InterpretationDepth { get; set; } = "detailed";

    [JsonPropertyName("language")]
    public string Language { get; set; } = "ru";

    [JsonPropertyName("include_dignities")]
    public bool IncludeDignities { get; set; } = true;
}
