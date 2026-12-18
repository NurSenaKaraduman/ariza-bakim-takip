namespace ArizaBakimTakip.Application.Exceptions;

// Beklenen iş kuralı ihlalleri, teknik arızalardan ayrı yakalanabilir.
public sealed class IsKuraliException : Exception
{
    public IsKuraliException(string mesaj) : base(mesaj) { }
    public IsKuraliException(string mesaj, Exception icHata) : base(mesaj, icHata) { }
}
