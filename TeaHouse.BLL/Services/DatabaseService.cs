using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeaHouse.DAL; 
using TeaHouse.Interfaces.Services;

namespace TeaHouse.BLL.Services
{
    public class DatabaseService : IDatabaseService
    {
        public void Initialize()
        {
            // Читаем строку подключения
            string connectionString = ConfigurationManager.ConnectionStrings["TeaHouseDbConnection"].ConnectionString;
        }
    }
}