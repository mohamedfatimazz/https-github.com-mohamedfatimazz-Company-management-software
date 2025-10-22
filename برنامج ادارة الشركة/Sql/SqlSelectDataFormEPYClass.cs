using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace برنامج_ادارة_الشركة.Sql
{
    internal class SqlSelectDataFormEPYClass:SqlQoureSelectDataClass
    {
        // Select data EPY WHERE ID
        public override void SqlSelectDataTask()
        {
            try
            {
                SqlCommand_Fn(sqlSelectTask+ $"\t\nWHERE ID_EMPL='{ModelClass.ID_EPY}'AND COND_TASK !='منجز'");
            }
            catch (Exception)
            {
                MessegError();
                throw;
            }
        }
        public override void SqlSelectDataPJT_EMP(string id)
        {
            try
            {
                SqlCommand_Fn(sqlSelectPJT_EMP+$"\t\nWHERE ID_EMPLOYEE='{id}'");
            }
            catch (Exception)
            {
                MessegError();
                throw;
            }
        }
    }
}
