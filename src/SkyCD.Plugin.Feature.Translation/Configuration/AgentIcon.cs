using System;
using System.Collections.Generic;
using System.IO;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace SkyCD.Plugin.Feature.Translation.Configuration;

/// <summary>
/// Renders a provider-supplied monochrome glyph (for example an ACP agent registry icon)
/// in the theme foreground. Anything unusable falls back to the neutral glyph.
/// </summary>
internal static class AgentIcon
{
    private const int MaxPaths = 32;

    internal static Control? TryCreate(IReadOnlyList<string>? paths)
    {
        if (paths is null || paths.Count == 0)
        {
            return null;
        }

        var image = new Image { VerticalAlignment = VerticalAlignment.Center };
        var foreground = image.GetResourceObservable("ThemeForegroundBrush");
        var drawing = new DrawingGroup();
        var taken = 0;
        foreach (var path in paths)
        {
            if (taken >= MaxPaths || string.IsNullOrWhiteSpace(path))
            {
                continue;
            }

            Geometry geometry;
            try
            {
                geometry = StreamGeometry.Parse(path);
            }
            catch (Exception exception) when (exception is FormatException or ArgumentException
                or InvalidOperationException or InvalidDataException)
            {
                // Unparseable data and a missing render platform both keep the neutral glyph.
                return null;
            }

            var layer = new GeometryDrawing { Geometry = geometry };
            layer.Bind(GeometryDrawing.BrushProperty, foreground);
            drawing.Children.Add(layer);
            taken++;
        }

        if (taken == 0)
        {
            return null;
        }

        image.Source = new DrawingImage { Drawing = drawing };
        return image;
    }
}
