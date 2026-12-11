namespace SkyCD.Plugin.Feature.Translation.Exceptions;

internal sealed class TranslationEmptyResultException()
    : TranslationRequestException("the service returned an empty result");
