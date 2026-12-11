
namespace Aspenhealth.Core.Uow;

public class NullUnitOfWorkTransactionBehaviourProvider : IUnitOfWorkTransactionBehaviourProvider
{
    public bool? IsTransactional => null;
}
