using BLL.Services;
using DAL;
using PL.Helpers;

namespace PL
{
    class Program
    {
        static void Main()
        {
            System.Console.OutputEncoding = System.Text.Encoding.UTF8;

            var trainRepo = new TrainRepository();
            var routeRepo = new RouteRepository();
            var customerRepo = new CustomerRepository();
            var bookingRepo = new BookingRepository();

            var bookingService = new BookingService(bookingRepo, trainRepo, customerRepo, routeRepo);

            Menu.ShowMainMenu(trainRepo, routeRepo, customerRepo, bookingService);
        }
    }
}