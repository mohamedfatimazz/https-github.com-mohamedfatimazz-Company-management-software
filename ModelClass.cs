using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace برنامج_ادارة_الشركة
{
    // Model Class for store data temporary
    internal class ModelClass
    {
        // Store data in List
        public static List<object> ModelLest = new List<object>();
        // Store Employee List
        public static List<object> ModelLestEmployee = new List<object>();
        // Store ID
        public static string ID_EPY;
        public static string ID_CTR;
        public static string ID_PJT;
        public static string ID_Task;
        // Store Admin Data
        public static string NameAdmin;
        public static string PassAdmin;
        // Store Image Data
        public static byte[] m;

        // Add data to List
        public static void AddList(string Name ,string NameEMP ,string phone,string Data ,string famile)
        {
            ClerList();
            ModelLest.Add(Name);
            ModelLest.Add(NameEMP);
            ModelLest.Add(phone);
            ModelLest.Add(Data);
            ModelLest.Add(famile);
        }
        public static void AddList(string Name, string Adres, string phone, string Data, string famile ,byte [] img,string passwrod)
        {
            ClerList();
            ModelLest.Add(Name);
            ModelLest.Add(Adres);
            ModelLest.Add(phone);
            ModelLest.Add(Data);
            ModelLest.Add(famile);
            ModelLest.Add(img.ToArray());
            ModelLest.Add(passwrod);
        }
        public static void AddList(string NameProject,string NameCustmer,string TyperProject ,List<string>listNameEmplotee)
        {
            ClerList();
            ModelLest.Add(NameProject);
            ModelLest.Add(NameCustmer);
            ModelLest.Add(TyperProject);
           
            for (int i = 0; i < listNameEmplotee.Count; i++)
            {
                ModelLestEmployee.Add(listNameEmplotee[i]);

            }
        }
        public static void AddList(string NameProject, string NameCustmer, string TyperProject)
        {
            ClerList();
            ModelLest.Add(NameProject);
            ModelLest.Add(NameCustmer);
            ModelLest.Add(TyperProject);
        }
        public static void AddList(string Name,  string NamePJT, string NameEMP, string Type, DateTime Data ,string ConDTask)
        {
            ClerList();
            ModelLest.Add(Name);
            ModelLest.Add(NamePJT);
            ModelLest.Add(NameEMP);
            ModelLest.Add(Type);
            ModelLest.Add(Data);
            ModelLest.Add(ConDTask);
        }
        // Clear List
        public static void ClerList()
        {
            ModelLest.Clear();
            ModelLestEmployee.Clear();
        }

    }
}
