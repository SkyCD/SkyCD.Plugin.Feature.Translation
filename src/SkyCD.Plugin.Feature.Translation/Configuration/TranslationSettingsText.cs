using SkyCD.Plugin.Feature.Translation.Contracts;

namespace SkyCD.Plugin.Feature.Translation.Configuration;

internal static class TranslationSettingsText
{
    private const string Prefix = "plugins." + ITranslator.ProviderId + ".ui.";

    public const string Title = Prefix + "Title";
    public const string Provider = Prefix + "Provider";
    public const string ApiKey = Prefix + "ApiKey";
    public const string Region = Prefix + "Region";
    public const string GoogleSetup = Prefix + "GoogleSetup";
    public const string GoogleSetupLink = Prefix + "GoogleSetupLink";
    public const string GoogleWebSetup = Prefix + "GoogleWebSetup";
    public const string DeepLFreeSetup = Prefix + "DeepLFreeSetup";
    public const string DeepLProSetup = Prefix + "DeepLProSetup";
    public const string DeepLSetupLink = Prefix + "DeepLSetupLink";
    public const string AzureSetup = Prefix + "AzureSetup";
    public const string AzureSetupLink = Prefix + "AzureSetupLink";
    public const string UnavailableAi = Prefix + "UnavailableAi";
    public const string UnavailableAiSetup = Prefix + "UnavailableAiSetup";
    public const string AiBackendSetup = Prefix + "AiBackendSetup";

    public const string TestProvider = Prefix + "TestProvider";
    public const string TestUsage = Prefix + "TestUsage";
    public const string TestRunning = Prefix + "TestRunning";
    public const string TestResultTitle = Prefix + "TestResultTitle";
    public const string TestSucceeded = Prefix + "TestSucceeded";
    public const string TestMissingKey = Prefix + "TestMissingKey";
    public const string TestRejected = Prefix + "TestRejected";
    public const string TestQuota = Prefix + "TestQuota";
    public const string TestNetwork = Prefix + "TestNetwork";
    public const string TestTimeout = Prefix + "TestTimeout";
    public const string TestUnavailable = Prefix + "TestUnavailable";
    public const string TestFailed = Prefix + "TestFailed";
    public const string TestAgentStart = Prefix + "TestAgentStart";
    public const string TestAuthenticationRequired = Prefix + "TestAuthenticationRequired";
    public const string TestEmptyResult = Prefix + "TestEmptyResult";
}
