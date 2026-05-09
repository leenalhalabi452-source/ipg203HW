using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYM2
{

    internal class GymAdmin : GymMember
    {
        public override void DisplayInfo()
        {
            Console.WriteLine("Admin Name : " + Name);
        }

        public static void AddCoach()
        {
            if (Control.Count >= Control.Count_Coach)
            {
                Console.WriteLine("Can't Add a New Coach, the maximum number is : " + Control.Count_Coach);
                return;
            }
            for (int i = 0; i < Control.Count_Coach; i++)
            {
                if (Control.CoachUser[i] == null)
                {
                    Console.Write("Add Coach Name : ");
                    Control.CoachUser[Control.Count] = new Coach();
                    Control.CoachUser[Control.Count].Name = Console.ReadLine();
                    Console.Write("Specialization : ");
                    Control.CoachUser[Control.Count].Specialization = Console.ReadLine();
                    Console.Write("Certification : ");
                    Control.CoachUser[Control.Count].Certification = Console.ReadLine();
                    Console.WriteLine("Added Successfully");
                    Control.Count++;
                    break;
                }
            }
        }

        public static void EditCoach()
        {
            Console.WriteLine("Add Coach Name : ");
            string coachName = Console.ReadLine();
            bool coachFound = false;
            for (int i = 0; i < Control.Count_Coach; i++)
            {
                if (Control.CoachUser[i] != null && Control.CoachUser[i].Name == coachName)
                {
                    coachFound = true;
                    Console.WriteLine("Add New Name : ");
                    Control.CoachUser[i].Name = Console.ReadLine();
                    Console.WriteLine("Add New Specialization : ");
                    Control.CoachUser[i].Specialization = Console.ReadLine();
                    Console.WriteLine("Done *_*");
                    break;
                }
            }
            if (!coachFound)
            {
                Console.WriteLine("Not Found This Coach ");
            }
        }

        public static void DeleteCoach()
        {
            Console.WriteLine("Add Coach Name : ");
            string coachName = Console.ReadLine();
            bool coachFound = false;
            for (int i = 0; i < Control.Count_Coach; i++)
            {
                if (Control.CoachUser[i] != null && Control.CoachUser[i].Name == coachName)
                {
                    coachFound = true;
                    Control.CoachUser[i] = null;
                    Console.WriteLine("Deleted Successfully");
                    break;
                }
            }
            if (!coachFound)
            {
                Console.WriteLine("Not Found This Coach ");
            }
        }

        public static void ViewAllCoaches()
        {
            Console.WriteLine("Coaches List : ");
            for (int i = 0; i < Control.Count_Coach; i++)
            {
                if (Control.CoachUser[i] != null)
                {
                    Control.CoachUser[i].DisplayInfo();
                }
            }
        }

        public static void AddEquipmentManager()
        {
            Console.Write("Enter Equipment Manager Name: ");
            string managerName = Console.ReadLine();
            GymEquipment.EquipmentManagerName = managerName;
            GymEquipment.EquipmentAvailable = true;
            Console.WriteLine("Equipment Manager added successfully.");
        }

        public static void AdminMenu()
        {
            Console.WriteLine("1- Add Coach 2- Edit Coach 3- Delete Coach 4- View all Coaches 5- View all Trainees 6- Add Equipment Manager 7- Exit");
            switch (Console.ReadLine())
            {
                case "1":
                    AddCoach();
                    break;
                case "2":
                    EditCoach();
                    break;
                case "3":
                    DeleteCoach();
                    break;
                case "4":
                    ViewAllCoaches();
                    break;
                case "5":
                    Coach.ViewAllTrainees();
                    break;
                case "6":
                    AddEquipmentManager();
                    break;
                case "7":
                    Control.UI();
                    break;
            }
            AdminMenu();
        }
    }
}