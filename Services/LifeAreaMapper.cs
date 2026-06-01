namespace TarologMAUI.Services;

public static class LifeAreaMapper
{
    public static string MapFromQuestion(string question)
    {
        var text = question.ToLowerInvariant();

        if (ContainsAny(text, "любов", "отношен", "брак", "партнёр", "партнер", "свидан"))
            return "relationships";

        if (ContainsAny(text, "карьер", "работ", "бизнес", "деньг", "финанс", "зарплат"))
            return "career";

        if (ContainsAny(text, "здоров", "самочув", "болезн"))
            return "health";

        if (ContainsAny(text, "духов", "смысл", "предназнач", "карм"))
            return "spirituality";

        if (ContainsAny(text, "учёб", "учеб", "экзамен", "обучен"))
            return "learning";

        return "general";
    }

    private static bool ContainsAny(string text, params string[] keywords) =>
        keywords.Any(keyword => text.Contains(keyword, StringComparison.Ordinal));
}
