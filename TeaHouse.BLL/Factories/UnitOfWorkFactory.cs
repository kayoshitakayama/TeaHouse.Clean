using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeaHouse.Interfaces;
using TeaHouse.Interfaces.Factories;
using TeaHouse.DAL;
using System.Configuration;

namespace TeaHouse.BLL.Factories
{
    public class UnitOfWorkFactory : IUnitOfWorkFactory
    {
        public IUnitOfWork Create()
        {
            // Читаем строку подключения из App.config
            string connectionString = ConfigurationManager.ConnectionStrings["TeaHouseDbConnection"].ConnectionString;

            // Передаем её в контекст
            var context = new TeaHouseDbContext(connectionString);

            return new UnitOfWork(context);
        }
    }
}
