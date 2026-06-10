namespace _2CQR
{
    partial class FrmLogin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources =
                new System.ComponentModel.ComponentResourceManager(typeof(FrmLogin));

            this.pnlLeft      = new System.Windows.Forms.Panel();
            this.picLogo      = new System.Windows.Forms.PictureBox();
            this.lblBrand     = new System.Windows.Forms.Label();
            this.lblBrandSub  = new System.Windows.Forms.Label();
            this.lblCopyright = new System.Windows.Forms.Label();

            this.pnlRight     = new System.Windows.Forms.Panel();
            this.tabLogin     = new System.Windows.Forms.TabControl();
            this.tabPageLogin = new System.Windows.Forms.TabPage();

            this.lblWelcome   = new System.Windows.Forms.Label();
            this.lblSignIn    = new System.Windows.Forms.Label();
            this.pnlSep       = new System.Windows.Forms.Panel();

            this.lblUser      = new System.Windows.Forms.Label();
            this.txtUsername  = new System.Windows.Forms.TextBox();

            this.lblPass      = new System.Windows.Forms.Label();
            this.pnlPassRow   = new System.Windows.Forms.Panel();
            this.txtPassword  = new System.Windows.Forms.TextBox();
            this.btnShowPass  = new System.Windows.Forms.Button();

            this.lblError     = new System.Windows.Forms.Label();
            this.btnLogin     = new System.Windows.Forms.Button();
            this.lblVersion   = new System.Windows.Forms.Label();

            this.pnlLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlRight.SuspendLayout();
            this.tabLogin.SuspendLayout();
            this.tabPageLogin.SuspendLayout();
            this.pnlPassRow.SuspendLayout();
            this.SuspendLayout();

            // ════════════════════════════════════════════════════════════════
            // FORM
            // ════════════════════════════════════════════════════════════════
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(860, 540);
            this.FormBorderStyle     = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox         = false;
            this.StartPosition       = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name                = "FrmLogin";
            this.Text                = "2CQR PRN Tag Printing  —  Login";
            this.Font                = new System.Drawing.Font("Segoe UI", 11F);
            try { this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon"))); } catch { }
            this.Controls.AddRange(new System.Windows.Forms.Control[] { this.pnlLeft, this.pnlRight });

            // ════════════════════════════════════════════════════════════════
            // LEFT PANEL  (gold, 300px wide, full height)
            // ════════════════════════════════════════════════════════════════
            this.pnlLeft.Location = new System.Drawing.Point(0, 0);
            this.pnlLeft.Size     = new System.Drawing.Size(300, 540);
            this.pnlLeft.Name     = "pnlLeft";
            this.pnlLeft.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.picLogo, this.lblBrand, this.lblBrandSub, this.lblCopyright
            });

            // Logo  (centred, 80×80)
            this.picLogo.Location  = new System.Drawing.Point(110, 80);
            this.picLogo.Size      = new System.Drawing.Size(80, 80);
            this.picLogo.Name      = "picLogo";
            this.picLogo.SizeMode  = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Image     = AppHelper.LoadLogo();

            // Brand name
            this.lblBrand.Location  = new System.Drawing.Point(20, 178);
            this.lblBrand.Size      = new System.Drawing.Size(260, 60);
            this.lblBrand.Name      = "lblBrand";
            this.lblBrand.Text      = "2CQR";
            this.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // Sub-title
            this.lblBrandSub.Location  = new System.Drawing.Point(20, 242);
            this.lblBrandSub.Size      = new System.Drawing.Size(260, 50);
            this.lblBrandSub.Name      = "lblBrandSub";
            this.lblBrandSub.Text      = "PRN Tag Printing System";
            this.lblBrandSub.TextAlign = System.Drawing.ContentAlignment.TopCenter;

            // Copyright
            this.lblCopyright.Location  = new System.Drawing.Point(20, 500);
            this.lblCopyright.Size      = new System.Drawing.Size(260, 22);
            this.lblCopyright.Name      = "lblCopyright";
            this.lblCopyright.Text      = "© 2CQR Technologies";
            this.lblCopyright.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // ════════════════════════════════════════════════════════════════
            // RIGHT PANEL  (white, fills remaining width)
            // ════════════════════════════════════════════════════════════════
            this.pnlRight.Location = new System.Drawing.Point(300, 0);
            this.pnlRight.Size     = new System.Drawing.Size(560, 540);
            this.pnlRight.Name     = "pnlRight";
            this.pnlRight.Controls.Add(this.tabLogin);

            // ── TabControl ────────────────────────────────────────────────────
            this.tabLogin.Location  = new System.Drawing.Point(0, 0);
            this.tabLogin.Size      = new System.Drawing.Size(560, 540);
            this.tabLogin.Name      = "tabLogin";
            this.tabLogin.TabIndex  = 0;
            this.tabLogin.TabStop   = false;   // don't intercept Tab key — let fields handle it
            this.tabLogin.Controls.Add(this.tabPageLogin);

            // ── Tab Page : Login ──────────────────────────────────────────────
            this.tabPageLogin.Name    = "tabPageLogin";
            this.tabPageLogin.Text    = "  Login  ";
            this.tabPageLogin.Padding = new System.Windows.Forms.Padding(0);
            this.tabPageLogin.UseVisualStyleBackColor = true;
            this.tabPageLogin.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblWelcome, this.lblSignIn, this.pnlSep,
                this.lblUser, this.txtUsername,
                this.lblPass, this.pnlPassRow,
                this.lblError, this.btnLogin, this.lblVersion
            });

            // Welcome heading — not focusable
            this.lblWelcome.Location  = new System.Drawing.Point(50, 40);
            this.lblWelcome.Size      = new System.Drawing.Size(440, 44);
            this.lblWelcome.Name      = "lblWelcome";
            this.lblWelcome.Text      = "Welcome Back";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblWelcome.TabStop   = false;

            // Sub-heading — not focusable
            this.lblSignIn.Location  = new System.Drawing.Point(50, 86);
            this.lblSignIn.Size      = new System.Drawing.Size(440, 24);
            this.lblSignIn.Name      = "lblSignIn";
            this.lblSignIn.Text      = "Sign in to continue to PRN Tag Printing";
            this.lblSignIn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSignIn.TabStop   = false;

            // Gold separator line
            this.pnlSep.Location = new System.Drawing.Point(50, 118);
            this.pnlSep.Size     = new System.Drawing.Size(440, 3);
            this.pnlSep.Name     = "pnlSep";

            // ── Username  (Tab order: 1st) ────────────────────────────────────
            this.lblUser.Location  = new System.Drawing.Point(50, 134);
            this.lblUser.Size      = new System.Drawing.Size(440, 24);
            this.lblUser.Name      = "lblUser";
            this.lblUser.Text      = "Username";
            this.lblUser.TabStop   = false;

            this.txtUsername.Location  = new System.Drawing.Point(50, 162);
            this.txtUsername.Size      = new System.Drawing.Size(440, 34);
            this.txtUsername.Name      = "txtUsername";
            this.txtUsername.TabIndex  = 0;
            this.txtUsername.TabStop   = true;
            this.txtUsername.KeyDown  += new System.Windows.Forms.KeyEventHandler(this.txtUsername_KeyDown);

            // ── Password  (Tab order: 2nd) ────────────────────────────────────
            this.lblPass.Location  = new System.Drawing.Point(50, 212);
            this.lblPass.Size      = new System.Drawing.Size(440, 24);
            this.lblPass.Name      = "lblPass";
            this.lblPass.Text      = "Password";
            this.lblPass.TabStop   = false;

            // Password container panel (acts as bordered textbox)
            this.pnlPassRow.Location    = new System.Drawing.Point(50, 240);
            this.pnlPassRow.Size        = new System.Drawing.Size(440, 34);
            this.pnlPassRow.Name        = "pnlPassRow";
            this.pnlPassRow.BackColor   = System.Drawing.Color.White;
            this.pnlPassRow.TabStop     = false;
            this.pnlPassRow.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.txtPassword, this.btnShowPass
            });

            this.txtPassword.Location              = new System.Drawing.Point(4, 4);
            this.txtPassword.Size                  = new System.Drawing.Size(398, 26);
            this.txtPassword.Name                  = "txtPassword";
            this.txtPassword.BorderStyle           = System.Windows.Forms.BorderStyle.None;
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.TabIndex              = 1;
            this.txtPassword.TabStop               = true;
            this.txtPassword.KeyDown              += new System.Windows.Forms.KeyEventHandler(this.txtPassword_KeyDown);

            this.btnShowPass.Location                  = new System.Drawing.Point(406, 3);
            this.btnShowPass.Size                      = new System.Drawing.Size(30, 28);
            this.btnShowPass.Name                      = "btnShowPass";
            this.btnShowPass.Text                      = "👁";
            this.btnShowPass.TabStop                   = false;   // skip in tab order
            this.btnShowPass.FlatStyle                 = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowPass.FlatAppearance.BorderSize = 0;
            this.btnShowPass.BackColor                 = System.Drawing.Color.White;
            this.btnShowPass.Cursor                    = System.Windows.Forms.Cursors.Hand;
            this.btnShowPass.Click                    += new System.EventHandler(this.btnShowPass_Click);

            // ── Error label — not focusable ───────────────────────────────────
            this.lblError.Location  = new System.Drawing.Point(50, 284);
            this.lblError.Size      = new System.Drawing.Size(440, 22);
            this.lblError.Name      = "lblError";
            this.lblError.Text      = "";
            this.lblError.Visible   = false;
            this.lblError.TabStop   = false;

            // ── Login button  (Tab order: 3rd) ────────────────────────────────
            this.btnLogin.Location  = new System.Drawing.Point(50, 316);
            this.btnLogin.Size      = new System.Drawing.Size(440, 48);
            this.btnLogin.Name      = "btnLogin";
            this.btnLogin.Text      = "Sign In";
            this.btnLogin.TabIndex  = 2;
            this.btnLogin.TabStop   = true;
            this.btnLogin.Click    += new System.EventHandler(this.btnLogin_Click);
            this.btnLogin.MouseEnter += new System.EventHandler(this.btnLogin_MouseEnter);
            this.btnLogin.MouseLeave += new System.EventHandler(this.btnLogin_MouseLeave);

            // ── Version — not focusable ───────────────────────────────────────
            this.lblVersion.Location  = new System.Drawing.Point(50, 460);
            this.lblVersion.Size      = new System.Drawing.Size(440, 22);
            this.lblVersion.Name      = "lblVersion";
            this.lblVersion.Text      = "v1.0  —  2CQR Technologies";
            this.lblVersion.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblVersion.TabStop   = false;

            // ── Resume ────────────────────────────────────────────────────────
            this.pnlLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.tabPageLogin.ResumeLayout(false);
            this.tabLogin.ResumeLayout(false);
            this.pnlRight.ResumeLayout(false);
            this.pnlPassRow.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel       pnlLeft;
        private System.Windows.Forms.PictureBox  picLogo;
        private System.Windows.Forms.Label       lblBrand;
        private System.Windows.Forms.Label       lblBrandSub;
        private System.Windows.Forms.Label       lblCopyright;

        private System.Windows.Forms.Panel       pnlRight;
        private System.Windows.Forms.TabControl  tabLogin;
        private System.Windows.Forms.TabPage     tabPageLogin;

        private System.Windows.Forms.Label       lblWelcome;
        private System.Windows.Forms.Label       lblSignIn;
        private System.Windows.Forms.Panel       pnlSep;
        private System.Windows.Forms.Label       lblUser;
        private System.Windows.Forms.TextBox     txtUsername;
        private System.Windows.Forms.Label       lblPass;
        private System.Windows.Forms.Panel       pnlPassRow;
        private System.Windows.Forms.TextBox     txtPassword;
        private System.Windows.Forms.Button      btnShowPass;
        private System.Windows.Forms.Label       lblError;
        private System.Windows.Forms.Button      btnLogin;
        private System.Windows.Forms.Label       lblVersion;
    }
}
