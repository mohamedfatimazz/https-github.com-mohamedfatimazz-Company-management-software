namespace برنامج_ادارة_الشركة
{
    partial class FormCustumer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormCustumer));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnEditCTR = new System.Windows.Forms.Button();
            this.btnDeletCTR = new System.Windows.Forms.Button();
            this.textNameCUT = new System.Windows.Forms.TextBox();
            this.comFamileCUT = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnExitCUT = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dateTimeCUT = new System.Windows.Forms.DateTimePicker();
            this.textAdressCUT = new System.Windows.Forms.TextBox();
            this.textPhoneCUT = new System.Windows.Forms.TextBox();
            this.btnAddNewCUT = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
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
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.777778F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 90.22222F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1009, 542);
            this.tableLayoutPanel1.TabIndex = 3;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.BackColor = System.Drawing.SystemColors.HotTrack;
            this.flowLayoutPanel1.Controls.Add(this.label1);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanel1.Font = new System.Drawing.Font("Tahoma", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.flowLayoutPanel1.ForeColor = System.Drawing.Color.White;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(6, 7);
            this.flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Padding = new System.Windows.Forms.Padding(466, 11, 0, 0);
            this.flowLayoutPanel1.Size = new System.Drawing.Size(997, 42);
            this.flowLayoutPanel1.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(478, 11);
            this.label1.Margin = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(226, 28);
            this.label1.TabIndex = 0;
            this.label1.Text = "برنامج إدارة الشركة";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnEditCTR);
            this.panel1.Controls.Add(this.btnDeletCTR);
            this.panel1.Controls.Add(this.textNameCUT);
            this.panel1.Controls.Add(this.comFamileCUT);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.btnExitCUT);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.dateTimeCUT);
            this.panel1.Controls.Add(this.textAdressCUT);
            this.panel1.Controls.Add(this.textPhoneCUT);
            this.panel1.Controls.Add(this.btnAddNewCUT);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(6, 59);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.panel1.Name = "panel1";
            this.panel1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.panel1.Size = new System.Drawing.Size(997, 478);
            this.panel1.TabIndex = 2;
            // 
            // btnEditCTR
            // 
            this.btnEditCTR.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnEditCTR.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditCTR.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnEditCTR.Location = new System.Drawing.Point(347, 307);
            this.btnEditCTR.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnEditCTR.Name = "btnEditCTR";
            this.btnEditCTR.Size = new System.Drawing.Size(350, 37);
            this.btnEditCTR.TabIndex = 30;
            this.btnEditCTR.Text = "تعديل";
            this.btnEditCTR.UseVisualStyleBackColor = false;
            this.btnEditCTR.Click += new System.EventHandler(this.btnEditCTR_Click);
            // 
            // btnDeletCTR
            // 
            this.btnDeletCTR.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnDeletCTR.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeletCTR.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnDeletCTR.Location = new System.Drawing.Point(530, 307);
            this.btnDeletCTR.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnDeletCTR.Name = "btnDeletCTR";
            this.btnDeletCTR.Size = new System.Drawing.Size(167, 37);
            this.btnDeletCTR.TabIndex = 29;
            this.btnDeletCTR.Text = " حذف";
            this.btnDeletCTR.UseVisualStyleBackColor = false;
            this.btnDeletCTR.Visible = false;
            // 
            // textNameCUT
            // 
            this.textNameCUT.Location = new System.Drawing.Point(348, 76);
            this.textNameCUT.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.textNameCUT.Name = "textNameCUT";
            this.textNameCUT.Size = new System.Drawing.Size(349, 25);
            this.textNameCUT.TabIndex = 28;
            // 
            // comFamileCUT
            // 
            this.comFamileCUT.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comFamileCUT.FormattingEnabled = true;
            this.comFamileCUT.Items.AddRange(new object[] {
            "ذكر",
            "انثى"});
            this.comFamileCUT.Location = new System.Drawing.Point(348, 207);
            this.comFamileCUT.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.comFamileCUT.Name = "comFamileCUT";
            this.comFamileCUT.Size = new System.Drawing.Size(349, 25);
            this.comFamileCUT.TabIndex = 27;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(736, 110);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(62, 25);
            this.label6.TabIndex = 26;
            this.label6.Text = "المدينة";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(736, 176);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(104, 25);
            this.label5.TabIndex = 25;
            this.label5.Text = "تاريخ الميلاد";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(736, 209);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(61, 25);
            this.label4.TabIndex = 24;
            this.label4.Text = "الجنس";
            // 
            // btnExitCUT
            // 
            this.btnExitCUT.BackColor = System.Drawing.Color.Crimson;
            this.btnExitCUT.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExitCUT.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnExitCUT.Location = new System.Drawing.Point(97, 437);
            this.btnExitCUT.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnExitCUT.Name = "btnExitCUT";
            this.btnExitCUT.Size = new System.Drawing.Size(822, 40);
            this.btnExitCUT.TabIndex = 15;
            this.btnExitCUT.Text = "رجوع";
            this.btnExitCUT.UseVisualStyleBackColor = false;
            this.btnExitCUT.Click += new System.EventHandler(this.btnExitCUT_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(736, 76);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 25);
            this.label2.TabIndex = 18;
            this.label2.Text = "الاسم";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(736, 144);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(60, 25);
            this.label3.TabIndex = 19;
            this.label3.Text = "الهاتف";
            // 
            // dateTimeCUT
            // 
            this.dateTimeCUT.Location = new System.Drawing.Point(348, 175);
            this.dateTimeCUT.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dateTimeCUT.Name = "dateTimeCUT";
            this.dateTimeCUT.RightToLeftLayout = true;
            this.dateTimeCUT.Size = new System.Drawing.Size(349, 25);
            this.dateTimeCUT.TabIndex = 23;
            // 
            // textAdressCUT
            // 
            this.textAdressCUT.Location = new System.Drawing.Point(348, 110);
            this.textAdressCUT.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.textAdressCUT.Name = "textAdressCUT";
            this.textAdressCUT.Size = new System.Drawing.Size(349, 25);
            this.textAdressCUT.TabIndex = 22;
            // 
            // textPhoneCUT
            // 
            this.textPhoneCUT.Location = new System.Drawing.Point(348, 142);
            this.textPhoneCUT.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.textPhoneCUT.Name = "textPhoneCUT";
            this.textPhoneCUT.Size = new System.Drawing.Size(349, 25);
            this.textPhoneCUT.TabIndex = 20;
            // 
            // btnAddNewCUT
            // 
            this.btnAddNewCUT.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnAddNewCUT.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddNewCUT.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnAddNewCUT.Location = new System.Drawing.Point(348, 274);
            this.btnAddNewCUT.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnAddNewCUT.Name = "btnAddNewCUT";
            this.btnAddNewCUT.Size = new System.Drawing.Size(350, 37);
            this.btnAddNewCUT.TabIndex = 16;
            this.btnAddNewCUT.Text = " اضافة ➕";
            this.btnAddNewCUT.UseVisualStyleBackColor = false;
            this.btnAddNewCUT.Click += new System.EventHandler(this.btnAddNewCUT_Click);
            // 
            // FormCustumer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AntiqueWhite;
            this.ClientSize = new System.Drawing.Size(1009, 542);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MaximizeBox = false;
            this.Name = "FormCustumer";
            this.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "قسم الزبون";
            this.Move += new System.EventHandler(this.FormCustumer_Move);
            this.Resize += new System.EventHandler(this.FormCustumer_Resize);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.flowLayoutPanel1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox comFamileCUT;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnExitCUT;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dateTimeCUT;
        private System.Windows.Forms.TextBox textAdressCUT;
        private System.Windows.Forms.TextBox textPhoneCUT;
        private System.Windows.Forms.Button btnAddNewCUT;
        private System.Windows.Forms.TextBox textNameCUT;
        private System.Windows.Forms.Button btnEditCTR;
        private System.Windows.Forms.Button btnDeletCTR;
    }
}