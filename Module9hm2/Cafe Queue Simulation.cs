using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module9hm2
{
    public class Customer
    {
        public string Name { get; set; }
        public bool HasReservation { get; set; }
        public DateTime ReservationTime { get; set; }

        public Customer(string name, bool hasReservation = false, DateTime reservationTime = default)
        {
            Name = name;
            HasReservation = hasReservation;
            ReservationTime = reservationTime;
        }

        public override string ToString()
        {
            return HasReservation ? $"{Name} (reserved at {ReservationTime:HH:mm})" : Name;
        }
    }
    public class CafeQueue
    {
        private Queue<Customer> regularQueue;
        private List<Customer> reservedCustomers;
        private int availableTables;
        private int totalTables;
        public CafeQueue(int totalTables)
        {
            this.totalTables = totalTables;
            availableTables = totalTables;
            regularQueue = new Queue<Customer>();
            reservedCustomers = new List<Customer>();
        }

        public void CustomerArrives(Customer customer)
        {
            if (customer.HasReservation)
            {
                reservedCustomers.Add(customer);
                reservedCustomers = reservedCustomers.OrderBy(c => c.ReservationTime).ToList();
                Console.WriteLine($"{customer} has arrived with a reservation.");
            }
            else
            {
                regularQueue.Enqueue(customer);
                Console.WriteLine($"{customer} has arrived without a reservation.");
            }
            AssignTables();
        }
        public void TableBecomesAvailable()
        {
            if (availableTables < totalTables)
            {
                availableTables++;
                Console.WriteLine("A table has become available.");
                AssignTables();
            }
        }
        private void AssignTables()
        {
            var currentTime = DateTime.Now;
            var readyReservations = reservedCustomers.Where(c => c.ReservationTime <= currentTime).ToList();
            foreach (var reservedCustomer in readyReservations)
            {
                if (availableTables > 0)
                {
                    reservedCustomers.Remove(reservedCustomer);
                    availableTables--;
                    Console.WriteLine($"{reservedCustomer.Name} got a table (reservation)");
                }
            }
            while (availableTables > 0 && regularQueue.Count > 0)
            {
                var customer = regularQueue.Dequeue();
                availableTables--;
                Console.WriteLine($"{customer.Name} got a table from queue");
            }
        }    
        public void DisplayQueueStatus()
        {
            Console.WriteLine($"\nCafe Status:");
            Console.WriteLine($"Available tables: {availableTables}/{totalTables}");
            Console.WriteLine($"People in queue: {regularQueue.Count}");
            Console.WriteLine($"Waiting with reservations: {reservedCustomers.Count}");

            if (regularQueue.Count > 0)
            {
                Console.WriteLine("Queue: " + string.Join(" → ", regularQueue));
            }
            if (reservedCustomers.Count > 0)
            {
                Console.WriteLine("Reservations: " + string.Join(", ", reservedCustomers));
            }
        }
    }
}
