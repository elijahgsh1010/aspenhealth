using System.Data;
using Aspenhealth.Core.Utility;

namespace Aspenhealth.Core.Uow;

public static class UnitOfWorkManagerExtensions
{
    public static IUnitOfWork Begin(
        this IUnitOfWorkManager unitOfWorkManager,
        bool requiresNew = false,
        bool isTransactional = false,
        IsolationLevel? isolationLevel = null,
        int? timeout = null)
    {
        Check.NotNull(unitOfWorkManager, nameof(unitOfWorkManager));

        return unitOfWorkManager.Begin(new AbpUnitOfWorkOptions
        {
            IsTransactional = isTransactional,
            IsolationLevel = isolationLevel,
            Timeout = timeout
        }, requiresNew);
    }

    public static void BeginReserved(this IUnitOfWorkManager unitOfWorkManager, string reservationName)
    {
        Check.NotNull(unitOfWorkManager, nameof(unitOfWorkManager));
        Check.NotNull(reservationName, nameof(reservationName));

        unitOfWorkManager.BeginReserved(reservationName, new AbpUnitOfWorkOptions());
    }

    public static void TryBeginReserved(this IUnitOfWorkManager unitOfWorkManager, string reservationName)
    {
        Check.NotNull(unitOfWorkManager, nameof(unitOfWorkManager));
        Check.NotNull(reservationName, nameof(reservationName));

        unitOfWorkManager.TryBeginReserved(reservationName, new AbpUnitOfWorkOptions());
    }
}
