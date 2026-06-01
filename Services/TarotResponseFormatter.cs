using System.Text;
using System.Text.Json;

namespace TarologMAUI.Services;

public static class TarotResponseFormatter
{
    private static readonly HashSet<string> PreferredKeys = new(StringComparer.OrdinalIgnoreCase)
    {
        "synthesis",
        "summary",
        "interpretation",
        "message",
        "advice",
        "guidance",
        "meaning",
        "description",
        "text",
        "insight",
        "overall",
        "conclusion"
    };

    private static readonly HashSet<string> CardKeys = new(StringComparer.OrdinalIgnoreCase)
    {
        "name",
        "card_name",
        "title",
        "position",
        "position_name",
        "orientation",
        "is_reversed"
    };

    public static string Format(string userQuestion, string json)
    {
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;

        if (root.ValueKind == JsonValueKind.Object &&
            root.TryGetProperty("data", out var dataElement))
            root = dataElement;

        var builder = new StringBuilder();
        builder.AppendLine("🔮 Расклад «Прошлое — Настоящее — Будущее»");
        builder.AppendLine();
        builder.AppendLine($"Ваш вопрос: {userQuestion.Trim()}");
        builder.AppendLine();

        var sections = ExtractSections(root);
        if (sections.Count > 0)
        {
            foreach (var section in sections)
            {
                builder.AppendLine(section);
                builder.AppendLine();
            }
        }
        else
        {
            var fallback = ExtractReadableText(root, depth: 0);
            if (string.IsNullOrWhiteSpace(fallback))
                fallback = "Карты выпали, но сервер не вернул текстовую интерпретацию. Попробуйте задать вопрос иначе.";

            builder.AppendLine(fallback);
        }

        return builder.ToString().TrimEnd();
    }

    private static List<string> ExtractSections(JsonElement root)
    {
        var sections = new List<string>();

        if (TryGetCardsArray(root, out var cards))
        {
            var index = 1;
            foreach (var card in cards.EnumerateArray())
            {
                var block = FormatCard(card, index++);
                if (!string.IsNullOrWhiteSpace(block))
                    sections.Add(block);
            }
        }

        foreach (var key in PreferredKeys)
        {
            if (TryGetStringProperty(root, key, out var value))
                sections.Add($"✨ {Capitalize(key)}:\n{value}");
        }

        return sections;
    }

    private static string FormatCard(JsonElement card, int index)
    {
        var name = GetFirstString(card, "name", "card_name", "title") ?? $"Карта {index}";
        var position = GetFirstString(card, "position", "position_name", "label");
        var orientation = card.TryGetProperty("is_reversed", out var reversed) && reversed.ValueKind == JsonValueKind.True
            ? "перевёрнутая"
            : GetFirstString(card, "orientation");

        var interpretation = GetFirstString(card,
            "interpretation",
            "meaning",
            "description",
            "text",
            "message",
            "advice");

        var builder = new StringBuilder();
        builder.Append($"🃏 {index}. {name}");
        if (!string.IsNullOrWhiteSpace(position))
            builder.Append($" ({position})");
        if (!string.IsNullOrWhiteSpace(orientation))
            builder.Append($" — {orientation}");
        builder.AppendLine();

        if (!string.IsNullOrWhiteSpace(interpretation))
            builder.AppendLine(interpretation);

        return builder.ToString().TrimEnd();
    }

    private static bool TryGetCardsArray(JsonElement root, out JsonElement cards)
    {
        cards = default;

        if (root.TryGetProperty("cards", out var direct) && direct.ValueKind == JsonValueKind.Array)
        {
            cards = direct;
            return true;
        }

        if (root.TryGetProperty("spread", out var spread) &&
            spread.TryGetProperty("cards", out var nested) &&
            nested.ValueKind == JsonValueKind.Array)
        {
            cards = nested;
            return true;
        }

        if (root.TryGetProperty("positions", out var positions) && positions.ValueKind == JsonValueKind.Array)
        {
            cards = positions;
            return true;
        }

        return false;
    }

    private static string ExtractReadableText(JsonElement element, int depth)
    {
        var builder = new StringBuilder();

        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                foreach (var property in element.EnumerateObject())
                {
                    if (CardKeys.Contains(property.Name) && depth > 0)
                        continue;

                    if (property.Value.ValueKind is JsonValueKind.String or JsonValueKind.Number or JsonValueKind.True or JsonValueKind.False)
                    {
                        if (PreferredKeys.Contains(property.Name) || depth == 0)
                        {
                            var line = $"{Capitalize(property.Name)}: {property.Value}";
                            builder.AppendLine(line);
                        }
                    }
                    else
                    {
                        var nested = ExtractReadableText(property.Value, depth + 1);
                        if (!string.IsNullOrWhiteSpace(nested))
                            builder.AppendLine(nested);
                    }
                }
                break;

            case JsonValueKind.Array:
                foreach (var item in element.EnumerateArray())
                {
                    var nested = ExtractReadableText(item, depth + 1);
                    if (!string.IsNullOrWhiteSpace(nested))
                        builder.AppendLine(nested);
                }
                break;

            case JsonValueKind.String:
                return element.GetString() ?? string.Empty;
        }

        return builder.ToString().Trim();
    }

    private static string? GetFirstString(JsonElement element, params string[] names)
    {
        foreach (var name in names)
        {
            if (TryGetStringProperty(element, name, out var value))
                return value;
        }

        return null;
    }

    private static bool TryGetStringProperty(JsonElement element, string name, out string value)
    {
        value = string.Empty;
        if (!element.TryGetProperty(name, out var property))
            return false;

        value = property.ValueKind switch
        {
            JsonValueKind.String => property.GetString() ?? string.Empty,
            JsonValueKind.Number => property.ToString(),
            JsonValueKind.True => "да",
            JsonValueKind.False => "нет",
            _ => string.Empty
        };

        return !string.IsNullOrWhiteSpace(value);
    }

    private static string Capitalize(string input) =>
        string.IsNullOrEmpty(input) ? input : char.ToUpper(input[0]) + input[1..];
}
