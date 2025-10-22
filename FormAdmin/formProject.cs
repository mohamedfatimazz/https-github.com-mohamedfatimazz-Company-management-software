using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace برنامج_ادارة_الشركة
{
    public partial class formProject : Form
    {
        sqlInsertQuereDataClass sqlInsert = new sqlInsertQuereDataClass();
        SqlQoureSelectDataClass sqlQoureSelectDataClass = new SqlQoureSelectDataClass();
        List<string> listIdEPY = new List<string>();
        object id;
        public formProject()
        {
            InitializeComponent();
        }
        // Add EPY
        private void btnAddEPY_Click(object sender, EventArgs e)
        {
            if (comNameEPY_PJT.Text == string.Empty)
            {
                MessageBox.Show("عذرا احد الحقول فارغ", "Messeg", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            dataGridNameEPY.Rows.Add(comNameEPY_PJT.Text,"تعديل","حذف❎");
            comNameEPY_PJT.Text = string.Empty;
        }
        // Edit And Delet EPY
        private void dataGridNameEPY_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dataGridNameEPY.Columns["btnEdit"].Index && e.RowIndex >= 0)
            {
                DialogResult dialogResult = MessageBox.Show("هل انت متاكد  من امر التعديل", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Stop);
                if (dialogResult == DialogResult.Yes)
                {
                    comNameEPY_PJT.Text = dataGridNameEPY.CurrentRow.Cells["NameEPY"].Value.ToString();

                    dataGridNameEPY.Rows.Remove(dataGridNameEPY.CurrentRow);
                }

            }
            if (e.ColumnIndex == dataGridNameEPY.Columns["btnDelete"].Index && e.RowIndex >= 0)
            {
                DialogResult dialogResul_Delet = MessageBox.Show("هل انت متاكد من امر حذف هذا الموظف من المشروع ", "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Stop);
                if (dialogResul_Delet == DialogResult.Yes)
                {
                    dataGridNameEPY.Rows.Remove(dataGridNameEPY.CurrentRow);
                    MessageBox.Show("تم ازالت الوظف بنجاح", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                }
            }
        }
        // Add New Project
        private void btnAddPJT_Click(object sender, EventArgs e)
        {
            try
            {
                if (textNamePJT.Text == string.Empty || comNameCTR_PJT.Text == string.Empty || comTypePJT.Text == string.Empty || dataGridNameEPY.RowCount == 0)
                {
                    MessageBox.Show("عذرا احد الحقول فارغ", "Messeg", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                sqlInsert.SqlCommand_Fn("IF NOT EXISTS (SELECT 1 FROM TABEL_PJT WHERE NAME_PJT = '" + textNamePJT.Text + "')\t\nBEGIN\t\nSELECT 1\t\n END \t\n ELSE \t\n BEGIN \t\n  SELECT 0 \t\n END\t\n");
                // 
                if (sqlConactionServerAndCreatTabelClass.connect.ExecuteScalar().ToString() == "0")
                {
                    MessageBox.Show("الاسم موجود مسبقا", "Messeg", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (!ReadIdCTR())
                {
                    MessageBox.Show("عذرا اسم العميل غير موجود في قاعدة البيانات", "Messeg", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                
                if (!ReadIdEPY())
                {
                    MessageBox.Show("عذرا اسماء الموظفين غير موجودة في قاعدة البيانات", "Messeg", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                ModelClass.AddList(textNamePJT.Text,id.ToString(), comTypePJT.Text, listIdEPY);
                sqlInsert.InsertDataPJT();
                ReadIdPJT();
                sqlInsert.InsertDateEPY_PJT(id);
                MessageBox.Show("تمت العملية بنجاح", "Messeg", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("هناك خطا ما اثناء اضافة المشروع" + ex, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                throw;
            }

        }
        // Size Form
        private void formProject_Move(object sender, EventArgs e)
        {
            this.Size = new Size(1074, 737);
        }
        
        private void formProject_Resize(object sender, EventArgs e)
        {
            this.Size = new Size(1074, 737);
        }
        // Exit Form
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        // Read Id EPY
        bool ReadIdEPY()
        {
           bool find = false;
            listIdEPY.Clear();

            for (int i = 0; i < dataGridNameEPY.Rows.Count; i++)
            {
                sqlQoureSelectDataClass.SqlSelectDataEPY(dataGridNameEPY.Rows[i].Cells[0].Value.ToString());
                SqlDataReader reader = sqlConactionServerAndCreatTabelClass.connect.ExecuteReader();
                while (reader.Read())
                {
                    listIdEPY.Add(reader["ID_EPY"].ToString());
                    find = true;
                }
                if (!find)
                {
                    return find;
                }
            }
            return find;    
        }
        // Read Id CUT
        bool ReadIdCTR()
        {
            bool find = false;
            id = string.Empty;
            sqlQoureSelectDataClass.SqlSelectDataCTR(comNameCTR_PJT.Text);
            SqlDataReader reader = sqlConactionServerAndCreatTabelClass.connect.ExecuteReader();
            while (reader.Read())
            {
                id = reader["ID_CUT"].ToString();
                find = true;
            }
            return find;
        }
        // Read Id PJT
        void ReadIdPJT()
        {
            id = string.Empty;

            sqlQoureSelectDataClass.SqlSelectDataPJT_GetID(textNamePJT.Text);
            SqlDataReader reader = sqlConactionServerAndCreatTabelClass.connect.ExecuteReader();
            while (reader.Read())
            {
                id = reader["ID_PJT"].ToString();
            }
        }
        // Clear Text
        public void Clear()
        {
            textNamePJT.Text = comNameCTR_PJT.Text = comTypePJT.Text = string.Empty;
            dataGridNameEPY.Rows.Clear();
            comNameEPY_PJT.Items.Clear();
            comNameCTR_PJT.Items.Clear();
        }
        // Set Visible Form
        public void setVisible(bool v)
        {
            if (v)
            {
                comAddItimsCUT();
                comAddItimsEPY();
            }
            btnAddEPY.Visible = v;
            comNameEPY_PJT.Visible = v;
            label4.Visible = v;
            btnAddPJT.Visible = v;
            dataGridNameEPY.Visible = v;
            dataGridViewShowEMP.Visible = !v;
        }
        // Set Text Edit
        public void setText(string NamePJT,string NameCTR,string type,List<object>NameEPY)
        {
            textNamePJT.Text = NamePJT;
            comNameCTR_PJT.Text=NameCTR;
            comTypePJT.Text =type;
            for (int i = 0; i < NameEPY.Count; i++)
            {
                dataGridViewShowEMP.Rows.Add(NameEPY[i]);
            }
        }
        // Add Itims CUT
        void comAddItimsCUT()
        {
            comNameCTR_PJT.Items.Clear();
            sqlQoureSelectDataClass.SqlSelectDataCTR();
            SqlDataReader dataReader =sqlConactionServerAndCreatTabelClass.connect.ExecuteReader();
            while (dataReader.Read()) {
                comNameCTR_PJT.Items.Add(dataReader.GetString(1));
            }
        }
        // Add Itims EPY
        void comAddItimsEPY()
        {
            comNameEPY_PJT.Items.Clear();
            sqlQoureSelectDataClass.SqlSelectDataEPY();
            SqlDataReader sqlData =sqlConactionServerAndCreatTabelClass.connect.ExecuteReader();
            while (sqlData.Read()) { 
                comNameEPY_PJT.Items.Add((string)sqlData.GetString(1));
            }
        }

        private void formProject_Load(object sender, EventArgs e)
        {
            this.Icon = Icon.ExtractAssociatedIcon(AppDomain.CurrentDomain.FriendlyName);
        }
    }
}
