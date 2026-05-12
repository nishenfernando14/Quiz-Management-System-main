using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuizManagementSystem
{
    public static class ModernDialog
    {
        public static DialogResult Show(
            string text,
            string caption = "EDU QUIZ",
            MessageBoxButtons buttons = MessageBoxButtons.OK,
            MessageBoxIcon icon = MessageBoxIcon.None)
        {
            using (Form dlg = new Form())
            {
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.StartPosition   = FormStartPosition.CenterParent;
                dlg.Size            = new Size(500, 210);
                dlg.BackColor       = Theme.Background;
                dlg.ForeColor       = Theme.TextPrimary;
                dlg.Font            = Theme.AppFont;
                dlg.Text            = string.IsNullOrEmpty(caption) ? "EDU QUIZ" : caption;
                dlg.MinimizeBox     = false;
                dlg.MaximizeBox     = false;

                // ── Top separator bar ──────────────────────────────────────────
                Panel topBar = new Panel()
                {
                    Dock      = DockStyle.Top,
                    Height    = 4,
                    BackColor = Theme.Primary
                };
                dlg.Controls.Add(topBar);

                // ── Button panel ───────────────────────────────────────────────
                // (added early so it docks to bottom before fill)
                Panel btnPanel = new Panel()
                {
                    Dock      = DockStyle.Bottom,
                    Height    = 58,
                    BackColor = Theme.Surface
                };
                dlg.Controls.Add(btnPanel);

                // ── Content Panel for auto-scrolling ───────────────────────────
                Panel contentPanel = new Panel()
                {
                    Dock       = DockStyle.Fill,
                    AutoScroll = true,
                    BackColor  = Color.Transparent
                };
                dlg.Controls.Add(contentPanel);

                // ── Message label ──────────────────────────────────────────────
                int lblLeft = 20;
                int lblTop  = 24;

                // icon
                if (icon != MessageBoxIcon.None)
                {
                    PictureBox pic = new PictureBox()
                    {
                        Size     = new Size(32, 32),
                        Location = new Point(20, 24),
                        SizeMode = PictureBoxSizeMode.StretchImage,
                        BackColor = Color.Transparent
                    };
                    switch (icon)
                    {
                        case MessageBoxIcon.Question: pic.Image = SystemIcons.Question.ToBitmap();    break;
                        case MessageBoxIcon.Warning:  pic.Image = SystemIcons.Warning.ToBitmap();     break;
                        case MessageBoxIcon.Error:    pic.Image = SystemIcons.Error.ToBitmap();       break;
                        default:                      pic.Image = SystemIcons.Information.ToBitmap(); break;
                    }
                    contentPanel.Controls.Add(pic);
                    lblLeft = pic.Right + 16;
                }

                Label lbl = new Label()
                {
                    AutoSize    = true,
                    MaximumSize = new Size(dlg.ClientSize.Width - lblLeft - 25, 0),
                    Text        = text,
                    Location    = new Point(lblLeft, lblTop),
                    ForeColor   = Theme.TextPrimary,
                    BackColor   = Color.Transparent,
                    Font        = new Font(Theme.AppFont.FontFamily, 10.5F, FontStyle.Regular)
                };
                contentPanel.Controls.Add(lbl);

                // Adjust dialog size dynamically based on text length!
                int requiredHeight = lblTop + lbl.PreferredHeight + 40 + btnPanel.Height + 40; // padding + titlebar overhead
                if (requiredHeight < 210) requiredHeight = 210;
                if (requiredHeight > 650) requiredHeight = 650; // Cap max height, let panel handle scrolling
                
                dlg.Size = new Size(dlg.Width, requiredHeight);

                // Create buttons
                Button btnOk     = MakeBtn("OK",     DialogResult.OK);
                Button btnYes    = MakeBtn("Yes",    DialogResult.Yes);
                Button btnNo     = MakeBtn("No",     DialogResult.No);
                Button btnCancel = MakeBtn("Cancel", DialogResult.Cancel);

                Button[] created;
                switch (buttons)
                {
                    case MessageBoxButtons.OKCancel:     created = new[] { btnOk, btnCancel }; break;
                    case MessageBoxButtons.YesNo:        created = new[] { btnYes, btnNo };    break;
                    case MessageBoxButtons.YesNoCancel:  created = new[] { btnYes, btnNo, btnCancel }; break;
                    default:                             created = new[] { btnOk };            break;
                }

                // Position buttons right-aligned
                const int btnW = 96, btnH = 34, gap = 10;
                int totalW = created.Length * btnW + (created.Length - 1) * gap;
                int x = btnPanel.Width - totalW - 16;
                foreach (var b in created)
                {
                    b.Location = new Point(x, (btnPanel.Height - btnH) / 2);
                    b.Size     = new Size(btnW, btnH);
                    btnPanel.Controls.Add(b);
                    x += btnW + gap;
                }

                dlg.AcceptButton = Array.Find(created, b => b.DialogResult == DialogResult.OK
                                                          || b.DialogResult == DialogResult.Yes) ?? created[0];
                dlg.CancelButton = Array.Find(created, b => b.DialogResult == DialogResult.Cancel
                                                          || b.DialogResult == DialogResult.No);

                return dlg.ShowDialog();
            }
        }

        private static Button MakeBtn(string text, DialogResult dr)
        {
            var b = new Button()
            {
                Text         = text,
                DialogResult = dr,
                FlatStyle    = FlatStyle.Flat,
                BackColor    = Theme.Primary,
                ForeColor    = Theme.TextPrimary,
                Font         = Theme.BtnFont,
                Cursor       = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            b.FlatAppearance.BorderSize  = 0;
            b.FlatAppearance.BorderColor = Theme.Primary;
            b.MouseEnter += (s, e) => b.BackColor = Theme.PrimaryHover;
            b.MouseLeave += (s, e) => b.BackColor = Theme.Primary;
            return b;
        }

        private static bool IsDarkColor(Color c)
        {
            double brightness = (0.299 * c.R + 0.587 * c.G + 0.114 * c.B) / 255.0;
            return brightness < 0.6;
        }
    }
}

