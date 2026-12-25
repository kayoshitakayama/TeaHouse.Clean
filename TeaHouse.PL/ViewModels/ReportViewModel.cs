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
            new ReportItemDto { Title = "Выручка за период", Description = "Расчёт выручки и список заказов", ReportType = "Revenue" },
            new ReportItemDto { Title = "Средний чек за период", Description = "Расчёт среднего чека и список заказов", ReportType = "AverageCheck" },
            new ReportItemDto { Title = "Популярные товары", Description = "Товары по убыванию частоты покупок", ReportType = "PopularProducts" },
            new ReportItemDto { Title = "Популярные точки продаж", Description = "Точки продаж по количеству заказов", ReportType = "PopularSalePoints" }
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

        public ICommand CalculateAverageCheckCommand { get; }

        public ReportViewModel(IUnitOfWork uow)
        {
            _uow = uow;

            OpenReportCommand = new RelayCommand(param =>
            {
                if (param is ReportItemDto report)
                {
                    SelectedReport = report;
                    IsReportListVisible = false;
                    HideAllReports();

                    switch (report.ReportType)
                    {
                        case "Revenue":
                            IsRevenueReportVisible = true;
                            CalculateRevenue();
                            break;
                        case "AverageCheck":
                            IsAverageCheckVisible = true;
                            CalculateAverageCheck();
                            break;
                        case "PopularProducts":
                            IsPopularProductsVisible = true;
                            LoadPopularProducts();
                            break;
                        case "PopularSalePoints":
                            IsPopularSalePointsVisible = true;
                            LoadPopularSalePoints();
                            break;
                    }
                }
            });

            CalculateRevenueCommand = new RelayCommand(_ => CalculateRevenue());
            ExportExcelCommand = new RelayCommand(_ => Export("excel"));
            ExportPdfCommand = new RelayCommand(_ => Export("pdf"));
            BackToListCommand = new RelayCommand(_ =>
            {
                IsReportListVisible = true;
                HideAllReports();
            });
            CalculateAverageCheckCommand = new RelayCommand(_ => CalculateAverageCheck());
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
            var reportType = SelectedReport?.ReportType;
            if (reportType == null) return;

            var dlg = new SaveFileDialog
            {
                Filter = format == "excel" ? "Excel (*.csv)|*.csv" : "PDF (*.pdf)|*.pdf",
                FileName = $"{SelectedReport.Title}_{DateTime.Now:ddMMyy}"
            };

            if (dlg.ShowDialog() != true) return;

            switch (reportType)
            {
                case "Revenue":
                    if (_currentReport == null) { MessageBox.Show("Сначала рассчитайте отчёт"); return; }
                    if (format == "excel") _exportService.ExportToExcel(_currentReport, dlg.FileName);
                    else _exportService.ExportToPdf(_currentReport, dlg.FileName);
                    break;

                case "AverageCheck":
                    if (_currentAverageCheck == null) { MessageBox.Show("Сначала рассчитайте отчёт"); return; }
                    if (format == "excel") _exportService.ExportAverageCheckToExcel(_currentAverageCheck, dlg.FileName);
                    else _exportService.ExportAverageCheckToPdf(_currentAverageCheck, dlg.FileName);
                    break;

                case "PopularProducts":
                    if (format == "excel") _exportService.ExportPopularProductsToExcel(PopularProducts.ToList(), dlg.FileName);
                    else _exportService.ExportPopularProductsToPdf(PopularProducts.ToList(), dlg.FileName);
                    break;

                case "PopularSalePoints":
                    if (format == "excel") _exportService.ExportPopularSalePointsToExcel(PopularSalePoints.ToList(), dlg.FileName);
                    else _exportService.ExportPopularSalePointsToPdf(PopularSalePoints.ToList(), dlg.FileName);
                    break;
            }

            MessageBox.Show("Отчёт экспортирован", "Готово");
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

        private bool _isAverageCheckVisible;
        public bool IsAverageCheckVisible { get => _isAverageCheckVisible; set { _isAverageCheckVisible = value; OnPropertyChanged(); } }

        private bool _isPopularProductsVisible;
        public bool IsPopularProductsVisible { get => _isPopularProductsVisible; set { _isPopularProductsVisible = value; OnPropertyChanged(); } }

        private bool _isPopularSalePointsVisible;
        public bool IsPopularSalePointsVisible { get => _isPopularSalePointsVisible; set { _isPopularSalePointsVisible = value; OnPropertyChanged(); } }

        private AverageCheckReportDto _currentAverageCheck;
        public ObservableCollection<OrderRevenueDto> AverageCheckOrders { get; set; } = new ObservableCollection<OrderRevenueDto>();

        public ObservableCollection<PopularProductDto> PopularProducts { get; set; } = new ObservableCollection<PopularProductDto>();
        public ObservableCollection<PopularSalePointDto> PopularSalePoints { get; set; } = new ObservableCollection<PopularSalePointDto>();

        private decimal _averageCheck;
        public decimal AverageCheck { get => _averageCheck; set { _averageCheck = value; OnPropertyChanged(); } }

        private decimal _totalCost;
        public decimal TotalCost { get => _totalCost; set { _totalCost = value; OnPropertyChanged(); } }

        private void HideAllReports()
        {
            IsRevenueReportVisible = false;
            IsAverageCheckVisible = false;
            IsPopularProductsVisible = false;
            IsPopularSalePointsVisible = false;
        }

        private void CalculateAverageCheck()
        {
            if (!TryParseDates(out var from, out var to)) return;

            _currentAverageCheck = _uow.Reports.GetAverageCheckReport(from, to);
            OrdersCount = _currentAverageCheck.OrdersCount;
            TotalCost = _currentAverageCheck.TotalCost;
            AverageCheck = _currentAverageCheck.AverageCheck;
            PeriodText = $"с {from:dd.MM.yyyy} по {to:dd.MM.yyyy}";
            AverageCheckOrders = new ObservableCollection<OrderRevenueDto>(_currentAverageCheck.Orders);
            OnPropertyChanged(nameof(AverageCheckOrders));
        }

        private void LoadPopularProducts()
        {
            PopularProducts = new ObservableCollection<PopularProductDto>(_uow.Reports.GetPopularProducts());
            OnPropertyChanged(nameof(PopularProducts));
        }

        private void LoadPopularSalePoints()
        {
            PopularSalePoints = new ObservableCollection<PopularSalePointDto>(_uow.Reports.GetPopularSalePoints());
            OnPropertyChanged(nameof(PopularSalePoints));
        }
    }
}