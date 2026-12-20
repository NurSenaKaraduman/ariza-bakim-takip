using ArizaBakimTakip.Application.Models;
using ArizaBakimTakip.Domain.Entities;

namespace ArizaBakimTakip.Application.Interfaces;

public interface IArizaTahmincisi
{
    ArizaTahmini TahminEt(Olcum olcum);
}
