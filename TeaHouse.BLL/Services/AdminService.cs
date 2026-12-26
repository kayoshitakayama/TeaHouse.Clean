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
                new AdminTableInfo { Key = "subscriptions", Title = "Подписки" },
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
                case "subscriptions":
                    return _uow.Subscriptions.GetAll().Cast<object>().ToList();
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
                case "subscriptions": _uow.Subscriptions.Create((Subscription)entity); break;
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
                case "subscriptions": _uow.Subscriptions.Update((Subscription)entity); break;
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
                case "subscriptions": _uow.Subscriptions.Delete(id); break;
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
                        if (!Regex.IsMatch(u.Phone, @"^\+?[0-9\s\-\(\)]{10,18}$"))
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

                case "subscriptions":
                    {
                        var s = (Subscription)entity;
                        if (s.UserId <= 0) return "Укажите пользователя";
                        if (s.TotalVisits < 0) return "Количество посещений не может быть отрицательным";
                        if (s.RemainingVisits < 0) return "Остаток посещений не может быть отрицательным";
                        return null;
                    }

                case "orders":
                    {
                        var o = (Order)entity;
                        if (o.UserId <= 0) return "Укажите пользователя";
                        if (o.TotalCost < 0) return "Стоимость заказа не может быть отрицательной";
                        return null;
                    }

                case "orderItems":
                    {
                        var oi = (OrderItem)entity;
                        if (oi.OrderId <= 0) return "Укажите заказ";
                        if (oi.ProductId <= 0) return "Укажите товар";
                        if (oi.Quantity <= 0) return "Количество должно быть больше нуля";
                        if (oi.Price < 0) return "Цена не может быть отрицательной";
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
    }
}