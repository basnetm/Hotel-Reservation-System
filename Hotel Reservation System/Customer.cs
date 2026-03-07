using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_Reservation_System
{
    public class Customer
    {
        public int CustomerId { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string PhoneNumber { get; set; }

        public string Email { get; set; }

        public string Address { get; set; }

        public string Nationality { get; set; }

        public string IdentificationNumber { get; set; }

        public DateTime RegistrationDate { get; set; }

        public void GetCustomerDetails()
        {
            Console.WriteLine("Customer Details:");
            Console.WriteLine($"Customer ID: {CustomerId}");
            Console.WriteLine($"Name: {FirstName} {LastName}");
            Console.WriteLine($"Phone: {PhoneNumber}");
            Console.WriteLine($"Email: {Email}");
            Console.WriteLine($"Address: {Address}");
            Console.WriteLine($"Nationality: {Nationality}");
            Console.WriteLine($"ID Number: {IdentificationNumber}");
            Console.WriteLine($"Registration Date: {RegistrationDate}");
        }

    }
}
