using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLL.Services;
using Models;
using BLL.Exceptions;
using DAL;
using Moq;
using NUnit.Framework;

namespace Tests
{
    [TestFixture]
    public class BookingServiceTests
    {
        [Test]
        public void CreateBooking_NoSeats_ThrowsOverCapacityException()
        {
            var train = new Train { Id = 1, AvailableSeats = 0 };
            var mockTrainRepo = new Mock<IRepository<Train>>();
            mockTrainRepo.Setup(r => r.GetById(1)).Returns(train);

            var route = new Route { Id = 1, TrainId = 1 };
            var mockRouteRepo = new Mock<IRepository<Route>>();
            mockRouteRepo.Setup(r => r.GetById(1)).Returns(route);

            var mockCustomerRepo = new Mock<IRepository<Customer>>();
            mockCustomerRepo.Setup(r => r.GetById(It.IsAny<int>())).Returns(new Customer());

            var mockBookingRepo = new Mock<IRepository<Booking>>();

            var service = new BookingService(
                mockBookingRepo.Object,
                mockTrainRepo.Object,
                mockCustomerRepo.Object,
                mockRouteRepo.Object);

            var booking = new Booking { RouteId = 1, CustomerId = 1, Date = DateTime.Today.AddDays(1) };

            Assert.Throws<OverCapacityException>(() => service.CreateBooking(booking));
        }
    }
}
