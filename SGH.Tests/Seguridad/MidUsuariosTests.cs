using SGH.Application.Mid;
using SGH.Application.Sesion;
using SGH.Domain.Cuenta.Interfaces;
using SGH.Domain.Seguridad.Interfaces;

namespace SGH.Tests.Seguridad;

public class MidUsuariosTests
{
    [Fact]
    public async Task Listar_sin_mandante_falla()
    {
        var mid = new MidUsuarios(new ConsultaNula(), new ComandoNulo(), new PerfilesNulo(), new VerificadorNulo());
        var ejecucion = await mid.EjecutarAsync(
            new FiltroPeticion { Opcion = "listar", Resto = new() },
            new DatosSesion(1, 10, 0),
            CancellationToken.None);
        Assert.Equal(400, ejecucion.Status);
    }

    private sealed class ConsultaNula : IConsultaUsuariosAdmin
    {
        public Task<ListadoUsuariosPaginado> ListarAsync(FiltroListadoUsuariosAdmin filtro, CancellationToken cancellationToken) =>
            Task.FromResult(new ListadoUsuariosPaginado([], 0, 1, 25));
        public Task<UsuarioAdminDetalle?> ObtenerAsync(int id, int empresaMandanteId, CancellationToken cancellationToken) =>
            Task.FromResult<UsuarioAdminDetalle?>(null);
    }

    private sealed class PerfilesNulo : IConsultaPerfilesAdmin
    {
        public Task<IReadOnlyList<PerfilListado>> ListarAsync(int empresaMandanteId, bool soloActivos, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<PerfilListado>>([]);
        public Task<PerfilDetalle?> ObtenerAsync(int id, CancellationToken cancellationToken) =>
            Task.FromResult<PerfilDetalle?>(null);
    }

    private sealed class ComandoNulo : IComandoUsuariosAdmin
    {
        public Task<int> GuardarAsync(UsuarioAdminGuardar datos, CancellationToken cancellationToken) => Task.FromResult(1);
    }

    private sealed class VerificadorNulo : IVerificadorContrasena
    {
        public bool Coincide(string contrasenaPlana, string hashAlmacenado, bool md5Retirado, string? hashAlmacenadoV2 = null) => false;
        public bool EsHashMd5Legado(string hashAlmacenado) => false;
        public bool EsHashBcrypt(string hashAlmacenado) => true;
        public string CrearHashBcrypt(string contrasenaPlana) => "$2a$11$abcdefghijklmnopqrstuvwxyz012345678901234567890";
        public string CrearHuellaMd5Legado(string contrasenaPlana) => "md5";
    }
}