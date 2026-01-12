using GSUPAXRADARCatalogs.API.DTO;
using GSUPAXRADARCatalogs.Core.Entities;

namespace GSUPAXRADARCatalogs.Application.Services
{
    /// <summary>
    /// RemoveCatalogService class
    /// </summary>
    public class RemoveCatalogService
    {
        private readonly DeleteCatalogService _deleteCatalogService;
        private readonly ILogger<RemoveCatalogService> _logger;

        /// <summary>
        /// RemoveCatalogService Constructor
        /// </summary>
        /// <param name="deleteCatalogService"></param>
        /// <param name="logger"></param>
        public RemoveCatalogService(DeleteCatalogService deleteCatalogService, ILogger<RemoveCatalogService> logger)
        {
            _deleteCatalogService = deleteCatalogService;
            _logger = logger;
        }

        /// <summary>
        /// Baja de negocio
        /// </summary>
        /// <param name="business"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> DeleteBusiness(Business business, string token)
        {
            try
            {
                _logger.LogInformation("Deleting Business.");
                var validator = new TokenJwtValidator(token, ["CAT_001"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of business elimination.");
                    var validate = business.ValidateDelete();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _deleteCatalogService.DeleteBusiness(business.BusinessId ?? 0, business.User ?? string.Empty, business.Active ?? true);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("Business was deleted correctly.");
                            return Response<bool>.Transform(StatusCodes.Status200OK, "OK", true);
                        }
                        else
                        {
                            _logger.LogInformation(response);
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
                _logger.LogError(ex, "An error occurred while deleting the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Baja de grupo empresarial
        /// </summary>
        /// <param name="businessGroup"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> DeleteBusinessGroup(BusinessGroup businessGroup, string token)
        {
            try
            {
                _logger.LogInformation("Deleting Business Group.");
                var validator = new TokenJwtValidator(token, ["CAT_002"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of business group elimination.");
                    var validate = businessGroup.ValidateDelete();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _deleteCatalogService.DeleteBusinessGroup(businessGroup.BusinessGroupId ?? 0, businessGroup.Active ?? true);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("Business Group was deleted correctly.");
                            return Response<bool>.Transform(StatusCodes.Status200OK, "OK", true);
                        }
                        else
                        {
                            _logger.LogInformation(response);
                            return Response<bool>.Transform(StatusCodes.Status400BadRequest, response, false);
                        }
                    }
                    else
                    {
                        _logger.LogInformation("Initial validation failed business group elimination.");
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
                _logger.LogError(ex, "An error occurred while deleting the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Baja de tipo de negocio
        /// </summary>
        /// <param name="businessType"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> DeleteBusinessType(BusinessType businessType, string token)
        {
            try
            {
                _logger.LogInformation("Deleting BusinessType.");
                var validator = new TokenJwtValidator(token, ["CAT_003"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of business type elimination.");
                    var validate = businessType.ValidateDelete();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _deleteCatalogService.DeleteBusinessType(businessType.BusinessTypeId ?? 0, businessType.UpdateUser ?? string.Empty, businessType.Active ?? true);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("BusinessType was deleted correctly.");
                            return Response<bool>.Transform(StatusCodes.Status200OK, "OK", true);
                        }
                        else
                        {
                            _logger.LogInformation(response);
                            return Response<bool>.Transform(StatusCodes.Status400BadRequest, response, false);
                        }
                    }
                    else
                    {
                        _logger.LogInformation("Initial validation failed business type elimination.");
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
                _logger.LogError(ex, "An error occurred while deleting the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Baja de tipo de cliente
        /// </summary>
        /// <param name="clientType"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> DeleteClientType(ClientType clientType, string token)
        {
            try
            {
                _logger.LogInformation("Deleting ClientType.");
                var validator = new TokenJwtValidator(token, ["CAT_004"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of client type elimination.");
                    var validate = clientType.ValidateDelete();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _deleteCatalogService.DeleteClientType(clientType.ClientTypeId ?? 0, clientType.UpdateUser ?? string.Empty, clientType.Active ?? true);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("ClientType was deleted correctly.");
                            return Response<bool>.Transform(StatusCodes.Status200OK, "OK", true);
                        }
                        else
                        {
                            _logger.LogInformation(response);
                            return Response<bool>.Transform(StatusCodes.Status400BadRequest, response, false);
                        }
                    }
                    else
                    {
                        _logger.LogInformation("Initial validation failed client type elimination.");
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
                _logger.LogError(ex, "An error occurred while deleting the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Baja de centro de costos
        /// </summary>
        /// <param name="costCenter"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> DeleteCostCenter(CostCenter costCenter, string token)
        {
            try
            {
                _logger.LogInformation("Deleting CostCenter.");
                var validator = new TokenJwtValidator(token, ["CAT_005"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of cost center elimination.");
                    var validate = costCenter.ValidateDelete();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _deleteCatalogService.DeleteCostCenter(costCenter.CostCenterId ?? 0, costCenter.UpdateUser ?? string.Empty, costCenter.Active ?? true);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("CostCenter was deleted correctly.");
                            return Response<bool>.Transform(StatusCodes.Status200OK, "OK", true);
                        }
                        else
                        {
                            _logger.LogInformation(response);
                            return Response<bool>.Transform(StatusCodes.Status400BadRequest, response, false);
                        }
                    }
                    else
                    {
                        _logger.LogInformation("Initial validation failed cost center elimination.");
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
                _logger.LogError(ex, "An error occurred while deleting the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Baja de contacto de cliente
        /// </summary>
        /// <param name="customerContact"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> DeleteCustomerContact(CustomerContact customerContact, string token)
        {
            try
            {
                _logger.LogInformation("Deleting CustomerContact.");
                var validator = new TokenJwtValidator(token, ["CAT_006"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of customer contact elimination.");
                    var validate = customerContact.ValidateDelete();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _deleteCatalogService.DeleteCustomerContact(customerContact.CustomerContactId ?? 0, customerContact.UpdateUser ?? string.Empty, customerContact.Active ?? true);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("CustomerContact was deleted correctly.");
                            return Response<bool>.Transform(StatusCodes.Status200OK, "OK", true);
                        }
                        else
                        {
                            _logger.LogInformation(response);
                            return Response<bool>.Transform(StatusCodes.Status400BadRequest, response, false);
                        }
                    }
                    else
                    {
                        _logger.LogInformation("Initial validation failed customer contact elimination.");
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
                _logger.LogError(ex, "An error occurred while deleting the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Baja de rubro
        /// </summary>
        /// <param name="heading"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> DeleteHeading(Heading heading, string token)
        {
            try
            {
                _logger.LogInformation("Deleting Heading.");
                var validator = new TokenJwtValidator(token, ["CAT_007"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of heading elimination.");
                    var validate = heading.ValidateDelete();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _deleteCatalogService.DeleteHeading(heading.HeadingId ?? 0, heading.UpdateUser ?? string.Empty, heading.Active ?? true);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("Heading was deleted correctly.");
                            return Response<bool>.Transform(StatusCodes.Status200OK, "OK", true);
                        }
                        else
                        {
                            _logger.LogInformation(response);
                            return Response<bool>.Transform(StatusCodes.Status400BadRequest, response, false);
                        }
                    }
                    else
                    {
                        _logger.LogInformation("Initial validation failed heading elimination.");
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
                _logger.LogError(ex, "An error occurred while deleting the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Baja de metodologia
        /// </summary>
        /// <param name="methodology"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> DeleteMethodology(Methodology methodology, string token)
        {
            try
            {
                _logger.LogInformation("Deleting Methodology.");
                var validator = new TokenJwtValidator(token, ["CAT_008"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of methodology elimination.");
                    var validate = methodology.ValidateDelete();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _deleteCatalogService.DeleteMethodology(methodology.MethodologyId ?? 0, methodology.UpdateUser ?? string.Empty, methodology.Active ?? true);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("Methodology was deleted correctly.");
                            return Response<bool>.Transform(StatusCodes.Status200OK, "OK", true);
                        }
                        else
                        {
                            _logger.LogInformation(response);
                            return Response<bool>.Transform(StatusCodes.Status400BadRequest, response, false);
                        }
                    }
                    else
                    {
                        _logger.LogInformation("Initial validation failed methodology elimination.");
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
                _logger.LogError(ex, "An error occurred while deleting the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Baja de gasto contribución utilidad
        /// </summary>
        /// <param name="percentage"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> DeletePercentage(Percentage percentage, string token)
        {
            try
            {
                _logger.LogInformation("Deleting Percentage.");
                var validator = new TokenJwtValidator(token, ["CAT_009"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of percentage elimination.");
                    var validate = percentage.ValidateDelete();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _deleteCatalogService.DeletePercentage(percentage.PercentageId ?? 0, percentage.UpdateUser ?? string.Empty, percentage.Active ?? true);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("Percentage was deleted correctly.");
                            return Response<bool>.Transform(StatusCodes.Status200OK, "OK", true);
                        }
                        else
                        {
                            _logger.LogInformation(response);
                            return Response<bool>.Transform(StatusCodes.Status400BadRequest, response, false);
                        }
                    }
                    else
                    {
                        _logger.LogInformation("Initial validation failed percentage elimination.");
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
                _logger.LogError(ex, "An error occurred while deleting the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Baja de proceso
        /// </summary>
        /// <param name="process"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> DeleteProcess(Process process, string token)
        {
            try
            {
                _logger.LogInformation("Deleting Process.");
                var validator = new TokenJwtValidator(token, ["CAT_010"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of process elimination.");
                    var validate = process.ValidateDelete();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _deleteCatalogService.DeleteProcess(process.ProcessId ?? 0, process.UpdateUser ?? string.Empty, process.Active ?? true);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("Process was deleted correctly.");
                            return Response<bool>.Transform(StatusCodes.Status200OK, "OK", true);
                        }
                        else
                        {
                            _logger.LogInformation(response);
                            return Response<bool>.Transform(StatusCodes.Status400BadRequest, response, false);
                        }
                    }
                    else
                    {
                        _logger.LogInformation("Initial validation failed process elimination.");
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
                _logger.LogError(ex, "An error occurred while deleting the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Baja de responsable de proyecto
        /// </summary>
        /// <param name="projectManager"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> DeleteProjectManager(ProjectManager projectManager, string token)
        {
            try
            {
                _logger.LogInformation("Deleting Project Manager.");
                var validator = new TokenJwtValidator(token, ["CAT_011"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of project manager elimination.");
                    var validate = projectManager.ValidateDelete();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _deleteCatalogService.DeleteProjectManager(projectManager.ProjectManagerId ?? 0, projectManager.UpdateUser ?? string.Empty, projectManager.Active ?? true);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("Project Manager was deleted correctly.");
                            return Response<bool>.Transform(StatusCodes.Status200OK, "OK", true);
                        }
                        else
                        {
                            _logger.LogInformation(response);
                            return Response<bool>.Transform(StatusCodes.Status400BadRequest, response, false);
                        }
                    }
                    else
                    {
                        _logger.LogInformation("Initial validation failed project manager elimination.");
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
                _logger.LogError(ex, "An error occurred while deleting the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Baja de sociedad
        /// </summary>
        /// <param name="society"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> DeleteSociety(Society society, string token)
        {
            try
            {
                _logger.LogInformation("Deleting Society.");
                var validator = new TokenJwtValidator(token, ["CAT_012"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of society elimination.");
                    var validate = society.ValidateDelete();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _deleteCatalogService.DeleteSociety(society.SocietyId ?? 0, society.UpdateUser ?? string.Empty, society.Active ?? true);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("Society was deleted correctly.");
                            return Response<bool>.Transform(StatusCodes.Status200OK, "OK", true);
                        }
                        else
                        {
                            _logger.LogInformation(response);
                            return Response<bool>.Transform(StatusCodes.Status400BadRequest, response, false);
                        }
                    }
                    else
                    {
                        _logger.LogInformation("Initial validation failed society elimination.");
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
                _logger.LogError(ex, "An error occurred while deleting the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Baja de estatus
        /// </summary>
        /// <param name="status"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> DeleteStatus(Status status, string token)
        {
            try
            {
                _logger.LogInformation("Deleting Status.");
                var validator = new TokenJwtValidator(token, ["CAT_013"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of status elimination.");
                    var validate = status.ValidateDelete();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _deleteCatalogService.DeleteStatus(status.StatusId ?? 0, status.UpdateUser ?? string.Empty, status.Active ?? true);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("Status was deleted correctly.");
                            return Response<bool>.Transform(StatusCodes.Status200OK, "OK", true);
                        }
                        else
                        {
                            _logger.LogInformation(response);
                            return Response<bool>.Transform(StatusCodes.Status400BadRequest, response, false);
                        }
                    }
                    else
                    {
                        _logger.LogInformation("Initial validation failed status elimination.");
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
                _logger.LogError(ex, "An error occurred while deleting the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Baja de tipo de estudio
        /// </summary>
        /// <param name="studyType"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> DeleteStudyType(StudyType studyType, string token)
        {
            try
            {
                _logger.LogInformation("Deleting StudyType.");
                var validator = new TokenJwtValidator(token, ["CAT_014"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of study type elimination.");
                    var validate = studyType.ValidateDelete();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _deleteCatalogService.DeleteStudyType(studyType.StudyTypeId ?? 0, studyType.UpdateUser ?? string.Empty, studyType.Active ?? true);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("StudyType was deleted correctly.");
                            return Response<bool>.Transform(StatusCodes.Status200OK, "OK", true);
                        }
                        else
                        {
                            _logger.LogInformation(response);
                            return Response<bool>.Transform(StatusCodes.Status400BadRequest, response, false);
                        }
                    }
                    else
                    {
                        _logger.LogInformation("Initial validation failed study type elimination.");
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
                _logger.LogError(ex, "An error occurred while deleting the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Baja de usuario
        /// </summary>
        /// <param name="user"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> DeleteUser(User user, string token)
        {
            try
            {
                _logger.LogInformation("Deleting User.");
                var validator = new TokenJwtValidator(token, ["CAT_015"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of user elimination.");
                    var validate = user.ValidateDelete();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _deleteCatalogService.DeleteUser(user.UserId ?? string.Empty, user.UpdateUser ?? string.Empty);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("User was deleted correctly.");
                            return Response<bool>.Transform(StatusCodes.Status200OK, "OK", true);
                        }
                        else
                        {
                            _logger.LogInformation(response);
                            return Response<bool>.Transform(StatusCodes.Status400BadRequest, response, false);
                        }
                    }
                    else
                    {
                        _logger.LogInformation("Initial validation failed user elimination.");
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
                _logger.LogError(ex, "An error occurred while deleting the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Baja de tipo de usuario
        /// </summary>
        /// <param name="userType"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> DeleteUserType(UserType userType, string token)
        {
            try
            {
                _logger.LogInformation("Deleting UserType.");
                var validator = new TokenJwtValidator(token, ["CAT_016"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of user type elimination.");
                    var validate = userType.ValidateDelete();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _deleteCatalogService.DeleteUserType(userType.UserTypeId ?? 0, userType.UpdateUser ?? string.Empty, userType.Active ?? true);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("UserType was deleted correctly.");
                            return Response<bool>.Transform(StatusCodes.Status200OK, "OK", true);
                        }
                        else
                        {
                            ;
                            _logger.LogInformation(response);
                            return Response<bool>.Transform(StatusCodes.Status400BadRequest, response, false);
                        }
                    }
                    else
                    {
                        _logger.LogInformation("Initial validation failed user type elimination.");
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
                _logger.LogError(ex, "An error occurred while deleting the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Baja de zona
        /// </summary>
        /// <param name="zone"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> DeleteZone(Zone zone, string token)
        {
            try
            {
                _logger.LogInformation("Deleting Zone.");
                var validator = new TokenJwtValidator(token, ["CAT_017"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of zone elimination.");
                    var validate = zone.ValidateDelete();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _deleteCatalogService.DeleteZone(zone);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("Zone was deleted correctly.");
                            return Response<bool>.Transform(StatusCodes.Status200OK, "OK", true);
                        }
                        else
                        {
                            _logger.LogInformation(response);
                            return Response<bool>.Transform(StatusCodes.Status400BadRequest, response, false);
                        }
                    }
                    else
                    {
                        _logger.LogInformation("Initial validation failed zone elimination.");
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
                _logger.LogError(ex, "An error occurred while deleting the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }

        /// <summary>
        /// Baja de integrador de junta de consejo
        /// </summary>
        /// <param name="integratorBoardMeeting"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<bool>> DeleteIntegratorBoardMeeting(IntegratorBoardMeeting integratorBoardMeeting, string token)
        {
            try
            {
                _logger.LogInformation("Deleting Integrator Board Meeting.");
                var validator = new TokenJwtValidator(token, ["CAT_080"]);
                integratorBoardMeeting.user = _deleteCatalogService.DecryptApplicationUser(integratorBoardMeeting.user ?? string.Empty);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Initial validation of integrator board meeting elimination.");
                    var validate = integratorBoardMeeting.ValidateDelete();
                    if (string.IsNullOrEmpty(validate))
                    {
                        var response = await _deleteCatalogService.DeleteIntegratorBoardMeeting(integratorBoardMeeting);
                        if (string.IsNullOrEmpty(response))
                        {
                            _logger.LogInformation("Integrator Board Meeting was deleted correctly.");
                            return Response<bool>.Transform(StatusCodes.Status200OK, "OK", true);
                        }
                        else
                        {
                            _logger.LogInformation(response);
                            return Response<bool>.Transform(StatusCodes.Status400BadRequest, response, false);
                        }
                    }
                    else
                    {
                        _logger.LogInformation("Initial validation failed integrator board meeting elimination.");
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
                _logger.LogError(ex, "An error occurred while deleting the information.");
                return Response<bool>.Transform(StatusCodes.Status500InternalServerError, ex.Message, false);
            }
        }
    }
}
