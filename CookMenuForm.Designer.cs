namespace MealMate
{
    partial class CookMenuForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlTitle = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnExit = new MealMate.RoundedButton();
            this.lblMenu = new System.Windows.Forms.Label();
            this.pnlMenuBorder = new System.Windows.Forms.Panel();
            this.txtMenu = new System.Windows.Forms.TextBox();
            this.lblDate = new System.Windows.Forms.Label();
            this.pnlDateBorder = new System.Windows.Forms.Panel();
            this.btnPickDate = new System.Windows.Forms.Button();
            this.txtDateDisplay = new System.Windows.Forms.TextBox();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblMealTime = new System.Windows.Forms.Label();
            this.pnlMealTimeBorder = new System.Windows.Forms.Panel();
            this.cmbMealTime = new System.Windows.Forms.ComboBox();
            this.dgvMenus = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMeal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMenu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.tlpButtons = new System.Windows.Forms.TableLayoutPanel();
            this.btnAdd = new MealMate.RoundedButton();
            this.btnDelete = new MealMate.RoundedButton();
            this.btnSaveEdit = new MealMate.RoundedButton();
            this.pnlTitle.SuspendLayout();
            this.pnlMenuBorder.SuspendLayout();
            this.pnlDateBorder.SuspendLayout();
            this.pnlMealTimeBorder.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenus)).BeginInit();
            this.pnlBottom.SuspendLayout();
            this.tlpButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTitle
            // 
            this.pnlTitle.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.pnlTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(82)))), ((int)(((byte)(56)))));
            this.pnlTitle.Controls.Add(this.lblTitle);
            this.pnlTitle.Location = new System.Drawing.Point(383, 18);
            this.pnlTitle.Name = "pnlTitle";
            this.pnlTitle.Size = new System.Drawing.Size(240, 48);
            this.pnlTitle.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(240, 48);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Cook Menu";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnExit
            // 
            this.btnExit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(208)))), ((int)(((byte)(50)))));
            this.btnExit.BorderRadius = 16;
            this.btnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(31)))), ((int)(((byte)(16)))));
            this.btnExit.Location = new System.Drawing.Point(886, 26);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(90, 32);
            this.btnExit.TabIndex = 1;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // lblMenu
            // 
            this.lblMenu.AutoSize = true;
            this.lblMenu.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenu.ForeColor = System.Drawing.Color.White;
            this.lblMenu.Location = new System.Drawing.Point(40, 108);
            this.lblMenu.Name = "lblMenu";
            this.lblMenu.Size = new System.Drawing.Size(64, 21);
            this.lblMenu.TabIndex = 2;
            this.lblMenu.Text = "Menu";
            // 
            // pnlMenuBorder
            // 
            this.pnlMenuBorder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(31)))), ((int)(((byte)(16)))));
            this.pnlMenuBorder.Controls.Add(this.txtMenu);
            this.pnlMenuBorder.Location = new System.Drawing.Point(40, 135);
            this.pnlMenuBorder.Name = "pnlMenuBorder";
            this.pnlMenuBorder.Padding = new System.Windows.Forms.Padding(3);
            this.pnlMenuBorder.Size = new System.Drawing.Size(222, 34);
            this.pnlMenuBorder.TabIndex = 3;
            // 
            // txtMenu
            // 
            this.txtMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(86)))), ((int)(((byte)(126)))));
            this.txtMenu.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMenu.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMenu.ForeColor = System.Drawing.Color.White;
            this.txtMenu.Location = new System.Drawing.Point(3, 3);
            this.txtMenu.Multiline = true;
            this.txtMenu.Name = "txtMenu";
            this.txtMenu.Size = new System.Drawing.Size(216, 28);
            this.txtMenu.TabIndex = 0;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDate.ForeColor = System.Drawing.Color.White;
            this.lblDate.Location = new System.Drawing.Point(40, 201);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(47, 21);
            this.lblDate.TabIndex = 4;
            this.lblDate.Text = "Date";
            // 
            // pnlDateBorder
            // 
            this.pnlDateBorder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(31)))), ((int)(((byte)(16)))));
            this.pnlDateBorder.Controls.Add(this.txtDateDisplay);
            this.pnlDateBorder.Controls.Add(this.btnPickDate);
            this.pnlDateBorder.Controls.Add(this.dtpDate);
            this.pnlDateBorder.Location = new System.Drawing.Point(40, 228);
            this.pnlDateBorder.Name = "pnlDateBorder";
            this.pnlDateBorder.Padding = new System.Windows.Forms.Padding(3);
            this.pnlDateBorder.Size = new System.Drawing.Size(222, 34);
            this.pnlDateBorder.TabIndex = 5;
            // 
            // btnPickDate
            // 
            this.btnPickDate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(86)))), ((int)(((byte)(126)))));
            this.btnPickDate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPickDate.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnPickDate.FlatAppearance.BorderSize = 0;
            this.btnPickDate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPickDate.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPickDate.ForeColor = System.Drawing.Color.White;
            this.btnPickDate.Location = new System.Drawing.Point(191, 3);
            this.btnPickDate.Name = "btnPickDate";
            this.btnPickDate.Size = new System.Drawing.Size(28, 28);
            this.btnPickDate.TabIndex = 2;
            this.btnPickDate.TabStop = false;
            this.btnPickDate.Text = "v";
            this.btnPickDate.UseVisualStyleBackColor = false;
            this.btnPickDate.Click += new System.EventHandler(this.btnPickDate_Click);
            // 
            // txtDateDisplay
            // 
            this.txtDateDisplay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(86)))), ((int)(((byte)(126)))));
            this.txtDateDisplay.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDateDisplay.Cursor = System.Windows.Forms.Cursors.Hand;
            this.txtDateDisplay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDateDisplay.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDateDisplay.ForeColor = System.Drawing.Color.White;
            this.txtDateDisplay.Location = new System.Drawing.Point(3, 3);
            this.txtDateDisplay.Multiline = true;
            this.txtDateDisplay.Name = "txtDateDisplay";
            this.txtDateDisplay.ReadOnly = true;
            this.txtDateDisplay.Size = new System.Drawing.Size(188, 28);
            this.txtDateDisplay.TabIndex = 0;
            this.txtDateDisplay.TabStop = false;
            this.txtDateDisplay.Click += new System.EventHandler(this.txtDateDisplay_Click);
            // 
            // dtpDate
            // 
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Location = new System.Drawing.Point(0, 0);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(200, 23);
            this.dtpDate.TabIndex = 1;
            this.dtpDate.Visible = false;
            this.dtpDate.ValueChanged += new System.EventHandler(this.dtpDate_ValueChanged);
            // 
            // lblMealTime
            // 
            this.lblMealTime.AutoSize = true;
            this.lblMealTime.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMealTime.ForeColor = System.Drawing.Color.White;
            this.lblMealTime.Location = new System.Drawing.Point(40, 294);
            this.lblMealTime.Name = "lblMealTime";
            this.lblMealTime.Size = new System.Drawing.Size(92, 21);
            this.lblMealTime.TabIndex = 6;
            this.lblMealTime.Text = "Meal time";
            // 
            // pnlMealTimeBorder
            // 
            this.pnlMealTimeBorder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(31)))), ((int)(((byte)(16)))));
            this.pnlMealTimeBorder.Controls.Add(this.cmbMealTime);
            this.pnlMealTimeBorder.Location = new System.Drawing.Point(40, 321);
            this.pnlMealTimeBorder.Name = "pnlMealTimeBorder";
            this.pnlMealTimeBorder.Padding = new System.Windows.Forms.Padding(3);
            this.pnlMealTimeBorder.Size = new System.Drawing.Size(222, 34);
            this.pnlMealTimeBorder.TabIndex = 7;
            // 
            // cmbMealTime
            // 
            this.cmbMealTime.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(86)))), ((int)(((byte)(126)))));
            this.cmbMealTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbMealTime.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMealTime.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbMealTime.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbMealTime.ForeColor = System.Drawing.Color.White;
            this.cmbMealTime.FormattingEnabled = true;
            this.cmbMealTime.IntegralHeight = false;
            this.cmbMealTime.ItemHeight = 20;
            this.cmbMealTime.Items.AddRange(new object[] {
            "Breakfast",
            "Lunch",
            "Dinner"});
            this.cmbMealTime.Location = new System.Drawing.Point(3, 3);
            this.cmbMealTime.Name = "cmbMealTime";
            this.cmbMealTime.Size = new System.Drawing.Size(216, 28);
            this.cmbMealTime.TabIndex = 0;
            // 
            // dgvMenus
            // 
            this.dgvMenus.AllowUserToAddRows = false;
            this.dgvMenus.AllowUserToDeleteRows = false;
            this.dgvMenus.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(82)))), ((int)(((byte)(56)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(106)))), ((int)(((byte)(74)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            this.dgvMenus.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvMenus.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvMenus.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMenus.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(82)))), ((int)(((byte)(56)))));
            this.dgvMenus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvMenus.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Single;
            this.dgvMenus.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(208)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(31)))), ((int)(((byte)(16)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(208)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(31)))), ((int)(((byte)(16)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvMenus.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvMenus.ColumnHeadersHeight = 40;
            this.dgvMenus.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvMenus.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colId,
            this.colDate,
            this.colMeal,
            this.colMenu});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(82)))), ((int)(((byte)(56)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(106)))), ((int)(((byte)(74)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvMenus.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvMenus.EnableHeadersVisualStyles = false;
            this.dgvMenus.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(107)))), ((int)(((byte)(80)))));
            this.dgvMenus.Location = new System.Drawing.Point(275, 135);
            this.dgvMenus.MultiSelect = false;
            this.dgvMenus.Name = "dgvMenus";
            this.dgvMenus.ReadOnly = true;
            this.dgvMenus.RowHeadersVisible = false;
            this.dgvMenus.RowHeadersWidth = 62;
            this.dgvMenus.RowTemplate.Height = 52;
            this.dgvMenus.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMenus.Size = new System.Drawing.Size(701, 335);
            this.dgvMenus.TabIndex = 8;
            this.dgvMenus.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMenus_CellClick);
            // 
            // colId
            // 
            this.colId.HeaderText = "Id";
            this.colId.MinimumWidth = 8;
            this.colId.Name = "colId";
            this.colId.ReadOnly = true;
            this.colId.Visible = false;
            // 
            // colDate
            // 
            this.colDate.FillWeight = 100F;
            this.colDate.HeaderText = "Date";
            this.colDate.MinimumWidth = 8;
            this.colDate.Name = "colDate";
            this.colDate.ReadOnly = true;
            // 
            // colMeal
            // 
            this.colMeal.FillWeight = 100F;
            this.colMeal.HeaderText = "Meal";
            this.colMeal.MinimumWidth = 8;
            this.colMeal.Name = "colMeal";
            this.colMeal.ReadOnly = true;
            // 
            // colMenu
            // 
            this.colMenu.FillWeight = 100F;
            this.colMenu.HeaderText = "Menu";
            this.colMenu.MinimumWidth = 8;
            this.colMenu.Name = "colMenu";
            this.colMenu.ReadOnly = true;
            // 
            // pnlBottom
            // 
            this.pnlBottom.Controls.Add(this.tlpButtons);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(0, 486);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(1006, 84);
            this.pnlBottom.TabIndex = 9;
            // 
            // tlpButtons
            // 
            this.tlpButtons.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpButtons.ColumnCount = 3;
            this.tlpButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpButtons.Controls.Add(this.btnAdd, 0, 0);
            this.tlpButtons.Controls.Add(this.btnDelete, 1, 0);
            this.tlpButtons.Controls.Add(this.btnSaveEdit, 2, 0);
            this.tlpButtons.Location = new System.Drawing.Point(275, 18);
            this.tlpButtons.Name = "tlpButtons";
            this.tlpButtons.RowCount = 1;
            this.tlpButtons.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpButtons.Size = new System.Drawing.Size(701, 52);
            this.tlpButtons.TabIndex = 0;
            // 
            // btnAdd
            // 
            this.btnAdd.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(208)))), ((int)(((byte)(50)))));
            this.btnAdd.BorderRadius = 18;
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(107)))), ((int)(((byte)(80)))));
            this.btnAdd.FlatAppearance.BorderSize = 1;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(31)))), ((int)(((byte)(16)))));
            this.btnAdd.Location = new System.Drawing.Point(24, 5);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(185, 42);
            this.btnAdd.TabIndex = 0;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(208)))), ((int)(((byte)(50)))));
            this.btnDelete.BorderRadius = 18;
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(107)))), ((int)(((byte)(80)))));
            this.btnDelete.FlatAppearance.BorderSize = 1;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(31)))), ((int)(((byte)(16)))));
            this.btnDelete.Location = new System.Drawing.Point(257, 5);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(185, 42);
            this.btnDelete.TabIndex = 1;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnSaveEdit
            // 
            this.btnSaveEdit.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnSaveEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(208)))), ((int)(((byte)(50)))));
            this.btnSaveEdit.BorderRadius = 18;
            this.btnSaveEdit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveEdit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(107)))), ((int)(((byte)(80)))));
            this.btnSaveEdit.FlatAppearance.BorderSize = 1;
            this.btnSaveEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveEdit.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveEdit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(31)))), ((int)(((byte)(16)))));
            this.btnSaveEdit.Location = new System.Drawing.Point(491, 5);
            this.btnSaveEdit.Name = "btnSaveEdit";
            this.btnSaveEdit.Size = new System.Drawing.Size(185, 42);
            this.btnSaveEdit.TabIndex = 2;
            this.btnSaveEdit.Text = "Save Edit";
            this.btnSaveEdit.UseVisualStyleBackColor = false;
            this.btnSaveEdit.Click += new System.EventHandler(this.btnSaveEdit_Click);
            // 
            // CookMenuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(86)))), ((int)(((byte)(126)))));
            this.ClientSize = new System.Drawing.Size(1006, 570);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.dgvMenus);
            this.Controls.Add(this.pnlMealTimeBorder);
            this.Controls.Add(this.lblMealTime);
            this.Controls.Add(this.pnlDateBorder);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.pnlMenuBorder);
            this.Controls.Add(this.lblMenu);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.pnlTitle);
            this.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new System.Drawing.Size(980, 560);
            this.Name = "CookMenuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MealMate - Cook Menu";
            this.Load += new System.EventHandler(this.CookMenuForm_Load);
            this.pnlTitle.ResumeLayout(false);
            this.pnlMenuBorder.ResumeLayout(false);
            this.pnlMenuBorder.PerformLayout();
            this.pnlDateBorder.ResumeLayout(false);
            this.pnlDateBorder.PerformLayout();
            this.pnlMealTimeBorder.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenus)).EndInit();
            this.pnlBottom.ResumeLayout(false);
            this.tlpButtons.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlTitle;
        private System.Windows.Forms.Label lblTitle;
        private MealMate.RoundedButton btnExit;
        private System.Windows.Forms.Label lblMenu;
        private System.Windows.Forms.Panel pnlMenuBorder;
        private System.Windows.Forms.TextBox txtMenu;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Panel pnlDateBorder;
        private System.Windows.Forms.Button btnPickDate;
        private System.Windows.Forms.TextBox txtDateDisplay;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblMealTime;
        private System.Windows.Forms.Panel pnlMealTimeBorder;
        private System.Windows.Forms.ComboBox cmbMealTime;
        private System.Windows.Forms.DataGridView dgvMenus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMeal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMenu;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.TableLayoutPanel tlpButtons;
        private MealMate.RoundedButton btnAdd;
        private MealMate.RoundedButton btnDelete;
        private MealMate.RoundedButton btnSaveEdit;
    }
}
