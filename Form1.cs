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
            // 기존 이미지 해제
            picPreview.Image?.Dispose();
            
            // 파일 스트림으로 로드 (파일 잠금 방지)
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
        // Tolerance 패널: Multi, Tolerance 모드에서만 표시
        panelTolerance.Visible = cmbColorMode.SelectedIndex >= 2;
        
        // 색상 선택: Auto 모드가 아닐 때만 활성화
        btnPickColor.Enabled = cmbColorMode.SelectedIndex > 0;
    }

    private void TrackTolerance_ValueChanged(object? sender, EventArgs e)
    {
        lblToleranceValue.Text = trackTolerance.Value.ToString();
    }

    private void BtnProcess_Click(object? sender, EventArgs e)
    {
        // CP-4~6에서 구현 예정
        MessageBox.Show($"{selectedFiles.Count}개 파일 처리 준비 완료\n모드: {cmbColorMode.SelectedItem}\n색상: {selectedColor}\nTolerance: {trackTolerance.Value}",
            "처리 시작", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
