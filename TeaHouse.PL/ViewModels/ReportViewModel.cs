using Microsoft.Win32;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using TeaHouse.BLL.Services;
using TeaHouse.Interfaces;
using TeaHouse.Interfaces.DTO;
using TeaHouse.PL.MVVM;

namespace TeaHouse.PL.ViewModels
{
    public class ReportViewModel : BaseViewModel
    {
        private readonly IUnitOfWork _uow;
        private readonly ReportExportService _exportService = new ReportExportService();

        public ObservableCollection<ReportItemDto> AvailableReports { get; } = new ObservableCollection<ReportItemDto>
        {
            new ReportItemDto { Title = "Выручка за период", Description = "Расчёт выручки и список заказов", ReportType = "Revenue" }
        };

        private ReportItemDto _selectedReport;
        public ReportItemDto SelectedReport { get => _selectedReport; set { _selectedReport = value; OnPropertyChanged(); } }

        private bool _isReportListVisible = true;
        public bool IsReportListVisible { get => _isReportListVisible; set { _isReportListVisible = value; OnPropertyChanged(); } }

        private bool _isRevenueReportVisible = false;
        public bool IsRevenueReportVisible { get => _isRevenueReportVisible; set { _isRevenueReportVisible = value; OnPropertyChanged(); } }

        private string _dateFrom = DateTime.Now.AddMonths(-1).ToString("dd.MM.yy");
        public string DateFrom { get => _dateFrom; set { _dateFrom = value; OnPropertyChanged(); } }

        private string _dateTo = DateTime.Now.ToString("dd.MM.yy");
        public string DateTo { get => _dateTo; set { _dateTo = value; OnPropertyChanged(); } }

        private decimal _totalRevenue;
        public decimal TotalRevenue { get => _totalRevenue; set { _totalRevenue = value; OnPropertyChanged(); } }

        private int _ordersCount;
        public int OrdersCount { get => _ordersCount; set { _ordersCount = value; OnPropertyChanged(); } }

        private string _periodText;
        public string PeriodText { get => _periodText; set { _periodText = value; OnPropertyChanged(); } }

        private RevenueReportDto _currentReport;
        public ObservableCollection<OrderRevenueDto> Orders { get; set; } = new ObservableCollection<OrderRevenueDto>();
        public ObservableCollection<ChartPointDto> ChartPoints { get; set; } = new ObservableCollection<ChartPointDto>();

        public ICommand OpenReportCommand { get; }
        public ICommand CalculateRevenueCommand { get; }
        public ICommand ExportExcelCommand { get; }
        public ICommand ExportPdfCommand { get; }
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
                    CalculateRevenue();
                }
            });

            CalculateRevenueCommand = new RelayCommand(_ => CalculateRevenue());
            ExportExcelCommand = new RelayCommand(_ => Export("excel"));
            ExportPdfCommand = new RelayCommand(_ => Export("pdf"));
            BackToListCommand = new RelayCommand(_ => { IsReportListVisible = true; IsRevenueReportVisible = false; });
        }

        private bool TryParseDates(out DateTime from, out DateTime to)
        {
            from = DateTime.MinValue;
            to = DateTime.MinValue;

            if (!DateTime.TryParseExact(DateFrom, "dd.MM.yy", null, System.Globalization.DateTimeStyles.None, out from) ||
                !DateTime.TryParseExact(DateTo, "dd.MM.yy", null, System.Globalization.DateTimeStyles.None, out to))
            {
                MessageBox.Show("Введите даты в формате дд.мм.гг", "Ошибка");
                return false;
            }

            if (from.Date > DateTime.Today)
            {
                MessageBox.Show("Дата начала не может быть в будущем", "Ошибка");
                return false;
            }

            if (to.Date > DateTime.Today)
            {
                MessageBox.Show("Дата окончания не может быть в будущем", "Ошибка");
                return false;
            }

            if (to.Date < from.Date)
            {
                MessageBox.Show("Дата окончания не может быть раньше даты начала", "Ошибка");
                return false;
            }

            return true;
        }

        private void CalculateRevenue()
        {
            if (!TryParseDates(out var from, out var to)) return;

            _currentReport = _uow.Reports.GetRevenueReport(from, to);
            TotalRevenue = _currentReport.TotalRevenue;
            OrdersCount = _currentReport.OrdersCount;
            PeriodText = $"с {from:dd.MM.yyyy} по {to:dd.MM.yyyy}";
            Orders = new ObservableCollection<OrderRevenueDto>(_currentReport.Orders);
            ChartPoints = new ObservableCollection<ChartPointDto>(_currentReport.ChartPoints);
            UpdateChartBars();
            OnPropertyChanged(nameof(Orders));
            OnPropertyChanged(nameof(ChartPoints));
        }

        private void Export(string format)
        {
            if (_currentReport == null)
            {
                MessageBox.Show("Сначала рассчитайте отчёт", "Ошибка");
                return;
            }

            var dlg = new SaveFileDialog
            {
                Filter = format == "excel" ? "Excel (*.csv)|*.csv" : "PDF (*.pdf)|*.pdf",
                FileName = $"Выручка_{_currentReport.DateFrom:ddMMyy}_{_currentReport.DateTo:ddMMyy}"
            };

            if (dlg.ShowDialog() == true)
            {
                if (format == "excel")
                    _exportService.ExportToExcel(_currentReport, dlg.FileName);
                else
                    _exportService.ExportToPdf(_currentReport, dlg.FileName);

                MessageBox.Show("Отчёт экспортирован", "Готово");
            }
        }

        public ObservableCollection<ChartBarDto> ChartBars { get; set; } = new ObservableCollection<ChartBarDto>();

        private void UpdateChartBars()
        {
            var max = ChartPoints.Any() ? ChartPoints.Max(p => p.Revenue) : 0m;
            const double maxHeight = 180; // высота самого высокого столбца, px

            ChartBars = new ObservableCollection<ChartBarDto>(
                ChartPoints.Select(p => new ChartBarDto
                {
                    Label = p.Label,
                    Revenue = p.Revenue,
                    BarHeight = max > 0 ? Math.Max(2, (double)(p.Revenue / max) * maxHeight) : 2
                }));
            OnPropertyChanged(nameof(ChartBars));
        }
    }
}