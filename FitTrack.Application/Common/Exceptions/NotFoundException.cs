namespace FitTrack.Application.Common.Exceptions;

public class NotFoundException : Exception
{
    public NotFoundException(string entitet, object kljuc)
        : base($"{entitet} sa identifikatorom '{kljuc}' nije pronađen.")
    {
    }
}
