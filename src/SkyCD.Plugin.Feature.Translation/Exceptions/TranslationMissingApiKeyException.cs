namespace SkyCD.Plugin.Feature.Translation.Exceptions;

internal sealed class TranslationMissingApiKeyException(string provider)
    : TranslationRequestException($"enter an API key for {provider} in Options → Translations");
