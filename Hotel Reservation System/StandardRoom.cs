using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_Reservation_System
{
    public class StandardRoom:Room
    {
        public bool HasTV { get; set; }

        public bool HasWiFi { get; set; }

        public bool HasAirConditioning { get; set; }

        public bool HasPrivateBathroom { get; set; }

        public string BedType { get; set; }


        public void ShowStandardRoomFeatures()
        {
            Console.WriteLine("Standard Room Features:");
            Console.WriteLine($"TV: {HasTV}");
            Console.WriteLine($"WiFi: {HasWiFi}");
            Console.WriteLine($"Air Conditioning: {HasAirConditioning}");
            Console.WriteLine($"Private Bathroom: {HasPrivateBathroom}");
            Console.WriteLine($"Bed Type: {BedType}");
        }
    }
}
