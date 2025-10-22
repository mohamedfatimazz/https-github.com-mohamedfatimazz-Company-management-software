using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace برنامج_ادارة_الشركة
{
    internal class sqlDeletQuereClass: SqlFunClass
    {
        // Delet data EPY
        string deletDateQoureEPE = @"DELETE FROM TABEL_EPY WHERE ID_EPY='" + ModelClass.ID_EPY + "'";
        string deletDateQoureEPE_PJT = @"DELETE FROM TABEL_EMP_PJT WHERE ID_EMPLOYEE='" + ModelClass.ID_EPY + "'";
        string deletDateQoureEPE_Task = @"DELETE FROM TABEL_TASK WHERE ID_EMPL='" + ModelClass.ID_EPY + "'";
        string deletDateQoureCUT = @"DELETE FROM TABEL_CUT WHERE ID_CUT='" + ModelClass.ID_CTR + "'";
        string deletDateQoureCUT_PJT = @"DELETE FROM TABEL_PJT WHERE ID_CUSTMER='" + ModelClass.ID_CTR + "'";
        public void DeletDataEPY()
        {
            try
            {
                SqlCommand_Fn(deletDateQoureEPE_Task+"\t\n"+deletDateQoureEPE_PJT+"\t\n"+deletDateQoureEPE);
                connect.ExecuteNonQuery();
            }
            catch (Exception)
            {
                messeg();
                throw;
            }
           
        }
        //public void DeletDataCUT()
        //{
        //    try
        //    {
        //        SqlCommand_Fn(deletDateQoureCUT_PJT+"\t\n"+deletDateQoureCUT);
        //        connect.ExecuteNonQuery();
        //    }
        //    catch (Exception)
        //    {
        //        messeg();
        //        throw;
        //    }
           
        //}
        void messeg()
        {
            MessageBoxOptions m = new MessageBoxOptions();
            System.Windows.Forms.MessageBox.Show("هناك خطا ما اثناء ارسال البيانات الى قاعدة البيانات", "Error", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error, System.Windows.Forms.MessageBoxDefaultButton.Button1);
        }
    }
}
