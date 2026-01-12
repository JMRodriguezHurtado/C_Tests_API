using GSUPAXRADARCatalogs.API.DTO;
using GSUPAXRADARCatalogs.Application.DTO;
using GSUPAXRADARCatalogs.Application.Services;
using GSUPAXRADARCatalogs.Core.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace GSUPAXRADARCatalogs.API
{
    /// <summary>
    /// DeleteController Class
    /// </summary>
    [ApiController]
    [Route("api/catalogs/v1")]
    public class DeleteController : Controller
    {
        private readonly DeleteCatalogService _deleteCatalogService;
        private readonly ILogger<DeleteController> _logger;

        /// <summary>
        /// DeleteController Constructor
        /// </summary>
        /// <param name="deleteCatalogService"></param>
        /// <param name="logger"></param>
        public DeleteController(DeleteCatalogService deleteCatalogService, ILogger<DeleteController> logger)
        {
            _deleteCatalogService = deleteCatalogService;
            _logger = logger;
        }

        /// <summary>
        /// Baja de negocio
        /// </summary>
        /// <param name="business"></param>
        /// <returns></returns>
        [HttpDelete("business")]
        [Authorize(Roles = "CAT_001")]
        public async Task<ActionResult<bool>> DeleteBusiness([FromBody] Business business)
        {
            try
            {
                _logger.LogInformation("Deleting Business.");
                _logger.LogInformation("Initial validation of business elimination.");
                var validate = business.ValidateDelete();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _deleteCatalogService.DeleteBusiness(business.BusinessId ?? 0, business.User ?? string.Empty, business.Active ?? true);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("Business was deleted correctly.");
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
                        _logger.LogInformation(response);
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
                _logger.LogError(ex, "An error occurred while deleting the information.");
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
        /// Baja de grupo empresarial
        /// </summary>
        /// <param name="businessGroup"></param>
        /// <returns></returns>
        [HttpDelete("business-group")]
        [Authorize(Roles = "CAT_002")]
        public async Task<ActionResult<bool>> DeleteBusinessGroup([FromBody] BusinessGroup businessGroup)
        {
            try
            {
                _logger.LogInformation("Deleting Business Group.");
                _logger.LogInformation("Initial validation of business group elimination.");
                var validate = businessGroup.ValidateDelete();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _deleteCatalogService.DeleteBusinessGroup(businessGroup.BusinessGroupId ?? 0, businessGroup.Active ?? true);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("Business Group was deleted correctly.");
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
                        _logger.LogInformation(response);
                        return BadRequest(respuestaWarning);
                    }
                }
                else
                {
                    _logger.LogInformation("Initial validation failed business group elimination.");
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
                _logger.LogError(ex, "An error occurred while deleting the information.");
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
        /// Baja de tipo de negocio
        /// </summary>
        /// <param name="businessType"></param>
        /// <returns></returns>
        [HttpDelete("business-type")]
        [Authorize(Roles = "CAT_003")]
        public async Task<ActionResult<bool>> DeleteBusinessType([FromBody] BusinessType businessType)
        {
            try
            {
                _logger.LogInformation("Deleting BusinessType.");
                _logger.LogInformation("Initial validation of business type elimination.");
                var validate = businessType.ValidateDelete();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _deleteCatalogService.DeleteBusinessType(businessType.BusinessTypeId ?? 0, businessType.UpdateUser ?? string.Empty, businessType.Active ?? true);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("BusinessType was deleted correctly.");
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
                        _logger.LogInformation(response);
                        return BadRequest(respuestaWarning);
                    }
                }
                else
                {
                    _logger.LogInformation("Initial validation failed business type elimination.");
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
                _logger.LogError(ex, "An error occurred while deleting the information.");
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
        /// Baja de tipo de cliente
        /// </summary>
        /// <param name="clientType"></param>
        /// <returns></returns>
        [HttpDelete("client-type")]
        [Authorize(Roles = "CAT_004")]
        public async Task<ActionResult<bool>> DeleteClientType([FromBody] ClientType clientType)
        {
            try
            {
                _logger.LogInformation("Deleting ClientType.");
                _logger.LogInformation("Initial validation of client type elimination.");
                var validate = clientType.ValidateDelete();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _deleteCatalogService.DeleteClientType(clientType.ClientTypeId ?? 0, clientType.UpdateUser ?? string.Empty, clientType.Active ?? true);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("ClientType was deleted correctly.");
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
                        _logger.LogInformation(response);
                        return BadRequest(respuestaWarning);
                    }
                }
                else
                {
                    _logger.LogInformation("Initial validation failed client type elimination.");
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
                _logger.LogError(ex, "An error occurred while deleting the information.");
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
        /// Baja de centro de costos
        /// </summary>
        /// <param name="costCenter"></param>
        /// <returns></returns>
        [HttpDelete("cost-center")]
        [Authorize(Roles = "CAT_005")]
        public async Task<ActionResult<bool>> DeleteCostCenter([FromBody] CostCenter costCenter)
        {
            try
            {
                _logger.LogInformation("Deleting CostCenter.");
                _logger.LogInformation("Initial validation of cost center elimination.");
                var validate = costCenter.ValidateDelete();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _deleteCatalogService.DeleteCostCenter(costCenter.CostCenterId ?? 0, costCenter.UpdateUser ?? string.Empty, costCenter.Active ?? true);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("CostCenter was deleted correctly.");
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
                        _logger.LogInformation(response);
                        return BadRequest(respuestaWarning);
                    }
                }
                else
                {
                    _logger.LogInformation("Initial validation failed cost center elimination.");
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
                _logger.LogError(ex, "An error occurred while deleting the information.");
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
        /// Baja de contacto de cliente
        /// </summary>
        /// <param name="customerContact"></param>
        /// <returns></returns>
        [HttpDelete("customer-contact")]
        [Authorize(Roles = "CAT_006")]
        public async Task<ActionResult<bool>> DeleteCustomerContact([FromBody] CustomerContact customerContact)
        {
            try
            {
                _logger.LogInformation("Deleting CustomerContact.");
                _logger.LogInformation("Initial validation of customer contact elimination.");
                var validate = customerContact.ValidateDelete();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _deleteCatalogService.DeleteCustomerContact(customerContact.CustomerContactId ?? 0, customerContact.UpdateUser ?? string.Empty, customerContact.Active ?? true);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("CustomerContact was deleted correctly.");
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
                        _logger.LogInformation(response);
                        return BadRequest(respuestaWarning);
                    }
                }
                else
                {
                    _logger.LogInformation("Initial validation failed customer contact elimination.");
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
                _logger.LogError(ex, "An error occurred while deleting the information.");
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
        /// Baja de rubro
        /// </summary>
        /// <param name="heading"></param>
        /// <returns></returns>
        [HttpDelete("heading")]
        [Authorize(Roles = "CAT_007")]
        public async Task<ActionResult<bool>> DeleteHeading([FromBody] Heading heading)
        {
            try
            {
                _logger.LogInformation("Deleting Heading.");
                _logger.LogInformation("Initial validation of heading elimination.");
                var validate = heading.ValidateDelete();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _deleteCatalogService.DeleteHeading(heading.HeadingId ?? 0, heading.UpdateUser ?? string.Empty, heading.Active ?? true);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("Heading was deleted correctly.");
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
                        _logger.LogInformation(response);
                        return BadRequest(respuestaWarning);
                    }
                }
                else
                {
                    _logger.LogInformation("Initial validation failed heading elimination.");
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
                _logger.LogError(ex, "An error occurred while deleting the information.");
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
        /// Baja de metodologia
        /// </summary>
        /// <param name="methodology"></param>
        /// <returns></returns>
        [HttpDelete("methodology")]
        [Authorize(Roles = "CAT_008")]
        public async Task<ActionResult<bool>> DeleteMethodology([FromBody] Methodology methodology)
        {
            try
            {
                _logger.LogInformation("Deleting Methodology.");
                _logger.LogInformation("Initial validation of methodology elimination.");
                var validate = methodology.ValidateDelete();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _deleteCatalogService.DeleteMethodology(methodology.MethodologyId ?? 0, methodology.UpdateUser ?? string.Empty, methodology.Active ?? true);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("Methodology was deleted correctly.");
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
                        _logger.LogInformation(response);
                        return BadRequest(respuestaWarning);
                    }
                }
                else
                {
                    _logger.LogInformation("Initial validation failed methodology elimination.");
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
                _logger.LogError(ex, "An error occurred while deleting the information.");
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
        /// Baja de gasto contribución utilidad
        /// </summary>
        /// <param name="percentage"></param>
        /// <returns></returns>
        [HttpDelete("percentage")]
        [Authorize(Roles = "CAT_009")]
        public async Task<ActionResult<bool>> DeletePercentage([FromBody] Percentage percentage)
        {
            try
            {
                _logger.LogInformation("Deleting Percentage.");
                _logger.LogInformation("Initial validation of percentage elimination.");
                var validate = percentage.ValidateDelete();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _deleteCatalogService.DeletePercentage(percentage.PercentageId ?? 0, percentage.UpdateUser ?? string.Empty, percentage.Active ?? true);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("Percentage was deleted correctly.");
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
                        _logger.LogInformation(response);
                        return BadRequest(respuestaWarning);
                    }
                }
                else
                {
                    _logger.LogInformation("Initial validation failed percentage elimination.");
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
                _logger.LogError(ex, "An error occurred while deleting the information.");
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
        /// Baja de proceso
        /// </summary>
        /// <param name="process"></param>
        /// <returns></returns>
        [HttpDelete("process")]
        [Authorize(Roles = "CAT_010")]
        public async Task<ActionResult<bool>> DeleteProcess([FromBody] Process process)
        {
            try
            {
                _logger.LogInformation("Deleting Process.");
                _logger.LogInformation("Initial validation of process elimination.");
                var validate = process.ValidateDelete();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _deleteCatalogService.DeleteProcess(process.ProcessId ?? 0, process.UpdateUser ?? string.Empty, process.Active ?? true);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("Process was deleted correctly.");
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
                        _logger.LogInformation(response);
                        return BadRequest(respuestaWarning);
                    }
                }
                else
                {
                    _logger.LogInformation("Initial validation failed process elimination.");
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
                _logger.LogError(ex, "An error occurred while deleting the information.");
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
        /// Baja de responsable de proyecto
        /// </summary>
        /// <param name="projectManager"></param>
        /// <returns></returns>
        [HttpDelete("project-manager")]
        [Authorize(Roles = "CAT_011")]
        public async Task<ActionResult<bool>> DeleteProjectManager([FromBody] ProjectManager projectManager)
        {
            try
            {
                _logger.LogInformation("Deleting Project Manager.");
                _logger.LogInformation("Initial validation of project manager elimination.");
                var validate = projectManager.ValidateDelete();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _deleteCatalogService.DeleteProjectManager(projectManager.ProjectManagerId ?? 0, projectManager.UpdateUser ?? string.Empty, projectManager.Active ?? true);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("Project Manager was deleted correctly.");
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
                        _logger.LogInformation(response);
                        return BadRequest(respuestaWarning);
                    }
                }
                else
                {
                    _logger.LogInformation("Initial validation failed project manager elimination.");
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
                _logger.LogError(ex, "An error occurred while deleting the information.");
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
        /// Baja de sociedad
        /// </summary>
        /// <param name="society"></param>
        /// <returns></returns>
        [HttpDelete("society")]
        [Authorize(Roles = "CAT_012")]
        public async Task<ActionResult<bool>> DeleteSociety([FromBody] Society society)
        {
            try
            {
                _logger.LogInformation("Deleting Society.");
                _logger.LogInformation("Initial validation of society elimination.");
                var validate = society.ValidateDelete();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _deleteCatalogService.DeleteSociety(society.SocietyId ?? 0, society.UpdateUser ?? string.Empty, society.Active ?? true);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("Society was deleted correctly.");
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
                        _logger.LogInformation(response);
                        return BadRequest(respuestaWarning);
                    }
                }
                else
                {
                    _logger.LogInformation("Initial validation failed society elimination.");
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
                _logger.LogError(ex, "An error occurred while deleting the information.");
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
        /// Baja de estatus
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpDelete("status")]
        [Authorize(Roles = "CAT_013")]
        public async Task<ActionResult<bool>> DeleteStatus([FromBody] Status status)
        {
            try
            {
                _logger.LogInformation("Deleting Status.");
                _logger.LogInformation("Initial validation of status elimination.");
                var validate = status.ValidateDelete();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _deleteCatalogService.DeleteStatus(status.StatusId ?? 0, status.UpdateUser ?? string.Empty, status.Active ?? true);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("Status was deleted correctly.");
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
                        _logger.LogInformation(response);
                        return BadRequest(respuestaWarning);
                    }
                }
                else
                {
                    _logger.LogInformation("Initial validation failed status elimination.");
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
                _logger.LogError(ex, "An error occurred while deleting the information.");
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
        /// Baja de tipo de estudio
        /// </summary>
        /// <param name="studyType"></param>
        /// <returns></returns>
        [HttpDelete("study-type")]
        [Authorize(Roles = "CAT_014")]
        public async Task<ActionResult<bool>> DeleteStudyType([FromBody] StudyType studyType)
        {
            try
            {
                _logger.LogInformation("Deleting StudyType.");
                _logger.LogInformation("Initial validation of study type elimination.");
                var validate = studyType.ValidateDelete();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _deleteCatalogService.DeleteStudyType(studyType.StudyTypeId ?? 0, studyType.UpdateUser ?? string.Empty, studyType.Active ?? true);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("StudyType was deleted correctly.");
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
                        _logger.LogInformation(response);
                        return BadRequest(respuestaWarning);
                    }
                }
                else
                {
                    _logger.LogInformation("Initial validation failed study type elimination.");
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
                _logger.LogError(ex, "An error occurred while deleting the information.");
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
        /// Baja de usuario
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpDelete("user")]
        [Authorize(Roles = "CAT_015")]
        public async Task<ActionResult<bool>> DeleteUser([FromBody] User user)
        {
            try
            {
                _logger.LogInformation("Deleting User.");
                _logger.LogInformation("Initial validation of user elimination.");
                var validate = user.ValidateDelete();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _deleteCatalogService.DeleteUser(user.UserId ?? string.Empty, user.UpdateUser ?? string.Empty);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("User was deleted correctly.");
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
                        _logger.LogInformation(response);
                        return BadRequest(respuestaWarning);
                    }
                }
                else
                {
                    _logger.LogInformation("Initial validation failed user elimination.");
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
                _logger.LogError(ex, "An error occurred while deleting the information.");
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
        /// Baja de tipo de usuario
        /// </summary>
        /// <param name="userType"></param>
        /// <returns></returns>
        [HttpDelete("user-type")]
        [Authorize(Roles = "CAT_016")]
        public async Task<ActionResult<bool>> DeleteUserType([FromBody] UserType userType)
        {
            try
            {
                _logger.LogInformation("Deleting UserType.");
                _logger.LogInformation("Initial validation of user type elimination.");
                var validate = userType.ValidateDelete();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _deleteCatalogService.DeleteUserType(userType.UserTypeId ?? 0, userType.UpdateUser ?? string.Empty, userType.Active ?? true);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("UserType was deleted correctly.");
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
                        _logger.LogInformation(response);
                        return BadRequest(respuestaWarning);
                    }
                }
                else
                {
                    _logger.LogInformation("Initial validation failed user type elimination.");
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
                _logger.LogError(ex, "An error occurred while deleting the information.");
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
        /// Baja de zona
        /// </summary>
        /// <param name="zone"></param>
        /// <returns></returns>
        [HttpDelete("zone")]
        [Authorize(Roles = "CAT_017")]
        public async Task<ActionResult<bool>> DeleteZone([FromBody] Zone zone)
        {
            try
            {
                _logger.LogInformation("Deleting Zone.");
                _logger.LogInformation("Initial validation of zone elimination.");
                var validate = zone.ValidateDelete();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _deleteCatalogService.DeleteZone(zone);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("Zone was deleted correctly.");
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
                        _logger.LogInformation(response);
                        return BadRequest(respuestaWarning);
                    }
                }
                else
                {
                    _logger.LogInformation("Initial validation failed zone elimination.");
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
                _logger.LogError(ex, "An error occurred while deleting the information.");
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
        /// Baja de integrador de junta de consejo
        /// </summary>
        /// <param name="integratorBoardMeeting"></param>
        /// <returns></returns>
        [HttpDelete("integrator-board-meeting")]
        [Authorize(Roles = "CAT_080")]
        public async Task<ActionResult<bool>> DeleteIntegratorBoardMeeting([FromBody] IntegratorBoardMeeting integratorBoardMeeting)
        {
            try
            {
                _logger.LogInformation("Deleting Integrator Board Meeting.");
                _logger.LogInformation("Initial validation of integrator board meeting elimination.");
                var validate = integratorBoardMeeting.ValidateDelete();
                if (string.IsNullOrEmpty(validate))
                {
                    integratorBoardMeeting.user = _deleteCatalogService.DecryptApplicationUser(integratorBoardMeeting.user ?? string.Empty);
                    var response = await _deleteCatalogService.DeleteIntegratorBoardMeeting(integratorBoardMeeting);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("Integrator Board Meeting was deleted correctly.");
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
                        _logger.LogInformation(response);
                        return BadRequest(respuestaWarning);
                    }
                }
                else
                {
                    _logger.LogInformation("Initial validation failed integrator board meeting elimination.");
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
                _logger.LogError(ex, "An error occurred while deleting the information.");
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
