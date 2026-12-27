using System;
using System.Windows;
using System.Windows.Input;
using TeaHouse.Interfaces.DTO;
using TeaHouse.Interfaces.Services;
using TeaHouse.PL.MVVM;
using System.Linq;

namespace TeaHouse.PL.ViewModels
{
    public class EventDetailsViewModel : BaseViewModel
    {
        private readonly ICeremonyService _ceremonyService;
        private readonly UserDto _currentUser;

        public EventScheduleItemDto Event { get; }

        private bool _isAlreadyBooked;
        public bool IsAlreadyBooked
        {
            get => _isAlreadyBooked;
            set { _isAlreadyBooked = value; OnPropertyChanged(); OnPropertyChanged(nameof(CanBook)); }
        }

        public bool CanBook => !Event.IsPast && Event.FreePlaces > 0 && !IsAlreadyBooked;

        public ICommand BookCommand { get; }

        public EventDetailsViewModel(EventScheduleItemDto ev, ICeremonyService ceremonyService, UserDto currentUser)
        {
            Event = ev;
            _ceremonyService = ceremonyService;
            _currentUser = currentUser;

            // проверяем, есть ли уже запись пользователя
            var bookings = _ceremonyService.GetUserBookings(_currentUser.Id);
            IsAlreadyBooked = bookings.Any(b => b.ScheduleId == Event.ScheduleId && b.Status != "cancelled");

            BookCommand = new RelayCommand(_ => Book(), _ => CanBook);
        }

        private void Book()
        {
            var paymentWindow = new Views.PaymentWindow();
            paymentWindow.ShowDialog();

            if (!paymentWindow.IsPaid) return;

            try
            {
                _ceremonyService.BookSchedule(_currentUser.Id, Event.ScheduleId);
                Event.CurrentParticipants++;
                IsAlreadyBooked = true;
                OnPropertyChanged(nameof(Event));
                OnPropertyChanged(nameof(CanBook));
                MessageBox.Show("Вы успешно записаны!", "Успех");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка");
            }
        }
    }
}