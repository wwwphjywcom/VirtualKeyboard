#nullable disable

using System;
using System.Drawing;
using System.Windows.Forms;

namespace VirtualKeyboard;

public partial class AboutForm : Form
{
    public AboutForm()
    {
        this.Text = "关于";
        this.Size = new Size(450, 420);
        this.StartPosition = FormStartPosition.CenterParent;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.BackColor = Color.FromArgb(50, 50, 60);

        SetupUI();
    }

    private void SetupUI()
    {
        // 图标区域
        Panel iconPanel = new Panel
        {
            Location = new Point(20, 20),
            Size = new Size(80, 80),
            BackColor = Color.FromArgb(70, 130, 200),
            BorderStyle = BorderStyle.FixedSingle
        };
        Label iconLabel = new Label
        {
            Text = "⌨️",
            Location = new Point(0, 15),
            Size = new Size(80, 50),
            Font = new Font("Segoe UI Emoji", 28),
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.Transparent
        };
        iconPanel.Controls.Add(iconLabel);
        this.Controls.Add(iconPanel);

        // 标题
        Label titleLabel = new Label
        {
            Text = "虚拟键盘、VirtualKeyboard",
            Location = new Point(120, 25),
            Size = new Size(200, 35),
            Font = new Font("微软雅黑", 16, FontStyle.Bold),
            ForeColor = Color.White
        };
        this.Controls.Add(titleLabel);

        // 版本
        Label versionLabel = new Label
        {
            Text = "版本 1.0.0",
            Location = new Point(120, 65),
            Size = new Size(200, 25),
            Font = new Font("微软雅黑", 10),
            ForeColor = Color.FromArgb(200, 200, 200)
        };
        this.Controls.Add(versionLabel);

        // 分隔线
        Panel linePanel = new Panel
        {
            Location = new Point(20, 110),
            Size = new Size(400, 1),
            BackColor = Color.FromArgb(80, 80, 90)
        };
        this.Controls.Add(linePanel);

        // 描述
        Label descLabel = new Label
        {
            Text = "一个功能完整的虚拟键盘应用程序",
            Location = new Point(20, 125),
            Size = new Size(400, 25),
            Font = new Font("微软雅黑", 10),
            ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleCenter
        };
        this.Controls.Add(descLabel);

        // 功能列表
        string[] features = {
            "• 完整的标准键盘布局",
            "• 开发定制：庄李平15959621632",
            "• 数字小键盘 + NumLock 切换",
            "• Caps/Num/Scroll 状态指示灯",
            "• 演示模式（只显示按下的按键）",
            "• 鼠标操作提示模块",
            "• 鼠标穿透功能（不干扰下方窗口）",
            "• 可自定义高亮颜色",
            "• 透明度调节、缩放调节",
            "• 窗口始终置顶"
        };

        int featureY = 165;
        foreach (string feature in features)
        {
            Label featureLabel = new Label
            {
                Text = feature,
                Location = new Point(30, featureY),
                Size = new Size(380, 22),
                Font = new Font("微软雅黑", 8),
                ForeColor = Color.FromArgb(200, 200, 200)
            };
            this.Controls.Add(featureLabel);
            featureY += 24;
        }

        // 分隔线2
        Panel linePanel2 = new Panel
        {
            Location = new Point(20, featureY + 5),
            Size = new Size(400, 1),
            BackColor = Color.FromArgb(80, 80, 90)
        };
        this.Controls.Add(linePanel2);

        // 版权信息
        Label copyrightLabel = new Label
        {
            Text = "© 2025 Virtual Keyboard\n基于 .NET 10 开发\n仅供学习交流使用",
            Location = new Point(20, featureY + 20),
            Size = new Size(400, 55),
            Font = new Font("微软雅黑", 8),
            ForeColor = Color.FromArgb(150, 150, 150),
            TextAlign = ContentAlignment.MiddleCenter
        };
        this.Controls.Add(copyrightLabel);

        // 关闭按钮
        Button closeBtn = new Button
        {
            Text = "关闭",
            Location = new Point(175, featureY + 90),
            Size = new Size(100, 35),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(70, 130, 200),
            ForeColor = Color.White,
            Font = new Font("微软雅黑", 10, FontStyle.Bold)
        };
        closeBtn.Click += (s, e) => this.Close();
        this.Controls.Add(closeBtn);
    }
}