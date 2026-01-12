using AutoMapper;
using GSUPAXRADARCatalogs.Application.DTO;
using GSUPAXRADARCatalogs.Core.Entities;
using GSUPAXRADARCatalogs.Core.Interfaces;
using GSUPAXRADARCatalogs.Core.Services;
using Microsoft.Extensions.Options;

namespace GSUPAXRADARCatalogs.Application.Services
{
    /// <summary>
    /// QueryCatalogService Class
    /// </summary>
    public class QueryCatalogService
    {
        #region Repository
        private readonly IQueryCatalogRepository _queryCatalogRepository;
        private readonly SecurityKeys _securityKeys;
        private readonly IMapper _mapper;

        /// <summary>
        /// QueryCatalogService Constructor
        /// </summary>
        /// <param name="queryCatalogRepository"></param>
        /// <param name="optionsSecurityKeys"></param>
        /// <param name="mapper"></param>
        public QueryCatalogService(IQueryCatalogRepository queryCatalogRepository, IOptions<SecurityKeys> optionsSecurityKeys, IMapper mapper)
        {
            _queryCatalogRepository = queryCatalogRepository;
            _securityKeys = optionsSecurityKeys.Value;
            _mapper = mapper;
        }
        #endregion

        /// <summary>
        /// Método que envia la petición de consulta de negocios a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<BusinessDto>> GetBusiness()
        {
            var businesses = await _queryCatalogRepository.GetBusiness();
            return _mapper.Map<IEnumerable<BusinessDto>>(businesses);
        }

        /// <summary>
        /// Método que envia la petición de consulta de grupos empresariales a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<BusinessGroupDto>> GetBusinessGroups()
        {
            var businesses = await _queryCatalogRepository.GetBusinessGroups();
            return _mapper.Map<IEnumerable<BusinessGroupDto>>(businesses);
        }

        /// <summary>
        /// Método que envia la petición de consulta de tipos de negocio a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<BusinessTypeDto>> GetBusinessTypes()
        {
            var businessTypes = await _queryCatalogRepository.GetBusinessTypes();
            return _mapper.Map<IEnumerable<BusinessTypeDto>>(businessTypes);
        }

        /// <summary>
        /// Método que envia la petición de consulta de tipos de negocio por identificador a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="businessId"></param>
        /// <returns></returns>
        public async Task<IEnumerable<BusinessTypeDto>> GetBusinessTypes(int businessId)
        {
            var businessTypes = await _queryCatalogRepository.GetBusinessTypes(businessId);
            return _mapper.Map<IEnumerable<BusinessTypeDto>>(businessTypes);
        }

        /// <summary>
        /// Método que envia la petición de consulta de todos los clientes a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<ClientIntegrationDto>> GetClientsAll()
        {
            var clientsAll = await _queryCatalogRepository.GetClientsAll();
            return _mapper.Map<IEnumerable<ClientIntegrationDto>>(clientsAll);
        }

        /// <summary>
        /// Método que envia la petición de consulta de tipos de cliente a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<ClientTypeDto>> GetClientTypes()
        {
            var clientTypes = await _queryCatalogRepository.GetClientTypes();
            return _mapper.Map<IEnumerable<ClientTypeDto>>(clientTypes);
        }

        /// <summary>
        /// Método que envia la petición de consulta de centro de costos a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<CostCenterDto>> GetCostCenters()
        {
            var costCenters = await _queryCatalogRepository.GetCostCenters();
            return _mapper.Map<IEnumerable<CostCenterDto>>(costCenters);
        }

        /// <summary>
        /// Método que envia la petición de consulta de centro de costos por nombre a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<CostCenterDto>> GetCostCenters(string costCenterNumber)
        {
            var costCenters = await _queryCatalogRepository.GetCostCenters(costCenterNumber);
            return _mapper.Map<IEnumerable<CostCenterDto>>(costCenters);
        }

        /// <summary>
        /// Método que envia la petición de consulta de tipos de moneda a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<CurrencyTypeDto>> GetCurrencyTypes()
        {
            var currencyTypes = await _queryCatalogRepository.GetCurrencyTypes();
            return _mapper.Map<IEnumerable<CurrencyTypeDto>>(currencyTypes);
        }

        /// <summary>
        /// Método que envia la petición de consulta de contactos de cliente a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="customerId"></param>
        /// <param name="customerTypeId"></param>
        /// <param name="contactId"></param>
        /// <returns></returns>
        public async Task<IEnumerable<CustomerContactDto>> GetCustomerContacts(int customerId, int customerTypeId, int contactId)
        {
            var customerContacts = await _queryCatalogRepository.GetCustomerContacts(customerId, customerTypeId, contactId);
            return _mapper.Map<IEnumerable<CustomerContactDto>>(customerContacts);
        }

        /// <summary>
        /// Método que envia la petición de consulta de rubros a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<HeadingDto>> GetHeadings()
        {
            var headings = await _queryCatalogRepository.GetHeadings();
            return _mapper.Map<IEnumerable<HeadingDto>>(headings);
        }

        /// <summary>
        /// Método que envia la petición de consulta de metodologias a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<MethodologyDto>> GetMethodologies()
        {
            var methodologies = await _queryCatalogRepository.GetMethodologies();
            return _mapper.Map<IEnumerable<MethodologyDto>>(methodologies);
        }

        /// <summary>
        /// Método que envia la petición de consulta de gasto contribución utilidad a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<PercentageDto>> GetPercentages()
        {
            var percentages = await _queryCatalogRepository.GetPercentages();
            return _mapper.Map<IEnumerable<PercentageDto>>(percentages);
        }

        /// <summary>
        /// Método que envia la petición de consulta de procesos a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<ProcessDto>> GetProcess()
        {
            var process = await _queryCatalogRepository.GetProcess();
            return _mapper.Map<IEnumerable<ProcessDto>>(process);
        }

        /// <summary>
        /// Método que envia la petición de consulta de responsables de proyectos a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<ProjectManagerDto>> GetProjectManagers(int businessId)
        {
            var projectManagers = await _queryCatalogRepository.GetProjectManagers(businessId);
            return _mapper.Map<IEnumerable<ProjectManagerDto>>(projectManagers);
        }

        /// <summary>
        /// Método que envia la petición de consulta de responsables de proyectos por identificador, codigo de empleado a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<ProjectManagerDto>> GetProjectManagers(int projectManagerId, string employeeKey)
        {
            var projectManagers = await _queryCatalogRepository.GetProjectManagers(projectManagerId, employeeKey);
            return _mapper.Map<IEnumerable<ProjectManagerDto>>(projectManagers);
        }

        /// <summary>
        /// Método que envia la petición de tipod de ahorro a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<SavingsTypeDto>> GetSavingsTypes()
        {
            var savingsTypes = await _queryCatalogRepository.GetSavingsTypes();
            return _mapper.Map<IEnumerable<SavingsTypeDto>>(savingsTypes);
        }

        /// <summary>
        /// Método que envia la petición de consulta de sociedades a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<SocietyDto>> GetSocieties()
        {
            var societies = await _queryCatalogRepository.GetSocieties();
            return _mapper.Map<IEnumerable<SocietyDto>>(societies);
        }

        /// <summary>
        /// Método que envia la petición de consulta de estatus a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<StatusDto>> GetStatus()
        {
            var status = await _queryCatalogRepository.GetStatus();
            return _mapper.Map<IEnumerable<StatusDto>>(status);
        }

        /// <summary>
        /// Método que envia la petición de consulta de tipos de estudio por identificador de negocio a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<StudyTypeDto>> GetStudyTypes(int businessId)
        {
            var studyTypes = await _queryCatalogRepository.GetStudyTypes(businessId);
            return _mapper.Map<IEnumerable<StudyTypeDto>>(studyTypes);
        }

        /// <summary>
        /// Método que envia la petición de consulta de tipos de estudio por identificador de negocio, zona, tipo negocio a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="businessId"></param>
        /// <param name="zoneId"></param>
        /// <param name="businessTypeId"></param>
        /// <returns></returns>
        public async Task<IEnumerable<StudyTypeDto>> GetStudyTypes(int businessId, int zoneId, int businessTypeId)
        {
            var studyTypes = await _queryCatalogRepository.GetStudyTypes(businessId, zoneId, businessTypeId);
            return _mapper.Map<IEnumerable<StudyTypeDto>>(studyTypes);
        }

        /// <summary>
        /// Método que envia la petición de consulta de usuarios por identificador a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<UserDto>> GetUsers(string? userId)
        {
            var users = await _queryCatalogRepository.GetUsers(userId);
            return _mapper.Map<IEnumerable<UserDto>>(users);
        }

        /// <summary>
        /// Método que envia la petición de consulta de tipos de usuario a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<UserTypeDto>> GetUserTypes()
        {
            var userTypes = await _queryCatalogRepository.GetUserTypes();
            return _mapper.Map<IEnumerable<UserTypeDto>>(userTypes);
        }

        /// <summary>
        /// Método que envia la petición de consulta de zonas a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<ZoneDto>> GetZones()
        {
            var zones = await _queryCatalogRepository.GetZones();
            return _mapper.Map<IEnumerable<ZoneDto>>(zones);
        }

        /// <summary>
        /// Descifrado de userId
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public string DecryptUser(string userId)
        {
            DecryptECC decryptECC = new DecryptECC();

            var userDecrypt = decryptECC.Decrypt(userId, _securityKeys?.ECCIv ?? string.Empty, _securityKeys?.ECCKey ?? string.Empty);

            return userDecrypt;
        }

        /// <summary>
        /// Método que envia la petición de consulta de tipos de facturacion a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<BillingTypeDto>> GetBillingType()
        {
            var billingTypes = await _queryCatalogRepository.GetBillingType();
            return _mapper.Map<IEnumerable<BillingTypeDto>>(billingTypes);
        }

        /// <summary>
        /// Método que envia la petición de consulta de integrador junta de consejo a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<IntegratorBoardMeetingDto>> GetIntegratorBoardMeeting()
        {
            var integratorBoardMeeting = await _queryCatalogRepository.GetIntegratorBoardMeeting();
            return _mapper.Map<IEnumerable<IntegratorBoardMeetingDto>>(integratorBoardMeeting);
        }

        /// <summary>
        /// Método que envia la petición de consulta de la bitacora de integrador junta de consejo a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<IntegratorBoardMeetingLogDto>> GetIntegratorBoardMeetingLogById(int integratorBoardMeetingId)
        {
            var integratorBoardMeetingLog = await _queryCatalogRepository.GetIntegratorBoardMeetingLogById(integratorBoardMeetingId);
            return _mapper.Map<IEnumerable<IntegratorBoardMeetingLogDto>>(integratorBoardMeetingLog);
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

        /// <summary>
        /// Método que envia la petición de consulta de integrador junta de consejo a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<IntegratorBoardMeetingDto>> GetIntegratorBoardMeeting(int businessId)
        {
            var integratorBoardMeeting = await _queryCatalogRepository.GetIntegratorBoardMeeting(businessId);
            return _mapper.Map<IEnumerable<IntegratorBoardMeetingDto>>(integratorBoardMeeting);
        }
    }
}
