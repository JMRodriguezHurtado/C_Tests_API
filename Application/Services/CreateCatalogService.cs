using GSUPAXRADARCatalogs.Core.Entities;
using GSUPAXRADARCatalogs.Core.Interfaces;
using GSUPAXRADARCatalogs.Core.Services;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace GSUPAXRADARCatalogs.Application.Services
{
    /// <summary>
    /// CreateCatalogService Class
    /// </summary>
    public class CreateCatalogService
    {
        #region Repository
        private readonly ICreateCatalogRepository _createCatalogRepository;
        private readonly ILogger<CreateCatalogService> _logger;
        private readonly SecurityKeys _securityKeys;
        /// <summary>
        /// CreateCatalogService Constructor
        /// </summary>
        /// <param name="createCatalogRepository"></param>
        /// <param name="logger"></param>
        /// <param name="optionsSecurityKeys"></param>
        public CreateCatalogService(ICreateCatalogRepository createCatalogRepository, ILogger<CreateCatalogService> logger, IOptions<SecurityKeys> optionsSecurityKeys)
        {
            _createCatalogRepository = createCatalogRepository;
            _logger = logger;
            _securityKeys = optionsSecurityKeys.Value;
        }
        #endregion

        /// <summary>
        /// Método que envia la petición de creación de negocio a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="costCenterId"></param>
        /// <param name="businessName"></param>
        /// <param name="businessDescription"></param>
        /// <param name="user"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> CreateBusiness(int costCenterId, string businessName, string businessDescription, string user, bool active)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _createCatalogRepository.CreateBusiness(costCenterId, businessName, businessDescription, user, active);
        }

        /// <summary>
        /// Método que envia la petición de creación del grupo empresarial a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="businessGroupNumber"></param>
        /// <param name="businessGroupDescription"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> CreateBusinessGroup(int businessGroupNumber, string businessGroupDescription, bool active)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _createCatalogRepository.CreateBusinessGroup(businessGroupNumber, businessGroupDescription, active);
        }

        /// <summary>
        /// Método que envia la petición de creación de tipo de negocio a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="businessTypeName"></param>
        /// <param name="registerUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> CreateBusinessType(string businessTypeName, string registerUser, bool active)
        {
            _logger.LogInformation("Send to infrastructure Layer.");
            return await _createCatalogRepository.CreateBusinessType(businessTypeName, registerUser, active);
        }

        /// <summary>
        /// Método que envia la petición de creación de tipo de cliente a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="clientTypeName"></param>
        /// <param name="registerUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> CreateClientType(string clientTypeName, string registerUser, bool active)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _createCatalogRepository.CreateClientType(clientTypeName, registerUser, active);
        }

        /// <summary>
        /// Método que envia la petición de creación de centro de costos a la capa de infraestructura y devuelve la respuesta al controlador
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
            _logger.LogInformation("Send to infrastructure layer.");
            return await _createCatalogRepository.CreateCostCenter(parentCostCenterId, costCenterNumber, registerUser, active, openingDate, closingDate, costCenterDescription, businessGroupId);
        }

        /// <summary>
        /// Método que envia la petición de creación del contacto del cliente a la capa de infraestructura y devuelve la respuesta al controlador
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
            _logger.LogInformation("Send to infrastructure layer.");
            return await _createCatalogRepository.CreateCustomerContact(customerId, customerContactName, phone, email, registerUser, active, clientTypeId);
        }

        /// <summary>
        /// Método que envia la petición de creación del rubro a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="headingName"></param>
        /// <param name="headingOtherSystemId"></param>
        /// <param name="forResearch"></param>
        /// <param name="registerUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> CreateHeading(string headingName, string headingOtherSystemId, bool forResearch, string registerUser, bool active)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _createCatalogRepository.CreateHeading(headingName, headingOtherSystemId, forResearch, registerUser, active);
        }

        /// <summary>
        /// Método que envia la petición de creación de la metodología a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="methodologyName"></param>
        /// <param name="registerUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> CreateMethodology(string methodologyName, string registerUser, bool active)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _createCatalogRepository.CreateMethodology(methodologyName, registerUser, active);
        }

        /// <summary>
        /// Método que envia la petición de creación de gasto contribución utilidad a la capa de infraestructura y devuelve la respuesta al controlador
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
            _logger.LogInformation("Send to infrastructure layer.");
            return await _createCatalogRepository.CreatePercentage(businessId, zoneId, businessTypeId, studyTypeId, grossContribution, spent, contribution, internalClient, externalClientFirstInvoice,
                externalClientSubsequentInvoice, utility, agencyFee, shared, registerUser, active);
        }

        /// <summary>
        /// Método que envia la petición de creación del proceso a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="processName"></param>
        /// <param name="registerUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> CreateProcess(string processName, string registerUser, bool active)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _createCatalogRepository.CreateProcess(processName, registerUser, active);
        }

        /// <summary>
        /// Método que envia la petición de creación del responsable de proyecto a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="employeeKey"></param>
        /// <param name="projectManagerName"></param>
        /// <param name="businessId"></param>
        /// <param name="registerUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> CreateProjectManager(string employeeKey, string projectManagerName, int businessId, string registerUser, bool active)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _createCatalogRepository.CreateProjectManager(employeeKey, projectManagerName, businessId, registerUser, active);
        }

        /// <summary>
        /// Método que envia la petición de creación de la sociedad a la capa de infraestructura y devuelve la respuesta al controlador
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
            _logger.LogInformation("Send to infrastructure Layer.");
            return await _createCatalogRepository.CreateSociety(societyName, rfc, street, innerNumber, outsideNumber, suburb, city, municipality, countryId, stateId, sapNumber, sppiNumber,
                active, registerUser);
        }

        /// <summary>
        /// Método que envia la petición de creación del estatus a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="processId"></param>
        /// <param name="statusName"></param>
        /// <param name="registerUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> CreateStatus(int processId, string statusName, string registerUser, bool active)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _createCatalogRepository.CreateStatus(processId, statusName, registerUser, active);
        }

        /// <summary>
        /// Método que envia la petición de creación del tipo de estudio a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="studyTypeName"></param>
        /// <param name="registerUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> CreateStudyType(string studyTypeName, string registerUser, bool active)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _createCatalogRepository.CreateStudyType(studyTypeName, registerUser, active);
        }

        /// <summary>
        /// Método que envia la petición de creación del usuario a la capa de infraestructura y devuelve la respuesta al controlador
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
            _logger.LogInformation("Send infrastructure layer.");
            return await _createCatalogRepository.CreateUser(userId, userName, email, phone, businessAreaId, roleId, registerUser, userTypeId);
        }

        /// <summary>
        /// Método que envia la petición de creación del tipo de usuario a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="userTypeName"></param>
        /// <param name="registerUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> CreateUserType(string userTypeName, string registerUser, bool active)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _createCatalogRepository.CreateUserType(userTypeName, registerUser, active);
        }

        /// <summary>
        /// Método que envia la petición de creación de la zona a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="zoneName"></param>
        /// <param name="registerUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> CreateZone(string zoneName, string registerUser, bool active)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _createCatalogRepository.CreateZone(zoneName, registerUser, active);
        }

        /// <summary>
        /// Método que envia la petición de creación de integrador junta de consejo a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="businessId"></param>
        /// <param name="integratorBoardMeetingName"></param>
        /// <param name="integratorBoardMeetingDescription"></param>
        /// <param name="user"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> CreateIntegratorBoardMeeting(int businessId, string integratorBoardMeetingName, string integratorBoardMeetingDescription, string user, bool active)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _createCatalogRepository.CreateIntegratorBoardMeeting(businessId, integratorBoardMeetingName, integratorBoardMeetingDescription, user, active);
        }

        /// <summary>
        /// Método para la desencripación del usuario de la aplicación, cadenas cortas
        /// </summary>
        public string DecryptApplicationUser(string userEncrypt)
        {
            DecryptECC decryptECC = new DecryptECC();
            var applicationUserDecrypt = decryptECC.Decrypt(userEncrypt ?? string.Empty, _securityKeys?.ECCIv ?? string.Empty, _securityKeys?.ECCKey ?? string.Empty);

            return applicationUserDecrypt;
        }

        /// <summary>
        /// Método general para encriptar
        /// </summary>
        public string EncryptData(string data)
        {
            EncryptECC encryptECC = new EncryptECC();
            var dataDecrypt = encryptECC.Encrypt(_securityKeys?.ECCKey ?? string.Empty, _securityKeys?.ECCIv ?? string.Empty, data ?? string.Empty);

            return dataDecrypt;
        }
    }
}
