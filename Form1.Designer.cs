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
        this.ClientSize = new System.Drawing.Size(1200, 750);
        this.Text = "AutoAlphaChannel - 알파 채널 자동 추가";
        this.MinimumSize = new System.Drawing.Size(1100, 650);
        this.BackColor = Color.White;
        
        // === 메뉴 스트립 ===
        menuStrip = new MenuStrip();
        menuStrip.BackColor = Color.WhiteSmoke;
        
        menuFile = new ToolStripMenuItem("파일(&F)");
        menuFileOpenFolder = new ToolStripMenuItem("폴더 열기(&O)...");
        menuFileExit = new ToolStripMenuItem("종료(&X)");
        menuFile.DropDownItems.AddRange(new ToolStripItem[] { menuFileOpenFolder, new ToolStripSeparator(), menuFileExit });
        
        menuHelp = new ToolStripMenuItem("도움말(&H)");
        menuHelpUsage = new ToolStripMenuItem("사용 방법(&U)...");
        menuHelpAbout = new ToolStripMenuItem("정보(&A)...");
        menuHelp.DropDownItems.AddRange(new ToolStripItem[] { menuHelpUsage, new ToolStripSeparator(), menuHelpAbout });
        
        menuStrip.Items.AddRange(new ToolStripItem[] { menuFile, menuHelp });
        this.MainMenuStrip = menuStrip;
        
        // === 왼쪽 패널: 파일 목록 ===
        panelLeft = new Panel();
        panelLeft.Dock = DockStyle.Left;
        panelLeft.Width = 220;
        panelLeft.Padding = new Padding(10);
        panelLeft.BackColor = Color.FromArgb(248, 248, 248);
        panelLeft.BorderStyle = BorderStyle.None;
        
        lblFiles = new Label();
        lblFiles.Text = "파일 목록";
        lblFiles.Dock = DockStyle.Top;
        lblFiles.Height = 25;
        lblFiles.Font = new Font("맑은 고딕", 9, FontStyle.Bold);
        
        listFiles = new ListBox();
        listFiles.Dock = DockStyle.Fill;
        listFiles.SelectionMode = SelectionMode.MultiExtended;
        listFiles.BorderStyle = BorderStyle.FixedSingle;
        
        btnSelectFolder = new Button();
        btnSelectFolder.Text = "📁 폴더 선택...";
        btnSelectFolder.Dock = DockStyle.Bottom;
        btnSelectFolder.Height = 35;
        btnSelectFolder.FlatStyle = FlatStyle.System;
        
        btnSelectFiles = new Button();
        btnSelectFiles.Text = "📄 파일 선택...";
        btnSelectFiles.Dock = DockStyle.Bottom;
        btnSelectFiles.Height = 35;
        btnSelectFiles.FlatStyle = FlatStyle.System;
        
        lblDragHint = new Label();
        lblDragHint.Text = "파일 또는 폴더를 드래그하세요";
        lblDragHint.Dock = DockStyle.Bottom; 
        lblDragHint.Height = 25;
        lblDragHint.ForeColor = Color.Gray;
        lblDragHint.TextAlign = ContentAlignment.MiddleCenter;
        lblDragHint.Font = new Font("맑은 고딕", 8);
        
        panelLeft.Controls.Add(listFiles);
        panelLeft.Controls.Add(lblFiles);
        panelLeft.Controls.Add(lblDragHint);
        panelLeft.Controls.Add(btnSelectFiles);
        panelLeft.Controls.Add(btnSelectFolder);
        
        // === 중앙 패널: 옵션 ===
        panelCenter = new Panel();
        panelCenter.Dock = DockStyle.Left;
        panelCenter.Width = 400;
        panelCenter.Padding = new Padding(10);
        panelCenter.BackColor = Color.White;
        
        // 옵션 그룹
        grpOptions = new GroupBox();
        grpOptions.Text = "설정";
        grpOptions.Dock = DockStyle.Top;
        grpOptions.Height = 360; // 높이 증가
        grpOptions.Font = new Font("맑은 고딕", 9);
        
        int yPos = 25;
        int labelX = 15;
        int controlX = 120;
        int rowHeight = 55; // 간격 증가
        
        // 색상 모드
        lblColorMode = new Label();
        lblColorMode.Text = "색상 모드:";
        lblColorMode.Location = new Point(labelX, yPos + 3);
        lblColorMode.AutoSize = true;
        
        cmbColorMode = new ComboBox();
        cmbColorMode.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbColorMode.Items.AddRange(new object[] { "Auto (자동)", "Single (지정)", "Tolerance (유사)" });
        cmbColorMode.SelectedIndex = 0;
        cmbColorMode.Location = new Point(controlX, yPos);
        cmbColorMode.Size = new Size(180, 23);
        
        yPos += rowHeight;
        
        // 배경 색상
        lblColor = new Label();
        lblColor.Text = "배경 색상:";
        lblColor.Location = new Point(labelX, yPos + 3);
        lblColor.AutoSize = true;
        
        btnPickColor = new Button();
        btnPickColor.Text = "선택";
        btnPickColor.Location = new Point(controlX, yPos);
        btnPickColor.Size = new Size(60, 25);
        btnPickColor.FlatStyle = FlatStyle.System;
        btnPickColor.Enabled = false;
        
        panelColorPreview = new Panel();
        panelColorPreview.BackColor = Color.White;
        panelColorPreview.BorderStyle = BorderStyle.FixedSingle;
        panelColorPreview.Location = new Point(controlX + 70, yPos);
        panelColorPreview.Size = new Size(30, 25);
        
        yPos += rowHeight;
        
        // 허용치
        lblTolerance = new Label();
        lblTolerance.Text = "색상 허용치:";
        lblTolerance.Location = new Point(labelX, yPos + 5);
        lblTolerance.AutoSize = true;
        
        trackTolerance = new TrackBar();
        trackTolerance.Minimum = 0;
        trackTolerance.Maximum = 100;
        trackTolerance.Value = 30;
        trackTolerance.Location = new Point(controlX, yPos);
        trackTolerance.Size = new Size(150, 30);
        
        lblToleranceValue = new Label();
        lblToleranceValue.Text = "30";
        lblToleranceValue.Location = new Point(controlX + 155, yPos + 5);
        lblToleranceValue.AutoSize = true;
        lblToleranceValue.Font = new Font("맑은 고딕", 9, FontStyle.Bold);
        lblToleranceValue.ForeColor = Color.Blue;
        
        yPos += rowHeight + 5;
        
        // 가장자리 확장
        lblEdgeErosion = new Label();
        lblEdgeErosion.Text = "가장자리:";
        lblEdgeErosion.Location = new Point(labelX, yPos + 5);
        lblEdgeErosion.AutoSize = true;
        
        trackEdgeErosion = new TrackBar();
        trackEdgeErosion.Minimum = 0;
        trackEdgeErosion.Maximum = 10;
        trackEdgeErosion.Value = 1;
        trackEdgeErosion.Location = new Point(controlX, yPos);
        trackEdgeErosion.Size = new Size(150, 30);
        
        lblEdgeErosionValue = new Label();
        lblEdgeErosionValue.Text = "1px";
        lblEdgeErosionValue.Location = new Point(controlX + 155, yPos + 5);
        lblEdgeErosionValue.AutoSize = true;
        lblEdgeErosionValue.Font = new Font("맑은 고딕", 9, FontStyle.Bold);
        lblEdgeErosionValue.ForeColor = Color.Blue;
        
        yPos += rowHeight + 5;
        
        // 저장 옵션
        chkSameFolder = new CheckBox();
        chkSameFolder.Text = "원본 폴더에 저장";
        chkSameFolder.Checked = true;
        chkSameFolder.Location = new Point(labelX, yPos);
        chkSameFolder.AutoSize = true;
        chkSameFolder.Size = new Size(200, 23); // 너비 명시
        
        yPos += rowHeight - 10;
        
        chkOverwrite = new CheckBox();
        chkOverwrite.Text = "원본 덮어쓰기 (주의!)";
        chkOverwrite.Checked = false;
        chkOverwrite.Location = new Point(labelX, yPos);
        chkOverwrite.AutoSize = true;
        chkOverwrite.Size = new Size(300, 23); // 충분한 너비 확보
        chkOverwrite.ForeColor = Color.Red;
        chkOverwrite.Font = new Font("맑은 고딕", 9, FontStyle.Bold);
        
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
        grpOptions.Controls.Add(chkSameFolder);
        grpOptions.Controls.Add(chkOverwrite);
        
        // 버튼들
        btnPreview = new Button();
        btnPreview.Text = "미리보기";
        btnPreview.Dock = DockStyle.Top;
        btnPreview.Height = 35;
        btnPreview.FlatStyle = FlatStyle.System;
        
        btnProcess = new Button();
        btnProcess.Text = "변환 시작";
        btnProcess.Dock = DockStyle.Bottom;
        btnProcess.Height = 45;
        btnProcess.Font = new Font("맑은 고딕", 11, FontStyle.Bold);
        btnProcess.BackColor = Color.FromArgb(0, 120, 215);
        btnProcess.ForeColor = Color.White;
        btnProcess.FlatStyle = FlatStyle.Flat;
        btnProcess.FlatAppearance.BorderSize = 0;
        
        progressBar = new ProgressBar();
        progressBar.Dock = DockStyle.Bottom;
        progressBar.Height = 10;
        
        panelCenter.Controls.Add(btnPreview);
        panelCenter.Controls.Add(grpOptions);
        panelCenter.Controls.Add(progressBar);
        panelCenter.Controls.Add(btnProcess);
        
        // === 오른쪽 패널: 미리보기 ===
        panelRight = new Panel();
        panelRight.Dock = DockStyle.Fill;
        panelRight.Padding = new Padding(10);
        panelRight.BackColor = Color.FromArgb(250, 250, 250);
        
        // Before 패널
        panelBefore = new Panel();
        panelBefore.Dock = DockStyle.Left;
        panelBefore.Width = 230;
        panelBefore.Padding = new Padding(5);
        
        lblBefore = new Label();
        lblBefore.Text = "원본";
        lblBefore.Dock = DockStyle.Top;
        lblBefore.Height = 22;
        lblBefore.TextAlign = ContentAlignment.MiddleCenter;
        lblBefore.BackColor = Color.FromArgb(230, 230, 230);
        lblBefore.Font = new Font("맑은 고딕", 9, FontStyle.Bold);
        
        picBefore = new PictureBox();
        picBefore.Dock = DockStyle.Fill;
        picBefore.SizeMode = PictureBoxSizeMode.Zoom;
        picBefore.BackColor = Color.White;
        picBefore.BorderStyle = BorderStyle.FixedSingle;
        
        panelBefore.Controls.Add(picBefore);
        panelBefore.Controls.Add(lblBefore);
        
        // After 패널
        panelAfter = new Panel();
        panelAfter.Dock = DockStyle.Fill;
        panelAfter.Padding = new Padding(5);
        
        lblAfter = new Label();
        lblAfter.Text = "결과 (투명화)";
        lblAfter.Dock = DockStyle.Top;
        lblAfter.Height = 22;
        lblAfter.TextAlign = ContentAlignment.MiddleCenter;
        lblAfter.BackColor = Color.FromArgb(200, 230, 200);
        lblAfter.Font = new Font("맑은 고딕", 9, FontStyle.Bold);
        
        picAfter = new PictureBox();
        picAfter.Dock = DockStyle.Fill;
        picAfter.SizeMode = PictureBoxSizeMode.Zoom;
        picAfter.BackColor = Color.LightGray;
        picAfter.BorderStyle = BorderStyle.FixedSingle;
        
        panelAfter.Controls.Add(picAfter);
        panelAfter.Controls.Add(lblAfter);
        
        panelRight.Controls.Add(panelAfter);
        panelRight.Controls.Add(panelBefore);
        
        // 메인 폼에 추가
        // 컨트롤 추가 (순서 중요: Dock 스타일 때문에 MenuStrip을 제외하고 나머지는 순서대로)
        this.Controls.Add(panelRight);
        this.Controls.Add(panelCenter);
        this.Controls.Add(panelLeft);
        this.Controls.Add(menuStrip); // MenuStrip 추가
    }

    #endregion
    
    // 컨트롤 선언
    private Panel panelLeft;
    private Panel panelCenter;
    private Panel panelRight;
    private Label lblFiles;
    private Label lblDragHint;
    private ListBox listFiles;
    private Button btnSelectFiles;
    private Button btnSelectFolder; // 폴더 선택 버튼 추가
    private GroupBox grpOptions;
    private Label lblColorMode;
    private ComboBox cmbColorMode;
    private Label lblColor;
    private Button btnPickColor;
    private Panel panelColorPreview;
    private Label lblTolerance;
    private TrackBar trackTolerance;
    private Label lblToleranceValue;
    private Label lblEdgeErosion;
    private TrackBar trackEdgeErosion;
    private Label lblEdgeErosionValue;
    private CheckBox chkSameFolder;
    private CheckBox chkOverwrite; // 덮어쓰기 옵션
    private Button btnPreview;
    private Button btnProcess;
    private ProgressBar progressBar;
    private Panel panelBefore;
    private Panel panelAfter;
    private Label lblBefore;
    private Label lblAfter;
    private PictureBox picBefore;
    private PictureBox picAfter;
    private MenuStrip menuStrip;
    private ToolStripMenuItem menuFile;
    private ToolStripMenuItem menuFileOpenFolder;
    private ToolStripMenuItem menuFileExit;
    private ToolStripMenuItem menuHelp;
    private ToolStripMenuItem menuHelpUsage;
    private ToolStripMenuItem menuHelpAbout;
}
