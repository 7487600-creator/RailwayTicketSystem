using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models;
using BLL.Services;
using DAL;
using PL.Helpers;

namespace PL
{
    public static class Menu
    {
        public static void ShowMainMenu(
            TrainRepository trainRepo,
            RouteRepository routeRepo,
            CustomerRepository customerRepo,
            BookingService bookingService)
        {
            SeedData(trainRepo, routeRepo);

            bool running = true;
            while (running)
            {
                Console.Clear();
                Console.WriteLine("=== ЗАЛІЗНИЧНА КАСА ===");
                Console.WriteLine("1. Додати потяг");
                Console.WriteLine("2. Додати маршрут");
                Console.WriteLine("3. Зареєструвати клієнта");
                Console.WriteLine("4. Забронювати квиток");
                Console.WriteLine("5. Скасувати бронювання");
                Console.WriteLine("6. Мої квитки");
                Console.WriteLine("7. Переглянути потяги");
                Console.WriteLine("0. Вихід");
                Console.Write("Вибір: ");

                var choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1": AddTrain(trainRepo); break;
                        case "2": AddRoute(trainRepo, routeRepo); break;
                        case "3": AddCustomer(customerRepo); break;
                        case "4": CreateBooking(trainRepo, routeRepo, customerRepo, bookingService); break;
                        case "5": CancelBooking(bookingService); break;
                        case "6": ViewMyBookings(customerRepo, bookingService, routeRepo, trainRepo); break;
                        case "7": ViewTrains(trainRepo); break;
                        case "0": running = false; break;
                    }
                }
                catch (Exception ex)
                {
                    ConsoleHelper.Error(ex.Message);
                }

                if (running) ConsoleHelper.Pause();
            }
        }

        private static void SeedData(TrainRepository trainRepo, RouteRepository routeRepo)
        {
            if (!trainRepo.GetAll().Any())
            {
                var train = new Train { Number = "101", Type = "Інтерсіті", Capacity = 50, AvailableSeats = 50 };
                trainRepo.Add(train);
                routeRepo.Add(new Route { From = "Київ", To = "Львів", Departure = DateTime.Today.AddHours(8), Arrival = DateTime.Today.AddHours(14), TrainId = train.Id });
            }
        }

        private static void AddTrain(TrainRepository repo)
        {
            Console.Write("Номер: "); var num = Console.ReadLine() ?? string.Empty;
            Console.Write("Тип: "); var type = Console.ReadLine() ?? string.Empty;
            Console.Write("Місткість: "); var cap = int.Parse(Console.ReadLine() ?? "0");
            repo.Add(new Train { Number = num, Type = type, Capacity = cap, AvailableSeats = cap });
            ConsoleHelper.Success("Потяг додано!");
        }

        private static void AddRoute(TrainRepository trainRepo, RouteRepository routeRepo)
        {
            ConsoleHelper.ShowList("Потяги", trainRepo.GetAll(), t => $"{t.Id}. {t.Number}");
            Console.Write("ID потяга: "); int trainId = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Від: "); var from = Console.ReadLine() ?? string.Empty;
            Console.Write("До: "); var to = Console.ReadLine() ?? string.Empty;
            Console.Write("Відправлення (yyyy-MM-dd HH:mm): "); var dep = DateTime.Parse(Console.ReadLine() ?? DateTime.Now.ToString());
            Console.Write("Прибуття: "); var arr = DateTime.Parse(Console.ReadLine() ?? DateTime.Now.ToString());
            routeRepo.Add(new Route { From = from, To = to, Departure = dep, Arrival = arr, TrainId = trainId });
            ConsoleHelper.Success("Маршрут додано!");
        }

        private static void AddCustomer(CustomerRepository repo)
        {
            Console.Write("ПІБ: "); var name = Console.ReadLine() ?? string.Empty;
            Console.Write("Паспорт: "); var pass = Console.ReadLine() ?? string.Empty;
            Console.Write("Email: "); var email = Console.ReadLine() ?? string.Empty;
            repo.Add(new Customer { FullName = name, Passport = pass, Email = email });
            ConsoleHelper.Success("Клієнта зареєстровано!");
        }

        private static void CreateBooking(TrainRepository trainRepo, RouteRepository routeRepo, CustomerRepository customerRepo, BookingService service)
        {
            ConsoleHelper.ShowList("Потяги", trainRepo.GetAll(), t => $"{t.Id}. {t.Number}, Вільно: {t.AvailableSeats}");
            Console.Write("ID потяга: "); int trainId = int.Parse(Console.ReadLine() ?? "0");

            var routes = routeRepo.Find(r => r.TrainId == trainId).ToList();
            ConsoleHelper.ShowList("Маршрути", routes, r => $"{r.Id}. {r.From} → {r.To} ({r.Departure:dd.MM HH:mm})");
            Console.Write("ID маршруту: "); int routeId = int.Parse(Console.ReadLine() ?? "0");

            ConsoleHelper.ShowList("Клієнти", customerRepo.GetAll(), c => $"{c.Id}. {c.FullName}");
            Console.Write("ID клієнта: "); int custId = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Клас (Плацкарт/Купе/СВ): "); string cls = Console.ReadLine() ?? "Плацкарт";
            Console.Write("Місце: "); string seat = Console.ReadLine() ?? string.Empty;

            var booking = new Booking
            {
                CustomerId = custId,
                RouteId = routeId,
                Class = cls,
                Seat = seat,
                Date = DateTime.Today.AddDays(1)
            };

            service.CreateBooking(booking);
            ConsoleHelper.Success($"Квиток заброньовано! Ціна: {booking.Price} грн");
        }

        private static void CancelBooking(BookingService service)
        {
            Console.Write("ID бронювання: "); int id = int.Parse(Console.ReadLine() ?? "0");
            service.CancelBooking(id);
            ConsoleHelper.Success("Скасовано!");
        }

        private static void ViewMyBookings(CustomerRepository customerRepo, BookingService service, RouteRepository routeRepo, TrainRepository trainRepo)
        {
            ConsoleHelper.ShowList("Клієнти", customerRepo.GetAll(), c => $"{c.Id}. {c.FullName}");
            Console.Write("ID клієнта: "); int id = int.Parse(Console.ReadLine() ?? "0");
            var bookings = service.SearchByCustomer(id);
            foreach (var b in bookings)
            {
                var route = routeRepo.GetById(b.RouteId);
                var train = route != null ? trainRepo.GetById(route.TrainId) : null;
                Console.WriteLine($"#{b.Id} | {route?.From ?? "Невідомо"}→{route?.To ?? "Невідомо"} | {train?.Number ?? "Невідомо"} | {b.Class} | {b.Status} | {b.Price} грн");
            }
        }

        private static void ViewTrains(TrainRepository repo)
        {
            ConsoleHelper.ShowList("Потяги", repo.GetAll(), t => $"{t.Id}. {t.Number} ({t.Type}), Вільно: {t.AvailableSeats}/{t.Capacity}");
        }
    }
}
