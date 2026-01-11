namespace AutoAlphaChannel;

public partial class Form1 : Form
{
    private List<string> selectedFiles = new List<string>();
    private Color selectedColor = Color.White;
    private Bitmap? currentOriginal = null;
    private Config.AppConfig appConfig; // 설정 객체
    
    public Form1()
    {
        InitializeComponent();
        
        // 설정 로드
        appConfig = Config.AppConfig.Load();
        
        SetupEventHandlers();
        ApplyConfigToUI(); // UI에 반영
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
        catch { /* UI 반영 오류 무시 */ }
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
        // ... (나머지 이벤트 핸들러)
        btnProcess.Click += BtnProcess_Click;
        btnPickColor.Click += BtnPickColor_Click;
        btnPreview.Click += BtnPreview_Click;
        cmbColorMode.SelectedIndexChanged += CmbColorMode_SelectedIndexChanged;
        trackTolerance.ValueChanged += TrackTolerance_ValueChanged;
        trackEdgeErosion.ValueChanged += TrackEdgeErosion_ValueChanged;
        listFiles.SelectedIndexChanged += ListFiles_SelectedIndexChanged;
        
        // 드래그 앤 드롭 설정
        listFiles.AllowDrop = true;
        listFiles.DragEnter += ListFiles_DragEnter;
        listFiles.DragDrop += ListFiles_DragDrop;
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
        foreach (var file in files)
        {
            if (!selectedFiles.Contains(file) && IsImageFile(file))
            {
                selectedFiles.Add(file);
                listFiles.Items.Add(Path.GetFileName(file));
            }
        }
        UpdateUI();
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
        
        // 파일 있는데 선택 안됐으면 첫 번째 자동 선택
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
            
            // 파일 스트림으로 로드 (파일 잠금 방지)
            using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            currentOriginal = new Bitmap(Image.FromStream(stream));
            picBefore.Image = new Bitmap(currentOriginal);
        }
        catch (Exception ex)
        {
            currentOriginal = null;
            picBefore.Image = null;
            MessageBox.Show($"이미지 로드 실패: {ex.Message}", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnPreview_Click(object? sender, EventArgs e)
    {
        if (currentOriginal == null)
        {
            MessageBox.Show("먼저 이미지를 선택하세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            this.Cursor = Cursors.WaitCursor;
            
            var mode = (ColorMode)cmbColorMode.SelectedIndex;
            int tolerance = trackTolerance.Value;
            int edgeErosion = trackEdgeErosion.Value;
            
            // 기존 결과 이미지 해제
            picAfter.Image?.Dispose();
            
            // 미리보기 생성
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
        if (e.Data?.GetData(DataFormats.FileDrop) is string[] files)
        {
            AddFiles(files);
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

        // UI 비활성화
        btnProcess.Enabled = false;
        btnSelectFiles.Enabled = false;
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
                        // 처리 (Edge Erosion 포함)
                        using var result = AlphaProcessor.ProcessImage(inputPath, mode, selectedColor, tolerance, edgeErosion);
                        
                        // 출력 파일명: 원본명 + A.png
                        string outputPath = GetOutputPath(inputPath);
                        result.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);
                        successCount++;
                    }
                    catch
                    {
                        failCount++;
                    }

                    // 진행률 업데이트
                    this.Invoke(() =>
                    {
                        progressBar.Value = i + 1;
                    });
                }
            });

            // 완료 메시지
            MessageBox.Show(
                $"처리 완료!\n\n✅ 성공: {successCount}개\n❌ 실패: {failCount}개\n\n설정:\n- 허용치: {tolerance}\n- 가장자리 확장: {edgeErosion}px",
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
            // UI 복원
            btnProcess.Enabled = true;
            btnSelectFiles.Enabled = true;
            btnPreview.Enabled = listFiles.SelectedIndex >= 0;
        }
    }

    private string GetOutputPath(string inputPath)
    {
        string dir = Path.GetDirectoryName(inputPath) ?? "";
        string name = Path.GetFileNameWithoutExtension(inputPath);
        
        return Path.Combine(dir, $"{name}A.png");
    }
}
