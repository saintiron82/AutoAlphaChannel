namespace AutoAlphaChannel;

public partial class Form1 : Form
{
    private List<string> selectedFiles = new List<string>();
    private Color selectedColor = Color.White;
    
    public Form1()
    {
        InitializeComponent();
        SetupEventHandlers();
    }

    private void SetupEventHandlers()
    {
        btnSelectFiles.Click += BtnSelectFiles_Click;
        btnProcess.Click += BtnProcess_Click;
        btnPickColor.Click += BtnPickColor_Click;
        cmbColorMode.SelectedIndexChanged += CmbColorMode_SelectedIndexChanged;
        trackTolerance.ValueChanged += TrackTolerance_ValueChanged;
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
        lblFiles.Text = $"파일 목록 ({selectedFiles.Count}개)";
    }

    private void ListFiles_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (listFiles.SelectedIndex >= 0 && listFiles.SelectedIndex < selectedFiles.Count)
        {
            ShowPreview(selectedFiles[listFiles.SelectedIndex]);
        }
    }

    private void ShowPreview(string filePath)
    {
        try
        {
            picPreview.Image?.Dispose();
            using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            picPreview.Image = Image.FromStream(stream);
        }
        catch (Exception ex)
        {
            picPreview.Image = null;
            MessageBox.Show($"이미지 로드 실패: {ex.Message}", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
        // Tolerance 패널: 모든 모드에서 표시 (Auto에서도 가장자리 처리용)
        panelTolerance.Visible = true;
        
        // 색상 선택: Auto 모드가 아닐 때만 활성화
        btnPickColor.Enabled = cmbColorMode.SelectedIndex > 0;
    }

    private void TrackTolerance_ValueChanged(object? sender, EventArgs e)
    {
        lblToleranceValue.Text = trackTolerance.Value.ToString();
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
        progressBar.Maximum = selectedFiles.Count;
        progressBar.Value = 0;

        var mode = (ColorMode)cmbColorMode.SelectedIndex;
        int tolerance = trackTolerance.Value;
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
                        // 처리
                        using var result = AlphaProcessor.ProcessImage(inputPath, mode, selectedColor, tolerance);
                        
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
                $"처리 완료!\n\n✅ 성공: {successCount}개\n❌ 실패: {failCount}개",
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
        }
    }

    private string GetOutputPath(string inputPath)
    {
        string dir = Path.GetDirectoryName(inputPath) ?? "";
        string name = Path.GetFileNameWithoutExtension(inputPath);
        
        // 원본명 + A.png
        return Path.Combine(dir, $"{name}A.png");
    }
}
