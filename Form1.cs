namespace AutoAlphaChannel;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
        SetupEventHandlers();
    }

    private void SetupEventHandlers()
    {
        btnSelectFiles.Click += BtnSelectFiles_Click;
        btnProcess.Click += BtnProcess_Click;
        cmbColorMode.SelectedIndexChanged += CmbColorMode_SelectedIndexChanged;
        
        // 드래그 앤 드롭 설정
        listFiles.AllowDrop = true;
        listFiles.DragEnter += ListFiles_DragEnter;
        listFiles.DragDrop += ListFiles_DragDrop;
    }

    private void BtnSelectFiles_Click(object? sender, EventArgs e)
    {
        // CP-3에서 구현 예정
    }

    private void BtnProcess_Click(object? sender, EventArgs e)
    {
        // CP-4~6에서 구현 예정
    }

    private void CmbColorMode_SelectedIndexChanged(object? sender, EventArgs e)
    {
        // Tolerance 패널 표시/숨김
        panelTolerance.Visible = cmbColorMode.SelectedIndex >= 2; // Multi, Tolerance 모드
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
        // CP-3에서 구현 예정
    }
}
