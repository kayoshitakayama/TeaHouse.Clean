using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TeaHouse.Domain.Entities;
using TeaHouse.PL.Views;

namespace TeaHouse.PL.Services
{
    public static class EntityDialogService
    {
        public static object CreateEntity(string tableKey) => Activator.CreateInstance(GetType(tableKey));

        private static Type GetType(string tableKey)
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
                default: throw new ArgumentException(tableKey);
            }
        }

        public static object CloneForEdit(string tableKey, object source)
        {
            if (source == null) return null;
            var type = GetType(tableKey);
            var clone = Activator.CreateInstance(type);
            foreach (var prop in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                if (!prop.CanRead || !prop.CanWrite) continue;
                prop.SetValue(clone, prop.GetValue(source));
            }
            return clone;
        }

        public static bool ShowEditDialog(string tableKey, object entity)
        {
            var type = entity.GetType();
            var win = new EntityEditWindow();
            win.Fields = type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.CanRead && p.CanWrite && IsSimple(p.PropertyType))
                .Select(p => new FieldItem
                {
                    Title = p.Name,
                    PropertyName = p.Name,
                    Value = p.GetValue(entity)?.ToString() ?? "",
                    IsEditable = p.Name != "Id"
                }).ToList();

            win.DataContext = win;
            if (win.ShowDialog() == true)
            {
                foreach (var f in win.Fields)
                {
                    var prop = type.GetProperty(f.PropertyName);
                    if (prop == null) continue;
                    try
                    {
                        object val = Convert.ChangeType(f.Value, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
                        prop.SetValue(entity, val);
                    }
                    catch { /* можно показать ошибку, но для простоты пропускаем */ }
                }
                return true;
            }
            return false;
        }

        public static int GetId(string tableKey, object entity)
        {
            var prop = entity.GetType().GetProperty("Id");
            return prop != null ? (int)prop.GetValue(entity) : 0;
        }

        private static bool IsSimple(Type t) =>
            t.IsPrimitive || t.IsEnum || t == typeof(string) || t == typeof(decimal) ||
            t == typeof(DateTime) || t == typeof(DateTime?);
    }
}