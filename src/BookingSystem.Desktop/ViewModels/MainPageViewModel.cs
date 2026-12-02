using BookingSystem.Desktop.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace BookingSystem.Desktop.ViewModels
{
    public class MainPageViewModel
    {
        public string Title { get; set; } = "Bokningar";

        public ObservableCollection<Booking> Bookings { get; set; } = new ObservableCollection<Booking>
        {
            new Booking{ Id = 1, CustomerName = "Anna", StartTime = new DateTime(2026, 12, 02, 01, 30, 0), EndTime = new DateTime(2026, 12, 02, 02, 0, 0)},
            new Booking{ Id = 2, CustomerName = "Oscar", StartTime = new DateTime(2026, 12, 02, 03, 30, 0), EndTime = new DateTime(2026, 12, 02, 04, 15, 0)},
            new Booking{ Id = 3, CustomerName = "Kristoffer", StartTime = new DateTime(2026, 12, 02, 05, 20, 0), EndTime = new DateTime(2026, 12, 02, 06, 10, 0)}
        };
    }
}
