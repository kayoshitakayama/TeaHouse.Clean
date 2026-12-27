using System;
using System.Collections.Generic;
using System.Linq;
using TeaHouse.Domain.Entities;
using TeaHouse.Interfaces;
using TeaHouse.Interfaces.Services;
using System.Text.RegularExpressions;
using TeaHouse.Interfaces.DTO;

namespace TeaHouse.BLL.Services
{
    // реализация админ-сервиса: только BLL знает про IUnitOfWork
    public class AdminService : IAdminService
    {
        private readonly IUnitOfWork _uow;

        public AdminService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        // список таблиц с ключами и подписями
        public IReadOnlyList<AdminTableInfo> GetTables()
        {
            return new List<AdminTableInfo>
            {
                new AdminTableInfo { Key = "users", Title = "Пользователи" },
                new AdminTableInfo { Key = "categories", Title = "Категории" },
                new AdminTableInfo { Key = "products", Title = "Товары" },
                new AdminTableInfo { Key = "masters", Title = "Мастера" },
                new AdminTableInfo { Key = "salePoints", Title = "Точки продаж" },
                new AdminTableInfo { Key = "orders", Title = "Заказы" },
                new AdminTableInfo { Key = "orderItems", Title = "Позиции заказов" },
                new AdminTableInfo { Key = "ceremonies", Title = "Церемонии" },
                new AdminTableInfo { Key = "ceremonySchedules", Title = "Расписания" },
                new AdminTableInfo { Key = "bookings", Title = "Бронирования" }
            };
        }

        // данные выбранной таблицы (фильтр по датам — только для заказов)
        public List<object> GetTableData(string tableKey, DateTime? dateFrom, DateTime? dateTo)
        {
            switch (tableKey)
            {
                case "users":
                    return _uow.Users.GetAll().Cast<object>().ToList();
                case "categories":
                    return _uow.Categories.GetAll().Cast<object>().ToList();
                case "products":
                    return _uow.Products.GetAll().Cast<object>().ToList();
                case "masters":
                    return _uow.Masters.GetAll().Cast<object>().ToList();
                case "salePoints":
                    return _uow.SalePoints.GetAll().Cast<object>().ToList();
                case "orders":
                    var orders = _uow.Orders.GetAll().AsEnumerable();
                    if (dateFrom.HasValue)
                        orders = orders.Where(o => o.CreatedAt.Date >= dateFrom.Value.Date);
                    if (dateTo.HasValue)
                        orders = orders.Where(o => o.CreatedAt.Date <= dateTo.Value.Date);
                    return orders.Cast<object>().ToList();
                case "orderItems":
                    return _uow.OrderItems.GetAll().Cast<object>().ToList();
                case "ceremonies":
                    return _uow.Ceremonies.GetAll().Cast<object>().ToList();
                case "ceremonySchedules":
                    return _uow.CeremonySchedules.GetAll().Cast<object>().ToList();
                case "bookings":
                    return _uow.Bookings.GetAll().Cast<object>().ToList();
                default:
                    return new List<object>();
            }
        }

        // создать запись
        public void CreateEntity(string tableKey, object entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));
            // валидация бизнес-правил
            string error = ValidateEntity(tableKey, entity);
            if (error != null) throw new InvalidOperationException(error);

            switch (tableKey)
            {
                case "users": _uow.Users.Create((User)entity); break;
                case "categories": _uow.Categories.Create((Category)entity); break;
                case "products": _uow.Products.Create((Product)entity); break;
                case "masters": _uow.Masters.Create((Master)entity); break;
                case "salePoints": _uow.SalePoints.Create((SalePoint)entity); break;
                case "orders": _uow.Orders.Create((Order)entity); break;
                case "orderItems": _uow.OrderItems.Create((OrderItem)entity); break;
                case "ceremonies": _uow.Ceremonies.Create((Ceremony)entity); break;
                case "ceremonySchedules": _uow.CeremonySchedules.Create((CeremonySchedule)entity); break;
                case "bookings": _uow.Bookings.Create((Booking)entity); break;
                default: throw new ArgumentException("Неизвестная таблица: " + tableKey);
            }

            _uow.Save();
        }

        // обновить запись
        public void UpdateEntity(string tableKey, object entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));
            // валидация бизнес-правил
            string error = ValidateEntity(tableKey, entity);
            if (error != null) throw new InvalidOperationException(error);

            switch (tableKey)
            {
                case "users": _uow.Users.Update((User)entity); break;
                case "categories": _uow.Categories.Update((Category)entity); break;
                case "products": _uow.Products.Update((Product)entity); break;
                case "masters": _uow.Masters.Update((Master)entity); break;
                case "salePoints": _uow.SalePoints.Update((SalePoint)entity); break;
                case "orders": _uow.Orders.Update((Order)entity); break;
                case "orderItems": _uow.OrderItems.Update((OrderItem)entity); break;
                case "ceremonies": _uow.Ceremonies.Update((Ceremony)entity); break;
                case "ceremonySchedules": _uow.CeremonySchedules.Update((CeremonySchedule)entity); break;
                case "bookings": _uow.Bookings.Update((Booking)entity); break;
                default: throw new ArgumentException("Неизвестная таблица: " + tableKey);
            }

            _uow.Save();
        }

        // удалить запись
        public void DeleteEntity(string tableKey, int id)
        {
            switch (tableKey)
            {
                case "users": _uow.Users.Delete(id); break;
                case "categories": _uow.Categories.Delete(id); break;
                case "products": _uow.Products.Delete(id); break;
                case "masters": _uow.Masters.Delete(id); break;
                case "salePoints": _uow.SalePoints.Delete(id); break;
                case "orders": _uow.Orders.Delete(id); break;
                case "orderItems": _uow.OrderItems.Delete(id); break;
                case "ceremonies": _uow.Ceremonies.Delete(id); break;
                case "ceremonySchedules": _uow.CeremonySchedules.Delete(id); break;
                case "bookings": _uow.Bookings.Delete(id); break;
                default: throw new ArgumentException("Неизвестная таблица: " + tableKey);
            }

            _uow.Save();
        }

        public List<SelectOptionDto> GetCategoriesForSelect()
        {
            return _uow.Categories.GetAll()
                .Select(c => new SelectOptionDto { Id = c.Id, Title = c.Name })
                .ToList();
        }

        public List<SelectOptionDto> GetRolesForSelect()
        {
            return new List<SelectOptionDto>
    {
        new SelectOptionDto { Id = 0, Title = "client" },
        new SelectOptionDto { Id = 1, Title = "admin" }
    };
        }

        public List<SelectOptionDto> GetSalePointsForSelect()
        {
            return _uow.SalePoints.GetAll()
                .Where(p => p.IsActive)
                .Select(p => new SelectOptionDto { Id = p.Id, Title = p.Address })
                .ToList();
        }

        public List<SelectOptionDto> GetDeliveryTypesForSelect()
        {
            return new List<SelectOptionDto>
    {
        new SelectOptionDto { Id = 0, Title = "Самовывоз" },
        new SelectOptionDto { Id = 1, Title = "Доставка" }
    };
        }

        // валидация перед сохранением; возвращает текст ошибки или null
        public string ValidateEntity(string tableKey, object entity)
        {
            if (entity == null) return "Сущность не задана";

            switch (tableKey)
            {
                case "users":
                    {
                        var u = (User)entity;
                        if (string.IsNullOrWhiteSpace(u.FullName))
                            return "ФИО обязательно для заполнения";
                        if (string.IsNullOrWhiteSpace(u.Phone))
                            return "Телефон обязателен для заполнения";
                        // телефон: +7XXXXXXXXXX или 11 цифр, допускаем +, пробел, скобки, дефис
                        if (!IsValidPhone(u.Phone))
                            return "Некорректный номер телефона";
                        if (string.IsNullOrWhiteSpace(u.Role))
                            return "Роль обязательна для заполнения";
                        return null;
                    }

                case "categories":
                    {
                        var c = (Category)entity;
                        if (string.IsNullOrWhiteSpace(c.Name))
                            return "Название обязательно для заполнения";
                        return null;
                    }

                case "products":
                    {
                        var p = (Product)entity;
                        if (string.IsNullOrWhiteSpace(p.Name))
                            return "Название обязательно для заполнения";
                        if (p.CategoryId <= 0)
                            return "Выберите категорию";
                        if (p.PurchasePrice < 0)
                            return "Закупочная цена не может быть отрицательной";
                        if (p.SalePrice < 0)
                            return "Цена продажи не может быть отрицательной";
                        if (p.StockQuantity < 0)
                            return "Остаток не может быть отрицательным";
                        return null;
                    }

                case "masters":
                    {
                        var m = (Master)entity;
                        if (string.IsNullOrWhiteSpace(m.FullName))
                            return "ФИО обязательно для заполнения";
                        if (string.IsNullOrWhiteSpace(m.Phone))
                            return "Телефон обязателен для заполнения";
                        if (!Regex.IsMatch(m.Phone, @"^\+?[0-9\s\-\(\)]{10,18}$"))
                            return "Некорректный номер телефона";
                        return null;
                    }

                case "salePoints":
                    {
                        var sp = (SalePoint)entity;
                        if (string.IsNullOrWhiteSpace(sp.Name))
                            return "Название обязательно для заполнения";
                        if (string.IsNullOrWhiteSpace(sp.Address))
                            return "Адрес обязателен для заполнения";
                        return null;
                    }

                case "orders":
                    {
                        var o = (Order)entity;
                        if (o.UserId <= 0) return "Укажите пользователя";
                        if (o.TotalCost < 0) return "Стоимость заказа не может быть отрицательной";

                        var dt = o.DeliveryType ?? "";
                        bool isPickup = dt == "Pickup" || dt == "Самовывоз";
                        bool isDelivery = dt == "Delivery" || dt == "Доставка";

                        if (!isPickup && !isDelivery)
                            return "Укажите тип доставки";

                        if (isPickup)
                        {
                            if (!o.SalePointId.HasValue || o.SalePointId.Value <= 0)
                                return "Для самовывоза выберите точку продаж";
                            if (!string.IsNullOrWhiteSpace(o.DeliveryAddress))
                                return "Для самовывоза адрес доставки должен быть пустым";
                        }
                        else
                        {
                            if (o.SalePointId.HasValue && o.SalePointId.Value > 0)
                                return "Для доставки точка продаж должна быть пустой";
                            if (string.IsNullOrWhiteSpace(o.DeliveryAddress))
                                return "Для доставки укажите адрес";
                        }

                        return null;
                    }

                case "ceremonies":
                    {
                        var cer = (Ceremony)entity;
                        if (string.IsNullOrWhiteSpace(cer.Name))
                            return "Название обязательно для заполнения";
                        if (cer.Duration <= 0)
                            return "Длительность должна быть больше нуля";
                        if (cer.Price < 0)
                            return "Стоимость не может быть отрицательной";
                        return null;
                    }

                case "ceremonySchedules":
                    {
                        var cs = (CeremonySchedule)entity;
                        if (cs.CeremonyId <= 0) return "Укажите церемонию";
                        if (cs.SalePointId <= 0) return "Укажите точку продаж";
                        if (cs.MasterId <= 0) return "Укажите мастера";
                        if (cs.MaxParticipants <= 0) return "Максимум участников должен быть больше нуля";
                        if (cs.CurrentParticipants < 0) return "Текущее число участников не может быть отрицательным";
                        return null;
                    }

                case "bookings":
                    {
                        var b = (Booking)entity;
                        if (b.UserId <= 0) return "Укажите пользователя";
                        if (b.ScheduleId <= 0) return "Укажите расписание";
                        return null;
                    }

                default:
                    return "Неизвестная таблица: " + tableKey;
            }
        }

        private bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return false;

            // убираем все разделители
            var digits = new string(phone.Where(char.IsDigit).ToArray());

            // допустимые форматы:
            // +7XXXXXXXXXX (11 цифр) / 7XXXXXXXXXX / 8XXXXXXXXXX (11 цифр)
            // или 10 цифр (локальный номер)
            if (digits.Length == 11 && (digits[0] == '7' || digits[0] == '8'))
                return true;
            if (digits.Length == 12 && digits[0] == '7' && phone.TrimStart().StartsWith("+"))
                return true;
            if (digits.Length == 10)
                return true;

            return false;
        }

        public OrderDto GetOrderDetailsForAdmin(int orderId)
        {
            var order = _uow.Orders.GetById(orderId);
            if (order == null) return null;

            var items = _uow.OrderItems.GetAll()
                .Where(oi => oi.OrderId == orderId)
                .Select(oi =>
                {
                    var prod = _uow.Products.GetById(oi.ProductId);
                    return new OrderItemDto
                    {
                        ProductId = oi.ProductId,
                        ProductName = prod != null ? prod.Name : "",
                        Quantity = oi.Quantity,
                        Price = oi.Price
                    };
                }).ToList();

            string spAddress = null;
            if (order.SalePointId.HasValue)
            {
                var sp = _uow.SalePoints.GetById(order.SalePointId.Value);
                spAddress = sp != null ? sp.Address : null;
            }

            return new OrderDto
            {
                Id = order.Id,
                UserId = order.UserId,
                SalePointId = order.SalePointId,
                SalePointAddress = spAddress,
                TotalCost = order.TotalCost,
                DeliveryAddress = order.DeliveryAddress,
                OrderStatus = order.OrderStatus,
                CreatedAt = order.CreatedAt,
                DeliveryType = order.DeliveryType,
                Items = items
            };
        }

        #region Schedule
        public List<EventDayDto> GetAdminTwoWeekSchedule()
        {
            var today = DateTime.Today;
            int diff = (7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7;
            DateTime monday = today.AddDays(-diff);
            DateTime end = monday.AddDays(14);

            var schedules = _uow.CeremonySchedules.GetInPeriod(monday, end);
            var masters = _uow.Masters.GetAll().ToDictionary(m => m.Id, m => m.FullName);
            var points = _uow.SalePoints.GetAll().ToDictionary(p => p.Id, p => p.Address);
            var ceremonies = _uow.Ceremonies.GetAll().ToDictionary(c => c.Id);

            var result = new List<EventDayDto>();

            for (int i = 0; i < 14; i++)
            {
                var day = monday.AddDays(i);
                var dayDto = new EventDayDto
                {
                    Date = day,
                    DayTitle = day.ToString("dd.MM ddd", new System.Globalization.CultureInfo("ru-RU")),
                    IsPast = day < DateTime.Today,
                    Events = schedules
                        .Where(s => s.StartDatetime.Date == day)
                        .OrderBy(s => s.StartDatetime)
                        .Select(s =>
                        {
                            ceremonies.TryGetValue(s.CeremonyId, out var cer);
                            masters.TryGetValue(s.MasterId, out var masterName);
                            points.TryGetValue(s.SalePointId, out var address);

                            return new EventScheduleItemDto
                            {
                                ScheduleId = s.Id,
                                CeremonyId = s.CeremonyId,
                                CeremonyName = cer != null ? cer.Name : "",
                                CeremonyType = cer != null ? cer.Type : "",
                                Duration = cer != null ? cer.Duration : 0,
                                Price = cer != null ? cer.Price : 0,
                                Description = cer != null ? cer.Description : "",
                                Status = s.Status,
                                StartDatetime = s.StartDatetime,
                                MaxParticipants = s.MaxParticipants,
                                CurrentParticipants = s.CurrentParticipants,
                                MasterId = s.MasterId,
                                SalePointId = s.SalePointId,
                                MasterName = masterName,
                                SalePointAddress = address,
                                IsPast = day < DateTime.Today || s.StartDatetime < DateTime.Now,
                                Bookings = _uow.Bookings.GetByScheduleId(s.Id)
                                    .Select(b => new BookingDto
                                    {
                                        Id = b.Id,
                                        UserId = b.UserId,
                                        ScheduleId = b.ScheduleId,
                                        BookingType = b.BookingType,
                                        Status = b.Status,
                                        CreatedAt = b.CreatedAt
                                    }).ToList()
                            };
                        }).ToList()
                };
                result.Add(dayDto);
            }

            return result;
        }

        public List<SelectOptionDto> GetCeremoniesForSelect()
        {
            return _uow.Ceremonies.GetAll()
                .Select(c => new SelectOptionDto { Id = c.Id, Title = c.Name })
                .ToList();
        }

        public List<SelectOptionDto> GetMastersForSelect()
        {
            return _uow.Masters.GetAll()
                .Where(m => m.IsActive)
                .Select(m => new SelectOptionDto { Id = m.Id, Title = m.FullName })
                .ToList();
        }

        public List<SelectOptionDto> GetStatusesForSelect()
        {
            return new List<SelectOptionDto>
    {
        new SelectOptionDto { Id = 0, Title = "Запланировано" },
        new SelectOptionDto { Id = 1, Title = "Проведено" },
        new SelectOptionDto { Id = 2, Title = "Отменено" }
    };
        }

        public void AddSchedule(CeremonyScheduleEditDto dto)
        {
            ValidateSchedule(dto);

            var entity = new CeremonySchedule
            {
                CeremonyId = dto.CeremonyId,
                SalePointId = dto.SalePointId,
                MasterId = dto.MasterId,
                StartDatetime = dto.StartDatetime,
                MaxParticipants = dto.MaxParticipants,
                CurrentParticipants = dto.CurrentParticipants,
                Status = dto.Status
            };

            _uow.CeremonySchedules.Create(entity);
            _uow.Save();
        }

        public void UpdateSchedule(CeremonyScheduleEditDto dto)
        {
            ValidateSchedule(dto);

            var entity = _uow.CeremonySchedules.GetById(dto.Id);
            if (entity == null) throw new Exception("Расписание не найдено");

            entity.CeremonyId = dto.CeremonyId;
            entity.SalePointId = dto.SalePointId;
            entity.MasterId = dto.MasterId;
            entity.StartDatetime = dto.StartDatetime;
            entity.MaxParticipants = dto.MaxParticipants;
            entity.CurrentParticipants = dto.CurrentParticipants;
            entity.Status = dto.Status;

            _uow.CeremonySchedules.Update(entity);
            _uow.Save();
        }

        public void DeleteSchedule(int scheduleId)
        {
            var entity = _uow.CeremonySchedules.GetById(scheduleId);
            if (entity == null) throw new Exception("Расписание не найдено");

            _uow.CeremonySchedules.Delete(scheduleId);
            _uow.Save();
        }

        private void ValidateSchedule(CeremonyScheduleEditDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (dto.CeremonyId <= 0) throw new Exception("Выберите мероприятие");
            if (dto.MasterId <= 0) throw new Exception("Выберите мастера");
            if (dto.SalePointId <= 0) throw new Exception("Выберите точку продаж");
            if (dto.StartDatetime < DateTime.Now) throw new Exception("Дата не может быть в прошлом");
            if (dto.StartDatetime > DateTime.Today.AddDays(14)) throw new Exception("Дата не может быть позже, чем через 14 дней");
            if (dto.MaxParticipants <= 0) throw new Exception("Максимум участников должен быть больше нуля");
            if (string.IsNullOrWhiteSpace(dto.Status)) throw new Exception("Выберите статус");
        }
        #endregion
    }
}