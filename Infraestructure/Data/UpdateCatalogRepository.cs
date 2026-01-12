using Dapper;
using GSUPAXRADARCatalogs.Core.Interfaces;
using GSUPAXRADARCatalogs.Infraestructure.Services;
using System.Data;

namespace GSUPAXRADARCatalogs.Infraestructure.Data
{
    /// <summary>
    /// UpdateCatalogRepository Class
    /// </summary>
    public class UpdateCatalogRepository : IUpdateCatalogRepository
    {
        #region Conexion
        private readonly IDbConnectionFactory _connectionFactory;
        private readonly ValidateCatalogService _validateCatalogService;
        private readonly ILogger<UpdateCatalogRepository> _logger;

        /// <summary>
        /// UpdateCatalogRepository Constructor
        /// </summary>
        /// <param name="connectionFactory"></param>
        /// <param name="validateCatalogService"></param>
        /// <param name="logger"></param>
        public UpdateCatalogRepository(IDbConnectionFactory connectionFactory, ValidateCatalogService validateCatalogService, ILogger<UpdateCatalogRepository> logger)
        {
            _connectionFactory = connectionFactory;
            _validateCatalogService = validateCatalogService;
            _logger = logger;
        }

        private IDbConnection Connection => _connectionFactory.CreateConnection();
        #endregion

        /// <summary>
        /// Método que actualiza los datos de negocio a la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="businessId"></param>
        /// <param name="costCenterId"></param>
        /// <param name="businessName"></param>
        /// <param name="businessDescription"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task<string> UpdateBusiness(int businessId, int costCenterId, string businessName, string businessDescription, string user)
        {
            _logger.LogInformation("Validation of business data in database.");
            var validateUpdateBusiness = await _validateCatalogService.ValidateUpdateBusiness(costCenterId, user, businessId);

            if (string.IsNullOrEmpty(validateUpdateBusiness))
            {
                var query = "CATALOGOS.ACTABC_CAT_NEGOCIOS";
                var parameters = new DynamicParameters();
                parameters.Add("@op", 2, dbType: DbType.Int32);
                parameters.Add("@idNegocio", businessId, dbType: DbType.Int32);
                parameters.Add("@idCentroCosto", costCenterId, dbType: DbType.Int32);
                parameters.Add("@negocio", businessName, dbType: DbType.String);
                parameters.Add("@descripcion", businessDescription, dbType: DbType.String);
                parameters.Add("@usuario", user, dbType: DbType.String);
                parameters.Add("@activo", 0, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Update business information in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                return string.Empty;
            }
            else
            {
                _logger.LogInformation("Business data validation failed in database.");
                return validateUpdateBusiness;
            }
        }

        /// <summary>
        /// Método que actualiza los datos de grupo empresarial a la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="businessGroupId"></param>
        /// <param name="businessGroupNumber"></param>
        /// <param name="businessGroupDescription"></param>
        /// <returns></returns>
        public async Task<string> UpdateBusinessGroup(int businessGroupId, int businessGroupNumber, string businessGroupDescription)
        {
            _logger.LogInformation("Validation of business group data in database.");
            var validateBusinessGroup = await _validateCatalogService.ValidateBusinessGroup(businessGroupId);

            if (string.IsNullOrEmpty(validateBusinessGroup))
            {
                var query = "CATALOGOS.ACTABC_GRUPO_EMPRESARIAL";
                var parameters = new DynamicParameters();
                parameters.Add("@op", 2, dbType: DbType.Int32);
                parameters.Add("@idGrupoEmpresarial", businessGroupId, dbType: DbType.Int32);
                parameters.Add("@grupoEmpresarial", businessGroupNumber, dbType: DbType.String);
                parameters.Add("@descripcion", businessGroupDescription, dbType: DbType.String);
                parameters.Add("@activo", 0, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Update business group information in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                return string.Empty;
            }
            else
            {
                _logger.LogInformation("Business group data validation failed in database.");
                return validateBusinessGroup;
            }
        }

        /// <summary>
        /// Método que actualiza los datos de tipo de negocio a la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="businessTypeId"></param>
        /// <param name="businessTypeName"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> UpdateBusinessType(int businessTypeId, string businessTypeName, string updateUser)
        {
            _logger.LogInformation("Validation of business type data in database.");
            var validateBusinessType = await _validateCatalogService.ValidateBusinessType(businessTypeId, updateUser);

            if (string.IsNullOrEmpty(validateBusinessType))
            {
                var query = "CATALOGOS.ACTABC_CAT_TIPO_NEGOCIO";
                var parameters = new DynamicParameters();
                parameters.Add("@op", 2, dbType: DbType.Int32);
                parameters.Add("@idTipoNegocio", businessTypeId, dbType: DbType.Int32);
                parameters.Add("@TipoNegocio", businessTypeName, dbType: DbType.String);
                parameters.Add("@usuario", updateUser, dbType: DbType.String);
                parameters.Add("@activo", 0, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Update business type in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                return string.Empty;
            }
            else
            {
                _logger.LogInformation("Business type data validation failed in database.");
                return validateBusinessType;
            }
        }

        /// <summary>
        /// Método que actualiza los datos de tipo de cliente a la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="clientTypeId"></param>
        /// <param name="clientTypeName"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> UpdateClientType(int clientTypeId, string clientTypeName, string updateUser)
        {
            _logger.LogInformation("Validation of client type data in database.");
            var validateClientType = await _validateCatalogService.ValidateClientType(clientTypeId, updateUser);

            if (string.IsNullOrEmpty(validateClientType))
            {
                var query = "CATALOGOS.ACTABC_TIPO_CLIENTE";
                var parameters = new DynamicParameters();
                parameters.Add("@op", 2, dbType: DbType.Int32);
                parameters.Add("@idTipoCliente", clientTypeId, dbType: DbType.Int32);
                parameters.Add("@tipoCliente", clientTypeName, dbType: DbType.String);
                parameters.Add("@usuario", updateUser, dbType: DbType.String);
                parameters.Add("@activo", 0, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Update client type in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                return string.Empty;
            }
            else
            {
                _logger.LogInformation("Client type data validation failed in database.");
                return validateClientType;
            }
        }

        /// <summary>
        /// Método que actualiza los datos de centro de costos a la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="costCenterId"></param>
        /// <param name="parentCostCenterId"></param>
        /// <param name="costCenterNumber"></param>
        /// <param name="updateUser"></param>
        /// <param name="openingDate"></param>
        /// <param name="closingDate"></param>
        /// <param name="costCenterDescription"></param>
        /// <param name="businessGroupId"></param>
        /// <returns></returns>
        public async Task<string> UpdateCostCenter(int costCenterId, int parentCostCenterId, string costCenterNumber, string updateUser, DateTime openingDate, DateTime closingDate, string costCenterDescription, int businessGroupId)
        {
            _logger.LogInformation("Validation of cost center in database.");
            var validateUpdateCostCenter = await _validateCatalogService.ValidateUpdateCostCenter(costCenterId, parentCostCenterId, businessGroupId, updateUser);

            if (string.IsNullOrEmpty(validateUpdateCostCenter))
            {
                var query = "CATALOGOS.ACTABC_CAT_CENTRO_COSTOS";
                var parameters = new DynamicParameters();
                parameters.Add("@OP", 2, dbType: DbType.Int32);
                parameters.Add("@IDCENTROCOSTOS", costCenterId, dbType: DbType.Int32);
                parameters.Add("@IDCENTROCOSTOSPADRE", parentCostCenterId, dbType: DbType.Int32);
                parameters.Add("@CENTROCOSTO", costCenterNumber, dbType: DbType.String);
                parameters.Add("@USUARIO", updateUser, dbType: DbType.String);
                parameters.Add("@ACTIVO", 0, dbType: DbType.Boolean);
                parameters.Add("@FECHAAPERTURA", openingDate, dbType: DbType.DateTime);
                parameters.Add("@FECHACIERRE", closingDate, dbType: DbType.DateTime);
                parameters.Add("@DESCRIPCION", costCenterDescription, dbType: DbType.String);
                parameters.Add("@ID_GRPEMPRESARIAL", businessGroupId, dbType: DbType.Int32);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Update cost center in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                return string.Empty;
            }
            else
            {
                _logger.LogInformation("Cost center data validation failed in database.");
                return validateUpdateCostCenter;
            }
        }

        /// <summary>
        /// Método que actualiza los datos de contacto de cliente a la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="customerId"></param>
        /// <param name="customerContactId"></param>
        /// <param name="customerContactName"></param>
        /// <param name="phone"></param>
        /// <param name="email"></param>
        /// <param name="updateUser"></param>
        /// <param name="clientTypeId"></param>
        /// <returns></returns>
        public async Task<string> UpdateCustomerContact(int customerContactId, int customerId, string customerContactName, string phone, string email, string updateUser, int clientTypeId)
        {
            _logger.LogInformation("Validation of customer contact in database.");
            var validateUpdateCustomerContact = await _validateCatalogService.ValidateCustomerContact(updateUser);

            if (string.IsNullOrEmpty(validateUpdateCustomerContact))
            {
                var query = "CATALOGOS.ACTABC_CAT_CONTACTO_CLIENTE";
                var parameters = new DynamicParameters();
                parameters.Add("@op", 2, dbType: DbType.Int32);
                parameters.Add("@idContactoCliente", customerContactId, dbType: DbType.Int32);
                parameters.Add("@idClienteProveedor", customerId, dbType: DbType.Int32);
                parameters.Add("@contactoCliente", customerContactName, dbType: DbType.String);
                parameters.Add("@telefono", phone, dbType: DbType.String);
                parameters.Add("@email", email, dbType: DbType.String);
                parameters.Add("@usuario", updateUser, dbType: DbType.String);
                parameters.Add("@activo", 0, dbType: DbType.Boolean);
                parameters.Add("@idTipoCliente", clientTypeId, dbType: DbType.Int32);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Update customer contact in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                return string.Empty;
            }
            else
            {
                _logger.LogInformation("Customer contact data validation failed in database.");
                return validateUpdateCustomerContact;
            }
        }

        /// <summary>
        /// Método que actualiza los datos de rubro a la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="headingId"></param>
        /// <param name="headingName"></param>
        /// <param name="headingOtherSystemId"></param>
        /// <param name="forResearch"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> UpdateHeading(int headingId, string headingName, string headingOtherSystemId, bool forResearch, string updateUser)
        {
            _logger.LogInformation("Validation of heading in database.");
            var validateHeading = await _validateCatalogService.ValidateHeading(headingId, updateUser);

            if (string.IsNullOrEmpty(validateHeading))
            {
                var query = "CATALOGOS.ACTABC_CAT_RUBRO_V2";
                var parameters = new DynamicParameters();
                parameters.Add("@op", 2, dbType: DbType.Int32);
                parameters.Add("@idRubro", headingId, dbType: DbType.Int32);
                parameters.Add("@rubro", headingName, dbType: DbType.String);
                parameters.Add("@idRubroOtrosSistemas", headingOtherSystemId, dbType: DbType.String);
                parameters.Add("@ParaResearch", forResearch, dbType: DbType.Boolean);
                parameters.Add("@usuario", updateUser, dbType: DbType.String);
                parameters.Add("@activo", 0, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Update heading in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                return string.Empty;
            }
            else
            {
                _logger.LogInformation("Heading data validation failed in database.");
                return validateHeading;
            }
        }

        /// <summary>
        /// Método que actualiza los datos de metodologias a la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="methodologyId"></param>
        /// <param name="methodologyName"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> UpdateMethodology(int methodologyId, string methodologyName, string updateUser)
        {
            _logger.LogInformation("Validation of methodology in database.");
            var validateMethodology = await _validateCatalogService.ValidateMethodology(methodologyId, updateUser);

            if (string.IsNullOrEmpty(validateMethodology))
            {
                var query = "CATALOGOS.ACTABC_METODOLOGIAS";
                var parameters = new DynamicParameters();
                parameters.Add("@op", 2, dbType: DbType.Int32);
                parameters.Add("@idMetodologia", methodologyId, dbType: DbType.Int32);
                parameters.Add("@metodologia", methodologyName, dbType: DbType.String);
                parameters.Add("@usuario", updateUser, dbType: DbType.String);
                parameters.Add("@activo", 0, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Update methodology in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                return string.Empty;
            }
            else
            {
                _logger.LogInformation("Methodology data validation failed in database.");
                return validateMethodology;
            }
        }

        /// <summary>
        /// Método que actualiza los datos de gasto contribución utilidad a la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="percentageId"></param>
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
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> UpdatePercentage(int percentageId, int businessId, int zoneId, int businessTypeId, int studyTypeId, decimal grossContribution, decimal spent, decimal contribution, decimal internalClient,
            decimal externalClientFirstInvoice, decimal externalClientSubsequentInvoice, decimal utility, decimal agencyFee, bool shared, string updateUser)
        {
            _logger.LogInformation("Validation of percentage in database.");
            var validateUpdatePercentage = await _validateCatalogService.ValidateUpdatePercentage(percentageId, businessId, zoneId, businessTypeId, studyTypeId, updateUser);

            if (string.IsNullOrEmpty(validateUpdatePercentage))
            {
                var query = "CATALOGOS.ACTABC_CAT_PORCENTAJES_V2";
                var parameters = new DynamicParameters();
                parameters.Add("@op", 2, dbType: DbType.Int32);
                parameters.Add("@idPorcentaje", percentageId, dbType: DbType.Int32);
                parameters.Add("@idNegocio", businessId, dbType: DbType.Int32);
                parameters.Add("@idZona", zoneId, dbType: DbType.Int32);
                parameters.Add("@idTipoNegocio", businessTypeId, dbType: DbType.Int32);
                parameters.Add("@idTipoEstudio", studyTypeId, dbType: DbType.Decimal);
                parameters.Add("@contribucionBruta", grossContribution, dbType: DbType.Decimal);
                parameters.Add("@gasto", spent, dbType: DbType.Decimal);
                parameters.Add("@contribucion", contribution, dbType: DbType.Decimal);
                parameters.Add("@clienteInterno", internalClient, dbType: DbType.Decimal);
                parameters.Add("@clienteExternoPrimeraVez", externalClientFirstInvoice, dbType: DbType.Decimal);
                parameters.Add("@clienteExternoSubsecuente", externalClientSubsequentInvoice, dbType: DbType.Decimal);
                parameters.Add("@utilidad", utility, dbType: DbType.Decimal);
                parameters.Add("@feeAgencia", agencyFee, dbType: DbType.Decimal);
                parameters.Add("@compartido", shared, dbType: DbType.Boolean);
                parameters.Add("@usuario", updateUser, dbType: DbType.String);
                parameters.Add("@activo", 0, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Update percentage in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                return string.Empty;
            }
            else
            {
                _logger.LogInformation("Percentage data validation failed in database.");
                return validateUpdatePercentage;
            }
        }

        /// <summary>
        /// Método que actualiza los datos de proceso a la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="processId"></param>
        /// <param name="processName"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> UpdateProcess(int processId, string processName, string updateUser)
        {
            _logger.LogInformation("Validation of process in database.");
            var validateProcess = await _validateCatalogService.ValidateProcess(processId, updateUser);

            if (string.IsNullOrEmpty(validateProcess))
            {
                var query = "CATALOGOS.ACTABC_PROCESOS";
                var parameters = new DynamicParameters();
                parameters.Add("@op", 2, dbType: DbType.Int32);
                parameters.Add("@idProceso", processId, dbType: DbType.Int32);
                parameters.Add("@proceso", processName, dbType: DbType.String);
                parameters.Add("@usuario", updateUser, dbType: DbType.String);
                parameters.Add("@activo", 0, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Update process in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                return string.Empty;
            }
            else
            {
                _logger.LogInformation("Process data validation failed in database.");
                return validateProcess;
            }
        }

        /// <summary>
        /// Método que actualiza los datos de responsable de proyecto a la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="projectManagerId"></param>
        /// <param name="employeeKey"></param>
        /// <param name="projectManagerName"></param>
        /// <param name="businessId"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> UpdateProjectManager(int projectManagerId, string employeeKey, string projectManagerName, int businessId, string updateUser)
        {
            _logger.LogInformation("Validation of project manager in database.");
            var validateUpdateProjectManager = await _validateCatalogService.ValidateUpdateProjectManager(projectManagerId, businessId, updateUser);

            if (string.IsNullOrEmpty(validateUpdateProjectManager))
            {
                var query = "CATALOGOS.ACTABC_RESPONSABLES_PROYECTOS";
                var parameters = new DynamicParameters();
                parameters.Add("@op", 2, dbType: DbType.Int32);
                parameters.Add("@idResponsable", projectManagerId, dbType: DbType.Int32);
                parameters.Add("@claveEmpleado", employeeKey, dbType: DbType.String);
                parameters.Add("@nombre", projectManagerName, dbType: DbType.String);
                parameters.Add("@idNegocio", businessId, dbType: DbType.Int32);
                parameters.Add("@usuario", updateUser, dbType: DbType.String);
                parameters.Add("@activo", 0, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Update project manager in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                return string.Empty;
            }
            else
            {
                _logger.LogInformation("Project manager data validation failed in database.");
                return validateUpdateProjectManager;
            }
        }

        /// <summary>
        /// Método que actualiza los datos de sociedad a la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="societyId"></param>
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
        /// <param name="updateUser"></param>     
        /// <returns></returns>
        public async Task<string> UpdateSociety(int societyId, string societyName, string rfc, string street, string innerNumber, string outsideNumber, string suburb, string city, string municipality, int countryId,
            int stateId, string sapNumber, string sppiNumber, string updateUser)
        {
            _logger.LogInformation("Validation of society in database.");
            var validateSociety = await _validateCatalogService.ValidateUpdateSociety(updateUser);

            if (string.IsNullOrEmpty(validateSociety))
            {
                var query = "CATALOGOS.ACTABC_CAT_SOCIEDAD";
                var parameters = new DynamicParameters();
                parameters.Add("@op", 2, dbType: DbType.Int32);
                parameters.Add("@idSociedad", societyId, dbType: DbType.Int32);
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
                parameters.Add("@activo", 0, dbType: DbType.Boolean);
                parameters.Add("@usuario", updateUser, dbType: DbType.String);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Update society in database.");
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
        /// Método que actualiza los datos de estatus a la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="statusId"></param>
        /// <param name="processId"></param>
        /// <param name="statusName"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> UpdateStatus(int statusId, int processId, string statusName, string updateUser)
        {
            _logger.LogInformation("Validation of status in database.");
            var ValidateStatus = await _validateCatalogService.ValidateUpdateStatus(statusId, processId, updateUser);

            if (string.IsNullOrEmpty(ValidateStatus))
            {
                var query = "CATALOGOS.ACTABC_CAT_ESTATUS";
                var parameters = new DynamicParameters();
                parameters.Add("@op", 2, dbType: DbType.Int32);
                parameters.Add("@idEstatus", statusId, dbType: DbType.Int32);
                parameters.Add("@idProceso", processId, dbType: DbType.Int32);
                parameters.Add("@estatus", statusName, dbType: DbType.String);
                parameters.Add("@usuario", updateUser, dbType: DbType.String);
                parameters.Add("@activo", 0, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Update status in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                return string.Empty;
            }
            else
            {
                _logger.LogInformation("Status data validation failed in database.");
                return ValidateStatus;
            }
        }

        /// <summary>
        /// Método que actualiza los datos de tipo de estudio a la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="studyTypeId"></param>
        /// <param name="studyTypeName"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> UpdateStudyType(int studyTypeId, string studyTypeName, string updateUser)
        {
            _logger.LogInformation("Validation of study type in database.");
            var validateStudyType = await _validateCatalogService.ValidateStudyType(studyTypeId, updateUser);

            if (string.IsNullOrEmpty(validateStudyType))
            {
                var query = "CATALOGOS.ACTABC_TIPO_ESTUDIO";
                var parameters = new DynamicParameters();
                parameters.Add("@op", 2, dbType: DbType.Int32);
                parameters.Add("@idTipoEstudio", studyTypeId, dbType: DbType.Int32);
                parameters.Add("@tipoEstudio", studyTypeName, dbType: DbType.String);
                parameters.Add("@usuario", updateUser, dbType: DbType.String);
                parameters.Add("@activo", 0, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Update study type in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                return string.Empty;
            }
            else
            {
                _logger.LogInformation("Study type data validation failed in database.");
                return validateStudyType;
            }
        }

        /// <summary>
        /// Método que actualiza los datos de usuario a la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="userName"></param>
        /// <param name="email"></param>
        /// <param name="phone"></param>
        /// <param name="businessAreaId"></param>
        /// <param name="roleId"></param>
        /// <param name="updateUser"></param>
        /// <param name="userTypeId"></param>
        /// <returns></returns>
        public async Task<string> UpdateUser(string userId, string userName, string email, string phone, int businessAreaId, int roleId, string updateUser, int userTypeId)
        {
            _logger.LogInformation("Validation of user in database.");
            var validateUpdateUser = await _validateCatalogService.ValidateUpdateUser(userId, userTypeId, updateUser);

            if (string.IsNullOrEmpty(validateUpdateUser))
            {
                var query = "CATALOGOS.ADMABC_USUARIOS";
                var parameters = new DynamicParameters();
                parameters.Add("@op", 2, dbType: DbType.Int32);
                parameters.Add("@noEmpleado", userId, dbType: DbType.String);
                parameters.Add("@nombre", userName, dbType: DbType.String);
                parameters.Add("@correo", email, dbType: DbType.String);
                parameters.Add("@telefono", phone, dbType: DbType.String);
                parameters.Add("@idArea_Negocio", businessAreaId, dbType: DbType.Int32);
                parameters.Add("@idRol", roleId, dbType: DbType.Int32);
                parameters.Add("@usuario", updateUser, dbType: DbType.String);
                parameters.Add("@idTipoUsuario", userTypeId, dbType: DbType.Int32);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Update user in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                return string.Empty;
            }
            else
            {
                _logger.LogInformation("User data validation failed in database.");
                return validateUpdateUser;
            }
        }

        /// <summary>
        /// Método que actualiza los datos de tipo de usuario a la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="userTypeId"></param>
        /// <param name="userTypeName"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> UpdateUserType(int userTypeId, string userTypeName, string updateUser)
        {
            _logger.LogInformation("Validation of user type in database.");
            var validateUserType = await _validateCatalogService.ValidateUserType(userTypeId, updateUser);

            if (string.IsNullOrEmpty(validateUserType))
            {
                var query = "CATALOGOS.ACTABC_CAT_USUARIO_TIPO";
                var parameters = new DynamicParameters();
                parameters.Add("@op", 2, dbType: DbType.Int32);
                parameters.Add("@idUsuarioTipo", userTypeId, dbType: DbType.Int32);
                parameters.Add("@usuarioTipo", userTypeName, dbType: DbType.String);
                parameters.Add("@usuario", updateUser, dbType: DbType.String);
                parameters.Add("@activo", 0, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Update user type in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                return string.Empty;
            }
            else
            {
                _logger.LogInformation("User type data validation failed in database.");
                return validateUserType;
            }
        }

        /// <summary>
        /// Método que actualiza los datos de zona a la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="zoneId"></param>
        /// <param name="zoneName"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> UpdateZone(int zoneId, string zoneName, string updateUser)
        {
            _logger.LogInformation("Validation of zone in database.");
            var validateZone = await _validateCatalogService.ValidateZone(zoneId, updateUser);

            if (string.IsNullOrEmpty(validateZone))
            {
                var query = "CATALOGOS.ACTABC_CAT_ZONAS";
                var parameters = new DynamicParameters();
                parameters.Add("@op", 2, dbType: DbType.Int32);
                parameters.Add("@idZona", zoneId, dbType: DbType.Int32);
                parameters.Add("@zona", zoneName, dbType: DbType.String);
                parameters.Add("@usuario", updateUser, dbType: DbType.String);
                parameters.Add("@activo", 0, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Update zone in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                return string.Empty;
            }
            else
            {
                _logger.LogInformation("Zone data validation failed in database.");
                return validateZone;
            }
        }

        /// <summary>
        /// Método que actualiza los datos de integrador junta de consejo a la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="businessId"></param>
        /// <param name="integratorBoardMeetingId"></param>
        /// <param name="integratorBoardMeetingName"></param>
        /// <param name="boardMeetingDescription"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task<string> UpdateIntegratorBoardMeeting(int businessId, int integratorBoardMeetingId, string integratorBoardMeetingName, string boardMeetingDescription, string user)
        {
            _logger.LogInformation("Validation of integrator board meeting data in database.");
            var validateUpdateIntegratorBoardMeeting = await _validateCatalogService.ValidateIntegratorUpdateBoardMeeting( user, integratorBoardMeetingId);

            if (string.IsNullOrEmpty(validateUpdateIntegratorBoardMeeting))
            {
                var query = "CATALOGOS.ACTABC_CAT_INTEGRADOR_JUNTA_CONSEJO";
                var parameters = new DynamicParameters();
                parameters.Add("@op", 2, dbType: DbType.Int32);
                parameters.Add("@businessId", businessId, dbType: DbType.Int32);
                parameters.Add("@integratorBoardMeetingId", integratorBoardMeetingId, dbType: DbType.Int32);
                parameters.Add("@integratorBoardMeeting", integratorBoardMeetingName, dbType: DbType.String);
                parameters.Add("@decription", boardMeetingDescription, dbType: DbType.String);
                parameters.Add("@user", user, dbType: DbType.String);
                parameters.Add("@active", 1, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);
                parameters.Add("@respMessage", string.Empty, dbType: DbType.String, direction: ParameterDirection.Output);

                _logger.LogInformation("Update integrator board meeting information in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                string respMessage = parameters.Get<string>("@respMessage");

                return respMessage;
            }
            else
            {
                _logger.LogInformation("Integrator board meeting data validation failed in database.");
                return validateUpdateIntegratorBoardMeeting;
            }
        }
    }
}
