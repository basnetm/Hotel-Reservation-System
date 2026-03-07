using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_Reservation_System
{
    public class SuiteRoom:Room
    {
        public bool HasLivingRoom { get; set; }

        public bool HasKitchen { get; set; }

        public bool HasJacuzzi { get; set; }

        public bool HasPrivateTerrace { get; set; }

        public int NumberOfBedrooms { get; set; }

        public void ShowSuiteRoomFeatures()
        {
            Console.WriteLine("Suite Room Features:");
            Console.WriteLine($"Living Room: {HasLivingRoom}");
            Console.WriteLine($"Kitchen: {HasKitchen}");
            Console.WriteLine($"Jacuzzi: {HasJacuzzi}");
            Console.WriteLine($"Private Terrace: {HasPrivateTerrace}");
            Console.WriteLine($"Number of Bedrooms: {NumberOfBedrooms}");
        }
    }
}
