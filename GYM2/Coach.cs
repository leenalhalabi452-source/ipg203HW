using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYM2
{

    // كلاس المدرب   GymMember)
    internal class Coach : GymMember
    {
        public string Specialization { get; set; }  // التخصص :( Level One, Level Two)
        public string Certification { get; set; }   // الشهادة :( Certified Trainer)

        // تنفيذ دالة DisplayInfo
        public override void DisplayInfo()
        {
            Console.WriteLine("Coach Name : " + Name + " , Specialization : " + Specialization);
        }

        // واجهة المستخدم الخاصة بالمدرب
        public static void UI_Coach()
        {
            Console.WriteLine("Choose");
            Console.WriteLine("1- Add Trainee \n2- Edit Trainee \n3- Delete Trainee \n4- View All Trainees \n5- Exit");
            switch (Console.ReadLine())
            {
                case "1":
                    AddTrainee();
                    break;
                case "2":
                    EditTrainee();
                    break;
                case "3":
                    DeleteTrainee();
                    break;
                case "4":
                    ViewAllTrainees();
                    break;
                case "5":
                    Control.UI();
                    return;
                default:
                    Console.WriteLine("Try Again");
                    break;
            }
            UI_Coach();
        }

        // دالة لإضافة متدرب جديد
        public static void AddTrainee()
        {
            if (Control.CountLevelOne >= 25)
            {
                Console.WriteLine("Can't Add a New Trainee, the maximum number is : 25");
                return;
            }
            if (Control.CountLevelTwo >= 25)
            {
                Console.WriteLine("Can't Add a New Trainee, the maximum number is : 25");
                return;
            }

            for (int i = 0; i < 25; i++)
            {
                if (Control.TraineeLevelOne[i] == null)
                {
                    Console.Write("Trainee Name : ");
                    Control.TraineeLevelOne[Control.CountLevelOne] = new Trainee();
                    Control.TraineeLevelOne[Control.CountLevelOne].Name = Console.ReadLine();
                    Console.Write("Age : ");
                    int age = int.Parse(Console.ReadLine());
                    Console.Write("Emergency Contact Name : ");
                    Control.TraineeLevelOne[Control.CountLevelOne].EmergencyContactName = Console.ReadLine();
                    Console.Write("Emergency Contact Phone : ");
                    Control.TraineeLevelOne[Control.CountLevelOne].EmergencyContactPhone = Console.ReadLine();
                    Console.Write("Birth Place : ");
                    Control.TraineeLevelOne[Control.CountLevelOne].BirthPlace = Console.ReadLine();
                    Console.Write("Phone Number : ");
                    Control.TraineeLevelOne[Control.CountLevelOne].PhoneNumber = Console.ReadLine();

                    if (age == 18)
                    {
                        if (IsCoachForLevel("Level One"))
                        {
                            Control.TraineeLevelOne[Control.CountLevelOne].MembershipType = "Level One";
                            Console.WriteLine("Done Level One");
                        }
                        else
                        {
                            Console.WriteLine("You can't add a new trainee");
                            return;
                        }
                    }
                    else if (age == 19)
                    {
                        if (IsCoachForLevel("Level Two"))
                        {
                            Control.TraineeLevelOne[Control.CountLevelTwo].MembershipType = "Level Two";
                            Console.WriteLine("Done Level Two");
                        }
                        else
                        {
                            Console.WriteLine("You can't add a new trainee");
                            return;
                        }
                    }
                    else
                    {
                        Console.WriteLine("Age 18 or 19 just");
                        return;
                    }
                    Control.CountLevelOne++;
                    break;
                }
            }
        }

        // دالة لتعديل بيانات متدرب
        public static void EditTrainee()
        {
            Console.WriteLine("Add Trainee Name : ");
            string traineeName = Console.ReadLine();
            bool traineeFound = false;

            for (int i = 0; i < Control.CountLevelOne; i++)
            {
                if (Control.TraineeLevelOne[i] != null && Control.TraineeLevelOne[i].Name == traineeName)
                {
                    traineeFound = true;
                    Console.WriteLine("Add New Name : ");
                    Control.TraineeLevelOne[i].Name = Console.ReadLine();
                    Console.WriteLine("Add Age : ");
                    int age = int.Parse(Console.ReadLine());

                    if (age == 18)
                    {
                        if (IsCoachForLevel("Level One"))
                        {
                            Control.TraineeLevelOne[i].MembershipType = "Level One";
                            Console.WriteLine("Modified successfully ^_^");
                        }
                        else
                        {
                            Console.WriteLine("The trainee cannot be modified to Level One because there is no coach for Level One. -_-");
                        }
                    }
                    else if (age == 19)
                    {
                        if (IsCoachForLevel("Level Two"))
                        {
                            Control.TraineeLevelOne[i].MembershipType = "Level Two";
                            Console.WriteLine("Modified successfully ^_^");
                        }
                        else
                        {
                            Console.WriteLine("The trainee cannot be modified to Level Two because there is no coach for Level Two. -_-");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Age is inappropriate. The age must be 18 or 19 years.");
                    }
                    break;
                }
            }

            if (!traineeFound)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Trainee not found.");
                Console.ResetColor();
            }
        }

        // دالة لحذف متدرب
        public static void DeleteTrainee()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Add Trainee Name : ");
            string traineeName = Console.ReadLine();
            Console.ResetColor();
            bool traineeFound = false;

            for (int i = 0; i < Control.CountLevelOne; i++)
            {
                if (Control.TraineeLevelOne[i] != null && Control.TraineeLevelOne[i].Name == traineeName)
                {
                    traineeFound = true;
                    Control.TraineeLevelOne[i] = null;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.ResetColor();
                    Console.WriteLine("Trainee deleted successfully.");
                    break;
                }
            }

            if (!traineeFound)
            {
                Console.WriteLine("Trainee not found.");
            }
        }

        // عرض جميع المتدربين
        public static void ViewAllTrainees()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("              ALL TRAINEES");
            Console.ResetColor();

            bool found = false;

            // عرض متدربين المستوى الأول
            for (int i = 0; i < Control.TraineeLevelOne.Length; i++)
            {
                if (Control.TraineeLevelOne[i] != null)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Trainee Level One*_*");
                    Console.ResetColor();
                    Control.TraineeLevelOne[i].DisplayInfo();
                    found = true;
                }
            }

            // عرض متدربين المستوى الثاني
            for (int i = 0; i < Control.TraineeLevelTwo.Length; i++)
            {
                if (Control.TraineeLevelTwo[i] != null)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine(" Trainee Level Two");
                    Console.ResetColor();
                    Control.TraineeLevelTwo[i].DisplayInfo();
                    found = true;
                }
            }

            if (!found)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("No trainees found. Please add trainees first.");
                Console.ResetColor();
            }

            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.ResetColor();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

        // التحقق من وجود مدرب للمستوى المطلوب
        public static bool IsCoachForLevel(string level)
        {
            for (int i = 0; i < Control.Count_Coach; i++)
            {
                if (Control.CoachUser[i] != null && Control.CoachUser[i].Specialization == level)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
