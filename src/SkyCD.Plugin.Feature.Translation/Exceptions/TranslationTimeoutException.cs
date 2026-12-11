using System;

namespace SkyCD.Plugin.Feature.Translation.Exceptions;

internal sealed class TranslationTimeoutException(Exception innerException)
    : TranslationRequestException("the service request timed out", innerException);
