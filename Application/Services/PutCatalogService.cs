using GSUPAXRADARCatalogs.API.DTO;
using GSUPAXRADARCatalogs.Core.Entities;

namespace GSUPAXRADARCatalogs.Application.Services
{
    /// <summary>
    /// PutCatalogService Class
    /// </summary>
    public class PutCatalogService
    {
        private readonly UpdateCatalogService _updateCatalogService;
        private readonly ILogger<PutCatalogService> _logger;

        /// <summary>
        /// PutCatalogService Constructor
        /// </summary>
        /// <param name="updateCatalogService"></param>
        /// <param name="logger"></param>
        public PutCatalogService(UpdateCatalogService updateCatalogService, ILogger<PutCatalogService> logger)
        {
            _updateCatalogService = updateCatalogService;
            _logger = logger;
        }

        /// <summary>
        /// Actualización de negocio
        /// </summary>
        /// <param name="business"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> UpdateBusiness(Business business, string token)
        {
            try
            {
                _logger.LogInformation("Updating Business.");
                var validator = new TokenJwtValidator(token, ["CAT_056"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of business modification.");
                    var validate = business.ValidateUpdate();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _updateCatalogService.UpdateBusiness(business.BusinessId ?? 0, business.CostCenterId ?? 0, business.BusinessName ?? string.Empty, business.BusinessDescription ?? string.Empty, business.User ?? string.Empty);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("Business were updated correctly.");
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
                        _logger.LogInformation("Initial validation failed business elimination.");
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
                _logger.LogError(ex, "An error occurred while updating the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Actualización de grupo empresarial
        /// </summary>
        /// <param name="businessGroup"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> UpdateBusinessGroup(BusinessGroup businessGroup, string token)
        {
            try
            {
                _logger.LogInformation("Updating Business.");
                var validator = new TokenJwtValidator(token, ["CAT_057"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Updating Business Group.");
                    _logger.LogInformation("Initial validation of business group modification.");
                    var validate = businessGroup.ValidateUpdate();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _updateCatalogService.UpdateBusinessGroup(businessGroup.BusinessGroupId ?? 0, businessGroup.BusinessGroupNumber ?? 0, businessGroup.BusinessGroupDescription ?? string.Empty);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("Business Group were updated correctly.");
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
                        _logger.LogInformation("Initial validation failed business group modification.");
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
                _logger.LogError(ex, "An error occurred while updating the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Actualización de tipo de negocio
        /// </summary>
        /// <param name="businessType"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> UpdateBusinessType(BusinessType businessType, string token)
        {
            try
            {
                _logger.LogInformation("Updating BusinessType.");
                var validator = new TokenJwtValidator(token, ["CAT_058"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of business type modification.");
                    var validate = businessType.ValidateUpdate();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _updateCatalogService.UpdateBusinessType(businessType.BusinessTypeId ?? 0, businessType.BusinessTypeName ?? string.Empty, businessType.UpdateUser ?? string.Empty);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("BusinessType were updated correctly.");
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
                        _logger.LogInformation("Initial validation failed business type modification.");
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
                _logger.LogError(ex, "An error occurred while updating the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Actualización de tipo de cliente
        /// </summary>
        /// <param name="clientType"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> UpdateClientType(ClientType clientType, string token)
        {
            try
            {
                _logger.LogInformation("Updating ClientType.");
                var validator = new TokenJwtValidator(token, ["CAT_059"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of client type modification.");
                    var validate = clientType.ValidateUpdate();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _updateCatalogService.UpdateClientType(clientType.ClientTypeId ?? 0, clientType.ClientTypeName ?? string.Empty, clientType.UpdateUser ?? string.Empty);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("ClientType were updated correctly.");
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
                        _logger.LogInformation("Initial validation failed client type modification.");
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
                _logger.LogError(ex, "An error occurred while updating the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Actualización de centro de costos
        /// </summary>
        /// <param name="costCenter"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> UpdateCostCenter(CostCenter costCenter, string token)
        {
            try
            {
                _logger.LogInformation("Updating CostCenter.");
                var validator = new TokenJwtValidator(token, ["CAT_060"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of cost center modification.");
                    var validate = costCenter.ValidateUpdate();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _updateCatalogService.UpdateCostCenter(costCenter.CostCenterId ?? 0, costCenter.ParentCostCenterId ?? 0, costCenter.CostCenterNumber ?? string.Empty, costCenter.UpdateUser ?? string.Empty, costCenter.OpeningDate ?? DateTime.Now, costCenter.ClosingDate ?? DateTime.Now, costCenter.CostCenterDescription ?? string.Empty, costCenter.BusinessGroupId ?? 0);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("CostCenter were updated correctly.");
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
                        _logger.LogInformation("Initial validation failed cost center modification.");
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
                _logger.LogError(ex, "An error occurred while updating the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Actualización de contacto de cliente
        /// </summary>
        /// <param name="customerContact"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> UpdateCustomerContact(CustomerContact customerContact, string token)
        {
            try
            {
                _logger.LogInformation("Updating CustomerContact.");
                var validator = new TokenJwtValidator(token, ["CAT_061"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of customer contact modification.");
                    var validate = customerContact.ValidateUpdate();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _updateCatalogService.UpdateCustomerContact(customerContact.CustomerContactId ?? 0, customerContact.CustomerId ?? 0, customerContact.CustomerContactName ?? string.Empty, customerContact.Phone ?? string.Empty, customerContact.Email ?? string.Empty, customerContact.UpdateUser ?? string.Empty, customerContact.ClientTypeId ?? 0);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("CustomerContact were updated correctly.");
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
                        _logger.LogInformation("Initial validation failed customer contact modification.");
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
                _logger.LogError(ex, "An error occurred while updating the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Actualización de rubro
        /// </summary>
        /// <param name="heading"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> UpdateHeading(Heading heading, string token)
        {
            try
            {
                _logger.LogInformation("Updating Heading.");
                var validator = new TokenJwtValidator(token, ["CAT_062"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of heading modification.");
                    var validate = heading.ValidateUpdate();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _updateCatalogService.UpdateHeading(heading.HeadingId ?? 0, heading.HeadingName ?? string.Empty, heading.HeadingOtherSystemId ?? string.Empty, heading.ForResearch ?? false, heading.UpdateUser ?? string.Empty);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("Heading were updated correctly.");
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
                        _logger.LogInformation("Initial validation failed heading modification.");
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
                _logger.LogError(ex, "An error occurred while updating the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Actualización de metodologia
        /// </summary>
        /// <param name="methodology"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> UpdateMethodology(Methodology methodology, string token)
        {
            try
            {
                _logger.LogInformation("Updating Methodology.");
                var validator = new TokenJwtValidator(token, ["CAT_063"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of methodology modification.");
                    var validate = methodology.ValidateUpdate();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _updateCatalogService.UpdateMethodology(methodology);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("Methodology were updated correctly.");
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
                        _logger.LogInformation("Initial validation failed methodology modification.");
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
                _logger.LogError(ex, "An error occurred while updating the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Actualización de gasto contribución utilidad
        /// </summary>
        /// <param name="percentage"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> UpdatePercentage(Percentage percentage, string token)
        {
            try
            {
                _logger.LogInformation("Updating Percentage.");
                var validator = new TokenJwtValidator(token, ["CAT_064"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of percentage modification.");
                    var validate = percentage.ValidateUpdate();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _updateCatalogService.UpdatePercentage(percentage.PercentageId ?? 0, percentage.BusinessId ?? 0, percentage.ZoneId ?? 0, percentage.BusinessTypeId ?? 0, percentage.StudyTypeId ?? 0, percentage.GrossContribution ?? 0, percentage.Spent ?? 0, percentage.Contribution ?? 0,
                            percentage.InternalClient ?? 0, percentage.ExternalClientFirstInvoice ?? 0, percentage.ExternalClientSubsequentInvoice ?? 0, percentage.Utility ?? 0, percentage.AgencyFee ?? 0, percentage.Shared ?? false, percentage.UpdateUser ?? string.Empty);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("Percentage were updated correctly.");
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
                        _logger.LogInformation("Initial validation failed percentage modification.");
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
                _logger.LogError(ex, "An error occurred while updating the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Actualización de proceso
        /// </summary>
        /// <param name="process"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> UpdateProcess(Process process, string token)
        {
            try
            {
                _logger.LogInformation("Updating Process.");
                var validator = new TokenJwtValidator(token, ["CAT_065"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of process modification.");
                    var validate = process.ValidateUpdate();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _updateCatalogService.UpdateProcess(process.ProcessId ?? 0, process.ProcessName ?? string.Empty, process.UpdateUser ?? string.Empty);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("Process were updated correctly.");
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
                        _logger.LogInformation("Initial validation failed process modification.");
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
                _logger.LogError(ex, "An error occurred while updating the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Actualización de responsable de proyecto
        /// </summary>
        /// <param name="projectManager"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> UpdateProjectManager(ProjectManager projectManager, string token)
        {
            try
            {
                _logger.LogInformation("Updating Project Manager.");
                var validator = new TokenJwtValidator(token, ["CAT_066"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of project manager modification.");
                    var validate = projectManager.ValidateUpdate();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _updateCatalogService.UpdateProjectManager(projectManager.ProjectManagerId ?? 0, projectManager.EmployeeKey ?? string.Empty, projectManager.ProjectManagerName ?? string.Empty, projectManager.BusinessId ?? 0, projectManager.UpdateUser ?? string.Empty);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("Project Manager were updated correctly.");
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
                        _logger.LogInformation("Initial validation failed project manager modification.");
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
                _logger.LogError(ex, "An error occurred while updating the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Actualización de sociedad
        /// </summary>
        /// <param name="society"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> UpdateSociety(Society society, string token)
        {
            try
            {
                _logger.LogInformation("Updating Society.");
                var validator = new TokenJwtValidator(token, ["CAT_067"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of society modification.");
                    var validate = society.ValidateUpdate();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _updateCatalogService.UpdateSociety(society.SocietyId ?? 0, society.SocietyName ?? string.Empty, society.Rfc ?? string.Empty, society.Street ?? string.Empty, society.InnerNumber ?? string.Empty, society.OutsideNumber ?? string.Empty, society.Suburb ?? string.Empty, society.City ?? string.Empty, society.Municipality ?? string.Empty, society.CountryId ?? 0,
                            society.StateId ?? 0, society.SapNumber ?? string.Empty, society.SppiNumber ?? string.Empty, society.UpdateUser ?? string.Empty);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("Society were updated correctly.");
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
                        _logger.LogInformation("Initial validation failed society modification.");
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
                _logger.LogError(ex, "An error occurred while updating the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Actualización de estatus
        /// </summary>
        /// <param name="status"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> UpdateStatus(Status status, string token)
        {
            try
            {
                _logger.LogInformation("Updating Status.");
                var validator = new TokenJwtValidator(token, ["CAT_068"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of status modification.");
                    var validate = status.ValidateUpdate();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _updateCatalogService.UpdateStatus(status.StatusId ?? 0, status.ProcessId ?? 0, status.StatusName ?? string.Empty, status.UpdateUser ?? string.Empty);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("Status were updated correctly.");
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
                        _logger.LogInformation("Initial validation failed status modification.");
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
                _logger.LogError(ex, "An error occurred while updating the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Actualización de tipo de estudio
        /// </summary>
        /// <param name="studyType"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> UpdateStudyType(StudyType studyType, string token)
        {
            try
            {
                _logger.LogInformation("Updating StudyType.");
                var validator = new TokenJwtValidator(token, ["CAT_069"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of study type modification.");
                    var validate = studyType.ValidateUpdate();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _updateCatalogService.UpdateStudyType(studyType.StudyTypeId ?? 0, studyType.StudyTypeName ?? string.Empty, studyType.UpdateUser ?? string.Empty);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("StudyType were updated correctly.");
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
                        _logger.LogInformation("Initial validation failed study type modification.");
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
                _logger.LogError(ex, "An error occurred while updating the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Actualización de usuario
        /// </summary>
        /// <param name="user"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> UpdateUser(User user, string token)
        {
            try
            {
                _logger.LogInformation("Updating User.");
                var validator = new TokenJwtValidator(token, ["CAT_070"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of user modification.");
                    var validate = user.ValidateUpdate();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _updateCatalogService.UpdateUser(user.UserId ?? string.Empty, user.UserName ?? string.Empty, user.Email ?? string.Empty, user.Phone ?? string.Empty, user.BusinessAreaId ?? 0, user.RoleId ?? 0, user.UpdateUser ?? string.Empty, user.UserTypeId ?? 0);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("User were updated correctly.");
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
                        _logger.LogInformation("Initial validation failed user modification.");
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
                _logger.LogError(ex, "An error occurred while updating the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Actualización de tipo de usuario
        /// </summary>
        /// <param name="userType"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> UpdateUserType(UserType userType, string token)
        {
            try
            {
                _logger.LogInformation("Updating UserType.");
                var validator = new TokenJwtValidator(token, ["CAT_071"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of user type modification.");
                    var validate = userType.ValidateUpdate();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _updateCatalogService.UpdateUserType(userType.UserTypeId ?? 0, userType.UserTypeName ?? string.Empty, userType.UpdateUser ?? string.Empty);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("UserType were updated correctly.");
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
                        _logger.LogInformation("Initial validation failed user type modification.");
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
                _logger.LogError(ex, "An error occurred while updating the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Actualización de zona
        /// </summary>
        /// <param name="zone"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> UpdateZone(Zone zone, string token)
        {
            try
            {
                _logger.LogInformation("Updating Zone.");
                var validator = new TokenJwtValidator(token, ["CAT_072"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of zone modification.");
                    var validate = zone.ValidateUpdate();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _updateCatalogService.UpdateZone(zone.ZoneId ?? 0, zone.ZoneName ?? string.Empty, zone.UpdateUser ?? string.Empty);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("Zone were updated correctly.");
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
                        _logger.LogInformation("Initial validation failed zone modification.");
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
                _logger.LogError(ex, "An error occurred while updating the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Actualización de integrador junta de consejo
        /// </summary>
        /// <param name="integratorBoardMeeting"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> UpdateIntegratorBoardMeeting(IntegratorBoardMeeting integratorBoardMeeting, string token)
        {
            try
            {
                _logger.LogInformation("Updating Integrator Board Meeting.");
                var validator = new TokenJwtValidator(token, ["CAT_079"]);
                integratorBoardMeeting.user = _updateCatalogService.DecryptApplicationUser(integratorBoardMeeting.user ?? string.Empty);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of integrator board meeting modification.");
                    var validate = integratorBoardMeeting.ValidateUpdate();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _updateCatalogService.UpdateIntegratorBoardMeeting
                            (
                                integratorBoardMeeting.businessId ?? 0,
                                integratorBoardMeeting.integratorBoardMeetingId ?? 0,
                                integratorBoardMeeting.integratorBoardMeetingName ?? string.Empty,
                                integratorBoardMeeting.integratorBoardMeetingDescription ?? string.Empty,
                                integratorBoardMeeting.user ?? string.Empty
                            );
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("Integrator Board Meeting were updated correctly.");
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
                        _logger.LogInformation("Initial validation failed integrator board meeting modification.");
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
                _logger.LogError(ex, "An error occurred while updating the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

    }
}
