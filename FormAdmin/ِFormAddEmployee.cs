using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace برنامج_ادارة_الشركة
{ 
    public partial class FormAddEmployee : Form
    {
        sqlInsertQuereDataClass sqlInsert = new sqlInsertQuereDataClass();
        sqlUpdateDataClass sqlUpdateData = new sqlUpdateDataClass();
        sqlDeletQuereClass sqlDeletQuere = new sqlDeletQuereClass();
        MemoryStream memoryStream;
        public FormAddEmployee()
        {
            InitializeComponent();
        }

        private void btnExitEPY_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        // Add New Employee
        private void btnAddNewEPY_Click(object sender, EventArgs e)
        {
            memoryStream = new MemoryStream();
            try
            {
                if (textNameEPY.Text == string.Empty || textAdressEPY.Text == string.Empty || textPhoneEPY.Text == string.Empty || comTypeEPY.Text == string.Empty|| textPassword.Text ==string.Empty|| textChekPasswprd.Text==string.Empty)
                {
                    MessageBox.Show("عذرا احد الحقول فارغ", "Messeg", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                if (picImg.Image == null)
                {
                    MessageBox.Show("عذرا يجب اضافة صورة للموظف", "Messeg", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                if (picImg.Image != null)
                {

                    picImg.Image.Save(memoryStream, picImg.Image.RawFormat);
                }
                if (textPassword.Text != textChekPasswprd.Text)
                {
                    MessageBox.Show("كلمة المرور غير متطابقة", "Messeg", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                if (textPassword.Text.Length < 8)
                {
                    MessageBox.Show("كلمة المرور يجب ان تكون اكثر من 8 حروف", "Messeg", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                //not repeat name employee
                sqlInsert.SqlCommand_Fn("IF NOT EXISTS (SELECT 1 FROM TABEL_EPY WHERE NAME_EPY = '"+textNameEPY.Text+ "')\t\nBEGIN\t\nSELECT 1\t\n END \t\n ELSE \t\n BEGIN \t\n  SELECT 0 \t\n END\t\n");
                if (sqlConactionServerAndCreatTabelClass.connect.ExecuteScalar().ToString()== "0")
                {
                    MessageBox.Show("الاسم موجود مسبقا", "Messeg", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                ModelClass.AddList(textNameEPY.Text, textAdressEPY.Text, textPhoneEPY.Text, dateTimeEPY.Text.ToString(), comTypeEPY.Text, memoryStream.ToArray(), textPassword.Text);
                sqlInsert.InsrtDataEPY();
                MessageBox.Show("تمت العملية بنجاح", "Messeg", MessageBoxButtons.OK, MessageBoxIcon.Information);
               ClearText();
            }
            catch (Exception ex)
            {
                string Error = "هناك خطا ما اثناء اضافة الموظف"+ex;
                MessageBox.Show(Error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
         

        }
        // Edit Employee
        private void btnEditEPY_Click(object sender, EventArgs e)
        {
            memoryStream = new MemoryStream();
            if (textNameEPY.Text == string.Empty || textAdressEPY.Text == string.Empty || textPhoneEPY.Text == string.Empty || comTypeEPY.Text == string.Empty || picImg.Image == null|| textPassword.Text == string.Empty || textChekPasswprd.Text == string.Empty)
            {
                MessageBox.Show("عذرا احد الحقول فارغ", "Messeg", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            if (picImg.Image != null)
            {

                picImg.Image.Save(memoryStream, picImg.Image.RawFormat);
            }
            if (textPassword.Text != textChekPasswprd.Text)
            {
                MessageBox.Show("كلمة المرور غير متطابقة", "Messeg", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            if (textPassword.Text.Length < 8)
            {
                MessageBox.Show("كلمة المرور يجب ان تكون اكثر من 8 حروف", "Messeg", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            DialogResult dialogResult = MessageBox.Show("هل انت متاكد من هذه العملية", "رسالة تاكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult != DialogResult.Yes)
            {
                return;
            }
            ModelClass.AddList(textNameEPY.Text, textAdressEPY.Text, textPhoneEPY.Text, dateTimeEPY.Text.ToString(), comTypeEPY.Text, memoryStream.ToArray(),textPassword.Text);
            sqlUpdateData.UpdatDataEPY();
            MessageBox.Show("تمت العملية بنجاح", "Messeg", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearText();
        }
        // Delete Employee
        private void btnDeletEPM_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("هل انت متاكد من هذه العملية", "رسالة تاكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Stop);
            if (dialogResult != DialogResult.Yes)
            {
                return;
            }
            sqlDeletQuere.DeletDataEPY();
            MessageBox.Show("تمت العملية بنجاح", "Messeg", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearText();
        }
        // Add IMG Employee
        private void btnAddImg_Click(object sender, EventArgs e)
        {
            OpenFileDialog fileDialog = new OpenFileDialog();
            fileDialog.Filter = "imges|*.jpg;*png;*.jpeg;*.gif;*bmp;";
            fileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
            if (fileDialog.ShowDialog() == DialogResult.OK)
            {
                picImg.Image = Image.FromFile(fileDialog.FileName);

            }
            if (picImg.Image != null)
            {
                btnDeleteImg.Visible = true;
            }
        }
        //Delete IMG Employee
        private void btnDeleteImg_Click(object sender, EventArgs e)
        {
            picImg.Image = null;
            btnDeleteImg.Visible = false;
        }
        //Size Form
        private void FormAddEmployee_Move(object sender, EventArgs e)
        {
            this.Size = new Size(1079, 671);
        }

        private void FormAddEmployee_Resize(object sender, EventArgs e)
        {
            this.Size = new Size(1079, 671);
        }
        //btn Add Edit Delet Visible
        public void SetBtn(bool btnImg,bool btnAdd,bool btnET_DT)
        {
            btnAddImg.Visible = btnDeleteImg.Visible = btnImg;
            btnAddNewEPY.Visible = btnAdd;
            btnEditEPY.Visible = btnDeletEPM.Visible = btnET_DT;
        }
        // Set Text Box And PicBox
        public void SetText(string name, string adress, string phone, string date, string type, object img,string passwprd)
        {
            textNameEPY.Text = name;
            textAdressEPY.Text = adress;
            textPhoneEPY.Text = phone;
            dateTimeEPY.Text = date;
            comTypeEPY.Text = type;
            textPassword.Text=textChekPasswprd.Text = passwprd;
            byte[] svImg = (byte[])img;
            if (svImg.Length != 0)
            {
                memoryStream = new MemoryStream(svImg);
                picImg.Image = Image.FromStream(memoryStream);
            }
        }
        // Clear Text Box And PicBox
        public void ClearText()
        {
            textNameEPY.Text = textAdressEPY.Text = textPhoneEPY.Text = comTypeEPY.Text =textPassword.Text=textChekPasswprd.Text= string.Empty;
            picImg.Image = null;

        }

        private void FormAddEmployee_Load(object sender, EventArgs e)
        {
            this.Icon = Icon.ExtractAssociatedIcon(AppDomain.CurrentDomain.FriendlyName);
        }
    }
}
