using Dapper;
using GSUPAXRADARCatalogs.Core.Entities;
using GSUPAXRADARCatalogs.Core.Interfaces;
using GSUPAXRADARCatalogs.Infraestructure.Services;
using System.Data;

namespace GSUPAXRADARCatalogs.Infraestructure.Data
{
    /// <summary>
    /// DeleteCatalogRepository Class
    /// </summary>
    public class DeleteCatalogRepository : IDeleteCatalogRepository
    {
        #region Conexion
        private readonly IDbConnectionFactory _connectionFactory;
        private readonly ValidateCatalogService _validateCatalogService;
        private readonly ILogger<DeleteCatalogRepository> _logger;
        /// <summary>
        /// DeleteCatalogRepository Constructor
        /// </summary>
        /// <param name="connectionFactory"></param>
        /// <param name="validateCatalogService"></param>
        /// <param name="logger"></param>
        public DeleteCatalogRepository(IDbConnectionFactory connectionFactory, ValidateCatalogService validateCatalogService, ILogger<DeleteCatalogRepository> logger)
        {
            _connectionFactory = connectionFactory;
            _validateCatalogService = validateCatalogService;
            _logger = logger;
        }

        private IDbConnection Connection => _connectionFactory.CreateConnection();
        #endregion


        /// <summary>
        /// Método que inactiva el registro de negocio en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="businessId"></param>
        /// <param name="user"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> DeleteBusiness(int businessId, string user, bool active)
        {
            _logger.LogInformation("Validation of business data in database.");
            var validateDeleteBusiness = await _validateCatalogService.ValidateDeleteBusiness(businessId);

            if (string.IsNullOrEmpty(validateDeleteBusiness))
            {
                var query = "CATALOGOS.ACTABC_CAT_NEGOCIOS";

                var parameters = new DynamicParameters();
                parameters.Add("@op", 3, dbType: DbType.Int32);
                parameters.Add("@idNegocio", businessId, dbType: DbType.Int32);
                parameters.Add("@idCentroCosto", 0, dbType: DbType.Int32);
                parameters.Add("@negocio", string.Empty, dbType: DbType.String);
                parameters.Add("@descripcion", string.Empty, dbType: DbType.String);
                parameters.Add("@usuario", user, dbType: DbType.String);
                parameters.Add("@activo", active, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Delete business information in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                return string.Empty;
            }
            else
            {
                _logger.LogInformation("Business data validation failed in database.");
                return validateDeleteBusiness;
            }
        }

        /// <summary>
        /// Método que inactiva el registro de grupo empresarial en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="businessGroupId"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> DeleteBusinessGroup(int businessGroupId, bool active)
        {
            _logger.LogInformation("Validation of business group data in database.");
            var validateBusinessGroup = await _validateCatalogService.ValidateBusinessGroup(businessGroupId);

            if (string.IsNullOrEmpty(validateBusinessGroup))
            {
                var query = "CATALOGOS.ACTABC_GRUPO_EMPRESARIAL";
                var parameters = new DynamicParameters();
                parameters.Add("@op", 3, dbType: DbType.Int32);
                parameters.Add("@idGrupoEmpresarial", businessGroupId, dbType: DbType.Int32);
                parameters.Add("@grupoEmpresarial", string.Empty, dbType: DbType.String);
                parameters.Add("@descripcion", string.Empty, dbType: DbType.String);
                parameters.Add("@activo", active, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Delete business group information in database.");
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
        /// Método que inactiva el registro de tipo de negocio en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="businessTypeId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> DeleteBusinessType(int businessTypeId, string updateUser, bool active)
        {
            _logger.LogInformation("Validation of business type data in database.");
            var validateBusinessType = await _validateCatalogService.ValidateBusinessType(businessTypeId, updateUser);

            if (string.IsNullOrEmpty(validateBusinessType))
            {
                var query = "CATALOGOS.ACTABC_CAT_TIPO_NEGOCIO";
                var parameters = new DynamicParameters();
                parameters.Add("@op", 3, dbType: DbType.Int32);
                parameters.Add("@idTipoNegocio", businessTypeId, dbType: DbType.Int32);
                parameters.Add("@TipoNegocio", string.Empty, dbType: DbType.String);
                parameters.Add("@usuario", updateUser, dbType: DbType.String);
                parameters.Add("@activo", active, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Delete business type in database.");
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
        /// Método que inactiva el registro de tipo de cliente en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="clientTypeId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> DeleteClientType(int clientTypeId, string updateUser, bool active)
        {
            _logger.LogInformation("Validation of client type data in database.");
            var validateClientType = await _validateCatalogService.ValidateClientType(clientTypeId, updateUser);

            if (string.IsNullOrEmpty(validateClientType))
            {
                var query = "CATALOGOS.ACTABC_TIPO_CLIENTE";
                var parameters = new DynamicParameters();
                parameters.Add("@op", 3, dbType: DbType.Int32);
                parameters.Add("@idTipoCliente", clientTypeId, dbType: DbType.Int32);
                parameters.Add("@tipoCliente", string.Empty, dbType: DbType.String);
                parameters.Add("@usuario", updateUser, dbType: DbType.String);
                parameters.Add("@activo", active, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Delete client type in database.");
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
        /// Método que inactiva el registro de centro de costos en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="costCenterId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> DeleteCostCenter(int costCenterId, string updateUser, bool active)
        {
            _logger.LogInformation("Validation of cost center in database.");
            var validateDeleteCostCenter = await _validateCatalogService.ValidateDeleteCostCenter(updateUser);

            if (string.IsNullOrEmpty(validateDeleteCostCenter))
            {
                var query = "CATALOGOS.ACTABC_CAT_CENTRO_COSTOS";
                var parameters = new DynamicParameters();
                parameters.Add("@OP", 3, dbType: DbType.Int32);
                parameters.Add("@IDCENTROCOSTOS", costCenterId, dbType: DbType.Int32);
                parameters.Add("@IDCENTROCOSTOSPADRE", 0, dbType: DbType.Int32);
                parameters.Add("@CENTROCOSTO", string.Empty, dbType: DbType.String);
                parameters.Add("@USUARIO", updateUser, dbType: DbType.String);
                parameters.Add("@ACTIVO", active, dbType: DbType.Boolean);
                parameters.Add("@FECHAAPERTURA", DateTime.Now, dbType: DbType.DateTime);
                parameters.Add("@FECHACIERRE", DateTime.Now, dbType: DbType.DateTime);
                parameters.Add("@DESCRIPCION", string.Empty, dbType: DbType.String);
                parameters.Add("@ID_GRPEMPRESARIAL", 0, dbType: DbType.Int32);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Update cost center in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                return string.Empty;
            }
            else
            {
                _logger.LogInformation("Cost center data validation failed in database.");
                return validateDeleteCostCenter;
            }
        }

        /// <summary>
        /// Método que inactiva el registro de contacto de cliente en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="customerContactId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> DeleteCustomerContact(int customerContactId, string updateUser, bool active)
        {
            _logger.LogInformation("Validation of customer contact in database.");
            var validateDeleteCustomerContact = await _validateCatalogService.ValidateCustomerContact(updateUser);

            if (string.IsNullOrEmpty(validateDeleteCustomerContact))
            {
                var query = "CATALOGOS.ACTABC_CAT_CONTACTO_CLIENTE";
                var parameters = new DynamicParameters();
                parameters.Add("@op", 3, dbType: DbType.Int32);
                parameters.Add("@idContactoCliente", customerContactId, dbType: DbType.Int32);
                parameters.Add("@idClienteProveedor", 0, dbType: DbType.Int32);
                parameters.Add("@contactoCliente", string.Empty, dbType: DbType.String);
                parameters.Add("@telefono", string.Empty, dbType: DbType.String);
                parameters.Add("@email", string.Empty, dbType: DbType.String);
                parameters.Add("@usuario", updateUser, dbType: DbType.String);
                parameters.Add("@activo", active, dbType: DbType.Boolean);
                parameters.Add("@idTipoCliente", 0, dbType: DbType.Int32);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Delete customer contact in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                return string.Empty;
            }
            else
            {
                _logger.LogInformation("Customer contact data validation failed in database.");
                return validateDeleteCustomerContact;
            }
        }

        /// <summary>
        /// Método que inactiva el registro de rubro en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="headingId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> DeleteHeading(int headingId, string updateUser, bool active)
        {
            _logger.LogInformation("Validation of heading in database.");
            var validateCreateHeading = await _validateCatalogService.ValidateCreateHeading(updateUser);

            if (string.IsNullOrEmpty(validateCreateHeading))
            {
                var query = "CATALOGOS.ACTABC_CAT_RUBRO_V2";
                var parameters = new DynamicParameters();
                parameters.Add("@op", 3, dbType: DbType.Int32);
                parameters.Add("@idRubro", headingId, dbType: DbType.Int32);
                parameters.Add("@rubro", string.Empty, dbType: DbType.String);
                parameters.Add("@idRubroOtrosSistemas", string.Empty, dbType: DbType.String);
                parameters.Add("@ParaResearch", 0, dbType: DbType.Boolean);
                parameters.Add("@usuario", updateUser, dbType: DbType.String);
                parameters.Add("@activo", active, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Delete heading in database.");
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
        /// Método que inactiva el registro de metodología en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="methodologyId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> DeleteMethodology(int methodologyId, string updateUser, bool active)
        {
            _logger.LogInformation("Validation of methodology in database.");
            var validateMethodology = await _validateCatalogService.ValidateMethodology(methodologyId, updateUser);

            if (string.IsNullOrEmpty(validateMethodology))
            {
                var query = "CATALOGOS.ACTABC_METODOLOGIAS";
                var parameters = new DynamicParameters();
                parameters.Add("@op", 3, dbType: DbType.Int32);
                parameters.Add("@idMetodologia", methodologyId, dbType: DbType.Int32);
                parameters.Add("@metodologia", string.Empty, dbType: DbType.String);
                parameters.Add("@usuario", updateUser, dbType: DbType.String);
                parameters.Add("@activo", active, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Delete methodology in database.");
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
        /// Método que inactiva el registro de gasto contribución utilidad en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="percentageId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> DeletePercentage(int percentageId, string updateUser, bool active)
        {
            _logger.LogInformation("Validation of percentage in database.");
            var validateDeletePercentage = await _validateCatalogService.ValidateDeletePercentage(percentageId, updateUser);

            if (string.IsNullOrEmpty(validateDeletePercentage))
            {
                var query = "CATALOGOS.ACTABC_CAT_PORCENTAJES_V2";
                var parameters = new DynamicParameters();
                parameters.Add("@op", 3, dbType: DbType.Int32);
                parameters.Add("@idPorcentaje", percentageId, dbType: DbType.Int32);
                parameters.Add("@idNegocio", 0, dbType: DbType.Int32);
                parameters.Add("@idZona", 0, dbType: DbType.Int32);
                parameters.Add("@idTipoNegocio", 0, dbType: DbType.Int32);
                parameters.Add("@idTipoEstudio", 0, dbType: DbType.Decimal);
                parameters.Add("@contribucionBruta", 0, dbType: DbType.Decimal);
                parameters.Add("@gasto", 0, dbType: DbType.Decimal);
                parameters.Add("@contribucion", 0, dbType: DbType.Decimal);
                parameters.Add("@clienteInterno", 0, dbType: DbType.Decimal);
                parameters.Add("@clienteExternoPrimeraVez", 0, dbType: DbType.Decimal);
                parameters.Add("@clienteExternoSubsecuente", 0, dbType: DbType.Decimal);
                parameters.Add("@utilidad", 0, dbType: DbType.Decimal);
                parameters.Add("@feeAgencia", 0, dbType: DbType.Decimal);
                parameters.Add("@compartido", 0, dbType: DbType.Boolean);
                parameters.Add("@usuario", updateUser, dbType: DbType.String);
                parameters.Add("@activo", active, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Delete percentage in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                return string.Empty;
            }
            else
            {
                _logger.LogInformation("Percentage data validation failed in database.");
                return validateDeletePercentage;
            }
        }

        /// <summary>
        /// Método que inactiva el registro de proceso en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="processId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> DeleteProcess(int processId, string updateUser, bool active)
        {
            _logger.LogInformation("Validation of process in database.");
            var validateProcess = await _validateCatalogService.ValidateProcess(processId, updateUser);

            if (string.IsNullOrEmpty(validateProcess))
            {
                var query = "CATALOGOS.ACTABC_PROCESOS";
                var parameters = new DynamicParameters();
                parameters.Add("@op", 3, dbType: DbType.Int32);
                parameters.Add("@idProceso", processId, dbType: DbType.Int32);
                parameters.Add("@proceso", string.Empty, dbType: DbType.String);
                parameters.Add("@usuario", updateUser, dbType: DbType.String);
                parameters.Add("@activo", active, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Delete process in database.");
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
        /// Método que inactiva el registro de responsable de proyecto en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="projectManagerId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> DeleteProjectManager(int projectManagerId, string updateUser, bool active)
        {
            _logger.LogInformation("Validation of project manager in database.");
            var validateDeleteProjectManager = await _validateCatalogService.ValidateDeleteProjectManager(projectManagerId, updateUser);

            if (string.IsNullOrEmpty(validateDeleteProjectManager))
            {
                var query = "CATALOGOS.ACTABC_RESPONSABLES_PROYECTOS";
                var parameters = new DynamicParameters();
                parameters.Add("@op", 3, dbType: DbType.Int32);
                parameters.Add("@idResponsable", projectManagerId, dbType: DbType.Int32);
                parameters.Add("@claveEmpleado", string.Empty, dbType: DbType.String);
                parameters.Add("@nombre", string.Empty, dbType: DbType.String);
                parameters.Add("@idNegocio", 0, dbType: DbType.Int32);
                parameters.Add("@usuario", updateUser, dbType: DbType.String);
                parameters.Add("@activo", active, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Delete project manager in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                return string.Empty;
            }
            else
            {
                _logger.LogInformation("Project manager data validation failed in database.");
                return validateDeleteProjectManager;
            }
        }

        /// <summary>
        /// Método que inactiva el registro de sociedad en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="societyId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> DeleteSociety(int societyId, string updateUser, bool active)
        {
            _logger.LogInformation("Validation of society in database.");
            var validateSociety = await _validateCatalogService.ValidateDeleteSociety(societyId, updateUser);

            if (string.IsNullOrEmpty(validateSociety))
            {
                var query = "CATALOGOS.ACTABC_CAT_SOCIEDAD";
                var parameters = new DynamicParameters();
                parameters.Add("@op", 3, dbType: DbType.Int32);
                parameters.Add("@idSociedad", societyId, dbType: DbType.Int32);
                parameters.Add("@sociedad", string.Empty, dbType: DbType.String);
                parameters.Add("@rfc", string.Empty, dbType: DbType.String);
                parameters.Add("@calle", string.Empty, dbType: DbType.String);
                parameters.Add("@numeroInterior", string.Empty, dbType: DbType.String);
                parameters.Add("@numeroExterior", string.Empty, dbType: DbType.String);
                parameters.Add("@colonia", string.Empty, dbType: DbType.String);
                parameters.Add("@ciudad", string.Empty, dbType: DbType.String);
                parameters.Add("@municipio", string.Empty, dbType: DbType.String);
                parameters.Add("@pais", 0, dbType: DbType.Int32);
                parameters.Add("@estado", 0, dbType: DbType.Int32);
                parameters.Add("@noSap", string.Empty, dbType: DbType.String);
                parameters.Add("@noSppi", string.Empty, dbType: DbType.String);
                parameters.Add("@activo", active, dbType: DbType.Boolean);
                parameters.Add("@usuario", updateUser, dbType: DbType.String);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Delete society in database.");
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
        /// Método que inactiva el registro de estatus en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="statusId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> DeleteStatus(int statusId, string updateUser, bool active)
        {
            _logger.LogInformation("Validation of status in database.");
            var validateDeleteStatus = await _validateCatalogService.ValidateDeleteStatus(updateUser);

            if (string.IsNullOrEmpty(validateDeleteStatus))
            {
                var query = "CATALOGOS.ACTABC_CAT_ESTATUS";
                var parameters = new DynamicParameters();
                parameters.Add("@op", 3, dbType: DbType.Int32);
                parameters.Add("@idEstatus", statusId, dbType: DbType.Int32);
                parameters.Add("@idProceso", 0, dbType: DbType.Int32);
                parameters.Add("@estatus", string.Empty, dbType: DbType.String);
                parameters.Add("@usuario", updateUser, dbType: DbType.String);
                parameters.Add("@activo", active, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Delete status in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                return string.Empty;
            }
            else
            {
                _logger.LogInformation("Status data validation failed in database.");
                return validateDeleteStatus;
            }
        }

        /// <summary>
        /// Método que inactiva el registro de tipo de estudio en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="studyTypeId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> DeleteStudyType(int studyTypeId, string updateUser, bool active)
        {
            _logger.LogInformation("Validation of study type in database.");
            var validateStudyType = await _validateCatalogService.ValidateStudyType(studyTypeId, updateUser);

            if (string.IsNullOrEmpty(validateStudyType))
            {
                var query = "CATALOGOS.ACTABC_TIPO_ESTUDIO";
                var parameters = new DynamicParameters();
                parameters.Add("@op", 3, dbType: DbType.Int32);
                parameters.Add("@idTipoEstudio", studyTypeId, dbType: DbType.Int32);
                parameters.Add("@tipoEstudio", string.Empty, dbType: DbType.String);
                parameters.Add("@usuario", updateUser, dbType: DbType.String);
                parameters.Add("@activo", active, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Delete study type in database.");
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
        /// Método que inactiva el registro de usuario en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> DeleteUser(string userId, string updateUser)
        {
            _logger.LogInformation("Validation of user in database.");
            var validateDeleteUser = await _validateCatalogService.ValidateDeleteUser(updateUser);

            if (string.IsNullOrEmpty(validateDeleteUser))
            {
                var query = "CATALOGOS.ADMABC_USUARIOS";
                var parameters = new DynamicParameters();
                parameters.Add("@op", 3, dbType: DbType.Int32);
                parameters.Add("@noEmpleado", userId, dbType: DbType.String);
                parameters.Add("@nombre", string.Empty, dbType: DbType.String);
                parameters.Add("@correo", string.Empty, dbType: DbType.String);
                parameters.Add("@telefono", string.Empty, dbType: DbType.String);
                parameters.Add("@idArea_Negocio", 0, dbType: DbType.Int32);
                parameters.Add("@idRol", 0, dbType: DbType.Int32);
                parameters.Add("@usuario", updateUser, dbType: DbType.String);
                parameters.Add("@idTipoUsuario", 0, dbType: DbType.Int32);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Delete user in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                return string.Empty;
            }
            else
            {
                _logger.LogInformation("User data validation failed in database.");
                return validateDeleteUser;
            }
        }

        /// <summary>
        /// Método que inactiva el registro de tipo de usuario en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="userTypeId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> DeleteUserType(int userTypeId, string updateUser, bool active)
        {
            _logger.LogInformation("Validation of user type in database.");
            var validateUserType = await _validateCatalogService.ValidateUserType(userTypeId, updateUser);

            if (string.IsNullOrEmpty(validateUserType))
            {
                var query = "CATALOGOS.ACTABC_CAT_USUARIO_TIPO";
                var parameters = new DynamicParameters();
                parameters.Add("@op", 3, dbType: DbType.Int32);
                parameters.Add("@idUsuarioTipo", userTypeId, dbType: DbType.Int32);
                parameters.Add("@usuarioTipo", string.Empty, dbType: DbType.String);
                parameters.Add("@usuario", updateUser, dbType: DbType.String);
                parameters.Add("@activo", active, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Delete user type in database.");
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
        /// Método que inactiva el registro de zona en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="zoneId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> DeleteZone(int zoneId, string updateUser, bool active)
        {
            _logger.LogInformation("Validation of zone in database.");
            var validateZone = await _validateCatalogService.ValidateZone(zoneId, updateUser);

            if (string.IsNullOrEmpty(validateZone))
            {
                var query = "CATALOGOS.ACTABC_CAT_ZONAS";
                var parameters = new DynamicParameters();
                parameters.Add("@op", 3, dbType: DbType.Int32);
                parameters.Add("@idZona", zoneId, dbType: DbType.Int32);
                parameters.Add("@zona", string.Empty, dbType: DbType.String);
                parameters.Add("@usuario", updateUser, dbType: DbType.String);
                parameters.Add("@activo", active, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

                _logger.LogInformation("Delete zone in database.");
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
        /// Llena objeto para alta de negocio
        /// </summary>
        private static DynamicParameters GetParametersBusiness(int option, int costCenterId, string businessName, string businessDescription, string user, bool active)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@op", option, dbType: DbType.Int32);
            parameters.Add("@idNegocio", 0, dbType: DbType.Int32);
            parameters.Add("@idCentroCosto", costCenterId, dbType: DbType.Int32);
            parameters.Add("@negocio", businessName, dbType: DbType.String);
            parameters.Add("@descripcion", businessDescription, dbType: DbType.String);
            parameters.Add("@usuario", user, dbType: DbType.String);
            parameters.Add("@activo", active, dbType: DbType.Boolean);
            parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

            return parameters;
        }

        /// <summary>
        /// Llena objeto para alta de grupo empresarial
        /// </summary>
        private static DynamicParameters GetParametersBusinessGroup(int option, int businessGroupNumber, string businessGroupDescription, bool active)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@op", option, dbType: DbType.Int32);
            parameters.Add("@idGrupoEmpresarial", 0, dbType: DbType.Int32);
            parameters.Add("@grupoEmpresarial", businessGroupNumber, dbType: DbType.Int32);
            parameters.Add("@descripcion", businessGroupDescription, dbType: DbType.String);
            parameters.Add("@activo", active, dbType: DbType.Boolean);
            parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

            return parameters;
        }

        /// <summary>
        /// Llena objeto para alta de tipo de negocio
        /// </summary>
        private static DynamicParameters GetParametersBusinessType(int option, string businessTypeName, string registerUser, bool active)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@op", option, dbType: DbType.Int32);
            parameters.Add("@idTipoNegocio", 0, dbType: DbType.Int32);
            parameters.Add("@TipoNegocio", businessTypeName, dbType: DbType.String);
            parameters.Add("@usuario", registerUser, dbType: DbType.String);
            parameters.Add("@activo", active, dbType: DbType.Boolean);
            parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

            return parameters;
        }

        /// <summary>
        /// Llena objeto para alta de tipo de cliente
        /// </summary>
        private static DynamicParameters GetParametersClientType(int option, string clientTypeName, string registerUser, bool active)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@op", option, dbType: DbType.Int32);
            parameters.Add("@idTipoCliente", 0, dbType: DbType.Int32);
            parameters.Add("@tipoCliente", clientTypeName, dbType: DbType.String);
            parameters.Add("@usuario", registerUser, dbType: DbType.String);
            parameters.Add("@activo", active, dbType: DbType.Boolean);
            parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

            return parameters;
        }

        /// <summary>
        /// Llena objeto para alta de centro de costos
        /// </summary>
        private static DynamicParameters GetParametersCostCenter(int option, int parentCostCenterId, string costCenterNumber, string registerUser, bool active, DateTime openingDate, DateTime closingDate, string costCenterDescription, int businessGroupId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@OP", option, dbType: DbType.Int32);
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

            return parameters;
        }

        /// <summary>
        /// Llena objeto para alta de contacto de cliente
        /// </summary>
        private static DynamicParameters GetParametersCustomerContact(int option, int customerId, string customerContactName, string phone, string email, string registerUser, bool active, int clientTypeId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@op", option, dbType: DbType.Int32);
            parameters.Add("@idContactoCliente", 0, dbType: DbType.Int32);
            parameters.Add("@idClienteProveedor", customerId, dbType: DbType.Int32);
            parameters.Add("@contactoCliente", customerContactName, dbType: DbType.String);
            parameters.Add("@telefono", phone, dbType: DbType.String);
            parameters.Add("@email", email, dbType: DbType.String);
            parameters.Add("@usuario", registerUser, dbType: DbType.String);
            parameters.Add("@activo", active, dbType: DbType.Boolean);
            parameters.Add("@idTipoCliente", clientTypeId, dbType: DbType.Int32);
            parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

            return parameters;
        }

        /// <summary>
        /// Llena objeto para alta de rubro
        /// </summary>
        private static DynamicParameters GetParametersHeading(int option, string headingName, string headingOtherSystemId, bool forResearch, string registerUser, bool active)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@op", option, dbType: DbType.Int32);
            parameters.Add("@idRubro", 0, dbType: DbType.Int32);
            parameters.Add("@rubro", headingName, dbType: DbType.String);
            parameters.Add("@idRubroOtrosSistemas", headingOtherSystemId, dbType: DbType.String);
            parameters.Add("@ParaResearch", forResearch, dbType: DbType.Boolean);
            parameters.Add("@usuario", registerUser, dbType: DbType.String);
            parameters.Add("@activo", active, dbType: DbType.Boolean);
            parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

            return parameters;
        }

        /// <summary>
        /// Llena objeto para alta de metodologia
        /// </summary>
        private static DynamicParameters GetParametersMethodology(int option, string methodologyName, string registerUser, bool active)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@op", option, dbType: DbType.Int32);
            parameters.Add("@idMetodologia", 0, dbType: DbType.Int32);
            parameters.Add("@metodologia", methodologyName, dbType: DbType.String);
            parameters.Add("@usuario", registerUser, dbType: DbType.String);
            parameters.Add("@activo", active, dbType: DbType.Boolean);
            parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

            return parameters;
        }

        /// <summary>
        /// Llena objeto para alta de gasto contribución utilidad
        /// </summary>
        private static DynamicParameters GetParametersPercentage(int option, int businessId, int zoneId, int businessTypeId, int studyTypeId, decimal grossContribution, decimal spent, decimal contribution, decimal internalClient,
            decimal externalClientFirstInvoice, decimal externalClientSubsequentInvoice, decimal utility, decimal agencyFee, bool shared, string registerUser, bool active)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@op", option, dbType: DbType.Int32);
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

            return parameters;
        }

        /// <summary>
        /// Llena objeto para alta de proceso
        /// </summary>
        private static DynamicParameters GetParametersProcess(int option, string processName, string registerUser, bool active)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@op", option, dbType: DbType.Int32);
            parameters.Add("@idProceso", 0, dbType: DbType.Int32);
            parameters.Add("@proceso", processName, dbType: DbType.String);
            parameters.Add("@usuario", registerUser, dbType: DbType.String);
            parameters.Add("@activo", active, dbType: DbType.Boolean);
            parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

            return parameters;
        }

        /// <summary>
        /// Llena objeto para alta de responsable de proyecto
        /// </summary>
        private static DynamicParameters GetParametersProjectManager(int option, string employeeKey, string projectManagerName, int businessId, string registerUser, bool active)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@op", option, dbType: DbType.Int32);
            parameters.Add("@idResponsable", 0, dbType: DbType.Int32);
            parameters.Add("@claveEmpleado", employeeKey, dbType: DbType.String);
            parameters.Add("@nombre", projectManagerName, dbType: DbType.String);
            parameters.Add("@idNegocio", businessId, dbType: DbType.Int32);
            parameters.Add("@usuario", registerUser, dbType: DbType.String);
            parameters.Add("@activo", active, dbType: DbType.Boolean);
            parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

            return parameters;
        }

        /// <summary>
        /// Llena objeto para alta de sociedad
        /// </summary>
        private static DynamicParameters GetParametersSociety(int option, string societyName, string rfc, string street, string innerNumber, string outsideNumber, string suburb, string city, string municipality, int countryId,
            int stateId, string sapNumber, string sppiNumber, bool active, string registerUser)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@op", option, dbType: DbType.Int32);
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

            return parameters;
        }

        /// <summary>
        /// Llena objeto para alta de estatus
        /// </summary>
        private static DynamicParameters GetParametersStatus(int option, int processId, string statusName, string registerUser, bool active)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@op", option, dbType: DbType.Int32);
            parameters.Add("@idEstatus", 0, dbType: DbType.Int32);
            parameters.Add("@idProceso", processId, dbType: DbType.Int32);
            parameters.Add("@estatus", statusName, dbType: DbType.String);
            parameters.Add("@usuario", registerUser, dbType: DbType.String);
            parameters.Add("@activo", active, dbType: DbType.Boolean);
            parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

            return parameters;
        }

        /// <summary>
        /// Llena objeto para alta de tipo de estudio
        /// </summary>
        private static DynamicParameters GetParametersStudyType(int option, string studyTypeName, string registerUser, bool active)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@op", option, dbType: DbType.Int32);
            parameters.Add("@idTipoEstudio", 0, dbType: DbType.Int32);
            parameters.Add("@tipoEstudio", studyTypeName, dbType: DbType.String);
            parameters.Add("@usuario", registerUser, dbType: DbType.String);
            parameters.Add("@activo", active, dbType: DbType.Boolean);
            parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

            return parameters;
        }

        /// <summary>
        /// Llena objeto para alta de usuario
        /// </summary>
        private static DynamicParameters GetParametersUser(int option, string userId, string userName, string email, string phone, int businessAreaId, int roleId, string registerUser, int userTypeId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@op", option, dbType: DbType.Int32);
            parameters.Add("@noEmpleado", userId, dbType: DbType.String);
            parameters.Add("@nombre", userName, dbType: DbType.String);
            parameters.Add("@correo", email, dbType: DbType.String);
            parameters.Add("@telefono", phone, dbType: DbType.String);
            parameters.Add("@idArea_Negocio", businessAreaId, dbType: DbType.Int32);
            parameters.Add("@idRol", roleId, dbType: DbType.Int32);
            parameters.Add("@usuario", registerUser, dbType: DbType.String);
            parameters.Add("@idTipoUsuario", userTypeId, dbType: DbType.Int32);
            parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

            return parameters;
        }

        /// <summary>
        /// Llena objeto para alta de tipo de usuario
        /// </summary>
        private static DynamicParameters GetParametersUserType(int option, string userTypeName, string registerUser, bool active)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@op", option, dbType: DbType.Int32);
            parameters.Add("@idUsuarioTipo", 0, dbType: DbType.Int32);
            parameters.Add("@usuarioTipo", userTypeName, dbType: DbType.String);
            parameters.Add("@usuario", registerUser, dbType: DbType.String);
            parameters.Add("@activo", active, dbType: DbType.Boolean);
            parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

            return parameters;
        }

        /// <summary>
        /// Llena objeto para alta de zona
        /// </summary>
        private static DynamicParameters GetParametersZone(int option, string zoneName, string registerUser, bool active)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@op", option, dbType: DbType.Int32);
            parameters.Add("@idZona", 0, dbType: DbType.Int32);
            parameters.Add("@zona", zoneName, dbType: DbType.String);
            parameters.Add("@usuario", registerUser, dbType: DbType.String);
            parameters.Add("@activo", active, dbType: DbType.Boolean);
            parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);

            return parameters;
        }

        /// <summary>
        /// Método que inactiva el registro de integrador junta de consejo en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="integratorBoardMeetingId"></param>
        /// <param name="user"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> DeleteIntegratorBoardMeeting(int integratorBoardMeetingId, string user, bool active)
        {
            _logger.LogInformation("Validation of integrator board meeting data in database.");
            var validateDeleteIntegratorBoardMeeting = await _validateCatalogService.ValidateDeleteIntegratorBoardMeeting(integratorBoardMeetingId);

            if (string.IsNullOrEmpty(validateDeleteIntegratorBoardMeeting))
            {
                var query = "CATALOGOS.ACTABC_CAT_INTEGRADOR_JUNTA_CONSEJO";

                var parameters = new DynamicParameters();
                parameters.Add("@op", 3, dbType: DbType.Int32);
                parameters.Add("@businessId", 0, dbType: DbType.Int32);
                parameters.Add("@integratorBoardMeetingId", integratorBoardMeetingId, dbType: DbType.Int32);
                parameters.Add("@integratorBoardMeeting", string.Empty, dbType: DbType.String);
                parameters.Add("@decription", string.Empty, dbType: DbType.String);
                parameters.Add("@user", user, dbType: DbType.String);
                parameters.Add("@active", active, dbType: DbType.Boolean);
                parameters.Add("@resp", dbType: DbType.Int32, direction: ParameterDirection.Output);
                parameters.Add("@respMessage", string.Empty, dbType: DbType.String, direction: ParameterDirection.Output);

                _logger.LogInformation("Delete integrator board meeting information in database.");
                await Connection.ExecuteScalarAsync<bool>(query, parameters, commandType: CommandType.StoredProcedure);

                string respMessage = parameters.Get<string>("@respMessage");

                return respMessage;
            }
            else
            {
                _logger.LogInformation("Integrator board meeting data validation failed in database.");
                return validateDeleteIntegratorBoardMeeting;
            }
        }
    }
}
