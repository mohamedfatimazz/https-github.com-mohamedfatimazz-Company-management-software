using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace برنامج_ادارة_الشركة
{
    internal class sqlConactionServerAndCreatTabelClass
    {
        public static string nameServer = "mohamad";
        // Connection DataBase Master
        string Connection_DataBase_Master = @"Server=.\"+ nameServer + ";Database=master;Integrated Security=True";
        // Connection String
        public static string connection = @"Server=.\"+nameServer+";Database=" + NAMEDATABASE + ";Integrated Security=True;";
        // Name DataBase
        public static string NAMEDATABASE = "DB_Company";
        // Select DataBase If Not Exists Create New DataBase
        string QueueSelectDatabase = $"IF NOT EXISTS(SELECT NAME FROM SYS.Databases WHERE NAME='{NAMEDATABASE}')\t\nBEGIN\t\nSELECT 0 \t\nEND\t\n ELSE\t\nBEGIN\t\nSELECT 1 \t\nEND";
       
        // SqlCommand And SqlConnection
        public static SqlCommand connect; public static SqlConnection connectionPr;
        /// <summary>
        /// CreateTable
        /// </summary>
        // Create Table
        string CreateTable_TABEL_EPY = @" CREATE TABLE TABEL_EPY(
                                    ID_EPY UNIQUEIDENTIFIER PRIMARY KEY NOT NULL,
                                    NAME_EPY NVARCHAR(255)NOT NULL,
                                    ADRES_EPY NVARCHAR (255),
                                    PHONE_EPY VARCHAR(255)NOT NULL,
                                    DATA_EPY NVARCHAR(255),
                                    TYPE_EPY NVARCHAR(50),
                                    IMG_EPY IMAGE ,
                                    PASSWORD_EPY VARCHAR(255)
                                    );";
        string CreateTable_TABEL_CUT = @"CREATE TABLE TABEL_CUT
                                       ( ID_CUT UNIQUEIDENTIFIER PRIMARY KEY NOT NULL,
                                         NAME_CUT NVARCHAR(255)  NOT NULL,
                                         ADRES_CUT NVARCHAR (255),
                                         PHONE_CUT VARCHAR(255)NOT NULL,
                                         DATA_CUT NVARCHAR(255),
                                         FAMILE_CUT NVARCHAR(50));";

        string CreateTable_TABEL_PJT = @"CREATE TABLE TABEL_PJT
                                        ( ID_PJT UNIQUEIDENTIFIER PRIMARY KEY NOT NULL,
                                         NAME_PJT NVARCHAR(255) NOT NULL,
                                         ID_CUSTMER UNIQUEIDENTIFIER FOREIGN KEY REFERENCES TABEL_CUT(ID_CUT) ,
                                         TYPE_PJT NVARCHAR(255) NOT NULL,
										 );
										 CREATE TABLE TABEL_EMP_PJT(
                                         ID_EMP_PJT UNIQUEIDENTIFIER NOT NULL,
										 ID_PROJECT  UNIQUEIDENTIFIER FOREIGN KEY REFERENCES TABEL_PJT(ID_PJT),
										 ID_EMPLOYEE  UNIQUEIDENTIFIER FOREIGN KEY REFERENCES TABEL_EPY(ID_EPY)
										 );";
        string CreateTable_TABEL_TASK = @" CREATE TABLE TABEL_TASK(
										  ID_TASK UNIQUEIDENTIFIER PRIMARY KEY NOT NULL,
										  NAME_TASK NVARCHAR (255) NOT NULL,
										  ID_PROJECT UNIQUEIDENTIFIER FOREIGN KEY REFERENCES TABEL_PJT(ID_PJT),
										  ID_EMPL UNIQUEIDENTIFIER FOREIGN KEY REFERENCES TABEL_EPY(ID_EPY) NOT NULL,
										  TYPE_TASK NVARCHAR (255) NOT NULL,
										  DATE_END DATE,
										  COND_TASK NVARCHAR(50)
										  );";
        string CreateTable_TABEL_HR = @"CREATE TABLE TABLE_HR(
										  NAME_HR NVARCHAR(255),
										  PASSWORD_HR NVARCHAR(255)
										  );
                                          INSERT INTO TABLE_HR VALUES('Admin','admin');
                                           ";
        string CreateTable_TABEL_Commund_Task = " CREATE TABLE COMMUND_TASK(  " +
            " ID_COM UNIQUEIDENTIFIER PRIMARY KEY NOT NULL,  " +
            " ID_EMP UNIQUEIDENTIFIER FOREIGN KEY REFERENCES TABEL_EPY(ID_EPY) NOT NULL, " +
            " ID_TASK_C UNIQUEIDENTIFIER FOREIGN KEY REFERENCES TABEL_TASK(ID_TASK) NOT NULL," +
            " TEXTCOM NVARCHAR(MAX)NOT NULL   );";
        /// <summary>
        /// CreatConnectioneData
        /// </summary>
        /// <returns></returns>
        // Create Connection DataBase And Table
        public int CreatConnectioneData()
        {
            try
            {
                SqlCommand_Fn(QueueSelectDatabase, Connection_DataBase_Master);
                if (connect.ExecuteScalar().ToString() == "0")
                {
                    CreateNewDataBase();
                    SqlCommand_Fn(CreateTable_TABEL_EPY + "\t\n"+CreateTable_TABEL_CUT+"\t\n"+CreateTable_TABEL_PJT+"\t\n"+CreateTable_TABEL_TASK+"\t\n"+CreateTable_TABEL_HR+"\t\n"+CreateTable_TABEL_Commund_Task);
                    return 0;
                }
                else if (connect.ExecuteScalar().ToString() == "1")
                {
                    
                    return 1;
                }
                else
                {
                    return 2;
                }
            }
            catch (Exception)
            {
                return 2;
               
            }
           
        }
        // Create New DataBase
        void CreateNewDataBase()
        {
           
            string QueueCreateDatabase = $"CREATE DATABASE {NAMEDATABASE}";
            SqlCommand_Fn(QueueCreateDatabase, Connection_DataBase_Master);
            connect.ExecuteNonQuery();
        }
        // SqlCommand Function
        void SqlCommand_Fn(string qur)
        {

            try
            {
                connectionPr = new SqlConnection(connection);
                connectionPr.Close();
                connectionPr.Open();
                connect = new SqlCommand(qur, connectionPr);
                 connect.ExecuteNonQuery();
            }
            catch (Exception)
            {
                MessegError();
                throw;
            }

        }
        // SqlCommand Function With Connection Data
        void SqlCommand_Fn(string qur, string ConnectionData)
        {
            try
            {

                connectionPr = new SqlConnection(ConnectionData);
                connectionPr.Close();
                connectionPr.Open();
                connect = new SqlCommand(qur, connectionPr);
              
                // connect.ExecuteNonQuery();
            }
            catch (Exception )
            {
               // MessegError();
                throw;
            }
        }


        // Error Messeg
         void MessegError()
         {

            MessageBoxOptions m = new MessageBoxOptions();
            MessageBox.Show("هناك خطا ما اثناء الاتصال بقاعدة البيانات", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
         }

        
    }
}
