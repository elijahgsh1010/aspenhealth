namespace Aspenhealth.Core.Utility;

public interface IHasConcurrencyStamp
{
    string ConcurrencyStamp { get; set; }
}