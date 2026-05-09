using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYM2
{
    // كلاس المتدرب (يرث من GymMember)
    internal class Trainee : GymMember
    {
        // خصائص المتدرب
        public string Age { get; set; }                      // عمر المتدرب
        public string MembershipType { get; set; }          // نوع العضوية (مبتدئ، محترف، طالب)
        public string EmergencyContactName { get; set; }    // اسم جهة الاتصال الطارئة (بدل اسم الأب)
        public string EmergencyContactPhone { get; set; }   // هاتف جهة الاتصال الطارئة (بدل اسم الأم)
        public string BirthPlace { get; set; }              // مكان الولادة
        public string PhoneNumber { get; set; }             // رقم هاتف المتدرب (بدل موبايل الأب)

        // تنفيذ دالة DisplayInfo المجردة من الكلاس الأب
        public override void DisplayInfo()
        {
            Console.WriteLine("Trainee Name : " + Name + " , Age : " + Age + " , Membership : " + MembershipType + " , Birth Place : " + BirthPlace);
            Console.WriteLine("Emergency Contact : " + EmergencyContactName + " , Phone : " + EmergencyContactPhone + " , Trainee Phone : " + PhoneNumber);
        }

        // واجهة المستخدم الخاصة بالمتدرب
        public static void UI_Trainee()
        {
            Console.WriteLine("1- View All Trainees");     // عرض كل المتدربين
            Console.WriteLine("2- Reserve Equipment");     // حجز جهاز رياضي
            Console.WriteLine("3- Return Equipment");      // إرجاع جهاز رياضي
            Console.WriteLine("4- Exit");                  // خروج

            switch (Console.ReadLine())
            {
                case "1":
                    Coach.ViewAllTrainees();               // استدعاء دالة عرض المتدربين من كلاس المدرب
                    break;
                case "2":
                    if (GymEquipment.EquipmentAvailable)   // التأكد من وجود مدير أجهزة
                    {
                        Console.WriteLine("Enter equipment name to reserve:");
                        string equipmentName = Console.ReadLine();
                        GymEquipment.ReserveEquipment(equipmentName);  // حجز الجهاز
                    }
                    else
                    {
                        Console.WriteLine("No equipment available. Cannot reserve.");
                    }
                    break;
                case "3":
                    if (GymEquipment.EquipmentAvailable)   // التأكد من وجود مدير أجهزة
                    {
                        Console.WriteLine("Enter equipment name to return:");
                        string equipmentName = Console.ReadLine();
                        GymEquipment.ReturnEquipment(equipmentName);   // إرجاع الجهاز
                    }
                    else
                    {
                        Console.WriteLine("No equipment available. Cannot return.");
                    }
                    break;
                case "4":
                    Control.UI();                          // الرجوع للقائمة الرئيسية
                    return;
                default:
                    Console.WriteLine("Try Again");
                    break;
            }
            UI_Trainee();  // إعادة عرض القائمة (تعدد الأشكال -> استدعاء ذاتي)
        }
    }
}
