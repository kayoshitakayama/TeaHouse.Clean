using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using TeaHouse.Interfaces.DTO;
using TeaHouse.Interfaces.Services;
using TeaHouse.PL.MVVM;

namespace TeaHouse.PL.ViewModels
{
    public class ScheduleEditViewModel : BaseViewModel
    {
        private readonly IAdminService _adminService;

        public CeremonyScheduleEditDto Schedule { get; }
        public bool IsNew { get; }
        private readonly Window _window;
        public ObservableCollection<SelectOptionDto> Ceremonies { get; }
        public ObservableCollection<SelectOptionDto> Masters { get; }
        public ObservableCollection<SelectOptionDto> Statuses { get; }

        public SelectOptionDto SelectedCeremony { get; set; }
        public SelectOptionDto SelectedMaster { get; set; }
        public SelectOptionDto SelectedStatus { get; set; }
        public DateTime? SelectedDate { get; set; }
        public string MaxParticipantsText { get; set; }

        public ObservableCollection<string> Hours { get; } =
            new ObservableCollection<string>(Enumerable.Range(0, 24).Select(h => h.ToString("00")));

        public ObservableCollection<string> Minutes { get; } =
            new ObservableCollection<string>(Enumerable.Range(0, 60).Select(m => m.ToString("00")));

        public string SelectedHour { get; set; }
        public string SelectedMinute { get; set; }
        public ICommand SaveCommand { get; }

        public ScheduleEditViewModel(CeremonyScheduleEditDto dto, bool isNew, IAdminService adminService, Window window)
        {
            Schedule = dto;
            IsNew = isNew;
            _adminService = adminService;
            _window = window;

            Ceremonies = new ObservableCollection<SelectOptionDto>(_adminService.GetCeremoniesForSelect());
            Masters = new ObservableCollection<SelectOptionDto>(_adminService.GetMastersForSelect());
            Statuses = new ObservableCollection<SelectOptionDto>(_adminService.GetStatusesForSelect());

            SelectedCeremony = Ceremonies.FirstOrDefault(c => c.Id == dto.CeremonyId);
            SelectedMaster = Masters.FirstOrDefault(m => m.Id == dto.MasterId);
            SelectedStatus = Statuses.FirstOrDefault(s => s.Title == dto.Status) ?? Statuses.FirstOrDefault();
            SelectedDate = dto.StartDatetime == default(DateTime) ? DateTime.Today : dto.StartDatetime;
            var start = dto.StartDatetime == default(DateTime) ? DateTime.Now : dto.StartDatetime;
            SelectedDate = start.Date;
            SelectedHour = start.Hour.ToString("00");
            SelectedMinute = start.Minute.ToString("00");
            MaxParticipantsText = dto.MaxParticipants.ToString();

            SaveCommand = new RelayCommand(_ => Save());
        }

        private void Save()
        {
            try
            {
                Schedule.CeremonyId = SelectedCeremony != null ? SelectedCeremony.Id : 0;
                Schedule.MasterId = SelectedMaster != null ? SelectedMaster.Id : 0;
                Schedule.Status = SelectedStatus != null ? SelectedStatus.Title : null;
                var date = SelectedDate ?? DateTime.Today;
                int hour = 0, minute = 0;
                int.TryParse(SelectedHour, out hour);
                int.TryParse(SelectedMinute, out minute);

                Schedule.StartDatetime = new DateTime(date.Year, date.Month, date.Day, hour, minute, 0);
                int max;
                if (!int.TryParse(MaxParticipantsText, out max) || max <= 0)
                    throw new Exception("Некорректное максимальное число участников");
                Schedule.MaxParticipants = max;

                if (IsNew)
                    _adminService.AddSchedule(Schedule);
                else
                    _adminService.UpdateSchedule(Schedule);

                MessageBox.Show("Сохранено", "Успех");
                if (_window != null) _window.DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка");
            }
        }
    }
}