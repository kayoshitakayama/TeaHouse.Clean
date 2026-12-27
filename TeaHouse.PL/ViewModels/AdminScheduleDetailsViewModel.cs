using System;
using System.Windows;
using System.Windows.Input;
using TeaHouse.Interfaces.DTO;
using TeaHouse.Interfaces.Services;
using TeaHouse.PL.MVVM;
using TeaHouse.PL.Views;

namespace TeaHouse.PL.ViewModels
{
    public class AdminScheduleDetailsViewModel : BaseViewModel
    {
        private readonly IAdminService _adminService;

        public EventScheduleItemDto Event { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }

        public AdminScheduleDetailsViewModel(EventScheduleItemDto ev, IAdminService adminService)
        {
            Event = ev;
            _adminService = adminService;

            EditCommand = new RelayCommand(_ => Edit());
            DeleteCommand = new RelayCommand(_ => Delete());
        }

        private void Edit()
        {
            var dto = new CeremonyScheduleEditDto
            {
                Id = Event.ScheduleId,
                CeremonyId = Event.CeremonyId,
                SalePointId = Event.SalePointId,
                MasterId = Event.MasterId,
                StartDatetime = Event.StartDatetime,
                MaxParticipants = Event.MaxParticipants,
                CurrentParticipants = Event.CurrentParticipants,
                Status = Event.Status
            };
            var win = new ScheduleEditWindow();
            var vm = new ScheduleEditViewModel(dto, isNew: false, _adminService, win);
            win.DataContext = vm;
            win.ShowDialog();
        }

        private void Delete()
        {
            if (MessageBox.Show("Удалить запись?", "Подтверждение",
                MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;

            try
            {
                _adminService.DeleteSchedule(Event.ScheduleId);
                MessageBox.Show("Удалено", "Готово");
                CloseRequested?.Invoke(); // закрываем окно деталей
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка");
            }
        }

        public event Action CloseRequested;
    }
}