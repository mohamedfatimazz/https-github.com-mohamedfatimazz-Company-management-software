using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace برنامج_ادارة_الشركة
{
    internal class SqlFunClass: sqlConactionServerAndCreatTabelClass
    {
        // SqlCommand Function
        public void SqlCommand_Fn(string qur)
        {

            {
                try
                {

                    connectionPr = new SqlConnection(connection);
                    connectionPr.Close();
                    connectionPr.Open();
                    connect = new SqlCommand(qur, connectionPr);
                }
                catch (Exception)
                {
                    MessegError();
                    throw;
                }

            }

        }
        // Messeg Error
        static void MessegError()
        {

            MessageBoxOptions m = new MessageBoxOptions();
            MessageBox.Show("هناك خطا ما اثناء الاتصال بقاعدة البيانات", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
        }
    }
}
