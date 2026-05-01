# 虚拟键盘开发教程 - 从零到完整项目

## 教程概述

本教程面向**完全零基础的新手**，使用 **Visual Studio 2026**、**.NET 10**、**Windows 10/11 64位** 环境，从空白项目开始，一步步构建一个功能完整的虚拟键盘应用程序。

每个阶段都有：📖 **知识点讲解** + 💻 **代码实现** + 🧪 **测试验证**

------

## 第一阶段：项目创建与基础窗体

### 🎯 本阶段目标

- 创建 Windows 窗体项目
- 理解窗体基本属性
- 运行第一个程序

### 📖 知识点

- **Windows Forms**：Windows 桌面应用程序的开发框架
- **窗体(Form)**：应用程序的窗口
- **属性(Property)**：控制控件外观和行为的设置

### 💻 步骤1：创建项目

1. 打开 Visual Studio 2026
2. 点击 **创建新项目**
3. 在模板搜索框输入 `Windows 窗体应用`
4. 选择 **Windows 窗体应用**（注意不要选 .NET Framework 版本）
5. 配置项目：
   - 项目名称：`VirtualKeyboard`
   - 位置：`D:\Projects\`（或你喜欢的目录）
   - 解决方案名称：`VirtualKeyboard`（保持与项目名相同）
6. 点击 **创建**

### 💻 步骤2：了解自动生成的代码

VS 会自动创建两个文件：

- `Form1.cs` - 窗体的逻辑代码（我们主要在这里写代码）
- `Form1.Designer.cs` - 设计器自动生成的代码（一般不手动修改）

### 💻 步骤3：修改窗体属性

打开 `Form1.cs`，在构造函数中添加以下代码：

csharp

```
using System;
using System.Drawing;      // 添加这行 - 用于颜色和大小
using System.Windows.Forms; // 添加这行 - 用于窗体控件

namespace VirtualKeyboard;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
        
        // ========== 窗体基本设置 ==========
        this.Text = "虚拟键盘";                    // 窗口标题
        this.Size = new Size(400, 200);            // 窗口大小 (宽, 高)
        this.StartPosition = FormStartPosition.CenterScreen;  // 启动时居中
        this.BackColor = Color.FromArgb(40, 40, 45); // 背景色 (深灰色)
        this.FormBorderStyle = FormBorderStyle.Sizable; // 可调整大小
        // ===================================
    }
}
```



### 🧪 测试1

1. 按 `F5` 运行程序
2. 你应该看到一个深灰色的窗口，标题为"虚拟键盘"
3. 可以拖动窗口边缘调整大小

> ✅ **测试通过标志**：出现深灰色窗口，标题正确

------

## 第二阶段：创建第一个按键

### 🎯 本阶段目标

- 学习创建按钮控件
- 理解按钮的属性和事件
- 实现点击反馈

### 📖 知识点

- **Button**：Windows Forms 中的按钮控件
- **事件(Event)**：用户操作（如点击）时执行的代码
- **Tag 属性**：用于存储自定义数据

### 💻 步骤4：添加创建按键的方法

在 `Form1` 类中添加以下方法：

csharp

```
/// <summary>
/// 创建一个测试按钮，演示按钮的基本用法
/// </summary>
private void CreateTestButton()
{
    // 步骤1：创建按钮对象
    Button btn = new Button();
    
    // 步骤2：设置按钮属性
    btn.Text = "A";                    // 按钮上显示的文字
    btn.Size = new Size(60, 60);       // 按钮大小 (宽, 高)
    btn.Location = new Point(50, 50);  // 按钮位置 (X坐标, Y坐标)
    btn.BackColor = Color.White;       // 背景色
    btn.ForeColor = Color.Black;       // 文字颜色
    btn.Font = new Font("微软雅黑", 14, FontStyle.Bold); // 字体
    btn.FlatStyle = FlatStyle.Flat;    // 扁平样式
    
    // 步骤3：添加点击事件处理
    btn.Click += (sender, e) =>
    {
        // 当用户点击按钮时，执行这里的代码
        Button clickedBtn = sender as Button;  // 获取被点击的按钮
        MessageBox.Show($"你按下了 {clickedBtn.Text} 键"); // 弹出提示框
    };
    
    // 步骤4：将按钮添加到窗体上
    this.Controls.Add(btn);
}
```



### 💻 步骤5：在构造函数中调用

csharp

```
public Form1()
{
    InitializeComponent();
    
    this.Text = "虚拟键盘";
    this.Size = new Size(400, 200);
    this.StartPosition = FormStartPosition.CenterScreen;
    this.BackColor = Color.FromArgb(40, 40, 45);
    
    CreateTestButton();  // ← 添加这行
}
```



### 🧪 测试2

1. 按 `F5` 运行
2. 你应该看到一个白色按钮 "A"
3. **点击按钮**，会弹出提示框 "你按下了 A 键"

> ✅ **测试通过标志**：按钮显示正确，点击有弹窗

------

## 第三阶段：创建一排按键

### 🎯 本阶段目标

- 使用循环批量创建按钮
- 理解坐标计算
- 实现动态布局

### 📖 知识点

- **循环(for/foreach)**：重复执行代码
- **数组(array)**：存储多个相同类型的数据
- **坐标计算**：`currentX += width + margin`

### 💻 步骤6：创建整排数字键

替换 `CreateTestButton` 方法为 `CreateNumberRow`：

csharp

```
/// <summary>
/// 创建一行数字键 1-5
/// </summary>
private void CreateNumberRow()
{
    // 存放按键文字的数组
    string[] keys = { "1", "2", "3", "4", "5" };
    
    // 布局参数
    int keyWidth = 50;      // 每个按键的宽度
    int keyHeight = 50;     // 每个按键的高度
    int margin = 5;         // 按键之间的间距
    int startX = 20;        // 第一个按键的X坐标
    int startY = 20;        // 所有按键的Y坐标
    
    int currentX = startX;  // 当前要放置按键的X坐标
    
    // 循环创建每个按键
    foreach (string keyText in keys)
    {
        // 创建按钮
        Button btn = new Button();
        btn.Text = keyText;
        btn.Tag = keyText;                    // 存储按键标识
        btn.Size = new Size(keyWidth, keyHeight);
        btn.Location = new Point(currentX, startY);
        btn.BackColor = Color.White;
        btn.Font = new Font("微软雅黑", 12, FontStyle.Bold);
        btn.FlatStyle = FlatStyle.Flat;
        
        // 点击事件
        btn.Click += (sender, e) =>
        {
            Button clicked = sender as Button;
            MessageBox.Show($"按下: {clicked.Text}");
            
            // 视觉反馈：按钮闪烁一下
            clicked.BackColor = Color.LightBlue;
            System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
            timer.Interval = 100;
            timer.Tick += (s, ev) =>
            {
                clicked.BackColor = Color.White;
                timer.Stop();
                timer.Dispose();
            };
            timer.Start();
        };
        
        // 添加到窗体
        this.Controls.Add(btn);
        
        // 更新下一个按键的X坐标
        currentX += keyWidth + margin;
    }
}
```



### 💻 步骤7：修改构造函数

csharp

```
public Form1()
{
    // ... 前面的代码不变 ...
    
    CreateNumberRow();  // 替换为 CreateNumberRow
}
```



### 🧪 测试3

1. 按 `F5` 运行
2. 你应该看到一排数字键：1 2 3 4 5
3. **点击每个键**，弹窗显示按下的数字，按钮会闪烁一下

> ✅ **测试通过标志**：5个按键水平排列，点击有反馈

------

## 第四阶段：完整键盘布局

### 🎯 本阶段目标

- 实现完整的键盘布局
- 处理特殊宽度按键（如空格、回车）
- 使用 Panel 容器组织控件

### 📖 知识点

- **Panel**：容器控件，可以包含其他控件
- **二维数组**：存储多行数据
- **字典(Dictionary)**：存储键值对，用于特殊按键宽度

### 💻 步骤8：创建完整键盘

替换 `CreateNumberRow` 为完整的 `CreateKeyboard` 方法：

csharp

```
private Panel keyboardPanel;  // 在类开头添加这一行，用于存储键盘面板

/// <summary>
/// 创建完整的虚拟键盘
/// </summary>
private void CreateKeyboard()
{
    // ========== 1. 创建键盘容器面板 ==========
    keyboardPanel = new Panel();
    keyboardPanel.Dock = DockStyle.Fill;  // 填满整个窗体
    keyboardPanel.BackColor = Color.Transparent;
    this.Controls.Add(keyboardPanel);
    
    // ========== 2. 定义键盘布局（二维数组） ==========
    string[][] keyboardRows = new string[][]
    {
        new string[] { "Esc", "F1", "F2", "F3", "F4", "F5", "F6", "F7", "F8", "F9", "F10", "F11", "F12" },
        new string[] { "`", "1", "2", "3", "4", "5", "6", "7", "8", "9", "0", "-", "=", "Backspace" },
        new string[] { "Tab", "Q", "W", "E", "R", "T", "Y", "U", "I", "O", "P", "[", "]", "\\" },
        new string[] { "Caps", "A", "S", "D", "F", "G", "H", "J", "K", "L", ";", "'", "Enter" },
        new string[] { "Shift", "Z", "X", "C", "V", "B", "N", "M", ",", ".", "/", "Shift" },
        new string[] { "Ctrl", "Win", "Alt", "Space", "Alt", "Win", "Menu", "Ctrl" }
    };
    
    // ========== 3. 特殊按键宽度（字典） ==========
    Dictionary<string, float> specialWidths = new Dictionary<string, float>()
    {
        { "Backspace", 1.8f },
        { "Tab", 1.5f },
        { "Caps", 1.6f },
        { "Enter", 2.0f },
        { "Shift", 2.2f },
        { "Space", 5.5f }
    };
    
    // ========== 4. 布局参数 ==========
    int baseWidth = 50;      // 基础宽度
    int height = 45;         // 所有按键高度统一
    int margin = 3;          // 间距
    int startX = 10;         // 起始X
    int startY = 10;         // 起始Y
    
    // ========== 5. 循环创建所有按键 ==========
    for (int row = 0; row < keyboardRows.Length; row++)
    {
        int currentX = startX;
        int currentY = startY + row * (height + margin);
        
        foreach (string keyText in keyboardRows[row])
        {
            // 计算按键宽度
            int keyWidth = baseWidth;
            if (specialWidths.ContainsKey(keyText))
                keyWidth = (int)(baseWidth * specialWidths[keyText]);
            
            // 创建按钮
            Button btn = new Button();
            btn.Text = keyText;
            btn.Tag = keyText;
            btn.Size = new Size(keyWidth, height);
            btn.Location = new Point(currentX, currentY);
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = Color.FromArgb(245, 245, 250);
            btn.Font = new Font("微软雅黑", 9, FontStyle.Bold);
            btn.FlatAppearance.BorderSize = 1;
            
            // 点击事件
            btn.Click += (sender, e) =>
            {
                Button clicked = sender as Button;
                // 闪烁效果
                clicked.BackColor = Color.LightBlue;
                System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
                timer.Interval = 100;
                timer.Tick += (s, ev) =>
                {
                    clicked.BackColor = Color.FromArgb(245, 245, 250);
                    timer.Stop();
                    timer.Dispose();
                };
                timer.Start();
            };
            
            keyboardPanel.Controls.Add(btn);
            currentX += keyWidth + margin;
        }
    }
}
```



### 🧪 测试4

1. 按 `F5` 运行
2. 你应该看到完整的键盘布局
3. **点击任意按键**，按键会闪烁一下

> ✅ **测试通过标志**：键盘完整显示，点击有反馈

------

## 第五阶段：解析导入你的项目

你已经有了完整的 `Form1.cs`、`SettingsForm.cs` 和 `Form1.Designer.cs`。现在教你如何正确导入和使用。

### 📖 知识点

- **项目文件结构**：理解 `.cs` 文件的作用
- **编译与调试**：学会查看错误信息

### 💻 步骤9：创建文件

在解决方案资源管理器中：

1. **删除**自动生成的 `Form1.cs`（右键 → 删除）
2. **右键点击项目** → 添加 → 类
3. 命名为 `Form1.cs`，点击添加
4. **右键点击项目** → 添加 → 类
5. 命名为 `SettingsForm.cs`，点击添加

### 💻 步骤10：粘贴代码

将你提供的三个文件代码分别粘贴到对应文件中：

| 文件                | 粘贴内容                            |
| :------------------ | :---------------------------------- |
| `Form1.cs`          | 你提供的 Form1.cs 完整代码          |
| `SettingsForm.cs`   | 你提供的 SettingsForm.cs 完整代码   |
| `Form1.Designer.cs` | 你提供的 Form1.Designer.cs 完整代码 |

### 🧪 测试5

1. 按 `Ctrl+Shift+B` 编译
2. 如果出现错误，查看**错误列表**窗口
3. 常见错误及解决：

| 错误                | 解决方法                |
| :------------------ | :---------------------- |
| `CS0246` 找不到类型 | 检查 using 语句是否完整 |
| `CS0103` 名称不存在 | 检查方法名是否拼写正确  |
| `CS1061` 不包含定义 | 检查是否缺少引用        |

1. 编译成功后按 `F5` 运行

> ✅ **测试通过标志**：无编译错误，程序正常运行

------

## 第六阶段：调试技巧

### 🎯 本阶段目标

- 学会设置断点
- 学会查看变量值
- 学会处理常见问题

### 📖 知识点

- **断点(Breakpoint)**：让程序停在指定位置
- **单步执行(Step Over/Into)**：逐行执行代码
- **监视(Watch)**：查看变量当前值

### 💻 步骤11：设置断点调试

1. 在代码行号左侧点击，设置红色圆点（断点）
2. 按 `F5` 运行，程序会停在断点处
3. 鼠标悬停在变量上查看值
4. 按 `F10` 单步执行
5. 按 `F5` 继续运行

### 💻 步骤12：常见问题排查

#### 问题：按键没有高亮

**排查步骤：**

1. 在 `HighlightKeyPressDemo` 方法设置断点
2. 按下按键，检查是否进入该方法
3. 检查 `btn` 参数是否为 null
4. 检查 `demoMode` 的值

#### 问题：设置窗口打不开

**排查步骤：**

1. 检查 `settingsForm` 变量是否定义
2. 检查 `OpenSettings` 方法是否正确
3. 检查是否有异常被捕获

------

## 第七阶段：功能说明文档

### 🎯 本阶段目标

- 理解每个功能模块的作用
- 知道如何修改配置

### 📖 功能模块说明

| 模块     | 文件            | 主要方法                | 功能                 |
| :------- | :-------------- | :---------------------- | :------------------- |
| 主键盘   | Form1.cs        | `CreateKeyboard`        | 创建所有按键         |
| 小键盘   | Form1.cs        | `UpdateNumPadDisplay`   | NumLock切换显示      |
| 指示灯   | Form1.cs        | `CreateIndicatorLights` | Caps/Num/Scrl状态    |
| 鼠标提示 | Form1.cs        | `CreateMouseHintPanel`  | 鼠标操作提示         |
| 设置窗口 | SettingsForm.cs | `SetupUI`               | 透明度/缩放/演示模式 |
| 键盘钩子 | Form1.cs        | `KeyboardHookCallback`  | 监听物理键盘         |
| 鼠标钩子 | Form1.cs        | `MouseHookCallback`     | 监听物理鼠标         |

### 💻 修改配置

如果你想调整键盘布局，修改 `CreateKeyboard` 方法中的：

csharp

```
// 调整这些数值来改变键盘外观
int baseWidth = 50;      // 基础按键宽度
int height = 45;         // 按键高度
int margin = 3;          // 按键间距
int startX = 15;         // 起始X坐标
int startY = 10;         // 起始Y坐标

// 修改特殊按键宽度
Dictionary<string, float> specialWidths = new Dictionary<string, float>()
{
    { "Backspace", 1.8f },  // 数值越大越宽
    { "Space", 5.5f },
    // ...
};
```



------

## 第八阶段：发布程序

### 🎯 本阶段目标

- 编译成可执行文件
- 分享给其他人使用

### 💻 步骤13：发布

1. 将解决方案配置改为 **Release**
2. 右键点击项目 → **生成**
3. 在 `bin\Release\net10.0-windows\` 目录找到 `VirtualKeyboard.exe`
4. 可以复制这个 exe 文件到任何地方运行

### 💻 步骤14：创建快捷方式

1. 右键桌面 → 新建 → 快捷方式
2. 浏览选择 `VirtualKeyboard.exe`
3. 命名为 `虚拟键盘`
4. 完成

------

## 总结

经过8个阶段的学习，你现在应该能够：

| 技能               | 掌握程度 |
| :----------------- | :------- |
| 创建 WinForms 项目 | ✅        |
| 添加控件和事件     | ✅        |
| 使用循环批量创建   | ✅        |
| 调试代码           | ✅        |
| 发布程序           | ✅        |
| 修改配置           | ✅        |

### 🚀 扩展建议

如果你想继续改进这个项目：

1. **添加按键音效** - 播放 wav 文件
2. **皮肤切换** - 改变按键颜色主题
3. **多语言支持** - 中英文切换
4. **云端配置** - 保存用户设置

------

**恭喜你完成了虚拟键盘项目的学习！** 🎉

Form1.cs完整代码：

```
#nullable disable

using System;
using System.Collections.Generic;
using System.Drawing;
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

    public Form1()
    {
        InitializeComponent();

        this.Text = "虚拟键盘";
        this.FormBorderStyle = FormBorderStyle.Sizable;
        this.Size = new Size(1300, 620);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = Color.FromArgb(40, 40, 45);
        this.Opacity = 1.0;

        CreateKeyboard();
        CreateIndicatorLights();
        CreateMouseHintPanel();
        UpdateNumPadDisplay();
        CreateSettingsButton();
        InstallKeyboardHook();
        InstallMouseHook();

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
            BackColor = Color.Transparent,  // 改为透明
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
            BackColor = Color.Transparent,  // 透明
            TextAlign = ContentAlignment.MiddleLeft
        };
        mouseHintPanel.Controls.Add(mouseHintLabel);

        // 创建各个操作按钮（按钮本身有颜色背景）
        int startX = 10;
        int btnHeight = 32;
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

    private void CreateSettingsButton()
    {
        Button settingsBtn = new Button
        {
            Text = "⚙️ 设置",
            Location = new Point(10, 10),
            Size = new Size(60, 30),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(70, 70, 80),
            ForeColor = Color.White,
            Font = new Font("微软雅黑", 9, FontStyle.Bold)
        };
        settingsBtn.Click += (s, e) => OpenSettings();
        this.Controls.Add(settingsBtn);
        settingsBtn.BringToFront();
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
    }

    public void UpdateZoom(int value)
    {
        currentZoom = value / 100f;
        ResizeAllKeys();
    }

    public void UpdateSound(bool enabled)
    {
        soundEnabled = enabled;
    }

    public void UpdateTopMost(bool enabled)
    {
        topMost = enabled;
        this.TopMost = topMost;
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
            this.BackColor = Color.FromArgb(40, 40, 45);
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
    }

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
                capsBtn.BackColor = Color.Gold;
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
                numLockBtn.BackColor = Color.Gold;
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
                scrlkBtn.BackColor = Color.Gold;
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
            btn.BackColor = Color.Gold;
            btn.ForeColor = Color.Black;
            lastHighlightedButton = btn;
        }
        else
        {
            // 演示模式：显示当前按下的按键
            btn.Visible = true;
            btn.BackColor = Color.Gold;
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
                    btn.BackColor = Color.Gold;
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
            btn.BackColor = Color.Gold;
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
        int keyHeight = 45;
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
```

Form1.Designer.cs完整代码：

```
namespace VirtualKeyboard;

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

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        this.AutoScaleMode = AutoScaleMode.Font;
    }
}
```

SettingsForm.cs完整代码：

```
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
    private Button closeButton;

    public SettingsForm(Form1 main)
    {
        mainForm = main;
        this.Text = "设置";
        this.Size = new Size(380, 420);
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
        currentY += 40;

        // 演示模式复选框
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
        currentY += 40;

        // 始终置顶复选框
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
        currentY += 55;

        closeButton = new Button
        {
            Text = "关闭",
            Location = new Point(140, currentY),
            Size = new Size(100, 35),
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
        opacityTrackBar.Value = 100;
        opacityLabel.Text = "100%";
        zoomTrackBar.Value = 100;
        zoomLabel.Text = "100%";
        soundCheckBox.Checked = true;
        demoModeCheckBox.Checked = false;
        topMostCheckBox.Checked = false;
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
}
```

# 虚拟键盘项目目录结构

## 项目根目录

text

```
VirtualKeyboard/
│
├── VirtualKeyboard.csproj          # 项目文件（配置信息）
│
├── Program.cs                      # 程序入口点
│
├── Form1.cs                        # 主窗体逻辑代码（核心）
├── Form1.Designer.cs               # 主窗体设计器代码（自动生成）
│
├── SettingsForm.cs                 # 设置窗体逻辑代码
│
├── bin/                            # 编译输出目录
│   ├── Debug/                      # 调试模式输出
│   │   └── net10.0-windows/        # .NET 10 目标框架
│   │       ├── VirtualKeyboard.exe # 可执行文件
│   │       ├── VirtualKeyboard.dll # 程序集
│   │       └── VirtualKeyboard.pdb # 调试符号文件
│   │
│   └── Release/                    # 发布模式输出
│       └── net10.0-windows/
│           ├── VirtualKeyboard.exe # 发布版可执行文件
│           └── VirtualKeyboard.dll
│
├── obj/                            # 编译中间文件（自动生成，可忽略）
│   └── ...
│
└── .vs/                            # Visual Studio 用户设置（自动生成）
    └── ...
```



## 项目文件详细说明

### 1. 根目录文件

| 文件                     | 类型     | 说明                                       | 是否手动修改   |
| :----------------------- | :------- | :----------------------------------------- | :------------- |
| `VirtualKeyboard.csproj` | 项目文件 | 包含项目配置、引用、目标框架等             | ❌ 一般不改     |
| `Program.cs`             | 源代码   | 应用程序入口，启动主窗体                   | ❌ 很少改       |
| `Form1.cs`               | 源代码   | **核心代码**：键盘创建、按键高亮、钩子监听 | ✅ 经常改       |
| `Form1.Designer.cs`      | 源代码   | 设计器自动生成的控件初始化代码             | ⚠️ 不建议手动改 |
| `SettingsForm.cs`        | 源代码   | 设置窗口：透明度、缩放、演示模式等         | ✅ 经常改       |

### 2. bin 目录（编译输出）

text

```
bin/
├── Debug/              # 调试版本（带调试信息，可断点调试）
│   └── net10.0-windows/
│       ├── VirtualKeyboard.exe    # 主程序（约 200KB）
│       ├── VirtualKeyboard.dll    # 程序集（约 150KB）
│       ├── VirtualKeyboard.pdb    # 调试符号（约 50KB）
│       └── VirtualKeyboard.runtimeconfig.json  # 运行时配置
│
└── Release/            # 发布版本（优化后，体积更小）
    └── net10.0-windows/
        ├── VirtualKeyboard.exe    # 主程序（约 150KB）
        └── VirtualKeyboard.dll    # 程序集（约 120KB）
```



### 3. obj 目录（编译中间文件）

text

```
obj/
├── Debug/              # 调试模式中间文件
│   ├── net10.0-windows/
│   │   ├── VirtualKeyboard.GeneratedMSBuildEditorConfig.editorconfig
│   │   ├── VirtualKeyboard.assets.cache
│   │   ├── VirtualKeyboard.csproj.AssemblyReference.cache
│   │   ├── VirtualKeyboard.csproj.CoreCompileInputs.cache
│   │   ├── VirtualKeyboard.csproj.FileListAbsolute.txt
│   │   ├── VirtualKeyboard.dll
│   │   ├── VirtualKeyboard.pdb
│   │   ├── VirtualKeyboard.exe
│   │   ├── RefInt/
│   │   │   └── ...
│   │   └── TempPE/
│   │       └── ...
│   └── ...
│
└── Release/            # 发布模式中间文件
    └── ...
```



## 核心代码文件结构

### Form1.cs 内部结构

text

```
Form1.cs
│
├── using 语句 (17个)           # 引用必要的命名空间
│
├── namespace VirtualKeyboard   # 命名空间
│   │
│   └── public partial class Form1 : Form
│       │
│       ├── 字段/变量 (约40个)
│       │   ├── private List<Button> allKeys        # 所有按键列表
│       │   ├── private Panel keyboardPanel         # 键盘面板
│       │   ├── private SettingsForm settingsForm   # 设置窗体引用
│       │   ├── private Panel capsLockLight         # 指示灯控件
│       │   ├── private Dictionary<...> 字典        # 按键映射
│       │   ├── private HookProc 钩子委托           # 钩子回调
│       │   ├── private bool 状态变量               # 修饰键状态等
│       │   └── private const int 常量              # Windows API 常量
│       │
│       ├── 构造函数 public Form1()
│       │   ├── 窗体属性设置
│       │   ├── CreateKeyboard()                    # 创建键盘
│       │   ├── CreateIndicatorLights()             # 创建指示灯
│       │   ├── CreateMouseHintPanel()              # 创建鼠标提示
│       │   ├── CreateSettingsButton()              # 创建设置按钮
│       │   ├── InstallKeyboardHook()               # 安装键盘钩子
│       │   ├── InstallMouseHook()                  # 安装鼠标钩子
│       │   └── 定时器启动
│       │
│       ├── 键盘创建相关
│       │   ├── CreateKeyboard()                    # 主键盘创建
│       │   ├── CreateMainRow()                     # 创建主键盘行
│       │   ├── CreateNumPadRow()                   # 创建小键盘行
│       │   ├── CreateButton()                      # 创建单个按钮
│       │   ├── SetDoubleSymbolDisplay()            # 双符号显示
│       │   └── SetFingerColorBorder()              # 指法颜色边框
│       │
│       ├── 指示灯相关
│       │   ├── CreateIndicatorLights()             # 创建指示灯
│       │   └── UpdateIndicatorLights()             # 更新指示灯状态
│       │
│       ├── 鼠标提示相关
│       │   ├── CreateMouseHintPanel()              # 创建提示面板
│       │   ├── CreateMouseActionButton()           # 创建操作按钮
│       │   └── ShowMouseHint()                     # 显示提示
│       │
│       ├── 设置相关
│       │   ├── CreateSettingsButton()              # 创建设置按钮
│       │   ├── OpenSettings()                      # 打开设置窗口
│       │   ├── UpdateOpacity()                     # 更新透明度
│       │   ├── UpdateZoom()                        # 更新缩放
│       │   ├── UpdateSound()                       # 更新声音
│       │   ├── UpdateTopMost()                     # 更新置顶
│       │   └── UpdateDemoMode()                    # 更新演示模式
│       │
│       ├── 钩子相关
│       │   ├── InstallKeyboardHook()               # 安装键盘钩子
│       │   ├── KeyboardHookCallback()              # 键盘钩子回调
│       │   ├── InstallMouseHook()                  # 安装鼠标钩子
│       │   └── MouseHookCallback()                 # 鼠标钩子回调
│       │
│       ├── 按键映射相关
│       │   ├── GetButtonFromPhysicalKey()          # 物理键→按钮
│       │   ├── GetNumPadButtonFromPhysicalKey()    # 小键盘映射
│       │   ├── GetMainKeyboardButtonFromKey()      # 主键盘映射
│       │   ├── GetNumPadButtonByDisplay()          # 按显示文字查找
│       │   └── GetMainButtonByTag()                # 按Tag查找
│       │
│       ├── 高亮相关
│       │   ├── HighlightKeyPressDemo()             # 演示模式高亮
│       │   ├── SetButtonHighlight()                # 设置高亮状态
│       │   ├── RestoreButtonColor()                # 恢复颜色
│       │   └── UpdateLockKeysVisibility()          # 锁定键可见性
│       │
│       ├── 事件处理
│       │   └── Btn_Click()                         # 按键点击事件
│       │
│       ├── 辅助方法
│       │   ├── ResizeAllKeys()                     # 缩放所有按键
│       │   ├── OnResize()                          # 窗口大小改变
│       │   └── OnFormClosing()                     # 关闭窗口
│       │
│       └── 字典和常量
│           ├── doubleSymbolMap                     # 双符号映射
│           └── 鼠标钩子常量 (WM_...)
│
└── 其他类 (KeyDef等)
```



### SettingsForm.cs 内部结构

text

```
SettingsForm.cs
│
├── using 语句 (4个)
│
├── namespace VirtualKeyboard
│   │
│   └── public partial class SettingsForm : Form
│       │
│       ├── 字段/变量
│       │   ├── private Form1 mainForm     # 主窗体引用
│       │   ├── private TrackBar 控件      # 滑动条
│       │   ├── private Label 标签         # 显示数值
│       │   ├── private CheckBox 复选框    # 开关选项
│       │   └── private Button 按钮        # 关闭按钮
│       │
│       ├── 构造函数 public SettingsForm(Form1 main)
│       │   ├── 窗体属性设置
│       │   ├── SetupUI()                  # 创建界面
│       │   └── LoadCurrentSettings()      # 加载当前设置
│       │
│       ├── SetupUI()                      # 创建所有UI控件
│       │   ├── 标题
│       │   ├── 不透明度滑动条
│       │   ├── 缩放滑动条
│       │   ├── 声音复选框
│       │   ├── 演示模式复选框
│       │   ├── 置顶复选框
│       │   └── 关闭按钮
│       │
│       ├── LoadCurrentSettings()          # 加载当前设置值
│       │
│       └── 事件处理
│           ├── OpacityTrackBar_ValueChanged()  # 透明度改变
│           ├── ZoomTrackBar_ValueChanged()     # 缩放改变
│           ├── SoundCheckBox_CheckedChanged()  # 声音开关
│           ├── DemoModeCheckBox_CheckedChanged() # 演示模式开关
│           └── TopMostCheckBox_CheckedChanged()  # 置顶开关
│
```



## 文件大小参考

| 文件                          | 行数     | 大小    |
| :---------------------------- | :------- | :------ |
| Form1.cs                      | ~1800 行 | ~60 KB  |
| SettingsForm.cs               | ~150 行  | ~5 KB   |
| Form1.Designer.cs             | ~20 行   | ~1 KB   |
| VirtualKeyboard.exe (Release) | -        | ~150 KB |

## 开发环境要求

| 项目          | 要求               |
| :------------ | :----------------- |
| 操作系统      | Windows 10/11 64位 |
| Visual Studio | 2022 或 2026       |
| .NET SDK      | 8.0 / 9.0 / 10.0   |
| 目标框架      | net10.0-windows    |

------

