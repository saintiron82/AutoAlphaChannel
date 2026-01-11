using System;
using System.Drawing;
using System.IO;
using AutoAlphaChannel.Config;

namespace AutoAlphaChannel;

public class BatchProcessor
{
    public static void Run(string[] args)
    {
        // 1. 인자 파싱
        var options = ParseArguments(args);
        
        if (options.ShowHelp)
        {
            ShowHelp();
            return;
        }

        if (string.IsNullOrEmpty(options.InputPath))
        {
            Console.WriteLine("Error: Input path is required. Use -input <path>");
            return;
        }

        // 2. 파일 목록 수집
        var files = GetFiles(options.InputPath);
        if (files.Count == 0)
        {
            Console.WriteLine($"No image files found in: {options.InputPath}");
            return;
        }

        Console.WriteLine($"Found {files.Count} files. Starting processing...");
        
        // 3. 처리
        int success = 0;
        int fail = 0;

        foreach (var file in files)
        {
            try
            {
                Console.Write($"Processing {Path.GetFileName(file)}... ");
                
                // 색상 파싱
                Color targetColor = Color.White;
                try { targetColor = ColorTranslator.FromHtml(options.ColorHex); } catch { }

                using var result = AlphaProcessor.ProcessImage(
                    file, 
                    (ColorMode)options.Mode, 
                    targetColor, 
                    options.Tolerance, 
                    options.EdgeErosion
                );

                string outputPath = GetOutputPath(file, options);
                
                // 덮어쓰기 로직
                if (file.Equals(outputPath, StringComparison.OrdinalIgnoreCase))
                {
                    string temp = outputPath + ".tmp";
                    result.Save(temp, System.Drawing.Imaging.ImageFormat.Png);
                    result.Dispose();
                    File.Move(temp, outputPath, true);
                }
                else
                {
                    result.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);
                }

                Console.WriteLine("OK");
                success++;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed: {ex.Message}");
                fail++;
            }
        }

        Console.WriteLine($"Done. Success: {success}, Failed: {fail}");
    }

    private static BatchOptions ParseArguments(string[] args)
    {
        var config = AppConfig.Load(); // 기본값은 Config에서 로드
        var options = new BatchOptions
        {
            Mode = config.ColorMode,
            ColorHex = config.SelectedColorHtml,
            Tolerance = config.Tolerance,
            EdgeErosion = config.EdgeErosion,
            Overwrite = config.OverwriteOriginal,
            SameFolder = config.SaveCheckSameFolder
        };

        for (int i = 0; i < args.Length; i++)
        {
            string arg = args[i].ToLower();
            
            if (arg == "-help" || arg == "--help" || arg == "/?") { options.ShowHelp = true; return options; }
            
            if (i + 1 < args.Length)
            {
                if (arg == "-input" || arg == "-i") options.InputPath = args[++i];
                else if (arg == "-output" || arg == "-o") options.OutputPath = args[++i]; // 폴더 지정 시 사용
                else if (arg == "-mode") options.Mode = int.Parse(args[++i]);
                else if (arg == "-color") options.ColorHex = args[++i];
                else if (arg == "-tolerance") options.Tolerance = int.Parse(args[++i]);
                else if (arg == "-erosion") options.EdgeErosion = int.Parse(args[++i]);
            }
            
            if (arg == "-overwrite") options.Overwrite = true;
        }

        return options;
    }

    private static List<string> GetFiles(string path)
    {
        var files = new List<string>();
        if (File.Exists(path))
        {
            files.Add(path);
        }
        else if (Directory.Exists(path))
        {
            string[] exts = { ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".webp" };
            foreach (var file in Directory.GetFiles(path))
            {
                if (exts.Contains(Path.GetExtension(file).ToLower()))
                    files.Add(file);
            }
        }
        return files;
    }

    private static string GetOutputPath(string input, BatchOptions options)
    {
        if (options.Overwrite) return Path.ChangeExtension(input, ".png");
        
        string dir = options.SameFolder ? Path.GetDirectoryName(input) : (options.OutputPath ?? Path.GetDirectoryName(input));
        string name = Path.GetFileNameWithoutExtension(input);
        return Path.Combine(dir ?? "", $"{name}A.png");
    }

    private static void ShowHelp()
    {
        Console.WriteLine("AutoAlphaChannel CLI Mode");
        Console.WriteLine("Usage: AutoAlphaChannel.exe -input <path> [options]");
        Console.WriteLine("");
        Console.WriteLine("Options:");
        Console.WriteLine("  -input, -i <path>      Input file or folder path");
        Console.WriteLine("  -mode <0-3>            0:Auto, 1:Single, 3:Tolerance");
        Console.WriteLine("  -color <hex>           Target color (e.g. #FFFFFF)");
        Console.WriteLine("  -tolerance <0-100>     Color tolerance");
        Console.WriteLine("  -erosion <0-10>        Edge erosion pixels");
        Console.WriteLine("  -overwrite             Overwrite original files (save as png)");
        Console.WriteLine("  -output <path>         Endpoint folder (if input is folder)");
    }

    class BatchOptions
    {
        public bool ShowHelp { get; set; }
        public string InputPath { get; set; }
        public string OutputPath { get; set; }
        public int Mode { get; set; }
        public string ColorHex { get; set; }
        public int Tolerance { get; set; }
        public int EdgeErosion { get; set; }
        public bool Overwrite { get; set; }
        public bool SameFolder { get; set; }
    }
}
