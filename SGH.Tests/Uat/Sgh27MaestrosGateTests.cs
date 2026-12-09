using System.Reflection;
using SGH.Application.Mid;
using SGH.Application.Navegacion;
using SGH.Domain.Listas;

namespace SGH.Tests.Uat;

/// <summary>
/// Baseline técnico gate SGH 2.7.0 (repo / CI). No sustituye UAT con usuarios clave ni HOTELDB.
/// </summary>
public sealed class Sgh27MaestrosGateTests
{
    [Fact]
    public void Lote_listas_2_1_1a_coincide_con_documentacion()
    {
        int[] esperado = [1, 5, 6, 7, 8, 17];
        Assert.Equal(esperado, CatalogosListasLotes.Lote2_1_1a);
        Assert.Equal(esperado.Length, CatalogosListasLotes.NombresCortos.Count);
    }

    [Theory]
    [MemberData(nameof(PantallasAlcance))]
    public void Menu_legado_mapea_a_pagina_NewRest(Sgh27MaestrosCatalogo.PantallaUat pantalla)
    {
        Assert.True(MapeoEnlacesMenu.TryMapear(pantalla.LinkLegado, out var mapeo));
        Assert.Equal(pantalla.RutaPagina, mapeo.RutaPagina);
        Assert.False(string.IsNullOrWhiteSpace(mapeo.ClaveModulo));
    }

    [Theory]
    [MemberData(nameof(PantallasAlcance))]
    public void Mid_expone_opciones_CRUD_minimas(Sgh27MaestrosCatalogo.PantallaUat pantalla)
    {
        var opciones = LeerOpciones(pantalla.TipoMid);
        var textos = opciones.Select(o => o.Opcion).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var requerida in Sgh27MaestrosCatalogo.OpcionesCrudMinimas)
            Assert.True(textos.Contains(requerida), $"Falta '{requerida}' en {pantalla.TipoMid.Name}");
    }

    [Fact]
    public void Alcance_2_7_cubre_once_pantallas_maestros()
    {
        Assert.Equal(11, Sgh27MaestrosCatalogo.Pantallas.Length);
    }

    public static IEnumerable<object[]> PantallasAlcance() =>
        Sgh27MaestrosCatalogo.Pantallas.Select(p => new object[] { p });

    private static IReadOnlyList<AccionApi> LeerOpciones(Type tipoMid)
    {
        var field = tipoMid.GetField("Opciones", BindingFlags.Public | BindingFlags.Static);
        Assert.NotNull(field);
        var valor = field.GetValue(null);
        Assert.IsAssignableFrom<IReadOnlyList<AccionApi>>(valor);
        return (IReadOnlyList<AccionApi>)valor!;
    }
}