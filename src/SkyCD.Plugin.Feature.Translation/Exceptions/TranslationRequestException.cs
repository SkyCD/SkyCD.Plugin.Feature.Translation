using System;

namespace SkyCD.Plugin.Feature.Translation.Exceptions;

internal abstract class TranslationRequestException(string reason, Exception? inner = null)
    : InvalidOperationException($"Translation failed: {reason}", inner);
