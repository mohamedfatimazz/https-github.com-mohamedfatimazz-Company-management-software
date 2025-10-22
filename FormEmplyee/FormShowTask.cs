using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace برنامج_ادارة_الشركة.FormEmplyee
{
    public partial class FormShowTask : Form
    {
        FormEmployee formEmployee = new FormEmployee();
        sqlInsertQuereDataClass sqlInsert = new sqlInsertQuereDataClass();
        public FormShowTask()
        {
            InitializeComponent();
            setText();
        }
        // Send commend to admin
        private void btnSendCommend_Click(object sender, EventArgs e)
        {
            if (textCommend.Text == string.Empty)
            {
                MessageBox.Show("من فضلك ادخل الملاحظة اولا", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            sqlInsert.InsertDateCommundTask(textCommend.Text);
            MessageBox.Show("تم ارسال الملاحظة بنجاح", "عملية ناجحة", MessageBoxButtons.OK, MessageBoxIcon.Information);
            textCommend.Clear();
        }
        // End task
        private void btnEndTask_Click(object sender, EventArgs e)
        {
            sqlUpdateDataClass sqlUpdate = new sqlUpdateDataClass();
            sqlUpdate.UpdatDateTask_Cond("منجز");
            MessageBox.Show("تم انهاء المهمة بنجاح", "عملية ناجحة", MessageBoxButtons.OK, MessageBoxIcon.Information);
            button2_Click(sender, e);
        }
        // Set text box
        void setText() { 
            Name.Text = ModelClass.ModelLest[0].ToString();
            Type.Text = ModelClass.ModelLest[1].ToString();
            NamePJT.Text = ModelClass.ModelLest[2].ToString();
            DateEND.Text = ModelClass.ModelLest[3].ToString();

        }
        // Close form
        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
            // Refresh task in form employee
            formEmployee.RefreshTask(sender,e);
        }
        // Prevent resize and move form
        private void FormShowTask_Move(object sender, EventArgs e)
        {
            this.Size = new Size(581, 733);
        }
        private void FormShowTask_Resize(object sender, EventArgs e)
        {
            this.Size = new Size(581,733);
        }
        
    }
}
