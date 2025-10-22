using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace برنامج_ادارة_الشركة
{
    internal class sqlUpdateDataClass: SqlFunClass
    {
        sqlInsertQuereDataClass sqlInsert = new sqlInsertQuereDataClass();
        // Update data EPY
        string updateDateQoureEPY = @"UPDATE TABEL_EPY SET NAME_EPY=@NAME_EPY ,ADRES_EPY=@ADRES_EPY,PHONE_EPY=@PHONE_EPY,DATA_EPY=@DATA_EPY,TYPE_EPY=@TYPE_EPY,IMG_EPY=@IMG_EPY ,PASSWORD_EPY=@PASSWORD_EPY WHERE ID_EPY='" + ModelClass.ID_EPY + "'";
        // Update data CUT
        string updateDateQoureCTR = @"UPDATE TABEL_CUT SET NAME_CUT=@NAME_CUT ,ADRES_CUT=@ADRES_CUT,PHONE_CUT=@PHONE_CUT,DATA_CUT=@DATA_CUT,FAMILE_CUT=@FAMILE_CUT WHERE ID_CUT='" + ModelClass.ID_CTR+ "'";
        string updateDateQoureHR_Name = @"UPDATE TABLE_HR SET NAME_HR = @NAME_HR  WHERE NAME_HR ='"+ModelClass.NameAdmin+"'";
        string updateDateQoureTask_Cond = @"UPDATE TABEL_TASK SET COND_TASK = @COND_TASK WHERE ID_TASK ='" + ModelClass.ID_Task + "'";
        // Update data EPY
        public void UpdatDataEPY()
        {
           
            try
            {
                SqlCommand_Fn(updateDateQoureEPY);
               for (int i = 0; i < sqlInsert.ParametersEPY.Length; i++)
                {
                    connect.Parameters.AddWithValue(sqlInsert.ParametersEPY[i], ModelClass.ModelLest[i]);
                }
                connect.ExecuteNonQuery();
            }
            catch (Exception)
            {
                messeg();
                throw;
            }
           
        }
        // Update data CUT
        public void UpdatDataCUT() {
            try
            {
                SqlCommand_Fn(updateDateQoureCTR);
                
               for (int i = 0; i < sqlInsert.parametersCTR.Length; i++)
                {
                    connect.Parameters.AddWithValue(sqlInsert.parametersCTR[i], ModelClass.ModelLest[i]);
                }
                connect.ExecuteNonQuery();
            }
            catch (Exception)
            {
                messeg();
                throw;
            }

        }
        public void UpdatDataHR(string Name) {
           
            try
            {
                SqlCommand_Fn(updateDateQoureHR_Name);
                connect.Parameters.AddWithValue("@NAME_HR", Name);
                connect.ExecuteNonQuery();
            }
            catch (Exception)
            {
                messeg();
                throw;
            }
        }
        public void UpdatDataHR_Pass(string pass) { 
            try
            {
                SqlCommand_Fn("UPDATE TABLE_HR SET PASSWORD_HR = @PASSWORD_HR  WHERE NAME_HR ='" + ModelClass.NameAdmin + "'");
                connect.Parameters.AddWithValue("@PASSWORD_HR",pass);
                connect.ExecuteNonQuery();
            }
            catch (Exception)
            {
                messeg();
                throw;
            }
        }
        public void UpdatDateTask_Cond(string cond ) {
            try
            {
                SqlCommand_Fn(updateDateQoureTask_Cond);
                connect.Parameters.AddWithValue("@COND_TASK", cond);
                connect.ExecuteNonQuery();
            }
            catch (Exception)
            {
                messeg();
                throw;
            }
        }
        // Error Messeg
        void messeg()
        {
            MessageBoxOptions m = new MessageBoxOptions();
            MessageBox.Show("هناك خطا ما اثناء ارسال البيانات الى قاعدة البيانات", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
        }
    }
}
