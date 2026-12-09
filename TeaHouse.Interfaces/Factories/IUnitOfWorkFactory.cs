using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeaHouse.Interfaces.Factories
{
    public interface IUnitOfWorkFactory
    {
        IUnitOfWork Create();
    }
}