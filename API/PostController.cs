using GSUPAXRADARCatalogs.API.DTO;
using GSUPAXRADARCatalogs.Application.DTO;
using GSUPAXRADARCatalogs.Application.Services;
using GSUPAXRADARCatalogs.Core.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GSUPAXRADARCatalogs.API
{
    /// <summary>
    /// PostController Class
    /// </summary>
    [ApiController]
    [Route("api/catalogs/v1")]
    public class PostController : Controller
    {
        private readonly CreateCatalogService _createCatalogService;
        private readonly QueryCatalogService _queryCatalogService;
        private readonly ILogger<PostController> _logger;

        /// <summary>
        /// PostController Constructor
        /// </summary>
        /// <param name="createCatalogService"></param>
        /// <param name="queryCatalogService"></param>
        /// <param name="logger"></param>
        public PostController(CreateCatalogService createCatalogService, QueryCatalogService queryCatalogService, ILogger<PostController> logger)
        {
            _createCatalogService = createCatalogService;
            _queryCatalogService = queryCatalogService;
            _logger = logger;
        }

        /// <summary>
        /// Creación de negocio
        /// </summary>
        /// <param name="business"></param>
        /// <returns></returns>
        [HttpPost("business")]
        [Authorize(Roles = "CAT_037")]
        public async Task<ActionResult<bool>> AddBusiness([FromBody] Business business)
        {
            try
            {
                _logger.LogInformation("Creating Business.");

                _logger.LogInformation("Initial validation of business creation.");
                var validate = business.ValidateCreate();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _createCatalogService.CreateBusiness(business.CostCenterId ?? 0, business.BusinessName ?? string.Empty, business.BusinessDescription ?? string.Empty, business.User ?? string.Empty, business.Active ?? true);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("Business were created correctly.");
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
                    _logger.LogInformation("Initial validation failed business creation.");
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
                _logger.LogError(ex, "An error occurred while creating the information.");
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
        /// Creación de grupo empresarial
        /// </summary>
        /// <param name="businessGroup"></param>
        /// <returns></returns>
        [HttpPost("business-group")]
        [Authorize(Roles = "CAT_038")]
        public async Task<ActionResult<bool>> AddBusinessGroup([FromBody] BusinessGroup businessGroup)
        {
            try
            {
                _logger.LogInformation("Creating Business Group.");
                _logger.LogInformation("Initial validation of business group creation.");
                var validate = businessGroup.ValidateCreate();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _createCatalogService.CreateBusinessGroup(businessGroup.BusinessGroupNumber ?? 0, businessGroup.BusinessGroupDescription ?? string.Empty, businessGroup.Active ?? true);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("Business Group were created correctly.");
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
                    _logger.LogInformation("Initial validation failed business group creation.");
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
                _logger.LogError(ex, "An error occurred while creating the information.");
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
        /// Creación de tipo de negocio
        /// </summary>
        /// <param name="businessType"></param>
        /// <returns></returns>
        [HttpPost("business-type")]
        [Authorize(Roles = "CAT_039")]
        public async Task<ActionResult<bool>> AddBusinessType([FromBody] BusinessType businessType)
        {
            try
            {
                _logger.LogInformation("Creating BusinessType.");
                _logger.LogInformation("Initial validation of business type creation.");
                var validate = businessType.ValidateCreate();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _createCatalogService.CreateBusinessType(businessType.BusinessTypeName ?? string.Empty, businessType.RegisterUser ?? string.Empty, businessType.Active ?? true);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("BusinessType were created correctly.");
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
                    _logger.LogInformation("Initial validation failed business type creation.");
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
                _logger.LogError(ex, "An error occurred while creating the information.");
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
        /// Creación de tipo de cliente
        /// </summary>
        /// <param name="clientType"></param>
        /// <returns></returns>
        [HttpPost("client-type")]
        [Authorize(Roles = "CAT_040")]
        public async Task<ActionResult<bool>> AddClientType([FromBody] ClientType clientType)
        {
            try
            {
                _logger.LogInformation("Creating ClientType.");
                _logger.LogInformation("Initial validation of client type creation.");
                var validate = clientType.ValidateCreate();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _createCatalogService.CreateClientType(clientType.ClientTypeName ?? string.Empty, clientType.RegisterUser ?? string.Empty, clientType.Active ?? true);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("ClientType were created correctly.");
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
                    _logger.LogInformation("Initial validation failed client type creation.");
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
                _logger.LogError(ex, "An error occurred while creating the information.");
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
        /// Creación de centro de costos
        /// </summary>
        /// <param name="costCenter"></param>
        /// <returns></returns>
        [HttpPost("cost-center")]
        [Authorize(Roles = "CAT_041")]
        public async Task<ActionResult<bool>> AddCostCenter([FromBody] CostCenter costCenter)
        {
            try
            {
                _logger.LogInformation("Creating CostCenter.");
                _logger.LogInformation("Initial validation of cost center creation.");
                var validate = costCenter.ValidateCreate();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _createCatalogService.CreateCostCenter(costCenter.ParentCostCenterId ?? 0, costCenter.CostCenterNumber ?? string.Empty, costCenter.RegisterUser ?? string.Empty, costCenter.Active ?? true, costCenter.OpeningDate ?? DateTime.Now, costCenter.ClosingDate ?? DateTime.Now, costCenter.CostCenterDescription ?? string.Empty, costCenter.BusinessGroupId ?? 0);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("CostCenter were created correctly.");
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
                    _logger.LogInformation("Initial validation failed cost center creation.");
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
                _logger.LogError(ex, "An error occurred while creating the information.");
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
        /// Creación de contacto de cliente
        /// </summary>
        /// <param name="customerContact"></param>
        /// <returns></returns>
        [HttpPost("customer-contact")]
        [Authorize(Roles = "CAT_042")]
        public async Task<ActionResult<bool>> AddCustomerContact([FromBody] CustomerContact customerContact)
        {
            try
            {
                _logger.LogInformation("Creating CustomerContact.");
                _logger.LogInformation("Initial validation of customer contact creation.");
                var validate = customerContact.ValidateCreate();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _createCatalogService.CreateCustomerContact(customerContact.CustomerId ?? 0, customerContact.CustomerContactName ?? string.Empty, customerContact.Phone ?? string.Empty, customerContact.Email ?? string.Empty, customerContact.RegisterUser ?? string.Empty, customerContact.Active ?? true, customerContact.ClientTypeId ?? 0);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("CustomerContact were created correctly.");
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
                    _logger.LogInformation("Initial validation failed customer contact creation.");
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
                _logger.LogError(ex, "An error occurred while creating the information.");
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
        /// Creación de rubro
        /// </summary>
        /// <param name="heading"></param>
        /// <returns></returns>
        [HttpPost("heading")]
        [Authorize(Roles = "CAT_043")]
        public async Task<ActionResult<bool>> AddHeading([FromBody] Heading heading)
        {
            try
            {
                _logger.LogInformation("Creating Heading.");
                _logger.LogInformation("Initial validation of heading creation.");
                var validate = heading.ValidateCreate();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _createCatalogService.CreateHeading(heading.HeadingName ?? string.Empty, heading.HeadingOtherSystemId ?? string.Empty, heading.ForResearch ?? true, heading.RegisterUser ?? string.Empty, heading.Active ?? true);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("Heading were created correctly.");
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
                    _logger.LogInformation("Initial validation failed heading creation.");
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
                _logger.LogError(ex, "An error occurred while creating the information.");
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
        /// Creación de metodologia
        /// </summary>
        /// <param name="methodology"></param>
        /// <returns></returns>
        [HttpPost("methodology")]
        [Authorize(Roles = "CAT_044")]
        public async Task<ActionResult<bool>> AddMethodology([FromBody] Methodology methodology)
        {
            try
            {
                _logger.LogInformation("Creating Methodology.");
                _logger.LogInformation("Initial validation of methodology creation.");
                var validate = methodology.ValidateCreate();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _createCatalogService.CreateMethodology(methodology.MethodologyName ?? string.Empty, methodology.RegisterUser ?? string.Empty, methodology.Active ?? true);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("Methodology were created correctly.");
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
                    _logger.LogInformation("Initial validation failed methodology creation.");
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
                _logger.LogError(ex, "An error occurred while creating the information.");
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
        /// Creación de gasto contribución utilidad
        /// </summary>
        /// <param name="percentage"></param>
        /// <returns></returns>
        [HttpPost("percentage")]
        [Authorize(Roles = "CAT_045")]
        public async Task<ActionResult<bool>> AddPercentage([FromBody] Percentage percentage)
        {
            try
            {
                _logger.LogInformation("Creating Percentage.");
                _logger.LogInformation("Initial validation of percentage creation.");
                var validate = percentage.ValidateCreate();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _createCatalogService.CreatePercentage(percentage.BusinessId ?? 0, percentage.ZoneId ?? 0, percentage.BusinessTypeId ?? 0, percentage.StudyTypeId ?? 0, percentage.GrossContribution ?? 0, percentage.Spent ?? 0, percentage.Contribution ?? 0, percentage.InternalClient ?? 0,
                        percentage.ExternalClientFirstInvoice ?? 0, percentage.ExternalClientSubsequentInvoice ?? 0, percentage.Utility ?? 0, percentage.AgencyFee ?? 0, percentage.Shared ?? false, percentage.RegisterUser ?? string.Empty, percentage.Active ?? true);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("Percentage were created correctly.");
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
                    _logger.LogInformation("Initial validation failed percentage creation.");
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
                _logger.LogError(ex, "An error occurred while creating the information.");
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
        /// Creación de proceso
        /// </summary>
        /// <param name="process"></param>
        /// <returns></returns>
        [HttpPost("process")]
        [Authorize(Roles = "CAT_046")]
        public async Task<ActionResult<bool>> AddProcess([FromBody] Process process)
        {
            try
            {
                _logger.LogInformation("Creating Process.");
                _logger.LogInformation("Initial validation of Process Creation.");
                var validate = process.ValidateCreate();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _createCatalogService.CreateProcess(process.ProcessName ?? string.Empty, process.RegisterUser ?? string.Empty, process.Active ?? true);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("Process were created correctly.");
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
                    _logger.LogInformation("Initial validation failed percentage creation.");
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
                _logger.LogError(ex, "An error occurred while creating the information.");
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
        /// Creación de responsable de proyecto
        /// </summary>
        /// <param name="projectManager"></param>
        /// <returns></returns>
        [HttpPost("project-manager")]
        [Authorize(Roles = "CAT_047")]
        public async Task<ActionResult<bool>> AddProjectManager([FromBody] ProjectManager projectManager)
        {
            try
            {
                _logger.LogInformation("Creating Project Manager.");
                _logger.LogInformation("Initial validation of project manager creation.");
                var validate = projectManager.ValidateCreate();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _createCatalogService.CreateProjectManager(projectManager.EmployeeKey ?? string.Empty, projectManager.ProjectManagerName ?? string.Empty, projectManager.BusinessId ?? 0, projectManager.RegisterUser ?? string.Empty, projectManager.Active ?? true);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("Project Manager were created correctly.");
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
                    _logger.LogInformation("Initial validation failed project manager creation.");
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
                _logger.LogError(ex, "An error occurred while creating the information.");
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
        /// Creación de sociedad
        /// </summary>
        /// <param name="society"></param>
        /// <returns></returns>
        [HttpPost("society")]
        [Authorize(Roles = "CAT_048")]
        public async Task<ActionResult<bool>> AddSociety([FromBody] Society society)
        {
            try
            {
                _logger.LogInformation("Creating Society.");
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
                    _logger.LogInformation("Initial validation failed society creation.");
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
                _logger.LogError(ex, "An error occurred while creating the information.");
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
        /// Creación de estatus
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpPost("status")]
        [Authorize(Roles = "CAT_049")]
        public async Task<ActionResult<bool>> AddStatus([FromBody] Status status)
        {
            try
            {
                _logger.LogInformation("Creating Status.");
                _logger.LogInformation("Initial validation of status creation.");
                var validate = status.ValidateCreate();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _createCatalogService.CreateStatus(status.ProcessId ?? 0, status.StatusName ?? string.Empty, status.RegisterUser ?? string.Empty, status.Active ?? true);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("Status were created correctly.");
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
                    _logger.LogInformation("Initial validation failed status creation.");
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
                _logger.LogError(ex, "An error occurred while creating the information.");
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
        /// Creación de tipo de estudio
        /// </summary>
        /// <param name="studyType"></param>
        /// <returns></returns>
        [HttpPost("study-type")]
        [Authorize(Roles = "CAT_050")]
        public async Task<ActionResult<bool>> AddStudyType([FromBody] StudyType studyType)
        {
            try
            {
                _logger.LogInformation("Creating StudyType.");
                _logger.LogInformation("Initial validation study type creation.");
                var validate = studyType.ValidateCreate();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _createCatalogService.CreateStudyType(studyType.StudyTypeName ?? string.Empty, studyType.RegisterUser ?? string.Empty, studyType.Active ?? true);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("StudyType were created correctly.");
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
                    _logger.LogInformation("Initial validation failed study type creation.");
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
                _logger.LogError(ex, "An error occurred while creating the information.");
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
        /// Creación de usuario
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPost("user")]
        [Authorize(Roles = "CAT_051")]
        public async Task<ActionResult<bool>> AddUser([FromBody] User user)
        {
            try
            {
                _logger.LogInformation("Creating User.");
                _logger.LogInformation("Initial validation of user creation.");
                var validate = user.ValidateCreate();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _createCatalogService.CreateUser(user.UserId ?? string.Empty, user.UserName ?? string.Empty, user.Email ?? string.Empty, user.Phone ?? string.Empty, user.BusinessAreaId ?? 0, user.RoleId ?? 0, user.RegisterUser ?? string.Empty, user.UserTypeId ?? 0);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("User were created correctly.");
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
                    _logger.LogInformation("Initial validation failed user creation.");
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
                _logger.LogError(ex, "An error occurred while creating the information.");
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
        /// Creación de tipo de usuario
        /// </summary>
        /// <param name="userType"></param>
        /// <returns></returns>
        [HttpPost("user-type")]
        [Authorize(Roles = "CAT_052")]
        public async Task<ActionResult<bool>> AddUserType([FromBody] UserType userType)
        {
            try
            {
                _logger.LogInformation("Creating UserType.");
                _logger.LogInformation("Initial validation of user type creation.");
                var validate = userType.ValidateCreate();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _createCatalogService.CreateUserType(userType.UserTypeName ?? string.Empty, userType.RegisterUser ?? string.Empty, userType.Active ?? true);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("UserType were created correctly.");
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
                    _logger.LogInformation("Initial validation failed user type creation.");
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
                _logger.LogError(ex, "An error occurred while creating the information.");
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
        /// Creación de zona
        /// </summary>
        /// <param name="zone"></param>
        /// <returns></returns>
        [HttpPost("zone")]
        [Authorize(Roles = "CAT_053")]
        public async Task<ActionResult<bool>> AddZone([FromBody] Zone zone)
        {
            try
            {
                _logger.LogInformation("Creating Zone.");
                _logger.LogInformation("Initial validation of zone creation.");
                var validate = zone.ValidateCreate();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _createCatalogService.CreateZone(zone.ZoneName ?? string.Empty, zone.RegisterUser ?? string.Empty, zone.Active ?? true);
                    if (string.IsNullOrEmpty(response))
                    {
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("Zone were created correctly.");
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
                    _logger.LogInformation("Initial validation failed zone creation.");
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
                _logger.LogError(ex, "An error occurred while creating the information.");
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
        /// Consulta de contactos de cliente
        /// </summary>
        /// <param name="customerContactRequest"></param>
        /// <returns></returns>
        [HttpPost("customer-contacts")]
        [Authorize(Roles = "CAT_054")]
        public async Task<ActionResult<IEnumerable<CustomerContactDto>>> GetCustomerContacts([FromBody] CustomerContactRequest customerContactRequest)
        {
            try
            {
                _logger.LogInformation("Getting Customer Contacts.");
                _logger.LogInformation("Initial validation of contacts query.");
                var validate = customerContactRequest.ValidateQuery();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _queryCatalogService.GetCustomerContacts(customerContactRequest.CustomerId, customerContactRequest.CustomerTypeId, customerContactRequest.ContactId);
                    var respuesta = new Response<IEnumerable<CustomerContactDto>>
                    {
                        Code = "200", //success
                        Message = "OK", //Mensaje OK
                        Folio = Guid.NewGuid().ToString(),
                        Result = response.Any() ? response : new List<CustomerContactDto>()
                    };
                    _logger.LogInformation("Customer Contacts were obtained correctly.");
                    return Ok(respuesta);
                }
                else
                {
                    _logger.LogInformation("Initial validation failed contacts query.");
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
                _logger.LogError(ex, "An error occurred while obtaining the information.");
                var respuestaError = new Response<object>
                {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid().ToString(),
                    Result = new List<CustomerContactDto>()
                };
                return StatusCode(500, respuestaError);
            }
        }

        /// <summary>
        /// Consulta de tipos de estudio
        /// </summary>
        /// <param name="studyTypeRequest"></param>
        /// <returns></returns>
        [HttpPost("study-types")]
        [Authorize(Roles = "CAT_055")]
        public async Task<ActionResult<IEnumerable<StudyTypeDto>>> GetStudyTypes(StudyTypeRequest studyTypeRequest)
        {
            try
            {
                _logger.LogInformation("Getting Study Types.");
                _logger.LogInformation("Initial validation of study types query.");
                var validate = studyTypeRequest.ValidateQuery();
                if (string.IsNullOrEmpty(validate))
                {
                    var response = await _queryCatalogService.GetStudyTypes(studyTypeRequest.BusinessId, studyTypeRequest.ZoneId, studyTypeRequest.BusinessTypeId);
                    var respuesta = new Response<IEnumerable<StudyTypeDto>>
                    {
                        Code = "200", //success
                        Message = "OK", //Mensaje OK
                        Folio = Guid.NewGuid().ToString(),
                        Result = response.Any() ? response : new List<StudyTypeDto>()
                    };
                    _logger.LogInformation("Study Types were obtained correctly.");
                    return Ok(respuesta);
                }
                else
                {
                    _logger.LogInformation("Initial validation failed study types query.");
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
                _logger.LogError(ex, "An error occurred while obtaining the information.");
                var respuestaError = new Response<object>
                {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid().ToString(),
                    Result = new List<StudyTypeDto>()
                };
                return StatusCode(500, respuestaError);
            }
        }

        /// <summary>
        /// Creación de integrador junta de consejo
        /// </summary>
        /// <param name="integratorBoardMeeting"></param>
        /// <returns></returns>
        [HttpPost("integrator-board-meeting")]
        [Authorize(Roles = "CAT_078")]
        public async Task<ActionResult<bool>> AddIntegratorBoardMeeting([FromBody] IntegratorBoardMeeting integratorBoardMeeting)
        {
            try
            {
                _logger.LogInformation("Creating Integrator Board Meeting.");
                _logger.LogInformation("Initial validation of integrator board meeting creation.");
                var validate = integratorBoardMeeting.ValidateCreate();
                if (string.IsNullOrEmpty(validate))
                {
                    //string user = _createCatalogService.EncryptData(integratorBoardMeeting.user);
                    integratorBoardMeeting.user = _createCatalogService.DecryptApplicationUser(integratorBoardMeeting.user ?? string.Empty);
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
                        var respuesta = new Response<bool>
                        {
                            Code = "200", //success
                            Message = "OK", //Mensaje OK
                            Folio = Guid.NewGuid().ToString(),
                            Result = true
                        };
                        _logger.LogInformation("Integrator Board Meeting were created correctly.");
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
                    _logger.LogInformation("Initial validation failed integrator board meeting creation.");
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
                _logger.LogError(ex, "An error occurred while creating the information.");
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
