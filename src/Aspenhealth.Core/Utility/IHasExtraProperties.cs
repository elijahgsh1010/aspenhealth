using Aspenhealth.Core.Utility.ExtraProperties;

namespace Aspenhealth.Core.Utility;

public interface IHasExtraProperties
{
    ExtraPropertyDictionary ExtraProperties { get; set; }
}