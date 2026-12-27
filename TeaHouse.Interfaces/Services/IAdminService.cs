using System;
using System.Collections.Generic;
using TeaHouse.Interfaces.DTO;

namespace TeaHouse.Interfaces.Services
{
    // сервис админ-панели: просмотр и изменение таблиц БД
    public interface IAdminService
    {
        // список таблиц: ключ + отображаемое имя
        IReadOnlyList<AdminTableInfo> GetTables();

        // данные выбранной таблицы; фильтр по датам — только для заказов
        List<object> GetTableData(string tableKey, DateTime? dateFrom, DateTime? dateTo);

        // создать запись в таблице
        void CreateEntity(string tableKey, object entity);

        // обновить запись
        void UpdateEntity(string tableKey, object entity);

        // удалить запись по id
        void DeleteEntity(string tableKey, int id);

        // значения для выпадающих списков
        List<SelectOptionDto> GetCategoriesForSelect();
        List<SelectOptionDto> GetRolesForSelect();
        List<SelectOptionDto> GetSalePointsForSelect();
        List<SelectOptionDto> GetDeliveryTypesForSelect();

        // валидация сущности по ключу таблицы; null — ошибок нет
        string ValidateEntity(string tableKey, object entity);

        // расписание
        List<EventDayDto> GetAdminTwoWeekSchedule();
        void AddSchedule(CeremonyScheduleEditDto dto);
        void UpdateSchedule(CeremonyScheduleEditDto dto);
        void DeleteSchedule(int scheduleId);

        // для выпадающих списков формы расписания
        List<SelectOptionDto> GetCeremoniesForSelect();
        List<SelectOptionDto> GetMastersForSelect();
        List<SelectOptionDto> GetStatusesForSelect();

        OrderDto GetOrderDetailsForAdmin(int orderId);
    }

    // описание таблицы для меню админа
    public class AdminTableInfo
    {
        public string Key { get; set; }
        public string Title { get; set; }
    }
}