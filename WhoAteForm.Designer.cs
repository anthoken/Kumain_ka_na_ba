namespace MealMate
{
    partial class WhoAteForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlTitle = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlGridBorder = new System.Windows.Forms.Panel();
            this.dgvWhoAte = new System.Windows.Forms.DataGridView();
            this.colUserId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNames = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBreakfast = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLunch = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDinner = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnRemoveWrongLog = new MealMate.RoundedButton();
            this.btnExit = new MealMate.RoundedButton();
            this.pnlTitle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWhoAte)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTitle
            // 
            this.pnlTitle.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.pnlTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(82)))), ((int)(((byte)(56)))));
            this.pnlTitle.Controls.Add(this.lblTitle);
            this.pnlTitle.Location = new System.Drawing.Point(385, 18);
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
            this.lblTitle.Text = "Who ate Today";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlGridBorder
            // 
            this.pnlGridBorder.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlGridBorder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(107)))), ((int)(((byte)(80)))));
            this.pnlGridBorder.Controls.Add(this.dgvWhoAte);
            this.pnlGridBorder.Location = new System.Drawing.Point(80, 95);
            this.pnlGridBorder.Name = "pnlGridBorder";
            this.pnlGridBorder.Padding = new System.Windows.Forms.Padding(3);
            this.pnlGridBorder.Size = new System.Drawing.Size(850, 340);
            this.pnlGridBorder.TabIndex = 1;
            // 
            // dgvWhoAte
            // 
            this.dgvWhoAte.AllowUserToAddRows = false;
            this.dgvWhoAte.AllowUserToDeleteRows = false;
            this.dgvWhoAte.AllowUserToResizeRows = false;
            this.dgvWhoAte.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvWhoAte.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(82)))), ((int)(((byte)(56)))));
            this.dgvWhoAte.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvWhoAte.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Single;
            this.dgvWhoAte.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(208)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(31)))), ((int)(((byte)(16)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(208)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(31)))), ((int)(((byte)(16)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvWhoAte.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvWhoAte.ColumnHeadersHeight = 46;
            this.dgvWhoAte.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvWhoAte.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colUserId,
            this.colNames,
            this.colBreakfast,
            this.colLunch,
            this.colDinner});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(82)))), ((int)(((byte)(56)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(110)))), ((int)(((byte)(80)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvWhoAte.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvWhoAte.EnableHeadersVisualStyles = false;
            this.dgvWhoAte.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvWhoAte.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(107)))), ((int)(((byte)(80)))));
            this.dgvWhoAte.Location = new System.Drawing.Point(3, 3);
            this.dgvWhoAte.MultiSelect = false;
            this.dgvWhoAte.Name = "dgvWhoAte";
            this.dgvWhoAte.ReadOnly = true;
            this.dgvWhoAte.RowHeadersVisible = false;
            this.dgvWhoAte.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(82)))), ((int)(((byte)(56)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(110)))), ((int)(((byte)(80)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            this.dgvWhoAte.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvWhoAte.RowTemplate.Height = 62;
            this.dgvWhoAte.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvWhoAte.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvWhoAte.Size = new System.Drawing.Size(844, 334);
            this.dgvWhoAte.TabIndex = 0;
            this.dgvWhoAte.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvWhoAte_CellFormatting);
            // 
            // colUserId
            // 
            this.colUserId.HeaderText = "UserId";
            this.colUserId.Name = "colUserId";
            this.colUserId.ReadOnly = true;
            this.colUserId.Visible = false;
            // 
            // colNames
            // 
            this.colNames.FillWeight = 25F;
            this.colNames.HeaderText = "Names";
            this.colNames.Name = "colNames";
            this.colNames.ReadOnly = true;
            // 
            // colBreakfast
            // 
            this.colBreakfast.FillWeight = 25F;
            this.colBreakfast.HeaderText = "Breakfast";
            this.colBreakfast.Name = "colBreakfast";
            this.colBreakfast.ReadOnly = true;
            // 
            // colLunch
            // 
            this.colLunch.FillWeight = 25F;
            this.colLunch.HeaderText = "Lunch";
            this.colLunch.Name = "colLunch";
            this.colLunch.ReadOnly = true;
            // 
            // colDinner
            // 
            this.colDinner.FillWeight = 25F;
            this.colDinner.HeaderText = "Dinner";
            this.colDinner.Name = "colDinner";
            this.colDinner.ReadOnly = true;
            // 
            // btnRemoveWrongLog
            // 
            this.btnRemoveWrongLog.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRemoveWrongLog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(208)))), ((int)(((byte)(50)))));
            this.btnRemoveWrongLog.BorderRadius = 18;
            this.btnRemoveWrongLog.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemoveWrongLog.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(107)))), ((int)(((byte)(80)))));
            this.btnRemoveWrongLog.FlatAppearance.BorderSize = 2;
            this.btnRemoveWrongLog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveWrongLog.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemoveWrongLog.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(31)))), ((int)(((byte)(16)))));
            this.btnRemoveWrongLog.Location = new System.Drawing.Point(80, 468);
            this.btnRemoveWrongLog.Name = "btnRemoveWrongLog";
            this.btnRemoveWrongLog.Size = new System.Drawing.Size(190, 44);
            this.btnRemoveWrongLog.TabIndex = 2;
            this.btnRemoveWrongLog.Text = "Remove Wrong log";
            this.btnRemoveWrongLog.UseVisualStyleBackColor = false;
            this.btnRemoveWrongLog.Click += new System.EventHandler(this.btnRemoveWrongLog_Click);
            // 
            // btnExit
            // 
            this.btnExit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(208)))), ((int)(((byte)(50)))));
            this.btnExit.BorderRadius = 18;
            this.btnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(107)))), ((int)(((byte)(80)))));
            this.btnExit.FlatAppearance.BorderSize = 2;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(31)))), ((int)(((byte)(16)))));
            this.btnExit.Location = new System.Drawing.Point(804, 468);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(110, 44);
            this.btnExit.TabIndex = 3;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // WhoAteForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(86)))), ((int)(((byte)(126)))));
            this.ClientSize = new System.Drawing.Size(994, 531);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnRemoveWrongLog);
            this.Controls.Add(this.pnlGridBorder);
            this.Controls.Add(this.pnlTitle);
            this.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new System.Drawing.Size(900, 520);
            this.Name = "WhoAteForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MealMate - Who Ate Today";
            this.Load += new System.EventHandler(this.WhoAteForm_Load);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.WhoAteForm_FormClosed);
            this.pnlGridBorder.ResumeLayout(false);
            this.pnlTitle.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvWhoAte)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTitle;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlGridBorder;
        private System.Windows.Forms.DataGridView dgvWhoAte;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUserId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNames;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBreakfast;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLunch;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDinner;
        private MealMate.RoundedButton btnRemoveWrongLog;
        private MealMate.RoundedButton btnExit;
    }
}





