using System;
using System.IO;
using System.Text.Json;
using System.Drawing;

namespace AutoAlphaChannel.Config;

public class AppConfig
{
    // === 설정 속성 ===
    public int ColorMode { get; set; } = 0; // 0: Auto, 1: Single, 2: Tolerance
    public string SelectedColorHtml { get; set; } = "#FFFFFF"; // JSON 저장을 위해 HTML 색상 코드 사용
    public int Tolerance { get; set; } = 30;
    public int EdgeErosion { get; set; } = 1;
    public bool SaveCheckSameFolder { get; set; } = true;
    public bool OverwriteOriginal { get; set; } = false; // 덮어쓰기 옵션 (CP-8 대비)

    // === 헬퍼 속성 ===
    [System.Text.Json.Serialization.JsonIgnore]
    public Color SelectedColor
    {
        get
        {
            try { return ColorTranslator.FromHtml(SelectedColorHtml); }
            catch { return Color.White; }
        }
        set { SelectedColorHtml = ColorTranslator.ToHtml(value); }
    }

    // === 로드/저장 로직 ===
    private static string ConfigPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.json");

    public static AppConfig Load()
    {
        try
        {
            if (File.Exists(ConfigPath))
            {
                string json = File.ReadAllText(ConfigPath);
                var config = JsonSerializer.Deserialize<AppConfig>(json);
                return config ?? new AppConfig();
            }
        }
        catch { /* 로드 실패 시 기본값 사용 */ }

        return new AppConfig();
    }

    public void Save()
    {
        try
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(this, options);
            File.WriteAllText(ConfigPath, json);
        }
        catch { /* 저장 실패 무시 */ }
    }
}
