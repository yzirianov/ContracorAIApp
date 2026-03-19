namespace ContractorFinder.Services;

public class UserPreferencesService
{
    public string Theme { get; private set; } = "default";
    public string Language { get; private set; } = "en";

    public event Action? OnChange;

    public void Apply(string theme, string language)
    {
        Theme = theme;
        Language = language;
        OnChange?.Invoke();
    }
}
