using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYM2
{

    internal static class Control
    {
        public static GymEquipment[] equipmentsList = new GymEquipment[100];
        public static int equipmentsCount = 0;

        public static GymAdmin[] GymAdminList = new GymAdmin[1];
        public static string Name_GymAdmin = "add";

        public static Coach[] CoachUser = new Coach[2];
        public static int Count_Coach = 2;
        public static int Count = 0;

        public static Trainee[] TraineeLevelOne = new Trainee[25];
        public static int CountLevelOne = 0;

        public static Trainee[] TraineeLevelTwo = new Trainee[25];
        public static int CountLevelTwo = 0;

        public static void UI()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.ResetColor();
            Console.WriteLine("Choose");
            Console.WriteLine("1- Admin");
            Console.WriteLine("2- Coach");
            Console.WriteLine("3- Trainee");
            Console.WriteLine("4- Gym Equipment");
            Console.WriteLine("5- Exit");
            string choose = Console.ReadLine();
            Console.WriteLine("Enter User Name");
            string User_Name = Console.ReadLine();
            Log(choose, User_Name);
        }

        public static void Log(string choose, string User_Name)
        {
            if (choose == "1")
            {
                if (User_Name == Name_GymAdmin)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.ResetColor();
                    GymAdmin.AdminMenu();
                }
            }
            else if (choose == "2")
            {
                EnterCoachClass(User_Name);
            }
            else if (choose == "3")
            {
                EnterTraineeClass(User_Name);
            }
            else if (choose == "4")
            {
                GymEquipment.UI_GymEquipment();
            }
            else if (choose == "5")
            {
                return;
            }
        }

        public static void EnterCoachClass(string User_Name)
        {
            for (int i = 0; i < Count_Coach; i++)
            {
                if (CoachUser[i] != null && CoachUser[i].Name == User_Name)
                {
                    Coach.UI_Coach();
                    return;
                }
            }
            Console.ForegroundColor = ConsoleColor.Red;
            Console.ResetColor();
            Console.WriteLine("Coach not found.");
        }


        delegate void UI_d();

        public static void EnterTraineeClass(string User_Name)
        {

            UI_d TU = Trainee.UI_Trainee;
            for (int i = 0; i < CountLevelOne; i++)
            {
                if (TraineeLevelOne[i] != null && TraineeLevelOne[i].Name == User_Name)
                {
                    TU();
                    return;
                }
            }
            for (int i = 0; i < CountLevelTwo; i++)
            {
                if (TraineeLevelTwo[i] != null && TraineeLevelTwo[i].Name == User_Name)
                {
                    TU();
                    return;
                }
            }
            Console.ForegroundColor = ConsoleColor.Red;
            Console.ResetColor();
            Console.WriteLine("Trainee not found.");
        }
    }
}


