using System;
using System.Linq;
using System.Diagnostics;
using Dclinic__system.Data;
using Dclinic__system.Models;
using Dclinic__system.Repositories;

namespace Dclinic__system
{
    /// <summary>
    /// Database Initializer - يقوم بإنشاء قاعدة البيانات والجداول تلقائياً
    /// </summary>
    public static class DatabaseInitializer
    {
        private static string _lastError = null;

        /// <summary>
        /// آخر خطأ حدث (null إذا لم يكن هناك خطأ)
        /// </summary>
        public static string LastError => _lastError;

        /// <summary>
        /// تهيئة قاعدة البيانات - يتم استدعاؤها عند بدء التطبيق
        /// </summary>
        /// <returns>true إذا نجحت العملية، false إذا فشلت</returns>
        public static bool Initialize()
        {
            _lastError = null;

            try
            {
                using (var context = new DentalClinicContext())
                {
                    // التحقق من وجود قاعدة البيانات
                    bool databaseExists = context.Database.Exists();

                    if (!databaseExists)
                    {
                        // إنشاء قاعدة البيانات والجداول
                        Debug.WriteLine("Creating database...");
                        context.Database.Create();
                        Debug.WriteLine("Database created successfully");

                        // إضافة بيانات أولية
                        SeedData(context);
                        Debug.WriteLine("Seed data added successfully");
                    }
                    else
                    {
                        // قاعدة البيانات موجودة بالفعل - التحقق من الاتصال
                        Debug.WriteLine("Database already exists");
                        
                        // اختبار الاتصال
                        _ = context.Patients.Count();
                        Debug.WriteLine("Database connection verified");

                        // التحقق من وجود admin user، إن لم يكن موجود أضفه
                        EnsureAdminUserExists(context);
                    }

                    return true;
                }
            }
            catch (System.Data.SqlClient.SqlException sqlEx)
            {
                _lastError = $"خطأ في الاتصال بـ SQL Server:\n\n{sqlEx.Message}\n\n" +
                             "تأكد من:\n" +
                             "1. SQL Server Express يعمل\n" +
                             "2. اسم السيرفر صحيح في App.config\n" +
                             "3. لديك صلاحيات الوصول";
                Debug.WriteLine($"SQL Error: {sqlEx.Message}");
                return false;
            }
            catch (Exception ex)
            {
                _lastError = $"خطأ غير متوقع:\n\n{ex.Message}";
                Debug.WriteLine($"Error: {ex.Message}\n{ex.StackTrace}");
                return false;
            }
        }

        /// <summary>
        /// إضافة بيانات أولية عند إنشاء قاعدة البيانات
        /// </summary>
        private static void SeedData(DentalClinicContext context)
        {
            try
            {
                // إضافة مستخدم Admin افتراضي
                if (!context.Users.Any(u => u.UserName == "admin"))
                {
                    var adminUser = new User
                    {
                        UserName = "admin",
                        UserPassword = "admin123",
                        Phone = "0000000000"
                    };
                    context.Users.Add(adminUser);
                    Debug.WriteLine("Default admin user created");
                }

                // إضافة طبيب تجريبي
                if (!context.Doctors.Any())
                {
                    var doctor = new Doctor
                    {
                        DocName = "Dr. Sample",
                        DocPhone = "1234567890",
                        DocAddress = "Sample Address",
                        DocGender = "Male",
                        DocEmail = "doctor@example.com"
                    };
                    context.Doctors.Add(doctor);
                    Debug.WriteLine("Sample doctor created");
                }

                // إضافة علاج تجريبي
                if (!context.Treatments.Any())
                {
                    var treatment = new Models.Treatment
                    {
                        TreatName = "Dental Cleaning",
                        TreatCost = 100,
                        TreatDesc = "Regular dental cleaning"
                    };
                    context.Treatments.Add(treatment);
                    Debug.WriteLine("Sample treatment created");
                }

                context.SaveChanges();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error seeding data: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// التأكد من وجود مستخدم admin
        /// </summary>
        private static void EnsureAdminUserExists(DentalClinicContext context)
        {
            try
            {
                if (!context.Users.Any(u => u.UserName == "admin"))
                {
                    var adminUser = new User
                    {
                        UserName = "admin",
                        UserPassword = "admin123",
                        Phone = "0000000000"
                    };
                    context.Users.Add(adminUser);
                    context.SaveChanges();
                    Debug.WriteLine("Admin user created in existing database");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error ensuring admin exists: {ex.Message}");
            }
        }

        /// <summary>
        /// إعادة إنشاء قاعدة البيانات (حذف وإنشاء من جديد)
        /// تحذير: سيتم حذف جميع البيانات!
        /// </summary>
        public static bool RecreateDatabase()
        {
            try
            {
                using (var context = new DentalClinicContext())
                {
                    if (context.Database.Exists())
                    {
                        context.Database.Delete();
                        Debug.WriteLine("Database deleted");
                    }
                    
                    context.Database.Create();
                    Debug.WriteLine("Database recreated");
                    
                    SeedData(context);
                    Debug.WriteLine("Seed data added");

                    return true;
                }
            }
            catch (Exception ex)
            {
                _lastError = $"خطأ: {ex.Message}";
                Debug.WriteLine($"Error recreating database: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// اختبار الاتصال بقاعدة البيانات
        /// </summary>
        public static bool TestConnection()
        {
            try
            {
                using (var context = new DentalClinicContext())
                {
                    return context.Database.Exists();
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
