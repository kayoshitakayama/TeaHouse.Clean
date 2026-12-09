using Ninject;
using Ninject.Modules;
using TeaHouse.BLL.Services;    
using TeaHouse.BLL.Util;        
using TeaHouse.Interfaces.Services;

namespace TeaHouse.PL
{
    public class ServiceModule : NinjectModule
    {
        public override void Load()
        {
            Kernel.Load(new BllModule());

            Bind<IProductService>().To<ProductService>();
            Bind<IUserService>().To<UserService>();
            Bind<IOrderService>().To<OrderService>();
            Bind<IDatabaseService>().To<DatabaseService>();
            Bind<ICategoryService>().To<CategoryService>();
        }
    }
}