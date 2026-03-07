using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_Reservation_System
{
    public class Hotel
    {
        public int HotelId { get; set; }

        public string HotelName { get; set; }

        public string Location { get; set; }

        public List<Room> Rooms { get; set; }

        public List<Customer> Customers { get; set; }

        public List<Reservation> Reservations { get; set; }

        public Hotel()
        {
            Rooms = new List<Room>();
            Customers = new List<Customer>();
            Reservations = new List<Reservation>();
        }

        public void AddRoom(Room room)
        {
            Rooms.Add(room);
            Console.WriteLine("Room added successfully.");
        }

        public void ShowAllRooms()
        {
            Console.WriteLine("All Rooms:");
            foreach (Room room in Rooms)
            {
                room.GetRoomDetails();
                Console.WriteLine("--------------------");
            }
        }

        public void ShowAvailableRooms()
        {
            Console.WriteLine("Available Rooms:");
            foreach (Room room in Rooms)
            {
                if (room.IsAvailable)
                {
                    room.GetRoomDetails();
                    Console.WriteLine("--------------------");
                }
            }
        }

        public void AddCustomer(Customer customer)
        {
            Customers.Add(customer);
            Console.WriteLine("Customer added successfully.");
        }

        public void ShowAllCustomers()
        {
            Console.WriteLine("All Customers:");
            foreach (Customer customer in Customers)
            {
                customer.GetCustomerDetails();
                Console.WriteLine("--------------------");
            }
        }

        public void AddReservation(Reservation reservation)
        {
            Reservations.Add(reservation);
            reservation.Room.MarkAsBooked();
            Console.WriteLine("Reservation added successfully.");
        }

        public void CancelReservation(int reservationId)
        {
            foreach (Reservation reservation in Reservations)
            {
                if (reservation.ReservationId == reservationId)
                {
                    reservation.CancelReservation();
                    reservation.Room.MarkAsAvailable();
                    return;
                }
            }

            Console.WriteLine("Reservation not found.");
        }

        public void ShowAllReservations()
        {
            Console.WriteLine("All Reservations:");
            foreach (Reservation reservation in Reservations)
            {
                reservation.GetReservationDetails();
                Console.WriteLine("--------------------");
            }
        }
    }
}



