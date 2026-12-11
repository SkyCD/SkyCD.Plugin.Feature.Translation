using System;

namespace SkyCD.Plugin.Feature.Translation.Exceptions;

internal sealed class TranslationServiceFailureException(Exception innerException)
    : TranslationRequestException("the service request did not complete successfully", innerException);
