using System;
using System.Collections.Generic;
using System.Text;

namespace RentCar.Core.UnitOfWorks
{
    public interface IUnitOfWork
    {
        Task CommitAsync();
        void Commit();

    }
}
