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

        public ObservableCollection<SelectOptionDto> Ceremonies { get; }
        public ObservableCollection<SelectOptionDto> Masters { get; }
        public ObservableCollection<SelectOptionDto> Statuses { get; }

        public SelectOptionDto SelectedCeremony { get; set; }
        public SelectOptionDto SelectedMaster { get; set; }
        public SelectOptionDto SelectedStatus { get; set; }
        public DateTime? SelectedDate { get; set; }
        public string MaxParticipantsText { get; set; }

        public ICommand SaveCommand { get; }

        public ScheduleEditViewModel(CeremonyScheduleEditDto dto, bool isNew, IAdminService adminService)
        {
            Schedule = dto;
            IsNew = isNew;
            _adminService = adminService;

            Ceremonies = new ObservableCollection<SelectOptionDto>(_adminService.GetCeremoniesForSelect());
            Masters = new ObservableCollection<SelectOptionDto>(_adminService.GetMastersForSelect());
            Statuses = new ObservableCollection<SelectOptionDto>(_adminService.GetStatusesForSelect());

            SelectedCeremony = Ceremonies.FirstOrDefault(c => c.Id == dto.CeremonyId);
            SelectedMaster = Masters.FirstOrDefault(m => m.Id == dto.MasterId);
            SelectedStatus = Statuses.FirstOrDefault(s => s.Title == dto.Status) ?? Statuses.FirstOrDefault();
            SelectedDate = dto.StartDatetime == default(DateTime) ? DateTime.Today : dto.StartDatetime;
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
                Schedule.StartDatetime = SelectedDate ?? DateTime.Now;
                int max;
                if (!int.TryParse(MaxParticipantsText, out max) || max <= 0)
                    throw new Exception("Некорректное максимальное число участников");
                Schedule.MaxParticipants = max;

                if (IsNew)
                    _adminService.AddSchedule(Schedule);
                else
                    _adminService.UpdateSchedule(Schedule);

                MessageBox.Show("Сохранено", "Успех");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка");
            }
        }
    }
}