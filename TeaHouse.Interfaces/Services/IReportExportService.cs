using System.Collections.Generic;
using TeaHouse.Interfaces.DTO;

namespace TeaHouse.Interfaces.Services
{
    // сервис экспорта отчётов в CSV/PDF
    public interface IReportExportService
    {
        void ExportToExcel(RevenueReportDto report, string path);
        void ExportToPdf(RevenueReportDto report, string path);
        void ExportAverageCheckToExcel(AverageCheckReportDto report, string path);
        void ExportAverageCheckToPdf(AverageCheckReportDto report, string path);
        void ExportPopularProductsToExcel(List<PopularProductDto> list, string path);
        void ExportPopularProductsToPdf(List<PopularProductDto> list, string path);
        void ExportPopularSalePointsToExcel(List<PopularSalePointDto> list, string path);
        void ExportPopularSalePointsToPdf(List<PopularSalePointDto> list, string path);
    }
}