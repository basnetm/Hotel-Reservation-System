// See https://aka.ms/new-console-template for more information
using Hotel_Reservation_System;

using System;

            Hotel hotel = new Hotel();
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n===== HOTEL RESERVATION SYSTEM =====");
                Console.WriteLine("1. Add Room");
                Console.WriteLine("2. Show Available Rooms");
                Console.WriteLine("3. Add Customer");
                Console.WriteLine("4. Make Reservation");
                Console.WriteLine("5. Show Reservations");
                Console.WriteLine("6. Cancel Reservation");
                Console.WriteLine("7. Exit");

                Console.Write("Enter your choice: ");
                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Room room = new Room();

                        Console.Write("Room ID: ");
                        room.RoomId = int.Parse(Console.ReadLine());

                        Console.Write("Room Number: ");
                        room.RoomNumber = int.Parse(Console.ReadLine());

                        Console.Write("Room Type: ");
                        room.RoomType = Console.ReadLine();

                        Console.Write("Price Per Night: ");
                        room.PricePerNight = decimal.Parse(Console.ReadLine());

                        Console.Write("Capacity: ");
                        room.Capacity = int.Parse(Console.ReadLine());

                        Console.Write("Floor Number: ");
                        room.FloorNumber = int.Parse(Console.ReadLine());

                        room.IsAvailable = true;

                        hotel.AddRoom(room);
                        break;

                    case 2:
                        hotel.ShowAvailableRooms();
                        break;

                    case 3:
                        Customer customer = new Customer();

                        Console.Write("Customer ID: ");
                        customer.CustomerId = int.Parse(Console.ReadLine());

                        Console.Write("First Name: ");
                        customer.FirstName = Console.ReadLine();

                        Console.Write("Last Name: ");
                        customer.LastName = Console.ReadLine();

                        Console.Write("Phone Number: ");
                        customer.PhoneNumber = Console.ReadLine();

                        Console.Write("Email: ");
                        customer.Email = Console.ReadLine();

                        hotel.AddCustomer(customer);
                        break;

                    case 4:
                        Reservation reservation = new Reservation();

                        Console.Write("Reservation ID: ");
                        reservation.ReservationId = int.Parse(Console.ReadLine());

                        Console.Write("Enter Customer Index: ");
                        int cIndex = int.Parse(Console.ReadLine());

                        Console.Write("Enter Room Index: ");
                        int rIndex = int.Parse(Console.ReadLine());

                        reservation.Customer = hotel.Customers[cIndex];
                        reservation.Room = hotel.Rooms[rIndex];

                        Console.Write("Check-in Date (yyyy-mm-dd): ");
                        reservation.CheckInDate = DateTime.Parse(Console.ReadLine());

                        Console.Write("Check-out Date (yyyy-mm-dd): ");
                        reservation.CheckOutDate = DateTime.Parse(Console.ReadLine());

                        reservation.CalculateTotalPrice();
                        reservation.ConfirmReservation();

                        hotel.AddReservation(reservation);
                        break;

                    case 5:
                        hotel.ShowAllReservations();
                        break;

                    case 6:
                        Console.Write("Enter Reservation ID to cancel: ");
                        int resId = int.Parse(Console.ReadLine());
                        hotel.CancelReservation(resId);
                        break;

                    case 7:
                        running = false;
                        Console.WriteLine("Exiting system...");
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
     