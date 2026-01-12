using GSUPAXRADARCatalogs.Core.Entities;
using GSUPAXRADARCatalogs.Core.Interfaces;
using GSUPAXRADARCatalogs.Core.Services;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace GSUPAXRADARCatalogs.Application.Services
{
    /// <summary>
    /// DeleteCatalogService Class
    /// </summary>
    public class DeleteCatalogService
    {
        #region Repository
        private readonly IDeleteCatalogRepository _deleteCatalogRepository;
        private readonly ILogger<DeleteCatalogService> _logger;
        private readonly SecurityKeys _securityKeys;

        /// <summary>
        /// DeleteCatalogService Constructor
        /// </summary>
        /// <param name="deleteCatalogRepository"></param>
        /// <param name="logger"></param>
        /// <param name="optionsSecurityKeys"></param>
        public DeleteCatalogService(IDeleteCatalogRepository deleteCatalogRepository, ILogger<DeleteCatalogService> logger, IOptions<SecurityKeys> optionsSecurityKeys)
        {
            _deleteCatalogRepository = deleteCatalogRepository;
            _logger = logger;
            _securityKeys = optionsSecurityKeys.Value;
        }
        #endregion

        /// <summary>
        /// Método que envia la petición de la baja de negocio a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="businessId"></param>
        /// <param name="user"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> DeleteBusiness(int businessId, string user, bool active)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _deleteCatalogRepository.DeleteBusiness(businessId, user, active);
        }

        /// <summary>
        /// Método que envia la petición de la baja del grupo empresarial a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="businessGroupId"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> DeleteBusinessGroup(int businessGroupId, bool active)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _deleteCatalogRepository.DeleteBusinessGroup(businessGroupId, active);
        }

        /// <summary>
        /// Método que envia la petición de la baja de tipo de negocio a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="businessTypeId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> DeleteBusinessType(int businessTypeId, string updateUser, bool active)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _deleteCatalogRepository.DeleteBusinessType(businessTypeId, updateUser, active);
        }

        /// <summary>
        /// Método que envia la petición de la baja de tipo de cliente a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="clientTypeId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> DeleteClientType(int clientTypeId, string updateUser, bool active)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _deleteCatalogRepository.DeleteClientType(clientTypeId, updateUser, active);
        }


        /// <summary>
        /// Método que envia la petición de la baja de centro de costos a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="costCenterId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> DeleteCostCenter(int costCenterId, string updateUser, bool active)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _deleteCatalogRepository.DeleteCostCenter(costCenterId, updateUser, active);
        }

        /// <summary>
        /// Método que envia la petición de la baja del contacto del cliente a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="customerContactId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> DeleteCustomerContact(int customerContactId, string updateUser, bool active)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _deleteCatalogRepository.DeleteCustomerContact(customerContactId, updateUser, active);
        }

        /// <summary>
        /// Método que envia la petición de la baja del rubro a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="headingId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> DeleteHeading(int headingId, string updateUser, bool active)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _deleteCatalogRepository.DeleteHeading(headingId, updateUser, active);

        }

        /// <summary>
        /// Método que envia la petición de la baja de la metodología a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="methodologyId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> DeleteMethodology(int methodologyId, string updateUser, bool active)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _deleteCatalogRepository.DeleteMethodology(methodologyId, updateUser, active);
        }

        /// <summary>
        /// Método que envia la petición de la baja de gasto contribución utilidad a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="percentageId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> DeletePercentage(int percentageId, string updateUser, bool active)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _deleteCatalogRepository.DeletePercentage(percentageId, updateUser, active);
        }

        /// <summary>
        /// Método que envia la petición de la baja del proceso a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="processId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> DeleteProcess(int processId, string updateUser, bool active)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _deleteCatalogRepository.DeleteProcess(processId, updateUser, active);
        }

        /// <summary>
        /// Método que envia la petición de la baja del responsable de proyecto a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="projectManagerId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> DeleteProjectManager(int projectManagerId, string updateUser, bool active)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _deleteCatalogRepository.DeleteProjectManager(projectManagerId, updateUser, active);
        }

        /// <summary>
        /// Método que envia la petición de la baja de la sociedad a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="societyId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> DeleteSociety(int societyId, string updateUser, bool active)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _deleteCatalogRepository.DeleteSociety(societyId, updateUser, active);
        }

        /// <summary>
        /// Método que envia la petición de la baja del estatus a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="statusId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> DeleteStatus(int statusId, string updateUser, bool active)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _deleteCatalogRepository.DeleteStatus(statusId, updateUser, active);
        }

        /// <summary>
        /// Método que envia la petición de la baja del tipo de estudio a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="studyTypeId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> DeleteStudyType(int studyTypeId, string updateUser, bool active)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _deleteCatalogRepository.DeleteStudyType(studyTypeId, updateUser, active);
        }

        /// <summary>
        /// Método que envia la petición de la baja del usuario a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> DeleteUser(string userId, string updateUser)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _deleteCatalogRepository.DeleteUser(userId, updateUser);
        }

        /// <summary>
        /// Método que envia la petición de la baja del tipo de usuario a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="userTypeId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public async Task<string> DeleteUserType(int userTypeId, string updateUser, bool active)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _deleteCatalogRepository.DeleteUserType(userTypeId, updateUser, active);
        }

        /// <summary>
        /// Método que envia la petición de la baja de la zona a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="zone"></param>
        /// <returns></returns>
        public async Task<string> DeleteZone(Zone zone)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _deleteCatalogRepository.DeleteZone(zone.ZoneId ?? 0, zone.UpdateUser ?? string.Empty, zone.Active ?? true);
        }

        /// <summary>
        /// Método que envia la petición de la baja de integrador junta de consejo a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="integratorBoardMeeting"></param>
        /// <returns></returns>
        public async Task<string> DeleteIntegratorBoardMeeting(IntegratorBoardMeeting integratorBoardMeeting)
        {
            _logger.LogInformation("Send to infrastructure layer.");
            return await _deleteCatalogRepository.DeleteIntegratorBoardMeeting(integratorBoardMeeting.integratorBoardMeetingId ?? 0, integratorBoardMeeting.user ?? string.Empty, integratorBoardMeeting.active ?? true);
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
