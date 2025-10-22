using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace برنامج_ادارة_الشركة
{
    internal class sqlInsertQuereDataClass:SqlFunClass
    {
         
        // Insert data EPY
        string insertDateQoureEPY = @"INSERT INTO TABEL_EPY VALUES (@ID_EPY , @NAME_EPY , @ADRES_EPY , @PHONE_EPY , @DATA_EPY , @TYPE_EPY , @IMG_EPY , @PASSWORD_EPY )";
        // Insert data CUT
        string insertDateQoureCUT = @"INSERT INTO TABEL_CUT VALUES (@ID_CUT,@NAME_CUT ,@ADRES_CUT,@PHONE_CUT,@DATA_CUT,@FAMILE_CUT)";
        // Insert data PJT
        string insertDateQourePJT = @"INSERT INTO TABEL_PJT VALUES(@ID_PJT, @NAME_PJT,@ID_CUSTMER,@TYPE_PJT)";
        // Insert data EPY_PJT
        string insertDateQoureEPY_PJT = @"INSERT INTO TABEL_EMP_PJT VALUES(@ID_EMP_PJT,@ID_PROJECT,@ID_EMPLOYEE);";

        string insertDateQoureCommunt_Task = @"INSERT INTO COMMUND_TASK VALUES( @ID_COM,  @ID_EMP,  @ID_TASK_C, @TEXTCOM);";
        // Insert data TASK
        string insertDateQoureTask = @"INSERT INTO TABEL_TASK VALUES(@ID_TASK,@NAME_TASK,@ID_PROJECT,@ID_EMPL,@TYPE_TASK,@DATA_END,@COND_TASK);";
        // Parameters EPY_SQL
        public string[] ParametersEPY = {"@NAME_EPY","@ADRES_EPY","@PHONE_EPY","@DATA_EPY","@TYPE_EPY", "@IMG_EPY","@PASSWORD_EPY" };
        // Parameters CUT_SQL
        public string[] parametersCTR = { "@NAME_CUT","@ADRES_CUT","@PHONE_CUT","@DATA_CUT","@FAMILE_CUT" };
        // Parameters PJT_SQL
        public string[] parametersPJT = { "@NAME_PJT","@ID_CUSTMER","@TYPE_PJT" };
        // Parameters TASK_SQL
        public string[] parametersTask = { "@NAME_TASK","@ID_PROJECT","@ID_EMPL","@TYPE_TASK","@DATA_END","@COND_TASK" };
        /// <summary>
        /// SqlCommand Function
        /// </summary>
        // Insert data EPY
        public void InsrtDataEPY()
        {
            try
            {
                SqlCommand_Fn(insertDateQoureEPY);
                connect.Parameters.AddWithValue("@ID_EPY",Guid.NewGuid());
                for (int i = 0; i < ParametersEPY.Length; i++)
                {
                    connect.Parameters.AddWithValue(ParametersEPY[i],ModelClass.ModelLest[i]);
                }
                connect.ExecuteNonQuery();
            }
            catch (Exception)
            {
                messeg();
                throw;
            }
        }
        // Insert data CUT
        public void InsrtDataCTR()
        {
            try
            {
                SqlCommand_Fn(insertDateQoureCUT);
                connect.Parameters.AddWithValue("@ID_CUT", Guid.NewGuid());
                for (int i = 0; i < parametersCTR.Length; i++)
                {
                    connect.Parameters.AddWithValue(parametersCTR[i], ModelClass.ModelLest[i]);
                }
                connect.ExecuteNonQuery();
            }
            catch (Exception)
            {
                messeg();
                throw;
            }
        }
        // Insert data PJT
        public void InsertDataPJT() {
            try
            {
                SqlCommand_Fn(insertDateQourePJT);
                connect.Parameters.AddWithValue("@ID_PJT", Guid.NewGuid());
                for (int i = 0; i < parametersPJT.Length; i++)
                {
                    connect.Parameters.AddWithValue(parametersPJT[i], ModelClass.ModelLest[i]);
                }
                connect.ExecuteNonQuery();
                
            }
            catch (Exception)
            {
                messeg();
                throw;
            }
        }
        // Insert data EPY_PJT
        public void InsertDateEPY_PJT(object id)
        {
            try
            {
                // Loop to insert multiple employees for the project
                for (int i = 0; i < ModelClass.ModelLestEmployee.Count; i++)
                {
                    SqlCommand_Fn(insertDateQoureEPY_PJT);
                    connect.Parameters.AddWithValue("@ID_EMP_PJT",Guid.NewGuid());
                    connect.Parameters.AddWithValue("@ID_PROJECT", Guid.Parse(id.ToString()));
                    connect.Parameters.AddWithValue("@ID_EMPLOYEE",Guid.Parse(ModelClass.ModelLestEmployee[i].ToString()));
                    connect.ExecuteNonQuery();
                }
            }
            catch (Exception)
            {
                messeg();
                throw;
            }
        }
        // Insert data TASK
        public void InsertDateTask()
        {
            try
            {
                SqlCommand_Fn(insertDateQoureTask);
                connect.Parameters.AddWithValue("@ID_TASK", Guid.NewGuid());
                for (int i = 0; i < parametersTask.Length; i++)
                {
                    connect.Parameters.AddWithValue(parametersTask[i], ModelClass.ModelLest[i]);
                }
                connect.ExecuteNonQuery();
            }
            catch (Exception)
            {
                messeg();
                throw;
            }
        }
       public void InsertDateCommundTask(string text) 
        {
            try
            {
                SqlCommand_Fn(insertDateQoureCommunt_Task);
                connect.Parameters.AddWithValue("@ID_COM", Guid.NewGuid());
                connect.Parameters.AddWithValue("@ID_EMP", Guid.Parse(ModelClass.ID_EPY));
                connect.Parameters.AddWithValue("@ID_TASK_C", Guid.Parse(ModelClass.ID_Task));
                connect.Parameters.AddWithValue("@TEXTCOM", text);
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
