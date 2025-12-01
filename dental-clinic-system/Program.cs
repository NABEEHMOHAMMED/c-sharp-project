using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Dclinic__system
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

            // Initialize database (create if not exists)
            if (!DatabaseInitializer.Initialize())
            {
                // فشل في تهيئة قاعدة البيانات
                if (DatabaseInitializer.LastError != null)
                {
                    MessageBox.Show(
                        DatabaseInitializer.LastError,
                        "Database Initialization Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
                
                // السماح للتطبيق بالمتابعة - سيظهر خطأ عند محاولة الوصول للبيانات
                // يمكن تغيير هذا السلوك إذا أردت إيقاف التطبيق
            }

            Application.Run(new Splash());
        }
    }
}
