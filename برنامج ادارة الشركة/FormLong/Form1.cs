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
    public partial class Form1 : Form
    {
        SqlQoureSelectDataClass sqlQoureSelect= new SqlQoureSelectDataClass();
        public Form1()
        {
            InitializeComponent();
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLong_Click(object sender, EventArgs e)
        {
            if (!Chike_Admin() &&!Chike_Employee())
            {
                MessageBox.Show("اسم المستخدم او كلمة المرور غير صحيحة", "خطأ في تسجيل الدخول", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else 
                MessageBox.Show("تم تسجيل الدخول بنجاح", "تسجيل الدخول", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        bool Chike_Admin()
        {
          sqlQoureSelect.SqlSelectDataHR(textUser.Text, textPass.Text);
            SqlDataReader reader = sqlConactionServerAndCreatTabelClass.connect.ExecuteReader();
            while (reader.Read())
            {
                if (textUser.Text == reader[0].ToString()&& textPass.Text == reader[1].ToString())
                {
                    ModelClass.NameAdmin = reader[0].ToString();
                    ModelClass.PassAdmin=reader[1].ToString();
                    FormHome home = new FormHome();
                    home.Show();
                    Clear();
                    return true;
                }
            }
           return false;
            
        }
        bool Chike_Employee()
        {
            sqlQoureSelect.SqlSelectDataEPY(textUser.Text, textPass.Text);
            SqlDataReader reader = sqlConactionServerAndCreatTabelClass.connect.ExecuteReader();
            while (reader.Read())
            {
              
                if (textUser.Text == reader["NAME_EPY"].ToString() && textPass.Text == reader["PASSWORD_EPY"].ToString())
                {
                    ModelClass.ID_EPY = reader["ID_EPY"].ToString();
                    ModelClass.NameAdmin = reader["NAME_EPY"].ToString();
                    ModelClass.PassAdmin = reader["PASSWORD_EPY"].ToString();

                    ModelClass.m = (byte[])reader["IMG_EPY"];
                    FormEmplyee.FormEmployee employee = new FormEmplyee.FormEmployee();
                    employee.Show();
                    Clear();
                    return true;
                }
            }
            return false;
        }
        void Clear()
        {
            textUser.Text = string.Empty;
            textPass.Text = string.Empty;
        }

        private void Form1_Move(object sender, EventArgs e)
        {
            this.Size = new Size(519, 300);
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            this.Size = new Size(519, 300);
        }
    }
}
