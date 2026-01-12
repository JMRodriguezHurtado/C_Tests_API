using GSUPAXRADARCatalogs.Core.Entities;
using Dapper;
using GSUPAXRADARCatalogs.Core.Interfaces;
using System.Data;

namespace GSUPAXRADARCatalogs.Infraestructure.Data
{
    /// <summary>
    /// QueryCatalogRepository Class
    /// </summary>
    public class QueryCatalogRepository : IQueryCatalogRepository
    {
        #region Conexion
        private readonly IDbConnectionFactory _connectionFactory;

        /// <summary>
        /// QueryCatalogRepository Constructor
        /// </summary>
        /// <param name="connectionFactory"></param>
        public QueryCatalogRepository( IDbConnectionFactory connectionFactory ) {
            _connectionFactory = connectionFactory;
        }

        private IDbConnection Connection => _connectionFactory.CreateConnection( );
        #endregion

        /// <summary>
        /// Método que consulta la información de negocios en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<Business>> GetBusiness( ) {
            var query = "CATALOGOS.ADMSEL_NEGOCIOS_V2";
            using var connection = Connection;
            return await connection.QueryAsync<Business>( query );
        }

        /// <summary>
        /// Método que consulta la información de grupos empresariales en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<BusinessGroup>> GetBusinessGroups( ) {
            var query = "CATALOGOS.ADMSEL_GRUPO_EMPRESARIAL_V2";
            var parameters = new {
                @OPCION = 2,
                @CECO = 0
            };
            using var connection = Connection;
            return await connection.QueryAsync<BusinessGroup>( query, parameters );
        }

        /// <summary>
        /// Método que consulta la información de tipos de negocio en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<BusinessType>> GetBusinessTypes( ) {
            var query = "CATALOGOS.ADMSEL_TIPOS_NEGOCIOS";
            using var connection = Connection;
            return await connection.QueryAsync<BusinessType>( query );
        }

        /// <summary>
        /// Método que consulta la información de tipos de negocio por identificador de negocio en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<BusinessType>> GetBusinessTypes( int businessId ) {
            var query = "CATALOGOS.GRLSEL_TIPOS_NEGOCIO_V2";
            var parameters = new {
                @idNegocio = businessId
            };
            using var connection = Connection;
            return await connection.QueryAsync<BusinessType>( query, parameters );
        }

        /// <summary>
        /// Método que consulta la integración de todos los clientes en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<ClientIntegration>> GetClientsAll()
        {
            var query = "CATALOGOS.GRLSEL_CLIENTES_INTEGRACION";
            using var connection = Connection;
            return await connection.QueryAsync<ClientIntegration>(query);
        }


        /// <summary>
        /// Método que consulta la información de tipos de cliente en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<ClientType>> GetClientTypes( ) {
            var query = "CATALOGOS.GRLSEL_TIPO_CLIENTE";
            using var connection = Connection;
            return await connection.QueryAsync<ClientType>( query );
        }

        /// <summary>
        /// Método que consulta la información de centros de costo en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<CostCenter>> GetCostCenters( ) {
            var query = "CATALOGOS.GRLSEL_CENTRO_COSTOS";
            using var connection = Connection;
            return await connection.QueryAsync<CostCenter>( query );
        }

        /// <summary>
        /// Método que consulta la información de centros de costo por número en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<CostCenter>> GetCostCenters( string costCenterNumber ) {
            var query = "CATALOGOS.ADMSEL_GRUPO_EMPRESARIAL_V2";
            var parameters = new {
                @OPCION = 1,
                @CECO = costCenterNumber
            };
            using var connection = Connection;
            return await connection.QueryAsync<CostCenter>( query, parameters );
        }

        /// <summary>
        /// Método que consulta la información de tipos de moneda en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<CurrencyType>> GetCurrencyTypes()
        {
            var query = "CATALOGOS.ADMSEL_TIPO_MONEDAS";
            using var connection = Connection;
            return await connection.QueryAsync<CurrencyType>(query);
        }

        /// <summary>
        /// Método que consulta la información de contactos de cliente en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<CustomerContact>> GetCustomerContacts( int customerId, int customerTypeId, int contactId ) {
            var query = "CATALOGOS.ADMSEL_CONTACTO_CLIENTE";
            var parameters = new {
                @idCliente = customerId,
                @idTipoCliente = customerTypeId,
                @idContacto = contactId
            };
            using var connection = Connection;
            return await connection.QueryAsync<CustomerContact>( query, parameters );
        }

        /// <summary>
        /// Método que consulta la información de rubros en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<Heading>> GetHeadings( ) {
            var query = "CATALOGOS.ADMSEL_RUBROS_V2";
            using var connection = Connection;
            return await connection.QueryAsync<Heading>( query );
        }

        /// <summary>
        /// Método que consulta la información de metodologías en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<Methodology>> GetMethodologies( ) {
            var query = "CATALOGOS.ADMSEL_METODOLOGIAS";
            using var connection = Connection;
            return await connection.QueryAsync<Methodology>( query );
        }

        /// <summary>
        /// Método que consulta la información de gasto contribución utilidad en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<Percentage>> GetPercentages( ) {
            var query = "CATALOGOS.ADMSEL_PORCENTAJES";
            using var connection = Connection;
            return await connection.QueryAsync<Percentage>( query );
        }

        /// <summary>
        /// Método que consulta la información de procesos en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<Process>> GetProcess( ) {
            var query = "CATALOGOS.ADMSEL_PROCESOS";
            using var connection = Connection;
            return await connection.QueryAsync<Process>( query );
        }

        /// <summary>
        /// Método que consulta la información de responsables de proyectos por identificador de negocio en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<ProjectManager>> GetProjectManagers( int businessId ) {
            var query = "CATALOGOS.GRLSEL_RESPONSABLES_PROYECTOS";
            var parameters = new {
                @idNegocio = businessId
            };
            using var connection = Connection;
            return await connection.QueryAsync<ProjectManager>( query, parameters );
        }

        /// <summary>
        /// Método que consulta la información de responsables de proyectos por identificador, clave de empleado en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<ProjectManager>> GetProjectManagers( int projectManagerId, string employeeKey ) {
            var query = "CATALOGOS.GRLSEL_RESPONSABLES";
            var parameters = new {
                @CLAVE_EMPLEADO = employeeKey,
                @ID_RESPONSABLE = projectManagerId
            };
            using var connection = Connection;
            return await connection.QueryAsync<ProjectManager>( query, parameters );
        }

        /// <summary>
        /// Método que consulta la información de tipos de ahorro y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<SavingsType>> GetSavingsTypes()
        {
            var query = "CATALOGOS.GRLABC_TIPO_AHORRO";
            using var connection = Connection;
            return await connection.QueryAsync<SavingsType>(query);
        }

        /// <summary>
        /// Método que consulta la información de sociedades en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<Society>> GetSocieties( ) {
            var query = "CATALOGOS.ADMSEL_SOCIEDADES";
            using var connection = Connection;
            return await connection.QueryAsync<Society>( query );
        }

        /// <summary>
        /// Método que consulta la información de estatus en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<Status>> GetStatus( ) {
            var query = "CATALOGOS.ADMSEL_ESTATUS";
            using var connection = Connection;
            return await connection.QueryAsync<Status>( query );
        }

        /// <summary>
        /// Método que consulta la información de tipos de estudio por identificador de negocio en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<StudyType>> GetStudyTypes( int businessId ) {
            var query = "CATALOGOS.ADMSEL_TIPOS_ESTUDIO";
            var parameters = new {
                @IDNEGOCIO = businessId
            };
            using var connection = Connection;
            return await connection.QueryAsync<StudyType>( query, parameters );
        }

        /// <summary>
        /// Método que consulta la información de tipos de estudio por identificador de negocio, zona, tipo de negocio en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<StudyType>> GetStudyTypes( int businessId, int zoneId, int businessTypeId ) {
            var query = "CATALOGOS.GRLSEL_TIPOS_ESTUDIO";
            var parameters = new {
                @idNegocio = businessId,
                @idZona = zoneId,
                @idTipoNegocio = businessTypeId
            };
            using var connection = Connection;
            return await connection.QueryAsync<StudyType>( query, parameters );
        }

        /// <summary>
        /// Método que consulta la información de tipo de estudio en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<StudyType>> GetStudyTypes( ) {
            var query = "CATALOGOS.ADMSEL_TIPOS_ESTUDIO";
            using var connection = Connection;
            return await connection.QueryAsync<StudyType>( query );
        }

        /// <summary>
        /// Método que consulta la información de usuarios en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<User>> GetUsers( string? userId ) {
            var query = "CATALOGOS.GRLSEL_CAT_USUARIOS";
            var parameters = new {
                @USUARIO = userId ?? string.Empty
            };
            using var connection = Connection;
            return await connection.QueryAsync<User>( query, parameters );
        }

        /// <summary>
        /// Método que consulta la información de tipos de usuario en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<UserType>> GetUserTypes( ) {
            var query = "CATALOGOS.ADMSEL_USUARIOS_TIPO";
            using var connection = Connection;
            return await connection.QueryAsync<UserType>( query );
        }

        /// <summary>
        /// Método que consulta la información de zonas en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<Zone>> GetZones( ) {
            var query = "CATALOGOS.ADMSEL_ZONAS";
            using var connection = Connection;
            return await connection.QueryAsync<Zone>( query );
        }

        /// <summary>
        /// Método que consulta la información de tipos de facturacion radar
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<BillingType>> GetBillingType()
        {
            var query = "CATALOGOS.ADMSEL_FACTURACION_TIPO";
            using var connection = Connection;
            return await connection.QueryAsync<BillingType>(query);
        }

        /// <summary>
        /// Método que consulta la información de integrador junta de consejo en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<IntegratorBoardMeeting>> GetIntegratorBoardMeeting()
        {
            var query = "CATALOGOS.ADMSEL_INTEGRADOR_JUNTA_CONSEJO";
            using var connection = Connection;
            return await connection.QueryAsync<IntegratorBoardMeeting>(query);
        }

        /// <summary>
        /// Consulta de bitacora de integrador junta de consejo por integrador junta de consejo
        /// </summary>
        /// <param name="integratorBoardMeetingId"></param>
        /// <returns>Returns Response(IntegratorBoardMeetingLog)</returns>
        public async Task<IEnumerable<IntegratorBoardMeetingLog>> GetIntegratorBoardMeetingLogById(int integratorBoardMeetingId)
        {
            using (var connection = Connection)
            {
                var query = "CATALOGOS.GRLSEL_BITACORA_INTEGRADOR_JUNTA_CONSEJO";
                var parameters = new DynamicParameters();

                parameters.Add("@integratorBoardMeetingId", value: integratorBoardMeetingId, dbType: DbType.Int32, direction: ParameterDirection.Input);

                return await connection.QueryAsync<IntegratorBoardMeetingLog>(query, parameters, commandType: CommandType.StoredProcedure);
            }
        }

        /// <summary>
        /// Método que consulta la información de integrador junta de consejo en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <param name="businessId"></param>
        /// <returns>Returns Response(IntegratorBoardMeeting)</returns>
        public async Task<IEnumerable<IntegratorBoardMeeting>> GetIntegratorBoardMeeting(int businessId)
        {
            var query = "CATALOGOS.ADMSEL_NEGOCIO_INTEGRADOR_JUNTA_CONSEJO";
            var parameters = new DynamicParameters();

            parameters.Add("@businessId", value: businessId, dbType: DbType.Int32, direction: ParameterDirection.Input);


            using var connection = Connection;
            return await connection.QueryAsync<IntegratorBoardMeeting>(query, parameters, commandType: CommandType.StoredProcedure);
        }
    }
}
