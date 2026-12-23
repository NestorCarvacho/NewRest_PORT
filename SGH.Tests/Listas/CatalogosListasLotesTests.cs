using SGH.Domain.Listas;

namespace SGH.Tests.Listas;

public sealed class CatalogosListasLotesTests
{
    [Fact]
    public void Lote2_1_1a_contiene_catalogos_criticos_operacion()
    {
        Assert.Contains(5, CatalogosListasLotes.Lote2_1_1a);
        Assert.Contains(1, CatalogosListasLotes.Lote2_1_1a);
        Assert.Equal(6, CatalogosListasLotes.Lote2_1_1a.Length);
    }

    [Fact]
    public void NombreCorto_resuelve_origen_reserva()
    {
        Assert.Contains("Origen", CatalogosListasLotes.NombreCorto(5)!, StringComparison.OrdinalIgnoreCase);
    }
}