using GSUPAXRADARCatalogs.API.DTO;
using GSUPAXRADARCatalogs.Application.DTO;
using GSUPAXRADARCatalogs.Core.Entities;

namespace GSUPAXRADARCatalogs.Application.Services
{
    /// <summary>
    /// PostCatalogService Class
    /// </summary>
    public class PostCatalogService
    {
        private readonly CreateCatalogService _createCatalogService;
        private readonly QueryCatalogService _queryCatalogService;
        private readonly ILogger<PostCatalogService> _logger;

        /// <summary>
        /// PostCatalogService Constructor
        /// </summary>
        /// <param name="createCatalogService"></param>
        /// <param name="queryCatalogService"></param>
        /// <param name="logger"></param>
        public PostCatalogService(CreateCatalogService createCatalogService, QueryCatalogService queryCatalogService, ILogger<PostCatalogService> logger)
        {
            _createCatalogService = createCatalogService;
            _queryCatalogService = queryCatalogService;
            _logger = logger;
        }

        /// <summary>
        /// Creación de negocio
        /// </summary>
        /// <param name="business"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> AddBusiness(Business business, string token)
        {
            try
            {
                _logger.LogInformation("Creating Business.");
                var validator = new TokenJwtValidator(token, ["CAT_037"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of business creation.");
                    var validate = business.ValidateCreate();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _createCatalogService.CreateBusiness(business.CostCenterId ?? 0, business.BusinessName ?? string.Empty, business.BusinessDescription ?? string.Empty, business.User ?? string.Empty, business.Active ?? true);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("Business were created correctly.");
                            return Response<bool>.Transform(StatusCodes.Status200OK, "OK", true);
                        }
                        else
                        {
                            _logger.LogWarning(response);
                            return Response<bool>.Transform(StatusCodes.Status400BadRequest, response, false);
                        }
                    }
                    else
                    {
                        _logger.LogInformation("Initial validation failed business creation.");
                        _logger.LogWarning(validate);
                        return Response<bool>.Transform(StatusCodes.Status400BadRequest, validate, false);
                    }
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<bool>.Transform(StatusCodes.Status401Unauthorized, validacion, false);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while creating the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Creación de grupo empresarial
        /// </summary>
        /// <param name="businessGroup"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> AddBusinessGroup(BusinessGroup businessGroup, string token)
        {
            try
            {
                _logger.LogInformation("Creating Business Group.");
                var validator = new TokenJwtValidator(token, ["CAT_038"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of business group creation.");
                    var validate = businessGroup.ValidateCreate();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _createCatalogService.CreateBusinessGroup(businessGroup.BusinessGroupNumber ?? 0, businessGroup.BusinessGroupDescription ?? string.Empty, businessGroup.Active ?? true);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("Business Group were created correctly.");
                            return Response<bool>.Transform(StatusCodes.Status200OK, "OK", true);
                        }
                        else
                        {
                            _logger.LogWarning(response);
                            return Response<bool>.Transform(StatusCodes.Status400BadRequest, response, false);
                        }
                    }
                    else
                    {
                        _logger.LogInformation("Initial validation failed business group creation.");
                        _logger.LogWarning(validate);
                        return Response<bool>.Transform(StatusCodes.Status400BadRequest, validate, false);
                    }
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<bool>.Transform(StatusCodes.Status401Unauthorized, validacion, false);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while creating the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Creación de tipo de negocio
        /// </summary>
        /// <param name="businessType"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> AddBusinessType(BusinessType businessType, string token)
        {
            try
            {
                _logger.LogInformation("Creating BusinessType.");
                var validator = new TokenJwtValidator(token, ["CAT_039"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of business type creation.");
                    var validate = businessType.ValidateCreate();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _createCatalogService.CreateBusinessType(businessType.BusinessTypeName ?? string.Empty, businessType.RegisterUser ?? string.Empty, businessType.Active ?? true);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("BusinessType were created correctly.");
                            return Response<bool>.Transform(StatusCodes.Status200OK, "OK", true);
                        }
                        else
                        {
                            _logger.LogWarning(response);
                            return Response<bool>.Transform(StatusCodes.Status400BadRequest, response, false);
                        }
                    }
                    else
                    {
                        _logger.LogInformation("Initial validation failed business type creation.");
                        _logger.LogWarning(validate);
                        return Response<bool>.Transform(StatusCodes.Status400BadRequest, validate, false);
                    }
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<bool>.Transform(StatusCodes.Status401Unauthorized, validacion, false);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while creating the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Creación de tipo de cliente
        /// </summary>
        /// <param name="clientType"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> AddClientType(ClientType clientType, string token)
        {
            try
            {
                _logger.LogInformation("Creating ClientType.");
                var validator = new TokenJwtValidator(token, ["CAT_040"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of client type creation.");
                    var validate = clientType.ValidateCreate();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _createCatalogService.CreateClientType(clientType.ClientTypeName ?? string.Empty, clientType.RegisterUser ?? string.Empty, clientType.Active ?? true);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("ClientType were created correctly.");
                            return Response<bool>.Transform(StatusCodes.Status200OK, "OK", true);
                        }
                        else
                        {
                            _logger.LogWarning(response);
                            return Response<bool>.Transform(StatusCodes.Status400BadRequest, response, false);
                        }
                    }
                    else
                    {
                        _logger.LogInformation("Initial validation failed client type creation.");
                        _logger.LogWarning(validate);
                        return Response<bool>.Transform(StatusCodes.Status400BadRequest, validate, false);
                    }
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<bool>.Transform(StatusCodes.Status401Unauthorized, validacion, false);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while creating the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Creación de centro de costos
        /// </summary>
        /// <param name="costCenter"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> AddCostCenter(CostCenter costCenter, string token)
        {
            try
            {
                _logger.LogInformation("Creating CostCenter.");
                var validator = new TokenJwtValidator(token, ["CAT_041"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of cost center creation.");
                    var validate = costCenter.ValidateCreate();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _createCatalogService.CreateCostCenter(costCenter.ParentCostCenterId ?? 0, costCenter.CostCenterNumber ?? string.Empty, costCenter.RegisterUser ?? string.Empty, costCenter.Active ?? true, costCenter.OpeningDate ?? DateTime.Now, costCenter.ClosingDate ?? DateTime.Now, costCenter.CostCenterDescription ?? string.Empty, costCenter.BusinessGroupId ?? 0);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("CostCenter were created correctly.");
                            return Response<bool>.Transform(StatusCodes.Status200OK, "OK", true);
                        }
                        else
                        {
                            _logger.LogWarning(response);
                            return Response<bool>.Transform(StatusCodes.Status400BadRequest, response, false);
                        }
                    }
                    else
                    {
                        _logger.LogInformation("Initial validation failed cost center creation.");
                        _logger.LogWarning(validate);
                        return Response<bool>.Transform(StatusCodes.Status400BadRequest, validate, false);
                    }
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<bool>.Transform(StatusCodes.Status401Unauthorized, validacion, false);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while creating the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Creación de contacto de cliente
        /// </summary>
        /// <param name="customerContact"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> AddCustomerContact(CustomerContact customerContact, string token)
        {
            try
            {
                _logger.LogInformation("Creating CustomerContact.");
                var validator = new TokenJwtValidator(token, ["CAT_042"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of customer contact creation.");
                    var validate = customerContact.ValidateCreate();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _createCatalogService.CreateCustomerContact(customerContact.CustomerId ?? 0, customerContact.CustomerContactName ?? string.Empty, customerContact.Phone ?? string.Empty, customerContact.Email ?? string.Empty, customerContact.RegisterUser ?? string.Empty, customerContact.Active ?? true, customerContact.ClientTypeId ?? 0);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("CustomerContact were created correctly.");
                            return Response<bool>.Transform(StatusCodes.Status200OK, "OK", true);
                        }
                        else
                        {
                            _logger.LogWarning(response);
                            return Response<bool>.Transform(StatusCodes.Status400BadRequest, response, false);
                        }
                    }
                    else
                    {
                        _logger.LogInformation("Initial validation failed customer contact creation.");
                        _logger.LogWarning(validate);
                        return Response<bool>.Transform(StatusCodes.Status400BadRequest, validate, false);
                    }
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<bool>.Transform(StatusCodes.Status401Unauthorized, validacion, false);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while creating the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Creación de rubro
        /// </summary>
        /// <param name="heading"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> AddHeading(Heading heading, string token)
        {
            try
            {
                _logger.LogInformation("Creating Heading.");
                var validator = new TokenJwtValidator(token, ["CAT_043"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of heading creation.");
                    var validate = heading.ValidateCreate();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _createCatalogService.CreateHeading(heading.HeadingName ?? string.Empty, heading.HeadingOtherSystemId ?? string.Empty, heading.ForResearch ?? true, heading.RegisterUser ?? string.Empty, heading.Active ?? true);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("Heading were created correctly.");
                            return Response<bool>.Transform(StatusCodes.Status200OK, "OK", true);
                        }
                        else
                        {
                            _logger.LogWarning(response);
                            return Response<bool>.Transform(StatusCodes.Status400BadRequest, response, false);
                        }
                    }
                    else
                    {
                        _logger.LogInformation("Initial validation failed heading creation.");
                        _logger.LogWarning(validate);
                        return Response<bool>.Transform(StatusCodes.Status400BadRequest, validate, false);
                    }
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<bool>.Transform(StatusCodes.Status401Unauthorized, validacion, false);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while creating the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Creación de metodologia
        /// </summary>
        /// <param name="methodology"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> AddMethodology(Methodology methodology, string token)
        {
            try
            {
                _logger.LogInformation("Creating Methodology.");
                var validator = new TokenJwtValidator(token, ["CAT_044"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of methodology creation.");
                    var validate = methodology.ValidateCreate();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _createCatalogService.CreateMethodology(methodology.MethodologyName ?? string.Empty, methodology.RegisterUser ?? string.Empty, methodology.Active ?? true);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("Methodology were created correctly.");
                            return Response<bool>.Transform(StatusCodes.Status200OK, "OK", true);
                        }
                        else
                        {
                            _logger.LogWarning(response);
                            return Response<bool>.Transform(StatusCodes.Status400BadRequest, response, false);
                        }
                    }
                    else
                    {
                        _logger.LogInformation("Initial validation failed methodology creation.");
                        _logger.LogWarning(validate);
                        return Response<bool>.Transform(StatusCodes.Status400BadRequest, validate, false);
                    }
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<bool>.Transform(StatusCodes.Status401Unauthorized, validacion, false);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while creating the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Creación de gasto contribución utilidad
        /// </summary>
        /// <param name="percentage"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> AddPercentage(Percentage percentage, string token)
        {
            try
            {
                _logger.LogInformation("Creating Percentage.");
                var validator = new TokenJwtValidator(token, ["CAT_045"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of percentage creation.");
                    var validate = percentage.ValidateCreate();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _createCatalogService.CreatePercentage(percentage.BusinessId ?? 0, percentage.ZoneId ?? 0, percentage.BusinessTypeId ?? 0, percentage.StudyTypeId ?? 0, percentage.GrossContribution ?? 0, percentage.Spent ?? 0, percentage.Contribution ?? 0, percentage.InternalClient ?? 0,
                            percentage.ExternalClientFirstInvoice ?? 0, percentage.ExternalClientSubsequentInvoice ?? 0, percentage.Utility ?? 0, percentage.AgencyFee ?? 0, percentage.Shared ?? false, percentage.RegisterUser ?? string.Empty, percentage.Active ?? true);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("Percentage were created correctly.");
                            return Response<bool>.Transform(StatusCodes.Status200OK, "OK", true);
                        }
                        else
                        {
                            _logger.LogWarning(response);
                            return Response<bool>.Transform(StatusCodes.Status400BadRequest, response, false);
                        }
                    }
                    else
                    {
                        _logger.LogInformation("Initial validation failed percentage creation.");
                        _logger.LogWarning(validate);
                        return Response<bool>.Transform(StatusCodes.Status400BadRequest, validate, false);
                    }
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<bool>.Transform(StatusCodes.Status401Unauthorized, validacion, false);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while creating the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Creación de proceso
        /// </summary>
        /// <param name="process"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> AddProcess(Process process, string token)
        {
            try
            {
                _logger.LogInformation("Creating Process.");
                var validator = new TokenJwtValidator(token, ["CAT_046"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of Process Creation.");
                    var validate = process.ValidateCreate();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _createCatalogService.CreateProcess(process.ProcessName ?? string.Empty, process.RegisterUser ?? string.Empty, process.Active ?? true);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("Process were created correctly.");
                            return Response<bool>.Transform(StatusCodes.Status200OK, "OK", true);
                        }
                        else
                        {
                            _logger.LogWarning(response);
                            return Response<bool>.Transform(StatusCodes.Status400BadRequest, response, false);
                        }
                    }
                    else
                    {
                        _logger.LogInformation("Initial validation failed percentage creation.");
                        _logger.LogWarning(validate);
                        return Response<bool>.Transform(StatusCodes.Status400BadRequest, validate, false);
                    }
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<bool>.Transform(StatusCodes.Status401Unauthorized, validacion, false);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while creating the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Creación de responsable de proyecto
        /// </summary>
        /// <param name="projectManager"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> AddProjectManager(ProjectManager projectManager, string token)
        {
            try
            {
                _logger.LogInformation("Creating Project Manager.");
                var validator = new TokenJwtValidator(token, ["CAT_047"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of project manager creation.");
                    var validate = projectManager.ValidateCreate();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _createCatalogService.CreateProjectManager(projectManager.EmployeeKey ?? string.Empty, projectManager.ProjectManagerName ?? string.Empty, projectManager.BusinessId ?? 0, projectManager.RegisterUser ?? string.Empty, projectManager.Active ?? true);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("Project Manager were created correctly.");
                            return Response<bool>.Transform(StatusCodes.Status200OK, "OK", true);
                        }
                        else
                        {
                            _logger.LogWarning(response);
                            return Response<bool>.Transform(StatusCodes.Status400BadRequest, response, false);
                        }
                    }
                    else
                    {
                        _logger.LogInformation("Initial validation failed project manager creation.");
                        _logger.LogWarning(validate);
                        return Response<bool>.Transform(StatusCodes.Status400BadRequest, validate, false);
                    }
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<bool>.Transform(StatusCodes.Status401Unauthorized, validacion, false);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while creating the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Creación de sociedad
        /// </summary>
        /// <param name="society"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> AddSociety(Society society, string token)
        {
            try
            {
                _logger.LogInformation("Creating Society.");
                var validator = new TokenJwtValidator(token, ["CAT_048"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of society creation.");
                    var validate = society.ValidateCreate();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _createCatalogService.CreateSociety(society.SocietyName ?? string.Empty, society.Rfc ?? string.Empty, society.Street ?? string.Empty, society.InnerNumber ?? string.Empty, society.OutsideNumber ?? string.Empty, society.Suburb ?? string.Empty, society.City ?? string.Empty, society.Municipality ?? string.Empty, society.CountryId ?? 0,
                            society.StateId ?? 0, society.SapNumber ?? string.Empty, society.SppiNumber ?? string.Empty, society.Active ?? true, society.RegisterUser ?? string.Empty);
                        if (string.IsNullOrEmpty(response))
                        {
                            var respuesta = new Response<bool>
                            {
                                Code = "200", //success
                                Message = "OK", //Mensaje OK
                                Folio = Guid.NewGuid().ToString(),
                                Result = true
                            };
                            _logger.LogInformation("Society were created correctly.");
                            return Response<bool>.Transform(StatusCodes.Status200OK, "OK", true);
                        }
                        else
                        {
                            _logger.LogWarning(response);
                            return Response<bool>.Transform(StatusCodes.Status400BadRequest, response, false);
                        }
                    }
                    else
                    {
                        _logger.LogInformation("Initial validation failed society creation.");
                        _logger.LogWarning(validate);
                        return Response<bool>.Transform(StatusCodes.Status400BadRequest, validate, false);
                    }
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<bool>.Transform(StatusCodes.Status401Unauthorized, validacion, false);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while creating the information.");
                var respuestaError = new Response<bool>
                {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid().ToString(),
                    Result = false
                };
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Creación de estatus
        /// </summary>
        /// <param name="status"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> AddStatus(Status status, string token)
        {
            try
            {
                _logger.LogInformation("Creating Status.");
                var validator = new TokenJwtValidator(token, ["CAT_049"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of status creation.");
                    var validate = status.ValidateCreate();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _createCatalogService.CreateStatus(status.ProcessId ?? 0, status.StatusName ?? string.Empty, status.RegisterUser ?? string.Empty, status.Active ?? true);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("Status were created correctly.");
                            return Response<bool>.Transform(StatusCodes.Status200OK, "OK", true);
                        }
                        else
                        {
                            _logger.LogWarning(response);
                            return Response<bool>.Transform(StatusCodes.Status400BadRequest, response, false);
                        }
                    }
                    else
                    {
                        _logger.LogInformation("Initial validation failed status creation.");
                        _logger.LogWarning(validate);
                        return Response<bool>.Transform(StatusCodes.Status400BadRequest, validate, false);
                    }
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<bool>.Transform(StatusCodes.Status401Unauthorized, validacion, false);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while creating the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Creación de tipo de estudio
        /// </summary>
        /// <param name="studyType"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> AddStudyType(StudyType studyType, string token)
        {
            try
            {
                _logger.LogInformation("Creating StudyType.");
                var validator = new TokenJwtValidator(token, ["CAT_050"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation study type creation.");
                    var validate = studyType.ValidateCreate();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _createCatalogService.CreateStudyType(studyType.StudyTypeName ?? string.Empty, studyType.RegisterUser ?? string.Empty, studyType.Active ?? true);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("StudyType were created correctly.");
                            return Response<bool>.Transform(StatusCodes.Status200OK, "OK", true);
                        }
                        else
                        {
                            _logger.LogWarning(response);
                            return Response<bool>.Transform(StatusCodes.Status400BadRequest, response, false);
                        }
                    }
                    else
                    {
                        _logger.LogInformation("Initial validation failed study type creation.");
                        _logger.LogWarning(validate);
                        return Response<bool>.Transform(StatusCodes.Status400BadRequest, validate, false);
                    }
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<bool>.Transform(StatusCodes.Status401Unauthorized, validacion, false);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while creating the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Creación de usuario
        /// </summary>
        /// <param name="user"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> AddUser(User user, string token)
        {
            try
            {
                _logger.LogInformation("Creating User.");
                var validator = new TokenJwtValidator(token, ["CAT_051"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of user creation.");
                    var validate = user.ValidateCreate();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _createCatalogService.CreateUser(user.UserId ?? string.Empty, user.UserName ?? string.Empty, user.Email ?? string.Empty, user.Phone ?? string.Empty, user.BusinessAreaId ?? 0, user.RoleId ?? 0, user.RegisterUser ?? string.Empty, user.UserTypeId ?? 0);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("User were created correctly.");
                            return Response<bool>.Transform(StatusCodes.Status200OK, "OK", true);
                        }
                        else
                        {
                            _logger.LogWarning(response);
                            return Response<bool>.Transform(StatusCodes.Status400BadRequest, response, false);
                        }
                    }
                    else
                    {
                        _logger.LogInformation("Initial validation failed user creation.");
                        _logger.LogWarning(validate);
                        return Response<bool>.Transform(StatusCodes.Status400BadRequest, validate, false);
                    }
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<bool>.Transform(StatusCodes.Status401Unauthorized, validacion, false);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while creating the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Creación de tipo de usuario
        /// </summary>
        /// <param name="userType"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> AddUserType(UserType userType, string token)
        {
            try
            {
                _logger.LogInformation("Creating UserType.");
                var validator = new TokenJwtValidator(token, ["CAT_052"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of user type creation.");
                    var validate = userType.ValidateCreate();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _createCatalogService.CreateUserType(userType.UserTypeName ?? string.Empty, userType.RegisterUser ?? string.Empty, userType.Active ?? true);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("UserType were created correctly.");
                            return Response<bool>.Transform(StatusCodes.Status200OK, "OK", true);
                        }
                        else
                        {
                            _logger.LogWarning(response);
                            return Response<bool>.Transform(StatusCodes.Status400BadRequest, response, false);
                        }
                    }
                    else
                    {
                        _logger.LogInformation("Initial validation failed user type creation.");
                        _logger.LogWarning(validate);
                        return Response<bool>.Transform(StatusCodes.Status400BadRequest, validate, false);
                    }
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<bool>.Transform(StatusCodes.Status401Unauthorized, validacion, false);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while creating the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Creación de zona
        /// </summary>
        /// <param name="zone"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> AddZone(Zone zone, string token)
        {
            try
            {
                _logger.LogInformation("Creating Zone.");
                var validator = new TokenJwtValidator(token, ["CAT_053"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of zone creation.");
                    var validate = zone.ValidateCreate();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _createCatalogService.CreateZone(zone.ZoneName ?? string.Empty, zone.RegisterUser ?? string.Empty, zone.Active ?? true);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("Zone were created correctly.");
                            return Response<bool>.Transform(StatusCodes.Status200OK, "OK", true);
                        }
                        else
                        {
                            _logger.LogWarning(response);
                            return Response<bool>.Transform(StatusCodes.Status400BadRequest, response, false);
                        }
                    }
                    else
                    {
                        _logger.LogInformation("Initial validation failed zone creation.");
                        _logger.LogWarning(validate);
                        return Response<bool>.Transform(StatusCodes.Status400BadRequest, validate, false);
                    }
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<bool>.Transform(StatusCodes.Status401Unauthorized, validacion, false);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while creating the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Consulta de contactos de cliente
        /// </summary>
        /// <param name="customerContactRequest"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<IEnumerable<CustomerContactDto>>> GetCustomerContacts(CustomerContactRequest customerContactRequest, string token)
        {
            try
            {
                _logger.LogInformation("Getting Customer Contacts.");
                var validator = new TokenJwtValidator(token, ["CAT_054"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of contacts query.");
                    var validate = customerContactRequest.ValidateQuery();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _queryCatalogService.GetCustomerContacts(customerContactRequest.CustomerId, customerContactRequest.CustomerTypeId, customerContactRequest.ContactId);
                        _logger.LogInformation("Customer Contacts were obtained correctly.");
                        return Response<IEnumerable<CustomerContactDto>>.Transform(StatusCodes.Status200OK, "OK", response.Any() ? response : []);
                    }
                    else
                    {
                        _logger.LogInformation("Initial validation failed contacts query.");
                        _logger.LogWarning(validate);
                        return Response<IEnumerable<CustomerContactDto>>.Transform(StatusCodes.Status400BadRequest, validate, []);
                    }
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<IEnumerable<CustomerContactDto>>.Transform(StatusCodes.Status401Unauthorized, validacion, []);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while obtaining the information.");
                return Response<IEnumerable<CustomerContactDto>>.Transform(StatusCodes.Status500InternalServerError, ex.Message, []);
            }
        }

        /// <summary>
        /// Consulta de tipos de estudio
        /// </summary>
        /// <param name="studyTypeRequest"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<IEnumerable<StudyTypeDto>>> GetStudyTypes(StudyTypeRequest studyTypeRequest, string token)
        {
            try
            {
                _logger.LogInformation("Getting Study Types.");
                var validator = new TokenJwtValidator(token, ["CAT_055"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of study types query.");
                    var validate = studyTypeRequest.ValidateQuery();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _queryCatalogService.GetStudyTypes(studyTypeRequest.BusinessId, studyTypeRequest.ZoneId, studyTypeRequest.BusinessTypeId);
                        _logger.LogInformation("Study Types were obtained correctly.");
                        return Response<IEnumerable<StudyTypeDto>>.Transform(StatusCodes.Status200OK, "OK", response.Any() ? response : []);
                    }
                    else
                    {
                        _logger.LogInformation("Initial validation failed study types query.");
                        _logger.LogWarning(validate);
                        return Response<IEnumerable<StudyTypeDto>>.Transform(StatusCodes.Status400BadRequest, validate, []);
                    }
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
        /// Creación de integrador junta de consejo
        /// </summary>
        /// <param name="integratorBoardMeeting"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> AddIntegratorBoardMeeting(IntegratorBoardMeeting integratorBoardMeeting, string token)
        {
            try
            {
                _logger.LogInformation("Creating Integrator Board Meeting.");
                var validator = new TokenJwtValidator(token, ["CAT_078"]);
                integratorBoardMeeting.user = _createCatalogService.DecryptApplicationUser(integratorBoardMeeting.user ?? string.Empty);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of integrator board meeting creation.");
                    var validate = integratorBoardMeeting.ValidateCreate();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _createCatalogService.CreateIntegratorBoardMeeting
                            (
                                integratorBoardMeeting.businessId ?? 0,
                                integratorBoardMeeting.integratorBoardMeetingName ?? string.Empty,
                                integratorBoardMeeting.integratorBoardMeetingDescription ?? string.Empty,
                                integratorBoardMeeting.user ?? string.Empty,
                                integratorBoardMeeting.active ?? true
                            );
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("Integrator Board Meeting were created correctly.");
                            return Response<bool>.Transform(StatusCodes.Status200OK, "OK", true);
                        }
                        else
                        {
                            _logger.LogWarning(response);
                            return Response<bool>.Transform(StatusCodes.Status400BadRequest, response, false);
                        }
                    }
                    else
                    {
                        _logger.LogInformation("Initial validation failed integrator board meeting creation.");
                        _logger.LogWarning(validate);
                        return Response<bool>.Transform(StatusCodes.Status400BadRequest, validate, false);
                    }
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<bool>.Transform(StatusCodes.Status401Unauthorized, validacion, false);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while creating the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }
    }
}
