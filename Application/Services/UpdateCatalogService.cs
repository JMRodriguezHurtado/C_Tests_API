using GSUPAXRADARCatalogs.Core.Entities;
using GSUPAXRADARCatalogs.Core.Interfaces;
using GSUPAXRADARCatalogs.Core.Services;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace GSUPAXRADARCatalogs.Application.Services
{
    /// <summary>
    /// UpdateCatalogService Class
    /// </summary>
    public class UpdateCatalogService
    {
        #region Repository
        private readonly IUpdateCatalogRepository _updateCatalogRepository;
        private readonly ILogger<UpdateCatalogService> _logger;
        private readonly SecurityKeys _securityKeys;

        /// <summary>
        ///  UpdateCatalogService Constructor
        /// </summary>
        /// <param name="updateCatalogRepository"></param>
        /// <param name="logger"></param>
        /// <param name="optionsSecurityKeys"></param>
        public UpdateCatalogService(IUpdateCatalogRepository updateCatalogRepository, ILogger<UpdateCatalogService> logger, IOptions<SecurityKeys> optionsSecurityKeys)
        {
            _updateCatalogRepository = updateCatalogRepository;
            _logger = logger;
            _securityKeys = optionsSecurityKeys.Value;
        }
        #endregion

        /// <summary>
        /// Método que envia la petición de actualización de negocio a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="businessId"></param>
        /// <param name="costCenterId"></param>
        /// <param name="businessName"></param>
        /// <param name="businessDescription"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task<string> UpdateBusiness(int businessId, int costCenterId, string businessName, string businessDescription, string user)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _updateCatalogRepository.UpdateBusiness(businessId, costCenterId, businessName, businessDescription, user);
        }

        /// <summary>
        /// Método que envia la petición de actualización del grupo empresarial a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="businessGroupId"></param>
        /// <param name="businessGroupNumber"></param>
        /// <param name="businessGroupDescription"></param>
        /// <returns></returns>
        public async Task<string> UpdateBusinessGroup(int businessGroupId, int businessGroupNumber, string businessGroupDescription)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _updateCatalogRepository.UpdateBusinessGroup(businessGroupId, businessGroupNumber, businessGroupDescription);
        }

        /// <summary>
        /// Método que envia la petición de actualización de tipo de negocio a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="businessTypeId"></param>
        /// <param name="businessTypeName"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> UpdateBusinessType(int businessTypeId, string businessTypeName, string updateUser)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _updateCatalogRepository.UpdateBusinessType(businessTypeId, businessTypeName, updateUser);
        }

        /// <summary>
        /// Método que envia la petición de actualización de tipo de cliente a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="clientTypeId"></param>
        /// <param name="clientTypeName"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> UpdateClientType(int clientTypeId, string clientTypeName, string updateUser)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _updateCatalogRepository.UpdateClientType(clientTypeId, clientTypeName, updateUser);
        }

        /// <summary>
        /// Método que envia la petición de actualización de centro de costos a la capa de infraestructura y devuelve la respuesta al controlador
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
            _logger.LogInformation("Send to infrastructure layer.");
            return await _updateCatalogRepository.UpdateCostCenter(costCenterId, parentCostCenterId, costCenterNumber, updateUser, openingDate, closingDate, costCenterDescription, businessGroupId);
        }

        /// <summary>
        /// Método que envia la petición de actualización del contacto del cliente a la capa de infraestructura y devuelve la respuesta al controlador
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
            _logger.LogInformation("Send to infrastructure layer.");
            return await _updateCatalogRepository.UpdateCustomerContact(customerContactId, customerId, customerContactName, phone, email, updateUser, clientTypeId);
        }

        /// <summary>
        /// Método que envia la petición de actualización del rubro a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="headingId"></param>
        /// <param name="headingName"></param>
        /// <param name="headingOtherSystemId"></param>
        /// <param name="forResearch"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> UpdateHeading(int headingId, string headingName, string headingOtherSystemId, bool forResearch, string updateUser)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _updateCatalogRepository.UpdateHeading(headingId, headingName, headingOtherSystemId, forResearch, updateUser);
        }

        /// <summary>
        /// Método que envia la petición de actualización de la metodología a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="methodology"></param>
        /// <returns></returns>
        public async Task<string> UpdateMethodology(Methodology methodology)
        {
            var validate = methodology.ValidateUpdate();
            if (string.IsNullOrEmpty(validate))
            {
                _logger.LogInformation("Send to infrastructure layer.");
                await _updateCatalogRepository.UpdateMethodology(methodology.MethodologyId ?? 0, methodology.MethodologyName ?? string.Empty, methodology.UpdateUser ?? string.Empty);
                return string.Empty;
            }
            else
            {
                return validate;
            }
        }

        /// <summary>
        /// Método que envia la petición de actualización de gasto contribución utilidad a la capa de infraestructura y devuelve la respuesta al controlador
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
            _logger.LogInformation("Send to infrastructure layer.");
            return await _updateCatalogRepository.UpdatePercentage(percentageId, businessId, zoneId, businessTypeId, studyTypeId, grossContribution, spent, contribution, internalClient, externalClientFirstInvoice,
               externalClientSubsequentInvoice, utility, agencyFee, shared, updateUser);
        }

        /// <summary>
        /// Método que envia la petición de actualización del proceso a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="processId"></param>
        /// <param name="processName"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> UpdateProcess(int processId, string processName, string updateUser)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _updateCatalogRepository.UpdateProcess(processId, processName, updateUser);
        }

        /// <summary>
        /// Método que envia la petición de actualización del responsable de proyecto a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="projectManagerId"></param>
        /// <param name="employeeKey"></param>
        /// <param name="projectManagerName"></param>
        /// <param name="businessId"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> UpdateProjectManager(int projectManagerId, string employeeKey, string projectManagerName, int businessId, string updateUser)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _updateCatalogRepository.UpdateProjectManager(projectManagerId, employeeKey, projectManagerName, businessId, updateUser);
        }

        /// <summary>
        /// Método que envia la petición de actualización de la sociedad a la capa de infraestructura y devuelve la respuesta al controlador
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
            _logger.LogInformation("Send to infrastructure layer.");
            return await _updateCatalogRepository.UpdateSociety(societyId, societyName, rfc, street, innerNumber, outsideNumber, suburb, city, municipality, countryId, stateId,
                sapNumber, sppiNumber, updateUser);
        }

        /// <summary>
        /// Método que envia la petición de actualización del estatus a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="statusId"></param>
        /// <param name="processId"></param>
        /// <param name="statusName"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> UpdateStatus(int statusId, int processId, string statusName, string updateUser)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _updateCatalogRepository.UpdateStatus(statusId, processId, statusName, updateUser);
        }

        /// <summary>
        /// Método que envia la petición de actualización del tipo de estudio a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="studyTypeId"></param>
        /// <param name="studyTypeName"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> UpdateStudyType(int studyTypeId, string studyTypeName, string updateUser)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _updateCatalogRepository.UpdateStudyType(studyTypeId, studyTypeName, updateUser);
        }

        /// <summary>
        /// Método que envia la petición de actualización del usuario a la capa de infraestructura y devuelve la respuesta al controlador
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
            _logger.LogInformation("Send to infrastructure layer.");
            return await _updateCatalogRepository.UpdateUser(userId, userName, email, phone, businessAreaId, roleId, updateUser, userTypeId);
        }

        /// <summary>
        /// Método que envia la petición de actualización del tipo de usuario a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="userTypeId"></param>
        /// <param name="userTypeName"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> UpdateUserType(int userTypeId, string userTypeName, string updateUser)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _updateCatalogRepository.UpdateUserType(userTypeId, userTypeName, updateUser);
        }

        /// <summary>
        /// Método que envia la petición de actualización de la zona a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="zoneId"></param>
        /// <param name="zoneName"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> UpdateZone(int zoneId, string zoneName, string updateUser)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _updateCatalogRepository.UpdateZone(zoneId, zoneName, updateUser);
        }

        /// <summary>
        /// Método que envia la petición de actualización de la zona a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="businessId"></param>
        /// <param name="integratorBoardMeetingId"></param>
        /// <param name="integratorBoardMeetingName"></param>
        /// <param name="boardMeetingDescription"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> UpdateIntegratorBoardMeeting(int businessId, int integratorBoardMeetingId, string integratorBoardMeetingName,string boardMeetingDescription, string updateUser)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _updateCatalogRepository.UpdateIntegratorBoardMeeting(businessId, integratorBoardMeetingId, integratorBoardMeetingName, boardMeetingDescription, updateUser);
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
