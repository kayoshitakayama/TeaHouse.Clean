using Ninject;
using Ninject.Modules;
using TeaHouse.DAL;
using TeaHouse.Interfaces;
using System.Configuration;

namespace TeaHouse.BLL.Util
{
    public class BllModule : NinjectModule
    {
        public override void Load()
        {
            Bind<TeaHouseDbContext>().ToSelf().WithConstructorArgument(
                "connectionString",
                ConfigurationManager.ConnectionStrings["TeaHouseDbConnection"].ConnectionString
            );

            Bind<IUnitOfWork>().To<UnitOfWork>().InTransientScope();
        }
    }
}