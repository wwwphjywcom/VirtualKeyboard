#nullable disable

using System;
using System.Drawing;
using System.Windows.Forms;

namespace VirtualKeyboard;

public partial class SettingsForm : Form
{
    private Form1 mainForm;
    private TrackBar opacityTrackBar;
    private TrackBar zoomTrackBar;
    private Label opacityLabel;
    private Label zoomLabel;
    private CheckBox soundCheckBox;
    private CheckBox demoModeCheckBox;
    private CheckBox topMostCheckBox;

    // 高亮颜色设置
    private Button highlightColorBtn;
    private Label highlightColorPreview;
    private Label highlightColorLabel;

    // 版权按钮
    private Button aboutBtn;
    private Button closeButton;

    public SettingsForm(Form1 main)
    {
        mainForm = main;
        this.Text = "设置";
        this.Size = new Size(400, 520);
        this.StartPosition = FormStartPosition.CenterParent;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.BackColor = Color.FromArgb(50, 50, 60);

        SetupUI();
        LoadCurrentSettings();
    }

    private void SetupUI()
    {
        int currentY = 20;
        int spacing = 45;

        Label titleLabel = new Label
        {
            Text = "⚙️ 键盘设置",
            Location = new Point(15, currentY),
            Size = new Size(200, 30),
            Font = new Font("微软雅黑", 12, FontStyle.Bold),
            ForeColor = Color.White
        };
        this.Controls.Add(titleLabel);
        currentY += 40;

        // 不透明度
        Label opacityTitle = new Label
        {
            Text = "不透明度:",
            Location = new Point(15, currentY),
            Size = new Size(80, 25),
            Font = new Font("微软雅黑", 9),
            ForeColor = Color.White
        };
        this.Controls.Add(opacityTitle);

        opacityTrackBar = new TrackBar
        {
            Minimum = 10,
            Maximum = 100,
            Value = 100,
            TickFrequency = 10,
            Width = 180,
            Location = new Point(100, currentY),
            Orientation = Orientation.Horizontal,
            BackColor = Color.FromArgb(60, 60, 70)
        };
        opacityTrackBar.ValueChanged += OpacityTrackBar_ValueChanged;
        this.Controls.Add(opacityTrackBar);

        opacityLabel = new Label
        {
            Text = "100%",
            Location = new Point(290, currentY),
            Size = new Size(50, 25),
            Font = new Font("微软雅黑", 9),
            ForeColor = Color.Yellow
        };
        this.Controls.Add(opacityLabel);
        currentY += spacing;

        // 缩放
        Label zoomTitle = new Label
        {
            Text = "缩放:",
            Location = new Point(15, currentY),
            Size = new Size(80, 25),
            Font = new Font("微软雅黑", 9),
            ForeColor = Color.White
        };
        this.Controls.Add(zoomTitle);

        zoomTrackBar = new TrackBar
        {
            Minimum = 50,
            Maximum = 200,
            Value = 100,
            TickFrequency = 10,
            Width = 180,
            Location = new Point(100, currentY),
            Orientation = Orientation.Horizontal,
            BackColor = Color.FromArgb(60, 60, 70)
        };
        zoomTrackBar.ValueChanged += ZoomTrackBar_ValueChanged;
        this.Controls.Add(zoomTrackBar);

        zoomLabel = new Label
        {
            Text = "100%",
            Location = new Point(290, currentY),
            Size = new Size(50, 25),
            Font = new Font("微软雅黑", 9),
            ForeColor = Color.Yellow
        };
        this.Controls.Add(zoomLabel);
        currentY += spacing;

        // 声音
        soundCheckBox = new CheckBox
        {
            Text = "允许按键声音",
            Location = new Point(15, currentY),
            Size = new Size(150, 30),
            Font = new Font("微软雅黑", 9),
            ForeColor = Color.White,
            Checked = true
        };
        soundCheckBox.CheckedChanged += SoundCheckBox_CheckedChanged;
        this.Controls.Add(soundCheckBox);
        currentY += 35;

        // 演示模式
        demoModeCheckBox = new CheckBox
        {
            Text = "演示模式（只显示按下的按键）",
            Location = new Point(15, currentY),
            Size = new Size(250, 30),
            Font = new Font("微软雅黑", 9),
            ForeColor = Color.White,
            Checked = false
        };
        demoModeCheckBox.CheckedChanged += DemoModeCheckBox_CheckedChanged;
        this.Controls.Add(demoModeCheckBox);
        currentY += 35;

        // 始终置顶
        topMostCheckBox = new CheckBox
        {
            Text = "窗口始终置顶",
            Location = new Point(15, currentY),
            Size = new Size(150, 30),
            Font = new Font("微软雅黑", 9),
            ForeColor = Color.White,
            Checked = false
        };
        topMostCheckBox.CheckedChanged += TopMostCheckBox_CheckedChanged;
        this.Controls.Add(topMostCheckBox);
        currentY += 45;

        // ========== 高亮颜色设置 ==========
        highlightColorLabel = new Label
        {
            Text = "演示高亮色:",
            Location = new Point(15, currentY),
            Size = new Size(80, 25),
            Font = new Font("微软雅黑", 9),
            ForeColor = Color.White
        };
        this.Controls.Add(highlightColorLabel);

        highlightColorPreview = new Label
        {
            Text = "预览",
            Location = new Point(100, currentY),
            Size = new Size(50, 25),
            BackColor = Color.Gold,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("微软雅黑", 8),
            BorderStyle = BorderStyle.FixedSingle
        };
        this.Controls.Add(highlightColorPreview);

        highlightColorBtn = new Button
        {
            Text = "选择颜色",
            Location = new Point(160, currentY),
            Size = new Size(80, 25),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(70, 70, 80),
            ForeColor = Color.White
        };
        highlightColorBtn.Click += HighlightColorBtn_Click;
        this.Controls.Add(highlightColorBtn);
        currentY += 50;

        // ========== 按钮区域 ==========
        // 关于按钮
        aboutBtn = new Button
        {
            Text = "📄 关于",
            Location = new Point(15, currentY),
            Size = new Size(80, 35),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(80, 80, 90),
            ForeColor = Color.White,
            Font = new Font("微软雅黑", 9, FontStyle.Bold)
        };
        aboutBtn.Click += AboutBtn_Click;
        this.Controls.Add(aboutBtn);

        // 关闭按钮
        closeButton = new Button
        {
            Text = "关闭",
            Location = new Point(290, currentY),
            Size = new Size(90, 35),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(70, 130, 200),
            ForeColor = Color.White,
            Font = new Font("微软雅黑", 10, FontStyle.Bold)
        };
        closeButton.Click += (s, e) => this.Close();
        this.Controls.Add(closeButton);
    }

    private void LoadCurrentSettings()
    {
        opacityTrackBar.Value = (int)(mainForm.GetCurrentOpacity() * 100);
        opacityLabel.Text = $"{opacityTrackBar.Value}%";
        zoomTrackBar.Value = (int)(mainForm.GetCurrentZoom());
        zoomLabel.Text = $"{zoomTrackBar.Value}%";
        soundCheckBox.Checked = mainForm.GetSoundEnabled();
        demoModeCheckBox.Checked = mainForm.GetDemoMode();
        topMostCheckBox.Checked = mainForm.GetTopMost();

        // 加载高亮颜色
        Color highlightColor = mainForm.GetHighlightColor();
        highlightColorPreview.BackColor = highlightColor;
    }

    private void OpacityTrackBar_ValueChanged(object sender, EventArgs e)
    {
        int value = opacityTrackBar.Value;
        opacityLabel.Text = $"{value}%";
        mainForm?.UpdateOpacity(value / 100f);
    }

    private void ZoomTrackBar_ValueChanged(object sender, EventArgs e)
    {
        int value = zoomTrackBar.Value;
        zoomLabel.Text = $"{value}%";
        mainForm?.UpdateZoom(value);
    }

    private void SoundCheckBox_CheckedChanged(object sender, EventArgs e)
    {
        mainForm?.UpdateSound(soundCheckBox.Checked);
    }

    private void DemoModeCheckBox_CheckedChanged(object sender, EventArgs e)
    {
        mainForm?.UpdateDemoMode(demoModeCheckBox.Checked);
    }

    private void TopMostCheckBox_CheckedChanged(object sender, EventArgs e)
    {
        mainForm?.UpdateTopMost(topMostCheckBox.Checked);
    }

    private void HighlightColorBtn_Click(object sender, EventArgs e)
    {
        ColorDialog dialog = new ColorDialog();
        dialog.Color = mainForm.GetHighlightColor();
        if (dialog.ShowDialog() == DialogResult.OK)
        {
            mainForm.UpdateHighlightColor(dialog.Color);
            highlightColorPreview.BackColor = dialog.Color;
        }
    }

    private void AboutBtn_Click(object sender, EventArgs e)
    {
        AboutForm aboutForm = new AboutForm();
        aboutForm.ShowDialog();
    }
}