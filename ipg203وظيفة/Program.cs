using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using System;
using System.Collections.Generic;

namespace ipg203
{
    class Program
    {
        static void Main(string[] args)
        {
            // ربط الحدث
            FlightAlert.OnLowSeats += (message) => Console.WriteLine(message);

            // إنشاء العميل
            Customer customer = new Customer { CustomerId = 1, Name = "Ahmed", Email = "ahmed@email.com" };

            // إنشاء الرحلات
            FlightBase domesticFlight = new DomesticFlight
            {
                FlightId =101, 
                FlightNumber = "DXB001",
                DepartureCity = "Dubai",
                ArrivalCity = "Sharjah",
                DepartureTime = DateTime.Now.AddHours(1),
                ArrivalTime = DateTime.Now.AddHours(2),
                AvailableSeats = 3 // أقل من 5، سيتحقق التفويض
            };

            FlightBase internationalFlight = new InternationalFlight
            {
                FlightId = 102,
                FlightNumber = "LHR123",
                DepartureCity = "London",
                ArrivalCity = "Dubai",

                DepartureTime = DateTime.Now.AddHours(5),
                ArrivalTime = DateTime.Now.AddHours(9),
                AvailableSeats = 10
            };

            FlightBase charterFlight = new CharterFlight
            {
                FlightId = 103,
                FlightNumber = "CHR456",
                DepartureCity = "New York",
                ArrivalCity = "Dubai",
                DepartureTime = DateTime.Now.AddHours(8),
                ArrivalTime = DateTime.Now.AddHours(12),
                AvailableSeats = 1 // أقل من 5، سيتحقق التفويض
            };


            // إضافة الرحلات إلى مدير الرحلات
            FlightManager flightManager = new FlightManager();
            flightManager.AddFlight(domesticFlight);
            flightManager.AddFlight(internationalFlight);
            flightManager.AddFlight(charterFlight);

            // عرض تفاصيل جميع الرحلات
            flightManager.DisplayAllFlightDetails();

            // استخدام خاصية ساكنة لحساب إجمالي الرحلات
            Console.WriteLine("Total Flights: "+FlightManager.TotalFlights);

            // التحقق من صحة البيانات (مثال)
            Console.WriteLine("Is valid flight number: "+ValidationHelper.IsValidFlightNumber(domesticFlight.FlightNumber));
        }
    }

    public interface IFlightOperations
    {
        void AddFlight(FlightBase flight);
        void BookTicket(int flightId, Customer customer);
        void CancelBooking(int bookingId);
        void DisplayFlightDetails(int flightId); // دالة لعرض تفاصيل الرحلة
    }

    public abstract class FlightBase : IFlightOperations
    {

        private int flightId;
        private string flightNumber;
        private string departureCity;
        private string arrivalCity;
        private DateTime departureTime;
        private DateTime arrivalTime;
        private int availableSeats;

        public int FlightId
        {
            get { return flightId; }
            set { flightId = value; }
        }

        public string FlightNumber
        {
            get { return flightNumber; }
            set { flightNumber = value; }
        }

        public string DepartureCity

        {
            get { return departureCity; }
            set { departureCity = value; }
        }

        public string ArrivalCity
        {
            get { return arrivalCity; }
            set { arrivalCity = value; }
        }

        public DateTime DepartureTime
        {
            get { return departureTime; }
            set { departureTime = value; }
        }

        public DateTime ArrivalTime
        {
            get { return arrivalTime; }
            set { arrivalTime = value; }

        }

        public int AvailableSeats
        {
            get { return availableSeats; }
            set { availableSeats = value; }
        }

        public abstract void DisplayFlightDetails(int flightId);

        public void AddFlight(FlightBase flight)
        {
            Console.WriteLine("Adding flight {flight.FlightNumber} from {flight.DepartureCity} to {flight.ArrivalCity}");
        }

        public void BookTicket(int flightId, Customer customer)

        {
            Console.WriteLine("Booking ticket for {customer.Name} on flight {flightId}");
        }

        public void CancelBooking(int bookingId)
        {
            Console.WriteLine("Cancelling booking {bookingId}");
        }
    }

    public class DomesticFlight : FlightBase
    {
        public override void DisplayFlightDetails(int flightId)
        {
            Console.WriteLine("[Domestic Flight] ID: {flightId}, Flight: {FlightNumber} from {DepartureCity} to {ArrivalCity}");

            Console.WriteLine("Departure: {DepartureTime}, Arrival: {ArrivalTime}, Available Seats: {AvailableSeats}");
            FlightAlert.CheckSeatsAvailability(this); // تحقق من المقاعد
        }
    }

    public class InternationalFlight : FlightBase
    {
        public override void DisplayFlightDetails(int flightId)
        {
            Console.WriteLine("[International Flight] ID: {flightId}, Flight: {FlightNumber} from {DepartureCity} to {ArrivalCity}");
            Console.WriteLine("Departure: {DepartureTime}, Arrival: {ArrivalTime}, Available Seats: {AvailableSeats}");

            FlightAlert.CheckSeatsAvailability(this); // تحقق من المقاعد
        }
    }

    public class CharterFlight : FlightBase
    {
        public override void DisplayFlightDetails(int flightId)
        {
            Console.WriteLine("[Charter Flight] ID: {flightId}, Flight: {FlightNumber} from {DepartureCity} to {ArrivalCity}");
            Console.WriteLine("Departure: {DepartureTime}, Arrival: {ArrivalTime}, Available Seats: {AvailableSeats}");
            FlightAlert.CheckSeatsAvailability(this); // تحقق من المقاعد
        }

    }

    public class FlightManager
    {
        private List<FlightBase> flights;

        public FlightManager()
        {
            flights = new List<FlightBase>();
        }

        // إضافة رحلة
        public void AddFlight(FlightBase flight)
        {
            flights.Add(flight);
            Console.WriteLine("Flight"+ flight.FlightNumber +"added");
        }

        // عرض تفاصيل جميع الرحلات
        public void DisplayAllFlightDetails()

        {
            foreach (var flight in flights)
            {
                flight.DisplayFlightDetails(flight.FlightId);
            }
        }

        // خاصية ساكنة لحساب إجمالي الرحلات
        public static int TotalFlights
        {
            get { return FlightCollection.Flights.Count; }
        }
    }

    // تفويض (Delegate)
    public delegate void FlightSeatAlert(string message);

    // إطلاق الحدث عند تحقق شرط معين

    public class FlightAlert
    {
        public static event FlightSeatAlert OnLowSeats;

        public static void CheckSeatsAvailability(FlightBase flight)
        {
            if (flight.AvailableSeats < 5)
            {
                OnLowSeats("Warning: Flight {flight.FlightNumber} has less than 5 available seats!");
            }
        }
    }

    // فئة للتحقق من صحة البيانات
    public static class ValidationHelper
    {
        public static bool 

IsValidFlightNumber(string flightNumber)
        {
            return !string.IsNullOrEmpty(flightNumber);
        }
    }

    // فئة العميل
    public class Customer
    {
        public int CustomerId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
    }

    // فئة مجموعة الرحلات (أضفها لتخزين الرحلات)
    public static class FlightCollection
    {
        public static List<FlightBase> Flights = new List<FlightBase>();
    }

}


