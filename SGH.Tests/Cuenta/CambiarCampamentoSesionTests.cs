using SGH.Application.Cuenta.Interfaces;
using SGH.Application.Cuenta.Opciones;
using SGH.Application.Cuenta.UseCases;
using SGH.Domain.Cuenta;
using SGH.Domain.Cuenta.Entities;

namespace SGH.Tests.Cuenta;

public sealed class CambiarCampamentoSesionTests
{
    [Fact]
    public async Task Rechaza_si_perfil_no_es_gestion_ti()
    {
        var caso = new CambiarCampamentoSesion(new ConsultaNula(), new OpcionesSesion { MinutosPorDefecto = 60 });
        var resultado = await caso.EjecutarAsync(
            new SolicitudCambiarCampamentoSesion("123", MatrizPerfiles.OperacionesA, 1),
            CancellationToken.None);

        Assert.IsType<ResultadoCambiarCampamentoSesion.Rechazado>(resultado);
    }

    [Fact]
    public async Task Acepta_cambio_entre_campamentos_gestion_ti()
    {
        var consulta = new ConsultaConPerfiles();
        var caso = new CambiarCampamentoSesion(consulta, new OpcionesSesion { MinutosPorDefecto = 60 });
        var resultado = await caso.EjecutarAsync(
            new SolicitudCambiarCampamentoSesion("18851631-9", MatrizPerfiles.GestionTi, 202),
            CancellationToken.None);

        var aceptado = Assert.IsType<ResultadoCambiarCampamentoSesion.Aceptado>(resultado);
        Assert.Equal(99, aceptado.Sesion.CampamentoId);
        Assert.Equal(202, aceptado.Sesion.AsignacionPerfilId);
    }

    private sealed class ConsultaNula : Domain.Cuenta.Interfaces.IConsultaAutenticacion
    {
        public Task<UsuarioLogin?> ObtenerParaLoginAsync(string rut, int loginInterno, CancellationToken cancellationToken) =>
            Task.FromResult<UsuarioLogin?>(null);

        public Task<int> ObtenerEstadoAsync(string rut, CancellationToken cancellationToken) =>
            Task.FromResult(CodigoEstadoUsuario.Vigente);

        public Task<IReadOnlyList<PerfilCampamentoUsuario>> ObtenerCampamentosYPerfilesAsync(string rut, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<PerfilCampamentoUsuario>>([]);

        public Task<IReadOnlyList<string>> ObtenerHistorialContrasenasAsync(string rut, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<string>>([]);
    }

    private sealed class ConsultaConPerfiles : Domain.Cuenta.Interfaces.IConsultaAutenticacion
    {
        public Task<UsuarioLogin?> ObtenerParaLoginAsync(string rut, int loginInterno, CancellationToken cancellationToken) =>
            Task.FromResult<UsuarioLogin?>(new UsuarioLogin(1, rut, "QA", "", "", MatrizPerfiles.GestionTi, 1, true));

        public Task<int> ObtenerEstadoAsync(string rut, CancellationToken cancellationToken) =>
            Task.FromResult(CodigoEstadoUsuario.Vigente);

        public Task<IReadOnlyList<PerfilCampamentoUsuario>> ObtenerCampamentosYPerfilesAsync(string rut, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<PerfilCampamentoUsuario>>([
                new PerfilCampamentoUsuario(201, MatrizPerfiles.GestionTi, "Gestión TI", 10, "Camp A", 1, "Mand", "Camp A / Gestión TI", 1, "QA"),
                new PerfilCampamentoUsuario(202, MatrizPerfiles.GestionTi, "Gestión TI", 99, "Camp B", 1, "Mand", "Camp B / Gestión TI", 1, "QA")
            ]);

        public Task<IReadOnlyList<string>> ObtenerHistorialContrasenasAsync(string rut, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<string>>([]);
    }
}