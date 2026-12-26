using Microsoft.Win32;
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
    // ViewModel панели отчётов: выбор отчёта, расчёт, экспорт
    public class ReportViewModel : BaseViewModel
    {
        #region Fields

        // сервис отчётов (BLL, через интерфейс)
        private readonly IReportService _reportService;

        // сервис экспорта отчётов (BLL, через интерфейс)
        private readonly IReportExportService _exportService;

        // выбранный отчёт
        private ReportItemDto _selectedReport;

        // видимость списка отчётов
        private bool _isReportListVisible = true;

        // видимость отчёта по выручке
        private bool _isRevenueReportVisible = false;

        // видимость отчёта по среднему чеку
        private bool _isAverageCheckVisible;

        // видимость отчёта по популярным товарам
        private bool _isPopularProductsVisible;

        // видимость отчёта по популярным точкам продаж
        private bool _isPopularSalePointsVisible;

        // дата "с" (строка, формат дд.мм.гг)
        private string _dateFrom = DateTime.Now.AddMonths(-1).ToString("dd.MM.yy");

        // дата "по" (строка, формат дд.мм.гг)
        private string _dateTo = DateTime.Now.ToString("dd.MM.yy");

        // общая выручка
        private decimal _totalRevenue;

        // количество заказов
        private int _ordersCount;

        // текст периода
        private string _periodText;

        // текущий отчёт по выручке
        private RevenueReportDto _currentReport;

        // текущий отчёт по среднему чеку
        private AverageCheckReportDto _currentAverageCheck;

        // средний чек
        private decimal _averageCheck;

        // сумма заказов
        private decimal _totalCost;

        #endregion

        #region Properties

        // список доступных отчётов
        public ObservableCollection<ReportItemDto> AvailableReports { get; } = new ObservableCollection<ReportItemDto>
        {
            new ReportItemDto { Title = "Выручка за период", Description = "Расчёт выручки и список заказов", ReportType = "Revenue" },
            new ReportItemDto { Title = "Средний чек за период", Description = "Расчёт среднего чека и список заказов", ReportType = "AverageCheck" },
            new ReportItemDto { Title = "Популярные товары", Description = "Товары по убыванию частоты покупок", ReportType = "PopularProducts" },
            new ReportItemDto { Title = "Популярные точки продаж", Description = "Точки продаж по количеству заказов", ReportType = "PopularSalePoints" }
        };

        // выбранный отчёт
        public ReportItemDto SelectedReport
        {
            get => _selectedReport;
            set { _selectedReport = value; OnPropertyChanged(); }
        }

        // видимость списка отчётов
        public bool IsReportListVisible
        {
            get => _isReportListVisible;
            set { _isReportListVisible = value; OnPropertyChanged(); }
        }

        // видимость отчёта по выручке
        public bool IsRevenueReportVisible
        {
            get => _isRevenueReportVisible;
            set { _isRevenueReportVisible = value; OnPropertyChanged(); }
        }

        // видимость отчёта по среднему чеку
        public bool IsAverageCheckVisible
        {
            get => _isAverageCheckVisible;
            set { _isAverageCheckVisible = value; OnPropertyChanged(); }
        }

        // видимость отчёта по популярным товарам
        public bool IsPopularProductsVisible
        {
            get => _isPopularProductsVisible;
            set { _isPopularProductsVisible = value; OnPropertyChanged(); }
        }

        // видимость отчёта по популярным точкам продаж
        public bool IsPopularSalePointsVisible
        {
            get => _isPopularSalePointsVisible;
            set { _isPopularSalePointsVisible = value; OnPropertyChanged(); }
        }

        // дата "с"
        public string DateFrom
        {
            get => _dateFrom;
            set { _dateFrom = value; OnPropertyChanged(); }
        }

        // дата "по"
        public string DateTo
        {
            get => _dateTo;
            set { _dateTo = value; OnPropertyChanged(); }
        }

        // общая выручка
        public decimal TotalRevenue
        {
            get => _totalRevenue;
            set { _totalRevenue = value; OnPropertyChanged(); }
        }

        // количество заказов
        public int OrdersCount
        {
            get => _ordersCount;
            set { _ordersCount = value; OnPropertyChanged(); }
        }

        // текст периода
        public string PeriodText
        {
            get => _periodText;
            set { _periodText = value; OnPropertyChanged(); }
        }

        // заказы отчёта по выручке
        public ObservableCollection<OrderRevenueDto> Orders { get; set; } = new ObservableCollection<OrderRevenueDto>();

        // точки графика выручки
        public ObservableCollection<ChartPointDto> ChartPoints { get; set; } = new ObservableCollection<ChartPointDto>();

        // столбцы диаграммы (для отрисовки)
        public ObservableCollection<ChartBarDto> ChartBars { get; set; } = new ObservableCollection<ChartBarDto>();

        // заказы отчёта по среднему чеку
        public ObservableCollection<OrderRevenueDto> AverageCheckOrders { get; set; } = new ObservableCollection<OrderRevenueDto>();

        // популярные товары
        public ObservableCollection<PopularProductDto> PopularProducts { get; set; } = new ObservableCollection<PopularProductDto>();

        // популярные точки продаж
        public ObservableCollection<PopularSalePointDto> PopularSalePoints { get; set; } = new ObservableCollection<PopularSalePointDto>();

        // средний чек
        public decimal AverageCheck
        {
            get => _averageCheck;
            set { _averageCheck = value; OnPropertyChanged(); }
        }

        // сумма заказов
        public decimal TotalCost
        {
            get => _totalCost;
            set { _totalCost = value; OnPropertyChanged(); }
        }

        #endregion

        #region Commands

        // открыть выбранный отчёт
        public ICommand OpenReportCommand { get; }

        // рассчитать отчёт по выручке
        public ICommand CalculateRevenueCommand { get; }

        // экспорт в CSV
        public ICommand ExportExcelCommand { get; }

        // экспорт в PDF
        public ICommand ExportPdfCommand { get; }

        // вернуться к списку отчётов
        public ICommand BackToListCommand { get; }

        // рассчитать отчёт по среднему чеку
        public ICommand CalculateAverageCheckCommand { get; }

        #endregion

        #region Constructor

        // конструктор: зависимости через DI
        public ReportViewModel(IReportService reportService, IReportExportService exportService)
        {
            _reportService = reportService;
            _exportService = exportService;

            // команда открытия отчёта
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

        #endregion

        #region Date Validation

        // парсит и проверяет даты периода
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

        #endregion

        #region Revenue Report

        // рассчитывает отчёт по выручке
        private void CalculateRevenue()
        {
            if (!TryParseDates(out var from, out var to)) return;

            _currentReport = _reportService.GetRevenueReport(from, to);
            TotalRevenue = _currentReport.TotalRevenue;
            OrdersCount = _currentReport.OrdersCount;
            PeriodText = $"с {from:dd.MM.yyyy} по {to:dd.MM.yyyy}";
            Orders = new ObservableCollection<OrderRevenueDto>(_currentReport.Orders);
            ChartPoints = new ObservableCollection<ChartPointDto>(_currentReport.ChartPoints);
            UpdateChartBars();
            OnPropertyChanged(nameof(Orders));
            OnPropertyChanged(nameof(ChartPoints));
        }

        // пересчитывает высоту столбцов диаграммы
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

        #endregion

        #region Average Check Report

        // рассчитывает отчёт по среднему чеку
        private void CalculateAverageCheck()
        {
            if (!TryParseDates(out var from, out var to)) return;

            _currentAverageCheck = _reportService.GetAverageCheckReport(from, to);
            OrdersCount = _currentAverageCheck.OrdersCount;
            TotalCost = _currentAverageCheck.TotalCost;
            AverageCheck = _currentAverageCheck.AverageCheck;
            PeriodText = $"с {from:dd.MM.yyyy} по {to:dd.MM.yyyy}";
            AverageCheckOrders = new ObservableCollection<OrderRevenueDto>(_currentAverageCheck.Orders);
            OnPropertyChanged(nameof(AverageCheckOrders));
        }

        #endregion

        #region Popular Reports

        // загружает популярные товары
        private void LoadPopularProducts()
        {
            PopularProducts = new ObservableCollection<PopularProductDto>(_reportService.GetPopularProducts());
            OnPropertyChanged(nameof(PopularProducts));
        }

        // загружает популярные точки продаж
        private void LoadPopularSalePoints()
        {
            PopularSalePoints = new ObservableCollection<PopularSalePointDto>(_reportService.GetPopularSalePoints());
            OnPropertyChanged(nameof(PopularSalePoints));
        }

        #endregion

        #region Visibility Helpers

        // скрывает все отчёты
        private void HideAllReports()
        {
            IsRevenueReportVisible = false;
            IsAverageCheckVisible = false;
            IsPopularProductsVisible = false;
            IsPopularSalePointsVisible = false;
        }

        #endregion

        #region Export

        // экспорт текущего отчёта в выбранный формат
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

        #endregion
    }
}