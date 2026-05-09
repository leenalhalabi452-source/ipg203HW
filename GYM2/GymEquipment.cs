using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYM2
{


    internal class GymEquipment : GymMember
    {
        public string Brand { get; set; }
        public bool IsReserved { get; private set; }
        public static string EquipmentManagerName { get; set; }
        public static bool EquipmentAvailable { get; set; } = false;
        private static GymEquipment[] equipments = new GymEquipment[100];
        private static int equipmentCount = 0;

        public override void DisplayInfo()
        {
            Console.Write("Equipment Name: " + Name + " Brand: " + Brand);
            if (IsReserved)
            {
                Console.WriteLine(", Is reserved: Yes");
            }
            else
            {
                Console.WriteLine(", Is reserved: No");
            }
        }

        public static void ReserveEquipment(string equipmentName)
        {
            for (int i = 0; i < equipments.Length; i++)
            {
                if (equipments[i] != null && equipments[i].Name == equipmentName)
                {
                    if (equipments[i].IsReserved)
                    {
                        Console.WriteLine("This equipment is already reserved");
                    }
                    else
                    {
                        equipments[i].IsReserved = true;
                        Console.WriteLine("The equipment has been reserved");
                    }
                    return;
                }
            }
            Console.WriteLine("Equipment not found");
        }

        public static void ReturnEquipment(string equipmentName)
        {
            for (int i = 0; i < equipments.Length; i++)
            {
                if (equipments[i] != null && equipments[i].Name == equipmentName)
                {
                    if (!equipments[i].IsReserved)
                    {
                        Console.WriteLine("This equipment was not reserved");
                    }
                    else
                    {
                        equipments[i].IsReserved = false;
                        Console.WriteLine("The equipment has been returned");
                    }
                    return;
                }
            }
            Console.WriteLine("Equipment not found");
        }

        public static void AddEquipment()
        {
            if (equipmentCount != 100)
            {
                equipments[equipmentCount] = new GymEquipment();
                Console.WriteLine("Equipment Name:");
                equipments[equipmentCount].Name = Console.ReadLine();
                Console.WriteLine("Equipment Brand:");
                equipments[equipmentCount].Brand = Console.ReadLine();
                equipmentCount++;
                return;
            }
        }

        public static void EditEquipment()
        {
            Console.WriteLine("Enter equipment name to edit:");
            string a = Console.ReadLine();
            for (int i = 0; i < equipments.Length; i++)
            {
                if (equipments[i] != null && equipments[i].Name == a)
                {
                    Console.WriteLine("Enter new name:");
                    equipments[i].Name = Console.ReadLine();
                    Console.WriteLine("Done");
                    return;
                }
            }
            Console.WriteLine("Not Found");
        }

        public static void RemoveEquipment()
        {
            Console.WriteLine("Enter equipment name to remove:");
            string a = Console.ReadLine();
            for (int i = 0; i < equipments.Length; i++)
            {
                if (equipments[i] != null && equipments[i].Name == a)
                {
                    equipments[i] = null;
                    Console.WriteLine("Done");
                    return;
                }
            }
            Console.WriteLine("Not Found");
        }

        public static void ViewAllEquipments()
        {
            Console.WriteLine("All Equipments:");
            for (int i = 0; i < equipmentCount; i++)
            {
                if (equipments[i] != null)
                {
                    equipments[i].DisplayInfo();
                }
            }
        }

        public static void UI_GymEquipment()
        {
            Console.WriteLine("1- Add Equipment");
            Console.WriteLine("2- Remove Equipment");
            Console.WriteLine("3- Edit Equipment");
            Console.WriteLine("4- Reserve Equipment");
            Console.WriteLine("5- View All Equipments");
            Console.WriteLine("6- Exit");
            switch (Console.ReadLine())
            {
                case "1":
                    AddEquipment();
                    break;
                case "2":
                    RemoveEquipment();
                    break;
                case "3":
                    EditEquipment();
                    break;
                case "4":
                    Console.WriteLine("Enter equipment name to reserve:");
                    string equipmentName = Console.ReadLine();
                    GymEquipment.ReserveEquipment(equipmentName);
                    break;
                case "5":
                    ViewAllEquipments();
                    break;
                case "6":
                    Control.UI();
                    return;
                default:
                    Console.WriteLine("Try Again");
                    break;
            }
            UI_GymEquipment();
        }
    }
}


