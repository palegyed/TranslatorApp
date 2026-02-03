namespace Backend.Services
{
    public interface ITranslationService
    {
        Task<string> TranslateWithChatGptAsync(string text, string sourceLang, string targetLang);
        Task<string> TranslateWithGoogleUnofficialAsync(string text, string sourceLang, string targetLang);
        Task<string> TranslateWithDeepLAsync(string text, string sourceLang, string targetLang);
        Task<string> TranslateWithMicrosoftAsync(string text, string sourceLang, string targetLang);
    }
}