using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using برنامج_ادارة_الشركة.Sql;

namespace برنامج_ادارة_الشركة.FormEmplyee
{
    public partial class FormEmployee : Form
    {
        SqlQoureSelectDataClass sqlQoureSelect = new SqlSelectDataFormEPYClass();
        bool Show;
        public FormEmployee()
        {
            InitializeComponent();
            addPr();
        }
        // Add profile picture and name
        void addPr()
        {
            labelName.Text = ModelClass.NameAdmin+": اهلا وسهلا " ;
            labelNameAdmin.Text = ModelClass.NameAdmin;
            if (ModelClass.m.Length != 0)
            {
                MemoryStream memoryStream = new MemoryStream(ModelClass.m);
                pictureBox1.Image = Image.FromStream(memoryStream);
            }
        }
        // Show reports task
        private void btnShowReportsTask_Click(object sender, EventArgs e)
        {
            Clear();
            timer1.Start();
            sqlQoureSelect.SqlSelectDataTask();
            SqlDataReader reader = sqlConactionServerAndCreatTabelClass.connect.ExecuteReader();
            while (reader.Read()) {
                dataGridViewReports.Rows.Add(reader["NAME_TASK"].ToString(),reader["TYPE_TASK"].ToString(), reader["NAME_PJT"].ToString(), reader["DATE_END"].ToString(),"عرض التفاصيل" );
                Show=true;
            }
            if (!Show)
            {
                MessageBox.Show("عذرا لايوجد مهمات");
                return;
            }
                dataGridViewReports.Visible=true;
        }
       
        // Show task details
        private void dataGridViewReports_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dataGridViewReports.Columns["btnShowTask"].Index && e.RowIndex >= 0)
            {
                sqlQoureSelect.SqlSelectDataTask(dataGridViewReports.CurrentRow.Cells["ColumnName"].Value.ToString());
                SqlDataReader reader = sqlConactionServerAndCreatTabelClass.connect.ExecuteReader();
                while (reader.Read())
                {
                    ModelClass.ID_Task = reader["ID_TASK"].ToString();
                    ModelClass.AddList(reader["NAME_TASK"].ToString(), reader["TYPE_TASK"].ToString(), reader["NAME_PJT"].ToString(),reader["DATE_END"].ToString(),"");
                }
               FormShowTask showTask = new FormShowTask();
                showTask.ShowDialog();
            }
        }
        // Refresh task after close form show task
        public void RefreshTask(object sender, EventArgs e)
        {
            btnShowReportsTask_Click(sender, e);

        }
        // Show number of projects
        private void btnShowNumberPJT_Click(object sender, EventArgs e)
        {
            Clear();
            sqlQoureSelect.SqlSelectDataPJT_EMP(ModelClass.ID_EPY);
            SqlDataReader reader = sqlConactionServerAndCreatTabelClass.connect.ExecuteReader();
            while (reader.Read())
            {
                dataGridViewShowPJT.Rows.Add(reader["NAME_PJT"].ToString(),reader["TYPE_PJT"].ToString());
                Show= true;
            }
            if (!Show)
            {
                MessageBox.Show("عذرا لايوجد مشاريع"); 
                return;
            }
            dataGridViewShowPJT.Visible = true;
        } 
        int i = 0;
        // Timer to hide datagridviews
        private void timer1_Tick(object sender, EventArgs e)
        {
            i++;
            if (i == 400)
            {
                dataGridViewReports.Visible = false;
                dataGridViewShowPJT.Visible = false;
                timer1.Stop();
                i= 0;
            }
        }
        // Clear datagridviews
        void Clear()
        {
            dataGridViewReports.Rows.Clear();
            dataGridViewShowPJT.Rows.Clear();
            dataGridViewReports.Visible = false;
            dataGridViewShowPJT.Visible = false;
            i = 0;
            Show= false;
        }
        // Exit form
        private void btnExit_Click(object sender, EventArgs e)
        {
           this.Close();
        }
        // Keep form size fixed
        private void FormEmployee_Resize(object sender, EventArgs e)
        {
            this.Size = new Size(1306, 625);
        }
        private void FormEmployee_Move(object sender, EventArgs e)
        {
            this.Size = new Size(1306, 625);
        }
    }
}
