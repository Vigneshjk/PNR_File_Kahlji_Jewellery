namespace _2CQR
{
    partial class Form2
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
                new System.ComponentModel.ComponentResourceManager(typeof(Form2));

            this.pnlHeader         = new System.Windows.Forms.Panel();
            this.picHeaderLogo     = new System.Windows.Forms.PictureBox();
            this.lblAppTitle       = new System.Windows.Forms.Label();
            this.lblAppSubtitle    = new System.Windows.Forms.Label();
            this.btnUserMenu       = new System.Windows.Forms.Button();
            this.ctxUser           = new System.Windows.Forms.ContextMenuStrip();
            this.mnuLogout         = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlHeaderSep      = new System.Windows.Forms.Panel();

            this.pnlFilters        = new System.Windows.Forms.Panel();
            this.grpFilter1        = new System.Windows.Forms.GroupBox();
            this.label2            = new System.Windows.Forms.Label();
            this.pnlCmbCategory    = new System.Windows.Forms.Panel();   // border wrapper
            this.cmbFilterCategory = new System.Windows.Forms.ComboBox();
            this.label1            = new System.Windows.Forms.Label();
            this.pnlCmbBarcode     = new System.Windows.Forms.Panel();   // border wrapper
            this.cmbFilter         = new System.Windows.Forms.ComboBox();
            this.btnGetDetails     = new System.Windows.Forms.Button();
            this.btnClearFilter    = new System.Windows.Forms.Button();

            this.grpFilter2        = new System.Windows.Forms.GroupBox();
            this.label4            = new System.Windows.Forms.Label();
            this.pnlCmbItemName    = new System.Windows.Forms.Panel();   // border wrapper
            this.cmbItemName       = new System.Windows.Forms.ComboBox();
            this.label8            = new System.Windows.Forms.Label();
            this.txtSearchHUID     = new System.Windows.Forms.TextBox();
            this.btnSelectAll      = new System.Windows.Forms.Button();
            this.btnUnselectAll    = new System.Windows.Forms.Button();

            this.pnlGrid           = new System.Windows.Forms.Panel();
            this.dgvOrnaments      = new System.Windows.Forms.DataGridView();

            this.pnlFooter         = new System.Windows.Forms.Panel();
            this.pnlFooterSep      = new System.Windows.Forms.Panel();
            this.progressBar1      = new System.Windows.Forms.ProgressBar();
            this.lblProgress       = new System.Windows.Forms.Label();
            this.lblRecordCount    = new System.Windows.Forms.Label();
            this.lblPrinterLabel   = new System.Windows.Forms.Label();
            this.cmbPrinter        = new System.Windows.Forms.ComboBox();
            this.btnPrint          = new System.Windows.Forms.Button();

            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picHeaderLogo)).BeginInit();
            this.ctxUser.SuspendLayout();
            this.pnlFilters.SuspendLayout();
            this.grpFilter1.SuspendLayout();
            this.pnlCmbBarcode.SuspendLayout();
            this.grpFilter2.SuspendLayout();
            this.pnlCmbItemName.SuspendLayout();
            this.pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrnaments)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();

            // ════════════════════════════════════════════════════════════════
            // FORM
            // ════════════════════════════════════════════════════════════════
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(1400, 900);
            this.Font                = new System.Drawing.Font("Segoe UI", 11F);
            this.MinimumSize         = new System.Drawing.Size(1100, 700);
            this.Name                = "Form2";
            this.Text                = "2CQR PRN Tag Printing  v1.0";
            this.StartPosition       = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.WindowState         = System.Windows.Forms.FormWindowState.Maximized;
            try { this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon"))); } catch { }
            this.Load += new System.EventHandler(this.Form2_Load);
            // IMPORTANT: WinForms docking processes controls in reverse Z-order.
            // Fill must be added FIRST so Top/Bottom panels dock correctly on top of it.
            this.Controls.Add(this.pnlGrid);    // Fill  — added first (lowest Z)
            this.Controls.Add(this.pnlFooter);  // Bottom
            this.Controls.Add(this.pnlFilters); // Top (second from top)
            this.Controls.Add(this.pnlHeader);  // Top (topmost) — added last (highest Z)

            // ════════════════════════════════════════════════════════════════
            // HEADER  (Dock Top, 76px)
            // ════════════════════════════════════════════════════════════════
            this.pnlHeader.Dock    = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Height  = 76;
            this.pnlHeader.Name    = "pnlHeader";
            this.pnlHeader.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.picHeaderLogo, this.lblAppTitle, this.lblAppSubtitle,
                this.btnUserMenu, this.pnlHeaderSep
            });

            // Logo in header
            this.picHeaderLogo.Location  = new System.Drawing.Point(14, 10);
            this.picHeaderLogo.Size      = new System.Drawing.Size(52, 52);
            this.picHeaderLogo.Name      = "picHeaderLogo";
            this.picHeaderLogo.SizeMode  = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picHeaderLogo.BackColor = System.Drawing.Color.Transparent;
            this.picHeaderLogo.Image     = AppHelper.LoadLogo();

            this.lblAppTitle.AutoSize  = true;
            this.lblAppTitle.Location  = new System.Drawing.Point(76, 10);
            this.lblAppTitle.Name      = "lblAppTitle";
            this.lblAppTitle.Text      = "2CQR  —  PRN Tag Printing";

            this.lblAppSubtitle.AutoSize  = true;
            this.lblAppSubtitle.Location  = new System.Drawing.Point(78, 44);
            this.lblAppSubtitle.Name      = "lblAppSubtitle";
            this.lblAppSubtitle.Text      = "Select ornaments, apply filters, and print labels directly to your tag printer.";

            // ── User menu button (top-right, shows dropdown on click) ──────────
            this.btnUserMenu.Name      = "btnUserMenu";
            this.btnUserMenu.Text      = "👤  admin  ▾";
            this.btnUserMenu.Size      = new System.Drawing.Size(180, 40);
            this.btnUserMenu.Anchor    = System.Windows.Forms.AnchorStyles.Top
                                       | System.Windows.Forms.AnchorStyles.Right;
            this.btnUserMenu.TabStop   = false;
            this.btnUserMenu.Click    += new System.EventHandler(this.btnUserMenu_Click);

            // ── Context menu ──────────────────────────────────────────────────
            this.mnuLogout.Name   = "mnuLogout";
            this.mnuLogout.Text   = "  Logout";
            this.mnuLogout.Image  = null;
            this.mnuLogout.Click += new System.EventHandler(this.mnuLogout_Click);

            this.ctxUser.Name  = "ctxUser";
            this.ctxUser.Items.Add(this.mnuLogout);

            this.pnlHeaderSep.Dock   = System.Windows.Forms.DockStyle.Bottom;
            this.pnlHeaderSep.Height = 3;
            this.pnlHeaderSep.Name   = "pnlHeaderSep";

            // ════════════════════════════════════════════════════════════════
            // FILTER PANEL  (Dock Top, 220px)
            // ════════════════════════════════════════════════════════════════
            this.pnlFilters.Dock    = System.Windows.Forms.DockStyle.Top;
            this.pnlFilters.Height  = 220;
            this.pnlFilters.Name    = "pnlFilters";
            this.pnlFilters.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.pnlFilters.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.grpFilter1, this.grpFilter2
            });

            // ── GroupBox 1 : Item Name / Barcode ─────────────────────────────
            this.grpFilter1.Anchor   = System.Windows.Forms.AnchorStyles.Top
                                     | System.Windows.Forms.AnchorStyles.Left
                                     | System.Windows.Forms.AnchorStyles.Bottom;
            this.grpFilter1.Location = new System.Drawing.Point(10, 8);
            this.grpFilter1.Size     = new System.Drawing.Size(660, 204);
            this.grpFilter1.Name     = "grpFilter1";
            this.grpFilter1.Text     = "Item & Selection";//Item & Selection
            this.grpFilter1.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.label4, this.pnlCmbItemName,
                this.label1, this.pnlCmbBarcode,
                this.btnGetDetails, this.btnClearFilter
            });

            // Item Name row (replaces Category row — row 1)
            this.label4.Location  = new System.Drawing.Point(12, 36);
            this.label4.Size      = new System.Drawing.Size(96, 28);
            this.label4.Text      = "Item Name :";
            this.label4.Name      = "label4";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // Item Name border panel
            this.pnlCmbItemName.Location    = new System.Drawing.Point(114, 32);
            this.pnlCmbItemName.Size        = new System.Drawing.Size(528, 32);
            this.pnlCmbItemName.Name        = "pnlCmbItemName";
            this.pnlCmbItemName.BackColor   = System.Drawing.Color.White;
            this.pnlCmbItemName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCmbItemName.Controls.Add(this.cmbItemName);

            this.cmbItemName.Location    = new System.Drawing.Point(1, 1);
            this.cmbItemName.Size        = new System.Drawing.Size(524, 28);
            this.cmbItemName.Name        = "cmbItemName";
            this.cmbItemName.FlatStyle   = System.Windows.Forms.FlatStyle.Flat;
            this.cmbItemName.TabIndex    = 0;

            // Barcode row (row 2)
            this.label1.Location  = new System.Drawing.Point(12, 84);
            this.label1.Size      = new System.Drawing.Size(96, 28);
            this.label1.Text      = "Barcode :";
            this.label1.Name      = "label1";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // Barcode border panel
            this.pnlCmbBarcode.Location    = new System.Drawing.Point(114, 80);
            this.pnlCmbBarcode.Size        = new System.Drawing.Size(528, 32);
            this.pnlCmbBarcode.Name        = "pnlCmbBarcode";
            this.pnlCmbBarcode.BackColor   = System.Drawing.Color.White;
            this.pnlCmbBarcode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCmbBarcode.Controls.Add(this.cmbFilter);

            this.cmbFilter.Location    = new System.Drawing.Point(1, 1);
            this.cmbFilter.Size        = new System.Drawing.Size(524, 28);
            this.cmbFilter.Name        = "cmbFilter";
            this.cmbFilter.FlatStyle   = System.Windows.Forms.FlatStyle.Flat;
            this.cmbFilter.TabIndex    = 1;

            // Buttons
            this.btnGetDetails.Location = new System.Drawing.Point(12, 148);
            this.btnGetDetails.Size     = new System.Drawing.Size(150, 40);
            this.btnGetDetails.Text     = "Get Details";
            this.btnGetDetails.Name     = "btnGetDetails";
            this.btnGetDetails.TabIndex = 2;
            this.btnGetDetails.Click   += new System.EventHandler(this.btnGetDetails_Click);

            this.btnClearFilter.Location = new System.Drawing.Point(492, 148);
            this.btnClearFilter.Size     = new System.Drawing.Size(150, 40);
            this.btnClearFilter.Text     = "Clear Filter";
            this.btnClearFilter.Name     = "btnClearFilter";
            this.btnClearFilter.TabIndex = 3;
            this.btnClearFilter.Click   += new System.EventHandler(this.btnClearFilter_Click);

            // ── GroupBox 2 : Search / Select ──────────────────────────────────
            this.grpFilter2.Anchor   = System.Windows.Forms.AnchorStyles.Top
                                     | System.Windows.Forms.AnchorStyles.Left
                                     | System.Windows.Forms.AnchorStyles.Right
                                     | System.Windows.Forms.AnchorStyles.Bottom;
            this.grpFilter2.Location = new System.Drawing.Point(682, 8);
            this.grpFilter2.Size     = new System.Drawing.Size(700, 204);
            this.grpFilter2.Name     = "grpFilter2";
            this.grpFilter2.Text     = "Search & Filter";
            this.grpFilter2.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.label8, this.txtSearchHUID,
                this.btnSelectAll, this.btnUnselectAll
            });

            // Search row (moved up to row 1 position since Item Name is gone)
            this.label8.Location  = new System.Drawing.Point(12, 36);
            this.label8.Size      = new System.Drawing.Size(106, 28);
            this.label8.Text      = "Search :";
            this.label8.Name      = "label8";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.txtSearchHUID.Location    = new System.Drawing.Point(124, 34);
            this.txtSearchHUID.Size        = new System.Drawing.Size(558, 30);
            this.txtSearchHUID.Name        = "txtSearchHUID";
            this.txtSearchHUID.TabIndex    = 4;
            this.txtSearchHUID.TextChanged += new System.EventHandler(this.txtSearchHUID_TextChanged);

            // Select All BUTTON
            this.btnSelectAll.Location = new System.Drawing.Point(12, 148);
            this.btnSelectAll.Size     = new System.Drawing.Size(150, 40);
            this.btnSelectAll.Text     = "Select All";
            this.btnSelectAll.Name     = "btnSelectAll";
            this.btnSelectAll.TabIndex = 5;
            this.btnSelectAll.Click   += new System.EventHandler(this.btnSelectAll_Click);

            // Unselect All button
            this.btnUnselectAll.Location = new System.Drawing.Point(540, 148);
            this.btnUnselectAll.Size     = new System.Drawing.Size(150, 40);
            this.btnUnselectAll.Text     = "Unselect All";
            this.btnUnselectAll.Name     = "btnUnselectAll";
            this.btnUnselectAll.TabIndex = 6;
            this.btnUnselectAll.Click   += new System.EventHandler(this.btnUnselectAll_Click);

            // Hidden Category controls (kept for code compatibility, not shown)
            this.label2.Visible            = false;
            this.pnlCmbCategory.Visible    = false;
            this.cmbFilterCategory.Visible = false;

            // Initialize hidden category controls (not displayed, kept for filter logic)
            this.label2.Location  = new System.Drawing.Point(0, 0);
            this.label2.Size      = new System.Drawing.Size(96, 28);
            this.label2.Text      = "Category :";
            this.label2.Name      = "label2";

            this.pnlCmbCategory.Location    = new System.Drawing.Point(0, 0);
            this.pnlCmbCategory.Size        = new System.Drawing.Size(200, 32);
            this.pnlCmbCategory.Name        = "pnlCmbCategory";
            this.pnlCmbCategory.BackColor   = System.Drawing.Color.White;
            this.pnlCmbCategory.Controls.Add(this.cmbFilterCategory);

            this.cmbFilterCategory.Location     = new System.Drawing.Point(1, 1);
            this.cmbFilterCategory.Size         = new System.Drawing.Size(196, 28);
            this.cmbFilterCategory.Name         = "cmbFilterCategory";
            this.cmbFilterCategory.DropDownStyle= System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterCategory.FlatStyle    = System.Windows.Forms.FlatStyle.Flat;
            this.cmbFilterCategory.TabIndex     = 99;

            this.Controls.Add(this.pnlCmbCategory);
            this.Controls.Add(this.label2);

            // ════════════════════════════════════════════════════════════════
            // GRID PANEL  (Dock Fill)
            // ════════════════════════════════════════════════════════════════
            this.pnlGrid.Dock    = System.Windows.Forms.DockStyle.Fill;
            this.pnlGrid.Name    = "pnlGrid";
            this.pnlGrid.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            this.pnlGrid.Controls.Add(this.dgvOrnaments);

            this.dgvOrnaments.Dock                        = System.Windows.Forms.DockStyle.Fill;
            this.dgvOrnaments.AllowUserToAddRows          = false;
            this.dgvOrnaments.AllowUserToDeleteRows       = false;
            this.dgvOrnaments.AutoSizeColumnsMode         = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.None;
            this.dgvOrnaments.BorderStyle                 = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvOrnaments.ColumnHeadersHeight         = 38;
            this.dgvOrnaments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvOrnaments.EditMode                    = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgvOrnaments.MultiSelect                 = false;
            this.dgvOrnaments.Name                        = "dgvOrnaments";
            this.dgvOrnaments.RowHeadersVisible           = false;
            this.dgvOrnaments.RowTemplate.Height          = 30;
            this.dgvOrnaments.SelectionMode               = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrnaments.CellValueChanged           += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOrnaments_CellValueChanged);
            this.dgvOrnaments.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgvOrnaments_CurrentCellDirtyStateChanged);

            // ════════════════════════════════════════════════════════════════
            // FOOTER PANEL  (Dock Bottom, 86px)
            // ════════════════════════════════════════════════════════════════
            this.pnlFooter.Dock    = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Height  = 86;
            this.pnlFooter.Name    = "pnlFooter";
            this.pnlFooter.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.pnlFooterSep,
                this.progressBar1, this.lblProgress, this.lblRecordCount,
                this.lblPrinterLabel, this.cmbPrinter, this.btnPrint
            });

            this.pnlFooterSep.Dock   = System.Windows.Forms.DockStyle.Top;
            this.pnlFooterSep.Height = 3;
            this.pnlFooterSep.Name   = "pnlFooterSep";

            this.progressBar1.Location = new System.Drawing.Point(12, 14);
            this.progressBar1.Size     = new System.Drawing.Size(360, 18);
            this.progressBar1.Name     = "progressBar1";
            this.progressBar1.Visible  = false;
            this.progressBar1.Style    = System.Windows.Forms.ProgressBarStyle.Continuous;

            this.lblProgress.Location  = new System.Drawing.Point(12, 36);
            this.lblProgress.Size      = new System.Drawing.Size(500, 22);
            this.lblProgress.Name      = "lblProgress";
            this.lblProgress.Text      = "Ready";
            this.lblProgress.AutoSize  = false;

            this.lblRecordCount.Location = new System.Drawing.Point(12, 58);
            this.lblRecordCount.Size     = new System.Drawing.Size(340, 22);
            this.lblRecordCount.Name     = "lblRecordCount";
            this.lblRecordCount.Text     = "";
            this.lblRecordCount.AutoSize = false;

            this.lblPrinterLabel.AutoSize  = true;
            this.lblPrinterLabel.Name      = "lblPrinterLabel";
            this.lblPrinterLabel.Text      = "Printer :";
            this.lblPrinterLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.cmbPrinter.Name          = "cmbPrinter";
            this.cmbPrinter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPrinter.FlatStyle     = System.Windows.Forms.FlatStyle.Flat;
            this.cmbPrinter.Size          = new System.Drawing.Size(380, 30);
            this.cmbPrinter.TabIndex      = 8;

            this.btnPrint.Text     = "Print";
            this.btnPrint.Name     = "btnPrint";
            this.btnPrint.TabIndex = 9;
            this.btnPrint.Size     = new System.Drawing.Size(130, 46);
            this.btnPrint.Click   += new System.EventHandler(this.btnPrint_Click);

            this.pnlHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picHeaderLogo)).EndInit();
            this.ctxUser.ResumeLayout(false);
            this.pnlCmbBarcode.ResumeLayout(false);
            this.grpFilter1.ResumeLayout(false);
            this.pnlCmbItemName.ResumeLayout(false);
            this.grpFilter2.ResumeLayout(false);
            this.pnlFilters.ResumeLayout(false);
            this.pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrnaments)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel              pnlHeader;
        private System.Windows.Forms.PictureBox         picHeaderLogo;
        private System.Windows.Forms.Label              lblAppTitle;
        private System.Windows.Forms.Label              lblAppSubtitle;
        private System.Windows.Forms.Button             btnUserMenu;
        private System.Windows.Forms.ContextMenuStrip   ctxUser;
        private System.Windows.Forms.ToolStripMenuItem  mnuLogout;
        private System.Windows.Forms.Panel              pnlHeaderSep;

        private System.Windows.Forms.Panel        pnlFilters;
        private System.Windows.Forms.GroupBox     grpFilter1;
        private System.Windows.Forms.Label        label2;
        private System.Windows.Forms.Panel        pnlCmbCategory;
        private System.Windows.Forms.ComboBox     cmbFilterCategory;
        private System.Windows.Forms.Label        label1;
        private System.Windows.Forms.Panel        pnlCmbBarcode;
        private System.Windows.Forms.ComboBox     cmbFilter;
        private System.Windows.Forms.Button       btnGetDetails;
        private System.Windows.Forms.Button       btnClearFilter;

        private System.Windows.Forms.GroupBox     grpFilter2;
        private System.Windows.Forms.Label        label4;
        private System.Windows.Forms.Panel        pnlCmbItemName;
        private System.Windows.Forms.ComboBox     cmbItemName;
        private System.Windows.Forms.Label        label8;
        private System.Windows.Forms.TextBox      txtSearchHUID;
        private System.Windows.Forms.Button       btnSelectAll;
        private System.Windows.Forms.Button       btnUnselectAll;

        private System.Windows.Forms.Panel        pnlGrid;
        private System.Windows.Forms.DataGridView dgvOrnaments;

        private System.Windows.Forms.Panel        pnlFooter;
        private System.Windows.Forms.Panel        pnlFooterSep;
        private System.Windows.Forms.ProgressBar  progressBar1;
        private System.Windows.Forms.Label        lblProgress;
        private System.Windows.Forms.Label        lblRecordCount;
        private System.Windows.Forms.Label        lblPrinterLabel;
        private System.Windows.Forms.ComboBox     cmbPrinter;
        private System.Windows.Forms.Button       btnPrint;
    }
}
