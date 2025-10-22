using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace برنامج_ادارة_الشركة
{
    public partial class FormHome : Form
    {
        SqlQoureSelectDataClass sqlQoureSelect = new SqlQoureSelectDataClass();
        sqlUpdateDataClass sqlUpdateData = new sqlUpdateDataClass();
       
        bool isShow = false;
        public FormHome()
        {
            InitializeComponent();
            
           labelNameAdmin.Text = ModelClass.NameAdmin;
        }
       
        private void موظفين_Click(object sender, EventArgs e)
        {

        }

        // Add Employee قسم الموظفين
        private void btnAddEmployeeForm_Click(object sender, EventArgs e)
        {
            FormAddEmployee formAddEmployee = new FormAddEmployee();
            formAddEmployee.SetBtn(true, true, false);
            formAddEmployee.ShowDialog();

        }
        // Find Employee قسم الموظفين
        private void btnFindEMPVis_Click(object sender, EventArgs e)
        {
            ClearDataGridView();
            ComBoxFindItemsEPY();
            tableLayouFind.Visible = true;
            comboBoxFindEPY.Focus();
           
            i = 0;
            timerHome.Enabled = true;
        }
        private void btnFindEPY_Click(object sender, EventArgs e)
        {
            if (comboBoxFindEPY.Text == string.Empty)
            {
                MessageBox.Show("عذرا حقل البحث فارغ");
                return;
            }
            sqlQoureSelect.SqlSelectDataEPY(comboBoxFindEPY.Text);
            RederShowEPY(true);
            if (!isShow)
            {
                MessageBox.Show("عذرا الاسم غير موجود");
                return;
            }
            i = 0;
            comboBoxFindEPY.Text = string.Empty;
            timerHome.Enabled = true;
        }
        // DataGridView Employee Show & DELET & EDIT قسم الموظفين 
        private void dataGridViewEPM_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dataGridViewEPM.Columns["btnShow"].Index && e.RowIndex >= 0)
            {
                FormAddEmployee employee = new FormAddEmployee();
                employee.ClearText();
                sqlQoureSelect.SqlSelectDataEPY(dataGridViewEPM.CurrentRow.Cells["textNameEPY"].Value.ToString());
                RederShowEPY(false);
                employee.SetBtn(false, false, false);
                employee.SetText(ModelClass.ModelLest[0].ToString(), ModelClass.ModelLest[1].ToString(), ModelClass.ModelLest[2].ToString(), ModelClass.ModelLest[3].ToString(), ModelClass.ModelLest[4].ToString(), ModelClass.ModelLest[5], ModelClass.ModelLest[6].ToString());
                employee.ShowDialog();
            }
            if (e.ColumnIndex == dataGridViewEPM.Columns["btnEdit"].Index && e.RowIndex >= 0 )
            {
                FormAddEmployee employee = new FormAddEmployee();
                employee.ClearText();
                sqlQoureSelect.SqlSelectDataEPY(dataGridViewEPM.CurrentRow.Cells["textNameEPY"].Value.ToString());
                RederShowEPY(false);
                employee.SetBtn(true, false, true);
                employee.SetText(ModelClass.ModelLest[0].ToString(), ModelClass.ModelLest[1].ToString(), ModelClass.ModelLest[2].ToString(), ModelClass.ModelLest[3].ToString(), ModelClass.ModelLest[4].ToString(), ModelClass.ModelLest[5], ModelClass.ModelLest[6].ToString());
                employee.ShowDialog();
            }
        }
        // Show Employee قسم الموظفين
        private void btnShowEPY_Click(object sender, EventArgs e)
        {
            ClearDataGridView();
            sqlQoureSelect.SqlSelectDataEPY();
            RederShowEPY(true);
            if (!isShow)
            {
                MessageBox.Show("عذرا لايوجد موظفين");
            }
            i = 0;
            timerHome.Enabled = true;
        }
        void RederShowEPY(bool Show)
        {
            isShow = false;
            if (Show)
            {
                dataGridViewEPM.ColumnHeadersVisible = true;
                dataGridViewEPM.Rows.Clear();
            }
            SqlDataReader reader = sqlConactionServerAndCreatTabelClass.connect.ExecuteReader();
            while (reader.Read())
            {
                byte[] imgsy = (byte[])reader["IMG_EPY"];
                if (imgsy.Length != 0)
                {
                    isShow = true;
                    if (Show)
                    {
                        dataGridViewEPM.Rows.Add(reader["NAME_EPY"].ToString(), "عرض جميع المعلومات", "تعديل");
                    }
                    ModelClass.ID_EPY = reader["ID_EPY"].ToString();
                    ModelClass.AddList(reader["NAME_EPY"].ToString(), reader["ADRES_EPY"].ToString(), reader["PHONE_EPY"].ToString(), reader["DATA_EPY"].ToString(), reader["TYPE_EPY"].ToString(), (byte[])reader["IMG_EPY"], reader["PASSWORD_EPY"].ToString());
                }

            }
        }
        //Add Items ComboBox Find Employee قسم الموظفين
        void ComBoxFindItemsEPY()
        {
            sqlQoureSelect.SqlSelectDataEPY();
            comboBoxFindEPY.Items.Clear();
            SqlDataReader reader = sqlConactionServerAndCreatTabelClass.connect.ExecuteReader();
            while (reader.Read())
            {
                comboBoxFindEPY.Items.Add(reader["NAME_EPY"]);
            }
        }
        // End Employee قسم الموظفين
        // Add Custumer قسم الزبائن
        private void btnAddCustmerForm_Click(object sender, EventArgs e)
        {
            FormCustumer formCustumer = new FormCustumer();
            formCustumer.SetBtn( true, false);
            formCustumer.ShowDialog();
        }
        // Find Custumer قسم الزبائن
        private void btnFindCTRHome_Click(object sender, EventArgs e)
        {
            ClearDataGridView();
            ComBoxFindItemsCTR();
            tableLayoutFindCTR.Visible = true;
            comboBoxFindCTR.Focus();
            i = 0;
            timerHome.Enabled = true;
        }
        private void btnFindCTR_Click(object sender, EventArgs e)
        {
            if (comboBoxFindCTR.Text == string.Empty)
            {
                MessageBox.Show("عذرا حقل البحث فارغ");
                return;
            }
            sqlQoureSelect.SqlSelectDataCTR(comboBoxFindCTR.Text);
            RederShowCTR(true);
            if (!isShow)
            {
                MessageBox.Show("عذرا الاسم غير موجود");
                return;
            }
            comboBoxFindCTR.Text=string.Empty;
            i = 0;
            timerHome.Enabled = true;
        }
        // DataGridView Custumer Show & DELET & EDIT قسم الزبائن    
        private void dataGridViewCTR_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dataGridViewCTR.Columns["btnShowCTR"].Index && e.RowIndex >= 0)
            {
                FormCustumer formCustumer = new FormCustumer();
                formCustumer.ClearText();
                sqlQoureSelect.SqlSelectDataCTR(dataGridViewCTR.CurrentRow.Cells["NameCTR"].Value.ToString());
                RederShowCTR(false);
                formCustumer.SetBtn(false, false);
                formCustumer.SetText(ModelClass.ModelLest[0].ToString(), ModelClass.ModelLest[1].ToString(), ModelClass.ModelLest[2].ToString(), ModelClass.ModelLest[3].ToString(), ModelClass.ModelLest[4].ToString());
                formCustumer.ShowDialog();
            }
            if (e.ColumnIndex == dataGridViewCTR.Columns["btnEditCTR"].Index && e.RowIndex >= 0)
            {
                FormCustumer formCustumer = new FormCustumer();
                formCustumer.ClearText();
                sqlQoureSelect.SqlSelectDataCTR(dataGridViewCTR.CurrentRow.Cells["NameCTR"].Value.ToString());
                RederShowCTR(false);
                formCustumer.SetBtn(false, true);
                formCustumer.SetText(ModelClass.ModelLest[0].ToString(), ModelClass.ModelLest[1].ToString(), ModelClass.ModelLest[2].ToString(), ModelClass.ModelLest[3].ToString(), ModelClass.ModelLest[4].ToString());
                formCustumer.ShowDialog();
            }
        }
        // Show Custumer قسم الزبائن
        private void btnShwoCTRForm_Click(object sender, EventArgs e)
        {
            ClearDataGridView();
            sqlQoureSelect.SqlSelectDataCTR();
            RederShowCTR(true);
            i = 0;
            timerHome.Enabled = true;
            if (!isShow)
            {
                MessageBox.Show("عذرا لايوجد زبائن");
            }
        }
        void RederShowCTR(bool show)
        {
            isShow = false;
            if (show)
            {
                dataGridViewCTR.ColumnHeadersVisible = true;
                dataGridViewCTR.Rows.Clear();
            }
            SqlDataReader reader = sqlConactionServerAndCreatTabelClass.connect.ExecuteReader();
            while (reader.Read())
            {
                if (show)
                {

                    dataGridViewCTR.Rows.Add(reader["NAME_CUT"].ToString(), "عرض جميع المعلومات", "تعديل");
                }
                isShow = true;
                ModelClass.ID_CTR = reader["ID_CUT"].ToString();
                ModelClass.AddList(reader["NAME_CUT"].ToString(), reader["ADRES_CUT"].ToString(), reader["PHONE_CUT"].ToString(), reader["DATA_CUT"].ToString(), reader["FAMILE_CUT"].ToString());

            }
        }
        //Add Items ComboBox Find Custumer قسم الزبائن
        void ComBoxFindItemsCTR()
        {
            sqlQoureSelect.SqlSelectDataCTR();
            comboBoxFindCTR.Items.Clear();
            SqlDataReader reader = sqlConactionServerAndCreatTabelClass.connect.ExecuteReader();
            while (reader.Read())
            {
                comboBoxFindCTR.Items.Add(reader["NAME_CUT"]);
            }
        }
        // End Custumer قسم الزبائن
        // Add Project قسم المشاريع

        private void btnAddPJTForm_Click(object sender, EventArgs e)
        {
            formProject formProjectOpen = new formProject();
            formProjectOpen.setVisible(true);
            formProjectOpen.ShowDialog();
        }
        // Find Project قسم المشاريع
        private void btnAddFindPJT_Click(object sender, EventArgs e)
        {
            ClearDataGridView();
            tableLayoutPanelPJT.Visible = true;
            dataGridViewPJT.Rows.Clear();
            ComBoxFindItemsPJT();
            comboBoxFindPJT.Focus();
            i = 0;
            timerHome.Enabled = true;

        }
        // 
        private void btnFindPJT_Click(object sender, EventArgs e)
        {
            if (comboBoxFindPJT.Text == string.Empty)
            {
                MessageBox.Show("عذرا حقل البحث فارغ");
                return;
            }
            sqlQoureSelect.SqlSelectDataPJT_From(comboBoxFindPJT.Text);
            RederShowPJT(true);
            if (!isShow)
            {
                MessageBox.Show("عذرا الاسم غير موجود");
                return;
            }
            i = 0;
            comboBoxFindPJT.Text=string.Empty;
            timerHome.Enabled = true;

        }
        // Show Project قسم المشاريع
        // DataGridView Project Show  قسم المشاريع

        private void btnShowPJTForm_Click(object sender, EventArgs e)
        {
            ClearDataGridView();
            sqlQoureSelect.SqlSelectDataPJT_From();
            RederShowPJT(true);
            i = 0;
            timerHome.Enabled = true;
            if (!isShow)
            {
                MessageBox.Show("عذرا لايوجد مشاريع");
                return;
            }
        }
        // DataGridView Project Show  قسم المشاريع
        private void dataGridViewPJT_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dataGridViewPJT.Columns["btnShowPJT"].Index && e.RowIndex >= 0)
            {
               sqlQoureSelect.SqlSelectDataPJT_From(dataGridViewPJT.CurrentRow.Cells["textNamePJT"].Value.ToString());
                RederShowPJT(false);
                RederShowPJT_EMP(ModelClass.ID_PJT);
                formProject formProject = new formProject();
                formProject.Clear();
                formProject.setVisible(false);
                formProject.setText(ModelClass.ModelLest[0].ToString(), ModelClass.ModelLest[1].ToString(), ModelClass.ModelLest[2].ToString(),ModelClass.ModelLestEmployee);
                formProject.ShowDialog();
            }
        }
        // Render Show Project قسم المشاريع
        void RederShowPJT(bool show)
        {
            isShow = false;
            if (show)
            {
                dataGridViewPJT.ColumnHeadersVisible = true;
                dataGridViewPJT.Rows.Clear();
                dataGridViewPJT.Visible = true;
            }
            SqlDataReader reader = sqlConactionServerAndCreatTabelClass.connect.ExecuteReader();
            while (reader.Read())
            {
                if (show)
                {
                    dataGridViewPJT.Rows.Add(reader["NAME_PJT"].ToString(), reader["NAME_CUT"].ToString(), reader["TYPE_PJT"].ToString(),"عرض جميع المعلومات");
                }
                isShow = true;
                ModelClass.ID_PJT = reader["ID_PJT"].ToString();
                ModelClass.AddList(reader["NAME_PJT"].ToString(), reader["NAME_CUT"].ToString(),reader["TYPE_PJT"].ToString());
            }
        }
        // Render Show Employee Project قسم المشاريع
        void RederShowPJT_EMP(string ID)
        {
            
            dataGridViewPJT.Rows.Clear();
            ModelClass.ModelLestEmployee.Clear();
            sqlQoureSelect.SqlSelectDataPJT_EMP(ID);
            SqlDataReader reader = sqlConactionServerAndCreatTabelClass.connect.ExecuteReader();
            while (reader.Read())
            {
                ModelClass.ModelLestEmployee.Add(reader["NAME_EPY"].ToString());
            }
        }
        //Add Items ComboBox Find Project قسم المشاريع
        void ComBoxFindItemsPJT()
        {
            sqlQoureSelect.SqlSelectDataPJT();
            comboBoxFindPJT.Items.Clear();
            SqlDataReader reader = sqlConactionServerAndCreatTabelClass.connect.ExecuteReader();
            while (reader.Read())
            {
                comboBoxFindPJT.Items.Add(reader["NAME_PJT"]);
            }
        }
        // End Project قسم المشاريع
      
        // Add Task قسم المهمات
        private void btnAddNewTask_Click(object sender, EventArgs e)
        {
           FormTask formTask = new FormTask();
            formTask.setVisible(true);
            formTask.ShowDialog();
        }
        // Find Task قسم المهمات
        private void btnFindTaskForm_Click(object sender, EventArgs e)
        {
            ClearDataGridView();
            AddComFindItemsTask();
            tableLayoutPanelTask.Visible = true;
        }
        private void btnFindTask_Click(object sender, EventArgs e)
        {
            if (comboBoxTask.Text == string.Empty)
            {
                MessageBox.Show("عذرا حقل البحث فارغ");
                return;
            }
            sqlQoureSelect.SqlSelectDataTask(comboBoxTask.Text);
            RederTask(0);
            if (!isShow)
            {
                MessageBox.Show("عذرا الاسم غير موجود");
                return;
            }
            
            comboBoxTask.Text = string.Empty;
            i = 0;
        }
        // DataGridView Task Show  قسم المهمات
        void RederTask(int v)
        {
            dataGridViewTask.Rows.Clear();
            isShow =false;
            SqlDataReader dataReader = sqlConactionServerAndCreatTabelClass.connect.ExecuteReader();
            while (dataReader.Read())
            {
                if (v == 0)
                {
                    dataGridViewTask.ColumnHeadersVisible = true;
                    dataGridViewTask.Visible = true;
                    dataGridViewTask.Rows.Add(dataReader["NAME_TASK"].ToString(),  dataReader["NAME_EPY"].ToString(), dataReader["NAME_PJT"].ToString(), dataReader["TYPE_TASK"].ToString(), dataReader["COND_TASK"].ToString());
                }
                else if (v == 1)
                {
                    dataGridViewReports.Rows.Add(dataReader["NAME_TASK"].ToString(),  dataReader["NAME_EPY"].ToString(), dataReader["NAME_PJT"].ToString(), dataReader["TYPE_TASK"].ToString(), dataReader["COND_TASK"].ToString(), dataReader[5]);
                }
                else if (v == 2) 
                {
                    dataGridViewReports.Rows.Add(dataReader[0].ToString(), dataReader[1].ToString());
                }
                isShow = true;
            }
        }
        // Add Items ComboBox Find Task قسم المهمات
        void AddComFindItemsTask()
        {
            comboBoxTask.Items.Clear();
            sqlQoureSelect.SqlSelectDataTask();
            SqlDataReader reader = sqlConactionServerAndCreatTabelClass.connect.ExecuteReader();
            while (reader.Read()) {
                comboBoxTask.Items.Add(reader["NAME_TASK"].ToString());
            }
        }
        // Show Task قسم المهمات
        private void btnShowTask_Click(object sender, EventArgs e)
        {
            ClearDataGridView();
            sqlQoureSelect.SqlSelectDataTask();
            RederTask(0);
            i = 0;
            timerHome.Enabled = true;
            if (!isShow)
            {
                MessageBox.Show("عذرا لايوجد مهمات");
                return;
            }
        }
        // Reports Task قسم المهمات
        private void btnShowReports_Click(object sender, EventArgs e)
        {
            ClearDataGridView();
            tableLayoutFalterTask.Visible = true;
            comAddShow.SelectedIndex = 0;
            btnShowCon_Click(sender, e);
        }
        private void btnShowCon_Click(object sender, EventArgs e)
        {
            AddColumns(0);
            if (comAddShow.Text == "عرض الجميع")
            {
                sqlQoureSelect.SqlSelectDataTask();
                RederTask(1);
            }
            else if (comAddShow.Text == "عرض المهام التي قيد التنفذ")
            {
                sqlQoureSelect.SqlSelectDataEndTask(0);
                RederTask(1);
            }
            else if (comAddShow.Text == "عرض المهام المنتهية")
            {
                sqlQoureSelect.SqlSelectDataEndTask(1);
                RederTask(1);
            }
            else 
            {
                sqlQoureSelect.SqlSelectDataEndTask(2);
                RederTask(1);
            }
            if (!isShow)
            {
                    MessageBox.Show("عذرا لايوجد مهمات");
                    return;
            }
            
        }
        // Add Columns DataGridView Reports Task قسم المهمات
        void AddColumns(int b)
        {
            dataGridViewReports.Columns.Clear();

            if (b == 0)
            {
                dataGridViewReports.Columns.Add("nameTask", "اسم المهمة");
                dataGridViewReports.Columns.Add("NameEMP", "اسم الموظف");
                dataGridViewReports.Columns.Add("NamePJT", "اسم المشروع");
                dataGridViewReports.Columns.Add("TypeTask", "نوع المهمة");
                dataGridViewReports.Columns.Add("mm", "حالة المهمة");
                dataGridViewReports.Columns.Add("DataEnd", "تاريخ تسليم المهمة");
            }
            else 
            { 
                dataGridViewReports.Columns.Add("nameEpy", "اسم الموظف");
                dataGridViewReports.Columns.Add("numberPjt", "عدد مشاريع الموظف ");
            }
            dataGridViewReports.Visible = true;
            dataGridViewReports.Rows.Clear();
            for (int Z = 0; Z <dataGridViewReports.Columns.Count; Z++)
            {
                dataGridViewReports.Columns[Z].Width=200;
            }
            
        }
        // Show Number Project For Employee  قسم المهمات
        private void btnShowNumberPJT_Click(object sender, EventArgs e)
        {
            ClearDataGridView();
            AddColumns(1);
            sqlQoureSelect.SqlSelectDataNumberEPYOnPJT();
            RederTask(2);
            
        }
        // End Task قسم المهمات
        // Edit Name Admin
        private void btnEditNameAdmin_Click(object sender, EventArgs e)
        {
            panelEditNameAdmin.Visible=true;
        }

        private void btnEditNameNewAdmin_Click(object sender, EventArgs e)
        {
            if (textNameAdmin.Text==string.Empty)
            {
                MessageBox.Show("عذرا احد الحقول فارغ", "Messeg", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
           
            sqlUpdateData.UpdatDataHR(textNameAdmin.Text);
            MessageBox.Show("تمت العملية بنجاح", "Messeg", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ModelClass.NameAdmin=labelNameAdmin.Text = textNameAdmin.Text;
            panelEditNameAdmin.Visible = false;
            textNameAdmin.Text = string.Empty;
        }
        // Edit Pass Admin
        private void btnEditPass_Click(object sender, EventArgs e)
        {
            panelPass.Visible=true;
        }

        private void btnEditNewPass_Click(object sender, EventArgs e)
        {
            if (textPass.Text == string.Empty||textPassNew.Text==string.Empty||textPassChekNew.Text==string.Empty)
            {
                MessageBox.Show("عذرا احد الحقول فارغ", "Messeg", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            if (textPass.Text!=ModelClass.PassAdmin)
            {
                MessageBox.Show("كلمة المرور غير صحيحة", "خطأ ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (textPassNew.Text!=textPassChekNew.Text)
            {
                MessageBox.Show("كلمة المرور غير متطابقة", "Messeg", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            if (textPassNew.Text.Length < 8)
            {
                MessageBox.Show("كلمة المرور يجب ان تكون اكثر من 8 حروف", "Messeg", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            sqlUpdateData.UpdatDataHR_Pass(textPassNew.Text);
            MessageBox.Show("تمت العملية بنجاح", "Messeg", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ModelClass.PassAdmin = textPassNew.Text;
            panelPass.Visible = false;
            textPassChekNew.Text = textPassNew.Text = textPass.Text = string.Empty;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        // End Edit Name Admin
        // Size Form
        private void FormHome_Move(object sender, EventArgs e)
        {
            this.Size = new Size(1317, 767);
        }
        private void FormHome_Resize(object sender, EventArgs e)
        {
            this.Size = new Size(1317, 767);
        }
        // Timer
        int i = 0;
        private void timerHome_Tick(object sender, EventArgs e)
        {
            if (i == 400)
            {
                i = 0;
                //
                dataGridViewEPM.Rows.Clear();
                dataGridViewEPM.ColumnHeadersVisible = false;
                tableLayouFind.Visible = tableLayoutFindCTR.Visible = false;
                //
                dataGridViewCTR.Rows.Clear();
                dataGridViewCTR.ColumnHeadersVisible = false;
                tableLayoutFindCTR.Visible = false;
                //
                dataGridViewPJT.Visible = false;
                dataGridViewPJT.Rows.Clear();
                dataGridViewPJT.ColumnHeadersVisible = false;
                tableLayoutPanelPJT.Visible = false;
                //

                timerHome.Enabled = false;
                //
                tableLayoutPanelTask.Visible = false;
                dataGridViewTask.Rows.Clear();
                dataGridViewTask.Visible = false;
                dataGridViewTask.ColumnHeadersVisible = false;
                //
                dataGridViewCommund.Visible = false;
                dataGridViewCommund.Rows.Clear();
            }

            i++;
        }
        // End Timer
        // Clear DataGridView
        void ClearDataGridView()
        {
            i = 0; isShow=false;
            dataGridViewEPM.Rows.Clear();
            dataGridViewEPM.ColumnHeadersVisible = false;
            tableLayouFind.Visible = false;
            //
            dataGridViewCTR.Rows.Clear();
            dataGridViewCTR.ColumnHeadersVisible = false;
            tableLayoutFindCTR.Visible = false;
            //
            dataGridViewPJT.Visible = false;
            dataGridViewPJT.Rows.Clear();
            dataGridViewPJT.ColumnHeadersVisible = false;
            tableLayoutPanelPJT.Visible = false;
            //
            tableLayoutPanelTask.Visible = false;
            dataGridViewTask.Rows.Clear();
            dataGridViewTask.Visible = false;
            dataGridViewTask.ColumnHeadersVisible = false;
            //
            tableLayoutFalterTask.Visible = false;
            dataGridViewReports.Rows.Clear();
            dataGridViewReports.Columns.Clear();
            dataGridViewReports.Visible = false;
            //
            dataGridViewCommund.Visible = false;
            dataGridViewCommund.Rows.Clear();
        }

        private void btnShowComm_Click(object sender, EventArgs e)
        {
            ClearDataGridView();
            dataGridViewCommund.Visible=true;
            sqlQoureSelect.SqlSelectDateComuntTask();
            SqlDataReader reader = sqlConactionServerAndCreatTabelClass.connect.ExecuteReader();
           
            for ( int i =1; reader.Read(); i++)
            {
                ModelClass.ModelLest.Add(reader.GetValue(0).ToString());
                dataGridViewCommund.Rows.Add(i, reader[1].ToString(), reader[2].ToString(), reader[3].ToString(),"عرض العليق");
               
                isShow=true;
            }
            if (!isShow)
            {
                MessageBox.Show("لايوجد تعليقات");
            }
        }
        // End Clear DataGridView
    }
}
