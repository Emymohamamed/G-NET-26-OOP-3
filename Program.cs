using System.ComponentModel;
using System.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Session3OOP
{
    enum TicketType
    {
        Standard,
        VIP,
        IMAX
    }

    struct SeatLocation
    {
        public char Row;
        public int Number;

        public override string ToString()
        {
            return $"{Row}-{Number}";
        }
    }
    internal class Program
    {


        static void Main(string[] args)
        {
            #region Q1
            // Q1
            /*Owner و Balance معمولين public → أي كود خارجي يقدر يغيرهم مباشرة.

            مفيش أي Validation عند السحب (ممكن الرصيد يبقى بالسالب).

            b) الحل:

            نخلي الـ fields private

            نستخدم Properties للتحكم في القراءة والتعديل

            نضيف Validation في Withdraw

            c) ليه الـ public fields غلط؟

            بتكسر مبدأ Encapsulation

            مفيش تحكم أو حماية على الداتا

            */
            #endregion
            #region Q2
            /* 
             Field	 
            Direct data 
            No validation	
            Breaks encapsulation	
                                property
                        storage	Controlled access
                        Can validate
                        Enforces encapsulation
            ex:public double Area
            {
                get { return width * height; }*/
            #endregion
            #region q3
            /* a)An indexer lets an object be accessed using array-like syntax ([]), just like lists or arrays.
            يخلّي الكلاس يتعامل كأنه Array
            b)    register[10] = "Ali";
            if(index >= 0 && index < names.Length)
            c)اه ممكن أكتر من Indexer*/
            #endregion
            #region q4
            /*static TotalOrders مشتركة بين كل الـ Objects

               Item خاصة بكل Object
            لا  
            لأن الـ static method بتتعامل مع الكلاس مش Object معين
            */
            #endregion





            Cinema cinema = new Cinema();

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Enter data for Ticket {i + 1}:");

                Console.Write("Movie Name: ");
                string movie = Console.ReadLine();

                Console.Write("Ticket Type (0=Standard,1=VIP,2=IMAX): ");
                TicketType type = (TicketType)int.Parse(Console.ReadLine());

                Console.Write("Seat Row (A-Z): ");
                char row = char.Parse(Console.ReadLine());

                Console.Write("Seat Number: ");
                int number = int.Parse(Console.ReadLine());

                Console.Write("Price: ");
                double price = double.Parse(Console.ReadLine());

                SeatLocation seat = new SeatLocation { Row = row, Number = number };
                Ticket ticket = new Ticket(movie, type, seat, price);

                cinema.AddTicket(ticket);
            }

            Console.WriteLine("\n========== All Tickets ==========");
            for (int i = 0; i < 3; i++)
            {
                Ticket t = cinema[i];
                Console.WriteLine(
                    $"Ticket #{t.TicketId} | {t.MovieName} | {t.Type} | Seat: {t.Seat} | Price: {t.Price} EGP | After Tax: {t.PriceAfterTax}"
                );
            }

            Console.Write("\nEnter movie name to search: ");
            string search = Console.ReadLine();

            Ticket found = cinema.GetMovieByName(search);
            if (found != null)
                Console.WriteLine($"Found: Ticket #{found.TicketId} | {found.MovieName}");
            else
                Console.WriteLine("Not Found");

            Console.WriteLine("\nTotal Tickets Sold: " + Ticket.GetTotalTicketsSold());

            Console.WriteLine("Booking Reference 1: " + BookingHelper.GenerateBookingReference());
            Console.WriteLine("Booking Reference 2: " + BookingHelper.GenerateBookingReference());

            Console.WriteLine(
                "Group Discount (5 tickets x 80): " +
                BookingHelper.CalcGroupDiscount(5, 80)
            );
        }
    }
}
   