#nullable disable

using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace VirtualKeyboard;

public partial class Form1 : Form
{
    private List<Button> allKeys = new List<Button>();
    private Panel keyboardPanel;
    private float currentZoom = 1.0f;

    private SettingsForm settingsForm;

    // 指示灯控件
    private Panel capsLockLight;
    private Panel numLockLight;
    private Panel scrollLockLight;

    // 鼠标操作提示模块
    private Panel mouseHintPanel;
    private Label mouseHintLabel;
    private System.Windows.Forms.Timer mouseHintTimer;

    private Dictionary<string, Button> numPadButtonsByDisplay = new Dictionary<string, Button>();
    private Dictionary<string, Button> mainKeyboardButtons = new Dictionary<string, Button>();

    // 键盘钩子
    private HookProc keyboardHookProc;
    private IntPtr keyboardHookId = IntPtr.Zero;

    // 鼠标钩子
    private HookProc mouseHookProc;
    private IntPtr mouseHookId = IntPtr.Zero;

    private delegate IntPtr HookProc(int nCode, IntPtr wParam, IntPtr lParam);

    private bool isProcessingKey = false;
    private Button lastHighlightedButton = null;
    private System.Windows.Forms.Timer resetTimer;

    private bool leftShiftPressed = false;
    private bool rightShiftPressed = false;
    private bool leftCtrlPressed = false;
    private bool rightCtrlPressed = false;
    private bool leftAltPressed = false;
    private bool rightAltPressed = false;
    private bool numLockState = true;

    private bool soundEnabled = true;
    private float opacity = 1.0f;

    // 演示模式相关
    private bool demoMode = false;
    private bool topMost = false;
    private bool capsLockOn = false;
    private bool numLockOn = false;
    private bool scrollLockOn = false;
    private Dictionary<Button, Color> originalColors = new Dictionary<Button, Color>();

    // 颜色设置变量
    private Color customFontColor = Color.Black;
    private Color customBackColor = Color.FromArgb(40, 40, 45);
    private Color customKeyBaseColor = Color.FromArgb(245, 245, 250);
    private Color customKeyBorderColor = Color.FromArgb(100, 100, 110);
    private Color customHighlightColor = Color.Gold;
    private Color customMouseHintColor = Color.FromArgb(100, 150, 100);

    // 鼠标钩子常量
    private const int WH_MOUSE_LL = 14;
    private const int WM_LBUTTONDOWN = 0x0201;
    private const int WM_LBUTTONUP = 0x0202;
    private const int WM_RBUTTONDOWN = 0x0204;
    private const int WM_RBUTTONUP = 0x0205;
    private const int WM_MBUTTONDOWN = 0x0207;
    private const int WM_MBUTTONUP = 0x0208;
    private const int WM_MOUSEWHEEL = 0x020A;

    private Dictionary<string, (string upper, string lower)> doubleSymbolMap = new Dictionary<string, (string upper, string lower)>
    {
        { "`", ("~", "`") },
        { "1", ("!", "1") },
        { "2", ("@", "2") },
        { "3", ("#", "3") },
        { "4", ("$", "4") },
        { "5", ("%", "5") },
        { "6", ("^", "6") },
        { "7", ("&&", "7") },
        { "8", ("*", "8") },
        { "9", ("(", "9") },
        { "0", (")", "0") },
        { "-", ("_", "-") },
        { "=", ("+", "=") },
        { "[", ("{", "[") },
        { "]", ("}", "]") },
        { "\\", ("|", "\\") },
        { ";", (":", ";") },
        { "'", ("\"", "'") },
        { ",", ("<", ",") },
        { ".", (">", ".") },
        { "/", ("?", "/") }
    };

    [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern IntPtr SetWindowsHookEx(int idHook, HookProc lpfn, IntPtr hMod, uint dwThreadId);

    [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern bool UnhookWindowsHookEx(IntPtr hhk);

    [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

    [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern IntPtr GetModuleHandle(string lpModuleName);

    [DllImport("user32.dll")]
    private static extern short GetKeyState(int nVirtKey);

    // 鼠标穿透 API
    [DllImport("user32.dll")]
    private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

    [DllImport("user32.dll")]
    private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

    private const int WS_EX_TRANSPARENT = 0x00000020;
    private const int GWL_EXSTYLE = -20;

    // 鼠标钩子结构体
    [StructLayout(LayoutKind.Sequential)]
    private struct POINT
    {
        public int x;
        public int y;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MSLLHOOKSTRUCT
    {
        public POINT pt;
        public uint mouseData;
        public uint flags;
        public uint time;
        public IntPtr dwExtraInfo;
    }

    private const int WH_KEYBOARD_LL = 13;
    private const int WM_KEYDOWN = 0x0100;
    private const int WM_KEYUP = 0x0101;
    private const int WM_SYSKEYDOWN = 0x0104;
    private const int WM_SYSKEYUP = 0x0105;

    private const int VK_CAPITAL = 0x14;
    private const int VK_NUMLOCK = 0x90;
    private const int VK_SCROLL = 0x91;

    private int functionKeyX = 15;
    private int mainKeyboardX = 15;
    private int editKeyX = 850;
    private int arrowKeyX = 850;
    private int numpadX = 1050;
    private int startY = 10;

    // 用于保存设置按钮的原始扩展样式
    private IntPtr settingsBtnHandle = IntPtr.Zero;

    public Form1()
    {
        InitializeComponent();

        this.Text = "虚拟键盘";
        this.FormBorderStyle = FormBorderStyle.Sizable;
        this.Size = new Size(1300, 490);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = customBackColor;
        this.Opacity = 1.0;

        CreateKeyboard();
        CreateIndicatorLights();
        CreateMouseHintPanel();
        UpdateNumPadDisplay();
        CreateSettingsButton();
        InstallKeyboardHook();
        InstallMouseHook();

        // 加载保存的设置
        LoadSettings();

        // 设置整个窗体鼠标穿透
        SetWindowTransparent();

        // 恢复设置按钮的点击能力（移除穿透）
        MakeSettingsButtonClickable();

        resetTimer = new System.Windows.Forms.Timer { Interval = 200 };
        resetTimer.Tick += (s, e) =>
        {
            if (lastHighlightedButton != null && !highlightedKeys.ContainsKey(lastHighlightedButton) && !demoMode)
            {
                RestoreButtonColor(lastHighlightedButton);
                lastHighlightedButton = null;
            }
            isProcessingKey = false;
            resetTimer.Stop();
        };

        // 定时更新指示灯状态
        System.Windows.Forms.Timer indicatorTimer = new System.Windows.Forms.Timer { Interval = 100 };
        indicatorTimer.Tick += (s, e) => UpdateIndicatorLights();
        indicatorTimer.Start();
    }

    // 设置整个窗体鼠标穿透
    private void SetWindowTransparent()
    {
        int exStyle = GetWindowLong(this.Handle, GWL_EXSTYLE);
        SetWindowLong(this.Handle, GWL_EXSTYLE, exStyle | WS_EX_TRANSPARENT);
    }

    // 让设置按钮可以点击（移除穿透）
    private void MakeSettingsButtonClickable()
    {
        Button settingsBtn = FindSettingsButton();
        if (settingsBtn != null)
        {
            // 移除按钮的穿透样式
            int exStyle = GetWindowLong(settingsBtn.Handle, GWL_EXSTYLE);
            SetWindowLong(settingsBtn.Handle, GWL_EXSTYLE, exStyle & ~WS_EX_TRANSPARENT);
        }
    }

    private void CreateSettingsButton()
    {
        Button settingsBtn = new Button
        {
            Text = "⚙️ 设置",
            Location = new Point(10, 10),
            Size = new Size(60, 30),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(70, 130, 200),
            ForeColor = Color.White,
            Font = new Font("微软雅黑", 9, FontStyle.Bold)
        };
        settingsBtn.Click += (s, e) => OpenSettings();
        this.Controls.Add(settingsBtn);
        settingsBtn.BringToFront();
    }

    // 保存设置
    private void SaveSettings()
    {
        try
        {
            string path = Path.Combine(Application.StartupPath, "settings.ini");
            using (StreamWriter sw = new StreamWriter(path))
            {
                sw.WriteLine($"Opacity={opacity}");
                sw.WriteLine($"Zoom={currentZoom * 100}");
                sw.WriteLine($"Sound={soundEnabled}");
                sw.WriteLine($"DemoMode={demoMode}");
                sw.WriteLine($"TopMost={topMost}");
                sw.WriteLine($"HighlightColor={customHighlightColor.ToArgb()}");
            }
        }
        catch { }
    }

    // 加载设置
    private void LoadSettings()
    {
        try
        {
            string path = Path.Combine(Application.StartupPath, "settings.ini");
            if (File.Exists(path))
            {
                string[] lines = File.ReadAllLines(path);
                foreach (string line in lines)
                {
                    if (line.StartsWith("Opacity=") && float.TryParse(line.Substring(8), out float opacityVal))
                        opacity = opacityVal;
                    else if (line.StartsWith("Zoom=") && float.TryParse(line.Substring(5), out float zoomVal))
                        currentZoom = zoomVal / 100f;
                    else if (line.StartsWith("Sound=") && bool.TryParse(line.Substring(6), out bool soundVal))
                        soundEnabled = soundVal;
                    else if (line.StartsWith("DemoMode=") && bool.TryParse(line.Substring(9), out bool demoVal))
                        demoMode = demoVal;
                    else if (line.StartsWith("TopMost=") && bool.TryParse(line.Substring(8), out bool topVal))
                        topMost = topVal;
                    else if (line.StartsWith("HighlightColor=") && int.TryParse(line.Substring(15), out int colorVal))
                        customHighlightColor = Color.FromArgb(colorVal);
                }
            }
        }
        catch { }

        // 应用加载的设置
        if (!demoMode) this.Opacity = opacity;
        this.TopMost = topMost;
        ResizeAllKeys();
    }

    private void InstallMouseHook()
    {
        mouseHookProc = MouseHookCallback;
        using (System.Diagnostics.Process curProcess = System.Diagnostics.Process.GetCurrentProcess())
        using (System.Diagnostics.ProcessModule curModule = curProcess.MainModule)
        {
            mouseHookId = SetWindowsHookEx(WH_MOUSE_LL, mouseHookProc,
                GetModuleHandle(curModule.ModuleName), 0);
        }
    }

    private IntPtr MouseHookCallback(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode >= 0)
        {
            uint msg = (uint)wParam;

            switch (msg)
            {
                case WM_LBUTTONDOWN:
                    ShowMouseHint("左键按下", Color.FromArgb(100, 150, 100));
                    break;
                case WM_LBUTTONUP:
                    ShowMouseHint("左键抬起", Color.FromArgb(100, 150, 100));
                    break;
                case WM_RBUTTONDOWN:
                    ShowMouseHint("右键按下", Color.FromArgb(150, 100, 100));
                    break;
                case WM_RBUTTONUP:
                    ShowMouseHint("右键抬起", Color.FromArgb(150, 100, 100));
                    break;
                case WM_MBUTTONDOWN:
                    ShowMouseHint("中键按下", Color.FromArgb(100, 100, 150));
                    break;
                case WM_MBUTTONUP:
                    ShowMouseHint("中键抬起", Color.FromArgb(100, 100, 150));
                    break;
                case WM_MOUSEWHEEL:
                    try
                    {
                        MSLLHOOKSTRUCT hookStruct = (MSLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(MSLLHOOKSTRUCT));
                        int delta = (short)(hookStruct.mouseData >> 16);
                        if (delta > 0)
                            ShowMouseHint("滚轮向前滚动", Color.FromArgb(150, 150, 70));
                        else
                            ShowMouseHint("滚轮向后滚动", Color.FromArgb(150, 120, 70));
                    }
                    catch { }
                    break;
            }
        }
        return CallNextHookEx(mouseHookId, nCode, wParam, lParam);
    }

    private void CreateMouseHintPanel()
    {
        // 鼠标提示面板 - 放在键盘下方，透明背景
        mouseHintPanel = new Panel
        {
            Location = new Point(0, this.ClientSize.Height - 60),
            Size = new Size(this.ClientSize.Width, 60),
            BackColor = Color.Transparent,
            BorderStyle = BorderStyle.None
        };
        mouseHintPanel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        this.Controls.Add(mouseHintPanel);
        mouseHintPanel.BringToFront();

        // 提示标签
        mouseHintLabel = new Label
        {
            Text = "鼠标操作提示",
            Location = new Point(10, 5),
            Size = new Size(200, 22),
            Font = new Font("微软雅黑", 9, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleLeft
        };
        mouseHintPanel.Controls.Add(mouseHintLabel);

        // 创建各个操作按钮（按钮本身有颜色背景）
        int startX = 10;
        int btnSpacing = 6;
        int currentX = startX;

        // 单击
        Button clickBtn = CreateMouseActionButton("单击", Color.FromArgb(70, 130, 70));
        clickBtn.Location = new Point(currentX, 25);
        clickBtn.Click += (s, e) => ShowMouseHint("左键单击", Color.FromArgb(70, 130, 70));
        mouseHintPanel.Controls.Add(clickBtn);
        currentX += clickBtn.Width + btnSpacing;

        // 双击
        Button doubleClickBtn = CreateMouseActionButton("双击", Color.FromArgb(70, 100, 150));
        doubleClickBtn.Location = new Point(currentX, 25);
        doubleClickBtn.Click += (s, e) => ShowMouseHint("左键双击", Color.FromArgb(70, 100, 150));
        mouseHintPanel.Controls.Add(doubleClickBtn);
        currentX += doubleClickBtn.Width + btnSpacing;

        // 右击
        Button rightClickBtn = CreateMouseActionButton("右击", Color.FromArgb(150, 70, 70));
        rightClickBtn.Location = new Point(currentX, 25);
        rightClickBtn.Click += (s, e) => ShowMouseHint("右键单击", Color.FromArgb(150, 70, 70));
        mouseHintPanel.Controls.Add(rightClickBtn);
        currentX += rightClickBtn.Width + btnSpacing;

        // 按住左键
        Button holdLeftBtn = CreateMouseActionButton("按住左键", Color.FromArgb(100, 150, 100));
        holdLeftBtn.Location = new Point(currentX, 25);
        holdLeftBtn.MouseDown += (s, e) => ShowMouseHint("按住左键", Color.FromArgb(100, 150, 100));
        holdLeftBtn.MouseUp += (s, e) => ShowMouseHint("松开左键", Color.FromArgb(100, 150, 100));
        mouseHintPanel.Controls.Add(holdLeftBtn);
        currentX += holdLeftBtn.Width + btnSpacing;

        // 按住右键
        Button holdRightBtn = CreateMouseActionButton("按住右键", Color.FromArgb(150, 100, 100));
        holdRightBtn.Location = new Point(currentX, 25);
        holdRightBtn.MouseDown += (s, e) => ShowMouseHint("按住右键", Color.FromArgb(150, 100, 100));
        holdRightBtn.MouseUp += (s, e) => ShowMouseHint("松开右键", Color.FromArgb(150, 100, 100));
        mouseHintPanel.Controls.Add(holdRightBtn);
        currentX += holdRightBtn.Width + btnSpacing;

        // 按住滚轮
        Button holdMiddleBtn = CreateMouseActionButton("按住滚轮", Color.FromArgb(100, 100, 150));
        holdMiddleBtn.Location = new Point(currentX, 25);
        holdMiddleBtn.MouseDown += (s, e) => ShowMouseHint("按住滚轮", Color.FromArgb(100, 100, 150));
        holdMiddleBtn.MouseUp += (s, e) => ShowMouseHint("松开滚轮", Color.FromArgb(100, 100, 150));
        mouseHintPanel.Controls.Add(holdMiddleBtn);
        currentX += holdMiddleBtn.Width + btnSpacing;

        // 滚轮向前
        Button scrollUpBtn = CreateMouseActionButton("滚轮向前", Color.FromArgb(150, 150, 70));
        scrollUpBtn.Location = new Point(currentX, 25);
        scrollUpBtn.Click += (s, e) => ShowMouseHint("滚轮向前滚动", Color.FromArgb(150, 150, 70));
        mouseHintPanel.Controls.Add(scrollUpBtn);
        currentX += scrollUpBtn.Width + btnSpacing;

        // 滚轮向后
        Button scrollDownBtn = CreateMouseActionButton("滚轮向后", Color.FromArgb(150, 120, 70));
        scrollDownBtn.Location = new Point(currentX, 25);
        scrollDownBtn.Click += (s, e) => ShowMouseHint("滚轮向后滚动", Color.FromArgb(150, 120, 70));
        mouseHintPanel.Controls.Add(scrollDownBtn);

        // 定时器用于清除提示
        mouseHintTimer = new System.Windows.Forms.Timer { Interval = 1500 };
        mouseHintTimer.Tick += (s, e) =>
        {
            if (mouseHintLabel != null && !mouseHintLabel.IsDisposed)
            {
                mouseHintLabel.Text = "鼠标操作提示";
                mouseHintLabel.BackColor = Color.Transparent;
                mouseHintLabel.ForeColor = Color.White;
            }
            mouseHintTimer.Stop();
        };
    }

    private Button CreateMouseActionButton(string text, Color backColor)
    {
        Button btn = new Button
        {
            Text = text,
            Size = new Size(72, 28),
            FlatStyle = FlatStyle.Flat,
            FlatAppearance = { BorderSize = 0 },
            BackColor = backColor,
            ForeColor = Color.White,
            Font = new Font("微软雅黑", 7, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        return btn;
    }

    private void ShowMouseHint(string action, Color hintColor)
    {
        if (mouseHintLabel == null) return;

        mouseHintLabel.Text = $"🖱️ {action}";
        mouseHintLabel.BackColor = hintColor;
        mouseHintLabel.ForeColor = Color.White;
        mouseHintLabel.Font = new Font("微软雅黑", 9, FontStyle.Bold);

        mouseHintTimer.Stop();
        mouseHintTimer.Start();
    }

    private void OpenSettings()
    {
        if (settingsForm == null || settingsForm.IsDisposed)
        {
            settingsForm = new SettingsForm(this);
        }
        settingsForm.Show();
        settingsForm.BringToFront();
    }

    public void UpdateOpacity(float value)
    {
        opacity = value;
        if (!demoMode)
            this.Opacity = opacity;
        SaveSettings();
    }

    public void UpdateZoom(int value)
    {
        currentZoom = value / 100f;
        ResizeAllKeys();
        SaveSettings();
    }

    public void UpdateSound(bool enabled)
    {
        soundEnabled = enabled;
        SaveSettings();
    }

    public void UpdateTopMost(bool enabled)
    {
        topMost = enabled;
        this.TopMost = topMost;
        SaveSettings();
    }

    public void UpdateDemoMode(bool enabled)
    {
        demoMode = enabled;

        if (demoMode)
        {
            // 开启演示模式：隐藏所有按键（除了设置按钮），窗体透明
            this.BackColor = Color.Black;
            this.TransparencyKey = Color.Black;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Opacity = 1.0;
            this.TopMost = topMost;

            foreach (Button btn in allKeys)
            {
                if (!originalColors.ContainsKey(btn))
                    originalColors[btn] = btn.BackColor;
                btn.Visible = false;
            }

            // 显示锁定键（如果开启）
            UpdateLockKeysVisibility();

            // 重新显示设置按钮
            Button settingsBtn = FindSettingsButton();
            if (settingsBtn != null) settingsBtn.Visible = true;

            // 演示模式下隐藏鼠标模块的按钮，只保留提示标签
            if (mouseHintPanel != null)
            {
                foreach (Control ctrl in mouseHintPanel.Controls)
                {
                    if (ctrl is Button btn)
                        btn.Visible = false;
                }
                if (mouseHintLabel != null)
                {
                    mouseHintLabel.Location = new Point(10, 18);
                    mouseHintLabel.Size = new Size(400, 28);
                    mouseHintLabel.Font = new Font("微软雅黑", 11, FontStyle.Bold);
                    mouseHintLabel.TextAlign = ContentAlignment.MiddleLeft;
                }
            }
        }
        else
        {
            // 关闭演示模式：恢复所有按键显示
            this.BackColor = customBackColor;
            this.TransparencyKey = Color.Empty;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.Opacity = opacity;
            this.TopMost = topMost;

            foreach (Button btn in allKeys)
            {
                btn.Visible = true;
                if (originalColors.ContainsKey(btn))
                {
                    btn.BackColor = originalColors[btn];
                }
                else
                {
                    RestoreButtonColor(btn);
                }
            }

            // 恢复鼠标模块的按钮显示
            if (mouseHintPanel != null)
            {
                foreach (Control ctrl in mouseHintPanel.Controls)
                {
                    if (ctrl is Button btn)
                        btn.Visible = true;
                }
                if (mouseHintLabel != null)
                {
                    mouseHintLabel.Location = new Point(10, 5);
                    mouseHintLabel.Size = new Size(200, 22);
                    mouseHintLabel.Font = new Font("微软雅黑", 9, FontStyle.Bold);
                    mouseHintLabel.TextAlign = ContentAlignment.MiddleLeft;
                }
            }
        }
        SaveSettings();
    }

    public void UpdateHighlightColor(Color color)
    {
        customHighlightColor = color;
        SaveSettings();
    }

    public Color GetHighlightColor() => customHighlightColor;
    public float GetCurrentOpacity() => opacity;
    public float GetCurrentZoom() => currentZoom * 100;
    public bool GetSoundEnabled() => soundEnabled;
    public bool GetDemoMode() => demoMode;
    public bool GetTopMost() => topMost;

    private Button FindSettingsButton()
    {
        foreach (Control ctrl in this.Controls)
        {
            if (ctrl is Button btn && btn.Text == "⚙️ 设置")
                return btn;
        }
        return null;
    }

    private void UpdateLockKeysVisibility()
    {
        if (!demoMode) return;

        // Caps Lock 键
        Button capsBtn = GetMainButtonByTag("Caps");
        if (capsBtn != null)
        {
            capsBtn.Visible = capsLockOn;
            if (capsLockOn)
            {
                capsBtn.BackColor = customHighlightColor;
                capsBtn.ForeColor = Color.White;
            }
        }

        // Num Lock 键
        Button numLockBtn = GetNumPadButtonByDisplay("NumLock");
        if (numLockBtn != null)
        {
            numLockBtn.Visible = numLockOn;
            if (numLockOn)
            {
                numLockBtn.BackColor = customHighlightColor;
                numLockBtn.ForeColor = Color.White;
            }
        }

        // Scroll Lock 键
        Button scrlkBtn = GetMainButtonByTag("Scrlk");
        if (scrlkBtn != null)
        {
            scrlkBtn.Visible = scrollLockOn;
            if (scrollLockOn)
            {
                scrlkBtn.BackColor = customHighlightColor;
                scrlkBtn.ForeColor = Color.White;
            }
        }
    }

    private void HighlightKeyPressDemo(Button btn)
    {
        if (!demoMode)
        {
            // 普通模式
            if (lastHighlightedButton != null && lastHighlightedButton != btn && !highlightedKeys.ContainsKey(lastHighlightedButton))
                RestoreButtonColor(lastHighlightedButton);
            btn.BackColor = customHighlightColor;
            btn.ForeColor = Color.Black;
            lastHighlightedButton = btn;
        }
        else
        {
            // 演示模式：显示当前按下的按键
            btn.Visible = true;
            btn.BackColor = customHighlightColor;
            btn.ForeColor = Color.White;
            btn.Font = new Font("微软雅黑", 9, FontStyle.Bold);

            // 判断是否是修饰键
            string tag = btn.Tag?.ToString() ?? "";
            bool isModifier = (tag == "Shift_L" || tag == "Shift_R" ||
                               tag == "Ctrl_L" || tag == "Ctrl_R" ||
                               tag == "Alt_L" || tag == "Alt_R");
            bool isLockKey = (tag == "Caps" || tag == "NumLock" || tag == "Scrlk");

            // 修饰键和锁定键不自动隐藏，普通键300ms后隐藏
            if (!isModifier && !isLockKey)
            {
                System.Windows.Forms.Timer hideTimer = new System.Windows.Forms.Timer { Interval = 300 };
                hideTimer.Tick += (s, e) =>
                {
                    if (demoMode && btn.Visible && !isModifier && !isLockKey)
                        btn.Visible = false;
                    hideTimer.Stop();
                    hideTimer.Dispose();
                };
                hideTimer.Start();
            }
        }
    }

    private void CreateIndicatorLights()
    {
        // 指示灯面板 - 放在小键盘上方
        Panel indicatorPanel = new Panel
        {
            Location = new Point(numpadX, startY + 5),
            Size = new Size(200, 35),
            BackColor = Color.FromArgb(50, 50, 60),
            BorderStyle = BorderStyle.FixedSingle
        };
        this.Controls.Add(indicatorPanel);
        indicatorPanel.BringToFront();

        // Caps Lock 指示灯
        capsLockLight = new Panel
        {
            Location = new Point(10, 8),
            Size = new Size(16, 16),
            BackColor = Color.Gray,
            BorderStyle = BorderStyle.FixedSingle
        };
        indicatorPanel.Controls.Add(capsLockLight);

        Label capsLockLabel = new Label
        {
            Text = "Caps",
            Location = new Point(30, 6),
            Size = new Size(40, 20),
            Font = new Font("微软雅黑", 7),
            ForeColor = Color.White
        };
        indicatorPanel.Controls.Add(capsLockLabel);

        // Num Lock 指示灯
        numLockLight = new Panel
        {
            Location = new Point(80, 8),
            Size = new Size(16, 16),
            BackColor = Color.Gray,
            BorderStyle = BorderStyle.FixedSingle
        };
        indicatorPanel.Controls.Add(numLockLight);

        Label numLockLabel = new Label
        {
            Text = "Num",
            Location = new Point(100, 6),
            Size = new Size(40, 20),
            Font = new Font("微软雅黑", 7),
            ForeColor = Color.White
        };
        indicatorPanel.Controls.Add(numLockLabel);

        // Scroll Lock 指示灯
        scrollLockLight = new Panel
        {
            Location = new Point(150, 8),
            Size = new Size(16, 16),
            BackColor = Color.Gray,
            BorderStyle = BorderStyle.FixedSingle
        };
        indicatorPanel.Controls.Add(scrollLockLight);

        Label scrollLockLabel = new Label
        {
            Text = "Scrl",
            Location = new Point(170, 6),
            Size = new Size(40, 20),
            Font = new Font("微软雅黑", 7),
            ForeColor = Color.White
        };
        indicatorPanel.Controls.Add(scrollLockLabel);
    }

    private void UpdateIndicatorLights()
    {
        capsLockOn = (GetKeyState(VK_CAPITAL) & 0x0001) != 0;
        if (capsLockLight != null)
        {
            capsLockLight.BackColor = capsLockOn ? Color.LimeGreen : Color.Gray;
            Button capsBtn = GetMainButtonByTag("Caps");
            if (capsBtn != null)
            {
                SetButtonHighlight(capsBtn, capsLockOn);
                capsBtn.ForeColor = capsLockOn ? Color.Yellow : Color.Black;
            }
        }

        bool newNumLockState = (GetKeyState(VK_NUMLOCK) & 0x0001) != 0;
        numLockOn = newNumLockState;
        if (numLockLight != null)
        {
            numLockLight.BackColor = newNumLockState ? Color.LimeGreen : Color.Gray;
        }

        // NumLock 键字体变黄色
        Button numLockBtn = GetNumPadButtonByDisplay("NumLock");
        if (numLockBtn != null)
        {
            numLockBtn.ForeColor = newNumLockState ? Color.Yellow : Color.Black;
        }

        if (newNumLockState != numLockState)
        {
            numLockState = newNumLockState;
            UpdateNumPadDisplay();
        }

        scrollLockOn = (GetKeyState(VK_SCROLL) & 0x0001) != 0;
        if (scrollLockLight != null)
        {
            scrollLockLight.BackColor = scrollLockOn ? Color.LimeGreen : Color.Gray;
        }

        // Scroll Lock 键字体变黄色
        Button scrlkBtn = GetMainButtonByTag("Scrlk");
        if (scrlkBtn != null)
        {
            scrlkBtn.ForeColor = scrollLockOn ? Color.Yellow : Color.Black;
        }

        // 演示模式下更新锁定键的显示
        if (demoMode)
        {
            UpdateLockKeysVisibility();
        }
    }

    private void UpdateNumPadDisplay()
    {
        foreach (var kvp in numPadButtonsByDisplay)
        {
            string displayName = kvp.Key;
            Button btn = kvp.Value;

            if (numLockState)
            {
                switch (displayName)
                {
                    case "7": btn.Text = "7"; btn.Tag = "Num7"; break;
                    case "8": btn.Text = "8"; btn.Tag = "Num8"; break;
                    case "9": btn.Text = "9"; btn.Tag = "Num9"; break;
                    case "4": btn.Text = "4"; btn.Tag = "Num4"; break;
                    case "5": btn.Text = "5"; btn.Tag = "Num5"; break;
                    case "6": btn.Text = "6"; btn.Tag = "Num6"; break;
                    case "1": btn.Text = "1"; btn.Tag = "Num1"; break;
                    case "2": btn.Text = "2"; btn.Tag = "Num2"; break;
                    case "3": btn.Text = "3"; btn.Tag = "Num3"; break;
                    case "0": btn.Text = "0"; btn.Tag = "Num0"; break;
                    case ".": btn.Text = "."; btn.Tag = "NumDecimal"; break;
                    case "NumLock": btn.Text = "NumLock"; btn.Tag = "NumLock"; break;
                    case "/": btn.Text = "/"; btn.Tag = "NumDivide"; break;
                    case "*": btn.Text = "*"; btn.Tag = "NumMultiply"; break;
                    case "-": btn.Text = "-"; btn.Tag = "NumSubtract"; break;
                    case "+": btn.Text = "+"; btn.Tag = "NumAdd"; break;
                    case "Enter": btn.Text = "Enter"; btn.Tag = "NumEnter"; break;
                }
            }
            else
            {
                switch (displayName)
                {
                    case "7": btn.Text = "Home"; btn.Tag = "NumHome"; break;
                    case "8": btn.Text = "↑"; btn.Tag = "NumUp"; break;
                    case "9": btn.Text = "PgUp"; btn.Tag = "NumPgUp"; break;
                    case "4": btn.Text = "←"; btn.Tag = "NumLeft"; break;
                    case "5": btn.Text = ""; btn.Tag = "Num5"; break;
                    case "6": btn.Text = "→"; btn.Tag = "NumRight"; break;
                    case "1": btn.Text = "End"; btn.Tag = "NumEnd"; break;
                    case "2": btn.Text = "↓"; btn.Tag = "NumDown"; break;
                    case "3": btn.Text = "PgDn"; btn.Tag = "NumPgDn"; break;
                    case "0": btn.Text = "Ins"; btn.Tag = "NumInsert"; break;
                    case ".": btn.Text = "Del"; btn.Tag = "NumDelete"; break;
                    case "NumLock": btn.Text = "NumLock"; btn.Tag = "NumLock"; break;
                    case "/": btn.Text = "/"; btn.Tag = "NumDivide"; break;
                    case "*": btn.Text = "*"; btn.Tag = "NumMultiply"; break;
                    case "-": btn.Text = "-"; btn.Tag = "NumSubtract"; break;
                    case "+": btn.Text = "+"; btn.Tag = "NumAdd"; break;
                    case "Enter": btn.Text = "Enter"; btn.Tag = "NumEnter"; break;
                }
            }

            if (btn.Text == "↑" || btn.Text == "↓" || btn.Text == "←" || btn.Text == "→")
            {
                btn.Font = new Font("微软雅黑", 10, FontStyle.Bold);
            }
            else if (btn.Text.Length > 3)
            {
                btn.Font = new Font("微软雅黑", 7, FontStyle.Bold);
            }
            else
            {
                btn.Font = new Font("微软雅黑", 9, FontStyle.Bold);
            }
        }
    }

    private void InstallKeyboardHook()
    {
        keyboardHookProc = KeyboardHookCallback;
        using (System.Diagnostics.Process curProcess = System.Diagnostics.Process.GetCurrentProcess())
        using (System.Diagnostics.ProcessModule curModule = curProcess.MainModule)
        {
            keyboardHookId = SetWindowsHookEx(WH_KEYBOARD_LL, keyboardHookProc,
                GetModuleHandle(curModule.ModuleName), 0);
        }
    }

    private IntPtr KeyboardHookCallback(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode >= 0)
        {
            int vkCode = Marshal.ReadInt32(lParam);
            Keys key = (Keys)vkCode;

            bool isKeyDown = (wParam == (IntPtr)WM_KEYDOWN || wParam == (IntPtr)WM_SYSKEYDOWN);
            bool isKeyUp = (wParam == (IntPtr)WM_KEYUP || wParam == (IntPtr)WM_SYSKEYUP);

            bool isArrowKey = (key == Keys.Up || key == Keys.Down || key == Keys.Left || key == Keys.Right);

            // 方向键处理
            if (isArrowKey && isKeyDown)
            {
                if (!isProcessingKey)
                {
                    isProcessingKey = true;
                    Button btn = GetButtonFromPhysicalKey(key);
                    if (btn != null) HighlightKeyPressDemo(btn);
                    resetTimer.Start();
                }
                if (soundEnabled) System.Media.SystemSounds.Beep.Play();
            }

            // 修饰键处理
            if (key == Keys.LShiftKey)
            {
                leftShiftPressed = isKeyDown;
                UpdateModifierKeyHighlight("Shift_L", leftShiftPressed);
            }
            else if (key == Keys.RShiftKey)
            {
                rightShiftPressed = isKeyDown;
                UpdateModifierKeyHighlight("Shift_R", rightShiftPressed);
            }
            else if (key == Keys.LControlKey)
            {
                leftCtrlPressed = isKeyDown;
                UpdateModifierKeyHighlight("Ctrl_L", leftCtrlPressed);
            }
            else if (key == Keys.RControlKey)
            {
                rightCtrlPressed = isKeyDown;
                UpdateModifierKeyHighlight("Ctrl_R", rightCtrlPressed);
            }
            else if (key == Keys.LMenu)
            {
                leftAltPressed = isKeyDown;
                UpdateModifierKeyHighlight("Alt_L", leftAltPressed);
            }
            else if (key == Keys.RMenu)
            {
                rightAltPressed = isKeyDown;
                UpdateModifierKeyHighlight("Alt_R", rightAltPressed);
            }
            else if (key == Keys.NumLock && isKeyDown)
            {
                isProcessingKey = true;
                Button numLockBtn = GetNumPadButtonByDisplay("NumLock");
                if (numLockBtn != null) HighlightKeyPressDemo(numLockBtn);
                resetTimer.Start();
            }
            else if (key == Keys.CapsLock && isKeyDown)
            {
                isProcessingKey = true;
                Button capsBtn = GetMainButtonByTag("Caps");
                if (capsBtn != null) HighlightKeyPressDemo(capsBtn);
                resetTimer.Start();
            }
            else if (key == Keys.Scroll && isKeyDown)
            {
                isProcessingKey = true;
                Button scrlkBtn = GetMainButtonByTag("Scrlk");
                if (scrlkBtn != null) HighlightKeyPressDemo(scrlkBtn);
                resetTimer.Start();
            }
            else if (isKeyDown && !isArrowKey && key != Keys.NumLock && key != Keys.CapsLock && key != Keys.Scroll)
            {
                if (isProcessingKey) return CallNextHookEx(keyboardHookId, nCode, wParam, lParam);
                isProcessingKey = true;
                Button btn = GetButtonFromPhysicalKey(key);
                if (btn != null) HighlightKeyPressDemo(btn);
                resetTimer.Start();
            }

            if (isKeyDown && soundEnabled && !isArrowKey) System.Media.SystemSounds.Beep.Play();
        }
        return CallNextHookEx(keyboardHookId, nCode, wParam, lParam);
    }

    private string GetTargetDisplayFromKey(Keys key)
    {
        switch (key)
        {
            case Keys.Home: return "Home";
            case Keys.End: return "End";
            case Keys.PageUp: return "PgUp";
            case Keys.PageDown: return "PgDn";
            case Keys.Up: return "↑";
            case Keys.Down: return "↓";
            case Keys.Left: return "←";
            case Keys.Right: return "→";
            case Keys.Insert: return "Ins";
            case Keys.Delete: return "Del";
            default: return null;
        }
    }

    private Button GetButtonFromPhysicalKey(Keys key)
    {
        Button numPadBtn = GetNumPadButtonFromPhysicalKey(key);
        if (numPadBtn != null) return numPadBtn;
        return GetMainKeyboardButtonFromKey(key);
    }

    private Button GetNumPadButtonFromPhysicalKey(Keys key)
    {
        switch (key)
        {
            case Keys.NumPad0: return GetNumPadButtonByDisplay("0");
            case Keys.NumPad1: return GetNumPadButtonByDisplay("1");
            case Keys.NumPad2: return GetNumPadButtonByDisplay("2");
            case Keys.NumPad3: return GetNumPadButtonByDisplay("3");
            case Keys.NumPad4: return GetNumPadButtonByDisplay("4");
            case Keys.NumPad5: return GetNumPadButtonByDisplay("5");
            case Keys.NumPad6: return GetNumPadButtonByDisplay("6");
            case Keys.NumPad7: return GetNumPadButtonByDisplay("7");
            case Keys.NumPad8: return GetNumPadButtonByDisplay("8");
            case Keys.NumPad9: return GetNumPadButtonByDisplay("9");
            case Keys.Decimal: return GetNumPadButtonByDisplay(".");
            case Keys.Divide: return GetNumPadButtonByDisplay("/");
            case Keys.Multiply: return GetNumPadButtonByDisplay("*");
            case Keys.Subtract: return GetNumPadButtonByDisplay("-");
            case Keys.Add: return GetNumPadButtonByDisplay("+");
            case Keys.NumLock: return GetNumPadButtonByDisplay("NumLock");
            case Keys.Enter: return GetNumPadButtonByDisplay("Enter");
        }

        if (!numLockState)
        {
            string targetDisplay = GetTargetDisplayFromKey(key);
            if (!string.IsNullOrEmpty(targetDisplay))
            {
                Button btn = GetNumPadButtonByDisplay(targetDisplay);
                if (btn != null) return btn;
            }
        }
        return null;
    }

    private Button GetNumPadButtonByDisplay(string displayText)
    {
        if (numPadButtonsByDisplay.ContainsKey(displayText))
            return numPadButtonsByDisplay[displayText];
        return null;
    }

    private string GetBaseTagFromKey(Keys key)
    {
        switch (key)
        {
            case Keys.Oemtilde: return "`";
            case Keys.D1: return "1";
            case Keys.D2: return "2";
            case Keys.D3: return "3";
            case Keys.D4: return "4";
            case Keys.D5: return "5";
            case Keys.D6: return "6";
            case Keys.D7: return "7";
            case Keys.D8: return "8";
            case Keys.D9: return "9";
            case Keys.D0: return "0";
            case Keys.OemMinus: return "-";
            case Keys.Oemplus: return "=";
            case Keys.OemOpenBrackets: return "[";
            case Keys.OemCloseBrackets: return "]";
            case Keys.OemBackslash: return "\\";
            case Keys.OemPipe: return "\\";
            case Keys.OemSemicolon: return ";";
            case Keys.OemQuotes: return "'";
            case Keys.Oemcomma: return ",";
            case Keys.OemPeriod: return ".";
            case Keys.OemQuestion: return "/";
            default:
                if (key >= Keys.A && key <= Keys.Z)
                    return ((char)('A' + (key - Keys.A))).ToString();
                return null;
        }
    }

    private Button GetMainKeyboardButtonFromKey(Keys key)
    {
        string tag = GetBaseTagFromKey(key);
        if (!string.IsNullOrEmpty(tag))
            return GetMainButtonByTag(tag);

        switch (key)
        {
            case Keys.Space: return GetMainButtonByTag("Space");
            case Keys.Return: return GetMainButtonByTag("Enter");
            case Keys.Back: return GetMainButtonByTag("Backspace");
            case Keys.Tab: return GetMainButtonByTag("Tab");
            case Keys.Escape: return GetMainButtonByTag("Esc");
            case Keys.Delete: return GetMainButtonByTag("Del");
            case Keys.Insert: return GetMainButtonByTag("Ins");
            case Keys.Home: return GetMainButtonByTag("Home");
            case Keys.End: return GetMainButtonByTag("End");
            case Keys.PageUp: return GetMainButtonByTag("PgUp");
            case Keys.PageDown: return GetMainButtonByTag("PgDn");
            case Keys.Up: return GetMainButtonByTag("↑");
            case Keys.Down: return GetMainButtonByTag("↓");
            case Keys.Left: return GetMainButtonByTag("←");
            case Keys.Right: return GetMainButtonByTag("→");
            case Keys.CapsLock: return GetMainButtonByTag("Caps");
            case Keys.LShiftKey: return GetMainButtonByTag("Shift_L");
            case Keys.RShiftKey: return GetMainButtonByTag("Shift_R");
            case Keys.LControlKey: return GetMainButtonByTag("Ctrl_L");
            case Keys.RControlKey: return GetMainButtonByTag("Ctrl_R");
            case Keys.LMenu: return GetMainButtonByTag("Alt_L");
            case Keys.RMenu: return GetMainButtonByTag("Alt_R");
            case Keys.LWin: return GetMainButtonByTag("Win_L");
            case Keys.RWin: return GetMainButtonByTag("Win_R");
            case Keys.Apps: return GetMainButtonByTag("Menu");
            case Keys.F1: return GetMainButtonByTag("F1");
            case Keys.F2: return GetMainButtonByTag("F2");
            case Keys.F3: return GetMainButtonByTag("F3");
            case Keys.F4: return GetMainButtonByTag("F4");
            case Keys.F5: return GetMainButtonByTag("F5");
            case Keys.F6: return GetMainButtonByTag("F6");
            case Keys.F7: return GetMainButtonByTag("F7");
            case Keys.F8: return GetMainButtonByTag("F8");
            case Keys.F9: return GetMainButtonByTag("F9");
            case Keys.F10: return GetMainButtonByTag("F10");
            case Keys.F11: return GetMainButtonByTag("F11");
            case Keys.F12: return GetMainButtonByTag("F12");
            default: return null;
        }
    }

    private Button GetMainButtonByTag(string tag)
    {
        if (mainKeyboardButtons.ContainsKey(tag))
            return mainKeyboardButtons[tag];
        return null;
    }

    private void UpdateModifierKeyHighlight(string tag, bool isPressed)
    {
        Button btn = GetMainButtonByTag(tag);
        if (btn != null)
        {
            SetButtonHighlight(btn, isPressed);

            // 演示模式下处理修饰键的显示/隐藏
            if (demoMode)
            {
                if (isPressed)
                {
                    btn.Visible = true;
                    btn.BackColor = customHighlightColor;
                    btn.ForeColor = Color.White;
                }
                else
                {
                    // 检查同类型修饰键是否还有按下的
                    bool otherPressed = false;
                    if (tag == "Shift_L" || tag == "Shift_R")
                        otherPressed = leftShiftPressed || rightShiftPressed;
                    else if (tag == "Ctrl_L" || tag == "Ctrl_R")
                        otherPressed = leftCtrlPressed || rightCtrlPressed;
                    else if (tag == "Alt_L" || tag == "Alt_R")
                        otherPressed = leftAltPressed || rightAltPressed;

                    if (!otherPressed)
                    {
                        System.Windows.Forms.Timer hideTimer = new System.Windows.Forms.Timer { Interval = 50 };
                        hideTimer.Tick += (s, e) =>
                        {
                            if (demoMode && btn != null)
                                btn.Visible = false;
                            hideTimer.Stop();
                            hideTimer.Dispose();
                        };
                        hideTimer.Start();
                    }
                }
            }
        }
    }

    private void SetButtonHighlight(Button btn, bool highlight)
    {
        if (btn.InvokeRequired) { btn.Invoke(new Action(() => SetButtonHighlight(btn, highlight))); return; }
        if (highlight)
        {
            if (!highlightedKeys.ContainsKey(btn)) highlightedKeys[btn] = btn.BackColor;
            btn.BackColor = customHighlightColor;
            btn.ForeColor = Color.Black;
        }
        else
        {
            if (highlightedKeys.ContainsKey(btn)) { btn.BackColor = highlightedKeys[btn]; highlightedKeys.Remove(btn); }
            else { RestoreButtonColor(btn); }
            btn.ForeColor = Color.Black;
        }
    }

    private void RestoreButtonColor(Button btn)
    {
        if (btn.IsDisposed) return;
        string displayText = btn.Text;
        string tagText = btn.Tag?.ToString() ?? "";
        string rawKey = displayText;
        if (rawKey.Contains("\n")) { string[] lines = rawKey.Split('\n'); rawKey = lines[1]; }

        if (tagText.StartsWith("Num"))
        {
            if (rawKey == "NumLock" || rawKey == "7" || rawKey == "4" || rawKey == "1" ||
                rawKey == "Home" || rawKey == "End" || rawKey == "PgUp" || rawKey == "PgDn")
                btn.BackColor = Color.FromArgb(100, 200, 100);
            else if (rawKey == "/" || rawKey == "8" || rawKey == "5" || rawKey == "2" ||
                     rawKey == "↑" || rawKey == "↓" || rawKey == "←" || rawKey == "→")
                btn.BackColor = Color.FromArgb(100, 150, 220);
            else if (rawKey == "*" || rawKey == "9" || rawKey == "6" || rawKey == "3" || rawKey == "." ||
                     rawKey == "Ins" || rawKey == "Del")
                btn.BackColor = Color.FromArgb(220, 200, 100);
            else if (rawKey == "-" || rawKey == "+" || rawKey == "Enter")
                btn.BackColor = Color.FromArgb(220, 120, 120);
            else if (rawKey == "0")
                btn.BackColor = Color.FromArgb(220, 150, 180);
            else
                btn.BackColor = Color.FromArgb(210, 210, 220);
            btn.Font = new Font("微软雅黑", 8);
            return;
        }

        if (rawKey == "Esc" || (rawKey.StartsWith("F") && rawKey.Length <= 3) ||
            rawKey == "PrtSc" || rawKey == "Scrlk" || rawKey == "Pause" ||
            rawKey == "Ins" || rawKey == "Home" || rawKey == "PgUp" ||
            rawKey == "Del" || rawKey == "End" || rawKey == "PgDn")
            btn.BackColor = Color.FromArgb(200, 200, 210);
        else if (rawKey == "Backspace" || rawKey == "Tab" || rawKey == "Caps" ||
                 rawKey == "Shift" || rawKey == "Ctrl" || rawKey == "Alt" ||
                 rawKey == "Win" || rawKey == "Enter" || rawKey == "Menu")
            btn.BackColor = Color.FromArgb(190, 190, 200);
        else if (rawKey == "↑" || rawKey == "↓" || rawKey == "←" || rawKey == "→")
            btn.BackColor = Color.FromArgb(180, 180, 195);
        else
            btn.BackColor = Color.FromArgb(235, 235, 240);
    }

    private void CreateKeyboard()
    {
        keyboardPanel = new Panel
        {
            Location = new Point(0, 45),
            Size = new Size(this.ClientSize.Width, this.ClientSize.Height - 105),
            AutoScroll = true,
            BackColor = Color.Transparent
        };
        keyboardPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        this.Controls.Add(keyboardPanel);
        keyboardPanel.BringToFront();

        int baseKeyWidth = 50;
        int keyHeight = 50;
        int margin = 3;
        int lineHeight = keyHeight + margin;

        var funcRow0 = new List<(string display, string tag, float width)>
        {
            ("Esc", "Esc", 1.0f),
            ("F1", "F1", 1.0f), ("F2", "F2", 1.0f), ("F3", "F3", 1.0f), ("F4", "F4", 1.0f),
            ("", "", 0.5f),
            ("F5", "F5", 1.0f), ("F6", "F6", 1.0f), ("F7", "F7", 1.0f), ("F8", "F8", 1.0f),
            ("", "", 0.5f),
            ("F9", "F9", 1.0f), ("F10", "F10", 1.0f), ("F11", "F11", 1.0f), ("F12", "F12", 1.0f),
            ("", "", 1.72f),
            ("PrtSc", "PrtSc", 1.0f), ("Scrlk", "Scrlk", 1.0f), ("Pause", "Pause", 1.0f)
        };
        CreateMainRow(funcRow0, functionKeyX, startY + lineHeight * 0, baseKeyWidth, keyHeight, margin);

        var mainRow1 = new List<(string display, string tag, float width)>
        {
            ("`", "`", 1.0f), ("1", "1", 1.0f), ("2", "2", 1.0f), ("3", "3", 1.0f),
            ("4", "4", 1.0f), ("5", "5", 1.0f), ("6", "6", 1.0f), ("7", "7", 1.0f),
            ("8", "8", 1.0f), ("9", "9", 1.0f), ("0", "0", 1.0f), ("-", "-", 1.0f),
            ("=", "=", 1.0f), ("Backspace", "Backspace", 2.0f)
        };
        var editRow1 = new List<(string display, string tag, float width)>
        {
            ("Ins", "Ins", 1.0f), ("Home", "Home", 1.0f), ("PgUp", "PgUp", 1.0f)
        };
        CreateMainRow(mainRow1, mainKeyboardX, startY + lineHeight * 1, baseKeyWidth, keyHeight, margin);
        CreateMainRow(editRow1, editKeyX, startY + lineHeight * 1, baseKeyWidth, keyHeight, margin);

        var mainRow2 = new List<(string display, string tag, float width)>
        {
            ("Tab", "Tab", 1.5f), ("Q", "Q", 1.0f), ("W", "W", 1.0f), ("E", "E", 1.0f),
            ("R", "R", 1.0f), ("T", "T", 1.0f), ("Y", "Y", 1.0f), ("U", "U", 1.0f),
            ("I", "I", 1.0f), ("O", "O", 1.0f), ("P", "P", 1.0f), ("[", "[", 1.0f),
            ("]", "]", 1.0f), ("\\", "\\", 1.5f)
        };
        var editRow2 = new List<(string display, string tag, float width)>
        {
            ("Del", "Del", 1.0f), ("End", "End", 1.0f), ("PgDn", "PgDn", 1.0f)
        };
        CreateMainRow(mainRow2, mainKeyboardX, startY + lineHeight * 2, baseKeyWidth, keyHeight, margin);
        CreateMainRow(editRow2, editKeyX, startY + lineHeight * 2, baseKeyWidth, keyHeight, margin);

        var mainRow3 = new List<(string display, string tag, float width)>
        {
            ("Caps", "Caps", 1.8f), ("A", "A", 1.0f), ("S", "S", 1.0f), ("D", "D", 1.0f),
            ("F", "F", 1.0f), ("G", "G", 1.0f), ("H", "H", 1.0f), ("J", "J", 1.0f),
            ("K", "K", 1.0f), ("L", "L", 1.0f), (";", ";", 1.0f), ("'", "'", 1.0f),
            ("Enter", "Enter", 2.2f)
        };
        CreateMainRow(mainRow3, mainKeyboardX, startY + lineHeight * 3, baseKeyWidth, keyHeight, margin);

        var mainRow4 = new List<(string display, string tag, float width)>
        {
            ("Shift", "Shift_L", 2.0f), ("Z", "Z", 1.0f), ("X", "X", 1.0f), ("C", "C", 1.0f),
            ("V", "V", 1.0f), ("B", "B", 1.0f), ("N", "N", 1.0f), ("M", "M", 1.0f),
            (",", ",", 1.0f), (".", ".", 1.0f), ("/", "/", 1.0f), ("Shift", "Shift_R", 3f)
        };
        var arrowRow1 = new List<(string display, string tag, float width)>
        {
            ("", "", 1.0f),
            ("↑", "↑", 1.0f)
        };
        CreateMainRow(mainRow4, mainKeyboardX, startY + lineHeight * 4, baseKeyWidth, keyHeight, margin);
        CreateMainRow(arrowRow1, arrowKeyX, startY + lineHeight * 4, baseKeyWidth, keyHeight, margin);

        var mainRow5 = new List<(string display, string tag, float width)>
        {
            ("Ctrl", "Ctrl_L", 1.3f), ("Win", "Win_L", 1.3f), ("Alt", "Alt_L", 1.3f),
            ("Space", "Space", 6.0f),
            ("Alt", "Alt_R", 1.3f), ("Win", "Win_R", 1.3f), ("Menu", "Menu", 1.3f),
            ("Ctrl", "Ctrl_R", 1.5f)
        };
        var arrowRow2 = new List<(string display, string tag, float width)>
        {
            ("←", "←", 1.0f), ("↓", "↓", 1.0f), ("→", "→", 1.0f)
        };
        CreateMainRow(mainRow5, mainKeyboardX, startY + lineHeight * 5, baseKeyWidth, keyHeight, margin);
        CreateMainRow(arrowRow2, arrowKeyX, startY + lineHeight * 5, baseKeyWidth, keyHeight, margin);

        var numRow1 = new List<(string display, string tag, float width)>
        {
            ("NumLock", "NumLock", 1.0f), ("/", "NumDivide", 1.0f),
            ("*", "NumMultiply", 1.0f), ("-", "NumSubtract", 1.0f)
        };
        var numRow2 = new List<(string display, string tag, float width)>
        {
            ("7", "Num7", 1.0f), ("8", "Num8", 1.0f), ("9", "Num9", 1.0f), ("+", "NumAdd", 1.0f)
        };
        var numRow3 = new List<(string display, string tag, float width)>
        {
            ("4", "Num4", 1.0f), ("5", "Num5", 1.0f), ("6", "Num6", 1.0f)
        };
        var numRow4 = new List<(string display, string tag, float width)>
        {
            ("1", "Num1", 1.0f), ("2", "Num2", 1.0f), ("3", "Num3", 1.0f)
        };
        var numRow5 = new List<(string display, string tag, float width)>
        {
            ("0", "Num0", 2.0f), (".", "NumDecimal", 1.0f), ("Enter", "NumEnter", 1.0f)
        };

        CreateNumPadRow(numRow1, numpadX, startY + lineHeight * 1, baseKeyWidth, keyHeight, margin);
        CreateNumPadRow(numRow2, numpadX, startY + lineHeight * 2, baseKeyWidth, keyHeight, margin);
        CreateNumPadRow(numRow3, numpadX, startY + lineHeight * 3, baseKeyWidth, keyHeight, margin);
        CreateNumPadRow(numRow4, numpadX, startY + lineHeight * 4, baseKeyWidth, keyHeight, margin);
        CreateNumPadRow(numRow5, numpadX, startY + lineHeight * 5, baseKeyWidth, keyHeight, margin);
    }

    private void CreateMainRow(List<(string display, string tag, float width)> keys, int startX, int startY, int baseWidth, int height, int margin)
    {
        int currentX = startX;
        foreach (var key in keys)
        {
            int keyWidth = (int)(baseWidth * key.width);
            Button btn = CreateButton(key.display, key.tag, keyWidth, height, currentX, startY);
            keyboardPanel.Controls.Add(btn);
            allKeys.Add(btn);
            if (!string.IsNullOrEmpty(key.tag) && !mainKeyboardButtons.ContainsKey(key.tag))
                mainKeyboardButtons[key.tag] = btn;
            currentX += keyWidth + margin;
        }
    }

    private void CreateNumPadRow(List<(string display, string tag, float width)> keys, int startX, int startY, int baseWidth, int height, int margin)
    {
        int currentX = startX;
        foreach (var key in keys)
        {
            int keyWidth = (int)(baseWidth * key.width);
            Button btn = CreateButton(key.display, key.tag, keyWidth, height, currentX, startY);
            keyboardPanel.Controls.Add(btn);
            allKeys.Add(btn);
            if (!numPadButtonsByDisplay.ContainsKey(key.display))
                numPadButtonsByDisplay[key.display] = btn;
            currentX += keyWidth + margin;
        }
    }

    private Button CreateButton(string displayText, string tagText, int width, int height, int x, int y)
    {
        Button btn = new Button
        {
            Text = displayText,
            Tag = tagText,
            Location = new Point(x, y),
            Size = new Size(width, height),
            FlatStyle = FlatStyle.Flat,
            FlatAppearance = { BorderSize = 2, BorderColor = Color.FromArgb(100, 100, 110) },
            BackColor = Color.FromArgb(245, 245, 250),
            Font = new Font("微软雅黑", 9, FontStyle.Bold),
            ForeColor = Color.Black,
            TextAlign = ContentAlignment.MiddleCenter
        };
        btn.Click += Btn_Click;

        if (string.IsNullOrEmpty(displayText))
        {
            btn.Visible = false;
            btn.Enabled = false;
            btn.BackColor = Color.Transparent;
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        SetDoubleSymbolDisplay(btn, displayText);
        SetFingerColorBorder(btn, displayText, tagText);

        return btn;
    }

    private void SetDoubleSymbolDisplay(Button btn, string keyText)
    {
        if (doubleSymbolMap.ContainsKey(keyText))
        {
            var symbols = doubleSymbolMap[keyText];
            btn.Text = $"{symbols.upper}\n{symbols.lower}";
            btn.Font = new Font("微软雅黑", 7, FontStyle.Bold);
            btn.TextAlign = ContentAlignment.MiddleCenter;
        }
    }

    private void SetFingerColorBorder(Button btn, string displayText, string tagText)
    {
        bool isNumPad = tagText.StartsWith("Num");
        Color borderColor = Color.Gray;

        if (isNumPad)
        {
            string key = displayText;
            if (key.Contains("\n")) { string[] lines = key.Split('\n'); key = lines[1]; }

            if (key == "NumLock" || key == "7" || key == "4" || key == "1" ||
                key == "Home" || key == "End" || key == "PgUp" || key == "PgDn")
                borderColor = Color.LightGreen;
            else if (key == "/" || key == "8" || key == "5" || key == "2" ||
                     key == "↑" || key == "↓" || key == "←" || key == "→")
                borderColor = Color.LightBlue;
            else if (key == "*" || key == "9" || key == "6" || key == "3" || key == "." ||
                     key == "Ins" || key == "Del")
                borderColor = Color.LightYellow;
            else if (key == "-" || key == "+" || key == "Enter")
                borderColor = Color.LightCoral;
            else if (key == "0")
                borderColor = Color.LightPink;
            else
                borderColor = Color.DimGray;
        }
        else
        {
            string key = displayText;
            if (key.Contains("\n")) { string[] lines = key.Split('\n'); key = lines[1]; }

            if (key == "`" || key == "1" || key == "Q" || key == "A" || key == "Z" ||
                tagText == "Esc" || tagText == "Tab" || tagText == "Caps" ||
                tagText == "Shift_L" || tagText == "Ctrl_L")
                borderColor = Color.Red;
            else if (key == "2" || key == "W" || key == "S" || key == "X")
                borderColor = Color.LimeGreen;
            else if (key == "3" || key == "E" || key == "D" || key == "C")
                borderColor = Color.DodgerBlue;
            else if (key == "4" || key == "5" || key == "R" || key == "T" || key == "F" || key == "G" || key == "V" || key == "B")
                borderColor = Color.Gold;
            else if (key == "6" || key == "Y" || key == "U" || key == "H" || key == "J" || key == "N" || key == "M")
                borderColor = Color.MediumPurple;
            else if (key == "8" || key == "I" || key == "K" || key == ",")
                borderColor = Color.Orange;
            else if (key == "9" || key == "O" || key == "L" || key == ".")
                borderColor = Color.Cyan;
            else if (key == "0" || key == "-" || key == "=" || key == "P" || key == "[" || key == "]" ||
                     key == "\\" || key == ";" || key == "'" || key == "/" ||
                     tagText == "Backspace" || tagText == "Enter" || tagText == "Shift_R" ||
                     tagText == "Ctrl_R" || tagText == "Menu")
                borderColor = Color.SaddleBrown;
            else if (tagText == "Space" || tagText == "Alt_L" || tagText == "Alt_R" ||
                     tagText == "Win_L" || tagText == "Win_R")
                borderColor = Color.HotPink;
        }

        btn.FlatAppearance.BorderSize = 2;
        btn.FlatAppearance.BorderColor = borderColor;
    }

    private void Btn_Click(object sender, EventArgs e)
    {
        Button btn = sender as Button;
        if (btn == null) return;

        if (isProcessingKey) return;
        isProcessingKey = true;

        if (soundEnabled) System.Media.SystemSounds.Beep.Play();

        HighlightKeyPressDemo(btn);

        System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = 200 };
        timer.Tick += (s, ev) =>
        {
            if (!demoMode && lastHighlightedButton == btn && !highlightedKeys.ContainsKey(btn))
            {
                RestoreButtonColor(btn);
                lastHighlightedButton = null;
            }
            isProcessingKey = false;
            timer.Stop(); timer.Dispose();
        };
        timer.Start();
    }

    private void ResizeAllKeys()
    {
        if (keyboardPanel == null) return;
        keyboardPanel.SuspendLayout();
        foreach (Button btn in allKeys)
        {
            float newFontSize = 9 * currentZoom;
            if (btn.Text.Contains("\n")) newFontSize = 7 * currentZoom;
            btn.Font = new Font("微软雅黑", newFontSize, FontStyle.Bold);
        }
        keyboardPanel.ResumeLayout();
        keyboardPanel.Invalidate();
    }

    private Dictionary<Button, Color> highlightedKeys = new Dictionary<Button, Color>();

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        if (keyboardPanel != null)
            keyboardPanel.Size = new Size(this.ClientSize.Width, this.ClientSize.Height - 105);
        if (mouseHintPanel != null)
            mouseHintPanel.Width = this.ClientSize.Width;
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (keyboardHookId != IntPtr.Zero) UnhookWindowsHookEx(keyboardHookId);
        if (mouseHookId != IntPtr.Zero) UnhookWindowsHookEx(mouseHookId);
        if (settingsForm != null && !settingsForm.IsDisposed) settingsForm.Close();
        base.OnFormClosing(e);
    }
}