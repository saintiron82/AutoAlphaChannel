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
    /// 자동 배경색 감지 (4 코너 + 가장자리 샘플링)
    /// </summary>
    public static Color DetectBackgroundColor(Bitmap bitmap)
    {
        var edgeColors = new List<Color>();
        
        // 4개 코너
        edgeColors.Add(bitmap.GetPixel(0, 0));
        edgeColors.Add(bitmap.GetPixel(bitmap.Width - 1, 0));
        edgeColors.Add(bitmap.GetPixel(0, bitmap.Height - 1));
        edgeColors.Add(bitmap.GetPixel(bitmap.Width - 1, bitmap.Height - 1));
        
        // 가장자리 중간점도 추가 (더 정확한 감지)
        edgeColors.Add(bitmap.GetPixel(bitmap.Width / 2, 0));
        edgeColors.Add(bitmap.GetPixel(bitmap.Width / 2, bitmap.Height - 1));
        edgeColors.Add(bitmap.GetPixel(0, bitmap.Height / 2));
        edgeColors.Add(bitmap.GetPixel(bitmap.Width - 1, bitmap.Height / 2));

        // 가장 많은 색상 반환
        var colorCounts = edgeColors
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
    /// Edge Erosion - 투명 영역을 확장하여 가장자리 잔여물 제거
    /// </summary>
    public static Bitmap ApplyEdgeErosion(Bitmap source, int erosionPixels)
    {
        if (erosionPixels <= 0) return source;
        
        var result = new Bitmap(source.Width, source.Height, PixelFormat.Format32bppArgb);
        
        // 먼저 원본 복사
        using (var g = Graphics.FromImage(result))
        {
            g.DrawImage(source, 0, 0);
        }
        
        // 불투명 픽셀 중 투명 픽셀과 인접한 것들을 erosionPixels만큼 투명화
        for (int iteration = 0; iteration < erosionPixels; iteration++)
        {
            var temp = new Bitmap(result.Width, result.Height, PixelFormat.Format32bppArgb);
            
            for (int y = 0; y < result.Height; y++)
            {
                for (int x = 0; x < result.Width; x++)
                {
                    Color pixel = result.GetPixel(x, y);
                    
                    // 이미 투명하면 그대로
                    if (pixel.A == 0)
                    {
                        temp.SetPixel(x, y, pixel);
                        continue;
                    }
                    
                    // 주변에 투명 픽셀이 있으면 이 픽셀도 투명화
                    if (HasTransparentNeighbor(result, x, y))
                    {
                        temp.SetPixel(x, y, Color.FromArgb(0, pixel.R, pixel.G, pixel.B));
                    }
                    else
                    {
                        temp.SetPixel(x, y, pixel);
                    }
                }
            }
            
            result.Dispose();
            result = temp;
        }
        
        return result;
    }

    /// <summary>
    /// 주변에 투명 픽셀이 있는지 확인
    /// </summary>
    private static bool HasTransparentNeighbor(Bitmap bitmap, int x, int y)
    {
        int[] dx = { -1, 0, 1, -1, 1, -1, 0, 1 };
        int[] dy = { -1, -1, -1, 0, 0, 1, 1, 1 };
        
        for (int i = 0; i < 8; i++)
        {
            int nx = x + dx[i];
            int ny = y + dy[i];
            
            if (nx >= 0 && nx < bitmap.Width && ny >= 0 && ny < bitmap.Height)
            {
                if (bitmap.GetPixel(nx, ny).A == 0)
                {
                    return true;
                }
            }
        }
        
        return false;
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
    /// 이미지 처리 메인 함수 (Edge Erosion 포함)
    /// </summary>
    public static Bitmap ProcessImage(string filePath, ColorMode mode, Color selectedColor, int tolerance, int edgeErosion = 0)
    {
        using var original = new Bitmap(filePath);
        Bitmap argbImage = ConvertToArgb(original);
        
        Bitmap transparentImage;
        
        switch (mode)
        {
            case ColorMode.Auto:
                var bgColor = DetectBackgroundColor(argbImage);
                transparentImage = MakeTransparent(argbImage, bgColor, tolerance);
                break;
                
            case ColorMode.Single:
            case ColorMode.Multi:
            case ColorMode.Tolerance:
                transparentImage = MakeTransparent(argbImage, selectedColor, tolerance);
                break;
                
            default:
                transparentImage = argbImage;
                break;
        }
        
        // Edge Erosion 적용
        if (edgeErosion > 0)
        {
            var eroded = ApplyEdgeErosion(transparentImage, edgeErosion);
            transparentImage.Dispose();
            return eroded;
        }
        
        return transparentImage;
    }
    
    /// <summary>
    /// 미리보기용 처리 (Bitmap 입력)
    /// </summary>
    public static Bitmap ProcessImagePreview(Bitmap original, ColorMode mode, Color selectedColor, int tolerance, int edgeErosion = 0)
    {
        Bitmap argbImage = ConvertToArgb(original);
        
        Bitmap transparentImage;
        
        switch (mode)
        {
            case ColorMode.Auto:
                var bgColor = DetectBackgroundColor(argbImage);
                transparentImage = MakeTransparent(argbImage, bgColor, tolerance);
                break;
                
            default:
                transparentImage = MakeTransparent(argbImage, selectedColor, tolerance);
                break;
        }
        
        if (edgeErosion > 0)
        {
            var eroded = ApplyEdgeErosion(transparentImage, edgeErosion);
            transparentImage.Dispose();
            return eroded;
        }
        
        return transparentImage;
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
