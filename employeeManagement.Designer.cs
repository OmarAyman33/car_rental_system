namespace car_rental_system
{
    partial class employeeManagement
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            panel1 = new Panel();
            label5 = new Label();
            label6 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            pnlSeparator = new Panel();
            btnTabAll = new Button();
            btnTabActive = new Button();
            btnTabSuspended = new Button();
            txtSearch = new TextBox();
            dataGridView1 = new DataGridView();
            colName = new DataGridViewTextBoxColumn();
            colId = new DataGridViewTextBoxColumn();
            colRole = new DataGridViewTextBoxColumn();
            colBranch = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colAction = new DataGridViewTextBoxColumn();
            lblFooter = new Label();
            pnlStatusBar = new Panel();
            lblStatus = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            pnlStatusBar.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox3
            // 
            pictureBox3.Image = ImageAssets.Load("icons8-worker-100.png");
            pictureBox3.Location = new Point(842, 20);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(76, 58);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 5;
            pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = ImageAssets.Load("icons8-rhombus-100.png");
            pictureBox2.Location = new Point(672, 56);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(19, 22);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 4;
            pictureBox2.TabStop = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(232, 160, 0);
            label4.Location = new Point(697, 53);
            label4.Name = "label4";
            label4.Size = new Size(138, 25);
            label4.TabIndex = 1;
            label4.Text = "Employee Role";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(34, 34, 34);
            label3.Location = new Point(688, 21);
            label3.Name = "label3";
            label3.Size = new Size(147, 25);
            label3.TabIndex = 3;
            label3.Text = "Employee Name";
            label3.Click += label3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F);
            label2.ForeColor = Color.FromArgb(232, 160, 0);
            label2.Location = new Point(128, 53);
            label2.Name = "label2";
            label2.Size = new Size(182, 25);
            label2.TabIndex = 2;
            label2.Text = "Rent it, Ride it, Love it";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(128, 21);
            label1.Name = "label1";
            label1.Size = new Size(153, 32);
            label1.TabIndex = 1;
            label1.Text = "DriveEasy";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = ImageAssets.Load("car-logo2.png");
            pictureBox1.Location = new Point(25, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(97, 63);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ButtonFace;
            panel1.Controls.Add(pictureBox3);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(4, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(930, 98);
            panel1.TabIndex = 21;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 14F);
            label5.Location = new Point(20, 135);
            label5.Name = "label5";
            label5.Size = new Size(138, 38);
            label5.TabIndex = 6;
            label5.Text = "Employee";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label6.Location = new Point(160, 135);
            label6.Name = "label6";
            label6.Size = new Size(192, 38);
            label6.TabIndex = 22;
            label6.Text = "Management";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.Transparent;
            label9.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.FromArgb(179, 187, 204);
            label9.Location = new Point(263, 178);
            label9.Name = "label9";
            label9.Size = new Size(113, 21);
            label9.TabIndex = 25;
            label9.Text = "6 Employees";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.Font = new Font("Arial", 10F);
            label8.ForeColor = Color.FromArgb(179, 187, 204);
            label8.Location = new Point(238, 175);
            label8.Name = "label8";
            label8.Size = new Size(22, 23);
            label8.TabIndex = 24;
            label8.Text = "●";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.FromArgb(179, 187, 204);
            label7.Location = new Point(29, 178);
            label7.Name = "label7";
            label7.Size = new Size(210, 21);
            label7.TabIndex = 23;
            label7.Text = "Cairo ~ Nasr City Branch";
            // 
            // pnlSeparator
            // 
            pnlSeparator.BackColor = Color.FromArgb(230, 230, 230);
            pnlSeparator.Location = new Point(0, 212);
            pnlSeparator.Name = "pnlSeparator";
            pnlSeparator.Size = new Size(907, 1);
            pnlSeparator.TabIndex = 30;
            // 
            // btnTabAll
            // 
            btnTabAll.BackColor = Color.FromArgb(30, 30, 30);
            btnTabAll.FlatAppearance.BorderColor = Color.FromArgb(30, 30, 30);
            btnTabAll.FlatStyle = FlatStyle.Flat;
            btnTabAll.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTabAll.ForeColor = Color.White;
            btnTabAll.Location = new Point(20, 215);
            btnTabAll.Name = "btnTabAll";
            btnTabAll.Size = new Size(82, 41);
            btnTabAll.TabIndex = 31;
            btnTabAll.Text = "All (6)";
            btnTabAll.UseVisualStyleBackColor = false;
            btnTabAll.Click += btnTabAll_Click;
            // 
            // btnTabActive
            // 
            btnTabActive.BackColor = Color.White;
            btnTabActive.FlatAppearance.BorderColor = Color.FromArgb(210, 210, 210);
            btnTabActive.FlatStyle = FlatStyle.Flat;
            btnTabActive.Font = new Font("Segoe UI", 9F);
            btnTabActive.ForeColor = Color.FromArgb(60, 60, 60);
            btnTabActive.Location = new Point(108, 215);
            btnTabActive.Name = "btnTabActive";
            btnTabActive.Size = new Size(98, 41);
            btnTabActive.TabIndex = 32;
            btnTabActive.Text = "Active (4)";
            btnTabActive.UseVisualStyleBackColor = false;
            btnTabActive.Click += btnTabActive_Click;
            // 
            // btnTabSuspended
            // 
            btnTabSuspended.BackColor = Color.White;
            btnTabSuspended.FlatAppearance.BorderColor = Color.FromArgb(210, 210, 210);
            btnTabSuspended.FlatStyle = FlatStyle.Flat;
            btnTabSuspended.Font = new Font("Segoe UI", 9F);
            btnTabSuspended.ForeColor = Color.FromArgb(60, 60, 60);
            btnTabSuspended.Location = new Point(212, 215);
            btnTabSuspended.Name = "btnTabSuspended";
            btnTabSuspended.Size = new Size(128, 41);
            btnTabSuspended.TabIndex = 33;
            btnTabSuspended.Text = "Suspended (2)";
            btnTabSuspended.UseVisualStyleBackColor = false;
            btnTabSuspended.Click += btnTabSuspended_Click;
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.ForeColor = Color.FromArgb(100, 100, 100);
            txtSearch.Location = new Point(20, 262);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search by name, ID or role...";
            txtSearch.Size = new Size(902, 34);
            txtSearch.TabIndex = 34;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeColumns = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(100, 100, 100);
            dataGridViewCellStyle1.Padding = new Padding(10, 0, 0, 0);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(100, 100, 100);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeight = 38;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { colName, colId, colRole, colBranch, colStatus, colAction });
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(40, 40, 40);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(243, 244, 246);
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(40, 40, 40);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle6;
            dataGridView1.GridColor = Color.FromArgb(225, 225, 225);
            dataGridView1.Location = new Point(20, 304);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.RowTemplate.Height = 34;
            dataGridView1.ScrollBars = ScrollBars.None;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(902, 244);
            dataGridView1.TabIndex = 36;
            dataGridView1.CellClick += dataGridView1_CellClick;
            dataGridView1.CellMouseEnter += dataGridView1_CellMouseEnter;
            dataGridView1.CellMouseLeave += dataGridView1_CellMouseLeave;
            dataGridView1.CellPainting += dataGridView1_CellPainting;
            // 
            // colName
            // 
            dataGridViewCellStyle2.Padding = new Padding(10, 0, 0, 0);
            colName.DefaultCellStyle = dataGridViewCellStyle2;
            colName.HeaderText = "Employee";
            colName.MinimumWidth = 8;
            colName.Name = "colName";
            colName.ReadOnly = true;
            colName.SortMode = DataGridViewColumnSortMode.NotSortable;
            colName.Width = 200;
            // 
            // colId
            // 
            dataGridViewCellStyle3.Padding = new Padding(8, 0, 0, 0);
            colId.DefaultCellStyle = dataGridViewCellStyle3;
            colId.HeaderText = "ID";
            colId.MinimumWidth = 8;
            colId.Name = "colId";
            colId.ReadOnly = true;
            colId.SortMode = DataGridViewColumnSortMode.NotSortable;
            colId.Width = 90;
            // 
            // colRole
            // 
            dataGridViewCellStyle4.Padding = new Padding(8, 0, 0, 0);
            colRole.DefaultCellStyle = dataGridViewCellStyle4;
            colRole.HeaderText = "Role";
            colRole.MinimumWidth = 8;
            colRole.Name = "colRole";
            colRole.ReadOnly = true;
            colRole.SortMode = DataGridViewColumnSortMode.NotSortable;
            colRole.Width = 155;
            // 
            // colBranch
            // 
            dataGridViewCellStyle5.Padding = new Padding(8, 0, 0, 0);
            colBranch.DefaultCellStyle = dataGridViewCellStyle5;
            colBranch.HeaderText = "Branch";
            colBranch.MinimumWidth = 8;
            colBranch.Name = "colBranch";
            colBranch.ReadOnly = true;
            colBranch.SortMode = DataGridViewColumnSortMode.NotSortable;
            colBranch.Width = 178;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 8;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            colStatus.SortMode = DataGridViewColumnSortMode.NotSortable;
            colStatus.Width = 150;
            // 
            // colAction
            // 
            colAction.HeaderText = "Action";
            colAction.MinimumWidth = 8;
            colAction.Name = "colAction";
            colAction.ReadOnly = true;
            colAction.SortMode = DataGridViewColumnSortMode.NotSortable;
            colAction.Width = 144;
            // 
            // lblFooter
            // 
            lblFooter.AutoSize = true;
            lblFooter.Font = new Font("Segoe UI", 9F);
            lblFooter.ForeColor = Color.FromArgb(150, 150, 150);
            lblFooter.Location = new Point(20, 555);
            lblFooter.Name = "lblFooter";
            lblFooter.Size = new Size(397, 25);
            lblFooter.TabIndex = 37;
            lblFooter.Text = "Showing 6 employees  ·  4 active  ·  2 suspended";
            // 
            // pnlStatusBar
            // 
            pnlStatusBar.BackColor = Color.FromArgb(245, 245, 245);
            pnlStatusBar.Controls.Add(lblStatus);
            pnlStatusBar.Dock = DockStyle.Bottom;
            pnlStatusBar.Location = new Point(0, 580);
            pnlStatusBar.Name = "pnlStatusBar";
            pnlStatusBar.Size = new Size(934, 30);
            pnlStatusBar.TabIndex = 38;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 9F);
            lblStatus.ForeColor = Color.FromArgb(100, 100, 100);
            lblStatus.Location = new Point(20, 7);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(448, 25);
            lblStatus.TabIndex = 0;
            lblStatus.Text = "Ahmed Hassan  ·  Manager  ·  Cairo — Nasr City Branch";
            // 
            // employeeManagement
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(934, 610);
            Controls.Add(pnlStatusBar);
            Controls.Add(lblFooter);
            Controls.Add(dataGridView1);
            Controls.Add(txtSearch);
            Controls.Add(btnTabSuspended);
            Controls.Add(btnTabActive);
            Controls.Add(btnTabAll);
            Controls.Add(pnlSeparator);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "employeeManagement";
            Text = "Employee Management";
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            pnlStatusBar.ResumeLayout(false);
            pnlStatusBar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox3;
        private PictureBox pictureBox2;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private PictureBox pictureBox1;
        private Panel panel1;
        private Label label5;
        private Label label6;
        private Label label9;
        private Label label8;
        private Label label7;
        private Panel pnlSeparator;
        private Button btnTabAll;
        private Button btnTabActive;
        private Button btnTabSuspended;
        private TextBox txtSearch;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colRole;
        private DataGridViewTextBoxColumn colBranch;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colAction;
        private Label lblFooter;
        private Panel pnlStatusBar;
        private Label lblStatus;
    }
}
