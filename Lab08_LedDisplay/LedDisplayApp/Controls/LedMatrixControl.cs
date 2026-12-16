using System.Windows;
using System.Windows.Media;
using LedDisplayApp.Models;

namespace LedDisplayApp.Controls;

public sealed class LedMatrixControl : FrameworkElement
{
    public static readonly DependencyProperty EngineProperty =
        DependencyProperty.Register(
            nameof(Engine),
            typeof(LedMarqueeEngine),
            typeof(LedMatrixControl),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty FrameVersionProperty =
        DependencyProperty.Register(
            nameof(FrameVersion),
            typeof(int),
            typeof(LedMatrixControl),
            new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.AffectsRender));

    private static readonly Brush BoardBackground = new SolidColorBrush(Color.FromRgb(18, 22, 28));
    private static readonly Brush OffLedBrush = new SolidColorBrush(Color.FromRgb(42, 48, 56));
    private static readonly Brush OnLedBrush = new SolidColorBrush(Color.FromRgb(255, 166, 38));
    private static readonly Brush OnLedGlowBrush = new SolidColorBrush(Color.FromArgb(75, 255, 175, 64));

    public LedMarqueeEngine? Engine
    {
        get => (LedMarqueeEngine?)GetValue(EngineProperty);
        set => SetValue(EngineProperty, value);
    }

    public int FrameVersion
    {
        get => (int)GetValue(FrameVersionProperty);
        set => SetValue(FrameVersionProperty, value);
    }

    protected override void OnRender(DrawingContext drawingContext)
    {
        base.OnRender(drawingContext);

        double width = ActualWidth;
        double height = ActualHeight;
        if (width <= 0 || height <= 0)
        {
            return;
        }

        drawingContext.DrawRoundedRectangle(
            BoardBackground,
            null,
            new Rect(0, 0, width, height),
            8,
            8);

        if (Engine == null)
        {
            return;
        }

        const double padding = 10.0;
        double usableWidth = Math.Max(1.0, width - padding * 2);
        double usableHeight = Math.Max(1.0, height - padding * 2);

        double cellSize = Math.Min(
            usableWidth / LedMarqueeEngine.MatrixWidth,
            usableHeight / LedMarqueeEngine.MatrixHeight);

        double gridWidth = cellSize * LedMarqueeEngine.MatrixWidth;
        double gridHeight = cellSize * LedMarqueeEngine.MatrixHeight;
        double originX = (width - gridWidth) * 0.5;
        double originY = (height - gridHeight) * 0.5;
        double radius = Math.Max(1.5, cellSize * 0.36);

        for (int y = 0; y < LedMarqueeEngine.MatrixHeight; y++)
        {
            double cy = originY + (y + 0.5) * cellSize;
            for (int x = 0; x < LedMarqueeEngine.MatrixWidth; x++)
            {
                double cx = originX + (x + 0.5) * cellSize;
                var center = new Point(cx, cy);

                if (Engine.GetPixel(x, y))
                {
                    drawingContext.DrawEllipse(OnLedGlowBrush, null, center, radius * 1.4, radius * 1.4);
                    drawingContext.DrawEllipse(OnLedBrush, null, center, radius, radius);
                }
                else
                {
                    drawingContext.DrawEllipse(OffLedBrush, null, center, radius * 0.9, radius * 0.9);
                }
            }
        }
    }
}
