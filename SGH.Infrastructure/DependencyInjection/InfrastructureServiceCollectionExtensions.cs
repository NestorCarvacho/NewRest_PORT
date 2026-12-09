using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SGH.Application.DependencyInjection;
using SGH.Application.Cuenta.Opciones;
using SGH.Application.Reserva.Interfaces;
using SGH.Domain.Censo.Interfaces;
using SGH.Domain.Cuenta.Interfaces;
using SGH.Domain.Reserva.Interfaces;
using SGH.Infrastructure.Data;
using SGH.Infrastructure.Persistence;
using SGH.Infrastructure.Censo.Commands;
using SGH.Infrastructure.Censo.Queries;
using SGH.Infrastructure.Cuenta.Commands;
using SGH.Infrastructure.Cuenta.Queries;
using SGH.Infrastructure.Cuenta.Security;
using SGH.Infrastructure.Reserva.Commands;
using SGH.Infrastructure.Reserva.Planillas;
using SGH.Infrastructure.Reserva.Queries;
using SGH.Application.Habitacion.Interfaces;
using SGH.Application.Solicitud.Interfaces;
using SGH.Infrastructure.Solicitud.Commands;
using SGH.Infrastructure.Solicitud.Queries;
using SGH.Application.SolicitudEmpresa.Interfaces;
using SGH.Infrastructure.SolicitudEmpresa.Commands;
using SGH.Infrastructure.SolicitudEmpresa.Queries;
using SGH.Application.Configuracion;
using SGH.Application.Transversal;
using SGH.Infrastructure.Transversal;
using SGH.Infrastructure.Habitacion.Planillas;
using SGH.Infrastructure.Solicitud.Planillas;
using SGH.Domain.Navegacion.Interfaces;
using SGH.Infrastructure.Navegacion.Queries;
using SGH.Domain.Habitacion.Interfaces;
using SGH.Infrastructure.Habitacion.Commands;
using SGH.Infrastructure.Habitacion.Queries;
using SGH.Domain.Seguridad.Interfaces;
using SGH.Infrastructure.Seguridad.Queries;
using SGH.Infrastructure.Seguridad.Commands;
using SGH.Domain.Listas.Interfaces;
using SGH.Infrastructure.Listas.Commands;
using SGH.Infrastructure.Listas.Queries;
using SGH.Domain.Empresa.Interfaces;
using SGH.Domain.Organizacion.Interfaces;
using SGH.Infrastructure.Empresa.Commands;
using SGH.Infrastructure.Empresa.Queries;
using SGH.Domain.EstructuraFisica.Interfaces;
using SGH.Infrastructure.EstructuraFisica.Commands;
using SGH.Infrastructure.EstructuraFisica.Queries;
using SGH.Infrastructure.Organizacion.Commands;
using SGH.Infrastructure.Organizacion.Queries;
using SGH.Domain.MaestrosOperativos;
using SGH.Infrastructure.MaestrosOperativos;
using SGH.Domain.Catalogo;
using SGH.Infrastructure.Catalogo;
using SGH.Infrastructure.Inventario;

namespace SGH.Infrastructure.DependencyInjection;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfraestructura(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAplicacion();

        services.AddSingleton(new OpcionesSesion
        {
            MinutosPorDefecto = configuration.GetValue("Sesion:MinutosPorDefecto", 60),
            MinutosOperaciones = configuration.GetValue("Sesion:MinutosOperaciones", 480)
        });
        services.AddSingleton(new OpcionesContrasena
        {
            FactorTrabajoBcrypt = configuration.GetValue("Contrasena:FactorTrabajoBcrypt", 11)
        });

        var cadena = configuration.GetConnectionString("Hoteldb");
        AD_Global.UsarCadena(cadena);
        services.AddSingleton<IFabricaConexionSql>(_ => new FabricaConexionSql(cadena));
        services.AddScoped<IConsultaAutenticacion, ConsultaAutenticacion>();
        services.AddScoped<IComandoAutenticacion, ComandoAutenticacion>();
        services.AddSingleton<IVerificadorContrasena, VerificadorContrasena>();
        services.AddScoped<IConsultaReserva, ConsultaReserva>();
        services.AddScoped<IComandoReserva, ComandoReserva>();
        services.AddScoped<IConsultaSolicitudAlojamiento, ConsultaSolicitudAlojamiento>();
        services.AddScoped<IComandoSolicitudAlojamiento, ComandoSolicitudAlojamiento>();
        services.AddScoped<IConsultaSolicitudEmpresa, ConsultaSolicitudEmpresa>();
        services.AddScoped<IComandoSolicitudEmpresa, ComandoSolicitudEmpresa>();
        services.Configure<OpcionesCorreoSolicitudes>(configuration.GetSection(OpcionesCorreoSolicitudes.Seccion));
        services.AddScoped<IEnviadorCorreo, EnviadorCorreoSmtp>();
        services.AddScoped<IGeneradorCodigoQr, GeneradorCodigoQr>();
        services.AddScoped<IGeneradorPdf, GeneradorPdfDocumento>();
        services.AddScoped<IExportadorHojaCalculo, ExportadorHojaCalculo>();
        services.AddScoped<IPlanillaPasajeros, PlanillaPasajerosExcel>();
        services.AddScoped<IPlanillaCamas, PlanillaCamasExcel>();
        services.AddScoped<IPlanillaReservaExcel, PlanillaReservaExcel>();
        services.AddScoped<IConsultaCenso, ConsultaCenso>();
        services.AddScoped<IComandoCenso, ComandoCenso>();
        services.AddScoped<IInformesCenso, InformesCenso>();
        services.AddScoped<IInformesEstadoPago, InformesEstadoPago>();
        services.AddScoped<IConsultaMenuPerfil, ConsultaMenuPerfil>();
        services.AddScoped<IConsultaHabitacion, ConsultaHabitacion>();
        services.AddScoped<IComandoHabitacion, ComandoHabitacion>();
        services.AddScoped<IConsultaBano, ConsultaBano>();
        services.AddScoped<IComandoBano, ComandoBano>();
        services.AddScoped<IConsultaCama, ConsultaCama>();
        services.AddScoped<IComandoCama, ComandoCama>();
        services.AddScoped<IConsultaTipoCama, ConsultaTipoCama>();
        services.AddScoped<IComandoTipoCama, ComandoTipoCama>();
        services.AddScoped<IConsultaCampamentosAdmin, ConsultaCampamentosAdmin>();
        services.AddScoped<IConsultaUsuariosAdmin, ConsultaUsuariosAdmin>();
        services.AddScoped<IComandoUsuariosAdmin, ComandoUsuariosAdmin>();
        services.AddScoped<IConsultaPerfilesAdmin, ConsultaPerfilesAdmin>();
        services.AddScoped<IComandoPerfilesAdmin, ComandoPerfilesAdmin>();
        services.AddScoped<IConsultaPerfilesUsuarioAdmin, ConsultaPerfilesUsuarioAdmin>();
        services.AddScoped<IComandoPerfilesUsuarioAdmin, ComandoPerfilesUsuarioAdmin>();
        services.AddScoped<IConsultaMenusAdmin, ConsultaMenusAdmin>();
        services.AddScoped<IComandoMenusAdmin, ComandoMenusAdmin>();
        services.AddScoped<IConsultaPoliticasAdmin, ConsultaPoliticasAdmin>();
        services.AddScoped<IComandoPoliticasAdmin, ComandoPoliticasAdmin>();
        services.AddScoped<IConsultaListasMaestras, ConsultaListasMaestras>();
        services.AddScoped<IComandoListasMaestras, ComandoListasMaestras>();
        services.AddScoped<IConsultaUnidadesNegocio, ConsultaUnidadesNegocio>();
        services.AddScoped<IComandoUnidadesNegocio, ComandoUnidadesNegocio>();
        services.AddScoped<IConsultaEmpresasAdmin, ConsultaEmpresasAdmin>();
        services.AddScoped<IComandoEmpresasAdmin, ComandoEmpresasAdmin>();
        services.AddScoped<IConsultaDivisiones, ConsultaDivisiones>();
        services.AddScoped<IComandoDivisiones, ComandoDivisiones>();
        services.AddScoped<IConsultaCampamentosMantenimiento, ConsultaCampamentosMantenimiento>();
        services.AddScoped<IComandoCampamentosMantenimiento, ComandoCampamentosMantenimiento>();
        services.AddScoped<IConsultaPabellonesMantenimiento, ConsultaPabellonesMantenimiento>();
        services.AddScoped<IComandoPabellonesMantenimiento, ComandoPabellonesMantenimiento>();
        services.AddScoped<IConsultaModulosMantenimiento, ConsultaModulosMantenimiento>();
        services.AddScoped<IComandoModulosMantenimiento, ComandoModulosMantenimiento>();
        services.AddScoped<IConsultaTiposModuloMantenimiento, ConsultaTiposModuloMantenimiento>();
        services.AddScoped<IComandoTiposModuloMantenimiento, ComandoTiposModuloMantenimiento>();
        services.AddScoped<IConsultaStandardsHabitacionMantenimiento, ConsultaStandardsHabitacionMantenimiento>();
        services.AddScoped<IComandoStandardsHabitacionMantenimiento, ComandoStandardsHabitacionMantenimiento>();
        services.AddScoped<IConsultaDepartamentos, ConsultaDepartamentos>();
        services.AddScoped<IComandoDepartamentos, ComandoDepartamentos>();
        services.AddScoped<IConsultaAreasEmpresaAdmin, ConsultaAreasEmpresaAdmin>();
        services.AddScoped<IComandoAreasEmpresaAdmin, ComandoAreasEmpresaAdmin>();
        services.AddScoped<IConsultaMatrizEmpresasAdmin, ConsultaMatrizEmpresasAdmin>();
        services.AddScoped<IComandoMatrizEmpresasAdmin, ComandoMatrizEmpresasAdmin>();
        services.AddScoped<IAdministracionTurnos, AdministracionMaestrosOperativos>();
        services.AddScoped<IAdministracionPrecios, AdministracionMaestrosOperativos>();
        services.AddScoped<IAdministracionPlantillasUbicacion, AdministracionMaestrosOperativos>();
        services.AddScoped<IAdministracionActivos, AdministracionMaestrosOperativos>();
        services.AddScoped<IAdministracionCatalogos, AdministracionCatalogos>();
        services.AddInventarios();
        return services;
    }
}
