using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using TeaHouse.Interfaces;
using TeaHouse.Interfaces.DTO;
using TeaHouse.Interfaces.Services;
using TeaHouse.PL.MVVM;

namespace TeaHouse.PL.ViewModels
{
    public class AdminViewModel : BaseViewModel
    {
        private readonly IUnitOfWork _uow;

        public ObservableCollection<string> TableNames { get; } = new ObservableCollection<string>
        {
            "Пользователи", "Категории", "Товары", "Мастера", "Точки продаж", "Подписки", "Заказы", "Позиции заказов", "Церемонии", "Расписания", "Бронирования"
        };

        private string _selectedTable;
        public string SelectedTable
        {
            get => _selectedTable;
            set
            {
                _selectedTable = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsPeriodVisible));
                LoadTableData();
            }
        }

        private ObservableCollection<object> _currentTableData = new ObservableCollection<object>();
        public ObservableCollection<object> CurrentTableData
        {
            get => _currentTableData;
            set { _currentTableData = value; OnPropertyChanged(); }
        }

        public bool IsPeriodVisible => SelectedTable == "Заказы";

        public bool IsTablesVisible { get; set; } = true;

        private string _dateFrom;
        public string DateFrom
        {
            get => _dateFrom;
            set
            {
                _dateFrom = value;
                OnPropertyChanged();

                // Если выбрана таблица "Заказы", сразу применяем фильтр
                if (SelectedTable == "Заказы")
                {
                    LoadTableData();
                }
            }
        }

        private string _dateTo;
        public string DateTo
        {
            get => _dateTo;
            set
            {
                _dateTo = value;
                OnPropertyChanged();

                // Если выбрана таблица "Заказы", сразу применяем фильтр
                if (SelectedTable == "Заказы")
                {
                    LoadTableData();
                }
            }
        }

        public ICommand ShowTablesCommand { get; }

        public AdminViewModel(IUnitOfWork uow)
        {
            _uow = uow;
            ShowTablesCommand = new RelayCommand(_ => { IsTablesVisible = true; OnPropertyChanged(nameof(IsTablesVisible)); });

            // Устанавливаем значение ПОСЛЕ инициализации команд
            SelectedTable = "Пользователи";

            // Принудительно загружаем данные (на случай, если сеттер не сработал)
            LoadTableData();
        }

        private void LoadTableData()
        {
            if (_uow == null) return;

            try
            {
                switch (SelectedTable)
                {
                    case "Пользователи":
                        CurrentTableData = new ObservableCollection<object>(_uow.Users.GetAll().ToList());
                        break;

                    case "Категории":
                        CurrentTableData = new ObservableCollection<object>(_uow.Categories.GetAll().ToList());
                        break;

                    case "Товары":
                        CurrentTableData = new ObservableCollection<object>(_uow.Products.GetAll().ToList());
                        break;

                    case "Мастера":
                        CurrentTableData = new ObservableCollection<object>(_uow.Masters.GetAll().ToList());
                        break;

                    case "Точки продаж":
                        CurrentTableData = new ObservableCollection<object>(_uow.SalePoints.GetAll().ToList());
                        break;

                    case "Подписки":
                        CurrentTableData = new ObservableCollection<object>(_uow.Subscriptions.GetAll().ToList());
                        break;

                    case "Заказы":
                        var orders = _uow.Orders.GetAll().AsEnumerable();

                        // Парсим даты из формата ДД.ММ.ГГ (или любого другого, который ввел пользователь)
                        DateTime fromDate;
                        DateTime toDate;

                        if (DateTime.TryParse(DateFrom, out fromDate))
                        {
                            // Обнуляем время, чтобы захватить весь день
                            orders = orders.Where(o => o.CreatedAt.Date >= fromDate.Date);
                        }

                        if (DateTime.TryParse(DateTo, out toDate))
                        {
                            orders = orders.Where(o => o.CreatedAt.Date <= toDate.Date);
                        }

                        CurrentTableData = new ObservableCollection<object>(orders.ToList());
                        break;

                    case "Позиции заказов":
                        CurrentTableData = new ObservableCollection<object>(_uow.OrderItems.GetAll().ToList());
                        break;

                    case "Церемонии":
                        CurrentTableData = new ObservableCollection<object>(_uow.Ceremonies.GetAll().ToList());
                        break;

                    case "Расписания":
                        CurrentTableData = new ObservableCollection<object>(_uow.CeremonySchedules.GetAll().ToList());
                        break;

                    case "Бронирования":
                        CurrentTableData = new ObservableCollection<object>(_uow.Bookings.GetAll().ToList());
                        break;

                    default:
                        CurrentTableData = new ObservableCollection<object>();
                        break;
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
        }
    }
}