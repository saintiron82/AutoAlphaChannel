using System.Drawing.Imaging;

namespace AutoAlphaChannel;

/// <summary>
/// 알파 채널 처리 핵심 로직
/// </summary>
public static class AlphaProcessor
{
    /// <summary>
    /// 이미지에 알파 채널이 있는지 확인
    /// </summary>
    public static bool HasAlphaChannel(Image image)
    {
        // PixelFormat에 Alpha가 포함되어 있는지 확인
        return image.PixelFormat.HasFlag(PixelFormat.Alpha) ||
               image.PixelFormat == PixelFormat.Format32bppArgb ||
               image.PixelFormat == PixelFormat.Format32bppPArgb;
    }

    /// <summary>
    /// 이미지를 32bpp ARGB로 변환 (알파 채널 추가)
    /// </summary>
    public static Bitmap ConvertToArgb(Image source)
    {
        var result = new Bitmap(source.Width, source.Height, PixelFormat.Format32bppArgb);
        
        using (var g = Graphics.FromImage(result))
        {
            g.DrawImage(source, 0, 0, source.Width, source.Height);
        }
        
        return result;
    }

    /// <summary>
    /// 자동 배경색 감지 (4 코너 분석)
    /// </summary>
    public static Color DetectBackgroundColor(Bitmap bitmap)
    {
        // 4개 코너의 색상 수집
        var corners = new[]
        {
            bitmap.GetPixel(0, 0),
            bitmap.GetPixel(bitmap.Width - 1, 0),
            bitmap.GetPixel(0, bitmap.Height - 1),
            bitmap.GetPixel(bitmap.Width - 1, bitmap.Height - 1)
        };

        // 가장 많은 색상 반환 (간단한 투표 방식)
        var colorCounts = corners
            .GroupBy(c => c.ToArgb())
            .OrderByDescending(g => g.Count())
            .First();

        return Color.FromArgb(colorCounts.Key);
    }

    /// <summary>
    /// 특정 색상을 투명하게 만들기
    /// </summary>
    public static Bitmap MakeTransparent(Bitmap source, Color targetColor, int tolerance = 0)
    {
        var result = new Bitmap(source.Width, source.Height, PixelFormat.Format32bppArgb);
        
        for (int y = 0; y < source.Height; y++)
        {
            for (int x = 0; x < source.Width; x++)
            {
                Color pixel = source.GetPixel(x, y);
                
                if (IsColorMatch(pixel, targetColor, tolerance))
                {
                    // 투명하게
                    result.SetPixel(x, y, Color.FromArgb(0, pixel.R, pixel.G, pixel.B));
                }
                else
                {
                    // 원본 유지 (완전 불투명)
                    result.SetPixel(x, y, Color.FromArgb(255, pixel.R, pixel.G, pixel.B));
                }
            }
        }
        
        return result;
    }

    /// <summary>
    /// 복수 색상을 투명하게 만들기
    /// </summary>
    public static Bitmap MakeTransparentMulti(Bitmap source, Color[] targetColors, int tolerance = 0)
    {
        var result = new Bitmap(source.Width, source.Height, PixelFormat.Format32bppArgb);
        
        for (int y = 0; y < source.Height; y++)
        {
            for (int x = 0; x < source.Width; x++)
            {
                Color pixel = source.GetPixel(x, y);
                bool shouldTransparent = targetColors.Any(tc => IsColorMatch(pixel, tc, tolerance));
                
                if (shouldTransparent)
                {
                    result.SetPixel(x, y, Color.FromArgb(0, pixel.R, pixel.G, pixel.B));
                }
                else
                {
                    result.SetPixel(x, y, Color.FromArgb(255, pixel.R, pixel.G, pixel.B));
                }
            }
        }
        
        return result;
    }

    /// <summary>
    /// 색상 일치 여부 확인 (tolerance 고려)
    /// </summary>
    private static bool IsColorMatch(Color c1, Color c2, int tolerance)
    {
        return Math.Abs(c1.R - c2.R) <= tolerance &&
               Math.Abs(c1.G - c2.G) <= tolerance &&
               Math.Abs(c1.B - c2.B) <= tolerance;
    }

    /// <summary>
    /// 이미지 처리 메인 함수
    /// </summary>
    public static Bitmap ProcessImage(string filePath, ColorMode mode, Color selectedColor, int tolerance)
    {
        using var original = new Bitmap(filePath);
        Bitmap argbImage = ConvertToArgb(original);
        
        switch (mode)
        {
            case ColorMode.Auto:
                var bgColor = DetectBackgroundColor(argbImage);
                return MakeTransparent(argbImage, bgColor, tolerance);
                
            case ColorMode.Single:
                return MakeTransparent(argbImage, selectedColor, tolerance);
                
            case ColorMode.Multi:
                // Multi 모드는 추후 확장 (현재는 Single과 동일)
                return MakeTransparent(argbImage, selectedColor, tolerance);
                
            case ColorMode.Tolerance:
                return MakeTransparent(argbImage, selectedColor, tolerance);
                
            default:
                return argbImage;
        }
    }
}

/// <summary>
/// 색상 모드 열거형
/// </summary>
public enum ColorMode
{
    Auto = 0,
    Single = 1,
    Multi = 2,
    Tolerance = 3
}
