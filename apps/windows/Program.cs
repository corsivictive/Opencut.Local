using System.Drawing;
using System.Runtime.InteropServices;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace OpenCut.Desktop;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new OpenCutForm());
    }
}

internal sealed class OpenCutForm : Form
{
    private const int WmNcLButtonDown = 0x00A1;
    private const int HtCaption = 0x0002;
    private const int WmNcHitTest = 0x0084;
    private const int HtLeft = 10;
    private const int HtRight = 11;
    private const int HtTop = 12;
    private const int HtTopLeft = 13;
    private const int HtTopRight = 14;
    private const int HtBottom = 15;
    private const int HtBottomLeft = 16;
    private const int HtBottomRight = 17;
    private const int ResizeBorder = 8;
    private const int TitleBarHeight = 56;
    private const int WindowButtonsWidth = 168;
    private const string StartUrl = "https://opencut.app/projects";

    private readonly WebView2 _browser = new() { Dock = DockStyle.Fill };
    private readonly TextBox _addressBox = new()
    {
        BorderStyle = BorderStyle.None,
        BackColor = Color.FromArgb(37, 37, 40),
        ForeColor = Color.FromArgb(241, 241, 241),
        Font = new Font("Segoe UI", 10),
        Height = 24,
        Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
    };
    private readonly TitleBarIconButton _backButton = new("Back", "\uE72B");
    private readonly TitleBarIconButton _forwardButton = new("Forward", "\uE72A");
    private readonly TitleBarIconButton _reloadButton = new("Reload", "\uE72C");
    private readonly TitleBarIconButton _maximizeButton;

    public OpenCutForm()
    {
        Text = "OpenCut";
        Width = 1440;
        Height = 900;
        MinimumSize = new Size(980, 640);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.None;
        BackColor = Color.FromArgb(18, 18, 18);
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        _maximizeButton = new TitleBarIconButton("Maximize", "\uE922")
        {
            SuppressSpaceActivation = true,
        };
        Resize += (_, _) =>
        {
            _maximizeButton.Glyph = WindowState == FormWindowState.Maximized
                ? "\uE923"
                : "\uE922";
            _maximizeButton.Invalidate();
        };

        var titleBar = CreateTitleBar();
        Controls.Add(_browser);
        Controls.Add(titleBar);

        _backButton.Click += (_, _) =>
        {
            if (_browser.CoreWebView2?.CanGoBack is true)
            {
                _browser.CoreWebView2.GoBack();
            }
        };
        _forwardButton.Click += (_, _) =>
        {
            if (_browser.CoreWebView2?.CanGoForward is true)
            {
                _browser.CoreWebView2.GoForward();
            }
        };
        _reloadButton.Click += (_, _) => _browser.CoreWebView2?.Reload();
        _maximizeButton.Click += (_, _) => ToggleMaximize();
        _addressBox.KeyDown += (_, eventArgs) =>
        {
            if (eventArgs.KeyCode == Keys.Enter)
            {
                NavigateToAddress();
                eventArgs.SuppressKeyPress = true;
            }
        };

        Load += async (_, _) => await InitializeBrowserAsync();
        FormClosed += (_, _) => _browser.Dispose();
    }

    protected override void OnLoad(EventArgs eventArgs)
    {
        MaximizedBounds = Screen.FromHandle(Handle).WorkingArea;
        WindowState = FormWindowState.Maximized;
        base.OnLoad(eventArgs);
    }

    protected override void WndProc(ref Message message)
    {
        if (message.Msg == WmNcHitTest && WindowState == FormWindowState.Normal)
        {
            var screenPoint = new Point(
                unchecked((short)(long)message.LParam),
                unchecked((short)((long)message.LParam >> 16)));
            var point = PointToClient(screenPoint);
            if (
                point.X >= ClientSize.Width - WindowButtonsWidth &&
                point.Y < TitleBarHeight
            )
            {
                base.WndProc(ref message);
                return;
            }

            var onLeft = point.X < ResizeBorder;
            var onRight = point.X >= ClientSize.Width - ResizeBorder;
            var onTop = point.Y < ResizeBorder;
            var onBottom = point.Y >= ClientSize.Height - ResizeBorder;

            if (onTop && onLeft)
            {
                message.Result = (IntPtr)HtTopLeft;
                return;
            }

            if (onTop && onRight)
            {
                message.Result = (IntPtr)HtTopRight;
                return;
            }

            if (onBottom && onLeft)
            {
                message.Result = (IntPtr)HtBottomLeft;
                return;
            }

            if (onBottom && onRight)
            {
                message.Result = (IntPtr)HtBottomRight;
                return;
            }

            if (onLeft)
            {
                message.Result = (IntPtr)HtLeft;
                return;
            }

            if (onRight)
            {
                message.Result = (IntPtr)HtRight;
                return;
            }

            if (onTop)
            {
                message.Result = (IntPtr)HtTop;
                return;
            }

            if (onBottom)
            {
                message.Result = (IntPtr)HtBottom;
                return;
            }
        }

        base.WndProc(ref message);
    }

    private Panel CreateTitleBar()
    {
        var titleBar = new Panel
        {
            Dock = DockStyle.Top,
            Height = TitleBarHeight,
            BackColor = Color.FromArgb(28, 28, 30),
            Padding = new Padding(12, 0, 0, 0),
        };

        var addressContainer = new Panel
        {
            Dock = DockStyle.Fill,
            Height = 36,
            Margin = new Padding(14, 10, 14, 10),
            Padding = new Padding(8, 0, 10, 0),
            BackColor = Color.FromArgb(37, 37, 40),
        };
        void PositionAddressTextBox()
        {
            var left = 40;
            _addressBox.Location = new Point(left, (addressContainer.ClientSize.Height - _addressBox.Height) / 2);
            _addressBox.Width = addressContainer.ClientSize.Width - left - 10;
        }

        addressContainer.SizeChanged += (_, _) => PositionAddressTextBox();
        addressContainer.Controls.Add(_addressBox);
        addressContainer.Controls.Add(new TitleBarIconButton("Website address", "\uE774")
        {
            Dock = DockStyle.Left,
            Width = 32,
            Height = 36,
            BackColor = addressContainer.BackColor,
            HoverColor = Color.FromArgb(55, 55, 59),
        });
        PositionAddressTextBox();
        addressContainer.Paint += (_, eventArgs) =>
        {
            using var border = new Pen(Color.FromArgb(64, 64, 68));
            eventArgs.Graphics.DrawRectangle(border, 0, 0, addressContainer.Width - 1, addressContainer.Height - 1);
        };

        var windowButtons = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            Width = WindowButtonsWidth,
            Height = TitleBarHeight,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            BackColor = titleBar.BackColor,
            Margin = Padding.Empty,
            Padding = Padding.Empty,
        };
        var closeButton = new TitleBarIconButton("Close", "\uE8BB")
        {
            Width = 56,
            Height = TitleBarHeight,
            Margin = Padding.Empty,
            HoverColor = Color.FromArgb(196, 43, 28),
            SuppressSpaceActivation = true,
        };
        var minimizeButton = new TitleBarIconButton("Minimize", "\uE921")
        {
            Width = 56,
            Height = TitleBarHeight,
            Margin = Padding.Empty,
            SuppressSpaceActivation = true,
        };
        _maximizeButton.Width = 56;
        _maximizeButton.Height = TitleBarHeight;
        _maximizeButton.Margin = Padding.Empty;
        windowButtons.Controls.Add(closeButton);
        windowButtons.Controls.Add(_maximizeButton);
        windowButtons.Controls.Add(minimizeButton);
        closeButton.Click += (_, _) => Close();
        minimizeButton.Click += (_, _) => WindowState = FormWindowState.Minimized;

        var leftControls = new Panel
        {
            Dock = DockStyle.Left,
            Width = 258,
            Height = 56,
            BackColor = titleBar.BackColor,
            Margin = Padding.Empty,
        };
        var brand = new Panel
        {
            Dock = DockStyle.Left,
            Width = 108,
            Height = 56,
            BackColor = titleBar.BackColor,
        };
        var navigationButtons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = titleBar.BackColor,
            Padding = new Padding(4, 0, 0, 0),
            Margin = Padding.Empty,
        };
        var appIcon = new PictureBox
        {
            Image = Icon?.ToBitmap(),
            SizeMode = PictureBoxSizeMode.StretchImage,
            Size = new Size(24, 24),
            Location = new Point(2, 16),
        };
        var title = new Label
        {
            Text = "OpenCut",
            ForeColor = Color.FromArgb(241, 241, 241),
            Font = new Font("Segoe UI Semibold", 10),
            TextAlign = ContentAlignment.MiddleLeft,
            Size = new Size(76, 56),
            Location = new Point(32, 0),
        };
        brand.Controls.Add(appIcon);
        brand.Controls.Add(title);
        leftControls.Controls.Add(navigationButtons);
        leftControls.Controls.Add(brand);
        navigationButtons.Controls.Add(_backButton);
        navigationButtons.Controls.Add(_forwardButton);
        navigationButtons.Controls.Add(_reloadButton);
        foreach (var button in new[] { _backButton, _forwardButton, _reloadButton })
        {
            button.Width = 36;
            button.Height = 36;
            button.Margin = new Padding(2, 10, 2, 10);
            button.BackColor = titleBar.BackColor;
            button.HoverColor = Color.FromArgb(48, 48, 51);
        }

        titleBar.Controls.Add(addressContainer);
        titleBar.Controls.Add(windowButtons);
        titleBar.Controls.Add(leftControls);

        titleBar.Paint += (_, eventArgs) =>
        {
            using var border = new Pen(Color.FromArgb(43, 43, 46));
            eventArgs.Graphics.DrawLine(border, 0, titleBar.Height - 1, titleBar.Width, titleBar.Height - 1);
        };

        leftControls.MouseDown += BeginWindowDrag;
        brand.MouseDown += BeginWindowDrag;
        appIcon.MouseDown += BeginWindowDrag;
        title.MouseDown += BeginWindowDrag;
        titleBar.MouseDown += BeginWindowDrag;
        titleBar.DoubleClick += (_, _) => ToggleMaximize();
        appIcon.DoubleClick += (_, _) => ToggleMaximize();
        title.DoubleClick += (_, _) => ToggleMaximize();

        return titleBar;
    }

    private async Task InitializeBrowserAsync()
    {
        try
        {
            var userDataFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "OpenCut",
                "WebView2");
            Directory.CreateDirectory(userDataFolder);

            var environment = await CoreWebView2Environment.CreateAsync(
                userDataFolder: userDataFolder);
            await _browser.EnsureCoreWebView2Async(environment);

            var core = _browser.CoreWebView2;
            core.Settings.AreDevToolsEnabled = false;
            core.Settings.IsStatusBarEnabled = false;
            core.NavigationStarting += (_, eventArgs) => _addressBox.Text = eventArgs.Uri;
            core.SourceChanged += (_, _) =>
            {
                if (Uri.TryCreate(core.Source, UriKind.Absolute, out var address))
                {
                    _addressBox.Text = address.AbsoluteUri;
                }

                _backButton.Enabled = core.CanGoBack;
                _forwardButton.Enabled = core.CanGoForward;
            };
            core.DocumentTitleChanged += (_, _) =>
            {
                Text = string.IsNullOrWhiteSpace(core.DocumentTitle)
                    ? "OpenCut"
                    : $"{core.DocumentTitle} - OpenCut";
            };
            core.NewWindowRequested += (_, eventArgs) =>
            {
                if (Uri.TryCreate(eventArgs.Uri, UriKind.Absolute, out var address)
                    && IsWebAddress(address))
                {
                    eventArgs.Handled = true;
                    core.Navigate(address.AbsoluteUri);
                }
            };

            _browser.Source = new Uri(StartUrl);
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                this,
                $"OpenCut could not start its web view. Install the Microsoft Edge WebView2 Runtime and try again.\n\n{exception.Message}",
                "OpenCut startup error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void NavigateToAddress()
    {
        var addressText = _addressBox.Text.Trim();
        if (!addressText.Contains("://", StringComparison.Ordinal))
        {
            addressText = $"https://{addressText}";
        }

        if (Uri.TryCreate(addressText, UriKind.Absolute, out var address) && IsWebAddress(address))
        {
            _browser.CoreWebView2?.Navigate(address.AbsoluteUri);
            return;
        }

        MessageBox.Show(
            this,
            "Enter a valid HTTP or HTTPS address.",
            "Invalid address",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
    }

    private void ToggleMaximize()
    {
        if (WindowState == FormWindowState.Maximized)
        {
            WindowState = FormWindowState.Normal;
            return;
        }

        MaximizedBounds = Screen.FromHandle(Handle).WorkingArea;
        WindowState = FormWindowState.Maximized;
    }

    private static void BeginWindowDrag(object? sender, MouseEventArgs eventArgs)
    {
        if (eventArgs.Button == MouseButtons.Left && sender is Control control)
        {
            ReleaseCapture();
            SendMessage(control.FindForm()?.Handle ?? IntPtr.Zero, WmNcLButtonDown, (IntPtr)HtCaption, IntPtr.Zero);
        }
    }

    private static bool IsWebAddress(Uri address)
    {
        return address.Scheme is "http" or "https";
    }

    [DllImport("user32.dll")]
    private static extern bool ReleaseCapture();

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    private static extern IntPtr SendMessage(IntPtr handle, int message, IntPtr wParam, IntPtr lParam);
}

internal sealed class TitleBarIconButton : Button
{
    private static readonly Font IconFont = new("Segoe MDL2 Assets", 15, FontStyle.Regular, GraphicsUnit.Point);

    public TitleBarIconButton(string accessibleName, string glyph)
    {
        Glyph = glyph;
        AccessibleName = accessibleName;
        AccessibleRole = AccessibleRole.PushButton;
        Width = 36;
        Height = 36;
        Margin = new Padding(0);
        Padding = Padding.Empty;
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        BackColor = Color.FromArgb(30, 30, 30);
        ForeColor = Color.FromArgb(241, 241, 241);
        HoverColor = Color.FromArgb(62, 62, 66);
        TabStop = true;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint, true);
        SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
    }

    public Color HoverColor { get; set; }
    public string Glyph { get; set; }
    public bool SuppressSpaceActivation { get; set; }

    protected override bool ProcessCmdKey(ref Message message, Keys keyData)
    {
        if (SuppressSpaceActivation && (keyData & Keys.KeyCode) == Keys.Space)
        {
            return true;
        }

        return base.ProcessCmdKey(ref message, keyData);
    }

    protected override void OnPaint(PaintEventArgs eventArgs)
    {
        var background = Enabled && ClientRectangle.Contains(PointToClient(Cursor.Position))
            ? HoverColor
            : BackColor;

        using var brush = new SolidBrush(background);
        eventArgs.Graphics.FillRectangle(brush, ClientRectangle);
        var iconColor = Enabled
            ? Color.FromArgb(235, 235, 235)
            : Color.FromArgb(120, 120, 120);
        TextRenderer.DrawText(
            eventArgs.Graphics,
            Glyph,
            IconFont,
            ClientRectangle,
            iconColor,
            TextFormatFlags.HorizontalCenter
                | TextFormatFlags.VerticalCenter
                | TextFormatFlags.NoPadding
                | TextFormatFlags.NoPrefix);
    }

    protected override void OnMouseEnter(EventArgs eventArgs)
    {
        base.OnMouseEnter(eventArgs);
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs eventArgs)
    {
        base.OnMouseLeave(eventArgs);
        Invalidate();
    }
}
