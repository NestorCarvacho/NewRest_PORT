using SGH.Application.Mid;

namespace SGH.Tests.Uat;

/// <summary>
/// Alcance SGH 2.7 — validación funcional maestros (debe coincidir con
/// <c>Docs/SGH-2.7-validacion-funcional-maestros.md</c>).
/// </summary>
public static class Sgh27MaestrosCatalogo
{
    public static readonly string[] OpcionesCrudMinimas = ["listar", "obtener", "crear", "editar", "eliminar"];

    public static readonly PantallaUat[] Pantallas =
    [
        new("Listas", "/app/config/lista", "/Configuracion/Listas", typeof(MidListas), null),
        new("Empresas", "/app/config/empresa", "/Empresas/Datos", typeof(MidEmpresas), null),
        new("Áreas empresa", "/app/config/areasempresa", "/Configuracion/AreasEmpresa", typeof(MidAreasEmpresa), null),
        new("Unidades de negocio", "/app/config/unidadesNegocio", "/Configuracion/UnidadesNegocio", typeof(MidUnidadesNegocio), null),
        new("Divisiones", "/app/config/divisiones", "/Configuracion/Divisiones", typeof(MidDivisiones), null),
        new("Departamentos", "/app/config/departamentos", "/Configuracion/Departamentos", typeof(MidDepartamentos), null),
        new("Campamentos", "/app/config/campamento", "/Configuracion/Campamentos", typeof(MidCampamentos), null),
        new("Pabellones", "/app/config/pabellones", "/Configuracion/Pabellones", typeof(MidPabellones), null),
        new("Tipos módulo", "/app/config/tipomodulo", "/Configuracion/TiposModulo", typeof(MidTiposModulo), null),
        new("Estándares habitación", "/app/config/standardhabitacion", "/Configuracion/StandardsHabitacion", typeof(MidStandardsHabitacion), null),
        new("Módulos", "/app/config/modulo", "/Configuracion/Modulos", typeof(MidModulos), null),
    ];

    public sealed record PantallaUat(
        string Nombre,
        string LinkLegado,
        string RutaPagina,
        Type TipoMid,
        string? Notas);
}