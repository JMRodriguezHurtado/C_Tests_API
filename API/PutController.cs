using GSUPAXRADARCatalogs.API.DTO;
using GSUPAXRADARCatalogs.Application.Services;
using GSUPAXRADARCatalogs.Core.Entities;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace GSUPAXRADARCatalogs.API
{
    /// <summary>
    /// PutController Class
    /// </summary>
    [ApiController]
    [Route("api/catalogs/v1")]
    public class PutController : Controller
    {
        private readonly UpdateCatalogService _updateCatalogService;
        private readonly ILogger<PutController> _logger;

        /// <summary>
        /// PutController Constructor
        /// </summary>
        /// <param name="updateCatalogService"></param>
        /// <param name="logger"></param>
        public PutController(UpdateCatalogService updateCatalogService, ILogger<PutController> logger)
        {
            _updateCatalogService = updateCatalogService;
            _logger = logger;
        }

        /// <summary>
        /// Actualización de negocio
        /// </summary>
        /// <param name="business"></param>
        /// <returns></returns>
        [HttpPut("business")]
        [Authorize(Roles = "CAT_056")]
        public async Task<ActionResult<bool>> UpdateBusiness([FromBody] Business business)
        {
            try
            {
                _logger.LogInformation("Updating Business.");
                _logger.LogInformation("Initial validation of business modification.");
                var validate = business.ValidateUpdate();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _updateCatalogService.UpdateBusiness(business.BusinessId ?? 0, business.CostCenterId ?? 0, business.BusinessName ?? string.Empty, business.BusinessDescription ?? string.Empty, business.User ?? string.Empty);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("Business were updated correctly.");
                        return Ok(respuesta);
                    }
                    else
                    {
                        var respuestaWarning = new Response<bool>
                        {
                            Code = "200", //success
                            Message = response, //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = false
                        };
                        _logger.LogWarning(response);
                        return BadRequest(respuestaWarning);
                    }
                }
                else
                {
                    _logger.LogInformation("Initial validation failed business elimination.");
                    var respuestaValidation = new Response<bool>
                    {
                        Code = "400", //success
                        Message = validate, //Mensaje OK
                        Folio = Guid.NewGuid().ToString(),
                        Result = false
                    };
                    _logger.LogWarning(validate);
                    return BadRequest(respuestaValidation);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while updating the information.");
                var respuestaError = new Response<bool>
                {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid().ToString(),
                    Result = false
                };
                return StatusCode(500, respuestaError);
            }
        }

        /// <summary>
        /// Actualización de grupo empresarial
        /// </summary>
        /// <param name="businessGroup"></param>
        /// <returns></returns>
        [HttpPut("business-group")]
        [Authorize(Roles = "CAT_057")]
        public async Task<ActionResult<bool>> UpdateBusinessGroup([FromBody] BusinessGroup businessGroup)
        {
            try
            {
                _logger.LogInformation("Updating Business Group.");
                _logger.LogInformation("Initial validation of business group modification.");
                var validate = businessGroup.ValidateUpdate();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _updateCatalogService.UpdateBusinessGroup(businessGroup.BusinessGroupId ?? 0, businessGroup.BusinessGroupNumber ?? 0, businessGroup.BusinessGroupDescription ?? string.Empty);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("Business Group were updated correctly.");
                        return Ok(respuesta);
                    }
                    else
                    {
                        var respuestaWarning = new Response<bool>
                        {
                            Code = "200", //success
                            Message = response, //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = false
                        };
                        _logger.LogWarning(response);
                        return BadRequest(respuestaWarning);
                    }
                }
                else
                {
                    _logger.LogInformation("Initial validation failed business group modification.");
                    var respuestaValidation = new Response<bool>
                    {
                        Code = "400", //success
                        Message = validate, //Mensaje OK
                        Folio = Guid.NewGuid().ToString(),
                        Result = false
                    };
                    _logger.LogWarning(validate);
                    return BadRequest(respuestaValidation);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while updating the information.");
                var respuestaError = new Response<bool>
                {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid().ToString(),
                    Result = false
                };
                return StatusCode(500, respuestaError);
            }
        }

        /// <summary>
        /// Actualización de tipo de negocio
        /// </summary>
        /// <param name="businessType"></param>
        /// <returns></returns>
        [HttpPut("business-type")]
        [Authorize(Roles = "CAT_058")]
        public async Task<ActionResult<bool>> UpdateBusinessType([FromBody] BusinessType businessType)
        {
            try
            {
                _logger.LogInformation("Updating BusinessType.");
                _logger.LogInformation("Initial validation of business type modification.");
                var validate = businessType.ValidateUpdate();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _updateCatalogService.UpdateBusinessType(businessType.BusinessTypeId ?? 0, businessType.BusinessTypeName ?? string.Empty, businessType.UpdateUser ?? string.Empty);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("BusinessType were updated correctly.");
                        return Ok(respuesta);
                    }
                    else
                    {
                        var respuestaWarning = new Response<bool>
                        {
                            Code = "200", //success
                            Message = response, //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = false
                        };
                        _logger.LogWarning(response);
                        return BadRequest(respuestaWarning);
                    }
                }
                else
                {
                    _logger.LogInformation("Initial validation failed business type modification.");
                    var respuestaValidation = new Response<bool>
                    {
                        Code = "400", //success
                        Message = validate, //Mensaje OK
                        Folio = Guid.NewGuid().ToString(),
                        Result = false
                    };
                    _logger.LogWarning(validate);
                    return BadRequest(respuestaValidation);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while updating the information.");
                var respuestaError = new Response<bool>
                {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid().ToString(),
                    Result = false
                };
                return StatusCode(500, respuestaError);
            }
        }

        /// <summary>
        /// Actualización de tipo de cliente
        /// </summary>
        /// <param name="clientType"></param>
        /// <returns></returns>
        [HttpPut("client-type")]
        [Authorize(Roles = "CAT_059")]
        public async Task<ActionResult<bool>> UpdateClientType([FromBody] ClientType clientType)
        {
            try
            {
                _logger.LogInformation("Updating ClientType.");
                _logger.LogInformation("Initial validation of client type modification.");
                var validate = clientType.ValidateUpdate();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _updateCatalogService.UpdateClientType(clientType.ClientTypeId ?? 0, clientType.ClientTypeName ?? string.Empty, clientType.UpdateUser ?? string.Empty);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("ClientType were updated correctly.");
                        return Ok(respuesta);
                    }
                    else
                    {
                        var respuestaWarning = new Response<bool>
                        {
                            Code = "200", //success
                            Message = response, //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = false
                        };
                        _logger.LogWarning(response);
                        return BadRequest(respuestaWarning);
                    }
                }
                else
                {
                    _logger.LogInformation("Initial validation failed client type modification.");
                    var respuestaValidation = new Response<bool>
                    {
                        Code = "400", //success
                        Message = validate, //Mensaje OK
                        Folio = Guid.NewGuid().ToString(),
                        Result = false
                    };
                    _logger.LogWarning(validate);
                    return BadRequest(respuestaValidation);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while updating the information.");
                var respuestaError = new Response<bool>
                {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid().ToString(),
                    Result = false
                };
                return StatusCode(500, respuestaError);
            }
        }

        /// <summary>
        /// Actualización de centro de costos
        /// </summary>
        /// <param name="costCenter"></param>
        /// <returns></returns>
        [HttpPut("cost-center")]
        [Authorize(Roles = "CAT_060")]
        public async Task<ActionResult<bool>> UpdateCostCenter([FromBody] CostCenter costCenter)
        {
            try
            {
                _logger.LogInformation("Updating CostCenter.");
                _logger.LogInformation("Initial validation of cost center modification.");
                var validate = costCenter.ValidateUpdate();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _updateCatalogService.UpdateCostCenter(costCenter.CostCenterId ?? 0, costCenter.ParentCostCenterId ?? 0, costCenter.CostCenterNumber ?? string.Empty, costCenter.UpdateUser ?? string.Empty, costCenter.OpeningDate ?? DateTime.Now, costCenter.ClosingDate ?? DateTime.Now, costCenter.CostCenterDescription ?? string.Empty, costCenter.BusinessGroupId ?? 0);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("CostCenter were updated correctly.");
                        return Ok(respuesta);
                    }
                    else
                    {
                        var respuestaWarning = new Response<bool>
                        {
                            Code = "200", //success
                            Message = response, //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = false
                        };
                        _logger.LogWarning(response);
                        return BadRequest(respuestaWarning);
                    }
                }
                else
                {
                    _logger.LogInformation("Initial validation failed cost center modification.");
                    var respuestaValidation = new Response<bool>
                    {
                        Code = "400", //success
                        Message = validate, //Mensaje OK
                        Folio = Guid.NewGuid().ToString(),
                        Result = false
                    };
                    _logger.LogWarning(validate);
                    return BadRequest(respuestaValidation);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while updating the information.");
                var respuestaError = new Response<bool>
                {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid().ToString(),
                    Result = false
                };
                return StatusCode(500, respuestaError);
            }
        }

        /// <summary>
        /// Actualización de contacto de cliente
        /// </summary>
        /// <param name="customerContact"></param>
        /// <returns></returns>
        [HttpPut("customer-contact")]
        [Authorize(Roles = "CAT_061")]
        public async Task<ActionResult<bool>> UpdateCustomerContact([FromBody] CustomerContact customerContact)
        {
            try
            {
                _logger.LogInformation("Updating CustomerContact.");
                _logger.LogInformation("Initial validation of customer contact modification.");
                var validate = customerContact.ValidateUpdate();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _updateCatalogService.UpdateCustomerContact(customerContact.CustomerContactId ?? 0, customerContact.CustomerId ?? 0, customerContact.CustomerContactName ?? string.Empty, customerContact.Phone ?? string.Empty, customerContact.Email ?? string.Empty, customerContact.UpdateUser ?? string.Empty, customerContact.ClientTypeId ?? 0);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("CustomerContact were updated correctly.");
                        return Ok(respuesta);
                    }
                    else
                    {
                        var respuestaWarning = new Response<bool>
                        {
                            Code = "200", //success
                            Message = response, //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = false
                        };
                        _logger.LogWarning(response);
                        return BadRequest(respuestaWarning);
                    }
                }
                else
                {
                    _logger.LogInformation("Initial validation failed customer contact modification.");
                    var respuestaValidation = new Response<bool>
                    {
                        Code = "400", //success
                        Message = validate, //Mensaje OK
                        Folio = Guid.NewGuid().ToString(),
                        Result = false
                    };
                    _logger.LogWarning(validate);
                    return BadRequest(respuestaValidation);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while updating the information.");
                var respuestaError = new Response<bool>
                {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid().ToString(),
                    Result = false
                };
                return StatusCode(500, respuestaError);
            }
        }

        /// <summary>
        /// Actualización de rubro
        /// </summary>
        /// <param name="heading"></param>
        /// <returns></returns>
        [HttpPut("heading")]
        [Authorize(Roles = "CAT_062")]
        public async Task<ActionResult<bool>> UpdateHeading([FromBody] Heading heading)
        {
            try
            {
                _logger.LogInformation("Updating Heading.");
                _logger.LogInformation("Initial validation of heading modification.");
                var validate = heading.ValidateUpdate();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _updateCatalogService.UpdateHeading(heading.HeadingId ?? 0, heading.HeadingName ?? string.Empty, heading.HeadingOtherSystemId ?? string.Empty, heading.ForResearch ?? false, heading.UpdateUser ?? string.Empty);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("Heading were updated correctly.");
                        return Ok(respuesta);
                    }
                    else
                    {
                        var respuestaWarning = new Response<bool>
                        {
                            Code = "200", //success
                            Message = response, //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = false
                        };
                        _logger.LogWarning(response);
                        return BadRequest(respuestaWarning);
                    }
                }
                else
                {
                    _logger.LogInformation("Initial validation failed heading modification.");
                    var respuestaValidation = new Response<bool>
                    {
                        Code = "400", //success
                        Message = validate, //Mensaje OK
                        Folio = Guid.NewGuid().ToString(),
                        Result = false
                    };
                    _logger.LogWarning(validate);
                    return BadRequest(respuestaValidation);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while updating the information.");
                var respuestaError = new Response<bool>
                {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid().ToString(),
                    Result = false
                };
                return StatusCode(500, respuestaError);
            }
        }

        /// <summary>
        /// Actualización de metodologia
        /// </summary>
        /// <param name="methodology"></param>
        /// <returns></returns>
        [HttpPut("methodology")]
        [Authorize(Roles = "CAT_063")]
        public async Task<ActionResult<bool>> UpdateMethodology([FromBody] Methodology methodology)
        {
            try
            {
                _logger.LogInformation("Updating Methodology.");
                _logger.LogInformation("Initial validation of methodology modification.");
                var validate = methodology.ValidateUpdate();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _updateCatalogService.UpdateMethodology(methodology);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("Methodology were updated correctly.");
                        return Ok(respuesta);
                    }
                    else
                    {
                        var respuestaWarning = new Response<bool>
                        {
                            Code = "200", //success
                            Message = response, //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = false
                        };
                        _logger.LogWarning(response);
                        return BadRequest(respuestaWarning);
                    }
                }
                else
                {
                    _logger.LogInformation("Initial validation failed methodology modification.");
                    var respuestaValidation = new Response<bool>
                    {
                        Code = "400", //success
                        Message = validate, //Mensaje OK
                        Folio = Guid.NewGuid().ToString(),
                        Result = false
                    };
                    _logger.LogWarning(validate);
                    return BadRequest(respuestaValidation);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while updating the information.");
                var respuestaError = new Response<bool>
                {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid().ToString(),
                    Result = false
                };
                return StatusCode(500, respuestaError);
            }
        }

        /// <summary>
        /// Actualización de gasto contribución utilidad
        /// </summary>
        /// <param name="percentage"></param>
        /// <returns></returns>
        [HttpPut("percentage")]
        [Authorize(Roles = "CAT_064")]
        public async Task<ActionResult<bool>> UpdatePercentage([FromBody] Percentage percentage)
        {
            try
            {
                _logger.LogInformation("Updating Percentage.");
                _logger.LogInformation("Initial validation of percentage modification.");
                var validate = percentage.ValidateUpdate();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _updateCatalogService.UpdatePercentage(percentage.PercentageId ?? 0, percentage.BusinessId ?? 0, percentage.ZoneId ?? 0, percentage.BusinessTypeId ?? 0, percentage.StudyTypeId ?? 0, percentage.GrossContribution ?? 0, percentage.Spent ?? 0, percentage.Contribution ?? 0,
                        percentage.InternalClient ?? 0, percentage.ExternalClientFirstInvoice ?? 0, percentage.ExternalClientSubsequentInvoice ?? 0, percentage.Utility ?? 0, percentage.AgencyFee ?? 0, percentage.Shared ?? false, percentage.UpdateUser ?? string.Empty);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("Percentage were updated correctly.");
                        return Ok(respuesta);
                    }
                    else
                    {
                        var respuestaWarning = new Response<bool>
                        {
                            Code = "200", //success
                            Message = response, //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = false
                        };
                        _logger.LogWarning(response);
                        return BadRequest(respuestaWarning);
                    }
                }
                else
                {
                    _logger.LogInformation("Initial validation failed percentage modification.");
                    var respuestaValidation = new Response<bool>
                    {
                        Code = "400", //success
                        Message = validate, //Mensaje OK
                        Folio = Guid.NewGuid().ToString(),
                        Result = false
                    };
                    _logger.LogWarning(validate);
                    return BadRequest(respuestaValidation);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while updating the information.");
                var respuestaError = new Response<bool>
                {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid().ToString(),
                    Result = false
                };
                return StatusCode(500, respuestaError);
            }
        }

        /// <summary>
        /// Actualización de proceso
        /// </summary>
        /// <param name="process"></param>
        /// <returns></returns>
        [HttpPut("process")]
        [Authorize(Roles = "CAT_065")]
        public async Task<ActionResult<bool>> UpdateProcess([FromBody] Process process)
        {
            try
            {
                _logger.LogInformation("Updating Process.");
                _logger.LogInformation("Initial validation of process modification.");
                var validate = process.ValidateUpdate();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _updateCatalogService.UpdateProcess(process.ProcessId ?? 0, process.ProcessName ?? string.Empty, process.UpdateUser ?? string.Empty);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("Process were updated correctly.");
                        return Ok(respuesta);
                    }
                    else
                    {
                        var respuestaWarning = new Response<bool>
                        {
                            Code = "200", //success
                            Message = response, //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = false
                        };
                        _logger.LogWarning(response);
                        return BadRequest(respuestaWarning);
                    }
                }
                else
                {
                    _logger.LogInformation("Initial validation failed process modification.");
                    var respuestaValidation = new Response<bool>
                    {
                        Code = "400", //success
                        Message = validate, //Mensaje OK
                        Folio = Guid.NewGuid().ToString(),
                        Result = false
                    };
                    _logger.LogWarning(validate);
                    return BadRequest(respuestaValidation);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while updating the information.");
                var respuestaError = new Response<bool>
                {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid().ToString(),
                    Result = false
                };
                return StatusCode(500, respuestaError);
            }
        }

        /// <summary>
        /// Actualización de responsable de proyecto
        /// </summary>
        /// <param name="projectManager"></param>
        /// <returns></returns>
        [HttpPut("project-manager")]
        [Authorize(Roles = "CAT_066")]
        public async Task<ActionResult<bool>> UpdateProjectManager([FromBody] ProjectManager projectManager)
        {
            try
            {
                _logger.LogInformation("Updating Project Manager.");
                _logger.LogInformation("Initial validation of project manager modification.");
                var validate = projectManager.ValidateUpdate();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _updateCatalogService.UpdateProjectManager(projectManager.ProjectManagerId ?? 0, projectManager.EmployeeKey ?? string.Empty, projectManager.ProjectManagerName ?? string.Empty, projectManager.BusinessId ?? 0, projectManager.UpdateUser ?? string.Empty);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("Project Manager were updated correctly.");
                        return Ok(respuesta);
                    }
                    else
                    {
                        var respuestaWarning = new Response<bool>
                        {
                            Code = "200", //success
                            Message = response, //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = false
                        };
                        _logger.LogWarning(response);
                        return BadRequest(respuestaWarning);
                    }
                }
                else
                {
                    _logger.LogInformation("Initial validation failed project manager modification.");
                    var respuestaValidation = new Response<bool>
                    {
                        Code = "400", //success
                        Message = validate, //Mensaje OK
                        Folio = Guid.NewGuid().ToString(),
                        Result = false
                    };
                    _logger.LogWarning(validate);
                    return BadRequest(respuestaValidation);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while updating the information.");
                var respuestaError = new Response<bool>
                {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid().ToString(),
                    Result = false
                };
                return StatusCode(500, respuestaError);
            }
        }

        /// <summary>
        /// Actualización de sociedad
        /// </summary>
        /// <param name="society"></param>
        /// <returns></returns>
        [HttpPut("society")]
        [Authorize(Roles = "CAT_067")]
        public async Task<ActionResult<bool>> UpdateSociety([FromBody] Society society)
        {
            try
            {
                _logger.LogInformation("Updating Society.");
                _logger.LogInformation("Initial validation of society modification.");
                var validate = society.ValidateUpdate();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _updateCatalogService.UpdateSociety(society.SocietyId ?? 0, society.SocietyName ?? string.Empty, society.Rfc ?? string.Empty, society.Street ?? string.Empty, society.InnerNumber ?? string.Empty, society.OutsideNumber ?? string.Empty, society.Suburb ?? string.Empty, society.City ?? string.Empty, society.Municipality ?? string.Empty, society.CountryId ?? 0,
                        society.StateId ?? 0, society.SapNumber ?? string.Empty, society.SppiNumber ?? string.Empty, society.UpdateUser ?? string.Empty);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("Society were updated correctly.");
                        return Ok(respuesta);
                    }
                    else
                    {
                        var respuestaWarning = new Response<bool>
                        {
                            Code = "200", //success
                            Message = response, //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = false
                        };
                        _logger.LogWarning(response);
                        return BadRequest(respuestaWarning);
                    }
                }
                else
                {
                    _logger.LogInformation("Initial validation failed society modification.");
                    var respuestaValidation = new Response<bool>
                    {
                        Code = "400", //success
                        Message = validate, //Mensaje OK
                        Folio = Guid.NewGuid().ToString(),
                        Result = false
                    };
                    _logger.LogWarning(validate);
                    return BadRequest(respuestaValidation);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while updating the information.");
                var respuestaError = new Response<bool>
                {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid().ToString(),
                    Result = false
                };
                return StatusCode(500, respuestaError);
            }
        }

        /// <summary>
        /// Actualización de estatus
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpPut("status")]
        [Authorize(Roles = "CAT_068")]
        public async Task<ActionResult<bool>> UpdateStatus([FromBody] Status status)
        {
            try
            {
                _logger.LogInformation("Updating Status.");
                _logger.LogInformation("Initial validation of status modification.");
                var validate = status.ValidateUpdate();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _updateCatalogService.UpdateStatus(status.StatusId ?? 0, status.ProcessId ?? 0, status.StatusName ?? string.Empty, status.UpdateUser ?? string.Empty);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("Status were updated correctly.");
                        return Ok(respuesta);
                    }
                    else
                    {
                        var respuestaWarning = new Response<bool>
                        {
                            Code = "200", //success
                            Message = response, //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = false
                        };
                        _logger.LogWarning(response);
                        return BadRequest(respuestaWarning);
                    }
                }
                else
                {
                    _logger.LogInformation("Initial validation failed status modification.");
                    var respuestaValidation = new Response<bool>
                    {
                        Code = "400", //success
                        Message = validate, //Mensaje OK
                        Folio = Guid.NewGuid().ToString(),
                        Result = false
                    };
                    _logger.LogWarning(validate);
                    return BadRequest(respuestaValidation);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while updating the information.");
                var respuestaError = new Response<bool>
                {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid().ToString(),
                    Result = false
                };
                return StatusCode(500, respuestaError);
            }
        }

        /// <summary>
        /// Actualización de tipo de estudio
        /// </summary>
        /// <param name="studyType"></param>
        /// <returns></returns>
        [HttpPut("study-type")]
        [Authorize(Roles = "CAT_069")]
        public async Task<ActionResult<bool>> UpdateStudyType([FromBody] StudyType studyType)
        {
            try
            {
                _logger.LogInformation("Updating StudyType.");
                _logger.LogInformation("Initial validation of study type modification.");
                var validate = studyType.ValidateUpdate();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _updateCatalogService.UpdateStudyType(studyType.StudyTypeId ?? 0, studyType.StudyTypeName ?? string.Empty, studyType.UpdateUser ?? string.Empty);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("StudyType were updated correctly.");
                        return Ok(respuesta);
                    }
                    else
                    {
                        var respuestaWarning = new Response<bool>
                        {
                            Code = "200", //success
                            Message = response, //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = false
                        };
                        _logger.LogWarning(response);
                        return BadRequest(respuestaWarning);
                    }
                }
                else
                {
                    _logger.LogInformation("Initial validation failed study type modification.");
                    var respuestaValidation = new Response<bool>
                    {
                        Code = "400", //success
                        Message = validate, //Mensaje OK
                        Folio = Guid.NewGuid().ToString(),
                        Result = false
                    };
                    _logger.LogWarning(validate);
                    return BadRequest(respuestaValidation);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while updating the information.");
                var respuestaError = new Response<bool>
                {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid().ToString(),
                    Result = false
                };
                return StatusCode(500, respuestaError);
            }
        }

        /// <summary>
        /// Actualización de usuario
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPut("user")]
        [Authorize(Roles = "CAT_070")]
        public async Task<ActionResult<bool>> UpdateUser([FromBody] User user)
        {
            try
            {
                _logger.LogInformation("Updating User.");
                _logger.LogInformation("Initial validation of user modification.");
                var validate = user.ValidateUpdate();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _updateCatalogService.UpdateUser(user.UserId ?? string.Empty, user.UserName ?? string.Empty, user.Email ?? string.Empty, user.Phone ?? string.Empty, user.BusinessAreaId ?? 0, user.RoleId ?? 0, user.UpdateUser ?? string.Empty, user.UserTypeId ?? 0);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("User were updated correctly.");
                        return Ok(respuesta);
                    }
                    else
                    {
                        var respuestaWarning = new Response<bool>
                        {
                            Code = "200", //success
                            Message = response, //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = false
                        };
                        _logger.LogWarning(response);
                        return BadRequest(respuestaWarning);
                    }
                }
                else
                {
                    _logger.LogInformation("Initial validation failed user modification.");
                    var respuestaValidation = new Response<bool>
                    {
                        Code = "400", //success
                        Message = validate, //Mensaje OK
                        Folio = Guid.NewGuid().ToString(),
                        Result = false
                    };
                    _logger.LogWarning(validate);
                    return BadRequest(respuestaValidation);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while updating the information.");
                var respuestaError = new Response<bool>
                {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid().ToString(),
                    Result = false
                };
                return StatusCode(500, respuestaError);
            }
        }

        /// <summary>
        /// Actualización de tipo de usuario
        /// </summary>
        /// <param name="userType"></param>
        /// <returns></returns>
        [HttpPut("user-type")]
        [Authorize(Roles = "CAT_071")]
        public async Task<ActionResult<bool>> UpdateUserType([FromBody] UserType userType)
        {
            try
            {
                _logger.LogInformation("Updating UserType.");
                _logger.LogInformation("Initial validation of user type modification.");
                var validate = userType.ValidateUpdate();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _updateCatalogService.UpdateUserType(userType.UserTypeId ?? 0, userType.UserTypeName ?? string.Empty, userType.UpdateUser ?? string.Empty);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("UserType were updated correctly.");
                        return Ok(respuesta);
                    }
                    else
                    {
                        var respuestaWarning = new Response<bool>
                        {
                            Code = "200", //success
                            Message = response, //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = false
                        };
                        _logger.LogWarning(response);
                        return BadRequest(respuestaWarning);
                    }
                }
                else
                {
                    _logger.LogInformation("Initial validation failed user type modification.");
                    var respuestaValidation = new Response<bool>
                    {
                        Code = "400", //success
                        Message = validate, //Mensaje OK
                        Folio = Guid.NewGuid().ToString(),
                        Result = false
                    };
                    _logger.LogWarning(validate);
                    return BadRequest(respuestaValidation);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while updating the information.");
                var respuestaError = new Response<bool>
                {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid().ToString(),
                    Result = false
                };
                return StatusCode(500, respuestaError);
            }
        }

        /// <summary>
        /// Actualización de zona
        /// </summary>
        /// <param name="zone"></param>
        /// <returns></returns>
        [HttpPut("zone")]
        [Authorize(Roles = "CAT_072")]
        public async Task<ActionResult<bool>> UpdateZone([FromBody] Zone zone)
        {
            try
            {
                _logger.LogInformation("Updating Zone.");
                _logger.LogInformation("Initial validation of zone modification.");
                var validate = zone.ValidateUpdate();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _updateCatalogService.UpdateZone(zone.ZoneId ?? 0, zone.ZoneName ?? string.Empty, zone.UpdateUser ?? string.Empty);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("Zone were updated correctly.");
                        return Ok(respuesta);
                    }
                    else
                    {
                        var respuestaWarning = new Response<bool>
                        {
                            Code = "200", //success
                            Message = response, //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = false
                        };
                        _logger.LogWarning(response);
                        return BadRequest(respuestaWarning);
                    }
                }
                else
                {
                    _logger.LogInformation("Initial validation failed zone modification.");
                    var respuestaValidation = new Response<bool>
                    {
                        Code = "400", //success
                        Message = validate, //Mensaje OK
                        Folio = Guid.NewGuid().ToString(),
                        Result = false
                    };
                    _logger.LogWarning(validate);
                    return BadRequest(respuestaValidation);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while updating the information.");
                var respuestaError = new Response<bool>
                {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid().ToString(),
                    Result = false
                };
                return StatusCode(500, respuestaError);
            }
        }

        /// <summary>
        /// Actualización de integrador junta de consejo
        /// </summary>
        /// <param name="integratorBoardMeeting"></param>
        /// <returns></returns>
        [HttpPut("integrator-board-meeting")]
        [Authorize(Roles = "CAT_079")]
        public async Task<ActionResult<bool>> UpdateIntegratorBoardMeeting([FromBody] IntegratorBoardMeeting integratorBoardMeeting)
        {
            try
            {
                _logger.LogInformation("Updating Integrator Board Meeting.");
                _logger.LogInformation("Initial validation of integrator board meeting modification.");
                var validate = integratorBoardMeeting.ValidateUpdate();
                if (string.IsNullOrEmpty(validate))
                {
                    integratorBoardMeeting.user = _updateCatalogService.DecryptApplicationUser(integratorBoardMeeting.user ?? string.Empty);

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
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("Integrator Board Meeting were updated correctly.");
                        return Ok(respuesta);
                    }
                    else
                    {
                        var respuestaWarning = new Response<bool>
                        {
                            Code = "400", //success
                            Message = response, //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = false
                        };
                        _logger.LogWarning(response);
                        return BadRequest(respuestaWarning);
                    }
                }
                else
                {
                    _logger.LogInformation("Initial validation failed integrator board meeting modification.");
                    var respuestaValidation = new Response<bool>
                    {
                        Code = "400", //success
                        Message = validate, //Mensaje OK
                        Folio = Guid.NewGuid().ToString(),
                        Result = false
                    };
                    _logger.LogWarning(validate);
                    return BadRequest(respuestaValidation);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while updating the information.");
                var respuestaError = new Response<bool>
                {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid().ToString(),
                    Result = false
                };
                return StatusCode(500, respuestaError);
            }
        }

    }
}
