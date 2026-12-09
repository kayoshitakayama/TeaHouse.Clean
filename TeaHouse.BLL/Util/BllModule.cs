using Ninject;
using Ninject.Modules;
using TeaHouse.BLL.Factories;
using TeaHouse.Interfaces;
using TeaHouse.Interfaces.Factories;

namespace TeaHouse.BLL.Util
{
    public class BllModule : NinjectModule
    {
        public override void Load()
        {
            // Добавьте эту строку, чтобы Ninject знал, что использовать для IUnitOfWorkFactory
            Bind<IUnitOfWorkFactory>().To<UnitOfWorkFactory>();

            // Ваша существующая привязка для IUnitOfWork
            Bind<IUnitOfWork>().ToMethod(ctx =>
                ctx.Kernel.Get<IUnitOfWorkFactory>().Create()
            ).InTransientScope();
        }
    }
}