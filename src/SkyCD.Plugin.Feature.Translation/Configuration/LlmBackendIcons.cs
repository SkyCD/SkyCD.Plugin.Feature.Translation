using System;
using System.Collections.Concurrent;
using System.IO;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media.Imaging;
using SkyCD.Resource.Icons.LlmBackends;

namespace SkyCD.Plugin.Feature.Translation.Configuration;

/// <summary>
/// Renders a packaged local-provider icon for artwork keys such as "llm-backend:ollama".
/// Unknown keys return null so the caller keeps its next fallback.
/// </summary>
internal static class LlmBackendIcons
{
    private const string PackagedIconPrefix = "llm-backend:";

    private static readonly ConcurrentDictionary<string, Bitmap?> Cache = new(StringComparer.Ordinal);

    internal static Control? TryCreate(string? brand)
    {
        if (string.IsNullOrWhiteSpace(brand) ||
            !brand.StartsWith(PackagedIconPrefix, StringComparison.Ordinal))
        {
            return null;
        }

        var bitmap = Cache.GetOrAdd(brand[PackagedIconPrefix.Length..], Load);
        if (bitmap is null)
        {
            return null;
        }

        return new Image { Source = bitmap, VerticalAlignment = VerticalAlignment.Center };
    }

    private static Bitmap? Load(string providerId)
    {
        try
        {
            using var resource = BackendIcons.OpenPng(providerId, 16);
            if (resource is null)
            {
                return null;
            }

            return new Bitmap(resource);
        }
        catch (Exception exception) when (exception is IOException or ArgumentException or NotSupportedException
            or BadImageFormatException or InvalidOperationException)
        {
            return null;
        }
    }
}
