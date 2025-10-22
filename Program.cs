using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace برنامج_ادارة_الشركة
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Conactio();
            Application.Run(new Form1());
        }
        static sqlConactionServerAndCreatTabelClass funClass = new sqlConactionServerAndCreatTabelClass();
        static void Conactio()
        {
            int m = funClass.CreatConnectioneData();

            if (m == 0)
            {
                MessageBox.Show("تم الاتصال  ب Server  بنجاح وانشاء قاعدة البيانات ");
            }
            else if (m == 2)
            {
                MessageBox.Show("هناك خطا ما اثناء الاتصال بقاعدة البيانات", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }
        }
    }
}
