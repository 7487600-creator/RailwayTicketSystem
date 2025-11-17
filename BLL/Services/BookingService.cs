using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models;
using DAL;
using BLL.Exceptions;

namespace BLL.Services
{
    public class BookingService
    {
        private readonly IRepository<Booking> _bookingRepo;
        private readonly IRepository<Train> _trainRepo;
        private readonly IRepository<Customer> _customerRepo;
        private readonly IRepository<Route> _routeRepo;

        public BookingService(
            IRepository<Booking> bookingRepo,
            IRepository<Train> trainRepo,
            IRepository<Customer> customerRepo,
            IRepository<Route> routeRepo)
        {
            _bookingRepo = bookingRepo;
            _trainRepo = trainRepo;
            _customerRepo = customerRepo;
            _routeRepo = routeRepo;
        }

        public void CreateBooking(Booking booking)
        {
            var route = _routeRepo.GetById(booking.RouteId)
                ?? throw new ArgumentException("Маршрут не знайдено");

            var train = _trainRepo.GetById(route.TrainId)
                ?? throw new ArgumentException("Потяг не знайдено");

            if (train.AvailableSeats <= 0)
                throw new OverCapacityException("Немає вільних місць!");

            var customer = _customerRepo.GetById(booking.CustomerId)
                ?? throw new ArgumentException("Клієнта не знайдено");

            if (booking.Date < DateTime.Today)
                throw new ArgumentException("Дата в минулому!");

            booking.Price = CalculatePrice(booking.Class, route);
            booking.Status = BookingStatus.Confirmed;

            _bookingRepo.Add(booking);
            train.AvailableSeats--;
            _trainRepo.Update(train);
        }

        private decimal CalculatePrice(string cls, Route route)
        {
            decimal basePrice = 300m;
            decimal classCoef = cls switch
            {
                "Плацкарт" => 1.0m,
                "Купе" => 1.6m,
                "СВ" => 2.8m,
                _ => 1.0m
            };
            decimal hours = (decimal)(route.Arrival - route.Departure).TotalHours;
            return basePrice * classCoef * (1 + hours / 10);
        }

        public void CancelBooking(int id)
        {
            var booking = _bookingRepo.GetById(id)
                ?? throw new ArgumentException("Бронювання не знайдено");

            if (booking.Status == BookingStatus.Cancelled)
                throw new InvalidOperationException("Вже скасовано");

            booking.Status = BookingStatus.Cancelled;
            _bookingRepo.Update(booking);

            var route = _routeRepo.GetById(booking.RouteId);
            if (route != null)
            {
                var train = _trainRepo.GetById(route.TrainId);
                if (train != null)
                {
                    train.AvailableSeats++;
                    _trainRepo.Update(train);
                }
            }
        }

        public List<Booking> SearchByCustomer(int customerId)
        {
            return _bookingRepo.Find(b => b.CustomerId == customerId).ToList();
        }
    }
}
