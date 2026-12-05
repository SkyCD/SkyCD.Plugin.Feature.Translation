using System;

namespace SkyCD.Plugin.Feature.Translation.Exceptions;

internal sealed class TranslationLocalizationException(string detail)
    : InvalidOperationException($"Translation localization error: {detail}.");
