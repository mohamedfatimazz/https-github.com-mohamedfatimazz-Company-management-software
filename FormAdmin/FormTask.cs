using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace برنامج_ادارة_الشركة
{
    public partial class FormTask : Form
    {
        sqlInsertQuereDataClass sqlInsert = new sqlInsertQuereDataClass();
        SqlQoureSelectDataClass sqlQoureSelectDataClass = new SqlQoureSelectDataClass();
        public FormTask()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAddNewTask_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBoxCo.Text== "منجز")
                {

                    MessageBox.Show("عذرالايمكن انهاء المهمة عند الأضافة ", "Messeg", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                
                if (textNameTask.Text == string.Empty || comNameEMY.Text == string.Empty || comNamePJT.Text == string.Empty || comTypeTask.Text == string.Empty)
                {
                    MessageBox.Show("عذرا احد الحقول فارغ", "Messeg", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                // Check Name Custumer
                sqlInsert.SqlCommand_Fn("IF NOT EXISTS (SELECT 1 FROM TABEL_TASK WHERE NAME_TASK = '" + textNameTask.Text + "')\t\nBEGIN\t\nSELECT 1\t\n END \t\n ELSE \t\n BEGIN \t\n  SELECT 0 \t\n END\t\n");
                // 
                if (sqlConactionServerAndCreatTabelClass.connect.ExecuteScalar().ToString() == "0")
                {
                    MessageBox.Show("الاسم موجود مسبقا", "Messeg", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (dateTimeEndTask.Value.Date <= DateTime.Now)
                {
                    MessageBox.Show("عذرا تاريخ الانتهاء يجب ان يكون بعد تاريخ اليوم", "Messeg", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                ReadIdEPY();
                ReadIdPJT();
                ModelClass.AddList(textNameTask.Text, ModelClass.ID_PJT.ToString(), ModelClass.ID_EPY.ToString(), comTypeTask.Text,dateTimeEndTask.Value.Date,comboBoxCo.Text);
                sqlInsert.InsertDateTask();
                MessageBox.Show("تمت العملية بنجاح", "Messeg", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("\t\n هناك خطاء ما اثناء اضافة العميل" + ex, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
           
        }
        void Clear()
        {
            textNameTask.Text = string.Empty;
            comNameEMY.Text = string.Empty;
            comNamePJT.Text = string.Empty;
            comTypeTask.Text = string.Empty;
        }
        public void setVisible(bool v)
        {
            if (v)
            {
                comAddItimsEPY();
                comAddItimsPJT();
            }
            btnAddNewTask.Visible = v;
        }
        void comAddItimsPJT()
        {
            comNamePJT.Items.Clear();
            sqlQoureSelectDataClass.SqlSelectDataPJT();
            SqlDataReader sqlData = sqlConactionServerAndCreatTabelClass.connect.ExecuteReader();
            while (sqlData.Read())
            {
                comNamePJT.Items.Add(  sqlData.GetString(1).ToString());
            }
        }
        void comAddItimsEPY()
        {
            comNameEMY.Items.Clear();
            sqlQoureSelectDataClass.SqlSelectDataEPY();
            SqlDataReader sqlData = sqlConactionServerAndCreatTabelClass.connect.ExecuteReader();
            while (sqlData.Read())
            {
                comNameEMY.Items.Add((string)sqlData.GetString(1));
            }
        }
        void ReadIdPJT()
        {
            sqlQoureSelectDataClass.SqlSelectDataPJT_GetID(comNamePJT.Text);
            SqlDataReader reader = sqlConactionServerAndCreatTabelClass.connect.ExecuteReader();
            while (reader.Read())
            {
                ModelClass.ID_PJT = reader["ID_PJT"].ToString();
            }
            reader.Close();
        }
        void ReadIdEPY()
        {
            sqlQoureSelectDataClass.SqlSelectDataEPY(comNameEMY.Text);
            SqlDataReader reader = sqlConactionServerAndCreatTabelClass.connect.ExecuteReader();
            while (reader.Read())
            {
                ModelClass.ID_EPY = reader["ID_EPY"].ToString();
            }
            reader.Close();
        }

        private void FormTask_Load(object sender, EventArgs e)
        {
            this.Icon = Icon.ExtractAssociatedIcon(AppDomain.CurrentDomain.FriendlyName);
        }

        private void FormTask_Move(object sender, EventArgs e)
        {
            this.Size = new Size(1105, 650);
        }

        private void FormTask_Resize(object sender, EventArgs e)
        {
            this.Size = new Size(1105, 650);
        }
    }
}
