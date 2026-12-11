namespace Aspenhealth.Core.Uow;

public interface IUnitOfWorkTransactionBehaviourProvider
{
    bool? IsTransactional { get; }
}
