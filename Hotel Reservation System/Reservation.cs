using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_Reservation_System
{
    public class Reservation
    {
        public int ReservationId { get; set; }

        public Customer Customer { get; set; }

        public Room Room { get; set; }

        public DateTime CheckInDate { get; set; }

        public DateTime CheckOutDate { get; set; }

        public int NumberOfGuests { get; set; }

        public decimal TotalPrice { get; set; }

        public string ReservationStatus { get; set; }

        public DateTime BookingDate { get; set; }

        public string PaymentStatus { get; set; }

        public void CalculateTotalPrice()
        {
            int totalDays = (CheckOutDate - CheckInDate).Days;
            TotalPrice = totalDays * Room.PricePerNight;
            Console.WriteLine($"Total Price: {TotalPrice}");
        }

        public void ConfirmReservation()
        {
            ReservationStatus = "Confirmed";
            Console.WriteLine("Reservation confirmed successfully.");
        }

        public void CancelReservation()
        {
            ReservationStatus = "Cancelled";
            Console.WriteLine("Reservation has been cancelled.");
        }

        public void GetReservationDetails()
        {
            Console.WriteLine("Reservation Details:");
            Console.WriteLine($"Reservation ID: {ReservationId}");
            Console.WriteLine($"Customer Name: {Customer.FirstName} {Customer.LastName}");
            Console.WriteLine($"Room Number: {Room.RoomNumber}");
            Console.WriteLine($"Room Type: {Room.RoomType}");
            Console.WriteLine($"Check-In Date: {CheckInDate}");
            Console.WriteLine($"Check-Out Date: {CheckOutDate}");
            Console.WriteLine($"Number Of Guests: {NumberOfGuests}");
            Console.WriteLine($"Total Price: {TotalPrice}");
            Console.WriteLine($"Reservation Status: {ReservationStatus}");
            Console.WriteLine($"Booking Date: {BookingDate}");
            Console.WriteLine($"Payment Status: {PaymentStatus}");
        }
    }
}
