using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace QuizManagementSystem
{
    public static class Theme
    {
        // ── Modern Blue Gradient Palette ─────────────────────────────────────
        public static readonly Color Primary          = Color.FromArgb(37,  99,  235);   // Blue-600
        public static readonly Color PrimaryHover     = Color.FromArgb(29,  78,  216);   // Blue-700
        public static readonly Color PrimaryLight     = Color.FromArgb(59, 130, 246);    // Blue-500
        public static readonly Color Accent           = Color.FromArgb(99, 200, 255);    // Cyan accent
        public static readonly Color AccentGlow       = Color.FromArgb(56, 189, 248);    // Sky-400
        public static readonly Color Danger           = Color.FromArgb(239,  68,  68);   // Red-500
        public static readonly Color Success          = Color.FromArgb( 34, 197,  94);   // Green-500

        // Background gradient colours (vibrant deep blue to mid cyan-blue)
        public static readonly Color BgTop            = Color.FromArgb( 15,  23,  42);   // Slate 900
        public static readonly Color BgBottom         = Color.FromArgb( 14, 116, 144);   // Cyan 700 / modern blue gradient
        public static readonly Color Background       = Color.FromArgb( 15,  23,  42);   // fallback solid

        // Surface / card colours
        public static readonly Color Surface          = Color.FromArgb( 20,  34,  72);   // dark card
        public static readonly Color SurfaceAlt       = Color.FromArgb( 30,  50,  95);   // input / row bg
        public static readonly Color SurfaceHover     = Color.FromArgb( 35,  58, 110);
        public static readonly Color Border           = Color.FromArgb( 55,  90, 160);   // subtle blue border

        // Text
        public static readonly Color TextPrimary      = Color.FromArgb(240, 246, 255);   // almost white
        public static readonly Color TextSecondary    = Color.FromArgb(148, 183, 230);   // muted blue-grey
        public static readonly Color TextDark         = Color.FromArgb( 10,  14,  40);   // for light surfaces

        // Kept for back-compat
        public static readonly Color TextLight = TextPrimary;
        public static readonly Color Surface2  = Surface;

        // ── Typography ────────────────────────────────────────────────────────
        private const string FF1 = "Segoe UI Variable Text";
        private const string FF2 = "Segoe UI";
        private const string FF3 = "Arial";

        public static readonly Font TitleFont   = CreateFont(26F, FontStyle.Bold);
        public static readonly Font HeadingFont = CreateFont(14F, FontStyle.Bold);
        public static readonly Font AppFont     = CreateFont(11F, FontStyle.Regular);
        public static readonly Font SubFont     = CreateFont(10F,  FontStyle.Regular);
        public static readonly Font BtnFont     = CreateFont(11F, FontStyle.Bold);
        public static readonly Font InputFont   = CreateFont(11F, FontStyle.Regular);
        public static readonly Font LabelFont   = CreateFont(11F, FontStyle.Regular);
        public static readonly Font SmallFont   = CreateFont(9.5F, FontStyle.Regular);

        private static Font CreateFont(float size, FontStyle style)
        {
            try   { return new Font(FF1, size, style, GraphicsUnit.Point); }
            catch
            {
                try { return new Font(FF2, size, style, GraphicsUnit.Point); }
                catch { return new Font(FF3, size, style, GraphicsUnit.Point); }
            }
        }

        // ── Apply theme to an entire form ────────────────────────────────────
        public static void Apply(Form form)
        {
            form.SuspendLayout();

            // Strip old look, apply solid bg fallback (gradient is painted below)
            form.BackgroundImage = null;
            form.BackColor  = Background;
            form.ForeColor  = TextPrimary;
            form.Font       = AppFont;

            // Hook gradient paint
            form.Paint -= Form_Paint;
            form.Paint += Form_Paint;
            form.Resize -= Form_Resize;
            form.Resize += Form_Resize;

            foreach (Control ctl in GetAllControls(form))
                ApplyToControl(ctl);

            form.ResumeLayout(true);
        }

        private static void Form_Resize(object sender, EventArgs e)
        {
            if (sender is Form f) f.Invalidate();
        }

        // ── Gradient background painting ──────────────────────────────────────
        private static void Form_Paint(object sender, PaintEventArgs e)
        {
            if (!(sender is Form f)) return;
            using (var brush = new LinearGradientBrush(
                new Point(0, 0), new Point(0, f.ClientSize.Height),
                BgTop, BgBottom))
            {
                e.Graphics.FillRectangle(brush, f.ClientRectangle);
            }
        }

        // ── Per-control styling ───────────────────────────────────────────────
        private static void ApplyToControl(Control ctl)
        {
            if (ctl is Label lbl)
            {
                // Preserve original size logic to maintain hierarchy
                float origSize = lbl.Font.Size;
                
                if (origSize >= 24)
                {
                    lbl.Font = TitleFont;
                    lbl.ForeColor = TextPrimary;
                }
                else if (origSize >= 14)
                {
                    lbl.Font = HeadingFont;
                    lbl.ForeColor = TextPrimary;
                }
                else
                {
                    lbl.Font = LabelFont;
                    lbl.ForeColor = TextPrimary; // Use crisp white for all text
                }
                
                lbl.BackColor = Color.Transparent;

                // Remove text shadow paint hook to fix blur
                lbl.Paint -= Lbl_Paint;
            }
            else if (ctl is Button btn)
            {
                btn.FlatStyle   = FlatStyle.Flat;
                btn.BackColor   = Primary;
                btn.ForeColor   = TextPrimary;
                btn.Font        = BtnFont;
                btn.FlatAppearance.BorderSize  = 1;
                btn.FlatAppearance.BorderColor = Color.White; // Extremely clean, modern sharp border
                btn.Cursor                     = Cursors.Hand;
                btn.UseVisualStyleBackColor    = false;

                // Remove previous rounded region
                btn.Region = null; 

                // Unhook to allow native smooth rendering without blur
                btn.Paint -= Btn_Paint;
                
                btn.MouseEnter -= Btn_MouseEnter;
                btn.MouseLeave -= Btn_MouseLeave;
                btn.MouseEnter += Btn_MouseEnter;
                btn.MouseLeave += Btn_MouseLeave;
            }
            else if (ctl is TextBox txt)
            {
                txt.BackColor   = SurfaceAlt;
                txt.ForeColor   = TextPrimary;
                txt.Font        = InputFont;
                txt.BorderStyle = BorderStyle.FixedSingle;
            }
            else if (ctl is ComboBox cmb)
            {
                cmb.BackColor = SurfaceAlt;
                cmb.ForeColor = TextPrimary;
                cmb.Font      = InputFont;
                cmb.FlatStyle = FlatStyle.Flat;
                cmb.ItemHeight = 26; // Modern larger height
            }
            else if (ctl is ListBox lb)
            {
                lb.BackColor = SurfaceAlt;
                lb.ForeColor = TextPrimary;
                lb.Font      = InputFont;
            }
            else if (ctl is DataGridView dgv)
            {
                dgv.BackgroundColor = Surface;
                dgv.GridColor       = Border;
                dgv.ForeColor       = TextPrimary;
                dgv.Font            = AppFont;
                dgv.RowsDefaultCellStyle.BackColor             = Surface;
                dgv.RowsDefaultCellStyle.ForeColor             = TextPrimary;
                dgv.RowsDefaultCellStyle.Font                  = AppFont;
                dgv.AlternatingRowsDefaultCellStyle.BackColor  = SurfaceAlt;
                dgv.AlternatingRowsDefaultCellStyle.ForeColor  = TextPrimary;
                dgv.EnableHeadersVisualStyles                  = false;
                dgv.ColumnHeadersDefaultCellStyle.BackColor    = Primary;
                dgv.ColumnHeadersDefaultCellStyle.ForeColor    = TextPrimary;
                dgv.ColumnHeadersDefaultCellStyle.Font         = HeadingFont;
                dgv.ColumnHeadersBorderStyle                   = DataGridViewHeaderBorderStyle.None;
                dgv.BorderStyle                                = BorderStyle.None;
                dgv.SelectionMode                              = DataGridViewSelectionMode.FullRowSelect;
                dgv.DefaultCellStyle.SelectionBackColor        = PrimaryHover;
                dgv.DefaultCellStyle.SelectionForeColor        = TextPrimary;
                dgv.RowTemplate.Height                         = 38;
                dgv.ColumnHeadersHeight                        = 48;
            }
            else if (ctl is RadioButton rb)
            {
                rb.BackColor = Color.Transparent;
                rb.ForeColor = TextPrimary;
                rb.Font      = InputFont;
            }
            else if (ctl is CheckBox cb)
            {
                cb.BackColor = Color.Transparent;
                cb.ForeColor = TextPrimary;
                cb.Font      = InputFont;
            }
            else if (ctl is Panel pnl)
            {
                pnl.BackColor = Color.Transparent;
            }
            else if (ctl is GroupBox gb)
            {
                gb.ForeColor = TextSecondary;
                gb.BackColor = Color.Transparent;
                gb.Font      = LabelFont;
            }
            else if (ctl is PictureBox)
            {
                ctl.BackColor = Color.Transparent;
                var pic = (PictureBox)ctl;
                
                // ONLY replace the main illustration (pictureBox1). 
                // Do not overwrite secondary pictures like logos (pictureBox2).
                if (pic.Image != null && pic.Name == "pictureBox1")
                {
                    string formName = ctl.TopLevelControl != null ? ctl.TopLevelControl.GetType().Name : "Form";
                    string imagePath = System.IO.Path.Combine(Application.StartupPath, "Assets");
                    try
                    {
                        if (formName.Contains("Login"))
                            pic.Image = Image.FromFile(System.IO.Path.Combine(imagePath, "login.png"));
                        else if (formName.Contains("Start"))
                            pic.Image = Image.FromFile(System.IO.Path.Combine(imagePath, "start.png"));
                        else if (formName.Contains("Quiz") || formName.Contains("Question"))
                            pic.Image = Image.FromFile(System.IO.Path.Combine(imagePath, "quiz.png"));
                        else if (formName.Contains("Result") || formName.Contains("Dashboard") || formName.Contains("User") || formName.Contains("Subjects"))
                            pic.Image = Image.FromFile(System.IO.Path.Combine(imagePath, "dashboard.png"));
                        else 
                            pic.Image = CreateModernIllustration(pic.Width, pic.Height, pic.Name, formName);
                    }
                    catch
                    {
                        pic.Image = CreateModernIllustration(pic.Width, pic.Height, pic.Name, formName);
                    }
                    pic.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
        }

        private static Bitmap CreateModernIllustration(int width, int height, string seedText, string formName)
        {
            int w = Math.Max(180, width);
            int h = Math.Max(140, height);
            var bmp = new Bitmap(w, h);
            int seed = (formName + seedText ?? string.Empty).Aggregate(17, (acc, ch) => acc * 31 + ch);
            var rng = new Random(seed);

            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var bg = new LinearGradientBrush(
                    new Rectangle(0, 0, w, h),
                    Color.FromArgb(26, 58, 132),
                    Color.FromArgb(48, 123, 214),
                    LinearGradientMode.ForwardDiagonal))
                {
                    g.FillRectangle(bg, 0, 0, w, h);
                }

                // Decorative background blobs
                for (int i = 0; i < 5; i++)
                {
                    int size = rng.Next(Math.Max(24, w / 6), Math.Max(60, w / 2));
                    int x = rng.Next(-size / 3, Math.Max(1, w - size / 2));
                    int y = rng.Next(-size / 3, Math.Max(1, h - size / 2));
                    Color blob = (i % 2 == 0)
                        ? Color.FromArgb(85, 143, 212, 255)
                        : Color.FromArgb(75, 96, 165, 255);
                    using (var b = new SolidBrush(blob))
                        g.FillEllipse(b, x, y, size, size);
                }

                int cx = w / 2;
                int cy = h / 2;

                if (formName.Contains("Login"))
                {
                    // Draw Lock and User profile
                    using (var p = new Pen(Color.White, Math.Max(2f, w * 0.02f)))
                    {
                        g.DrawEllipse(p, cx - w * 0.15f, cy - h * 0.25f, w * 0.3f, w * 0.3f);
                        g.DrawArc(p, cx - w * 0.25f, cy + h * 0.05f, w * 0.5f, w * 0.4f, 180, 180);
                    }
                }
                else if (formName.Contains("Start"))
                {
                    // Draw Rocket or Play button
                    using (var b = new SolidBrush(Color.FromArgb(218, 255, 255, 255)))
                    {
                        var path = new GraphicsPath();
                        path.AddPolygon(new[] {
                            new PointF(cx - w * 0.15f, cy - h * 0.2f),
                            new PointF(cx + w * 0.25f, cy),
                            new PointF(cx - w * 0.15f, cy + h * 0.2f)
                        });
                        g.FillPath(b, path);
                        
                        using (var p = new Pen(Color.FromArgb(80, 255, 255, 255), 4f))
                            g.DrawEllipse(p, cx - w * 0.3f, cy - h * 0.3f, w * 0.6f, h * 0.6f);
                    }
                }
                else if (formName.Contains("Quiz") || formName.Contains("Question"))
                {
                    // Draw Question Mark
                    using (var font = new Font("Segoe UI", Math.Max(20, h / 3f), FontStyle.Bold))
                    using (var textBrush = new SolidBrush(Color.White))
                    {
                        var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                        g.DrawString("?", font, textBrush, new RectangleF(0, 0, w, h), sf);
                        
                        using (var p = new Pen(Color.FromArgb(120, 255, 255, 255), 3f))
                            g.DrawEllipse(p, cx - w * 0.25f, cy - h * 0.25f, w * 0.5f, h * 0.5f);
                    }
                }
                else if (formName.Contains("Result") || formName.Contains("User"))
                {
                    // Draw Bar Chart element
                    using (var b = new SolidBrush(Color.White))
                    using (var p = new Pen(Color.White, 3f))
                    {
                        g.DrawLine(p, cx - w * 0.2f, cy + h * 0.2f, cx + w * 0.3f, cy + h * 0.2f);
                        g.DrawLine(p, cx - w * 0.2f, cy + h * 0.2f, cx - w * 0.2f, cy - h * 0.2f);
                        
                        g.FillRectangle(b, cx - w * 0.1f, cy + h * 0.05f, w * 0.1f, h * 0.15f);
                        g.FillRectangle(b, cx + w * 0.05f, cy - h * 0.1f, w * 0.1f, h * 0.3f);
                        g.FillRectangle(b, cx + w * 0.2f, cy - h * 0.2f, w * 0.1f, h * 0.4f);
                    }
                }
                else
                {
                    // Default EDU card (Dashboard, ManageSubjects, etc)
                    int cardW = (int)(w * 0.65f);
                    int cardH = (int)(h * 0.6f);
                    int cardX = (w - cardW) / 2;
                    int cardY = (h - cardH) / 2;
                    using (var cardPath = RoundedRect(new Rectangle(cardX, cardY, cardW, cardH), 18))
                    using (var cardBrush = new SolidBrush(Color.FromArgb(218, 255, 255, 255)))
                    {
                        g.FillPath(cardBrush, cardPath);
                    }

                    using (var p = new Pen(Color.FromArgb(180, 42, 79, 154), 2f))
                    {
                        g.DrawLine(p, cardX + 16, cardY + cardH * 0.3f, cardX + cardW - 16, cardY + cardH * 0.3f);
                        g.DrawLine(p, cardX + 16, cardY + cardH * 0.6f, cardX + cardW - 16, cardY + cardH * 0.6f);
                    }

                    using (var textBrush = new SolidBrush(Color.FromArgb(18, 56, 120)))
                    using (var font = new Font("Segoe UI", Math.Max(10, h / 14f), FontStyle.Bold))
                    {
                        var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                        g.DrawString("EDU", font, textBrush, new RectangleF(0, 0, w, h), sf);
                    }
                }
            }

            return bmp;
        }

        private static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            int r = Math.Max(2, radius);
            var path = new GraphicsPath();
            path.AddArc(bounds.Left, bounds.Top, r * 2, r * 2, 180, 90);
            path.AddArc(bounds.Right - r * 2, bounds.Top, r * 2, r * 2, 270, 90);
            path.AddArc(bounds.Right - r * 2, bounds.Bottom - r * 2, r * 2, r * 2, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - r * 2, r * 2, r * 2, 90, 90);
            path.CloseFigure();
            return path;
        }

        // ── Custom Paints ─────────────────────────────────────────────
        private static void Lbl_Paint(object sender, PaintEventArgs e)
        {
            // Empty placeholder replacing previous custom shadow drawing to prevent blurry text loops
        }

        private static void Btn_Paint(object sender, PaintEventArgs e)
        {
            // Empty placeholder replacing previous custom drawing to prevent blurry text and outdated shadows
        }

        private static void Btn_MouseEnter(object sender, EventArgs e)
        {
            if (sender is Button b) { b.BackColor = PrimaryHover; b.Invalidate(); }
        }
        private static void Btn_MouseLeave(object sender, EventArgs e)
        {
            if (sender is Button b) { b.BackColor = Primary; b.Invalidate(); }
        }

        // ── Responsive anchoring ──────────────────────────────────────────────
        public static void ApplyAnchors(Form form)
        {
            // Keep designer-set anchor behavior. The previous auto-anchoring
            // could move controls into each other on resize.
        }

        // ── Helpers ───────────────────────────────────────────────────────────
        private static Control[] GetAllControls(Control parent)
        {
            return parent.Controls.Cast<Control>()
                .SelectMany(c => new[] { c }.Concat(GetAllControls(c)))
                .ToArray();
        }
    }
}
