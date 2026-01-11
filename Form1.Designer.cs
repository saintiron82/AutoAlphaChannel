namespace AutoAlphaChannel;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1000, 700);
        this.Text = "AutoAlphaChannel - 알파 채널 자동 추가";
        this.MinimumSize = new System.Drawing.Size(900, 600);
        
        // === 왼쪽 패널: 파일 목록 ===
        panelLeft = new Panel();
        panelLeft.Dock = DockStyle.Left;
        panelLeft.Width = 280;
        panelLeft.Padding = new Padding(10);
        
        lblFiles = new Label();
        lblFiles.Text = "파일 목록 (드래그 앤 드롭 가능)";
        lblFiles.Dock = DockStyle.Top;
        lblFiles.Height = 25;
        
        listFiles = new ListBox();
        listFiles.Dock = DockStyle.Fill;
        listFiles.SelectionMode = SelectionMode.MultiExtended;
        
        btnSelectFiles = new Button();
        btnSelectFiles.Text = "📁 파일 선택...";
        btnSelectFiles.Dock = DockStyle.Bottom;
        btnSelectFiles.Height = 35;
        
        panelLeft.Controls.Add(listFiles);
        panelLeft.Controls.Add(lblFiles);
        panelLeft.Controls.Add(btnSelectFiles);
        
        // === 오른쪽 패널 ===
        panelRight = new Panel();
        panelRight.Dock = DockStyle.Fill;
        panelRight.Padding = new Padding(10);
        
        // 옵션 그룹 (더 크게)
        grpOptions = new GroupBox();
        grpOptions.Text = "옵션";
        grpOptions.Dock = DockStyle.Top;
        grpOptions.Height = 220;
        grpOptions.Padding = new Padding(10);
        
        // 색상 모드 선택
        lblColorMode = new Label();
        lblColorMode.Text = "색상 모드:";
        lblColorMode.Location = new Point(15, 25);
        lblColorMode.Size = new Size(80, 23);
        
        cmbColorMode = new ComboBox();
        cmbColorMode.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbColorMode.Items.AddRange(new object[] { "Auto (자동 감지)", "Single (단일 색상)", "Multi (복수 색상)", "Tolerance (유사 색상)" });
        cmbColorMode.SelectedIndex = 0;
        cmbColorMode.Location = new Point(100, 22);
        cmbColorMode.Size = new Size(200, 23);
        
        // 색상 선택 버튼
        lblColor = new Label();
        lblColor.Text = "배경 색상:";
        lblColor.Location = new Point(15, 55);
        lblColor.Size = new Size(80, 23);
        
        btnPickColor = new Button();
        btnPickColor.Text = "색상 선택";
        btnPickColor.Location = new Point(100, 52);
        btnPickColor.Size = new Size(100, 25);
        btnPickColor.Enabled = false;
        
        panelColorPreview = new Panel();
        panelColorPreview.BackColor = Color.White;
        panelColorPreview.BorderStyle = BorderStyle.FixedSingle;
        panelColorPreview.Location = new Point(210, 52);
        panelColorPreview.Size = new Size(30, 25);
        
        // Tolerance 설정
        lblTolerance = new Label();
        lblTolerance.Text = "색상 허용치:";
        lblTolerance.Location = new Point(15, 90);
        lblTolerance.Size = new Size(80, 23);
        
        trackTolerance = new TrackBar();
        trackTolerance.Minimum = 0;
        trackTolerance.Maximum = 100;
        trackTolerance.Value = 20;
        trackTolerance.Location = new Point(100, 85);
        trackTolerance.Size = new Size(180, 30);
        
        lblToleranceValue = new Label();
        lblToleranceValue.Text = "20";
        lblToleranceValue.Location = new Point(285, 90);
        lblToleranceValue.Size = new Size(40, 23);
        
        // Edge Erosion 설정 (새로 추가)
        lblEdgeErosion = new Label();
        lblEdgeErosion.Text = "가장자리 확장:";
        lblEdgeErosion.Location = new Point(15, 125);
        lblEdgeErosion.Size = new Size(85, 23);
        
        trackEdgeErosion = new TrackBar();
        trackEdgeErosion.Minimum = 0;
        trackEdgeErosion.Maximum = 10;
        trackEdgeErosion.Value = 1;
        trackEdgeErosion.Location = new Point(100, 120);
        trackEdgeErosion.Size = new Size(180, 30);
        
        lblEdgeErosionValue = new Label();
        lblEdgeErosionValue.Text = "1px";
        lblEdgeErosionValue.Location = new Point(285, 125);
        lblEdgeErosionValue.Size = new Size(40, 23);
        
        // 미리보기 버튼
        btnPreview = new Button();
        btnPreview.Text = "👁 미리보기";
        btnPreview.Location = new Point(15, 160);
        btnPreview.Size = new Size(120, 30);
        btnPreview.BackColor = Color.FromArgb(100, 149, 237);
        btnPreview.ForeColor = Color.White;
        btnPreview.FlatStyle = FlatStyle.Flat;
        
        // 출력 폴더 옵션
        chkSameFolder = new CheckBox();
        chkSameFolder.Text = "원본과 같은 폴더에 저장";
        chkSameFolder.Checked = true;
        chkSameFolder.Location = new Point(150, 165);
        chkSameFolder.Size = new Size(180, 23);
        
        grpOptions.Controls.Add(lblColorMode);
        grpOptions.Controls.Add(cmbColorMode);
        grpOptions.Controls.Add(lblColor);
        grpOptions.Controls.Add(btnPickColor);
        grpOptions.Controls.Add(panelColorPreview);
        grpOptions.Controls.Add(lblTolerance);
        grpOptions.Controls.Add(trackTolerance);
        grpOptions.Controls.Add(lblToleranceValue);
        grpOptions.Controls.Add(lblEdgeErosion);
        grpOptions.Controls.Add(trackEdgeErosion);
        grpOptions.Controls.Add(lblEdgeErosionValue);
        grpOptions.Controls.Add(btnPreview);
        grpOptions.Controls.Add(chkSameFolder);
        
        // 미리보기 영역 (Before/After)
        grpPreview = new GroupBox();
        grpPreview.Text = "미리보기 (Before / After)";
        grpPreview.Dock = DockStyle.Fill;
        grpPreview.Padding = new Padding(10);
        
        // Before/After 분할 패널
        splitPreview = new SplitContainer();
        splitPreview.Dock = DockStyle.Fill;
        splitPreview.Orientation = Orientation.Vertical;
        splitPreview.SplitterDistance = 50;
        splitPreview.IsSplitterFixed = true;
        
        // Before (원본)
        lblBefore = new Label();
        lblBefore.Text = "원본";
        lblBefore.Dock = DockStyle.Top;
        lblBefore.Height = 20;
        lblBefore.TextAlign = ContentAlignment.MiddleCenter;
        lblBefore.BackColor = Color.FromArgb(50, 50, 50);
        lblBefore.ForeColor = Color.White;
        
        picBefore = new PictureBox();
        picBefore.Dock = DockStyle.Fill;
        picBefore.SizeMode = PictureBoxSizeMode.Zoom;
        picBefore.BackColor = Color.FromArgb(30, 30, 30);
        
        splitPreview.Panel1.Controls.Add(picBefore);
        splitPreview.Panel1.Controls.Add(lblBefore);
        
        // After (결과)
        lblAfter = new Label();
        lblAfter.Text = "결과 (투명화 적용)";
        lblAfter.Dock = DockStyle.Top;
        lblAfter.Height = 20;
        lblAfter.TextAlign = ContentAlignment.MiddleCenter;
        lblAfter.BackColor = Color.FromArgb(0, 100, 0);
        lblAfter.ForeColor = Color.White;
        
        picAfter = new PictureBox();
        picAfter.Dock = DockStyle.Fill;
        picAfter.SizeMode = PictureBoxSizeMode.Zoom;
        picAfter.BackColor = Color.FromArgb(128, 128, 128); // 체크무늬 배경 대신 회색
        
        splitPreview.Panel2.Controls.Add(picAfter);
        splitPreview.Panel2.Controls.Add(lblAfter);
        
        grpPreview.Controls.Add(splitPreview);
        
        // 처리 버튼
        btnProcess = new Button();
        btnProcess.Text = "🚀 변환 시작";
        btnProcess.Dock = DockStyle.Bottom;
        btnProcess.Height = 45;
        btnProcess.Font = new Font(this.Font.FontFamily, 12, FontStyle.Bold);
        btnProcess.BackColor = Color.FromArgb(0, 120, 215);
        btnProcess.ForeColor = Color.White;
        btnProcess.FlatStyle = FlatStyle.Flat;
        
        // 진행률 표시
        progressBar = new ProgressBar();
        progressBar.Dock = DockStyle.Bottom;
        progressBar.Height = 25;
        progressBar.Style = ProgressBarStyle.Continuous;
        
        panelRight.Controls.Add(grpPreview);
        panelRight.Controls.Add(grpOptions);
        panelRight.Controls.Add(progressBar);
        panelRight.Controls.Add(btnProcess);
        
        // 메인 폼에 추가
        this.Controls.Add(panelRight);
        this.Controls.Add(panelLeft);
    }

    #endregion
    
    // 기존 컨트롤
    private Panel panelLeft;
    private Panel panelRight;
    private Label lblFiles;
    private ListBox listFiles;
    private Button btnSelectFiles;
    private GroupBox grpOptions;
    private Label lblColorMode;
    private ComboBox cmbColorMode;
    private Label lblColor;
    private Button btnPickColor;
    private Panel panelColorPreview;
    private Label lblTolerance;
    private TrackBar trackTolerance;
    private Label lblToleranceValue;
    private CheckBox chkSameFolder;
    private GroupBox grpPreview;
    private Button btnProcess;
    private ProgressBar progressBar;
    
    // 새로 추가된 컨트롤
    private Label lblEdgeErosion;
    private TrackBar trackEdgeErosion;
    private Label lblEdgeErosionValue;
    private Button btnPreview;
    private SplitContainer splitPreview;
    private Label lblBefore;
    private Label lblAfter;
    private PictureBox picBefore;
    private PictureBox picAfter;
}
