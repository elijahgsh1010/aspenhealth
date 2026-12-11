using System.Globalization;

namespace Aspenhealth.Core.Exceptions;

public class UserFriendlyException : Exception
{
    public UserFriendlyException() : base() { }

    public UserFriendlyException(string message) : base(message) { }

    public UserFriendlyException(string message, params object[] args)
        : base(string.Format(CultureInfo.CurrentCulture, message, args))
    {
    }
}