using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace LaserPointerTool
{
    internal static class Program
    {
        [DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();

        [STAThread]
        private static void Main()
        {
            // DPI-Awareness aktivieren, damit der Laserpunkt auch bei 125%/150%-Skalierung
            // und mehreren Monitoren exakt unter dem Mauszeiger liegt.
            try { SetProcessDPIAware(); } catch { }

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
    /// Transparentes, klick-durchlaessiges Overlay-Fenster, das dem Mauszeiger
    /// ueber alle Programme und Monitore hinweg folgt.
    /// </summary>
    internal sealed class LaserOverlayForm : Form
    {
        // --- Win32-Konstanten ---
        private const int WS_EX_TOPMOST = 0x00000008;
        private const int WS_EX_TRANSPARENT = 0x00000020;
        private const int WS_EX_TOOLWINDOW = 0x00000080;
        private const int WS_EX_LAYERED = 0x00080000;
        private const int WS_EX_NOACTIVATE = 0x08000000;

        private const int WM_HOTKEY = 0x0312;
        private const int HOTKEY_ID = 1;
        private const uint MOD_ALT = 0x0001;
        private const uint MOD_CONTROL = 0x0002;
        private const uint MOD_NOREPEAT = 0x4000;
        private const uint VK_L = 0x4C;

        private const byte AC_SRC_OVER = 0x00;
        private const byte AC_SRC_ALPHA = 0x01;
        private const int ULW_ALPHA = 0x02;

        private static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        private const uint SWP_NOSIZE = 0x0001;
        private const uint SWP_NOMOVE = 0x0002;
        private const uint SWP_NOACTIVATE = 0x0010;
        private const uint SWP_SHOWWINDOW = 0x0040;

        // --- Win32-Strukturen & APIs (reine Windows-Bordmittel) ---
        [StructLayout(LayoutKind.Sequential)]
        private struct POINT
        {
            public int X;
            public int Y;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct SIZE
        {
            public int cx;
            public int cy;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        private struct BLENDFUNCTION
        {
            public byte BlendOp;
            public byte BlendFlags;
            public byte SourceConstantAlpha;
            public byte AlphaFormat;
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        [DllImport("user32.dll")]
        private static extern bool GetCursorPos(out POINT lpPoint);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetWindowPos(
            IntPtr hWnd, IntPtr hWndInsertAfter,
            int X, int Y, int cx, int cy, uint uFlags);

        [DllImport("user32.dll", ExactSpelling = true, SetLastError = true)]
        private static extern bool UpdateLayeredWindow(
            IntPtr hwnd, IntPtr hdcDst, ref POINT pptDst, ref SIZE psize,
            IntPtr hdcSrc, ref POINT pptSrc, int crKey,
            ref BLENDFUNCTION pblend, int dwFlags);

        [DllImport("user32.dll", ExactSpelling = true, SetLastError = true)]
        private static extern IntPtr GetDC(IntPtr hWnd);

        [DllImport("user32.dll", ExactSpelling = true)]
        private static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

        [DllImport("gdi32.dll", ExactSpelling = true, SetLastError = true)]
        private static extern IntPtr CreateCompatibleDC(IntPtr hDC);

        [DllImport("gdi32.dll", ExactSpelling = true, SetLastError = true)]
        private static extern bool DeleteDC(IntPtr hdc);

        [DllImport("gdi32.dll", ExactSpelling = true)]
        private static extern IntPtr SelectObject(IntPtr hDC, IntPtr hObject);

        [DllImport("gdi32.dll", ExactSpelling = true, SetLastError = true)]
        private static extern bool DeleteObject(IntPtr hObject);

        // --- Zustand & UI ---
        private readonly System.Windows.Forms.Timer _followTimer;
        private readonly NotifyIcon _trayIcon;
        private readonly ToolStripMenuItem _toggleMenuItem;
        private readonly ToolStripMenuItem[] _colorItems;
        private readonly ToolStripMenuItem[] _sizeItems;

        private Icon _iconActive;
        private Icon _iconInactive;

        private bool _isLaserActive;
        private Color _laserColor = Color.FromArgb(255, 255, 24, 24); // Klassisches Laser-Rot
        private int _laserDiameter = 62; // Standardgroesse (inkl. weichem Glow)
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

            // Icons fuer die Taskleiste programmatisch erzeugen (keine externen Dateien noetig)
            _iconActive = CreateTrayIcon(_laserColor, true);
            _iconInactive = CreateTrayIcon(Color.Gray, false);

            // Kontextmenue fuer das Taskleisten-Symbol
            ContextMenuStrip menu = new ContextMenuStrip();

            _toggleMenuItem = new ToolStripMenuItem("Laserpointer aktiv (Strg + Alt + L)");
            _toggleMenuItem.CheckOnClick = false;
            _toggleMenuItem.Click += delegate { ToggleLaser(); };
            menu.Items.Add(_toggleMenuItem);

            menu.Items.Add(new ToolStripSeparator());

            // Farbauswahl
            ToolStripMenuItem colorMenu = new ToolStripMenuItem("Farbe");
            _colorItems = new ToolStripMenuItem[]
            {
                CreateColorItem("Rot (Standard)", Color.FromArgb(255, 255, 24, 24), true),
                CreateColorItem("Gruen", Color.FromArgb(255, 0, 230, 64), false),
                CreateColorItem("Blau", Color.FromArgb(255, 0, 150, 255), false),
                CreateColorItem("Orange", Color.FromArgb(255, 255, 145, 0), false)
            };
            colorMenu.DropDownItems.AddRange(_colorItems);
            menu.Items.Add(colorMenu);

            // Groessenauswahl
            ToolStripMenuItem sizeMenu = new ToolStripMenuItem("Groesse");
            _sizeItems = new ToolStripMenuItem[]
            {
                CreateSizeItem("Klein", 44, false),
                CreateSizeItem("Mittel (Standard)", 62, true),
                CreateSizeItem("Gross", 88, false)
            };
            sizeMenu.DropDownItems.AddRange(_sizeItems);
            menu.Items.Add(sizeMenu);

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

            // Timer fuer fluessige Cursor-Verfolgung (~100 FPS bei minimaler CPU-Last)
            _followTimer = new System.Windows.Forms.Timer();
            _followTimer.Interval = 10;
            _followTimer.Tick += OnFollowTick;
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= WS_EX_LAYERED | WS_EX_TRANSPARENT | WS_EX_TOPMOST | WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE;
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

            // Globalen Hotkey Strg + Alt + L registrieren
            bool ok = RegisterHotKey(Handle, HOTKEY_ID, MOD_CONTROL | MOD_ALT | MOD_NOREPEAT, VK_L);
            if (!ok)
            {
                _trayIcon.ShowBalloonTip(
                    4000,
                    "Laserpointer",
                    "Hinweis: Strg + Alt + L ist bereits belegt. Du kannst den Laserpointer ueber das Symbol in der Taskleiste ein-/ausschalten.",
                    ToolTipIcon.Warning);
            }
            else
            {
                _trayIcon.ShowBalloonTip(
                    2500,
                    "Laserpointer bereit",
                    "Mit Strg + Alt + L (oder Klick auf dieses Symbol) ein- und ausschalten.",
                    ToolTipIcon.Info);
            }

            RenderLaserBitmap();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            // Beim Start zunaechst ausgeblendet bleiben, bis der Nutzer ihn einschaltet
            Hide();
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_HOTKEY && m.WParam.ToInt32() == HOTKEY_ID)
            {
                ToggleLaser();
                return;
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
            _toggleMenuItem.Checked = active;
            _trayIcon.Icon = active ? _iconActive : _iconInactive;
            _trayIcon.Text = active
                ? "Laserpointer (AKTIV) - Strg + Alt + L"
                : "Laserpointer (Aus) - Strg + Alt + L";

            if (active)
            {
                _lastX = int.MinValue;
                _lastY = int.MinValue;
                _topmostTickCounter = 0;

                Show();
                RenderLaserBitmap();
                UpdatePosition(true);
                SetWindowPos(Handle, HWND_TOPMOST, _lastX, _lastY, _laserDiameter, _laserDiameter,
                    SWP_NOSIZE | SWP_NOACTIVATE | SWP_SHOWWINDOW);
                _followTimer.Start();
            }
            else
            {
                _followTimer.Stop();
                Hide();
            }
        }

        private void OnFollowTick(object sender, EventArgs e)
        {
            if (!_isLaserActive)
            {
                return;
            }

            _topmostTickCounter++;
            // Alle ~500 ms TopMost auffrischen, damit Vollbild-Praesentationen den Punkt nicht ueberdecken
            bool forceTopMost = (_topmostTickCounter >= 50);
            if (forceTopMost)
            {
                _topmostTickCounter = 0;
            }

            UpdatePosition(forceTopMost);
        }

        private void UpdatePosition(bool forceTopMost)
        {
            POINT pt;
            if (!GetCursorPos(out pt))
            {
                return;
            }

            int targetX = pt.X - (_laserDiameter / 2);
            int targetY = pt.Y - (_laserDiameter / 2);

            if (targetX != _lastX || targetY != _lastY || forceTopMost)
            {
                _lastX = targetX;
                _lastY = targetY;
                SetWindowPos(Handle, HWND_TOPMOST, targetX, targetY, _laserDiameter, _laserDiameter,
                    SWP_NOSIZE | SWP_NOACTIVATE);
            }
        }

        /// <summary>
        /// Zeichnet den Laserpunkt mit hellem Kern und weichem, transparentem Glow
        /// direkt in das Alpha-Layered-Fenster.
        /// </summary>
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

                    // 1. Aeusserer weicher Glow (radialer Verlauf)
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

                            // Sanfte Abnahme nach aussen fuer realistischen Laser-Look
                            Blend blend = new Blend();
                            blend.Positions = new float[] { 0.0f, 0.35f, 0.70f, 1.0f };
                            blend.Factors = new float[] { 0.0f, 0.35f, 0.85f, 1.0f };
                            glowBrush.Blend = blend;

                            g.FillEllipse(glowBrush, 0, 0, size - 1, size - 1);
                        }
                    }

                    // 2. Kraeftiger innerer Laserpunkt
                    float midDiameter = size * 0.36f;
                    float midOffset = (size - midDiameter) / 2f;
                    using (SolidBrush midBrush = new SolidBrush(Color.FromArgb(245, _laserColor.R, _laserColor.G, _laserColor.B)))
                    {
                        g.FillEllipse(midBrush, midOffset, midOffset, midDiameter, midDiameter);
                    }

                    // 3. Heller weisser Kern in der Mitte (wie bei einem echten Laserpointer)
                    float coreDiameter = size * 0.16f;
                    float coreOffset = (size - coreDiameter) / 2f;
                    using (SolidBrush coreBrush = new SolidBrush(Color.FromArgb(255, 255, 250, 250)))
                    {
                        g.FillEllipse(coreBrush, coreOffset, coreOffset, coreDiameter, coreDiameter);
                    }
                }

                ApplyBitmapToLayeredWindow(bmp);
            }
        }

        private void ApplyBitmapToLayeredWindow(Bitmap bitmap)
        {
            IntPtr screenDc = GetDC(IntPtr.Zero);
            IntPtr memDc = CreateCompatibleDC(screenDc);
            IntPtr hBitmap = IntPtr.Zero;
            IntPtr oldBitmap = IntPtr.Zero;

            try
            {
                hBitmap = bitmap.GetHbitmap(Color.FromArgb(0));
                oldBitmap = SelectObject(memDc, hBitmap);

                POINT cursor;
                int dstX = Left;
                int dstY = Top;
                if (GetCursorPos(out cursor))
                {
                    dstX = cursor.X - (bitmap.Width / 2);
                    dstY = cursor.Y - (bitmap.Height / 2);
                }

                SIZE size = new SIZE { cx = bitmap.Width, cy = bitmap.Height };
                POINT srcPoint = new POINT { X = 0, Y = 0 };
                POINT dstPoint = new POINT { X = dstX, Y = dstY };

                BLENDFUNCTION blend = new BLENDFUNCTION
                {
                    BlendOp = AC_SRC_OVER,
                    BlendFlags = 0,
                    SourceConstantAlpha = 255,
                    AlphaFormat = AC_SRC_ALPHA
                };

                UpdateLayeredWindow(Handle, screenDc, ref dstPoint, ref size,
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
                if (_isLaserActive)
                {
                    _trayIcon.Icon = _iconActive;
                }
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
                    DestroyIcon(hIcon);
                }
            }
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool DestroyIcon(IntPtr hIcon);

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _followTimer.Stop();
            _followTimer.Dispose();
            UnregisterHotKey(Handle, HOTKEY_ID);

            _trayIcon.Visible = false;
            _trayIcon.Dispose();

            if (_iconActive != null) _iconActive.Dispose();
            if (_iconInactive != null) _iconInactive.Dispose();

            base.OnFormClosing(e);
        }
    }
}
