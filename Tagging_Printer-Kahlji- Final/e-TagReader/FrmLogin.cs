using System;
using System.Configuration;
using System.Drawing;
using System.Windows.Forms;

namespace _2CQR
{
    /// <summary>
    /// Login form — 2CQR PRN Tag Printing Software.
    /// Left panel: gold brand panel with 2CQR logo.
    /// Right panel: TabControl with Login tab (username / password / sign-in).
    /// </summary>
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
            ApplyTheme();
            this.AcceptButton = btnLogin;   // Enter key anywhere triggers Sign In
            this.ActiveControl = txtUsername; // Start focus on username
        }

        // ════════════════════════════════════════════════════════════════════
        // THEME
        // ════════════════════════════════════════════════════════════════════
        private void ApplyTheme()
        {
            this.BackColor = Color.White;

            // ── Left panel ────────────────────────────────────────────────────
            pnlLeft.BackColor = UITheme.AccentGold;

            lblBrand.ForeColor  = Color.White;
            lblBrand.Font       = new Font("Segoe UI", 32f, FontStyle.Bold);

            lblBrandSub.ForeColor = Color.FromArgb(255, 238, 170);
            lblBrandSub.Font      = new Font("Segoe UI", 13f, FontStyle.Regular);

            lblCopyright.ForeColor = Color.FromArgb(220, 195, 130);
            lblCopyright.Font      = UITheme.FontSmall;

            // ── TabControl ────────────────────────────────────────────────────
            tabLogin.BackColor  = Color.White;
            tabLogin.Font       = new Font("Segoe UI", 11f, FontStyle.Bold);

            tabPageLogin.BackColor = Color.White;

            // ── Right panel content ───────────────────────────────────────────
            pnlRight.BackColor = Color.White;

            lblWelcome.ForeColor = UITheme.TextDark;
            lblWelcome.Font      = new Font("Segoe UI", 22f, FontStyle.Bold);

            lblSignIn.ForeColor = UITheme.TextMid;
            lblSignIn.Font      = UITheme.FontSubtitle;

            pnlSep.BackColor = UITheme.AccentGold;

            lblUser.ForeColor = UITheme.TextMid;
            lblUser.Font      = UITheme.FontLabelBold;

            lblPass.ForeColor = UITheme.TextMid;
            lblPass.Font      = UITheme.FontLabelBold;

            // Username textbox — visible border
            txtUsername.BackColor   = Color.White;
            txtUsername.ForeColor   = UITheme.TextDark;
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font        = UITheme.FontInput;

            // Password container — draw border via Paint
            pnlPassRow.BackColor   = Color.White;
            pnlPassRow.BorderStyle = BorderStyle.FixedSingle;
            pnlPassRow.Paint      += PnlPassRow_Paint;

            txtPassword.BackColor = Color.White;
            txtPassword.ForeColor = UITheme.TextDark;
            txtPassword.Font      = UITheme.FontInput;

            // Error
            lblError.ForeColor = UITheme.ErrorRed;
            lblError.Font      = UITheme.FontSmall;

            // Login button
            btnLogin.BackColor               = UITheme.BtnPrimary;
            btnLogin.ForeColor               = Color.White;
            btnLogin.FlatStyle               = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Font                    = new Font("Segoe UI", 13f, FontStyle.Bold);
            btnLogin.Cursor                  = Cursors.Hand;

            // Version
            lblVersion.ForeColor = UITheme.TextMuted;
            lblVersion.Font      = UITheme.FontSmall;
        }

        // Draw a gold border around the password panel
        private void PnlPassRow_Paint(object sender, PaintEventArgs e)
        {
            using (var pen = new System.Drawing.Pen(UITheme.BorderColor, 1))
                e.Graphics.DrawRectangle(pen, 0, 0, pnlPassRow.Width - 1, pnlPassRow.Height - 1);
        }

        // ── Button hover ──────────────────────────────────────────────────────
        private void btnLogin_MouseEnter(object sender, EventArgs e)
            => btnLogin.BackColor = UITheme.AccentGoldHover;
        private void btnLogin_MouseLeave(object sender, EventArgs e)
            => btnLogin.BackColor = UITheme.BtnPrimary;

        // ── Show / hide password ──────────────────────────────────────────────
        private void btnShowPass_Click(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !txtPassword.UseSystemPasswordChar;
            btnShowPass.Text = txtPassword.UseSystemPasswordChar ? "👁" : "🙈";
        }

        // ── Enter key navigation ──────────────────────────────────────────────
        private void txtUsername_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) txtPassword.Focus();
        }
        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) btnLogin_Click(sender, e);
        }

        // ── Login logic ───────────────────────────────────────────────────────
        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;
            lblError.Text    = "";

            string user = txtUsername.Text.Trim();
            string pass = txtPassword.Text;

            if (string.IsNullOrEmpty(user))
            {
                ShowError("Please enter your username.");
                txtUsername.Focus();
                return;
            }
            if (string.IsNullOrEmpty(pass))
            {
                ShowError("Please enter your password.");
                txtPassword.Focus();
                return;
            }

            btnLogin.Enabled = false;
            btnLogin.Text    = "Signing in…";
            Application.DoEvents();

            try
            {
                string configUser = ConfigurationManager.AppSettings["userName"] ?? "admin";
                string configPass = ConfigurationManager.AppSettings["Password"] ?? "admin@123";

                if (user.Equals(configUser, StringComparison.OrdinalIgnoreCase) && pass == configPass)
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, $"Login successful: {user}");
                    Form2 mainForm = new Form2();
                    mainForm.LoggedInUser = user;   // pass username to main form
                    mainForm.Show();
                    this.Hide();
                    // Only close login form when main form closes (not when logout re-shows login)
                    mainForm.FormClosed += (s, args) =>
                    {
                        if (!this.Visible) this.Close();
                    };
                }
                else
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, $"Login failed: {user}");
                    ShowError("Invalid username or password. Please try again.");
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, $"Login exception: {ex.Message}");
                ShowError("An error occurred. Please try again.");
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text    = "Sign In";
            }
        }

        private void ShowError(string msg)
        {
            lblError.Text    = "⚠  " + msg;
            lblError.Visible = true;
        }
    }
}
