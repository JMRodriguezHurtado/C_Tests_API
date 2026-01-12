using GSUPAXRADARCatalogs.API.DTO;
using GSUPAXRADARCatalogs.Application.DTO;

namespace GSUPAXRADARCatalogs.Application.Services
{
    /// <summary>
    /// GetCatalogService Class
    /// </summary>
    public class GetCatalogService
    {
        private readonly QueryCatalogService _queryCatalogService;
        private readonly ILogger<GetCatalogService> _logger;

        /// <summary>
        /// GetCatalogService Constructor
        /// </summary>
        /// <param name="queryCatalogService"></param>
        /// <param name="logger"></param>
        public GetCatalogService(QueryCatalogService queryCatalogService, ILogger<GetCatalogService> logger)
        {
            _queryCatalogService = queryCatalogService;
            _logger = logger;
        }

        /// <summary>
        /// Consulta de negocios
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<IEnumerable<BusinessDto>>> GetBusiness(string token)
        {
            try
            {
                var validator = new TokenJwtValidator(token, ["CAT_018"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Getting Business.");
                    var response = await _queryCatalogService.GetBusiness();

                    _logger.LogInformation("Business were obtained correctly.");
                    return Response<IEnumerable<BusinessDto>>.Transform(StatusCodes.Status200OK, "OK", response.Any() ? response : []);
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<IEnumerable<BusinessDto>>.Transform(StatusCodes.Status401Unauthorized, validacion, []);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while obtaining the information.");
                return Response<IEnumerable<BusinessDto>>.Transform(StatusCodes.Status500InternalServerError, ex.Message, []);
            }
        }

        /// <summary>
        /// Consulta de grupos empresariales
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<IEnumerable<BusinessGroupDto>>> GetBusinessGroups(string token)
        {
            try
            {
                var validator = new TokenJwtValidator(token, ["CAT_019"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Getting Business Groups.");
                    var response = await _queryCatalogService.GetBusinessGroups();

                    _logger.LogInformation("Business Groups were obtained correctly.");
                    return Response<IEnumerable<BusinessGroupDto>>.Transform(StatusCodes.Status200OK, "OK", response.Any() ? response : []);
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<IEnumerable<BusinessGroupDto>>.Transform(StatusCodes.Status401Unauthorized, validacion, []);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while obtaining the information.");
                return Response<IEnumerable<BusinessGroupDto>>.Transform(StatusCodes.Status500InternalServerError, ex.Message, []);
            }
        }

        /// <summary>
        /// Consulta de tipos de negocio
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<IEnumerable<BusinessTypeDto>>> GetBusinessTypes(string token)
        {
            try
            {
                var validator = new TokenJwtValidator(token, ["CAT_020"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Getting Business Types.");
                    var response = await _queryCatalogService.GetBusinessTypes();

                    _logger.LogInformation("Business Types were obtained correctly.");
                    return Response<IEnumerable<BusinessTypeDto>>.Transform(StatusCodes.Status200OK, "OK", response.Any() ? response : []);
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<IEnumerable<BusinessTypeDto>>.Transform(StatusCodes.Status401Unauthorized, validacion, []);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while obtaining the information.");
                return Response<IEnumerable<BusinessTypeDto>>.Transform(StatusCodes.Status500InternalServerError, ex.Message, []);
            }
        }

        /// <summary>
        /// Consulta de tipos de negocio por negocio
        /// </summary>
        /// <param name="businessId"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<IEnumerable<BusinessTypeDto>>> GetBusinessTypes(int businessId, string token)
        {
            try
            {
                var validator = new TokenJwtValidator(token, ["CAT_021"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Getting Business Types.");
                    var response = await _queryCatalogService.GetBusinessTypes(businessId);

                    _logger.LogInformation("Business Types were obtained correctly.");
                    return Response<IEnumerable<BusinessTypeDto>>.Transform(StatusCodes.Status200OK, "OK", response.Any() ? response : []);
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<IEnumerable<BusinessTypeDto>>.Transform(StatusCodes.Status401Unauthorized, validacion, []);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while obtaining the information.");
                return Response<IEnumerable<BusinessTypeDto>>.Transform(StatusCodes.Status500InternalServerError, ex.Message, []);
            }
        }

        /// <summary>
        /// Consulta de todos los clientes
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<IEnumerable<ClientIntegrationDto>>> GetClientsAll(string token)
        {
            try
            {
                var validator = new TokenJwtValidator(token, ["CAT_074"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Getting Clients All.");
                    var response = await _queryCatalogService.GetClientsAll();

                    _logger.LogInformation("Clients all were obtained correctly.");
                    return Response<IEnumerable<ClientIntegrationDto>>.Transform(StatusCodes.Status200OK, "OK", response.Any() ? response : []);
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<IEnumerable<ClientIntegrationDto>>.Transform(StatusCodes.Status401Unauthorized, validacion, []);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while obtaining the information.");
                return Response<IEnumerable<ClientIntegrationDto>>.Transform(StatusCodes.Status500InternalServerError, ex.Message, []);
            }
        }

        /// <summary>
        /// Consulta de tipos de cliente
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<IEnumerable<ClientTypeDto>>> GetClientTypes(string token)
        {
            try
            {
                var validator = new TokenJwtValidator(token, ["CAT_022"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Getting Client Types.");
                    var response = await _queryCatalogService.GetClientTypes();

                    _logger.LogInformation("Client Types were obtained correctly.");
                    return Response<IEnumerable<ClientTypeDto>>.Transform(StatusCodes.Status200OK, "OK", response.Any() ? response : []);
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<IEnumerable<ClientTypeDto>>.Transform(StatusCodes.Status401Unauthorized, validacion, []);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while obtaining the information.");
                return Response<IEnumerable<ClientTypeDto>>.Transform(StatusCodes.Status500InternalServerError, ex.Message, []);
            }
        }

        /// <summary>
        /// Consulta de centros de costo
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<IEnumerable<CostCenterDto>>> GetCostCenters(int page, int pageSize, string token)
        {
            try
            {
                var validator = new TokenJwtValidator(token, ["CAT_023"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Getting Cost Centers.");
                    var response = await _queryCatalogService.GetCostCenters();

                    var data = response
                        .OrderBy(x => x.CostCenterId)
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .ToList();

                    _logger.LogInformation("Cost Centers were obtained correctly.");
                    return Response<IEnumerable<CostCenterDto>>.Transform(StatusCodes.Status200OK, "OK", data.Any() ? data : []);
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<IEnumerable<CostCenterDto>>.Transform(StatusCodes.Status401Unauthorized, validacion, []);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while obtaining the information.");
                return Response<IEnumerable<CostCenterDto>>.Transform(StatusCodes.Status500InternalServerError, ex.Message, []);
            }
        }

        /// <summary>
        /// Consulta de centros de costo por nombre de cetro de costos
        /// </summary>
        /// <param name="costCenterNumber"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<IEnumerable<CostCenterDto>>> GetCostCenters(string costCenterNumber, string token)
        {
            try
            {
                var validator = new TokenJwtValidator(token, ["CAT_024"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Getting Cost Centers.");
                    var response = await _queryCatalogService.GetCostCenters(costCenterNumber);
                    _logger.LogInformation("Cost Centers were obtained correctly.");
                    return Response<IEnumerable<CostCenterDto>>.Transform(StatusCodes.Status200OK, "OK", response.Any() ? response : []);
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<IEnumerable<CostCenterDto>>.Transform(StatusCodes.Status401Unauthorized, validacion, []);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while obtaining the information.");
                return Response<IEnumerable<CostCenterDto>>.Transform(StatusCodes.Status500InternalServerError, ex.Message, []);
            }
        }

        /// <summary>
        /// Consulta de tipos de moneda
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<IEnumerable<CurrencyTypeDto>>> GetCurrencyTypes(string token)
        {
            try
            {
                var validator = new TokenJwtValidator(token, ["CAT_075"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Getting Currency Types.");
                    var response = await _queryCatalogService.GetCurrencyTypes();

                    _logger.LogInformation("Currency Types were obtained correctly.");
                    return Response<IEnumerable<CurrencyTypeDto>>.Transform(StatusCodes.Status200OK, "OK", response.Any() ? response : []);
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<IEnumerable<CurrencyTypeDto>>.Transform(StatusCodes.Status401Unauthorized, validacion, []);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while obtaining the information.");
                return Response<IEnumerable<CurrencyTypeDto>>.Transform(StatusCodes.Status500InternalServerError, ex.Message, []);
            }
        }

        /// <summary>
        /// Consulta de rubros
        /// </summary>
        /// <returns></returns>
        public async Task<Response<IEnumerable<HeadingDto>>> GetHeadings(string token)
        {
            try
            {
                var validator = new TokenJwtValidator(token, ["CAT_025"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Getting Headings.");
                    var response = await _queryCatalogService.GetHeadings();

                    _logger.LogInformation("Headings were obtained correctly.");
                    return Response<IEnumerable<HeadingDto>>.Transform(StatusCodes.Status200OK, "OK", response.Any() ? response : []);
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<IEnumerable<HeadingDto>>.Transform(StatusCodes.Status401Unauthorized, validacion, []);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while obtaining the information.");
                return Response<IEnumerable<HeadingDto>>.Transform(StatusCodes.Status500InternalServerError, ex.Message, []);
            }
        }

        /// <summary>
        /// Consulta de metodologías
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<IEnumerable<MethodologyDto>>> GetMethodologies(string token)
        {
            try
            {
                var validator = new TokenJwtValidator(token, ["CAT_026"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Getting Methodologies.");
                    var response = await _queryCatalogService.GetMethodologies();

                    _logger.LogInformation("Methodologies were obtained correctly.");
                    return Response<IEnumerable<MethodologyDto>>.Transform(StatusCodes.Status200OK, "OK", response.Any() ? response : []);
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<IEnumerable<MethodologyDto>>.Transform(StatusCodes.Status401Unauthorized, validacion, []);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while obtaining the information.");
                return Response<IEnumerable<MethodologyDto>>.Transform(StatusCodes.Status500InternalServerError, ex.Message, []);
            }
        }

        /// <summary>
        /// Consulta de gasto contribución utilidad
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<IEnumerable<PercentageDto>>> GetPercentages(string token)
        {
            try
            {
                var validator = new TokenJwtValidator(token, ["CAT_027"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Getting Percentages.");
                    var response = await _queryCatalogService.GetPercentages();

                    _logger.LogInformation("Percentages were obtained correctly.");
                    return Response<IEnumerable<PercentageDto>>.Transform(StatusCodes.Status200OK, "OK", response.Any() ? response : []);
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<IEnumerable<PercentageDto>>.Transform(StatusCodes.Status401Unauthorized, validacion, []);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while obtaining the information.");
                return Response<IEnumerable<PercentageDto>>.Transform(StatusCodes.Status500InternalServerError, ex.Message, []);
            }
        }

        /// <summary>
        /// Consulta de procesos
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<IEnumerable<ProcessDto>>> GetProcess(string token)
        {
            try
            {
                var validator = new TokenJwtValidator(token, ["CAT_028"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Getting Process.");
                    var response = await _queryCatalogService.GetProcess();

                    _logger.LogInformation("Process were obtained correctly.");
                    return Response<IEnumerable<ProcessDto>>.Transform(StatusCodes.Status200OK, "OK", response.Any() ? response : []);
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<IEnumerable<ProcessDto>>.Transform(StatusCodes.Status401Unauthorized, validacion, []);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while obtaining the information.");
                return Response<IEnumerable<ProcessDto>>.Transform(StatusCodes.Status500InternalServerError, ex.Message, []);
            }
        }

        /// <summary>
        /// Consulta el detalle de los responsables de negocio por id
        /// </summary>
        /// <param name="businessId"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<IEnumerable<ProjectManagerDto>>> GetProjectManagers(int businessId, string token)
        {
            try
            {
                var validator = new TokenJwtValidator(token, ["CAT_029"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Getting Project Managers.");
                    var response = await _queryCatalogService.GetProjectManagers(businessId);

                    _logger.LogInformation("Project Managers were obtained correctly.");
                    return Response<IEnumerable<ProjectManagerDto>>.Transform(StatusCodes.Status200OK, "OK", response.Any() ? response : []);
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<IEnumerable<ProjectManagerDto>>.Transform(StatusCodes.Status401Unauthorized, validacion, []);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while obtaining the information.");
                return Response<IEnumerable<ProjectManagerDto>>.Transform(StatusCodes.Status500InternalServerError, ex.Message, []);
            }
        }

        /// <summary>
        /// Consulta el detalle de los responsables de negocio por id y clave de empleado
        /// </summary>
        /// <param name="projectManagerId"></param>
        /// <param name="employeeKey"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<IEnumerable<ProjectManagerDto>>> GetProjectManagers(int projectManagerId, string employeeKey, string token)
        {
            try
            {
                var validator = new TokenJwtValidator(token, ["CAT_030"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Getting Project Managers.");
                    var response = await _queryCatalogService.GetProjectManagers(projectManagerId, employeeKey);

                    _logger.LogInformation("Project Managers were obtained correctly.");
                    return Response<IEnumerable<ProjectManagerDto>>.Transform(StatusCodes.Status200OK, "OK", response.Any() ? response : []);
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<IEnumerable<ProjectManagerDto>>.Transform(StatusCodes.Status401Unauthorized, validacion, []);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while obtaining the information.");
                return Response<IEnumerable<ProjectManagerDto>>.Transform(StatusCodes.Status500InternalServerError, ex.Message, []);
            }
        }

        /// <summary>
        /// Consulta de tipos de ahorro
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<IEnumerable<SavingsTypeDto>>> GetSavingsTypes(string token)
        {
            try
            {
                var validator = new TokenJwtValidator(token, ["CAT_076"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Getting Savings Types.");
                    var response = await _queryCatalogService.GetSavingsTypes();

                    _logger.LogInformation("Savings Types were obtained correctly.");
                    return Response<IEnumerable<SavingsTypeDto>>.Transform(StatusCodes.Status200OK, "OK", response.Any() ? response : []);
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<IEnumerable<SavingsTypeDto>>.Transform(StatusCodes.Status401Unauthorized, validacion, []);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while obtaining the information.");
                return Response<IEnumerable<SavingsTypeDto>>.Transform(StatusCodes.Status500InternalServerError, ex.Message, []);
            }
        }

        /// <summary>
        /// Consulta de sociedades
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<IEnumerable<SocietyDto>>> GetSocieties(string token)
        {
            try
            {
                var validator = new TokenJwtValidator(token, ["CAT_031"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Getting Societies.");
                    var response = await _queryCatalogService.GetSocieties();

                    _logger.LogInformation("Societies were obtained correctly.");
                    return Response<IEnumerable<SocietyDto>>.Transform(StatusCodes.Status200OK, "OK", response.Any() ? response : []);
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<IEnumerable<SocietyDto>>.Transform(StatusCodes.Status401Unauthorized, validacion, []);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while obtaining the information.");
                return Response<IEnumerable<SocietyDto>>.Transform(StatusCodes.Status500InternalServerError, ex.Message, []);
            }
        }

        /// <summary>
        /// Consulta de sociedades
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<IEnumerable<StatusDto>>> GetStatus(string token)
        {
            try
            {
                var validator = new TokenJwtValidator(token, ["CAT_032"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Getting Status.");
                    var response = await _queryCatalogService.GetStatus();

                    _logger.LogInformation("Status were obtained correctly.");
                    return Response<IEnumerable<StatusDto>>.Transform(StatusCodes.Status200OK, "OK", response.Any() ? response : []);
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<IEnumerable<StatusDto>>.Transform(StatusCodes.Status401Unauthorized, validacion, []);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while obtaining the information.");
                return Response<IEnumerable<StatusDto>>.Transform(StatusCodes.Status500InternalServerError, ex.Message, []);
            }
        }

        /// <summary>
        /// Consulta de tipos de estudio
        /// </summary>
        /// <param name="businessId"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<IEnumerable<StudyTypeDto>>> GetStudyTypes(int businessId, string token)
        {
            try
            {
                var validator = new TokenJwtValidator(token, ["CAT_033"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Getting Study Types.");
                    var response = await _queryCatalogService.GetStudyTypes(businessId);

                    _logger.LogInformation("Study Types were obtained correctly.");
                    return Response<IEnumerable<StudyTypeDto>>.Transform(StatusCodes.Status200OK, "OK", response.Any() ? response : []);
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<IEnumerable<StudyTypeDto>>.Transform(StatusCodes.Status401Unauthorized, validacion, []);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while obtaining the information.");
                return Response<IEnumerable<StudyTypeDto>>.Transform(StatusCodes.Status500InternalServerError, ex.Message, []);
            }
        }

        /// <summary>
        /// Consulta de usuarios
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<IEnumerable<UserDto>>> GetUsers(string token)
        {
            try
            {
                var validator = new TokenJwtValidator(token, ["CAT_073"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Getting Users.");
                    var response = await _queryCatalogService.GetUsers(string.Empty);

                    _logger.LogInformation("Users were obtained correctly.");
                    return Response<IEnumerable<UserDto>>.Transform(StatusCodes.Status200OK, "OK", response.Any() ? response : []);
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<IEnumerable<UserDto>>.Transform(StatusCodes.Status401Unauthorized, validacion, []);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while obtaining the information.");
                return Response<IEnumerable<UserDto>>.Transform(StatusCodes.Status500InternalServerError, ex.Message, []);
            }
        }

        /// <summary>
        /// Consulta de usuarios por id
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<IEnumerable<UserDto>>> GetUsers(string userId, string token)
        {
            try
            {
                var validator = new TokenJwtValidator(token, ["CAT_034"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Getting Users.");
                    var decryptUser = _queryCatalogService.DecryptUser(userId);
                    if (!string.IsNullOrEmpty(decryptUser))
                    {
                        var response = await _queryCatalogService.GetUsers(decryptUser);

                        _logger.LogInformation("Users were obtained correctly.");
                        return Response<IEnumerable<UserDto>>.Transform(StatusCodes.Status200OK, "OK", response.Any() ? response : []);
                    }
                    else
                    {
                        _logger.LogInformation("error in user decryption.");
                        return Response<IEnumerable<UserDto>>.Transform(StatusCodes.Status400BadRequest, "El valor del userId ingresado es incorrecto", []);
                    }
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<IEnumerable<UserDto>>.Transform(StatusCodes.Status401Unauthorized, validacion, []);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while obtaining the information.");
                return Response<IEnumerable<UserDto>>.Transform(StatusCodes.Status500InternalServerError, ex.Message, []);
            }
        }

        /// <summary>
        /// Consulta de tipos de usuario
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<IEnumerable<UserTypeDto>>> GetUserTypes(string token)
        {
            try
            {
                var validator = new TokenJwtValidator(token, ["CAT_035"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Getting User Types.");
                    var response = await _queryCatalogService.GetUserTypes();

                    _logger.LogInformation("User Types were obtained correctly.");
                    return Response<IEnumerable<UserTypeDto>>.Transform(StatusCodes.Status200OK, "OK", response.Any() ? response : []);
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<IEnumerable<UserTypeDto>>.Transform(StatusCodes.Status401Unauthorized, validacion, []);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while obtaining the information.");
                return Response<IEnumerable<UserTypeDto>>.Transform(StatusCodes.Status500InternalServerError, ex.Message, []);
            }
        }

        /// <summary>
        /// Consulta las zonas
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<IEnumerable<ZoneDto>>> GetZones(string token)
        {
            try
            {
                var validator = new TokenJwtValidator(token, ["CAT_035"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Getting Zones.");
                    var response = await _queryCatalogService.GetZones();

                    _logger.LogInformation("Zones were obtained correctly.");
                    return Response<IEnumerable<ZoneDto>>.Transform(StatusCodes.Status200OK, "OK", response.Any() ? response : []);
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<IEnumerable<ZoneDto>>.Transform(StatusCodes.Status401Unauthorized, validacion, []);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while obtaining the information.");
                return Response<IEnumerable<ZoneDto>>.Transform(StatusCodes.Status500InternalServerError, ex.Message, []);
            }
        }

        /// <summary>
        /// Consulta los tipos de facturacion
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<IEnumerable<BillingTypeDto>>> GetBillingType(string token)
        {
            try
            {
                var validator = new TokenJwtValidator(token, ["CAT_077"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Getting Billing Types.");
                    var response = await _queryCatalogService.GetBillingType();

                    _logger.LogInformation("Billing Types were obtained correctly.");
                    return Response<IEnumerable<BillingTypeDto>>.Transform(StatusCodes.Status200OK, "OK", response.Any() ? response : []);
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<IEnumerable<BillingTypeDto>>.Transform(StatusCodes.Status401Unauthorized, validacion, []);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while obtaining the information.");
                return Response<IEnumerable<BillingTypeDto>>.Transform(StatusCodes.Status500InternalServerError, ex.Message, []);
            }
        }

        /// <summary>
        /// Consulta de integradores de junta de consejo
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<IEnumerable<IntegratorBoardMeetingDto>>> GetIntegratorBoardMeeting(string token)
        {
            try
            {
                var validator = new TokenJwtValidator(token, ["CAT_081"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Getting Integrator Board Meeting.");
                    var response = await _queryCatalogService.GetIntegratorBoardMeeting();

                    _logger.LogInformation("Integrator Board Meeting were obtained correctly.");
                    return Response<IEnumerable<IntegratorBoardMeetingDto>>.Transform(StatusCodes.Status200OK, "OK", response.Any() ? response : []);
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<IEnumerable<IntegratorBoardMeetingDto>>.Transform(StatusCodes.Status401Unauthorized, validacion, []);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while obtaining the information.");
                return Response<IEnumerable<IntegratorBoardMeetingDto>>.Transform(StatusCodes.Status500InternalServerError, ex.Message, []);
            }
        }

        /// <summary>
        /// Consulta de bitacora de integradores de junta de consejo
        /// </summary>
        /// <param name="token"></param>
        /// <param name="integratorBoardMeetingId"></param>
        /// <returns></returns>
        public async Task<Response<IEnumerable<IntegratorBoardMeetingLogDto>>> GetIntegratorBoardMeetingLogById(string token, int integratorBoardMeetingId)
        {
            try
            {
                var validator = new TokenJwtValidator(token, ["CAT_082"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Getting Integrator Board Meeting Log.");
                    var response = await _queryCatalogService.GetIntegratorBoardMeetingLogById(integratorBoardMeetingId);

                    _logger.LogInformation("Integrator Board Meeting Log were obtained correctly.");
                    return Response<IEnumerable<IntegratorBoardMeetingLogDto>>.Transform(StatusCodes.Status200OK, "OK", response.Any() ? response : []);
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<IEnumerable<IntegratorBoardMeetingLogDto>>.Transform(StatusCodes.Status401Unauthorized, validacion, []);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while obtaining the information.");
                return Response<IEnumerable<IntegratorBoardMeetingLogDto>>.Transform(StatusCodes.Status500InternalServerError, ex.Message, []);
            }
        }

        /// <summary>
        /// Consulta de bitacora de integradores de junta de consejo
        /// </summary>
        /// <param name="token"></param>
        /// <param name="businessId"></param>
        /// <returns></returns>
        public async Task<Response<IEnumerable<IntegratorBoardMeetingDto>>> GetIntegratorBoardMeeting(string token, int businessId)
        {
            try
            {
                var validator = new TokenJwtValidator(token, ["CAT_083"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Getting Integrator Board Meeting by Business.");
                    var response = await _queryCatalogService.GetIntegratorBoardMeeting(businessId);

                    _logger.LogInformation("Integrator Board Meeting by Business were obtained correctly.");
                    return Response<IEnumerable<IntegratorBoardMeetingDto>>.Transform(StatusCodes.Status200OK, "OK", response.Any() ? response : []);
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<IEnumerable<IntegratorBoardMeetingDto>>.Transform(StatusCodes.Status401Unauthorized, validacion, []);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while obtaining the information.");
                return Response<IEnumerable<IntegratorBoardMeetingDto>>.Transform(StatusCodes.Status500InternalServerError, ex.Message, []);
            }
        }

    }
}
