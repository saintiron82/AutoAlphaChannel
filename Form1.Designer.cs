namespace AutoAlphaChannel;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(900, 600);
        this.Text = "AutoAlphaChannel - 알파 채널 자동 추가";
        this.MinimumSize = new System.Drawing.Size(800, 500);
        
        // === 왼쪽 패널: 파일 목록 ===
        panelLeft = new Panel();
        panelLeft.Dock = DockStyle.Left;
        panelLeft.Width = 300;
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
        
        // === 오른쪽 패널: 옵션 및 미리보기 ===
        panelRight = new Panel();
        panelRight.Dock = DockStyle.Fill;
        panelRight.Padding = new Padding(10);
        
        // 옵션 그룹
        grpOptions = new GroupBox();
        grpOptions.Text = "옵션";
        grpOptions.Dock = DockStyle.Top;
        grpOptions.Height = 180;
        grpOptions.Padding = new Padding(10);
        
        // 색상 모드 선택
        lblColorMode = new Label();
        lblColorMode.Text = "색상 모드:";
        lblColorMode.Location = new Point(15, 30);
        lblColorMode.Size = new Size(80, 23);
        
        cmbColorMode = new ComboBox();
        cmbColorMode.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbColorMode.Items.AddRange(new object[] { "Auto (자동 감지)", "Single (단일 색상)", "Multi (복수 색상)", "Tolerance (유사 색상)" });
        cmbColorMode.SelectedIndex = 0;
        cmbColorMode.Location = new Point(100, 27);
        cmbColorMode.Size = new Size(200, 23);
        
        // 색상 선택 버튼
        lblColor = new Label();
        lblColor.Text = "배경 색상:";
        lblColor.Location = new Point(15, 65);
        lblColor.Size = new Size(80, 23);
        
        btnPickColor = new Button();
        btnPickColor.Text = "색상 선택";
        btnPickColor.Location = new Point(100, 62);
        btnPickColor.Size = new Size(100, 25);
        
        panelColorPreview = new Panel();
        panelColorPreview.BackColor = Color.White;
        panelColorPreview.BorderStyle = BorderStyle.FixedSingle;
        panelColorPreview.Location = new Point(210, 62);
        panelColorPreview.Size = new Size(30, 25);
        
        // Tolerance 설정
        panelTolerance = new Panel();
        panelTolerance.Location = new Point(15, 100);
        panelTolerance.Size = new Size(300, 30);
        panelTolerance.Visible = true; // 모든 모드에서 tolerance 사용 가능
        
        lblTolerance = new Label();
        lblTolerance.Text = "허용치:";
        lblTolerance.Location = new Point(0, 5);
        lblTolerance.Size = new Size(60, 23);
        
        trackTolerance = new TrackBar();
        trackTolerance.Minimum = 0;
        trackTolerance.Maximum = 100;
        trackTolerance.Value = 20;
        trackTolerance.Location = new Point(65, 0);
        trackTolerance.Size = new Size(150, 30);
        
        lblToleranceValue = new Label();
        lblToleranceValue.Text = "20";
        lblToleranceValue.Location = new Point(220, 5);
        lblToleranceValue.Size = new Size(40, 23);
        
        panelTolerance.Controls.Add(lblTolerance);
        panelTolerance.Controls.Add(trackTolerance);
        panelTolerance.Controls.Add(lblToleranceValue);
        
        // 출력 폴더 옵션
        chkSameFolder = new CheckBox();
        chkSameFolder.Text = "원본과 같은 폴더에 저장";
        chkSameFolder.Checked = true;
        chkSameFolder.Location = new Point(15, 140);
        chkSameFolder.Size = new Size(200, 23);
        
        grpOptions.Controls.Add(lblColorMode);
        grpOptions.Controls.Add(cmbColorMode);
        grpOptions.Controls.Add(lblColor);
        grpOptions.Controls.Add(btnPickColor);
        grpOptions.Controls.Add(panelColorPreview);
        grpOptions.Controls.Add(panelTolerance);
        grpOptions.Controls.Add(chkSameFolder);
        
        // 미리보기 영역
        grpPreview = new GroupBox();
        grpPreview.Text = "미리보기";
        grpPreview.Dock = DockStyle.Fill;
        grpPreview.Padding = new Padding(10);
        
        picPreview = new PictureBox();
        picPreview.Dock = DockStyle.Fill;
        picPreview.SizeMode = PictureBoxSizeMode.Zoom;
        picPreview.BackColor = Color.FromArgb(30, 30, 30);
        
        grpPreview.Controls.Add(picPreview);
        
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
    
    // 컨트롤 선언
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
    private Panel panelTolerance;
    private Label lblTolerance;
    private TrackBar trackTolerance;
    private Label lblToleranceValue;
    private CheckBox chkSameFolder;
    private GroupBox grpPreview;
    private PictureBox picPreview;
    private Button btnProcess;
    private ProgressBar progressBar;
}
