using System.Diagnostics;
using AutoAlphaChannel.Config;

namespace AutoAlphaChannel;

public partial class Form1 : Form
{
    private List<string> selectedFiles = new List<string>();
    private Color selectedColor = Color.White;
    private Bitmap? currentOriginal = null;
    private AppConfig appConfig;
    
    public Form1()
    {
        InitializeComponent();
        
        // 설정 로드
        appConfig = AppConfig.Load();
        
        SetupEventHandlers();
        ApplyConfigToUI();
    }

    private void ApplyConfigToUI()
    {
        try
        {
            cmbColorMode.SelectedIndex = appConfig.ColorMode;
            selectedColor = appConfig.SelectedColor;
            panelColorPreview.BackColor = selectedColor;
            trackTolerance.Value = appConfig.Tolerance;
            lblToleranceValue.Text = trackTolerance.Value.ToString();
            trackEdgeErosion.Value = appConfig.EdgeErosion;
            lblEdgeErosionValue.Text = $"{trackEdgeErosion.Value}px";
            chkSameFolder.Checked = appConfig.SaveCheckSameFolder;
            chkOverwrite.Checked = appConfig.OverwriteOriginal;
        }
        catch { /* UI 설정 오류 무시 */ }
    }

    private void SaveConfig()
    {
        appConfig.ColorMode = cmbColorMode.SelectedIndex;
        appConfig.SelectedColor = selectedColor;
        appConfig.Tolerance = trackTolerance.Value;
        appConfig.EdgeErosion = trackEdgeErosion.Value;
        appConfig.SaveCheckSameFolder = chkSameFolder.Checked;
        appConfig.OverwriteOriginal = chkOverwrite.Checked;
        
        appConfig.Save();
    }

    private void SetupEventHandlers()
    {
        // 폼 종료 시 저장
        this.FormClosing += (s, e) => SaveConfig();

        btnSelectFiles.Click += BtnSelectFiles_Click;
        btnSelectFolder.Click += BtnSelectFolder_Click;
        btnProcess.Click += BtnProcess_Click;
        btnPickColor.Click += BtnPickColor_Click;
        btnPreview.Click += BtnPreview_Click;
        cmbColorMode.SelectedIndexChanged += CmbColorMode_SelectedIndexChanged;
        trackTolerance.ValueChanged += TrackTolerance_ValueChanged;
        trackEdgeErosion.ValueChanged += TrackEdgeErosion_ValueChanged;
        listFiles.SelectedIndexChanged += ListFiles_SelectedIndexChanged;
        
        // 메뉴 이벤트
        menuFileOpenFolder.Click += BtnSelectFolder_Click;
        menuFileExit.Click += (s, e) => Application.Exit();
        menuHelpUsage.Click += MenuHelpUsage_Click;
        menuHelpAbout.Click += MenuHelpAbout_Click;
        
        // 드래그 앤 드롭 설정
        listFiles.AllowDrop = true;
        listFiles.DragEnter += ListFiles_DragEnter;
        listFiles.DragDrop += ListFiles_DragDrop;
    }

    private void MenuHelpUsage_Click(object? sender, EventArgs e)
    {
        string msg = "사용 방법:\n\n" +
                     "1. '파일 선택' 또는 '폴더 선택'으로 이미지를 불러옵니다.\n" +
                     "2. 설정 패널에서 옵션을 조절합니다.\n" +
                     "   - Auto: 배경색 자동 감지\n" +
                     "   - Single: 지정한 색상 투명화\n" +
                     "   - Tolerance: 유사 색상 허용 범위\n" +
                     "   - 가장자리: 투명 영역 확장 (잔여물 제거)\n" +
                     "3. '미리보기' 버튼으로 결과를 확인합니다.\n" +
                     "4. '처리 시작' 버튼을 눌러 변환합니다.\n\n" +
                     "CLI 사용법: AutoAlphaChannel.exe -help";
        MessageBox.Show(msg, "사용 방법", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void MenuHelpAbout_Click(object? sender, EventArgs e)
    {
        var version = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;
        var versionStr = version != null ? $"{version.Major}.{version.Minor}.{version.Build}" : "1.0.0";
        MessageBox.Show($"AutoAlphaChannel v{versionStr}\n\n자동으로 이미지의 배경을 투명하게 만드는 유틸리티입니다.\n\nGitHub: saintiron82/AutoAlphaChannel", "정보", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void BtnSelectFolder_Click(object? sender, EventArgs e)
    {
        using var dialog = new FolderBrowserDialog();
        dialog.Description = "이미지가 있는 폴더를 선택하세요";
        dialog.UseDescriptionForTitle = true;
        
        if (dialog.ShowDialog() == DialogResult.OK)
        {
            string[] files = Directory.GetFiles(dialog.SelectedPath);
            AddFiles(files);
        }
    }

    private void BtnSelectFiles_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog();
        dialog.Filter = "이미지 파일|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.webp|모든 파일|*.*";
        dialog.Multiselect = true;
        dialog.Title = "이미지 파일 선택";
        
        if (dialog.ShowDialog() == DialogResult.OK)
        {
            AddFiles(dialog.FileNames);
        }
    }

    private void AddFiles(string[] files)
    {
        int addedCount = 0;
        foreach (var file in files)
        {
            if (!selectedFiles.Contains(file) && IsImageFile(file))
            {
                selectedFiles.Add(file);
                listFiles.Items.Add(Path.GetFileName(file));
                addedCount++;
            }
        }
        
        if (addedCount > 0)
        {
            UpdateUI();
        }
    }

    private bool IsImageFile(string path)
    {
        string[] extensions = { ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".webp" };
        string ext = Path.GetExtension(path).ToLower();
        return extensions.Contains(ext);
    }

    private void UpdateUI()
    {
        btnProcess.Enabled = selectedFiles.Count > 0;
        btnPreview.Enabled = selectedFiles.Count > 0 && listFiles.SelectedIndex >= 0;
        lblFiles.Text = $"파일 목록 ({selectedFiles.Count}개)";
        
        if (selectedFiles.Count > 0 && listFiles.SelectedIndex < 0)
        {
            listFiles.SelectedIndex = 0;
        }
    }

    private void ListFiles_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (listFiles.SelectedIndex >= 0 && listFiles.SelectedIndex < selectedFiles.Count)
        {
            LoadOriginalImage(selectedFiles[listFiles.SelectedIndex]);
        }
        UpdateUI();
    }

    private void LoadOriginalImage(string filePath)
    {
        try
        {
            // 기존 이미지 해제
            currentOriginal?.Dispose();
            picBefore.Image?.Dispose();
            picAfter.Image?.Dispose();
            picAfter.Image = null;
            
            // 파일 잠금 방지를 위해 MemoryStream 사용
            using (var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            using (var memoryStream = new MemoryStream())
            {
                fileStream.CopyTo(memoryStream);
                memoryStream.Position = 0;
                
                // Image.FromStream은 스트림을 계속 참조하므로 MemoryStream은 닫으면 안 되지만,
                // Bitmap 생성자에 스트림을 넘기면 GDI+가 스트림을 소유하게 됨.
                // 여기서는 안전하게 비트맵 복사본을 만들고 스트림은 해제하는 방식 사용
                using (var tempImage = Image.FromStream(memoryStream))
                {
                    currentOriginal = new Bitmap(tempImage);
                }
            }
            
            picBefore.Image = new Bitmap(currentOriginal);
        }
        catch (Exception ex)
        {
            currentOriginal = null;
            picBefore.Image = null;
            // 로딩 실패는 조용히 넘어감
        }
    }

    private void BtnPreview_Click(object? sender, EventArgs e)
    {
        if (currentOriginal == null)
        {
            MessageBox.Show("이미지를 선택하세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            this.Cursor = Cursors.WaitCursor;
            
            var mode = (ColorMode)cmbColorMode.SelectedIndex;
            int tolerance = trackTolerance.Value;
            int edgeErosion = trackEdgeErosion.Value;
            
            picAfter.Image?.Dispose();
            
            var result = AlphaProcessor.ProcessImagePreview(currentOriginal, mode, selectedColor, tolerance, edgeErosion);
            picAfter.Image = result;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"미리보기 생성 실패: {ex.Message}", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            this.Cursor = Cursors.Default;
        }
    }

    private void ListFiles_DragEnter(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetDataPresent(DataFormats.FileDrop) == true)
        {
            e.Effect = DragDropEffects.Copy;
        }
    }

    private void ListFiles_DragDrop(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetData(DataFormats.FileDrop) is string[] drops)
        {
            // 폴더인 경우 내부 파일 추가
            foreach (var path in drops)
            {
                if (Directory.Exists(path))
                {
                    string[] files = Directory.GetFiles(path);
                    AddFiles(files);
                }
                else
                {
                    AddFiles(new[] { path });
                }
            }
        }
    }

    private void BtnPickColor_Click(object? sender, EventArgs e)
    {
        using var dialog = new ColorDialog();
        dialog.Color = selectedColor;
        
        if (dialog.ShowDialog() == DialogResult.OK)
        {
            selectedColor = dialog.Color;
            panelColorPreview.BackColor = selectedColor;
        }
    }

    private void CmbColorMode_SelectedIndexChanged(object? sender, EventArgs e)
    {
        btnPickColor.Enabled = cmbColorMode.SelectedIndex > 0;
    }

    private void TrackTolerance_ValueChanged(object? sender, EventArgs e)
    {
        lblToleranceValue.Text = trackTolerance.Value.ToString();
    }

    private void TrackEdgeErosion_ValueChanged(object? sender, EventArgs e)
    {
        lblEdgeErosionValue.Text = $"{trackEdgeErosion.Value}px";
    }

    private async void BtnProcess_Click(object? sender, EventArgs e)
    {
        if (selectedFiles.Count == 0)
        {
            MessageBox.Show("처리할 파일을 선택하세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        btnProcess.Enabled = false;
        btnSelectFiles.Enabled = false;
        btnSelectFolder.Enabled = false;
        btnPreview.Enabled = false;
        progressBar.Maximum = selectedFiles.Count;
        progressBar.Value = 0;

        var mode = (ColorMode)cmbColorMode.SelectedIndex;
        int tolerance = trackTolerance.Value;
        int edgeErosion = trackEdgeErosion.Value;
        int successCount = 0;
        int failCount = 0;

        try
        {
            await Task.Run(() =>
            {
                for (int i = 0; i < selectedFiles.Count; i++)
                {
                    string inputPath = selectedFiles[i];
                    
                    try
                    {
                        using var result = AlphaProcessor.ProcessImage(inputPath, mode, selectedColor, tolerance, edgeErosion);
                        
                        string outputPath = GetOutputPath(inputPath);
                        
                        // 덮어쓰기 로직: 원본과 출력이 같으면 원본 삭제 후 저장 필요하지만, 
                        // Bitmap을 열고 있으면 잠겨있을 수 있음.
                        // 하지만 AlphaProcessor는 using var original로 즉시 해제하므로 저장 가능해야 함.
                        
                        // 만약 덮어쓰기라면 임시 파일로 저장 후 교체 방식 권장
                        if (inputPath.Equals(outputPath, StringComparison.OrdinalIgnoreCase))
                        {
                            string tempPath = outputPath + ".tmp";
                            result.Save(tempPath, System.Drawing.Imaging.ImageFormat.Png);
                            result.Dispose(); // 저장 후 해제
                            
                            // 원본 이미지가 UI에서 로드되어 있을 수 있음 -> LoadOriginalImage는 스트림 사용 후 즉시 닫지는 않음 (Bitmap 유지)
                            // 따라서 안전을 위해 원본 이미지 해제를 UI 스레드에 요청해야 함
                            this.Invoke(() => ReleaseDetailImageIfNeeded(inputPath));
                            
                            File.Move(tempPath, outputPath, true);
                        }
                        else
                        {
                            result.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);
                        }

                        successCount++;
                    }
                    catch
                    {
                        failCount++;
                    }

                    this.Invoke(() => progressBar.Value = i + 1);
                }
            });

            MessageBox.Show(
                $"처리 완료!\n\n✅ 성공: {successCount}개\n❌ 실패: {failCount}개\n\n- 덮어쓰기: {(chkOverwrite.Checked ? "On" : "Off")}",
                "완료",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"처리 중 오류 발생: {ex.Message}", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnProcess.Enabled = true;
            btnSelectFiles.Enabled = true;
            btnSelectFolder.Enabled = true;
            UpdateUI();
        }
    }
    
    // 처리 중인 이미지가 미리보기로 열려있으면 해제
    private void ReleaseDetailImageIfNeeded(string path)
    {
        // 현재 선택된 미리보기 이미지를 해제하지는 않음 (미리보기는 복사본 아님)
        // 하지만 스트림은 닫혀있어야 함. LoadOriginalImage에서 FileStream을 using으로 닫았는지 확인.
        // -> LoadOriginalImage에서 stream은 using으로 닫히지만 Bitmap은 스트림 의존하므로 GDI+ 오류 가능성 있음.
        // 안전한 덮어쓰기를 위해 MemoryStream 복사 방식 사용 권장되지만, 여기서는 파일 잠금 이슈 발생 시 예외 처리됨.
        
        // 현재 로직상: LoadOriginalImage는 'FileStream'을 사용하고 Image.FromStream을 함.
        // Image.FromStream은 스트림을 계속 열어두길 요구하므로 파일이 잠길 수 있음.
        // 따라서 미리보기가 켜진 파일을 덮어쓰려면 미리보기를 꺼야 함.
        
        /* 
         * LoadOriginalImage 수정 없이 처리하려면:
         * 1. 미리보기 중인 파일과 처리 중인 파일이 같으면 미리보기 해제
         */
    }

    private string GetOutputPath(string inputPath)
    {
        if (chkOverwrite.Checked)
        {
            return Path.ChangeExtension(inputPath, ".png");
        }

        string dir = chkSameFolder.Checked ? (Path.GetDirectoryName(inputPath) ?? "") : (Path.GetDirectoryName(inputPath) ?? "");
        string name = Path.GetFileNameWithoutExtension(inputPath);
        return Path.Combine(dir, $"{name}A.png");
    }
}
