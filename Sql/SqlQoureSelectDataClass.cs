using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace برنامج_ادارة_الشركة
{
    class SqlQoureSelectDataClass: SqlFunClass
    {
        // Select data EPY
        string sqlSelectEPY = "SELECT * FROM TABEL_EPY";
        // Select data CUT
        string sqlSelectCUT = "SELECT * FROM TABEL_CUT";
        // Select data PJT
        string sqlSelectPJT = "SELECT * FROM TABEL_PJT";
        string sqlSelectPJT_From = "SELECT ID_PJT, NAME_PJT,CUT.NAME_CUT,TYPE_PJT FROM TABEL_PJT AS PJT \r\n\t\t\t\t\t\t\t\t\t\t INNER JOIN TABEL_CUT AS CUT ON PJT.ID_CUSTMER = CUT.ID_CUT";
        protected string sqlSelectPJT_EMP = "SELECT  PJT.NAME_PJT, PJT.TYPE_PJT , EPY.NAME_EPY FROM TABEL_EMP_PJT AS EMPL\r\n\t\t\t\t\t\t\t\t\t\t  LEFT JOIN TABEL_PJT AS PJT ON EMPL.ID_PROJECT=PJT.ID_PJT\r\n\t\t\t\t\t\t\t\t\t\t  LEFT JOIN TABEL_EPY AS EPY ON EMPL.ID_EMPLOYEE=EPY.ID_EPY";
        protected string sqlSelectTask = "SELECT*FROM TABEL_TASK AS TASK\r\n\t\t\t\t\t\t\t\t\t\t   LEFT JOIN TABEL_PJT AS PJT ON TASK.ID_PROJECT=PJT.ID_PJT\r\n\t\t\t\t\t\t\t\t\t\t    LEFT JOIN TABEL_EPY AS EPY ON TASK.ID_EMPL=EPY.ID_EPY";
        string sqlSelectNumperEPYOnPJT = "SELECT NAME_EPY,COUNT(PROJ.ID_EMPLOYEE) FROM TABEL_EMP_PJT AS PROJ\r\n\t\t\t\t\t\t\t\t\t\t  LEFT JOIN TABEL_PJT AS PJT ON PROJ.ID_PROJECT=PJT.ID_PJT\r\n\t\t\t\t\t\t\t\t\t\t  LEFT JOIN TABEL_EPY AS EPY ON PROJ.ID_EMPLOYEE =EPY.ID_EPY\r\n\t\t\t\t\t\t\t\t\t\t  GROUP BY NAME_EPY;";
        string sqlSelectDataHR = " SELECT * FROM TABLE_HR \t\nWHERE NAME_HR='";
        string sqlSelectComuntTask = "SELECT ID_COM, NAME_EPY,NAME_TASK,TEXTCOM FROM COMMUND_TASK AS COMM\r\n\t\t\t\t\t\t\t\t\t\t   LEFT JOIN TABEL_TASK AS TASK ON COMM.ID_TASK_C=TASK.ID_TASK\r\n\t\t\t\t\t\t\t\t\t\t   LEFT JOIN TABEL_EPY AS EPY ON COMM.ID_EMP=EPY.ID_EPY";
        // Select data EPY
        public void SqlSelectDataEPY()
        {
            try
            {
                SqlCommand_Fn(sqlSelectEPY);
            }
            catch (Exception)
            {
                MessegError();
                throw;
            }
        }
        // Select data EPY WHERE NAME
        public void SqlSelectDataEPY(string qoure)
        {
            try
            {
                SqlCommand_Fn(sqlSelectEPY + "\t\nWHERE NAME_EPY='" + qoure+"'");
            }
            catch (Exception)
            {
                MessegError();
                throw;
            }
        }
        // Select data EPY WHERE NAME and PASS
        public void SqlSelectDataEPY(string name,string pass)
        {
            try
            {
                SqlCommand_Fn(sqlSelectEPY + "\t\nWHERE NAME_EPY='" + name + "'AND PASSWORD_EPY='"+pass+"'");
            }
            catch (Exception)
            {
                MessegError();
                throw;
            }
        }
        // Select data CUT
        public void SqlSelectDataCTR()
        {
            try
            {
                SqlCommand_Fn(sqlSelectCUT);
            }
            catch (Exception)
            {
                MessegError();
                throw;
            }
        }
        // Select data CUT WHERE NAME
        public void SqlSelectDataCTR(string qoure)
        {
            try
            {
                SqlCommand_Fn(sqlSelectCUT+ "\t\nWHERE NAME_CUT ='"+qoure+"'");
            }
            catch (Exception)
            {
                MessegError();
                throw;
            }
        }
        // Select data PJT
        public void SqlSelectDataPJT()
        {
            try
            {
                SqlCommand_Fn(sqlSelectPJT);
            }
            catch (Exception)
            {
                MessegError();
                throw;
            }
        }
        // Select data PJT WHERE NAME
        public void SqlSelectDataPJT_GetID(string qoure)
        {
            try
            {
                SqlCommand_Fn(sqlSelectPJT + "\t\nWHERE NAME_PJT ='" + qoure + "'");
            }
            catch (Exception)
            {
                MessegError();
                throw;
            }
        }
        // Select data PJT From
        public  void SqlSelectDataPJT_From()
        {
            try
            {
                SqlCommand_Fn(sqlSelectPJT_From );
            }
            catch (Exception)
            {
                MessegError();
                throw;
            }
        }
        public void SqlSelectDataPJT_From(string qoure)
        {
            try
            {
                SqlCommand_Fn(sqlSelectPJT_From + "\t\n" + "WHERE NAME_PJT ='"+qoure+"'");
            }
            catch (Exception)
            {
                MessegError();
                throw;
            }
        }

        //  Select data PJT EMP
        public virtual void SqlSelectDataPJT_EMP(string qoure)
        {
            try
            {
                SqlCommand_Fn(sqlSelectPJT_EMP + "\t\n" + "WHERE ID_PROJECT ='" + qoure + "'");
            }
            catch (Exception)
            {
                MessegError();
                throw;
            }
        }
        //  SelectDataTask
        public virtual void SqlSelectDataTask()
        {
            try
            {
                SqlCommand_Fn(sqlSelectTask);
            }
            catch (Exception)
            {
                MessegError();
                throw;
            }
        }
        public void SqlSelectDataEndTask(int m)
        {
            try
            {
                if(m==2)
                SqlCommand_Fn(sqlSelectTask + "\t\n" + "WHERE GETDATE()>DATE_END AND COND_TASK ='غير منجز';");
                else if(m==1)
                SqlCommand_Fn(sqlSelectTask + "\t\n" + "WHERE  DATE_END >= GETDATE() AND COND_TASK ='منجز';");
                else
                    SqlCommand_Fn(sqlSelectTask + "\t\n" + "WHERE  COND_TASK ='غير منجز';");
            }
            catch (Exception)
            {
                MessegError();
                throw;
            }
        }
        public void SqlSelectDataTask(string qoure)
        {
            try
            {
                SqlCommand_Fn(sqlSelectTask + "\t\n" + $"WHERE NAME_TASK ='{ qoure}'");
            }
            catch (Exception)
            {
                MessegError();
                throw;
            }
        }
        public void SqlSelectDataNumberEPYOnPJT()
        {
            try
            {
                SqlCommand_Fn(sqlSelectNumperEPYOnPJT);
            }
            catch (Exception)
            {
                MessegError();
                throw;
            }
        }
        public void SqlSelectDataHR(string name,string pass)
        {
            try
            {
                SqlCommand_Fn(sqlSelectDataHR+name+"' AND PASSWORD_HR ='"+pass+" '");
            }
            catch (Exception)
            {
                MessegError();
                throw;
            }
        }
        public void SqlSelectDateComuntTask()
        {
            try
            {
                SqlCommand_Fn(sqlSelectComuntTask);
            }
            catch (Exception)
            {
                MessegError();
                throw;
            }
        }
        public void SqlSelectDateComuntTask(string qoure)
        {
            try
            {
                SqlCommand_Fn(sqlSelectComuntTask+ $"\t\nWHERE ID_TASK_C ='{qoure}'");
            }
            catch (Exception)
            {
                MessegError();
                throw;
            }
        }
        // Error Messeg
        protected void MessegError()
        {
            MessageBoxOptions m = new MessageBoxOptions();
            MessageBox.Show("هناك خطا ما اثناء الاتصال بقاعدة البيانات", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
        }
    }
}
