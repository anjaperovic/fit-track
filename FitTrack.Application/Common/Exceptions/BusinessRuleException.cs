namespace FitTrack.Application.Common.Exceptions;


public class BusinessRuleException : Exception
{
    public BusinessRuleException(string poruka) : base(poruka)
    {
    }
}
