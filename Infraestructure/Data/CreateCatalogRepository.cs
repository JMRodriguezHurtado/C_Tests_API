using Dapper;
using GSUPAXRADARCatalogs.Application.Services;
using GSUPAXRADARCatalogs.Core.Entities;
using GSUPAXRADARCatalogs.Core.Interfaces;
using GSUPAXRADARCatalogs.Infraestructure.Services;
using Microsoft.IdentityModel.Tokens;
using System;
using System.ComponentModel.DataAnnotations;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Net.Sockets;
using System.Numerics;
using System.Security.Policy;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GSUPAXRADARCatalogs.Infraestructure.Data
{
    /// <summary>
    /// CreateCatalogRepository Class
    /// </summary>
    public class CreateCatalogRepository : ICreateCatalogRepository
    {
        #region Conexion
        private readonly IDbConnectionFactory _connectionFactory;
        private readonly ValidateCatalogService _validateCatalogService;
        private readonly ILogger<CreateCatalogRepository> _logger;

        /// <summary>
        /// CreateCatalogRepository Constructor
        /// </summary>
        /// <param name="connectionFactory"></param>
        /// <param name="validateCatalogService"></param>
        /// <param name="logger"></param>
        public CreateCatalogRepository(IDbConnectionFactory connectionFactory, ValidateCatalogService validateCatalogService, ILogger<CreateCatalogRepository> logger)
        {
            _connectionFactory = connectionFactory;
            _validateCatalogService = validateCatalogService;
            _logger = logger;
        }

        private IDbConnection Connection => _connectionFactory.CreateConnection();
        #endregion

        /// <summary>
        /// Método que inserta los datos de negocio a la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="costCenterId"></param>
        /// <param name="businessName"></param>
        /// <param name="businessDescription"></param>
        /// <param name="user"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> CreateBusiness(int costCenterId, string businessName, string businessDescription, string user, bool active)
        {
            _logger.LogInformation("Validation of business data in database.");
            var validateCreateBusiness = await _validateCatalogService.ValidateCreateBusiness(costCenterId, user);

            if (string.IsNullOrEmpty(validateCreateBusiness))
            {
                var query = "CATALOGOS.ACTABC_CAT_NEGOCIOS";

                var parameters = new DynamicParameters();
                parameters.Add("@op", 1, dbType: DbType.Int32);
                parameters.Add("@idNegocio", 0, dbType: DbType.Int32);
                parameters.Add("@idCentroCosto", costCenterId, dbType: DbType.Int32);
                parameters.Add("@negocio", businessName, dbType: DbType.String);
                parameters.Add("@descripcion", businessDescription, dbType: DbType.String);
                parameters.Add("@usuario", user, dbType: DbType.String);
                parameters.Add("@activo", active, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Save business information in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                return string.Empty;
            }
            else
            {
                _logger.LogInformation("Business data validation failed in database.");
                return validateCreateBusiness;
            }
        }

        /// <summary>
        /// Método que inserta los datos de grupo empresarial a la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="businessGroupNumber"></param>
        /// <param name="businessGroupDescription"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> CreateBusinessGroup(int businessGroupNumber, string businessGroupDescription, bool active)
        {
            var query = "CATALOGOS.ACTABC_GRUPO_EMPRESARIAL";

            var parameters = new DynamicParameters();
            parameters.Add("@op", 1, dbType: DbType.Int32);
            parameters.Add("@idGrupoEmpresarial", 0, dbType: DbType.Int32);
            parameters.Add("@grupoEmpresarial", businessGroupNumber, dbType: DbType.Int32);
            parameters.Add("@descripcion", businessGroupDescription, dbType: DbType.String);
            parameters.Add("@activo", active, dbType: DbType.Boolean);
            parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

            _logger.LogInformation("Save business group information in database.");
            await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

            return string.Empty;
        }

        /// <summary>
        /// Método que inserta los datos de tipo de negocio a la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="businessTypeName"></param>
        /// <param name="registerUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> CreateBusinessType(string businessTypeName, string registerUser, bool active)
        {
            _logger.LogInformation("Validation of business type data in database.");
            var validateCreateBusinessType = await _validateCatalogService.ValidateCreateBusinessType(registerUser);

            if (string.IsNullOrEmpty(validateCreateBusinessType))
            {
                var query = "CATALOGOS.ACTABC_CAT_TIPO_NEGOCIO";

                var parameters = new DynamicParameters();
                parameters.Add("@op", 1, dbType: DbType.Int32);
                parameters.Add("@idTipoNegocio", 0, dbType: DbType.Int32);
                parameters.Add("@TipoNegocio", businessTypeName, dbType: DbType.String);
                parameters.Add("@usuario", registerUser, dbType: DbType.String);
                parameters.Add("@activo", active, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Save business type in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                return string.Empty;
            }
            else
            {
                _logger.LogInformation("Business type data validation failed in database.");
                return validateCreateBusinessType;
            }
        }

        /// <summary>
        /// Método que inserta los datos de tipo de cliente a la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="clientTypeName"></param>
        /// <param name="registerUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> CreateClientType(string clientTypeName, string registerUser, bool active)
        {
            _logger.LogInformation("Validation of client type data in database.");
            var validateCreateClientType = await _validateCatalogService.ValidateCreateClientType(registerUser);

            if (string.IsNullOrEmpty(validateCreateClientType))
            {
                var query = "CATALOGOS.ACTABC_TIPO_CLIENTE";

                var parameters = new DynamicParameters();
                parameters.Add("@op", 1, dbType: DbType.Int32);
                parameters.Add("@idTipoCliente", 0, dbType: DbType.Int32);
                parameters.Add("@tipoCliente", clientTypeName, dbType: DbType.String);
                parameters.Add("@usuario", registerUser, dbType: DbType.String);
                parameters.Add("@activo", active, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Save client type in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                return string.Empty;
            }
            else
            {
                _logger.LogInformation("Client type data validation failed in database.");
                return validateCreateClientType;
            }
        }

        /// <summary>
        /// Método que inserta los datos de centro de costos a la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="parentCostCenterId"></param>
        /// <param name="costCenterNumber"></param>
        /// <param name="registerUser"></param>
        /// <param name="active"></param>
        /// <param name="openingDate"></param>
        /// <param name="closingDate"></param>
        /// <param name="costCenterDescription"></param>
        /// <param name="businessGroupId"></param>
        /// <returns></returns>
        public async Task<string> CreateCostCenter(int parentCostCenterId, string costCenterNumber, string registerUser, bool active, DateTime openingDate, DateTime closingDate, string costCenterDescription, int businessGroupId)
        {
            _logger.LogInformation("Validation of cost center in database.");
            var validateCreateCostCenter = await _validateCatalogService.ValidateCreateCostCenter(parentCostCenterId, registerUser);

            if (string.IsNullOrEmpty(validateCreateCostCenter))
            {
                var query = "CATALOGOS.ACTABC_CAT_CENTRO_COSTOS";

                var parameters = new DynamicParameters();
                parameters.Add("@OP", 1, dbType: DbType.Int32);
                parameters.Add("@IDCENTROCOSTOS", 0, dbType: DbType.Int32);
                parameters.Add("@IDCENTROCOSTOSPADRE", parentCostCenterId, dbType: DbType.Int32);
                parameters.Add("@CENTROCOSTO", costCenterNumber, dbType: DbType.String);
                parameters.Add("@USUARIO", registerUser, dbType: DbType.String);
                parameters.Add("@ACTIVO", active, dbType: DbType.Boolean);
                parameters.Add("@FECHAAPERTURA", openingDate, dbType: DbType.DateTime);
                parameters.Add("@FECHACIERRE", closingDate, dbType: DbType.DateTime);
                parameters.Add("@DESCRIPCION", costCenterDescription, dbType: DbType.String);
                parameters.Add("@ID_GRPEMPRESARIAL", businessGroupId, dbType: DbType.Int32);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Save cost center in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                return string.Empty;
            }
            else
            {
                _logger.LogInformation("Cost center data validation failed in database.");
                return validateCreateCostCenter;
            }
        }

        /// <summary>
        /// Método que inserta los datos de contacto de cliente a la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="customerId"></param>
        /// <param name="customerContactName"></param>
        /// <param name="phone"></param>
        /// <param name="email"></param>
        /// <param name="registerUser"></param>
        /// <param name="active"></param>
        /// <param name="clientTypeId"></param>
        /// <returns></returns>
        public async Task<string> CreateCustomerContact(int customerId, string customerContactName, string phone, string email, string registerUser, bool active, int clientTypeId)
        {
            _logger.LogInformation("Validation of customer contact in database.");
            var validateCreateCustomerContact = await _validateCatalogService.ValidateCreateCustomerContact(clientTypeId, registerUser);

            if (string.IsNullOrEmpty(validateCreateCustomerContact))
            {
                var query = "CATALOGOS.ACTABC_CAT_CONTACTO_CLIENTE";

                var parameters = new DynamicParameters();
                parameters.Add("@op", 1, dbType: DbType.Int32);
                parameters.Add("@idContactoCliente", 0, dbType: DbType.Int32);
                parameters.Add("@idClienteProveedor", customerId, dbType: DbType.Int32);
                parameters.Add("@contactoCliente", customerContactName, dbType: DbType.String);
                parameters.Add("@telefono", phone, dbType: DbType.String);
                parameters.Add("@email", email, dbType: DbType.String);
                parameters.Add("@usuario", registerUser, dbType: DbType.String);
                parameters.Add("@activo", active, dbType: DbType.Boolean);
                parameters.Add("@idTipoCliente", clientTypeId, dbType: DbType.Int32);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Save customer contact in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                return string.Empty;
            }
            else
            {
                _logger.LogInformation("Customer contact data validation failed in database.");
                return validateCreateCustomerContact;
            }
        }

        /// <summary>
        /// Método que inserta los datos de rubro a la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="headingName"></param>
        /// <param name="headingOtherSystemId"></param>
        /// <param name="forResearch"></param>
        /// <param name="registerUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> CreateHeading(string headingName, string headingOtherSystemId, bool forResearch, string registerUser, bool active)
        {
            _logger.LogInformation("Validation of heading in database.");
            var validateCreateHeading = await _validateCatalogService.ValidateCreateHeading(registerUser);

            if (string.IsNullOrEmpty(validateCreateHeading))
            {
                var query = "CATALOGOS.ACTABC_CAT_RUBRO_V2";

                var parameters = new DynamicParameters();
                parameters.Add("@op", 1, dbType: DbType.Int32);
                parameters.Add("@idRubro", 0, dbType: DbType.Int32);
                parameters.Add("@rubro", headingName, dbType: DbType.String);
                parameters.Add("@idRubroOtrosSistemas", headingOtherSystemId, dbType: DbType.String);
                parameters.Add("@ParaResearch", forResearch, dbType: DbType.Boolean);
                parameters.Add("@usuario", registerUser, dbType: DbType.String);
                parameters.Add("@activo", active, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Save heading in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                return string.Empty;
            }
            else
            {
                _logger.LogInformation("Heading data validation failed in database.");
                return validateCreateHeading;
            }
        }

        /// <summary>
        /// Método que inserta los datos de metodologias a la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="methodologyName"></param>
        /// <param name="registerUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> CreateMethodology(string methodologyName, string registerUser, bool active)
        {
            _logger.LogInformation("Validation of methodology in database.");
            var validateCreateMethodology = await _validateCatalogService.ValidateCreateMethodology(registerUser);

            if (string.IsNullOrEmpty(validateCreateMethodology))
            {
                var query = "CATALOGOS.ACTABC_METODOLOGIAS";

                var parameters = new DynamicParameters();
                parameters.Add("@op", 1, dbType: DbType.Int32);
                parameters.Add("@idMetodologia", 0, dbType: DbType.Int32);
                parameters.Add("@metodologia", methodologyName, dbType: DbType.String);
                parameters.Add("@usuario", registerUser, dbType: DbType.String);
                parameters.Add("@activo", active, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Save methodology in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                return string.Empty;
            }
            else
            {
                _logger.LogInformation("Methodology data validation failed in database.");
                return validateCreateMethodology;
            }
        }

        /// <summary>
        /// Método que inserta los datos de gasto contribución utilidad a la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="businessId"></param>
        /// <param name="zoneId"></param>
        /// <param name="businessTypeId"></param>
        /// <param name="studyTypeId"></param>
        /// <param name="grossContribution"></param>
        /// <param name="spent"></param>
        /// <param name="contribution"></param>
        /// <param name="internalClient"></param>
        /// <param name="externalClientFirstInvoice"></param>
        /// <param name="externalClientSubsequentInvoice"></param>
        /// <param name="utility"></param>
        /// <param name="agencyFee"></param>
        /// <param name="shared"></param>
        /// <param name="registerUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> CreatePercentage(int businessId, int zoneId, int businessTypeId, int studyTypeId, decimal grossContribution, decimal spent, decimal contribution, decimal internalClient,
            decimal externalClientFirstInvoice, decimal externalClientSubsequentInvoice, decimal utility, decimal agencyFee, bool shared, string registerUser, bool active)
        {
            _logger.LogInformation("Validation of percentage in database.");
            var validateCreatePercentage = await _validateCatalogService.ValidateCreatePercentage(businessId, zoneId, businessTypeId, studyTypeId, registerUser);

            if (string.IsNullOrEmpty(validateCreatePercentage))
            {
                var query = "CATALOGOS.ACTABC_CAT_PORCENTAJES_V2";

                var parameters = new DynamicParameters();
                parameters.Add("@op", 1, dbType: DbType.Int32);
                parameters.Add("@idPorcentaje", 0, dbType: DbType.Int32);
                parameters.Add("@idNegocio", businessId, dbType: DbType.Int32);
                parameters.Add("@idZona", zoneId, dbType: DbType.Int32);
                parameters.Add("@idTipoNegocio", businessTypeId, dbType: DbType.Int32);
                parameters.Add("@idTipoEstudio", studyTypeId, dbType: DbType.Int32);
                parameters.Add("@contribucionBruta", grossContribution, dbType: DbType.Decimal);
                parameters.Add("@gasto", spent, dbType: DbType.Decimal);
                parameters.Add("@contribucion", contribution, dbType: DbType.Decimal);
                parameters.Add("@clienteInterno", internalClient, dbType: DbType.Decimal);
                parameters.Add("@clienteExternoPrimeraVez", externalClientFirstInvoice, dbType: DbType.Decimal);
                parameters.Add("@clienteExternoSubsecuente", externalClientSubsequentInvoice, dbType: DbType.Decimal);
                parameters.Add("@utilidad", utility, dbType: DbType.Decimal);
                parameters.Add("@feeAgencia", agencyFee, dbType: DbType.Decimal);
                parameters.Add("@compartido", shared, dbType: DbType.Boolean);
                parameters.Add("@usuario", registerUser, dbType: DbType.String);
                parameters.Add("@activo", active, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Save percentage in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                return string.Empty;
            }
            else
            {
                _logger.LogInformation("Percentage data validation failed in database.");
                return validateCreatePercentage;
            }
        }

        /// <summary>
        /// Método que inserta los datos de proceso a la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="processName"></param>
        /// <param name="registerUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> CreateProcess(string processName, string registerUser, bool active)
        {
            _logger.LogInformation("Validation of process in database.");
            var validateCreateProcess = await _validateCatalogService.ValidateCreateProcess(registerUser);

            if (string.IsNullOrEmpty(validateCreateProcess))
            {
                var query = "CATALOGOS.ACTABC_PROCESOS";

                var parameters = new DynamicParameters();
                parameters.Add("@op", 1, dbType: DbType.Int32);
                parameters.Add("@idProceso", 0, dbType: DbType.Int32);
                parameters.Add("@proceso", processName, dbType: DbType.String);
                parameters.Add("@usuario", registerUser, dbType: DbType.String);
                parameters.Add("@activo", active, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Save process in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                return string.Empty;
            }
            else
            {
                _logger.LogInformation("Process data validation failed in database.");
                return validateCreateProcess;
            }
        }

        /// <summary>
        /// Método que inserta los datos de responsable de proyecto a la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="employeeKey"></param>
        /// <param name="projectManagerName"></param>
        /// <param name="businessId"></param>
        /// <param name="registerUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> CreateProjectManager(string employeeKey, string projectManagerName, int businessId, string registerUser, bool active)
        {
            _logger.LogInformation("Validation of project manager in database.");
            var validateCreateProjectManager = await _validateCatalogService.ValidateCreateProjectManager(businessId, registerUser);

            if (string.IsNullOrEmpty(validateCreateProjectManager))
            {
                var query = "CATALOGOS.ACTABC_RESPONSABLES_PROYECTOS";

                var parameters = new DynamicParameters();
                parameters.Add("@op", 1, dbType: DbType.Int32);
                parameters.Add("@idResponsable", 0, dbType: DbType.Int32);
                parameters.Add("@claveEmpleado", employeeKey, dbType: DbType.String);
                parameters.Add("@nombre", projectManagerName, dbType: DbType.String);
                parameters.Add("@idNegocio", businessId, dbType: DbType.Int32);
                parameters.Add("@usuario", registerUser, dbType: DbType.String);
                parameters.Add("@activo", active, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Save project manager in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                return string.Empty;
            }
            else
            {
                _logger.LogInformation("Project manager data validation failed in database.");
                return validateCreateProjectManager;
            }
        }

        /// <summary>
        /// Método que inserta los datos de sociedad a la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="societyName"></param>
        /// <param name="rfc"></param>
        /// <param name="street"></param>
        /// <param name="innerNumber"></param>        
        /// <param name="outsideNumber"></param>
        /// <param name="suburb"></param>
        /// <param name="city"></param>
        /// <param name="municipality"></param>
        /// <param name="countryId"></param>        
        /// <param name="stateId"></param>
        /// <param name="sapNumber"></param>
        /// <param name="sppiNumber"></param>
        /// <param name="active"></param>
        /// <param name="registerUser"></param>        
        /// <returns></returns>
        public async Task<string> CreateSociety(string societyName, string rfc, string street, string innerNumber, string outsideNumber, string suburb, string city, string municipality, int countryId,
            int stateId, string sapNumber, string sppiNumber, bool active, string registerUser)
        {
            _logger.LogInformation("Validation of society in database.");
            var validateSociety = await _validateCatalogService.ValidateCreateSociety(registerUser);

            if (string.IsNullOrEmpty(validateSociety))
            {
                var query = "CATALOGOS.ACTABC_CAT_SOCIEDAD";

                var parameters = new DynamicParameters();
                parameters.Add("@op", 1, dbType: DbType.Int32);
                parameters.Add("@idSociedad", 0, dbType: DbType.Int32);
                parameters.Add("@sociedad", societyName, dbType: DbType.String);
                parameters.Add("@rfc", rfc, dbType: DbType.String);
                parameters.Add("@calle", street, dbType: DbType.String);
                parameters.Add("@numeroInterior", innerNumber, dbType: DbType.String);
                parameters.Add("@numeroExterior", outsideNumber, dbType: DbType.String);
                parameters.Add("@colonia", suburb, dbType: DbType.String);
                parameters.Add("@ciudad", city, dbType: DbType.String);
                parameters.Add("@municipio", municipality, dbType: DbType.String);
                parameters.Add("@pais", countryId, dbType: DbType.Int32);
                parameters.Add("@estado", stateId, dbType: DbType.Int32);
                parameters.Add("@noSap", sapNumber, dbType: DbType.String);
                parameters.Add("@noSppi", sppiNumber, dbType: DbType.String);
                parameters.Add("@activo", active, dbType: DbType.Boolean);
                parameters.Add("@usuario", registerUser, dbType: DbType.String);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Save society in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                return string.Empty;
            }
            else
            {
                _logger.LogInformation("Society data validation failed in database.");
                return validateSociety;
            }
        }

        /// <summary>
        /// Método que inserta los datos de estatus a la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="processId"></param>
        /// <param name="statusName"></param>
        /// <param name="registerUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> CreateStatus(int processId, string statusName, string registerUser, bool active)
        {
            _logger.LogInformation("Validation of status in database.");
            var validateStatus = await _validateCatalogService.ValidateCreateStatus(processId, registerUser);

            if (string.IsNullOrEmpty(validateStatus))
            {
                var query = "CATALOGOS.ACTABC_CAT_ESTATUS";

                var parameters = new DynamicParameters();
                parameters.Add("@op", 1, dbType: DbType.Int32);
                parameters.Add("@idEstatus", 0, dbType: DbType.Int32);
                parameters.Add("@idProceso", processId, dbType: DbType.Int32);
                parameters.Add("@estatus", statusName, dbType: DbType.String);
                parameters.Add("@usuario", registerUser, dbType: DbType.String);
                parameters.Add("@activo", active, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Save status in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                return string.Empty;
            }
            else
            {
                _logger.LogInformation("Status data validation failed in database.");
                return validateStatus;
            }
        }

        /// <summary>
        /// Método que inserta los datos de tipo de estudio a la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="studyTypeName"></param>
        /// <param name="registerUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> CreateStudyType(string studyTypeName, string registerUser, bool active)
        {
            _logger.LogInformation("Validation of study type in database.");
            var validateCreateStudyType = await _validateCatalogService.ValidateCreateStudyType(registerUser);

            if (string.IsNullOrEmpty(validateCreateStudyType))
            {
                var query = "CATALOGOS.ACTABC_TIPO_ESTUDIO";

                var parameters = new DynamicParameters();
                parameters.Add("@op", 1, dbType: DbType.Int32);
                parameters.Add("@idTipoEstudio", 0, dbType: DbType.Int32);
                parameters.Add("@tipoEstudio", studyTypeName, dbType: DbType.String);
                parameters.Add("@usuario", registerUser, dbType: DbType.String);
                parameters.Add("@activo", active, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Save study type in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                return string.Empty;
            }
            else
            {
                _logger.LogInformation("Study type data validation failed in database.");
                return validateCreateStudyType;
            }
        }

        /// <summary>
        /// Método que inserta los datos de usuario a la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="userName"></param>
        /// <param name="email"></param>
        /// <param name="phone"></param>
        /// <param name="businessAreaId"></param>
        /// <param name="roleId"></param>
        /// <param name="registerUser"></param>
        /// <param name="userTypeId"></param>
        /// <returns></returns>
        public async Task<string> CreateUser(string userId, string userName, string email, string phone, int businessAreaId, int roleId, string registerUser, int userTypeId)
        {
            _logger.LogInformation("Validation of user in database.");
            var validateCreateUser = await _validateCatalogService.ValidateCreateUser(userTypeId, registerUser);

            if (string.IsNullOrEmpty(validateCreateUser))
            {
                var query = "CATALOGOS.ADMABC_USUARIOS";

                var parameters = new DynamicParameters();
                parameters.Add("@op", 1, dbType: DbType.Int32);
                parameters.Add("@noEmpleado", userId, dbType: DbType.String);
                parameters.Add("@nombre", userName, dbType: DbType.String);
                parameters.Add("@correo", email, dbType: DbType.String);
                parameters.Add("@telefono", phone, dbType: DbType.String);
                parameters.Add("@idArea_Negocio", businessAreaId, dbType: DbType.Int32);
                parameters.Add("@idRol", roleId, dbType: DbType.Int32);
                parameters.Add("@usuario", registerUser, dbType: DbType.String);
                parameters.Add("@idTipoUsuario", userTypeId, dbType: DbType.Int32);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Save user in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                return string.Empty;
            }
            else
            {
                _logger.LogInformation("User data validation failed in database.");
                return validateCreateUser;
            }
        }

        /// <summary>
        /// Método que inserta los datos de tipo de usuario a la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="userTypeName"></param>
        /// <param name="registerUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> CreateUserType(string userTypeName, string registerUser, bool active)
        {
            _logger.LogInformation("Validation of user type in database.");
            var validateCreateUserType = await _validateCatalogService.ValidateCreateUserType(registerUser);

            if (string.IsNullOrEmpty(validateCreateUserType))
            {
                var query = "CATALOGOS.ACTABC_CAT_USUARIO_TIPO";

                var parameters = new DynamicParameters();
                parameters.Add("@op", 1, dbType: DbType.Int32);
                parameters.Add("@idUsuarioTipo", 0, dbType: DbType.Int32);
                parameters.Add("@usuarioTipo", userTypeName, dbType: DbType.String);
                parameters.Add("@usuario", registerUser, dbType: DbType.String);
                parameters.Add("@activo", active, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Save user type in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                return string.Empty;
            }
            else
            {
                _logger.LogInformation("User type data validation failed in database.");
                return validateCreateUserType;
            }
        }

        /// <summary>
        /// Método que inserta los datos de zona a la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="zoneName"></param>
        /// <param name="registerUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> CreateZone(string zoneName, string registerUser, bool active)
        {
            _logger.LogInformation("Validation of zone in database.");
            var validateCreateZone = await _validateCatalogService.ValidateCreateZone(registerUser);

            if (string.IsNullOrEmpty(validateCreateZone))
            {
                var query = "CATALOGOS.ACTABC_CAT_ZONAS";

                var parameters = new DynamicParameters();
                parameters.Add("@op", 1, dbType: DbType.Int32);
                parameters.Add("@idZona", 0, dbType: DbType.Int32);
                parameters.Add("@zona", zoneName, dbType: DbType.String);
                parameters.Add("@usuario", registerUser, dbType: DbType.String);
                parameters.Add("@activo", active, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Save zone in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                return string.Empty;
            }
            else
            {
                _logger.LogInformation("Zone data validation failed in database.");
                return validateCreateZone;
            }
        }

        /// <summary>
        /// Método que inserta los datos de integrador junta de consejo a la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="businessId"></param>
        /// <param name="integratorBoardMeetingName"></param>
        /// <param name="integratorBoardMeetingDescription"></param>
        /// <param name="user"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> CreateIntegratorBoardMeeting(int businessId, string integratorBoardMeetingName, string integratorBoardMeetingDescription, string user, bool active)
        {
            _logger.LogInformation("Validation of integrator board meeting data in database.");
            var validateCreateIntegratorBoardMeeting = await _validateCatalogService.ValidateCreateIntegratorBoardMeeting(user);

            if (string.IsNullOrEmpty(validateCreateIntegratorBoardMeeting))
            {
                var query = "CATALOGOS.ACTABC_CAT_INTEGRADOR_JUNTA_CONSEJO";

                var parameters = new DynamicParameters();
                parameters.Add("@op", 1, dbType: DbType.Int32);
                parameters.Add("@businessId", businessId, dbType: DbType.Int32);
                parameters.Add("@integratorBoardMeetingId", 0, dbType: DbType.Int32);
                parameters.Add("@integratorBoardMeeting", integratorBoardMeetingName, dbType: DbType.String);
                parameters.Add("@decription", integratorBoardMeetingDescription, dbType: DbType.String);
                parameters.Add("@user", user, dbType: DbType.String);
                parameters.Add("@active", active, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);
                parameters.Add("@respMessage", string.Empty, dbType: DbType.String, direction: ParameterDirection.Output);

                _logger.LogInformation("Save integrator board meeting information in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                string respMessage = parameters.Get<string>("@respMessage");

                return respMessage;
            }
            else
            {
                _logger.LogInformation("Integrator board meeting data validation failed in database.");
                return validateCreateIntegratorBoardMeeting;
            }
        }

    }
}
