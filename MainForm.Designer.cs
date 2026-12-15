namespace MealMate
{
    partial class MainForm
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
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.btnLogout = new MealMate.RoundedButton();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlButtons = new System.Windows.Forms.Panel();
            this.btnMembers = new MealMate.RoundedButton();
            this.btnWhoAte = new MealMate.RoundedButton();
            this.btnIAte = new MealMate.RoundedButton();
            this.btnCookMenu = new MealMate.RoundedButton();
            this.picHero = new System.Windows.Forms.PictureBox();
            this.pnlTopBar.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picHero)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(82)))), ((int)(((byte)(56)))));
            this.pnlTopBar.Controls.Add(this.btnLogout);
            this.pnlTopBar.Controls.Add(this.lblWelcome);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Location = new System.Drawing.Point(0, 0);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(960, 80);
            this.pnlTopBar.TabIndex = 0;
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(116)))), ((int)(((byte)(180)))));
            this.btnLogout.BorderRadius = 12;
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(842, 20);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(100, 40);
            this.btnLogout.TabIndex = 1;
            this.btnLogout.Text = "Log out";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // lblWelcome
            // 
            this.lblWelcome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.ForeColor = System.Drawing.Color.White;
            this.lblWelcome.Location = new System.Drawing.Point(0, 0);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Padding = new System.Windows.Forms.Padding(120, 0, 120, 0);
            this.lblWelcome.Size = new System.Drawing.Size(960, 80);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Hi, Welcome!";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlContent
            // 
            this.pnlContent.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pnlContent.Controls.Add(this.pnlButtons);
            this.pnlContent.Controls.Add(this.picHero);
            this.pnlContent.Location = new System.Drawing.Point(120, 140);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(720, 430);
            this.pnlContent.TabIndex = 1;
            // 
            // pnlButtons
            // 
            this.pnlButtons.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.pnlButtons.Controls.Add(this.btnMembers);
            this.pnlButtons.Controls.Add(this.btnWhoAte);
            this.pnlButtons.Controls.Add(this.btnIAte);
            this.pnlButtons.Controls.Add(this.btnCookMenu);
            this.pnlButtons.Location = new System.Drawing.Point(0, 350);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Size = new System.Drawing.Size(720, 70);
            this.pnlButtons.TabIndex = 1;
            // 
            // btnMembers
            // 
            this.btnMembers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(82)))), ((int)(((byte)(56)))));
            this.btnMembers.BorderRadius = 20;
            this.btnMembers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMembers.FlatAppearance.BorderSize = 0;
            this.btnMembers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMembers.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMembers.ForeColor = System.Drawing.Color.White;
            this.btnMembers.Location = new System.Drawing.Point(555, 10);
            this.btnMembers.Name = "btnMembers";
            this.btnMembers.Size = new System.Drawing.Size(150, 50);
            this.btnMembers.TabIndex = 3;
            this.btnMembers.Text = "Members";
            this.btnMembers.UseVisualStyleBackColor = false;
            this.btnMembers.Click += new System.EventHandler(this.btnMembers_Click);
            // 
            // btnWhoAte
            // 
            this.btnWhoAte.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(82)))), ((int)(((byte)(56)))));
            this.btnWhoAte.BorderRadius = 20;
            this.btnWhoAte.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnWhoAte.FlatAppearance.BorderSize = 0;
            this.btnWhoAte.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnWhoAte.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnWhoAte.ForeColor = System.Drawing.Color.White;
            this.btnWhoAte.Location = new System.Drawing.Point(375, 10);
            this.btnWhoAte.Name = "btnWhoAte";
            this.btnWhoAte.Size = new System.Drawing.Size(150, 50);
            this.btnWhoAte.TabIndex = 2;
            this.btnWhoAte.Text = "Who Ate";
            this.btnWhoAte.UseVisualStyleBackColor = false;
            this.btnWhoAte.Click += new System.EventHandler(this.btnWhoAte_Click);
            // 
            // btnIAte
            // 
            this.btnIAte.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(82)))), ((int)(((byte)(56)))));
            this.btnIAte.BorderRadius = 20;
            this.btnIAte.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIAte.FlatAppearance.BorderSize = 0;
            this.btnIAte.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIAte.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIAte.ForeColor = System.Drawing.Color.White;
            this.btnIAte.Location = new System.Drawing.Point(195, 10);
            this.btnIAte.Name = "btnIAte";
            this.btnIAte.Size = new System.Drawing.Size(150, 50);
            this.btnIAte.TabIndex = 1;
            this.btnIAte.Text = "I Ate";
            this.btnIAte.UseVisualStyleBackColor = false;
            this.btnIAte.Click += new System.EventHandler(this.btnIAte_Click);
            // 
            // btnCookMenu
            // 
            this.btnCookMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(82)))), ((int)(((byte)(56)))));
            this.btnCookMenu.BorderRadius = 20;
            this.btnCookMenu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCookMenu.FlatAppearance.BorderSize = 0;
            this.btnCookMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCookMenu.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCookMenu.ForeColor = System.Drawing.Color.White;
            this.btnCookMenu.Location = new System.Drawing.Point(15, 10);
            this.btnCookMenu.Name = "btnCookMenu";
            this.btnCookMenu.Size = new System.Drawing.Size(150, 50);
            this.btnCookMenu.TabIndex = 0;
            this.btnCookMenu.Text = "Cook Menu";
            this.btnCookMenu.UseVisualStyleBackColor = false;
            this.btnCookMenu.Click += new System.EventHandler(this.btnCookMenu_Click);
            // 
            // picHero
            // 
            this.picHero.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.picHero.Image = global::MealMate.Properties.Resources.Kumain_Ka_Na_Ba;
            this.picHero.Location = new System.Drawing.Point(229, 0);
            this.picHero.Name = "picHero";
            this.picHero.Size = new System.Drawing.Size(262, 320);
            this.picHero.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picHero.TabIndex = 0;
            this.picHero.TabStop = false;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(86)))), ((int)(((byte)(126)))));
            this.ClientSize = new System.Drawing.Size(960, 620);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlTopBar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MealMate - Home";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
            this.pnlContent.ResumeLayout(false);
            this.pnlButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picHero)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.Label lblWelcome;
        private MealMate.RoundedButton btnLogout;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.PictureBox picHero;
        private System.Windows.Forms.Panel pnlButtons;
        private MealMate.RoundedButton btnCookMenu;
        private MealMate.RoundedButton btnIAte;
        private MealMate.RoundedButton btnWhoAte;
        private MealMate.RoundedButton btnMembers;
    }
}
