using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace برنامج_ادارة_الشركة
{
    public partial class FormCustumer : Form
    {
        sqlInsertQuereDataClass sqlInsert = new sqlInsertQuereDataClass();
        sqlUpdateDataClass sqlUpdate = new sqlUpdateDataClass();
        sqlDeletQuereClass sqlDelet = new sqlDeletQuereClass();
        public FormCustumer()
        {
            InitializeComponent();
        }
        // Close Custumer قسم العملاء
        private void btnExitCUT_Click(object sender, EventArgs e)
        {
            
            this.Close();
        }
        // Add Custumer قسم العملاء
        private void btnAddNewCUT_Click(object sender, EventArgs e)
        {
            try
            {
                if (textNameCUT.Text == string.Empty || textAdressCUT.Text == string.Empty || textPhoneCUT.Text == string.Empty || dateTimeCUT.Text == string.Empty || comFamileCUT.Text == string.Empty)
                {
                    MessageBox.Show("عذرا احد الحقول فارغ", "Messeg", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                // Check Name Custumer
                sqlInsert.SqlCommand_Fn("IF NOT EXISTS (SELECT 1 FROM TABEL_CUT WHERE NAME_CUT = '" + textNameCUT.Text + "')\t\nBEGIN\t\nSELECT 1\t\n END \t\n ELSE \t\n BEGIN \t\n  SELECT 0 \t\n END\t\n");
                // 
                if (sqlConactionServerAndCreatTabelClass.connect.ExecuteScalar().ToString() == "0")
                {
                    MessageBox.Show("الاسم موجود مسبقا", "Messeg", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                // Add List Custumer
                ModelClass.AddList(textNameCUT.Text, textAdressCUT.Text, textPhoneCUT.Text, dateTimeCUT.Text, comFamileCUT.Text);
                sqlInsert.InsrtDataCTR();
                MessageBox.Show("تمت العملية بنجاح", "Messeg", MessageBoxButtons.OK, MessageBoxIcon.Information);
                textNameCUT.Text = textAdressCUT.Text = textPhoneCUT.Text = dateTimeCUT.Text = comFamileCUT.Text = string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show("هناك خطا ما اثناء اضافة العميل"+ex, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
          
        }
        // Edit Custumer قسم العملاء
        private void btnEditCTR_Click(object sender, EventArgs e)
        {
             
            try
            {
                if (textNameCUT.Text == string.Empty || textAdressCUT.Text == string.Empty || textPhoneCUT.Text == string.Empty || dateTimeCUT.Text == string.Empty || comFamileCUT.Text == string.Empty)
                {
                    MessageBox.Show("عذرا احد الحقول فارغ", "Messeg", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                // Add List Custumer
                ModelClass.AddList(textNameCUT.Text, textAdressCUT.Text, textPhoneCUT.Text, dateTimeCUT.Text, comFamileCUT.Text);
                sqlUpdate.UpdatDataCUT();
                MessageBox.Show("تمت العملية بنجاح", "Messeg", MessageBoxButtons.OK, MessageBoxIcon.Information);

                textNameCUT.Text = textAdressCUT.Text = textPhoneCUT.Text = dateTimeCUT.Text = comFamileCUT.Text = string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show("هناك خطا ما اثناء اضافة العميل" + ex, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }

        }
        //private void btnDeletCTR_Click(object sender, EventArgs e)
        //{
        //    DialogResult dialogResult = MessageBox.Show("هل انت متاكد من هذه العملية", "رسالة تاكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Stop);
        //    if (dialogResult != DialogResult.Yes)
        //    {
        //        return;
        //    }
        //    sqlDelet.DeletDataCUT();
        //    MessageBox.Show("تمت العملية بنجاح", "Messeg", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //    ClearText();
        //}
        // Size Form
        private void FormCustumer_Move(object sender, EventArgs e)
        {
            this.Size = new Size(1027, 589);
        }

        private void FormCustumer_Resize(object sender, EventArgs e)
        {
            this.Size = new Size(1027, 589);
        }
        public void ClearText()
        {
            textNameCUT.Text = textAdressCUT.Text = textPhoneCUT.Text = dateTimeCUT.Text = comFamileCUT.Text = string.Empty;
        }
        public void SetBtn(bool a, bool b)
        {
            btnAddNewCUT.Visible = a;
            btnEditCTR.Visible= b;
            //btnDeletCTR.Visible =

        }
        public void SetText(string name, string adres, string phone, string data, string famile)
        {
            textNameCUT.Text = name;
            textAdressCUT.Text = adres;
            textPhoneCUT.Text = phone;
            dateTimeCUT.Text = data;
            comFamileCUT.Text = famile;
        }

        private void FormCustumer_Load(object sender, EventArgs e)
        {
            this.Icon = Icon.ExtractAssociatedIcon(AppDomain.CurrentDomain.FriendlyName);
        }
    }
}
