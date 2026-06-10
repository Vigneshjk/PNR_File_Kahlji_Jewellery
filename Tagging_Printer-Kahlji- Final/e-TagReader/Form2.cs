using _2CQR;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2CQR
{
    public partial class Form2 : Form
    {
        private readonly AmbikaAPI _api = new AmbikaAPI();
        private List<AmbikaAPI.OrnamentItem> _allOrnaments = new List<AmbikaAPI.OrnamentItem>();
        private HashSet<string> _selectedHUIDs = new HashSet<string>();
        private bool _allSelected = false;

        /// <summary>Set by FrmLogin before showing this form.</summary>
        public string LoggedInUser { get; set; } = "";

        private string _progressData;
        public string progressData
        {
            get => _progressData;
            set { _progressData = value; lblProgress.Text = value; }
        }

        public Form2()
        {
            InitializeComponent();
            ApplyTheme();

            try
            {
                this.cmbPrinter.Items.Clear();
                foreach (string p in PrinterSettings.InstalledPrinters)
                    this.cmbPrinter.Items.Add(p);
                if (cmbPrinter.Items.Count > 0) cmbPrinter.SelectedIndex = 0;

                DC.ErrorLogFile(DC.ERRFILELOC, $"Loaded {cmbPrinter.Items.Count} printers.");
                dgvOrnaments.ClearSelection();

                cmbFilterCategory.SelectedIndexChanged += (s, e) => ApplyFilters();
                cmbFilter.SelectedIndexChanged         += (s, e) => ApplyFilters();
                cmbItemName.SelectedIndexChanged       += (s, e) => ApplyFilters();
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, $"Error initializing Form2: {ex.Message}");
                MessageBox.Show("Initialization failed. See logs for details.");
            }
        }

        // ════════════════════════════════════════════════════════════════════
        // THEME  — light / white / gold
        // ════════════════════════════════════════════════════════════════════
        private void ApplyTheme()
        {
            this.BackColor = UITheme.FormBack;
            this.ForeColor = UITheme.TextDark;

            // Header
            pnlHeader.BackColor    = UITheme.HeaderBack;
            pnlHeaderSep.BackColor = UITheme.AccentGold;
            lblAppTitle.ForeColor  = UITheme.AccentGold;
            lblAppTitle.Font       = new Font("Segoe UI", 18f, FontStyle.Bold);
            lblAppSubtitle.ForeColor = UITheme.TextMid;
            lblAppSubtitle.Font    = UITheme.FontSubtitle;

            // User menu button — gold outline, white background, anchored top-right
            btnUserMenu.BackColor                  = Color.White;
            btnUserMenu.ForeColor                  = UITheme.AccentGold;
            btnUserMenu.FlatStyle                  = FlatStyle.Flat;
            btnUserMenu.FlatAppearance.BorderColor = UITheme.AccentGoldLight;
            btnUserMenu.FlatAppearance.BorderSize  = 1;
            btnUserMenu.Font                       = UITheme.FontLabelBold;
            btnUserMenu.Cursor                     = Cursors.Hand;

            // Context menu styling
            ctxUser.Font        = UITheme.FontLabel;
            ctxUser.BackColor   = Color.White;
            ctxUser.ForeColor   = UITheme.TextDark;
            mnuLogout.ForeColor = UITheme.ErrorRed;
            mnuLogout.Font      = UITheme.FontLabelBold;

            // Position user button on header resize
            pnlHeader.Resize += (s, e) => PositionHeaderUserControls();
            PositionHeaderUserControls();

            // Filter area
            pnlFilters.BackColor = UITheme.FormBack;
            StyleGroupBox(grpFilter1);
            StyleGroupBox(grpFilter2);

            foreach (Label lbl in new[] { label1, label2, label4, label8 })
            {
                lbl.ForeColor = UITheme.TextMid;
                lbl.Font      = UITheme.FontLabelBold;
            }

            // ComboBoxes — borders come from wrapper panels; style the combobox itself
            foreach (ComboBox cmb in new[] { cmbFilterCategory, cmbFilter, cmbItemName, cmbPrinter })
                StyleComboBox(cmb);

            // Style the border wrapper panels
            foreach (var pnl in new[] { pnlCmbCategory, pnlCmbBarcode, pnlCmbItemName })
            {
                pnl.BackColor   = Color.White;
                pnl.BorderStyle = BorderStyle.FixedSingle;
            }

            // Search textbox
            txtSearchHUID.BackColor   = Color.White;
            txtSearchHUID.ForeColor   = UITheme.TextDark;
            txtSearchHUID.BorderStyle = BorderStyle.FixedSingle;
            txtSearchHUID.Font        = UITheme.FontInput;

            // Select All / Unselect All as buttons
            StyleToggleButton(btnSelectAll,   false);
            StyleSecondaryButton(btnUnselectAll);
            StyleSecondaryButton(btnGetDetails);
            StyleSecondaryButton(btnClearFilter);

            // Grid
            pnlGrid.BackColor = UITheme.FormBack;
            StyleDataGrid(dgvOrnaments);

            // Footer
            pnlFooter.BackColor      = UITheme.FooterBack;
            pnlFooterSep.BackColor   = UITheme.AccentGold;
            lblProgress.ForeColor    = UITheme.AccentGold;
            lblProgress.Font         = UITheme.FontSmall;
            lblRecordCount.ForeColor = UITheme.TextMid;
            lblRecordCount.Font      = UITheme.FontSmall;
            lblPrinterLabel.ForeColor = UITheme.TextMid;
            lblPrinterLabel.Font     = UITheme.FontLabelBold;
            progressBar1.ForeColor   = UITheme.AccentGold;

            StylePrintButton(btnPrint);

            pnlFooter.Resize += (s, e) => PositionFooterControls();
            PositionFooterControls();
        }

        private void PositionFooterControls()
        {
            int right = pnlFooter.ClientSize.Width - 14;
            int midY  = (pnlFooter.ClientSize.Height + 3 - 46) / 2;

            btnPrint.Location        = new Point(right - 130, midY);
            cmbPrinter.Location      = new Point(right - 130 - 380 - 8, midY + 8);
            lblPrinterLabel.Location = new Point(right - 130 - 380 - 8 - 70 - 4, midY + 12);
        }

        private void PositionHeaderUserControls()
        {
            int right = pnlHeader.ClientSize.Width - 14;
            int midY  = (pnlHeader.ClientSize.Height - 3 - 40) / 2;
            btnUserMenu.Location = new Point(right - 180, midY);
        }

        private static void StyleGroupBox(GroupBox g)
        {
            g.BackColor = UITheme.GroupBack;
            g.ForeColor = UITheme.AccentGold;
            g.Font      = UITheme.FontGroupTitle;
        }

        private static void StyleComboBox(ComboBox c)
        {
            c.BackColor = Color.White;
            c.ForeColor = UITheme.TextDark;
            c.FlatStyle = FlatStyle.Flat;
            c.Font      = UITheme.FontInput;
        }

        private static void StyleSecondaryButton(Button b)
        {
            b.BackColor                  = Color.White;
            b.ForeColor                  = UITheme.AccentGold;
            b.FlatStyle                  = FlatStyle.Flat;
            b.FlatAppearance.BorderColor = UITheme.AccentGoldLight;
            b.FlatAppearance.BorderSize  = 1;
            b.Font                       = UITheme.FontButton;
            b.Cursor                     = Cursors.Hand;
        }

        // Toggle button: selected = gold fill, unselected = white outline
        private static void StyleToggleButton(Button b, bool selected)
        {
            if (selected)
            {
                b.BackColor                  = UITheme.AccentGold;
                b.ForeColor                  = Color.White;
                b.FlatAppearance.BorderColor = UITheme.AccentGold;
            }
            else
            {
                b.BackColor                  = Color.White;
                b.ForeColor                  = UITheme.AccentGold;
                b.FlatAppearance.BorderColor = UITheme.AccentGoldLight;
            }
            b.FlatStyle                 = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 1;
            b.Font                      = UITheme.FontButton;
            b.Cursor                    = Cursors.Hand;
        }

        private static void StylePrintButton(Button b)
        {
            b.BackColor                  = UITheme.BtnPrimary;
            b.ForeColor                  = Color.White;
            b.FlatStyle                  = FlatStyle.Flat;
            b.FlatAppearance.BorderSize  = 0;
            b.Font                       = UITheme.FontButton;
            b.Cursor                     = Cursors.Hand;
        }

        private static void StyleDataGrid(DataGridView g)
        {
            g.BackgroundColor                              = Color.White;
            g.GridColor                                    = UITheme.GridBorder;
            g.DefaultCellStyle.BackColor                   = UITheme.GridRowBack;
            g.DefaultCellStyle.ForeColor                   = UITheme.TextDark;
            g.DefaultCellStyle.Font                        = UITheme.FontGrid;
            g.DefaultCellStyle.SelectionBackColor          = UITheme.GridSelBack;
            g.DefaultCellStyle.SelectionForeColor          = UITheme.GridSelFore;
            g.AlternatingRowsDefaultCellStyle.BackColor    = UITheme.GridAltRowBack;
            g.AlternatingRowsDefaultCellStyle.ForeColor    = UITheme.TextDark;
            g.ColumnHeadersDefaultCellStyle.BackColor      = UITheme.GridHeaderBack;
            g.ColumnHeadersDefaultCellStyle.ForeColor      = UITheme.GridHeaderFore;
            g.ColumnHeadersDefaultCellStyle.Font           = UITheme.FontGridHeader;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = UITheme.GridHeaderBack;
            g.ColumnHeadersDefaultCellStyle.Alignment      = DataGridViewContentAlignment.MiddleCenter;
            g.EnableHeadersVisualStyles                    = false;
            // Do NOT override ColumnHeadersHeight or HeightSizeMode here — set in Designer
            g.RowTemplate.Height                           = 30;
            g.CellBorderStyle                              = DataGridViewCellBorderStyle.SingleHorizontal;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // Show logged-in user in the header dropdown button
            string display = string.IsNullOrEmpty(LoggedInUser) ? "User" : LoggedInUser;
            btnUserMenu.Text = "👤  " + display + "  ▾";

            LoadOrnaments();
        }

        // ════════════════════════════════════════════════════════════════════
        // LOAD ORNAMENTS
        // ════════════════════════════════════════════════════════════════════
        private async void LoadOrnaments()
        {
            try
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "Fetching ornaments from API...");
                progressBar1.Value   = 0;
                progressBar1.Visible = true;
                lblProgress.Text     = "Starting download...";

                await Task.Run(() =>
                {
                    var ornaments = _api.AuthenticateUser((progressText, currentPage, totalPages) =>
                    {
                        this.Invoke((MethodInvoker)(() =>
                        {
                            progressData = progressText;
                            if (totalPages > 0)
                            {
                                progressBar1.Maximum = totalPages;
                                progressBar1.Value   = Math.Min(currentPage, totalPages);
                            }
                        }));
                    }) as List<AmbikaAPI.OrnamentItem>;

                    this.Invoke((MethodInvoker)(() =>
                    {
                        progressBar1.Visible = false;
                        if (ornaments != null && ornaments.Count > 0)
                        {
                            _allOrnaments = ornaments;
                            LoadDropdowns(_allOrnaments);
                            LoadGrid(_allOrnaments);
                            lblRecordCount.Text = $"Total records: {_allOrnaments.Count}";
                            MessageBox.Show($"Loaded {_allOrnaments.Count} ornaments successfully!");
                        }
                        else
                        {
                            MessageBox.Show("No ornament data found.");
                        }
                    }));
                });
            }
            catch (Exception ex)
            {
                progressBar1.Visible = false;
                DC.ErrorLogFile(DC.ERRFILELOC, $"Error loading ornaments: {ex.Message}");
                MessageBox.Show("Error loading ornaments. Check logs for details.");
            }
        }

        // ════════════════════════════════════════════════════════════════════
        // DROPDOWNS
        // ════════════════════════════════════════════════════════════════════
        private void LoadDropdowns(List<AmbikaAPI.OrnamentItem> ornaments)
        {
            try
            {
                var barcodes = ornaments
                    .Where(o => !string.IsNullOrWhiteSpace(o.Barcode))
                    .Select(o => o.Barcode).Distinct().OrderBy(x => x).ToList();

                var itemNames = ornaments
                    .Where(o => !string.IsNullOrWhiteSpace(o.StockItemName))
                    .Select(o => o.StockItemName).Distinct().OrderBy(x => x).ToList();

                var categories = new List<string> { "", "Gold", "Silver", "Diamond", "Polki", "Silver-MRP" };

                cmbFilterCategory.DataSource = categories;
                cmbFilter.DataSource         = barcodes;
                cmbItemName.DataSource       = itemNames;

                cmbFilterCategory.SelectedIndex = -1;
                cmbFilter.SelectedIndex         = -1;
                cmbItemName.SelectedIndex       = -1;
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, $"Error loading dropdowns: {ex.Message}");
            }
        }

        // ════════════════════════════════════════════════════════════════════
        // FILTERS
        // ════════════════════════════════════════════════════════════════════
        private void ApplyFilters()
        {
            try
            {
                SaveSelectedHUIDs();
                string cat      = cmbFilterCategory.SelectedItem?.ToString();
                string barcode  = cmbFilter.SelectedItem?.ToString();
                string itemName = cmbItemName.SelectedItem?.ToString();

                var filtered = _allOrnaments.Where(o =>
                    (string.IsNullOrEmpty(cat) ||
                        (cat == "Gold"       && (o.StockItemCode?.StartsWith("G-", StringComparison.OrdinalIgnoreCase) ?? false)) ||
                        (cat == "Silver"     && (o.StockItemCode?.StartsWith("S-", StringComparison.OrdinalIgnoreCase) ?? false)) ||
                        (cat == "Diamond"    && (o.StockItemCode?.StartsWith("D-", StringComparison.OrdinalIgnoreCase) ?? false)) ||
                        (cat == "Polki"      && (o.StockItemCode?.StartsWith("P-", StringComparison.OrdinalIgnoreCase) ?? false)) ||
                        (cat == "Silver-MRP" && (o.StockItemCode?.StartsWith("M-", StringComparison.OrdinalIgnoreCase) ?? false))
                    ) &&
                    (string.IsNullOrEmpty(barcode)  || o.Barcode       == barcode) &&
                    (string.IsNullOrEmpty(itemName) || o.StockItemName == itemName)
                ).ToList();

                LoadGrid(filtered);
                lblProgress.Text = $"Filtered: {filtered.Count} items.";
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, $"ApplyFilters error: {ex.Message}");
                MessageBox.Show("Error applying filters.");
            }
        }

        // ════════════════════════════════════════════════════════════════════
        // LOAD GRID  — proper column header names, fixed visibility
        // ════════════════════════════════════════════════════════════════════
        private void LoadGrid(IEnumerable<AmbikaAPI.OrnamentItem> ornaments)
        {
            try
            {
                SaveSelectedHUIDs();

                DataTable table = new DataTable();
                table.Columns.Add("Select",             typeof(bool));
                table.Columns.Add("Barcode",            typeof(string));
                table.Columns.Add("StockItemName",      typeof(string));
                table.Columns.Add("GrossWeight",        typeof(string));
                table.Columns.Add("NetWeight",          typeof(string));
                table.Columns.Add("ColorStoneGrossWeight", typeof(string));
                table.Columns.Add("PreciousStoneGrossWeight", typeof(string));
                table.Columns.Add("DiamondGrossWeight", typeof(string));
                table.Columns.Add("BaseQty",            typeof(string));
                table.Columns.Add("Mrp",                typeof(string));
                table.Columns.Add("DiamondAmount",      typeof(string));
                table.Columns.Add("DesignStyleName",    typeof(string));
                table.Columns.Add("StockItemPurity",    typeof(string));
                table.Columns.Add("Huid",               typeof(string));
                table.Columns.Add("Size",               typeof(string));
                table.Columns.Add("DesignType",         typeof(string));

                foreach (var o in ornaments)
                {
                    bool isChecked = _selectedHUIDs.Contains(o.Barcode);
                    table.Rows.Add(
                        isChecked,
                        o.Barcode            ?? "",
                        o.StockItemName      ?? "",
                        o.GrossWeight.ToString("0.####"),
                        o.NetWeight.ToString("0.####"),
                        o.ColorStoneGrossWeight.ToString("0.####"),
                        o.PreciousStoneGrossWeight.ToString("0.####"),
                        o.DiamondGrossWeight.ToString("0.####"),
                        o.BaseQty.ToString("0.#"),
                        o.Mrp.ToString("0.####"),
                        o.DiamondAmount.ToString("0.####"),
                        o.DesignStyleName    ?? "",
                        o.StockItemPurity.ToString("0.####"),
                        o.Huid               ?? "",
                        o.Size               ?? "",
                        o.DesignType         ?? ""
                    );
                }

                // Assign DataSource FIRST, then configure columns
                dgvOrnaments.DataSource = null;
                dgvOrnaments.DataSource = table;

                // ── Friendly header names ─────────────────────────────────────
                SetCol("Select",             "✔ Select",       60,  false);
                SetCol("Barcode",            "Barcode",        130, true);
                SetCol("StockItemName",      "Item Name",      200, true);
                SetCol("GrossWeight",        "Gross Wt.",      100, true);
                SetCol("NetWeight",          "Net Wt.",        100, true);
                SetCol("ColorStoneGrossWeight", "Color St. Gross Wt.", 120, true);
                SetCol("PreciousStoneGrossWeight", "Precious St. Gross Wt.", 120, true);
                SetCol("DiamondGrossWeight", "Dia. Gross Wt.", 120, true);
                SetCol("BaseQty", "Base Qty.", 90, true);
                SetCol("Mrp",                "MRP",            100, true);
                SetCol("DiamondAmount",      "Dia. Amount",    120, true);
                SetCol("DesignStyleName",    "Design Style",   150, true);
                SetCol("StockItemPurity",    "Purity",          90, true);
                SetCol("Huid",               "HUID",           130, true);
                SetCol("Size",               "Size",            80, true);
                SetCol("DesignType",         "Design Type",    130, true);

                // Re-apply theme after DataSource reset (resets styles)
                StyleDataGrid(dgvOrnaments);

                dgvOrnaments.AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill;
                dgvOrnaments.AllowUserToAddRows    = false;
                dgvOrnaments.AllowUserToDeleteRows = false;
                dgvOrnaments.MultiSelect           = false;
                dgvOrnaments.SelectionMode         = DataGridViewSelectionMode.FullRowSelect;
                dgvOrnaments.RowHeadersVisible     = false;
                dgvOrnaments.EditMode              = DataGridViewEditMode.EditOnEnter;

                lblRecordCount.Text = $"Showing {ornaments.Count()} records";
                DC.ErrorLogFile(DC.ERRFILELOC, $"Grid loaded: {ornaments.Count()} items.");
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, $"Error loading grid: {ex.Message}");
                MessageBox.Show("Error displaying data. Check logs for details.");
            }
        }

        private void SetCol(string name, string header, int minWidth, bool readOnly)
        {
            if (!dgvOrnaments.Columns.Contains(name)) return;
            var col = dgvOrnaments.Columns[name];
            col.HeaderText   = header;
            col.ReadOnly     = readOnly;
            col.MinimumWidth = minWidth;
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            if (name == "Select")
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        // ════════════════════════════════════════════════════════════════════
        // GRID EVENTS
        // ════════════════════════════════════════════════════════════════════
        private void dgvOrnaments_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgvOrnaments.Columns[e.ColumnIndex].Name != "Select") return;

            string huid      = dgvOrnaments.Rows[e.RowIndex].Cells["Huid"].Value?.ToString();
            bool   isChecked = Convert.ToBoolean(dgvOrnaments.Rows[e.RowIndex].Cells["Select"].Value ?? false);
            if (!string.IsNullOrEmpty(huid))
            {
                if (isChecked) _selectedHUIDs.Add(huid);
                else           _selectedHUIDs.Remove(huid);
            }
        }

        private void dgvOrnaments_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvOrnaments.IsCurrentCellDirty && dgvOrnaments.CurrentCell is DataGridViewCheckBoxCell)
                dgvOrnaments.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void SaveSelectedHUIDs()
        {
            if (dgvOrnaments.Columns.Count == 0 || !dgvOrnaments.Columns.Contains("Huid")) return;
            foreach (DataGridViewRow row in dgvOrnaments.Rows)
            {
                string huid      = row.Cells["Huid"].Value?.ToString();
                bool   isChecked = Convert.ToBoolean(row.Cells["Select"].Value ?? false);
                if (string.IsNullOrEmpty(huid)) continue;
                if (isChecked) _selectedHUIDs.Add(huid);
                else           _selectedHUIDs.Remove(huid);
            }
        }

        // ════════════════════════════════════════════════════════════════════
        // BUTTON HANDLERS
        // ════════════════════════════════════════════════════════════════════
        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            try
            {
                cmbFilterCategory.SelectedIndex = -1;
                cmbFilter.SelectedIndex         = -1;
                cmbItemName.SelectedIndex       = -1;
                txtSearchHUID.Clear();
                _allSelected = false;
                StyleToggleButton(btnSelectAll, false);
                btnSelectAll.Text = "Select All";
                LoadGrid(_allOrnaments);
                lblProgress.Text = $"Showing all {_allOrnaments.Count} ornaments.";
            }
            catch (Exception ex) { MessageBox.Show("Error clearing filters: " + ex.Message); }
        }

        private void btnGetDetails_Click(object sender, EventArgs e)
        {
            try
            {
                SaveSelectedHUIDs();
                string barcode  = cmbFilter.SelectedItem?.ToString();
                string itemName = cmbItemName.SelectedItem?.ToString();
                string cat      = cmbFilterCategory.SelectedItem?.ToString();

                var filtered = _allOrnaments.Where(o =>
                    (string.IsNullOrEmpty(barcode)  || o.Barcode       == barcode) &&
                    (string.IsNullOrEmpty(itemName) || o.StockItemName == itemName) &&
                    (string.IsNullOrEmpty(cat) ||
                        (cat == "Gold"       && (o.StockItemCode?.StartsWith("G-", StringComparison.OrdinalIgnoreCase) ?? false)) ||
                        (cat == "Silver"     && (o.StockItemCode?.StartsWith("S-", StringComparison.OrdinalIgnoreCase) ?? false)) ||
                        (cat == "Diamond"    && (o.StockItemCode?.StartsWith("D-", StringComparison.OrdinalIgnoreCase) ?? false)) ||
                        (cat == "Polki"      && (o.StockItemCode?.StartsWith("P-", StringComparison.OrdinalIgnoreCase) ?? false)) ||
                        (cat == "Silver-MRP" && (o.StockItemCode?.StartsWith("M-", StringComparison.OrdinalIgnoreCase) ?? false))
                    )
                ).ToList();

                LoadGrid(filtered);
                DC.ErrorLogFile(DC.ERRFILELOC, $"GetDetails: {filtered.Count} ornaments.");
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, $"Error filtering: {ex.Message}");
                MessageBox.Show("Error applying filters.");
            }
        }

        private void txtSearchHUID_TextChanged(object sender, EventArgs e)
        {
            SaveSelectedHUIDs();
            string search   = txtSearchHUID.Text.Trim().ToLower();
            var    filtered = _allOrnaments
                .Where(o => (o.Barcode ?? "").ToLower().Contains(search))
                .ToList();
            LoadGrid(filtered);
        }

        // Select All / Deselect All toggle button
        private void btnSelectAll_Click(object sender, EventArgs e)
        {
            _allSelected = !_allSelected;
            StyleToggleButton(btnSelectAll, _allSelected);
            btnSelectAll.Text = _allSelected ? "✔ Selected All" : "Select All";

            foreach (DataGridViewRow row in dgvOrnaments.Rows)
            {
                row.Cells["Select"].Value = _allSelected;
                string huid = row.Cells["Huid"].Value?.ToString();
                if (string.IsNullOrEmpty(huid)) continue;
                if (_allSelected) _selectedHUIDs.Add(huid);
                else              _selectedHUIDs.Remove(huid);
            }
            dgvOrnaments.RefreshEdit();
        }

        private void btnUnselectAll_Click(object sender, EventArgs e)
        {
            try
            {
                _allSelected = false;
                StyleToggleButton(btnSelectAll, false);
                btnSelectAll.Text = "Select All";

                foreach (DataGridViewRow row in dgvOrnaments.Rows)
                {
                    row.Cells["Select"].Value = false;
                    string huid = row.Cells["Huid"].Value?.ToString();
                    if (!string.IsNullOrEmpty(huid)) _selectedHUIDs.Remove(huid);
                }
                dgvOrnaments.RefreshEdit();
            }
            catch (Exception ex) { MessageBox.Show("Error unselecting: " + ex.Message); }
        }

        // ════════════════════════════════════════════════════════════════════
        // USER MENU DROPDOWN  &  LOGOUT
        // ════════════════════════════════════════════════════════════════════

        /// <summary>Click the user button → show context menu directly below it.</summary>
        private void btnUserMenu_Click(object sender, EventArgs e)
        {
            // Show the context menu just below the button
            ctxUser.Show(btnUserMenu, 0, btnUserMenu.Height);
        }

        /// <summary>Logout menu item clicked.</summary>
        private void mnuLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                $"Are you sure you want to logout?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes) return;

            DC.ErrorLogFile(DC.ERRFILELOC, $"User '{LoggedInUser}' logged out.");

            FrmLogin loginForm = new FrmLogin();
            loginForm.Show();
            this.Close();
        }

        // ════════════════════════════════════════════════════════════════════
        // PRINT
        // ════════════════════════════════════════════════════════════════════
        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbPrinter.SelectedItem == null)
                {
                    MessageBox.Show("Please select a printer first.");
                    return;
                }

                string selectedPrinter = cmbPrinter.SelectedItem.ToString();
                string prnFolder       = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "prnfile");
                string templatePath    = Path.Combine(prnFolder, "Khalijprint.prn");

                if (!File.Exists(templatePath))
                {
                    MessageBox.Show("PRN template file 'PrintOutput.prn' is missing from the prnfile folder.");
                    DC.ErrorLogFile(DC.ERRFILELOC, $"Missing PRN template: {templatePath}");
                    return;
                }

                var checkedRows = dgvOrnaments.Rows.Cast<DataGridViewRow>()
                    .Where(r => Convert.ToBoolean(r.Cells["Select"].Value ?? false))
                    .ToList();

                if (checkedRows.Count == 0)
                {
                    MessageBox.Show("Please select at least one item to print.");
                    return;
                }

                // Ask user for batch size
                //int batchSize = AskBatchSize();
                int batchSize = 1;
                if (batchSize <= 0) return; // user cancelled

                string templateContent = File.ReadAllText(templatePath);

                int totalBatches = (int)Math.Ceiling(checkedRows.Count / (double)batchSize);
                int printedCount = 0;

                for (int batchIndex = 0; batchIndex < totalBatches; batchIndex++)
                {
                    var batchRows = checkedRows
                        .Skip(batchIndex * batchSize)
                        .Take(batchSize)
                        .ToList();

                    StringBuilder batchPrnData = new StringBuilder();

                    foreach (var row in batchRows)
                    {
                        string barcode      = row.Cells["Barcode"].Value?.ToString()            ?? "";
                        string itemName     = row.Cells["StockItemName"].Value?.ToString()      ?? "";
                        string netWeight    = row.Cells["NetWeight"].Value?.ToString()          ?? "";
                        string size         = row.Cells["Size"].Value?.ToString()               ?? "";
                        string grossWeight  = row.Cells["GrossWeight"].Value?.ToString()        ?? "";
                        string ColorStone = row.Cells["ColorStoneGrossWeight"].Value?.ToString() ?? "";
                        string PreciousStone = row.Cells["PreciousStoneGrossWeight"].Value?.ToString() ?? "";
                        string diamondGross = row.Cells["DiamondGrossWeight"].Value?.ToString() ?? "";
                        string BaseQty = row.Cells["BaseQty"].Value?.ToString() ?? "";
                        string mrp          = row.Cells["Mrp"].Value?.ToString()                ?? "";
                        string designStyle  = row.Cells["DesignStyleName"].Value?.ToString()    ?? "";
                        string purity       = row.Cells["StockItemPurity"].Value?.ToString()    ?? "";
                        string diamondAmt   = row.Cells["DiamondAmount"].Value?.ToString()      ?? "";
                        string huid         = row.Cells["Huid"].Value?.ToString()               ?? "";

                        //string qrCode = string.IsNullOrEmpty(barcode) ? "" :
                        //    BitConverter.ToString(Encoding.ASCII.GetBytes(barcode)).Replace("-", "");

                        //                    barcode = barcode.Trim();
                        //                    string qrCode = string.IsNullOrEmpty(barcode)
                        //? ""
                        //: BitConverter.ToString(
                        //    Encoding.ASCII.GetBytes(barcode))
                        //    .Replace("-", "")
                        //    .PadRight(24, '0');

                        string qrCode = string.IsNullOrEmpty(barcode)
                            ? ""
                            : BitConverter.ToString(Encoding.ASCII.GetBytes(barcode)).Replace("-", "");

                        DC.ErrorLogFile(DC.ERRFILELOC,
                            $"Barcode=[{barcode}] EPC=[{qrCode}]");

                            string label = templateContent
                                    .Replace("#ItemName#", itemName.Trim())
                                    .Replace("#Barcode#", barcode.Trim())
                                    .Replace("#GrossWeight#", grossWeight.Trim())
                                    .Replace("#ColorStoneGrossWeight#", ColorStone.Trim())
                                    .Replace("#PreciousStoneGrossWeight#", PreciousStone.Trim())
                                    .Replace("#DiamondGrossWeight#", diamondGross.Trim())
                                    .Replace("#NetWeight#", netWeight.Trim())
                                    .Replace("#DesignStyleName#", designStyle.Trim())
                                    .Replace("#StockItemPurity#", purity.Trim())
                                    .Replace("#DiamondAmount#", diamondAmt.Trim())
                                    .Replace("#HUID#", huid.Trim())
                                    .Replace("#BaseQty#", BaseQty.Trim())
                                    .Replace("#MRP#", mrp.Trim())
                                    .Replace("#Size#", size.Trim())
                                    .Replace("#QRCode#", barcode.Trim())
                                    .Replace("#EPC#", qrCode.Trim());

                        
                        batchPrnData.AppendLine(label);
                    }

                    // Save batch PRN file

                    string prnFolders = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "prnfile");
                    string prnFilePath = Path.Combine(prnFolders, "Khalijprint.prn");
                   

                    lblProgress.Text = $"Printing batch {batchIndex + 1}/{totalBatches} ({batchRows.Count} labels)...";
                    Application.DoEvents();

                    bool success = RawPrinterHelper.SendStringToPrinter(selectedPrinter, batchPrnData.ToString());

                    if (!success)
                    {
                        DC.ErrorLogFile(DC.ERRFILELOC, $"Batch {batchIndex + 1} failed on '{selectedPrinter}'.");
                        var retry = MessageBox.Show(
                            $"Batch {batchIndex + 1} of {totalBatches} failed.\nDo you want to continue with the remaining batches?",
                            "Print Error",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning);
                        if (retry == DialogResult.No) break;
                    }
                    else
                    {
                        printedCount += batchRows.Count;
                        DC.ErrorLogFile(DC.ERRFILELOC, $"Batch {batchIndex + 1}/{totalBatches} printed — {batchRows.Count} labels.");
                    }
                }

                lblProgress.Text = $"Done. {printedCount} of {checkedRows.Count} labels sent to printer.";
                MessageBox.Show($"Printing completed.\n{printedCount} of {checkedRows.Count} labels sent to '{selectedPrinter}'.");

                // Uncheck all printed rows
                foreach (DataGridViewRow row in dgvOrnaments.Rows)
                    row.Cells["Select"].Value = false;

                _selectedHUIDs.Clear();
                _allSelected = false;
                StyleToggleButton(btnSelectAll, false);
                btnSelectAll.Text = "Select All";
                dgvOrnaments.RefreshEdit();
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, $"Exception during printing: {ex.Message}");
                MessageBox.Show("Error during printing. Check logs for details.");
            }
        }

        /// <summary>Shows a simple dialog asking the user to choose a batch size (100 or 200).</summary>
        private int AskBatchSize()
        {
            using (Form dlg = new Form())
            {
                dlg.Text            = "Select Batch Size";
                dlg.Size            = new System.Drawing.Size(320, 160);
                dlg.StartPosition   = FormStartPosition.CenterParent;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox     = false;
                dlg.MinimizeBox     = false;
                dlg.Font            = new System.Drawing.Font("Segoe UI", 10f);

                var lbl = new Label
                {
                    Text      = "Print labels per batch:",
                    Location  = new System.Drawing.Point(16, 18),
                    AutoSize  = true
                };

                var cmb = new ComboBox
                {
                    Location      = new System.Drawing.Point(16, 44),
                    Size          = new System.Drawing.Size(270, 28),
                    DropDownStyle = ComboBoxStyle.DropDownList
                };
                cmb.Items.AddRange(new object[] { "100", "200" });
                cmb.SelectedIndex = 0;

                var btnOk = new Button
                {
                    Text     = "Print",
                    Location = new System.Drawing.Point(130, 82),
                    Size     = new System.Drawing.Size(80, 32),
                    DialogResult = DialogResult.OK
                };
                var btnCancel = new Button
                {
                    Text     = "Cancel",
                    Location = new System.Drawing.Point(218, 82),
                    Size     = new System.Drawing.Size(80, 32),
                    DialogResult = DialogResult.Cancel
                };

                dlg.Controls.AddRange(new Control[] { lbl, cmb, btnOk, btnCancel });
                dlg.AcceptButton = btnOk;
                dlg.CancelButton = btnCancel;

                if (dlg.ShowDialog(this) == DialogResult.OK)
                    return int.Parse(cmb.SelectedItem.ToString());

                return 0; // cancelled
            }
        }
    }
}
