using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_Reservation_System
{
    public class DeluxeRoom:Room
    {
        public bool HasMiniBar { get; set; }

        public bool HasBalcony { get; set; }

        public bool HasSeaView { get; set; }

        public bool HasWorkDesk { get; set; }

        public bool HasCoffeeMaker { get; set; }

        public void ShowDeluxeRoomFeatures()
        {
            Console.WriteLine("Deluxe Room Features:");
            Console.WriteLine($"Mini Bar: {HasMiniBar}");
            Console.WriteLine($"Balcony: {HasBalcony}");
            Console.WriteLine($"Sea View: {HasSeaView}");
            Console.WriteLine($"Work Desk: {HasWorkDesk}");
            Console.WriteLine($"Coffee Maker: {HasCoffeeMaker}");
        }
    }
}
