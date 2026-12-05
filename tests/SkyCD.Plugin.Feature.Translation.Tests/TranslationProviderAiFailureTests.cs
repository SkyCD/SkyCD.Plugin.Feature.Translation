using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.Plugin.Feature.Translation.Configuration;
using SkyCD.SDK.Capabilities.AiText;
using Xunit;

namespace SkyCD.Plugin.Feature.Translation.Tests;

/// <summary>Issue #2563: the Translation test reports why an AI backend failed, not just that it did.</summary>
public sealed class TranslationProviderAiFailureTests
{
    [Theory]
    [InlineData(AiTextFailureKind.AgentNotStarted, TranslationSettingsText.TestAgentStart)]
    [InlineData(AiTextFailureKind.AuthenticationRequired, TranslationSettingsText.TestAuthenticationRequired)]
    [InlineData(AiTextFailureKind.TimedOut, TranslationSettingsText.TestTimeout)]
    [InlineData(AiTextFailureKind.TargetUnavailable, TranslationSettingsText.TestUnavailable)]
    [InlineData(AiTextFailureKind.EmptyResult, TranslationSettingsText.TestEmptyResult)]
    [InlineData(AiTextFailureKind.NetworkUnreachable, TranslationSettingsText.TestNetwork)]
    [InlineData(AiTextFailureKind.RateLimited, TranslationSettingsText.TestQuota)]
    [InlineData(AiTextFailureKind.RequestRejected, TranslationSettingsText.TestRejected)]
    [InlineData(AiTextFailureKind.Unknown, TranslationSettingsText.TestFailed)]
    public async Task AiFailuresReturnActionableFeedback(AiTextFailureKind kind, string expected)
    {
        Assert.Equal(expected, await TranslationProviderTest.RunAsync(Settings(), new FailingAi(kind),
            CancellationToken.None));
    }

    [Fact]
    public async Task AiEmptyResponseReturnsActionableFeedback()
    {
        Assert.Equal(TranslationSettingsText.TestEmptyResult,
            await TranslationProviderTest.RunAsync(Settings(), new EmptyAi(), CancellationToken.None));
    }

    private static Dictionary<string, string?> Settings() =>
        new() { ["backend"] = "ai:plugin/model" };

    private sealed class FailingAi(AiTextFailureKind kind) : IAiTextGenerationApi
    {
        public IReadOnlyList<AiTextTarget> GetTargets() => [new("plugin/model", "Test model", "Local")];

        public Task<string> GenerateTextAsync(AiTextRequest request, CancellationToken cancellationToken = default) =>
            Task.FromException<string>(new AiTextGenerationException(kind, "safe reason"));
    }

    private sealed class EmptyAi : IAiTextGenerationApi
    {
        public IReadOnlyList<AiTextTarget> GetTargets() => [new("plugin/model", "Test model", "Local")];

        public Task<string> GenerateTextAsync(AiTextRequest request, CancellationToken cancellationToken = default) =>
            Task.FromResult("   ");
    }
}
