namespace برنامج_ادارة_الشركة
{
    partial class formProject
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(formProject));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dataGridViewShowEMP = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.comTypePJT = new System.Windows.Forms.ComboBox();
            this.dataGridNameEPY = new System.Windows.Forms.DataGridView();
            this.NameEPY = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnEdit = new System.Windows.Forms.DataGridViewButtonColumn();
            this.btnDelete = new System.Windows.Forms.DataGridViewButtonColumn();
            this.label7 = new System.Windows.Forms.Label();
            this.btnAddPJT = new System.Windows.Forms.Button();
            this.comNameCTR_PJT = new System.Windows.Forms.ComboBox();
            this.comNameEPY_PJT = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.textNamePJT = new System.Windows.Forms.TextBox();
            this.btnAddEPY = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewShowEMP)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridNameEPY)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Outset;
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.flowLayoutPanel1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(4);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.364975F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 92.63503F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1056, 690);
            this.tableLayoutPanel1.TabIndex = 3;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.BackColor = System.Drawing.SystemColors.HotTrack;
            this.flowLayoutPanel1.Controls.Add(this.label1);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanel1.Font = new System.Drawing.Font("Tahoma", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.flowLayoutPanel1.ForeColor = System.Drawing.Color.White;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(6, 6);
            this.flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(4);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Padding = new System.Windows.Forms.Padding(467, 6, 0, 0);
            this.flowLayoutPanel1.Size = new System.Drawing.Size(1044, 42);
            this.flowLayoutPanel1.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(468, 6);
            this.label1.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(226, 28);
            this.label1.TabIndex = 0;
            this.label1.Text = "برنامج إدارة الشركة";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dataGridViewShowEMP);
            this.panel1.Controls.Add(this.comTypePJT);
            this.panel1.Controls.Add(this.dataGridNameEPY);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.btnAddPJT);
            this.panel1.Controls.Add(this.comNameCTR_PJT);
            this.panel1.Controls.Add(this.comNameEPY_PJT);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.btnExit);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.textNamePJT);
            this.panel1.Controls.Add(this.btnAddEPY);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(6, 57);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.panel1.Name = "panel1";
            this.panel1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.panel1.Size = new System.Drawing.Size(1044, 628);
            this.panel1.TabIndex = 2;
            // 
            // dataGridViewShowEMP
            // 
            this.dataGridViewShowEMP.AllowUserToAddRows = false;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dataGridViewShowEMP.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridViewShowEMP.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewShowEMP.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewShowEMP.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1});
            this.dataGridViewShowEMP.Location = new System.Drawing.Point(257, 256);
            this.dataGridViewShowEMP.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dataGridViewShowEMP.Name = "dataGridViewShowEMP";
            this.dataGridViewShowEMP.ReadOnly = true;
            this.dataGridViewShowEMP.RowHeadersWidth = 25;
            this.dataGridViewShowEMP.RowTemplate.Height = 26;
            this.dataGridViewShowEMP.Size = new System.Drawing.Size(579, 248);
            this.dataGridViewShowEMP.TabIndex = 37;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dataGridViewTextBoxColumn1.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridViewTextBoxColumn1.FillWeight = 300F;
            this.dataGridViewTextBoxColumn1.HeaderText = "اسم الموظف";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.Width = 300;
            // 
            // comTypePJT
            // 
            this.comTypePJT.FormattingEnabled = true;
            this.comTypePJT.Items.AddRange(new object[] {
            "Mobail APP",
            "Desk Top Windos Form",
            "Web App",
            "Word Press"});
            this.comTypePJT.Location = new System.Drawing.Point(344, 129);
            this.comTypePJT.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.comTypePJT.Name = "comTypePJT";
            this.comTypePJT.Size = new System.Drawing.Size(349, 26);
            this.comTypePJT.TabIndex = 36;
            // 
            // dataGridNameEPY
            // 
            this.dataGridNameEPY.AllowUserToAddRows = false;
            this.dataGridNameEPY.BackgroundColor = System.Drawing.Color.White;
            this.dataGridNameEPY.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridNameEPY.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.NameEPY,
            this.btnEdit,
            this.btnDelete});
            this.dataGridNameEPY.Location = new System.Drawing.Point(167, 256);
            this.dataGridNameEPY.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dataGridNameEPY.Name = "dataGridNameEPY";
            this.dataGridNameEPY.ReadOnly = true;
            this.dataGridNameEPY.RowHeadersWidth = 51;
            this.dataGridNameEPY.RowTemplate.Height = 26;
            this.dataGridNameEPY.Size = new System.Drawing.Size(711, 248);
            this.dataGridNameEPY.TabIndex = 35;
            this.dataGridNameEPY.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridNameEPY_CellContentClick);
            // 
            // NameEPY
            // 
            this.NameEPY.FillWeight = 200F;
            this.NameEPY.HeaderText = "اسم الموظف";
            this.NameEPY.MinimumWidth = 6;
            this.NameEPY.Name = "NameEPY";
            this.NameEPY.ReadOnly = true;
            this.NameEPY.Width = 200;
            // 
            // btnEdit
            // 
            this.btnEdit.HeaderText = "";
            this.btnEdit.MinimumWidth = 6;
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.ReadOnly = true;
            this.btnEdit.Width = 125;
            // 
            // btnDelete
            // 
            this.btnDelete.HeaderText = "";
            this.btnDelete.MinimumWidth = 6;
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.ReadOnly = true;
            this.btnDelete.Width = 125;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(719, 126);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(106, 22);
            this.label7.TabIndex = 34;
            this.label7.Text = "نوع المشروع";
            // 
            // btnAddPJT
            // 
            this.btnAddPJT.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnAddPJT.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddPJT.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnAddPJT.Location = new System.Drawing.Point(171, 557);
            this.btnAddPJT.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnAddPJT.Name = "btnAddPJT";
            this.btnAddPJT.Size = new System.Drawing.Size(307, 45);
            this.btnAddPJT.TabIndex = 32;
            this.btnAddPJT.Text = " اضافة ➕";
            this.btnAddPJT.UseVisualStyleBackColor = false;
            this.btnAddPJT.Click += new System.EventHandler(this.btnAddPJT_Click);
            // 
            // comNameCTR_PJT
            // 
            this.comNameCTR_PJT.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.comNameCTR_PJT.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.comNameCTR_PJT.FormattingEnabled = true;
            this.comNameCTR_PJT.Location = new System.Drawing.Point(344, 94);
            this.comNameCTR_PJT.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.comNameCTR_PJT.Name = "comNameCTR_PJT";
            this.comNameCTR_PJT.Size = new System.Drawing.Size(349, 26);
            this.comNameCTR_PJT.TabIndex = 28;
            // 
            // comNameEPY_PJT
            // 
            this.comNameEPY_PJT.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.comNameEPY_PJT.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.comNameEPY_PJT.FormattingEnabled = true;
            this.comNameEPY_PJT.Location = new System.Drawing.Point(344, 216);
            this.comNameEPY_PJT.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.comNameEPY_PJT.Name = "comNameEPY_PJT";
            this.comNameEPY_PJT.Size = new System.Drawing.Size(349, 26);
            this.comNameEPY_PJT.TabIndex = 27;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(719, 60);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(116, 22);
            this.label6.TabIndex = 26;
            this.label6.Text = "اسم المشروع";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(719, 213);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(106, 22);
            this.label4.TabIndex = 24;
            this.label4.Text = "اسم الموظف";
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.Crimson;
            this.btnExit.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnExit.Location = new System.Drawing.Point(620, 557);
            this.btnExit.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(257, 45);
            this.btnExit.TabIndex = 15;
            this.btnExit.Text = "رجوع";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(724, 94);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(92, 22);
            this.label3.TabIndex = 19;
            this.label3.Text = "اسم الزبون";
            // 
            // textNamePJT
            // 
            this.textNamePJT.Location = new System.Drawing.Point(344, 61);
            this.textNamePJT.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.textNamePJT.Name = "textNamePJT";
            this.textNamePJT.Size = new System.Drawing.Size(349, 26);
            this.textNamePJT.TabIndex = 22;
            // 
            // btnAddEPY
            // 
            this.btnAddEPY.BackColor = System.Drawing.Color.Green;
            this.btnAddEPY.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddEPY.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnAddEPY.Location = new System.Drawing.Point(171, 213);
            this.btnAddEPY.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnAddEPY.Name = "btnAddEPY";
            this.btnAddEPY.Size = new System.Drawing.Size(152, 37);
            this.btnAddEPY.TabIndex = 16;
            this.btnAddEPY.Text = " اختيار ➕";
            this.btnAddEPY.UseVisualStyleBackColor = false;
            this.btnAddEPY.Click += new System.EventHandler(this.btnAddEPY_Click);
            // 
            // formProject
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AntiqueWhite;
            this.ClientSize = new System.Drawing.Size(1056, 690);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MaximizeBox = false;
            this.Name = "formProject";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "قسم المشاريع ";
            this.Move += new System.EventHandler(this.formProject_Move);
            this.Resize += new System.EventHandler(this.formProject_Resize);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.flowLayoutPanel1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewShowEMP)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridNameEPY)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox comNameEPY_PJT;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textNamePJT;
        private System.Windows.Forms.Button btnAddEPY;
        private System.Windows.Forms.ComboBox comNameCTR_PJT;
        private System.Windows.Forms.Button btnAddPJT;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DataGridView dataGridNameEPY;
        private System.Windows.Forms.ComboBox comTypePJT;
        private System.Windows.Forms.DataGridViewTextBoxColumn NameEPY;
        private System.Windows.Forms.DataGridViewButtonColumn btnEdit;
        private System.Windows.Forms.DataGridViewButtonColumn btnDelete;
        private System.Windows.Forms.DataGridView dataGridViewShowEMP;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
    }
}