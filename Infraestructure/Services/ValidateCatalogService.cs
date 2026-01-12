using GSUPAXRADARCatalogs.Application.Services;
using GSUPAXRADARCatalogs.Core.Entities;
using GSUPAXRADARCatalogs.Core.Interfaces;
using GSUPAXRADARCatalogs.Infraestructure.Data;
using System.Net.Sockets;

namespace GSUPAXRADARCatalogs.Infraestructure.Services
{
    /// <summary>
    /// ValidateCatalogService Class
    /// </summary>
    public class ValidateCatalogService
    {
        private readonly IQueryCatalogRepository _queryCatalogRepository;
        private readonly ILogger<ValidateCatalogService> _logger;
        /// <summary>
        /// ValidateCatalogService Constructor
        /// </summary>
        /// <param name="queryCatalogRepository"></param>
        /// <param name="logger"></param>
        public ValidateCatalogService(IQueryCatalogRepository queryCatalogRepository, ILogger<ValidateCatalogService> logger)
        {
            _queryCatalogRepository = queryCatalogRepository;
            _logger = logger;
        }

        /// <summary>
        /// Metodo de validación de información en base de datos para creación de negocio
        /// </summary>
        /// <param name="costCenterId"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task<string> ValidateCreateBusiness(int costCenterId, string user)
        {
            var costCenters = await _queryCatalogRepository.GetCostCenters();
            if (!costCenters.Any(x => x.CostCenterId == costCenterId))
            {
                return "El id del centro de costos no existe, favor de validar la información.";
            }
            var users = await _queryCatalogRepository.GetUsers(user);
            if (!users.Any())
            {
                return "El usuario no existe, favor de validar la información.";
            }
            return string.Empty;
        }

        /// <summary>
        /// Método de validación de información en base de datos para creación de negocio
        /// </summary>
        /// <param name="costCenterId"></param>
        /// <param name="user"></param>
        /// <param name="businessId"></param>
        /// <returns></returns>
        public async Task<string> ValidateUpdateBusiness(int costCenterId, string user, int businessId)
        {
            _logger.LogInformation("Validation of create business data in database.");
            await ValidateCreateBusiness(costCenterId, user);

            _logger.LogInformation("Validation of delete business data in database.");
            await ValidateDeleteBusiness(businessId);

            return string.Empty;
        }

        /// <summary>
        /// Método de validación de información en base de datos para la baja del negocio
        /// </summary>
        /// <param name="businessId"></param>
        /// <returns></returns>
        public async Task<string> ValidateDeleteBusiness(int businessId)
        {
            var costCenters = await _queryCatalogRepository.GetBusiness();
            if (!costCenters.Any(x => x.BusinessId == businessId))
            {
                return "El id del negocio no existe, favor de validar la información.";
            }
            return string.Empty;
        }

        /// <summary>
        /// Método de validación de información en base de datos para creación de la sociedad
        /// </summary>
        /// <param name="registerUser"></param>
        /// <returns></returns>
        public async Task<string> ValidateCreateSociety(string registerUser)
        {
            var users = await _queryCatalogRepository.GetUsers(registerUser);
            if (!users.Any())
            {
                return "El usuario no existe, favor de validar la información.";
            }
            return string.Empty;
        }

        /// <summary>
        /// Método de validación de información en base de datos para la actualización de la sociedad
        /// </summary>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> ValidateUpdateSociety(string updateUser)
        {
            var users = await _queryCatalogRepository.GetUsers(updateUser);
            if (!users.Any())
            {
                return "El usuario no existe, favor de validar la información.";
            }
            return string.Empty;
        }

        /// <summary>
        /// Método de validación de información en base de datos para la actualización de la sociedad
        /// </summary>
        /// <param name="societyId"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> ValidateDeleteSociety(int societyId, string updateUser)
        {
            var users = await _queryCatalogRepository.GetUsers(updateUser);
            if (!users.Any())
            {
                return "El usuario no existe, favor de validar la información.";
            }
            var societies = await _queryCatalogRepository.GetSocieties();
            if (!societies.Any(x => x.SocietyId == societyId))
            {
                return "El id de la sociedad no existe, favor de validar la información.";
            }
            return string.Empty;
        }

        /// <summary>
        /// Método de validación de información en base de datos para la creación del rubro
        /// </summary>
        /// <param name="updateDate"></param>
        /// <returns></returns>
        public async Task<string> ValidateCreateHeading(string updateDate)
        {
            var users = await _queryCatalogRepository.GetUsers(updateDate);
            if (!users.Any())
            {
                return "El usuario no existe, favor de validar la información.";
            }
            return string.Empty;
        }

        /// <summary>
        /// Método de validación de información en base de datos para la actualización y baja del rubro
        /// </summary>
        /// <param name="headingId"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> ValidateHeading(int headingId, string updateUser)
        {
            var headings = await _queryCatalogRepository.GetHeadings();
            if (!headings.Any(x => x.HeadingId == headingId))
            {
                return "El id del rubro no existe, favor de validar la información.";
            }
            var users = await _queryCatalogRepository.GetUsers(updateUser);
            if (!users.Any())
            {
                return "El usuario no existe, favor de validar la información.";
            }
            return string.Empty;
        }


        /// <summary>
        /// Método de validación de información en base de datos para la creación de gasto contribución utilidad
        /// </summary>
        /// <param name="businessId"></param>
        /// <param name="zoneId"></param>
        /// <param name="businessTypeId"></param>
        /// <param name="studyTypeId"></param>
        /// <param name="registerUser"></param>
        /// <returns></returns>
        public async Task<string> ValidateCreatePercentage(int businessId, int zoneId, int businessTypeId, int studyTypeId, string registerUser) {
            var costCenters = await _queryCatalogRepository.GetBusiness();
            if (!costCenters.Any(x => x.BusinessId == businessId)) {
                return "El id del negocio no existe, favor de validar la información.";
            }
            var zones = await _queryCatalogRepository.GetZones();
            if (!zones.Any(x => x.ZoneId == zoneId)) {
                return "El id de la zona no existe, favor de validar la información.";
            }
            var businessTypes = await _queryCatalogRepository.GetBusinessTypes(businessTypeId);
            if (!businessTypes.Any(x => x.BusinessTypeId == businessTypeId)) {
                return "El id de tipo de negocio no existe, favor de validar la información.";
            }
            var studyTypes = await _queryCatalogRepository.GetStudyTypes(studyTypeId);
            if (!studyTypes.Any(x => x.StudyTypeId == studyTypeId)) {
                return "El id de tipo de estudio no existe, favor de validar la información.";
            }
            var users = await _queryCatalogRepository.GetUsers(registerUser);
            if (!users.Any()) {
                return "El usuario no existe, favor de validar la información.";
            }
            return string.Empty;
        }

        /// <summary>
        /// Método de validación de información en base de datos para la actualización de gasto contribución utilidad
        /// </summary>
        /// <param name="percentageId"></param>
        /// <param name="businessId"></param>
        /// <param name="zoneId"></param>
        /// <param name="businessTypeId"></param>
        /// <param name="studyTypeId"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> ValidateUpdatePercentage(int percentageId, int businessId, int zoneId, int businessTypeId, int studyTypeId, string updateUser) {
            var percentages = await _queryCatalogRepository.GetPercentages();
            if (!percentages.Any(x => x.PercentageId == percentageId)) {
                return "El id del porcentaje no existe, favor de validar la información.";
            }
            var costCenters = await _queryCatalogRepository.GetBusiness();
            if (!costCenters.Any(x => x.BusinessId == businessId)) {
                return "El id del negocio no existe, favor de validar la información.";
            }
            var zones = await _queryCatalogRepository.GetZones();
            if (!zones.Any(x => x.ZoneId == zoneId)) {
                return "El id de la zona no existe, favor de validar la información.";
            }
            var businessTypes = await _queryCatalogRepository.GetBusinessTypes(businessTypeId);
            if (!businessTypes.Any(x => x.BusinessTypeId == businessTypeId)) {
                return "El id de tipo de negocio no existe, favor de validar la información.";
            }
            var studyTypes = await _queryCatalogRepository.GetStudyTypes(studyTypeId);
            if (!studyTypes.Any(x => x.StudyTypeId == studyTypeId)) {
                return "El id de tipo de estudio no existe, favor de validar la información.";
            }
            var users = await _queryCatalogRepository.GetUsers(updateUser);
            if (!users.Any()) {
                return "El usuario no existe, favor de validar la información.";
            }
            return string.Empty;
        }

        /// <summary>
        /// Método de validación de información en base de datos para la baja de gasto contribución utilidad
        /// </summary>
        /// <param name="percentageId"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> ValidateDeletePercentage(int percentageId, string updateUser) {
            var percentages = await _queryCatalogRepository.GetPercentages();
            if (!percentages.Any(x => x.PercentageId == percentageId)) {
                return "El id del porcentaje no existe, favor de validar la información.";
            }
            var users = await _queryCatalogRepository.GetUsers(updateUser);
            if (!users.Any()) {
                return "El usuario no existe, favor de validar la información.";
            }
            return string.Empty;
        }

        /// <summary>
        /// Método de validación de información en base de datos para la creación del tipo de cliente
        /// </summary>
        /// <param name="registerUser"></param>
        /// <returns></returns>
        public async Task<string> ValidateCreateClientType(string registerUser) {
            var users = await _queryCatalogRepository.GetUsers(registerUser);
            if (!users.Any()) {
                return "El usuario no existe, favor de validar la información.";
            }
            return string.Empty;
        }

        /// <summary>
        /// Método de validación de información en base de datos para la actualización y baja del tipo de cliente
        /// </summary>
        /// <param name="clientTypeId"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> ValidateClientType(int clientTypeId, string updateUser) {
            var clientTypes = await _queryCatalogRepository.GetClientTypes();
            if (!clientTypes.Any(x => x.ClientTypeId == clientTypeId)) {
                return "El id del tipo de cliente no existe, favor de validar la información.";
            }
            var users = await _queryCatalogRepository.GetUsers(updateUser);
            if (!users.Any()) {
                return "El usuario no existe, favor de validar la información.";
            }
            return string.Empty;
        }

        /// <summary>
        /// Método de validación de información en base de datos para la creación del centro de costos
        /// </summary>
        /// <param name="parentCostCenterId"></param>
        /// <param name="registerUser"></param>
        /// <returns></returns>
        public async Task<string> ValidateCreateCostCenter(int parentCostCenterId, string registerUser) {
            var costCenters = await _queryCatalogRepository.GetCostCenters();
            if (!costCenters.Any(x => x.CostCenterId == parentCostCenterId)) {
                return "El id del centro de costos padre no existe, favor de validar la información.";
            }
            var businessGroups = await _queryCatalogRepository.GetBusinessGroups();
            if (!businessGroups.Any(x => x.BusinessGroupId == parentCostCenterId)) {
                return "El id del grupo empresarial no existe, favor de validar la información.";
            }
            var users = await _queryCatalogRepository.GetUsers(registerUser);
            if (!users.Any()) {
                return "El usuario no existe, favor de validar la información.";
            }
            return string.Empty;
        }

        /// <summary>
        /// Método de validación de información en base de datos para la actualización del centro de costos
        /// </summary>
        /// <param name="costCenterId"></param>
        /// <param name="parentCostCenterId"></param>
        /// <param name="businessGroupId"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> ValidateUpdateCostCenter(int costCenterId, int parentCostCenterId, int businessGroupId, string updateUser) {
            var costCenters = await _queryCatalogRepository.GetCostCenters();
            if (!costCenters.Any(x => x.CostCenterId == costCenterId)) {
                return "El id del centro de costos no existe, favor de validar la información.";
            }
            var parentCostCenters = await _queryCatalogRepository.GetCostCenters();
            if (!parentCostCenters.Any(x => x.CostCenterId == parentCostCenterId)) {
                return "El id del centro de costos padre no existe, favor de validar la información.";
            }
            var businessGroups = await _queryCatalogRepository.GetBusinessGroups();
            if (!businessGroups.Any(x => x.BusinessGroupId == businessGroupId)) {
                return "El id del grupo empresarial no existe, favor de validar la información.";
            }
            var users = await _queryCatalogRepository.GetUsers(updateUser);
            if (!users.Any()) {
                return "El usuario no existe, favor de validar la información.";
            }
            return string.Empty;
        }


        /// <summary>
        /// Método de validación de información en base de datos para la baja del centro de costos
        /// </summary>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> ValidateDeleteCostCenter(string updateUser) {
            var users = await _queryCatalogRepository.GetUsers(updateUser);
            if (!users.Any()) {
                return "El usuario no existe, favor de validar la información.";
            }
            return string.Empty;
        }

        /// <summary>
        /// Método de validación de información en base de datos para la creación del estatus
        /// </summary>
        /// <param name="processId"></param>
        /// <param name="registerUser"></param>
        /// <returns></returns>
        public async Task<string> ValidateCreateStatus(int processId, string registerUser) {
            var process = await _queryCatalogRepository.GetProcess();
            if (!process.Any(x => x.ProcessId == processId)) {
                return "El id del proceso no existe, favor de validar la información.";
            }
            var users = await _queryCatalogRepository.GetUsers(registerUser);
            if (!users.Any()) {
                return "El usuario no existe, favor de validar la información.";
            }
            return string.Empty;
        }

        /// <summary>
        /// Método de validación de información en base de datos para la actualización del estatus
        /// </summary>
        /// <param name="statusId"></param>
        /// <param name="processId"></param>
        /// <param name="registerUser"></param>
        /// <returns></returns>
        public async Task<string> ValidateUpdateStatus(int statusId, int processId, string registerUser) {
            var statuses = await _queryCatalogRepository.GetStatus();
            if (!statuses.Any(x => x.StatusId == statusId)) {
                return "El id del estatus no existe, favor de validar la información.";
            }
            var process = await _queryCatalogRepository.GetProcess();
            if (!process.Any(x => x.ProcessId == processId)) {
                return "El id del proceso no existe, favor de validar la información.";
            }
            var users = await _queryCatalogRepository.GetUsers(registerUser);
            if (!users.Any()) {
                return "El usuario no existe, favor de validar la información.";
            }
            return string.Empty;
        }

        /// <summary>
        /// Método de validación de información en base de datos para la baja del estatus
        /// </summary>
        /// <param name="registerUser"></param>
        /// <returns></returns>
        public async Task<string> ValidateDeleteStatus(string registerUser) {
            var users = await _queryCatalogRepository.GetUsers(registerUser);
            if (!users.Any()) {
                return "El usuario no existe, favor de validar la información.";
            }
            return string.Empty;
        }

        /// <summary>
        /// Método de validación de información en base de datos para la creación de la metodología
        /// </summary>
        /// <param name="registerUser"></param>
        /// <returns></returns>
        public async Task<string> ValidateCreateMethodology(string registerUser) {
            var users = await _queryCatalogRepository.GetUsers(registerUser);
            if (!users.Any()) {
                return "El usuario no existe, favor de validar la información.";
            }
            return string.Empty;
        }

        /// <summary>
        /// Método de validación de información en base de datos para la actualización y baja de la metodología
        /// </summary>
        /// <param name="methodologyId"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> ValidateMethodology(int methodologyId, string updateUser) {
            var methodologies = await _queryCatalogRepository.GetMethodologies();
            if (!methodologies.Any(x => x.MethodologyId == methodologyId)) {
                return "El id de la metodologia no existe, favor de validar la información.";
            }
            var users = await _queryCatalogRepository.GetUsers(updateUser);
            if (!users.Any()) {
                return "El usuario no existe, favor de validar la información.";
            }
            return string.Empty;
        }

        /// <summary>
        /// Método de validación de información en base de datos para la creación de la zona
        /// </summary>
        /// <param name="registerUser"></param>
        /// <returns></returns>
        public async Task<string> ValidateCreateZone(string registerUser) {
            var users = await _queryCatalogRepository.GetUsers(registerUser);
            if (!users.Any()) {
                return "El usuario no existe, favor de validar la información.";
            }
            return string.Empty;
        }

        /// <summary>
        /// Método de validación de información en base de datos para la actualización y baja de la zona
        /// </summary>
        /// <param name="zoneId"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> ValidateZone(int zoneId, string updateUser) {
            var zones = await _queryCatalogRepository.GetZones();
            if (!zones.Any(x => x.ZoneId == zoneId)) {
                return "El id de la zona no existe, favor de validar la información.";
            }
            var users = await _queryCatalogRepository.GetUsers(updateUser);
            if (!users.Any()) {
                return "El usuario no existe, favor de validar la información.";
            }
            return string.Empty;
        }


        /// <summary>
        /// Método de validación de información en base de datos para la creación del tipo de negocio
        /// </summary>
        /// <param name="registerUser"></param>
        /// <returns></returns>
        public async Task<string> ValidateCreateBusinessType(string registerUser) {
            var users = await _queryCatalogRepository.GetUsers(registerUser);
            if (!users.Any()) {
                return "El usuario no existe, favor de validar la información.";
            }
            return string.Empty;
        }

        /// <summary>
        /// Método de validación de información en base de datos para la actualización y baja del tipo de negocio
        /// </summary>
        /// <param name="businessTypeId"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> ValidateBusinessType(int businessTypeId, string updateUser) {
            var businessTypes = await _queryCatalogRepository.GetBusinessTypes();
            if (!businessTypes.Any(x => x.BusinessTypeId == businessTypeId)) {
                return "El id del tipo de negocio no existe, favor de validar la información.";
            }
            var users = await _queryCatalogRepository.GetUsers(updateUser);
            if (!users.Any()) {
                return "El usuario no existe, favor de validar la información.";
            }
            return string.Empty;
        }

        /// <summary>
        /// Método de validación de información en base de datos para la creación del contacto del cliente
        /// </summary>
        /// <param name="clientTypeId"></param>
        /// <param name="registerUser"></param>
        /// <returns></returns>
        public async Task<string> ValidateCreateCustomerContact(int clientTypeId, string registerUser) {
            var clientTypes = await _queryCatalogRepository.GetClientTypes();
            if (!clientTypes.Any(x => x.ClientTypeId == clientTypeId)) {
                return "El id del tipo de cliente no existe, favor de validar la información.";
            }
            var users = await _queryCatalogRepository.GetUsers(registerUser);
            if (!users.Any()) {
                return "El usuario no existe, favor de validar la información.";
            }
            return string.Empty;
        }

        /// <summary>
        /// Método de validación de información en base de datos para la actualización y baja del contacto del cliente
        /// </summary>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> ValidateCustomerContact(string updateUser) {
            var users = await _queryCatalogRepository.GetUsers(updateUser);
            if (!users.Any()) {
                return "El usuario no existe, favor de validar la información.";
            }
            return string.Empty;
        }

        /// <summary>
        /// Método de validación de información en base de datos para la creación del usuario
        /// </summary>
        /// <param name="userTypeId"></param>
        /// <param name="registerUser"></param>
        /// <returns></returns>
        public async Task<string> ValidateCreateUser(int userTypeId, string registerUser) {
            var userTypes = await _queryCatalogRepository.GetUserTypes();
            if (!userTypes.Any(x => x.UserTypeId == userTypeId)) {
                return "El id del tipo de usuario no existe, favor de validar la información.";
            }
            var users = await _queryCatalogRepository.GetUsers(registerUser);
            if (!users.Any()) {
                return "El usuario creación no existe, favor de validar la información.";
            }
            return string.Empty;
        }

        /// <summary>
        /// Método de validación de información en base de datos para la actualización del usuario
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="userTypeId"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> ValidateUpdateUser(string userId, int userTypeId, string updateUser) {
            var usersn = await _queryCatalogRepository.GetUsers(userId);
            if (!usersn.Any(x => x.UserId == userId)) {
                return "El usuario no existe, favor de validar la información.";
            }
            var userTypes = await _queryCatalogRepository.GetUserTypes();
            if (!userTypes.Any(x => x.UserTypeId == userTypeId)) {
                return "El id del tipo de usuario no existe, favor de validar la información.";
            }
            var users = await _queryCatalogRepository.GetUsers(updateUser);
            if (!users.Any()) {
                return "El usuario modificación no existe, favor de validar la información.";
            }
            return string.Empty;
        }

        /// <summary>
        /// Método de validación de información en base de datos para la baja del usuario
        /// </summary>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> ValidateDeleteUser(string updateUser) {
            var users = await _queryCatalogRepository.GetUsers(updateUser);
            if (!users.Any()) {
                return "El usuario modificación no existe, favor de validar la información.";
            }
            return string.Empty;
        }

        /// <summary>
        /// Método de validación de información en base de datos para la creación del proceso
        /// </summary>
        /// <param name="registerUser"></param>
        /// <returns></returns>
        public async Task<string> ValidateCreateProcess(string registerUser) {
            var users = await _queryCatalogRepository.GetUsers(registerUser);
            if (!users.Any()) {
                return "El usuario no existe, favor de validar la información.";
            }
            return string.Empty;
        }

        /// <summary>
        /// Método de validación de información en base de datos para la actualización y baja del proceso
        /// </summary>
        /// <param name="processId"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> ValidateProcess(int processId, string updateUser) {
            var processes = await _queryCatalogRepository.GetProcess();
            if (!processes.Any(x => x.ProcessId == processId)) {
                return "El id del proceso no existe, favor de validar la información.";
            }
            var users = await _queryCatalogRepository.GetUsers(updateUser);
            if (!users.Any()) {
                return "El usuario no existe, favor de validar la información.";
            }
            return string.Empty;
        }

        /// <summary>
        /// Método de validación de información en base de datos para la creación del tipo de estudio
        /// </summary>
        /// <param name="registerUser"></param>
        /// <returns></returns>
        public async Task<string> ValidateCreateStudyType(string registerUser) {
            var users = await _queryCatalogRepository.GetUsers(registerUser);
            if (!users.Any()) {
                return "El usuario no existe, favor de validar la información.";
            }
            return string.Empty;
        }

        /// <summary>
        /// Método de validación de información en base de datos para la creación del tipo de estudio
        /// </summary>
        /// <param name="studyTypeId"></param>
        /// <param name="updateUser"></param> 
        /// <returns></returns>
        public async Task<string> ValidateStudyType(int studyTypeId, string updateUser) {
            var studyTypes = await _queryCatalogRepository.GetStudyTypes();
            if (!studyTypes.Any(x => x.StudyTypeId == studyTypeId)) {
                return "El id del tipo de estudio no existe, favor de validar la información.";
            }
            var users = await _queryCatalogRepository.GetUsers(updateUser);
            if (!users.Any()) {
                return "El usuario no existe, favor de validar la información.";
            }
            return string.Empty;
        }

        /// <summary>
        /// Método de validación de información en base de datos para la creación del tipo de usuario
        /// </summary>
        /// <param name="registerUser"></param>
        /// <returns></returns>
        public async Task<string> ValidateCreateUserType(string registerUser) {
            var users = await _queryCatalogRepository.GetUsers(registerUser);
            if (!users.Any()) {
                return "El usuario no existe, favor de validar la información.";
            }
            return string.Empty;
        }

        /// <summary>
        /// Método de validación de información en base de datos para la actualización y baja del tipo de usuario
        /// </summary>
        /// <param name="userTypeId"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> ValidateUserType(int userTypeId, string updateUser) {
            var userTypes = await _queryCatalogRepository.GetUserTypes();
            if (!userTypes.Any(x => x.UserTypeId == userTypeId)) {
                return "El id del tipo de usuario no existe, favor de validar la información.";
            }
            var users = await _queryCatalogRepository.GetUsers(updateUser);
            if (!users.Any()) {
                return "El usuario no existe, favor de validar la información.";
            }
            return string.Empty;
        }

        /// <summary>
        /// Método de validación de información en base de datos para la creación, actualización y baja del grupo empresarial
        /// </summary>
        /// <param name="businessGroupId"></param>
        /// <returns></returns>
        public async Task<string> ValidateBusinessGroup(int businessGroupId) {
            var businessGroups = await _queryCatalogRepository.GetBusinessGroups();
            if (!businessGroups.Any(x => x.BusinessGroupId == businessGroupId)) {
                return "El id del grupo empresarial no existe, favor de validar la información.";
            }
            return string.Empty;
        }

        /// <summary>
        /// Método de validación de información en base de datos para la creación del responsable de proyecto
        /// </summary>
        /// <param name="businessId"></param>
        /// <param name="registerUser"></param>
        /// <returns></returns>
        public async Task<string> ValidateCreateProjectManager(int businessId, string registerUser) {
            var business = await _queryCatalogRepository.GetBusiness();
            if (!business.Any(x => x.BusinessId == businessId)) {
                return "El id del negocio no existe, favor de validar la información.";
            }
            var users = await _queryCatalogRepository.GetUsers(registerUser);
            if (!users.Any()) {
                return "El usuario no existe, favor de validar la información.";
            }
            return string.Empty;
        }

        /// <summary>
        /// Método de validación de información en base de datos para la actualización del responsable de proyecto
        /// </summary>
        /// <param name="projectManagerId"></param>
        /// <param name="businessId"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> ValidateUpdateProjectManager(int projectManagerId, int businessId, string updateUser) {
            var projectManagers = await _queryCatalogRepository.GetProjectManagers(0, "0");
            if (!projectManagers.Any(x => x.ProjectManagerId == projectManagerId)) {
                return "El id del responsable del proyecto no existe, favor de validar la información.";
            }
            var business = await _queryCatalogRepository.GetBusiness();
            if (!business.Any(x => x.BusinessId == businessId)) {
                return "El id del negocio no existe, favor de validar la información.";
            }
            var users = await _queryCatalogRepository.GetUsers(updateUser);
            if (!users.Any()) {
                return "El usuario no existe, favor de validar la información.";
            }
            return string.Empty;
        }

        /// <summary>
        /// Método de validación de información en base de datos para la baja del responsable de proyecto
        /// </summary>
        /// <param name="projectManagerId"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        public async Task<string> ValidateDeleteProjectManager(int projectManagerId, string updateUser) {
            var projectManagers = await _queryCatalogRepository.GetProjectManagers(0, "0");
            if (!projectManagers.Any(x => x.ProjectManagerId == projectManagerId)) {
                return "El id del responsable del proyecto no existe, favor de validar la información.";
            }
            var users = await _queryCatalogRepository.GetUsers(updateUser);
            if (!users.Any()) {
                return "El usuario no existe, favor de validar la información.";
            }
            return string.Empty;
        }

        /// <summary>
        /// Metodo de validación de información en base de datos para creación de junta de consejo
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task<string> ValidateCreateIntegratorBoardMeeting(string user)
        {
            var users = await _queryCatalogRepository.GetUsers(user);
            if (!users.Any())
            {
                return "El usuario no existe, favor de validar la información.";
            }
            return string.Empty;
        }

        /// <summary>
        /// Método de validación de información en base de datos para la baja de integrador junta de consejo
        /// </summary>
        /// <param name="integratorBoardMeetingId"></param>
        /// <returns></returns>
        public async Task<string> ValidateDeleteIntegratorBoardMeeting(int integratorBoardMeetingId)
        {
            var boardMeetings = await _queryCatalogRepository.GetIntegratorBoardMeeting();
            if (!boardMeetings.Any(x => x.integratorBoardMeetingId == integratorBoardMeetingId))
            {
                return "El id de integrador junta de consejo no existe, favor de validar la información.";
            }
            return string.Empty;
        }

        /// <summary>
        /// Método de validación de información en base de datos para actualizacion de integrador junta de consejo
        /// </summary>
        /// <param name="user"></param>
        /// <param name="integratorBoardMeetingId"></param>
        /// <returns></returns>
        public async Task<string> ValidateIntegratorUpdateBoardMeeting(string user, int integratorBoardMeetingId)
        {
            _logger.LogInformation("Validation of create integrator board meeting data in database.");
            await ValidateCreateIntegratorBoardMeeting(user);

            _logger.LogInformation("Validation of delete integrator board meeting data in database.");
            await ValidateDeleteIntegratorBoardMeeting(integratorBoardMeetingId);

            return string.Empty;
        }
    }
}
