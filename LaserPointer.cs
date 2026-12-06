using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace LaserPointerTool
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            // DPI-Awareness aktivieren, damit alle Overlays auch bei 125%/150%-Skalierung
            // und mehreren Monitoren pixelgenau sitzen.
            try { NativeMethods.SetProcessDPIAware(); } catch { }

            bool createdNew;
            using (Mutex mutex = new Mutex(true, "Local\\LaserPointerPresentationToolMutex", out createdNew))
            {
                if (!createdNew)
                {
                    MessageBox.Show(
                        "Der Laserpointer laeuft bereits im Infobereich (Taskleiste unten rechts).",
                        "Laserpointer",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new LaserOverlayForm());
            }
        }
    }

    /// <summary>
    /// Gebuendelte Win32-API-Aufrufe (ausschliesslich Windows-Bordmittel).
    /// </summary>
    internal static class NativeMethods
    {
        public const int WS_EX_TOPMOST = 0x00000008;
        public const int WS_EX_TRANSPARENT = 0x00000020;
        public const int WS_EX_TOOLWINDOW = 0x00000080;
        public const int WS_EX_LAYERED = 0x00080000;
        public const int WS_EX_NOACTIVATE = 0x08000000;

        public const int WM_HOTKEY = 0x0312;
        public const uint MOD_ALT = 0x0001;
        public const uint MOD_CONTROL = 0x0002;
        public const uint MOD_NOREPEAT = 0x4000;

        public const uint VK_D = 0x44;
        public const uint VK_K = 0x4B;
        public const uint VK_L = 0x4C;
        public const uint VK_T = 0x54;

        public const byte AC_SRC_OVER = 0x00;
        public const byte AC_SRC_ALPHA = 0x01;
        public const int ULW_ALPHA = 0x02;

        public static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        public const uint SWP_NOSIZE = 0x0001;
        public const uint SWP_NOMOVE = 0x0002;
        public const uint SWP_NOACTIVATE = 0x0010;
        public const uint SWP_SHOWWINDOW = 0x0040;

        public const int WH_KEYBOARD_LL = 13;
        public const int WH_MOUSE_LL = 14;
        public const int WM_KEYDOWN = 0x0100;
        public const int WM_SYSKEYDOWN = 0x0104;
        public const int WM_LBUTTONDOWN = 0x0201;
        public const int WM_RBUTTONDOWN = 0x0204;

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int X;
            public int Y;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct SIZE
        {
            public int cx;
            public int cy;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct BLENDFUNCTION
        {
            public byte BlendOp;
            public byte BlendFlags;
            public byte SourceConstantAlpha;
            public byte AlphaFormat;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MSLLHOOKSTRUCT
        {
            public POINT pt;
            public uint mouseData;
            public uint flags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct KBDLLHOOKSTRUCT
        {
            public uint vkCode;
            public uint scanCode;
            public uint flags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        public delegate IntPtr LowLevelHookProc(int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern bool SetProcessDPIAware();

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        [DllImport("user32.dll")]
        public static extern bool GetCursorPos(out POINT lpPoint);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool SetWindowPos(
            IntPtr hWnd, IntPtr hWndInsertAfter,
            int X, int Y, int cx, int cy, uint uFlags);

        [DllImport("user32.dll", ExactSpelling = true, SetLastError = true)]
        public static extern bool UpdateLayeredWindow(
            IntPtr hwnd, IntPtr hdcDst, ref POINT pptDst, ref SIZE psize,
            IntPtr hdcSrc, ref POINT pptSrc, int crKey,
            ref BLENDFUNCTION pblend, int dwFlags);

        [DllImport("user32.dll", ExactSpelling = true, SetLastError = true)]
        public static extern IntPtr GetDC(IntPtr hWnd);

        [DllImport("user32.dll", ExactSpelling = true, SetLastError = true)]
        public static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

        [DllImport("gdi32.dll", ExactSpelling = true, SetLastError = true)]
        public static extern IntPtr CreateCompatibleDC(IntPtr hDC);

        [DllImport("gdi32.dll", ExactSpelling = true, SetLastError = true)]
        public static extern bool DeleteDC(IntPtr hdc);

        [DllImport("gdi32.dll", ExactSpelling = true, SetLastError = true)]
        public static extern IntPtr SelectObject(IntPtr hDC, IntPtr hObject);

        [DllImport("gdi32.dll", ExactSpelling = true, SetLastError = true)]
        public static extern bool DeleteObject(IntPtr hObject);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool DestroyIcon(IntPtr hIcon);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr SetWindowsHookEx(int idHook, LowLevelHookProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll")]
        public static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("user32.dll")]
        public static extern short GetAsyncKeyState(int vKey);

        /// <summary>
        /// Hilfsmethode zum Uebertragen eines 32-Bit-ARGB-Bitmaps in ein Layered-Window.
        /// </summary>
        public static void ApplyBitmapToLayeredWindow(IntPtr handle, Bitmap bitmap, int dstX, int dstY, byte opacity)
        {
            IntPtr screenDc = GetDC(IntPtr.Zero);
            IntPtr memDc = CreateCompatibleDC(screenDc);
            IntPtr hBitmap = IntPtr.Zero;
            IntPtr oldBitmap = IntPtr.Zero;

            try
            {
                hBitmap = bitmap.GetHbitmap(Color.FromArgb(0));
                oldBitmap = SelectObject(memDc, hBitmap);

                SIZE size = new SIZE { cx = bitmap.Width, cy = bitmap.Height };
                POINT srcPoint = new POINT { X = 0, Y = 0 };
                POINT dstPoint = new POINT { X = dstX, Y = dstY };

                BLENDFUNCTION blend = new BLENDFUNCTION
                {
                    BlendOp = AC_SRC_OVER,
                    BlendFlags = 0,
                    SourceConstantAlpha = opacity,
                    AlphaFormat = AC_SRC_ALPHA
                };

                UpdateLayeredWindow(handle, screenDc, ref dstPoint, ref size,
                    memDc, ref srcPoint, 0, ref blend, ULW_ALPHA);
            }
            finally
            {
                ReleaseDC(IntPtr.Zero, screenDc);
                if (hBitmap != IntPtr.Zero)
                {
                    SelectObject(memDc, oldBitmap);
                    DeleteObject(hBitmap);
                }
                DeleteDC(memDc);
            }
        }
    }

    /// <summary>
    /// Hauptfenster: Laserpointer-Overlay, System-Tray-Steuerung und globale Hotkeys
    /// fuer Laserpointer, Klick-Effekte, Bildschirm-Zeichnen und Tasten-Anzeige.
    /// </summary>
    internal sealed class LaserOverlayForm : Form
    {
        private const int HOTKEY_LASER = 1;
        private const int HOTKEY_CLICKS = 2;
        private const int HOTKEY_DRAW = 3;
        private const int HOTKEY_KEYS = 4;

        private readonly System.Windows.Forms.Timer _followTimer;
        private readonly NotifyIcon _trayIcon;
        private readonly ToolStripMenuItem _laserMenuItem;
        private readonly ToolStripMenuItem _clickMenuItem;
        private readonly ToolStripMenuItem _drawMenuItem;
        private readonly ToolStripMenuItem _keystrokeMenuItem;
        private readonly ToolStripMenuItem _keystrokeAllKeysItem;
        private readonly ToolStripMenuItem[] _colorItems;
        private readonly ToolStripMenuItem[] _sizeItems;

        private readonly ClickRippleManager _clickRippleManager;
        private readonly KeystrokeOverlayForm _keystrokeOverlay;
        private DrawingOverlayForm _drawingOverlay;

        private Icon _iconActive;
        private Icon _iconInactive;

        private bool _isLaserActive;
        private Color _laserColor = Color.FromArgb(255, 255, 24, 24);
        private int _laserDiameter = 62; // Standardgroesse Mittel (62 px)
        private int _lastX = int.MinValue;
        private int _lastY = int.MinValue;
        private int _topmostTickCounter;

        public LaserOverlayForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            Size = new Size(_laserDiameter, _laserDiameter);

            _clickRippleManager = new ClickRippleManager(this);
            _keystrokeOverlay = new KeystrokeOverlayForm(this);

            _iconActive = CreateTrayIcon(_laserColor, true);
            _iconInactive = CreateTrayIcon(Color.Gray, false);

            // Kontextmenue fuer das Taskleisten-Symbol
            ContextMenuStrip menu = new ContextMenuStrip();

            _laserMenuItem = new ToolStripMenuItem("Laserpointer aktiv (Strg + Alt + L)");
            _laserMenuItem.Click += delegate { ToggleLaser(); };
            menu.Items.Add(_laserMenuItem);

            _clickMenuItem = new ToolStripMenuItem("Klick-Effekte (Strg + Alt + K)");
            _clickMenuItem.Click += delegate { ToggleClickEffects(); };
            menu.Items.Add(_clickMenuItem);

            _drawMenuItem = new ToolStripMenuItem("Bildschirm-Zeichnen starten (Strg + Alt + D)");
            _drawMenuItem.Click += delegate { ToggleDrawingMode(); };
            menu.Items.Add(_drawMenuItem);

            _keystrokeMenuItem = new ToolStripMenuItem("Tasten-Anzeige / Screencast (Strg + Alt + T)");
            _keystrokeMenuItem.Click += delegate { ToggleKeystrokes(); };
            menu.Items.Add(_keystrokeMenuItem);

            menu.Items.Add(new ToolStripSeparator());

            // Farbauswahl fuer Laserpointer
            ToolStripMenuItem colorMenu = new ToolStripMenuItem("Laser-Farbe");
            _colorItems = new ToolStripMenuItem[]
            {
                CreateColorItem("Rot (Standard)", Color.FromArgb(255, 255, 24, 24), true),
                CreateColorItem("Gruen", Color.FromArgb(255, 0, 230, 64), false),
                CreateColorItem("Blau", Color.FromArgb(255, 0, 150, 255), false),
                CreateColorItem("Orange", Color.FromArgb(255, 255, 145, 0), false)
            };
            colorMenu.DropDownItems.AddRange(_colorItems);
            menu.Items.Add(colorMenu);

            // Groessenauswahl fuer Laserpointer
            ToolStripMenuItem sizeMenu = new ToolStripMenuItem("Laser-Groesse");
            _sizeItems = new ToolStripMenuItem[]
            {
                CreateSizeItem("Klein", 44, false),
                CreateSizeItem("Mittel (Standard)", 62, true),
                CreateSizeItem("Gross", 88, false)
            };
            sizeMenu.DropDownItems.AddRange(_sizeItems);
            menu.Items.Add(sizeMenu);

            // Option fuer Tasten-Anzeige (Datenschutz-Standard: nur Shortcuts & Sondertasten)
            _keystrokeAllKeysItem = new ToolStripMenuItem("Tasten-Anzeige: Auch einzelne Buchstaben zeigen");
            _keystrokeAllKeysItem.CheckOnClick = true;
            _keystrokeAllKeysItem.Checked = false;
            _keystrokeAllKeysItem.CheckedChanged += delegate
            {
                _keystrokeOverlay.ShowSingleLetters = _keystrokeAllKeysItem.Checked;
            };
            menu.Items.Add(_keystrokeAllKeysItem);

            menu.Items.Add(new ToolStripSeparator());

            ToolStripMenuItem exitItem = new ToolStripMenuItem("Beenden");
            exitItem.Click += delegate { Close(); };
            menu.Items.Add(exitItem);

            // System-Tray-Icon
            _trayIcon = new NotifyIcon();
            _trayIcon.Icon = _iconInactive;
            _trayIcon.Text = "Laserpointer (Aus) - Strg + Alt + L";
            _trayIcon.ContextMenuStrip = menu;
            _trayIcon.Visible = true;
            _trayIcon.MouseClick += delegate(object sender, MouseEventArgs e)
            {
                if (e.Button == MouseButtons.Left)
                {
                    ToggleLaser();
                }
            };

            _followTimer = new System.Windows.Forms.Timer();
            _followTimer.Interval = 10;
            _followTimer.Tick += OnFollowTick;
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= NativeMethods.WS_EX_LAYERED | NativeMethods.WS_EX_TRANSPARENT |
                              NativeMethods.WS_EX_TOPMOST | NativeMethods.WS_EX_TOOLWINDOW |
                              NativeMethods.WS_EX_NOACTIVATE;
                return cp;
            }
        }

        protected override bool ShowWithoutActivation
        {
            get { return true; }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);

            uint mods = NativeMethods.MOD_CONTROL | NativeMethods.MOD_ALT | NativeMethods.MOD_NOREPEAT;
            bool okL = NativeMethods.RegisterHotKey(Handle, HOTKEY_LASER, mods, NativeMethods.VK_L);
            NativeMethods.RegisterHotKey(Handle, HOTKEY_CLICKS, mods, NativeMethods.VK_K);
            NativeMethods.RegisterHotKey(Handle, HOTKEY_DRAW, mods, NativeMethods.VK_D);
            NativeMethods.RegisterHotKey(Handle, HOTKEY_KEYS, mods, NativeMethods.VK_T);

            if (!okL)
            {
                _trayIcon.ShowBalloonTip(
                    4000,
                    "Laserpointer",
                    "Hinweis: Strg + Alt + L ist bereits belegt. Du kannst alle Funktionen ueber das Taskleisten-Symbol steuern.",
                    ToolTipIcon.Warning);
            }
            else
            {
                _trayIcon.ShowBalloonTip(
                    3500,
                    "Praesentations-Toolkit bereit",
                    "Strg+Alt+L: Laser | Strg+Alt+K: Klicks | Strg+Alt+D: Zeichnen | Strg+Alt+T: Tasten",
                    ToolTipIcon.Info);
            }

            RenderLaserBitmap();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            Hide();
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == NativeMethods.WM_HOTKEY)
            {
                int id = m.WParam.ToInt32();
                if (id == HOTKEY_LASER)
                {
                    ToggleLaser();
                    return;
                }
                if (id == HOTKEY_CLICKS)
                {
                    ToggleClickEffects();
                    return;
                }
                if (id == HOTKEY_DRAW)
                {
                    ToggleDrawingMode();
                    return;
                }
                if (id == HOTKEY_KEYS)
                {
                    ToggleKeystrokes();
                    return;
                }
            }
            base.WndProc(ref m);
        }

        private void ToggleLaser()
        {
            SetLaserActive(!_isLaserActive);
        }

        private void SetLaserActive(bool active)
        {
            _isLaserActive = active;
            _laserMenuItem.Checked = active;
            UpdateTrayState();

            if (active)
            {
                _lastX = int.MinValue;
                _lastY = int.MinValue;
                _topmostTickCounter = 0;

                Show();
                RenderLaserBitmap();
                UpdatePosition(true);
                NativeMethods.SetWindowPos(Handle, NativeMethods.HWND_TOPMOST, _lastX, _lastY,
                    _laserDiameter, _laserDiameter,
                    NativeMethods.SWP_NOSIZE | NativeMethods.SWP_NOACTIVATE | NativeMethods.SWP_SHOWWINDOW);
                _followTimer.Start();
            }
            else
            {
                _followTimer.Stop();
                Hide();
            }
        }

        private void ToggleClickEffects()
        {
            bool nextState = !_clickRippleManager.IsEnabled;
            _clickRippleManager.SetEnabled(nextState);
            _clickMenuItem.Checked = _clickRippleManager.IsEnabled;
            UpdateTrayState();
        }

        private void ToggleKeystrokes()
        {
            bool nextState = !_keystrokeOverlay.IsEnabled;
            _keystrokeOverlay.SetEnabled(nextState);
            _keystrokeMenuItem.Checked = _keystrokeOverlay.IsEnabled;
            UpdateTrayState();
        }

        private void ToggleDrawingMode()
        {
            if (_drawingOverlay != null && !_drawingOverlay.IsDisposed)
            {
                _drawingOverlay.Close();
                _drawingOverlay = null;
                _drawMenuItem.Checked = false;
                return;
            }

            // Laserpunkt waehrend des Zeichnens kurz verstecken, damit er nicht im Screenshot landet
            bool wasLaserActive = _isLaserActive;
            if (wasLaserActive)
            {
                Hide();
                Application.DoEvents();
            }

            _drawingOverlay = new DrawingOverlayForm();
            _drawingOverlay.FormClosed += delegate
            {
                _drawingOverlay = null;
                _drawMenuItem.Checked = false;
                if (wasLaserActive && _isLaserActive)
                {
                    Show();
                    UpdatePosition(true);
                }
            };

            _drawMenuItem.Checked = true;
            _drawingOverlay.Show();
            _drawingOverlay.Activate();
        }

        private void UpdateTrayState()
        {
            bool anyActive = _isLaserActive || _clickRippleManager.IsEnabled || _keystrokeOverlay.IsEnabled;
            _trayIcon.Icon = anyActive ? _iconActive : _iconInactive;

            List<string> activeLabels = new List<string>();
            if (_isLaserActive) activeLabels.Add("Laser");
            if (_clickRippleManager.IsEnabled) activeLabels.Add("Klicks");
            if (_keystrokeOverlay.IsEnabled) activeLabels.Add("Tasten");

            string text = activeLabels.Count > 0
                ? "Aktiv: " + string.Join(", ", activeLabels.ToArray())
                : "Laserpointer (Aus) - Strg + Alt + L";

            // NotifyIcon.Text darf maximal 63 Zeichen lang sein
            if (text.Length > 63)
            {
                text = text.Substring(0, 63);
            }
            _trayIcon.Text = text;
        }

        private void OnFollowTick(object sender, EventArgs e)
        {
            if (!_isLaserActive)
            {
                return;
            }

            _topmostTickCounter++;
            bool forceTopMost = (_topmostTickCounter >= 50);
            if (forceTopMost)
            {
                _topmostTickCounter = 0;
            }

            UpdatePosition(forceTopMost);
        }

        private void UpdatePosition(bool forceTopMost)
        {
            NativeMethods.POINT pt;
            if (!NativeMethods.GetCursorPos(out pt))
            {
                return;
            }

            int targetX = pt.X - (_laserDiameter / 2);
            int targetY = pt.Y - (_laserDiameter / 2);

            if (targetX != _lastX || targetY != _lastY || forceTopMost)
            {
                _lastX = targetX;
                _lastY = targetY;
                NativeMethods.SetWindowPos(Handle, NativeMethods.HWND_TOPMOST, targetX, targetY,
                    _laserDiameter, _laserDiameter,
                    NativeMethods.SWP_NOSIZE | NativeMethods.SWP_NOACTIVATE);
            }
        }

        private void RenderLaserBitmap()
        {
            if (!IsHandleCreated)
            {
                return;
            }

            int size = _laserDiameter;
            using (Bitmap bmp = new Bitmap(size, size, PixelFormat.Format32bppPArgb))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.Clear(Color.Transparent);

                    using (GraphicsPath glowPath = new GraphicsPath())
                    {
                        glowPath.AddEllipse(0, 0, size - 1, size - 1);
                        using (PathGradientBrush glowBrush = new PathGradientBrush(glowPath))
                        {
                            glowBrush.CenterPoint = new PointF(size / 2f, size / 2f);
                            glowBrush.CenterColor = Color.FromArgb(235, _laserColor.R, _laserColor.G, _laserColor.B);
                            glowBrush.SurroundColors = new Color[]
                            {
                                Color.FromArgb(0, _laserColor.R, _laserColor.G, _laserColor.B)
                            };

                            Blend blend = new Blend();
                            blend.Positions = new float[] { 0.0f, 0.35f, 0.70f, 1.0f };
                            blend.Factors = new float[] { 0.0f, 0.35f, 0.85f, 1.0f };
                            glowBrush.Blend = blend;

                            g.FillEllipse(glowBrush, 0, 0, size - 1, size - 1);
                        }
                    }

                    float midDiameter = size * 0.36f;
                    float midOffset = (size - midDiameter) / 2f;
                    using (SolidBrush midBrush = new SolidBrush(Color.FromArgb(245, _laserColor.R, _laserColor.G, _laserColor.B)))
                    {
                        g.FillEllipse(midBrush, midOffset, midOffset, midDiameter, midDiameter);
                    }

                    float coreDiameter = size * 0.16f;
                    float coreOffset = (size - coreDiameter) / 2f;
                    using (SolidBrush coreBrush = new SolidBrush(Color.FromArgb(255, 255, 250, 250)))
                    {
                        g.FillEllipse(coreBrush, coreOffset, coreOffset, coreDiameter, coreDiameter);
                    }
                }

                NativeMethods.POINT cursor;
                int dstX = Left;
                int dstY = Top;
                if (NativeMethods.GetCursorPos(out cursor))
                {
                    dstX = cursor.X - (bmp.Width / 2);
                    dstY = cursor.Y - (bmp.Height / 2);
                }

                NativeMethods.ApplyBitmapToLayeredWindow(Handle, bmp, dstX, dstY, 255);
            }
        }

        private ToolStripMenuItem CreateColorItem(string label, Color color, bool isChecked)
        {
            ToolStripMenuItem item = new ToolStripMenuItem(label);
            item.Checked = isChecked;
            item.Click += delegate
            {
                _laserColor = color;
                foreach (ToolStripMenuItem other in _colorItems)
                {
                    other.Checked = (other == item);
                }

                Icon oldIcon = _iconActive;
                _iconActive = CreateTrayIcon(_laserColor, true);
                UpdateTrayState();
                if (oldIcon != null)
                {
                    oldIcon.Dispose();
                }

                RenderLaserBitmap();
            };
            return item;
        }

        private ToolStripMenuItem CreateSizeItem(string label, int diameter, bool isChecked)
        {
            ToolStripMenuItem item = new ToolStripMenuItem(label);
            item.Checked = isChecked;
            item.Click += delegate
            {
                _laserDiameter = diameter;
                foreach (ToolStripMenuItem other in _sizeItems)
                {
                    other.Checked = (other == item);
                }

                RenderLaserBitmap();
                if (_isLaserActive)
                {
                    _lastX = int.MinValue;
                    UpdatePosition(true);
                }
            };
            return item;
        }

        private static Icon CreateTrayIcon(Color color, bool active)
        {
            using (Bitmap bmp = new Bitmap(32, 32, PixelFormat.Format32bppArgb))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.Clear(Color.Transparent);

                    if (active)
                    {
                        using (SolidBrush halo = new SolidBrush(Color.FromArgb(110, color)))
                        {
                            g.FillEllipse(halo, 2, 2, 28, 28);
                        }
                        using (SolidBrush dot = new SolidBrush(color))
                        {
                            g.FillEllipse(dot, 7, 7, 18, 18);
                        }
                        using (SolidBrush core = new SolidBrush(Color.White))
                        {
                            g.FillEllipse(core, 12, 12, 8, 8);
                        }
                    }
                    else
                    {
                        using (Pen ring = new Pen(Color.FromArgb(180, 160, 160, 160), 3f))
                        {
                            g.DrawEllipse(ring, 5, 5, 22, 22);
                        }
                        using (SolidBrush center = new SolidBrush(Color.FromArgb(190, 140, 140, 140)))
                        {
                            g.FillEllipse(center, 11, 11, 10, 10);
                        }
                    }
                }

                IntPtr hIcon = bmp.GetHicon();
                try
                {
                    using (Icon temp = Icon.FromHandle(hIcon))
                    {
                        return (Icon)temp.Clone();
                    }
                }
                finally
                {
                    NativeMethods.DestroyIcon(hIcon);
                }
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _followTimer.Stop();
            _followTimer.Dispose();

            NativeMethods.UnregisterHotKey(Handle, HOTKEY_LASER);
            NativeMethods.UnregisterHotKey(Handle, HOTKEY_CLICKS);
            NativeMethods.UnregisterHotKey(Handle, HOTKEY_DRAW);
            NativeMethods.UnregisterHotKey(Handle, HOTKEY_KEYS);

            _clickRippleManager.Dispose();
            _keystrokeOverlay.Dispose();
            if (_drawingOverlay != null && !_drawingOverlay.IsDisposed)
            {
                _drawingOverlay.Close();
            }

            _trayIcon.Visible = false;
            _trayIcon.Dispose();

            if (_iconActive != null) _iconActive.Dispose();
            if (_iconInactive != null) _iconInactive.Dispose();

            base.OnFormClosing(e);
        }
    }

    // =========================================================================
    // FEATURE 1: KLICK-EFFEKTE (Ripple-Ringe fuer Links- und Rechtsklick)
    // =========================================================================
    internal sealed class ClickRippleManager : IDisposable
    {
        private readonly Control _invoker;
        private readonly NativeMethods.LowLevelHookProc _mouseProc;
        private readonly ClickRippleWindow[] _pool;
        private int _nextPoolIndex;
        private IntPtr _hookId = IntPtr.Zero;

        public bool IsEnabled { get; private set; }

        public ClickRippleManager(Control invoker)
        {
            _invoker = invoker;
            _mouseProc = HookCallback;
            _pool = new ClickRippleWindow[3];
            for (int i = 0; i < _pool.Length; i++)
            {
                _pool[i] = new ClickRippleWindow();
            }
        }

        public void SetEnabled(bool enabled)
        {
            if (enabled == IsEnabled)
            {
                return;
            }

            if (enabled)
            {
                using (Process curProcess = Process.GetCurrentProcess())
                using (ProcessModule curModule = curProcess.MainModule)
                {
                    _hookId = NativeMethods.SetWindowsHookEx(
                        NativeMethods.WH_MOUSE_LL,
                        _mouseProc,
                        NativeMethods.GetModuleHandle(curModule.ModuleName),
                        0);
                }
                IsEnabled = (_hookId != IntPtr.Zero);
            }
            else
            {
                if (_hookId != IntPtr.Zero)
                {
                    NativeMethods.UnhookWindowsHookEx(_hookId);
                    _hookId = IntPtr.Zero;
                }
                IsEnabled = false;
            }
        }

        private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0)
            {
                int msg = wParam.ToInt32();
                if (msg == NativeMethods.WM_LBUTTONDOWN || msg == NativeMethods.WM_RBUTTONDOWN)
                {
                    NativeMethods.MSLLHOOKSTRUCT hookStruct =
                        (NativeMethods.MSLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(NativeMethods.MSLLHOOKSTRUCT));
                    int x = hookStruct.pt.X;
                    int y = hookStruct.pt.Y;
                    bool isLeft = (msg == NativeMethods.WM_LBUTTONDOWN);

                    if (_invoker.IsHandleCreated && !_invoker.IsDisposed)
                    {
                        _invoker.BeginInvoke(new MethodInvoker(delegate
                        {
                            TriggerRipple(x, y, isLeft);
                        }));
                    }
                }
            }
            return NativeMethods.CallNextHookEx(_hookId, nCode, wParam, lParam);
        }

        private void TriggerRipple(int x, int y, bool isLeftClick)
        {
            ClickRippleWindow win = _pool[_nextPoolIndex];
            _nextPoolIndex = (_nextPoolIndex + 1) % _pool.Length;
            Color color = isLeftClick
                ? Color.FromArgb(255, 255, 196, 0)   // Kraeftiges Gold-Gelb fuer Linksklick
                : Color.FromArgb(255, 0, 174, 255);  // Klares Blau fuer Rechtsklick
            win.Play(x, y, color);
        }

        public void Dispose()
        {
            SetEnabled(false);
            for (int i = 0; i < _pool.Length; i++)
            {
                if (_pool[i] != null && !_pool[i].IsDisposed)
                {
                    _pool[i].Close();
                    _pool[i].Dispose();
                }
            }
        }
    }

    internal sealed class ClickRippleWindow : Form
    {
        private const int CANVAS_SIZE = 104;
        private const int DURATION_MS = 320;

        private readonly System.Windows.Forms.Timer _animTimer;
        private int _centerX;
        private int _centerY;
        private Color _ringColor;
        private int _startTick;

        public ClickRippleWindow()
        {
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            Size = new Size(CANVAS_SIZE, CANVAS_SIZE);

            _animTimer = new System.Windows.Forms.Timer();
            _animTimer.Interval = 15;
            _animTimer.Tick += OnAnimTick;
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= NativeMethods.WS_EX_LAYERED | NativeMethods.WS_EX_TRANSPARENT |
                              NativeMethods.WS_EX_TOPMOST | NativeMethods.WS_EX_TOOLWINDOW |
                              NativeMethods.WS_EX_NOACTIVATE;
                return cp;
            }
        }

        protected override bool ShowWithoutActivation
        {
            get { return true; }
        }

        public void Play(int screenX, int screenY, Color color)
        {
            _centerX = screenX;
            _centerY = screenY;
            _ringColor = color;
            _startTick = Environment.TickCount;

            if (!Visible)
            {
                Show();
            }

            RenderFrame(0.0f);
            NativeMethods.SetWindowPos(Handle, NativeMethods.HWND_TOPMOST,
                _centerX - (CANVAS_SIZE / 2), _centerY - (CANVAS_SIZE / 2),
                CANVAS_SIZE, CANVAS_SIZE,
                NativeMethods.SWP_NOACTIVATE | NativeMethods.SWP_SHOWWINDOW);
            _animTimer.Start();
        }

        private void OnAnimTick(object sender, EventArgs e)
        {
            int elapsed = unchecked(Environment.TickCount - _startTick);
            if (elapsed >= DURATION_MS)
            {
                _animTimer.Stop();
                Hide();
                return;
            }

            float progress = (float)elapsed / DURATION_MS;
            RenderFrame(progress);
        }

        private void RenderFrame(float progress)
        {
            // Ease-Out-Kurve fuer natuerliche Ausbreitung
            float eased = 1.0f - (float)Math.Pow(1.0f - progress, 2.2);
            float radius = 8.0f + eased * 38.0f;
            float alphaFactor = 1.0f - progress;
            int alpha = Math.Max(0, Math.Min(255, (int)(230 * alphaFactor)));
            float penWidth = Math.Max(1.5f, 4.5f * (1.0f - progress * 0.55f));

            using (Bitmap bmp = new Bitmap(CANVAS_SIZE, CANVAS_SIZE, PixelFormat.Format32bppPArgb))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.Clear(Color.Transparent);

                    float x = (CANVAS_SIZE / 2f) - radius;
                    float y = (CANVAS_SIZE / 2f) - radius;
                    float d = radius * 2f;

                    // Dezente weiche Fuellung im Inneren
                    int fillAlpha = Math.Max(0, (int)(55 * alphaFactor));
                    using (SolidBrush fill = new SolidBrush(Color.FromArgb(fillAlpha, _ringColor)))
                    {
                        g.FillEllipse(fill, x, y, d, d);
                    }

                    // Leichte dunkle Aussenkontur fuer gute Lesbarkeit auf weissen Seiten
                    int shadowAlpha = Math.Max(0, (int)(105 * alphaFactor));
                    using (Pen shadowPen = new Pen(Color.FromArgb(shadowAlpha, 20, 20, 20), penWidth + 2.0f))
                    {
                        g.DrawEllipse(shadowPen, x, y, d, d);
                    }

                    // Haupt-Ring
                    using (Pen ringPen = new Pen(Color.FromArgb(alpha, _ringColor), penWidth))
                    {
                        g.DrawEllipse(ringPen, x, y, d, d);
                    }
                }

                NativeMethods.ApplyBitmapToLayeredWindow(
                    Handle,
                    bmp,
                    _centerX - (CANVAS_SIZE / 2),
                    _centerY - (CANVAS_SIZE / 2),
                    255);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _animTimer.Stop();
            _animTimer.Dispose();
            base.OnFormClosing(e);
        }
    }

    // =========================================================================
    // FEATURE 2: BILDSCHIRM-ZEICHNEN (Einkreisen, Pfeile, Rahmen ueber allem)
    // =========================================================================
    internal enum DrawToolKind
    {
        Freehand,
        Arrow,
        Rectangle
    }

    internal sealed class DrawStroke
    {
        public DrawToolKind Kind;
        public Color Color;
        public float Width;
        public List<Point> Points = new List<Point>();
    }

    internal sealed class DrawingOverlayForm : Form
    {
        private readonly Bitmap _screenSnapshot;
        private readonly List<DrawStroke> _strokes = new List<DrawStroke>();
        private DrawStroke _currentStroke;
        private Color _activeColor = Color.FromArgb(255, 255, 42, 42);
        private float _strokeWidth = 5.0f;

        public DrawingOverlayForm()
        {
            Screen targetScreen = Screen.FromPoint(Cursor.Position);
            Rectangle bounds = targetScreen.Bounds;

            // Einmaligen Schnappschuss des aktuellen Bildschirms aufnehmen -> 100% fluessig & kein Fehlklick
            _screenSnapshot = new Bitmap(bounds.Width, bounds.Height, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(_screenSnapshot))
            {
                g.CopyFromScreen(bounds.Location, Point.Empty, bounds.Size);
            }

            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            Bounds = bounds;
            TopMost = true;
            ShowInTaskbar = false;
            DoubleBuffered = true;
            KeyPreview = true;
            Cursor = Cursors.Cross;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            if (e.Button == MouseButtons.Right)
            {
                Close();
                return;
            }

            if (e.Button == MouseButtons.Left)
            {
                DrawToolKind kind = DrawToolKind.Freehand;
                if ((ModifierKeys & Keys.Shift) == Keys.Shift)
                {
                    kind = DrawToolKind.Arrow;
                }
                else if ((ModifierKeys & Keys.Control) == Keys.Control)
                {
                    kind = DrawToolKind.Rectangle;
                }

                _currentStroke = new DrawStroke
                {
                    Kind = kind,
                    Color = _activeColor,
                    Width = _strokeWidth
                };
                _currentStroke.Points.Add(e.Location);
                _currentStroke.Points.Add(e.Location);
                Invalidate();
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_currentStroke == null)
            {
                return;
            }

            if (_currentStroke.Kind == DrawToolKind.Freehand)
            {
                Point last = _currentStroke.Points[_currentStroke.Points.Count - 1];
                int dx = e.X - last.X;
                int dy = e.Y - last.Y;
                if ((dx * dx + dy * dy) >= 4)
                {
                    _currentStroke.Points.Add(e.Location);
                    Invalidate();
                }
            }
            else
            {
                _currentStroke.Points[1] = e.Location;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (_currentStroke != null && e.Button == MouseButtons.Left)
            {
                _strokes.Add(_currentStroke);
                _currentStroke = null;
                Invalidate();
            }
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            if (e.Delta > 0)
            {
                _strokeWidth = Math.Min(18.0f, _strokeWidth + 1.5f);
            }
            else if (e.Delta < 0)
            {
                _strokeWidth = Math.Max(2.0f, _strokeWidth - 1.5f);
            }
            Invalidate();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            if (e.KeyCode == Keys.Escape)
            {
                Close();
                return;
            }

            if (e.Control && e.KeyCode == Keys.Z)
            {
                if (_strokes.Count > 0)
                {
                    _strokes.RemoveAt(_strokes.Count - 1);
                    Invalidate();
                }
                return;
            }

            if (e.KeyCode == Keys.Delete || e.KeyCode == Keys.C)
            {
                _strokes.Clear();
                _currentStroke = null;
                Invalidate();
                return;
            }

            switch (e.KeyCode)
            {
                case Keys.D1:
                case Keys.NumPad1:
                    _activeColor = Color.FromArgb(255, 255, 42, 42); // Rot
                    Invalidate();
                    break;
                case Keys.D2:
                case Keys.NumPad2:
                    _activeColor = Color.FromArgb(255, 0, 220, 90);   // Gruen
                    Invalidate();
                    break;
                case Keys.D3:
                case Keys.NumPad3:
                    _activeColor = Color.FromArgb(255, 0, 162, 255); // Blau
                    Invalidate();
                    break;
                case Keys.D4:
                case Keys.NumPad4:
                    _activeColor = Color.FromArgb(255, 255, 196, 0); // Gelb/Orange
                    Invalidate();
                    break;
                case Keys.D5:
                case Keys.NumPad5:
                    _activeColor = Color.FromArgb(255, 255, 255, 255); // Weiss
                    Invalidate();
                    break;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.DrawImageUnscaled(_screenSnapshot, 0, 0);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            foreach (DrawStroke stroke in _strokes)
            {
                RenderStroke(g, stroke);
            }
            if (_currentStroke != null)
            {
                RenderStroke(g, _currentStroke);
            }

            DrawHelpBanner(g);
        }

        private static void RenderStroke(Graphics g, DrawStroke stroke)
        {
            if (stroke.Points.Count < 2)
            {
                return;
            }

            using (Pen pen = new Pen(stroke.Color, stroke.Width))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;

                if (stroke.Kind == DrawToolKind.Freehand)
                {
                    g.DrawLines(pen, stroke.Points.ToArray());
                }
                else if (stroke.Kind == DrawToolKind.Arrow)
                {
                    using (AdjustableArrowCap arrowCap = new AdjustableArrowCap(4.2f, 5.0f, true))
                    {
                        pen.CustomEndCap = arrowCap;
                        g.DrawLine(pen, stroke.Points[0], stroke.Points[1]);
                    }
                }
                else if (stroke.Kind == DrawToolKind.Rectangle)
                {
                    Point p0 = stroke.Points[0];
                    Point p1 = stroke.Points[1];
                    int x = Math.Min(p0.X, p1.X);
                    int y = Math.Min(p0.Y, p1.Y);
                    int w = Math.Abs(p1.X - p0.X);
                    int h = Math.Abs(p1.Y - p0.Y);
                    if (w > 1 && h > 1)
                    {
                        g.DrawRectangle(pen, x, y, w, h);
                    }
                }
            }
        }

        private void DrawHelpBanner(Graphics g)
        {
            string info = string.Format(
                "ZEICHNEN  |  1-5: Farbe  |  Umschalt: Pfeil  |  Strg: Rahmen  |  Mausrad: {0:0}px  |  Strg+Z: Rueckgaengig  |  Esc / Rechtsklick: Beenden",
                _strokeWidth);

            using (Font font = new Font("Segoe UI", 9.5f, FontStyle.Bold))
            {
                SizeF textSize = g.MeasureString(info, font);
                int padX = 18;
                int padY = 8;
                int dotSpace = 20;
                int boxW = (int)textSize.Width + padX * 2 + dotSpace;
                int boxH = (int)textSize.Height + padY * 2;
                int boxX = (Width - boxW) / 2;
                int boxY = 14;

                using (GraphicsPath pill = CreateRoundedRect(boxX, boxY, boxW, boxH, boxH / 2))
                {
                    using (SolidBrush bg = new SolidBrush(Color.FromArgb(200, 20, 24, 34)))
                    {
                        g.FillPath(bg, pill);
                    }
                    using (Pen border = new Pen(Color.FromArgb(90, 255, 255, 255), 1.2f))
                    {
                        g.DrawPath(border, pill);
                    }
                }

                // Aktuelle Farbe als kleiner Punkt links in der Leiste
                using (SolidBrush colorDot = new SolidBrush(_activeColor))
                {
                    g.FillEllipse(colorDot, boxX + 14, boxY + (boxH - 12) / 2, 12, 12);
                }

                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(245, 245, 250)))
                {
                    g.DrawString(info, font, textBrush, boxX + padX + dotSpace - 4, boxY + padY);
                }
            }
        }

        private static GraphicsPath CreateRoundedRect(int x, int y, int w, int h, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(x, y, d, d, 180, 90);
            path.AddArc(x + w - d, y, d, d, 270, 90);
            path.AddArc(x + w - d, y + h - d, d, d, 0, 90);
            path.AddArc(x, y + h - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (_screenSnapshot != null)
            {
                _screenSnapshot.Dispose();
            }
            base.OnFormClosed(e);
        }
    }

    // =========================================================================
    // FEATURE 3: TASTEN-ANZEIGE / KEYSTROKE-HUD (fuer Screenvideos & Tutorials)
    // =========================================================================
    internal sealed class KeystrokeOverlayForm : Form
    {
        private const int HOLD_MS = 1400;
        private const int FADE_MS = 450;

        private readonly Control _invoker;
        private readonly NativeMethods.LowLevelHookProc _kbdProc;
        private readonly System.Windows.Forms.Timer _fadeTimer;

        private IntPtr _hookId = IntPtr.Zero;
        private Bitmap _currentBitmap;
        private int _dstX;
        private int _dstY;
        private int _shownAtTick;
        private string _lastDisplayText = string.Empty;
        private int _repeatCount = 1;

        public bool IsEnabled { get; private set; }
        public bool ShowSingleLetters { get; set; }

        public KeystrokeOverlayForm(Control invoker)
        {
            _invoker = invoker;
            _kbdProc = HookCallback;

            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            Size = new Size(200, 64);

            _fadeTimer = new System.Windows.Forms.Timer();
            _fadeTimer.Interval = 25;
            _fadeTimer.Tick += OnFadeTick;
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= NativeMethods.WS_EX_LAYERED | NativeMethods.WS_EX_TRANSPARENT |
                              NativeMethods.WS_EX_TOPMOST | NativeMethods.WS_EX_TOOLWINDOW |
                              NativeMethods.WS_EX_NOACTIVATE;
                return cp;
            }
        }

        protected override bool ShowWithoutActivation
        {
            get { return true; }
        }

        public void SetEnabled(bool enabled)
        {
            if (enabled == IsEnabled)
            {
                return;
            }

            if (enabled)
            {
                using (Process curProcess = Process.GetCurrentProcess())
                using (ProcessModule curModule = curProcess.MainModule)
                {
                    _hookId = NativeMethods.SetWindowsHookEx(
                        NativeMethods.WH_KEYBOARD_LL,
                        _kbdProc,
                        NativeMethods.GetModuleHandle(curModule.ModuleName),
                        0);
                }
                IsEnabled = (_hookId != IntPtr.Zero);
            }
            else
            {
                if (_hookId != IntPtr.Zero)
                {
                    NativeMethods.UnhookWindowsHookEx(_hookId);
                    _hookId = IntPtr.Zero;
                }
                IsEnabled = false;
                _fadeTimer.Stop();
                Hide();
            }
        }

        private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0)
            {
                int msg = wParam.ToInt32();
                if (msg == NativeMethods.WM_KEYDOWN || msg == NativeMethods.WM_SYSKEYDOWN)
                {
                    NativeMethods.KBDLLHOOKSTRUCT kbd =
                        (NativeMethods.KBDLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(NativeMethods.KBDLLHOOKSTRUCT));
                    Keys key = (Keys)kbd.vkCode;

                    string formatted = FormatKeyEvent(key);
                    if (!string.IsNullOrEmpty(formatted) && _invoker.IsHandleCreated && !_invoker.IsDisposed)
                    {
                        _invoker.BeginInvoke(new MethodInvoker(delegate
                        {
                            ShowKeyBadge(formatted);
                        }));
                    }
                }
            }
            return NativeMethods.CallNextHookEx(_hookId, nCode, wParam, lParam);
        }

        private string FormatKeyEvent(Keys key)
        {
            // Reine Modifier-Tasten allein nicht einblenden
            if (key == Keys.LControlKey || key == Keys.RControlKey || key == Keys.ControlKey ||
                key == Keys.LShiftKey || key == Keys.RShiftKey || key == Keys.ShiftKey ||
                key == Keys.LMenu || key == Keys.RMenu || key == Keys.Menu ||
                key == Keys.LWin || key == Keys.RWin)
            {
                return null;
            }

            bool ctrl = IsKeyDown(Keys.LControlKey) || IsKeyDown(Keys.RControlKey);
            bool alt = IsKeyDown(Keys.LMenu) || IsKeyDown(Keys.RMenu);
            bool shift = IsKeyDown(Keys.LShiftKey) || IsKeyDown(Keys.RShiftKey);
            bool win = IsKeyDown(Keys.LWin) || IsKeyDown(Keys.RWin);

            bool hasShortcutMod = ctrl || alt || win;
            bool isSpecial = IsSpecialKey(key);

            // Datenschutz-Standard: ohne Shortcut-Modifier und ohne Sondertaste nur anzeigen,
            // wenn der Nutzer ausdruecklich "Auch einzelne Buchstaben zeigen" aktiviert hat.
            if (!hasShortcutMod && !isSpecial && !ShowSingleLetters)
            {
                return null;
            }

            string keyName = GetFriendlyKeyName(key);
            if (string.IsNullOrEmpty(keyName))
            {
                return null;
            }

            List<string> parts = new List<string>();
            if (ctrl) parts.Add("Strg");
            if (alt) parts.Add("Alt");
            if (shift && (hasShortcutMod || isSpecial)) parts.Add("Umschalt");
            if (win) parts.Add("Win");
            parts.Add(keyName);

            return string.Join(" + ", parts.ToArray());
        }

        private static bool IsKeyDown(Keys key)
        {
            return (NativeMethods.GetAsyncKeyState((int)key) & 0x8000) != 0;
        }

        private static bool IsSpecialKey(Keys key)
        {
            if (key >= Keys.F1 && key <= Keys.F24) return true;
            switch (key)
            {
                case Keys.Escape:
                case Keys.Enter:
                case Keys.Tab:
                case Keys.Back:
                case Keys.Delete:
                case Keys.Insert:
                case Keys.Home:
                case Keys.End:
                case Keys.PageUp:
                case Keys.PageDown:
                case Keys.Up:
                case Keys.Down:
                case Keys.Left:
                case Keys.Right:
                case Keys.PrintScreen:
                case Keys.Space:
                    return true;
                default:
                    return false;
            }
        }

        private static string GetFriendlyKeyName(Keys key)
        {
            if (key >= Keys.A && key <= Keys.Z) return key.ToString();
            if (key >= Keys.D0 && key <= Keys.D9) return ((int)(key - Keys.D0)).ToString();
            if (key >= Keys.NumPad0 && key <= Keys.NumPad9) return "Num " + ((int)(key - Keys.NumPad0));
            if (key >= Keys.F1 && key <= Keys.F24) return key.ToString();

            switch (key)
            {
                case Keys.Escape: return "Esc";
                case Keys.Enter: return "Enter";
                case Keys.Tab: return "Tab";
                case Keys.Back: return "Rueck";
                case Keys.Delete: return "Entf";
                case Keys.Insert: return "Einfg";
                case Keys.Home: return "Pos1";
                case Keys.End: return "Ende";
                case Keys.PageUp: return "Bild \u2191";
                case Keys.PageDown: return "Bild \u2193";
                case Keys.Up: return "\u2191";
                case Keys.Down: return "\u2193";
                case Keys.Left: return "\u2190";
                case Keys.Right: return "\u2192";
                case Keys.Space: return "Leertaste";
                case Keys.PrintScreen: return "Druck";
                case Keys.Oemplus: return "+";
                case Keys.OemMinus: return "-";
                case Keys.Oemcomma: return ",";
                case Keys.OemPeriod: return ".";
                default: return null;
            }
        }

        private void ShowKeyBadge(string text)
        {
            int now = Environment.TickCount;
            if (Visible && text == _lastDisplayText && unchecked(now - _shownAtTick) < HOLD_MS)
            {
                _repeatCount++;
            }
            else
            {
                _lastDisplayText = text;
                _repeatCount = 1;
            }

            _shownAtTick = now;
            string renderText = (_repeatCount > 1)
                ? string.Format("{0}  \u00D7{1}", _lastDisplayText, _repeatCount)
                : _lastDisplayText;

            BuildBadgeBitmap(renderText);

            // Unten mittig auf dem Monitor anzeigen, auf dem sich gerade die Maus befindet
            Screen screen = Screen.FromPoint(Cursor.Position);
            Rectangle area = screen.WorkingArea;
            _dstX = area.Left + (area.Width - _currentBitmap.Width) / 2;
            _dstY = area.Bottom - _currentBitmap.Height - 48;

            if (!Visible)
            {
                Show();
            }

            NativeMethods.ApplyBitmapToLayeredWindow(Handle, _currentBitmap, _dstX, _dstY, 255);
            NativeMethods.SetWindowPos(Handle, NativeMethods.HWND_TOPMOST,
                _dstX, _dstY, _currentBitmap.Width, _currentBitmap.Height,
                NativeMethods.SWP_NOACTIVATE | NativeMethods.SWP_SHOWWINDOW);

            _fadeTimer.Start();
        }

        private void BuildBadgeBitmap(string text)
        {
            if (_currentBitmap != null)
            {
                _currentBitmap.Dispose();
                _currentBitmap = null;
            }

            using (Font font = new Font("Segoe UI", 18f, FontStyle.Bold))
            {
                SizeF textSize;
                using (Bitmap probe = new Bitmap(1, 1))
                using (Graphics pg = Graphics.FromImage(probe))
                {
                    textSize = pg.MeasureString(text, font);
                }

                int padX = 26;
                int padY = 12;
                int width = Math.Max(110, (int)Math.Ceiling(textSize.Width) + padX * 2);
                int height = (int)Math.Ceiling(textSize.Height) + padY * 2;

                Bitmap bmp = new Bitmap(width, height, PixelFormat.Format32bppPArgb);
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                    g.Clear(Color.Transparent);

                    int r = 16;
                    using (GraphicsPath path = new GraphicsPath())
                    {
                        path.AddArc(2, 2, r * 2, r * 2, 180, 90);
                        path.AddArc(width - r * 2 - 3, 2, r * 2, r * 2, 270, 90);
                        path.AddArc(width - r * 2 - 3, height - r * 2 - 3, r * 2, r * 2, 0, 90);
                        path.AddArc(2, height - r * 2 - 3, r * 2, r * 2, 90, 90);
                        path.CloseFigure();

                        using (SolidBrush bg = new SolidBrush(Color.FromArgb(222, 22, 26, 36)))
                        {
                            g.FillPath(bg, path);
                        }
                        using (Pen border = new Pen(Color.FromArgb(115, 255, 255, 255), 1.6f))
                        {
                            g.DrawPath(border, path);
                        }
                    }

                    using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(255, 250, 250, 255)))
                    {
                        float tx = (width - textSize.Width) / 2f;
                        float ty = (height - textSize.Height) / 2f;
                        g.DrawString(text, font, textBrush, tx, ty);
                    }
                }

                _currentBitmap = bmp;
            }
        }

        private void OnFadeTick(object sender, EventArgs e)
        {
            int elapsed = unchecked(Environment.TickCount - _shownAtTick);
            if (elapsed < HOLD_MS)
            {
                return;
            }

            int fadeElapsed = elapsed - HOLD_MS;
            if (fadeElapsed >= FADE_MS)
            {
                _fadeTimer.Stop();
                Hide();
                return;
            }

            float alphaRatio = 1.0f - ((float)fadeElapsed / FADE_MS);
            byte opacity = (byte)Math.Max(0, Math.Min(255, (int)(255 * alphaRatio)));
            if (_currentBitmap != null)
            {
                NativeMethods.ApplyBitmapToLayeredWindow(Handle, _currentBitmap, _dstX, _dstY, opacity);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            SetEnabled(false);
            _fadeTimer.Dispose();
            if (_currentBitmap != null)
            {
                _currentBitmap.Dispose();
            }
            base.OnFormClosing(e);
        }
    }
}
