using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Input;
using TeaHouse.Domain.Entities;
using TeaHouse.Interfaces.DTO;
using TeaHouse.Interfaces.Services;
using TeaHouse.PL.MVVM;
using TeaHouse.PL.Views;

namespace TeaHouse.PL.ViewModels
{
    // ViewModel админ-панели: просмотр и изменение таблиц БД
    public class AdminViewModel : BaseViewModel
    {
        #region Fields

        private readonly IAdminService _adminService;

        private AdminTableInfo _selectedTable;
        private ObservableCollection<object> _currentTableData = new ObservableCollection<object>();
        private bool _isTablesVisible = true;
        private DateTime? _dateFrom;
        private DateTime? _dateTo;
        private object _selectedRow;

        #endregion

        #region Properties

        public ObservableCollection<AdminTableInfo> Tables { get; } = new ObservableCollection<AdminTableInfo>();

        public AdminTableInfo SelectedTable
        {
            get => _selectedTable;
            set
            {
                _selectedTable = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsPeriodVisible));
                OnPropertyChanged(nameof(CanEditOrDelete));
                SelectedRow = null;
                LoadTableData();
            }
        }

        public ObservableCollection<object> CurrentTableData
        {
            get => _currentTableData;
            set { _currentTableData = value; OnPropertyChanged(); }
        }

        public bool IsPeriodVisible => SelectedTable != null && SelectedTable.Key == "orders";

        public bool IsTablesVisible
        {
            get => _isTablesVisible;
            set { _isTablesVisible = value; OnPropertyChanged(); }
        }

        public ReportViewModel ReportVM { get; }

        public DateTime? DateFrom
        {
            get => _dateFrom;
            set
            {
                _dateFrom = value;
                OnPropertyChanged();
                if (SelectedTable != null && SelectedTable.Key == "orders") LoadTableData();
            }
        }

        public DateTime? DateTo
        {
            get => _dateTo;
            set
            {
                _dateTo = value;
                OnPropertyChanged();
                if (SelectedTable != null && SelectedTable.Key == "orders") LoadTableData();
            }
        }

        // выбранная строка DataGrid
        public object SelectedRow
        {
            get => _selectedRow;
            set
            {
                _selectedRow = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CanEditOrDelete));
            }
        }

        public bool CanEditOrDelete => SelectedRow != null;

        #endregion

        #region Commands

        public ICommand ShowTablesCommand { get; }
        public ICommand ShowReportsCommand { get; }
        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }

        #endregion

        #region Constructor

        public AdminViewModel(IAdminService adminService, ReportViewModel reportVm)
        {
            _adminService = adminService;
            ReportVM = reportVm;

            foreach (var t in _adminService.GetTables())
                Tables.Add(t);

            ShowTablesCommand = new RelayCommand(_ =>
            {
                IsTablesVisible = true;
                ReportVM.IsReportListVisible = false;
            });

            ShowReportsCommand = new RelayCommand(_ =>
            {
                IsTablesVisible = false;
                ReportVM.IsReportListVisible = true;
            });

            AddCommand = new RelayCommand(_ => AddRecord(), _ => SelectedTable != null);
            EditCommand = new RelayCommand(_ => EditRecord(), _ => CanEditOrDelete);
            DeleteCommand = new RelayCommand(_ => DeleteRecord(), _ => CanEditOrDelete);

            SelectedTable = Tables.Count > 0 ? Tables[0] : null;
        }

        #endregion

        #region Data Loading

        private void LoadTableData()
        {
            if (_adminService == null || SelectedTable == null) return;

            try
            {
                var data = _adminService.GetTableData(SelectedTable.Key, DateFrom, DateTo);
                CurrentTableData = new ObservableCollection<object>(data);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
        }

        #endregion

        #region CRUD

        private void AddRecord()
        {
            var type = GetEntityType(SelectedTable.Key);
            var entity = Activator.CreateInstance(type);

            // дефолтные значения
            var isActiveProp = type.GetProperty("IsActive");
            if (isActiveProp != null && isActiveProp.CanWrite)
                isActiveProp.SetValue(entity, true);

            // Дата регистрации = сейчас
            var regProp = type.GetProperty("RegistrationDate");
            if (regProp != null && regProp.CanWrite)
                regProp.SetValue(entity, DateTime.Now);

            if (!ShowEditDialog(entity)) return;

            try
            {
                _adminService.CreateEntity(SelectedTable.Key, entity);
                LoadTableData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления: " + ex.Message, "Ошибка");
            }
        }

        private void EditRecord()
        {
            if (SelectedRow == null) return;

            if (!ShowEditDialog(SelectedRow)) return;

            try
            {
                _adminService.UpdateEntity(SelectedTable.Key, SelectedRow);
                LoadTableData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка обновления: " + ex.Message, "Ошибка");
            }
        }

        private void DeleteRecord()
        {
            if (SelectedRow == null) return;

            if (MessageBox.Show("Удалить запись?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                return;

            var idProp = SelectedRow.GetType().GetProperty("Id");
            if (idProp == null) return;

            int id = (int)idProp.GetValue(SelectedRow);

            try
            {
                _adminService.DeleteEntity(SelectedTable.Key, id);
                SelectedRow = null;
                LoadTableData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message, "Ошибка");
            }
        }

        // открывает диалог ввода/редактирования полей сущности
        private bool ShowEditDialog(object entity)
        {
            var type = entity.GetType();
            var fields = BuildFields(entity);

            while (true)
            {
                var win = new EntityEditWindow { Fields = fields };
                if (win.ShowDialog() != true) return false;

                // сохраняем введённые значения в поля для возможного переоткрытия
                fields = win.Fields;

                bool parseOk = true;

                foreach (var f in fields)
                {
                    var prop = type.GetProperty(f.PropertyName);
                    if (prop == null) continue;

                    try
                    {
                        object val;

                        if (f.IsDropdown)
                        {
                            if (f.PropertyName == "IsActive")
                                val = f.SelectedOption != null && f.SelectedOption.Title == "True";
                            else if (f.PropertyName == "CategoryId")
                                val = f.SelectedOption != null ? (object)f.SelectedOption.Id : 0;
                            else
                                val = f.SelectedOption != null ? f.SelectedOption.Title : null;
                        }
                        else
                        {
                            var targetType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;

                            if (string.IsNullOrWhiteSpace(f.Value))
                            {
                                if (!prop.PropertyType.IsValueType || Nullable.GetUnderlyingType(prop.PropertyType) != null)
                                    val = null;
                                else
                                    val = Activator.CreateInstance(targetType);
                            }
                            else if (targetType == typeof(decimal))
                            {
                                val = decimal.Parse(f.Value.Replace(',', '.'),
                                    System.Globalization.NumberStyles.Any,
                                    System.Globalization.CultureInfo.InvariantCulture);
                            }
                            else if (targetType == typeof(DateTime))
                            {
                                // допускаем и dd.MM.yyyy HH:mm:ss, и ISO
                                if (!DateTime.TryParse(f.Value, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var dt) &&
                                    !DateTime.TryParse(f.Value, System.Globalization.CultureInfo.CurrentCulture, System.Globalization.DateTimeStyles.None, out dt))
                                    throw new FormatException();
                                val = dt;
                            }
                            else
                            {
                                val = Convert.ChangeType(f.Value, targetType,
                                    System.Globalization.CultureInfo.InvariantCulture);
                            }
                        }

                        prop.SetValue(entity, val);
                        f.ErrorText = "";
                        f.HasError = false;
                    }
                    catch
                    {
                        f.ErrorText = "Некорректное значение";
                        f.HasError = true;
                        parseOk = false;
                    }
                }

                if (!parseOk)
                {
                    // переоткрываем окно с теми же введёнными значениями и подсветкой
                    continue;
                }

                string error = _adminService.ValidateEntity(SelectedTable.Key, entity);
                if (error != null)
                {
                    MessageBox.Show(error, "Ошибка");
                    // Можно переоткрыть окно, не закрывая его для пользователя:
                    continue;
                }

                return true;
            }
        }

        private static bool IsSimple(Type t)
        {
            return t.IsPrimitive || t.IsEnum || t == typeof(string) || t == typeof(decimal) ||
                   t == typeof(DateTime) || t == typeof(DateTime?);
        }

        private Type GetEntityType(string tableKey)
        {
            switch (tableKey)
            {
                case "users": return typeof(User);
                case "categories": return typeof(Category);
                case "products": return typeof(Product);
                case "masters": return typeof(Master);
                case "salePoints": return typeof(SalePoint);
                case "subscriptions": return typeof(Subscription);
                case "orders": return typeof(Order);
                case "orderItems": return typeof(OrderItem);
                case "ceremonies": return typeof(Ceremony);
                case "ceremonySchedules": return typeof(CeremonySchedule);
                case "bookings": return typeof(Booking);
                default: throw new ArgumentException("Неизвестная таблица: " + tableKey);
            }
        }

        #endregion

        #region Dialog
        private List<FieldItem> BuildFields(object entity)
        {
            var type = entity.GetType();
            var fields = new List<FieldItem>();

            var categoryOptions = _adminService.GetCategoriesForSelect();
            var roleOptions = _adminService.GetRolesForSelect();

            foreach (var p in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                if (!p.CanRead || !p.CanWrite) continue;
                if (!IsSimple(p.PropertyType)) continue;

                var field = new FieldItem
                {
                    Title = p.Name,
                    PropertyName = p.Name,
                    Value = p.GetValue(entity)?.ToString() ?? "",
                    IsEditable = p.Name != "Id",
                    IsRequired = p.Name != "Id" && p.Name != "ImagePath"
                };

                if (p.Name == "IsActive")
                {
                    field.IsDropdown = true;
                    field.Options = new ObservableCollection<SelectOptionDto>
            {
                new SelectOptionDto { Id = 1, Title = "True" },
                new SelectOptionDto { Id = 0, Title = "False" }
            };
                    bool cur = true;
                    var v = p.GetValue(entity);
                    if (v is bool b) cur = b;
                    field.SelectedOption = field.Options.FirstOrDefault(o => o.Title == (cur ? "True" : "False"));
                }
                else if (p.Name == "CategoryId")
                {
                    field.IsDropdown = true;
                    field.Options = new ObservableCollection<SelectOptionDto>(categoryOptions);
                    int cur = 0;
                    var v = p.GetValue(entity);
                    if (v != null) cur = Convert.ToInt32(v);
                    field.SelectedOption = categoryOptions.FirstOrDefault(c => c.Id == cur);
                }
                else if (p.Name == "Role")
                {
                    field.IsDropdown = true;
                    field.Options = new ObservableCollection<SelectOptionDto>(roleOptions);
                    var cur = p.GetValue(entity)?.ToString() ?? "";
                    field.SelectedOption = roleOptions.FirstOrDefault(o => o.Title == cur);
                }

                fields.Add(field);
            }

            return fields;
        }
        #endregion
    }
}