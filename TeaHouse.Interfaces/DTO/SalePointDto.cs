namespace TeaHouse.Interfaces.DTO
{
    // DTO точки продаж
    public class SalePointDto
    {
        // id точки
        public int Id { get; set; }

        // название
        public string Name { get; set; }

        // адрес
        public string Address { get; set; }

        // активна ли точка
        public bool IsActive { get; set; }
    }
}