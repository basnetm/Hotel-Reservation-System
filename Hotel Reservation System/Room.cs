using Hotel_Reservation_System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_Reservation_System
{
    public class Room
    {
        public int RoomId { get; set; } 
        public int RoomNumber { get; set; }

        public string RoomType        { get; set; }

        public decimal PricePerNight   { get; set; }

        public bool IsAvailable    { get; set; }

        public int Capacity {  get; set; }
        public int FloorNumber { get; set; }


        public void CheckAvailability()
        {
            if (!IsAvailable)
            {
                Console.WriteLine("sorry room is not available right now");
            }
            else {

                Console.WriteLine("Room is available.");
                Console.WriteLine($"Room Number: {RoomNumber}");
                Console.WriteLine($"Price Per Night: {PricePerNight}");
                Console.WriteLine($"Capacity: {Capacity} guests");
                Console.WriteLine($"Floor: {FloorNumber}");
            }


        }

        public void MarkAsBooked()
        {
            if (!IsAvailable)
            {
                Console.WriteLine("Sorry, the room is already booked.");
            }
            else
            {
                IsAvailable = false;

                Console.WriteLine("Room successfully booked.");
                Console.WriteLine($"Room Number: {RoomNumber}");
                Console.WriteLine($"Price Per Night: {PricePerNight}");
                Console.WriteLine($"Capacity: {Capacity} guests");
                Console.WriteLine($"Floor: {FloorNumber}");
            }
        }

        public void MarkAsAvailable()
        {
            if (IsAvailable)
            {
                Console.WriteLine("Room is already available.");
            }
            else
            {
                IsAvailable = true;

                Console.WriteLine("Room is now available.");
                Console.WriteLine($"Room Number: {RoomNumber}");
            }
        }

        public void GetRoomDetails()
        {
            Console.WriteLine("Room Details:");
            Console.WriteLine($"Room ID: {RoomId}");
            Console.WriteLine($"Room Number: {RoomNumber}");
            Console.WriteLine($"Room Type: {RoomType}");
            Console.WriteLine($"Price Per Night: {PricePerNight}");
            Console.WriteLine($"Capacity: {Capacity} guests");
            Console.WriteLine($"Floor Number: {FloorNumber}");
            Console.WriteLine($"Available: {IsAvailable}");
        }



    }

}



