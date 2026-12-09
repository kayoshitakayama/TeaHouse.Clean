using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using TeaHouse.Interfaces;
using TeaHouse.Interfaces.DTO;
using TeaHouse.PL.MVVM;

namespace TeaHouse.PL.ViewModels
{
    public class ReportViewModel : BaseViewModel
    {
        private readonly IUnitOfWork _uow;

        // Список доступных отчётов
        public ObservableCollection<ReportItemDto> AvailableReports { get; } = new ObservableCollection<ReportItemDto>
        {
            new ReportItemDto { Title = "Выручка за период", Description = "Расчёт выручки и список заказов", ReportType = "Revenue" }
        };

        private ReportItemDto _selectedReport;
        public ReportItemDto SelectedReport
        {
            get => _selectedReport;
            set { _selectedReport = value; OnPropertyChanged(); }
        }

        // Флаги видимости
        private bool _isReportListVisible = true;
        public bool IsReportListVisible { get => _isReportListVisible; set { _isReportListVisible = value; OnPropertyChanged(); } }

        private bool _isRevenueReportVisible = false;
        public bool IsRevenueReportVisible { get => _isRevenueReportVisible; set { _isRevenueReportVisible = value; OnPropertyChanged(); } }

        // Данные для отчёта выручки
        public string DateFrom { get; set; } = DateTime.Now.AddMonths(-1).ToString("dd.MM.yyyy");
        public string DateTo { get; set; } = DateTime.Now.ToString("dd.MM.yyyy");

        private decimal _totalRevenue;
        public decimal TotalRevenue { get => _totalRevenue; set { _totalRevenue = value; OnPropertyChanged(); } }

        private string _periodText;
        public string PeriodText { get => _periodText; set { _periodText = value; OnPropertyChanged(); } }

        public ObservableCollection<OrderRevenueDto> Orders { get; set; } = new ObservableCollection<OrderRevenueDto>();

        // Команды
        public ICommand OpenReportCommand { get; }
        public ICommand CalculateRevenueCommand { get; }
        public ICommand ExportCommand { get; }
        public ICommand BackToListCommand { get; }

        public ReportViewModel(IUnitOfWork uow)
        {
            _uow = uow;

            OpenReportCommand = new RelayCommand(param =>
            {
                if (param is ReportItemDto report)
                {
                    SelectedReport = report;
                    IsReportListVisible = false;
                    if (report.ReportType == "Revenue") IsRevenueReportVisible = true;
                    CalculateRevenue(); // Автоматический расчёт за последний месяц при входе
                }
            });

            CalculateRevenueCommand = new RelayCommand(_ => CalculateRevenue());

            ExportCommand = new RelayCommand(_ => ExportReport());

            BackToListCommand = new RelayCommand(_ => { IsReportListVisible = true; IsRevenueReportVisible = false; });
        }

        private void CalculateRevenue()
        {
            if (DateTime.TryParse(DateFrom, out var from) && DateTime.TryParse(DateTo, out var to))
            {
                var report = _uow.Reports.GetRevenueReport(from, to);
                TotalRevenue = report.TotalRevenue;
                PeriodText = $"с {from:dd.MM.yyyy} по {to:dd.MM.yyyy}";
                Orders = new ObservableCollection<OrderRevenueDto>(report.Orders);
                OnPropertyChanged(nameof(Orders));
            }
        }

        private void ExportReport()
        {
            // TODO: Реализовать экспорт в PDF/DOCX (пока заглушка)
            System.Windows.MessageBox.Show("Функция экспорта в разработке.", "Экспорт");
        }
    }
}