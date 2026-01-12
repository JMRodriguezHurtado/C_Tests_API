using GSUPAXRADARCatalogs.API.DTO;
using GSUPAXRADARCatalogs.Application.DTO;
using GSUPAXRADARCatalogs.Application.Services;
using GSUPAXRADARCatalogs.Core.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Timeouts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.ResponseCaching;

namespace GSUPAXRADARCatalogs.API
{
    /// <summary>
    /// GetController Class
    /// </summary>
    [Authorize]
    [ApiController]
    [Route( "api/catalogs" )]
    public class GetController : Controller
    {
        private readonly QueryCatalogService _queryCatalogService;
        private readonly ILogger<GetController> _logger;

        /// <summary>
        /// GetController Constructor
        /// </summary>
        /// <param name="queryCatalogService"></param>
        /// <param name="logger"></param>
        public GetController( QueryCatalogService queryCatalogService, ILogger<GetController> logger ) {
            _queryCatalogService = queryCatalogService;
            _logger = logger;
        }

        /// <summary>
        /// Consulta de negocios
        /// </summary>
        /// <returns></returns>
        [HttpGet( "v1/business" )]
        [Authorize(Roles = "CAT_018")]
        public async Task<ActionResult<IEnumerable<BusinessDto>>> GetBusiness( ) {
            try {
                _logger.LogInformation( "Getting Business." );
                var response = await _queryCatalogService.GetBusiness( );
                var respuesta = new Response<IEnumerable<BusinessDto>> {
                    Code = "200", //success
                    Message = "OK", //Mensaje OK
                    Folio = Guid.NewGuid( ).ToString( ),
                    Result = response.Any( ) ? response : new List<BusinessDto>( )
                };
                _logger.LogInformation( "Business were obtained correctly." );
                return Ok( respuesta );
            } catch( Exception ex ) {
                // log4net
                _logger.LogError( ex, "An error occurred while obtaining the information." );
                var respuestaError = new Response<object> {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid( ).ToString( ),
                    Result = new List<BusinessDto>( )
                };
                return StatusCode( 500, respuestaError );
            }
        }

        /// <summary>
        /// Consulta de grupos empresariales
        /// </summary>
        /// <returns></returns>
        [HttpGet( "v1/business-groups" )]
        [Authorize(Roles = "CAT_019")]
        public async Task<ActionResult<IEnumerable<BusinessGroupDto>>> GetBusinessGroups( ) {
            try {
                _logger.LogInformation( "Getting Business Groups." );
                var response = await _queryCatalogService.GetBusinessGroups( );
                var respuesta = new Response<IEnumerable<BusinessGroupDto>> {
                    Code = "200", //success
                    Message = "OK", //Mensaje OK
                    Folio = Guid.NewGuid( ).ToString( ),
                    Result = response.Any( ) ? response : new List<BusinessGroupDto>( )
                };
                _logger.LogInformation( "Business Groups were obtained correctly." );
                return Ok( respuesta );
            } catch( Exception ex ) {
                // log4net
                _logger.LogError( ex, "An error occurred while obtaining the information." );
                var respuestaError = new Response<object> {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid( ).ToString( ),
                    Result = new List<BusinessGroupDto>( )
                };
                return StatusCode( 500, respuestaError );
            }
        }

        /// <summary>
        /// Consulta de tipos de negocio
        /// </summary>
        /// <returns></returns>
        [HttpGet( "v1/business-types" )]
        [Authorize(Roles = "CAT_020")]
        public async Task<ActionResult<IEnumerable<BusinessTypeDto>>> GetBusinessTypes( ) {
            try {
                _logger.LogInformation( "Getting Business Types." );
                var response = await _queryCatalogService.GetBusinessTypes( );
                var respuesta = new Response<IEnumerable<BusinessTypeDto>> {
                    Code = "200", //success
                    Message = "OK", //Mensaje OK
                    Folio = Guid.NewGuid( ).ToString( ),
                    Result = response.Any( ) ? response : new List<BusinessTypeDto>( )
                };
                _logger.LogInformation( "Business Types were obtained correctly." );
                return Ok( respuesta );
            } catch( Exception ex ) {
                // log4net
                _logger.LogError( ex, "An error occurred while obtaining the information." );
                var respuestaError = new Response<object> {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid( ).ToString( ),
                    Result = new List<BusinessTypeDto>( )
                };
                return StatusCode( 500, respuestaError );
            }
        }

        /// <summary>
        /// Consulta de tipos de negocio por negocio
        /// </summary>
        /// <param name="businessId"></param>
        /// <returns></returns>
        [HttpGet( "v1/business-types/{businessId}" )]
        [Authorize(Roles = "CAT_021")]
        public async Task<ActionResult<IEnumerable<BusinessTypeDto>>> GetBusinessTypes( int businessId ) {
            try {
                _logger.LogInformation( "Getting Business Types." );
                var response = await _queryCatalogService.GetBusinessTypes( businessId );
                var respuesta = new Response<IEnumerable<BusinessTypeDto>> {
                    Code = "200", //success
                    Message = "OK", //Mensaje OK
                    Folio = Guid.NewGuid( ).ToString( ),
                    Result = response.Any( ) ? response : new List<BusinessTypeDto>( )
                };
                _logger.LogInformation( "Business Types were obtained correctly." );
                return Ok( respuesta );
            } catch( Exception ex ) {
                // log4net
                _logger.LogError( ex, "An error occurred while obtaining the information." );
                var respuestaError = new Response<object> {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid( ).ToString( ),
                    Result = new List<BusinessTypeDto>( )
                };
                return StatusCode( 500, respuestaError );
            }
        }

        /// <summary>
        /// Consulta de todos los clientes
        /// </summary>
        /// <returns></returns>
        [HttpGet("v1/clients-all")]
        [Authorize(Roles = "CAT_074")]
        public async Task<ActionResult<IEnumerable<ClientIntegrationDto>>> GetClientsAll()
        {
            try
            {
                _logger.LogInformation("Getting Clients All.");
                var response = await _queryCatalogService.GetClientsAll();
                var respuesta = new Response<IEnumerable<ClientIntegrationDto>>
                {
                    Code = "200", //success
                    Message = "OK", //Mensaje OK
                    Folio = Guid.NewGuid().ToString(),
                    Result = response.Any() ? response : new List<ClientIntegrationDto>()
                };
                _logger.LogInformation("Clients all were obtained correctly.");
                return Ok(respuesta);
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
                    Result = new List<ClientIntegrationDto>()
                };
                return StatusCode(500, respuestaError);
            }
        }

        /// <summary>
        /// Consulta de tipos de cliente
        /// </summary>
        /// <returns></returns>
        [HttpGet( "v1/client-types" )]
        [Authorize(Roles = "CAT_022")]
        public async Task<ActionResult<IEnumerable<ClientTypeDto>>> GetClientTypes( ) {
            try {
                _logger.LogInformation( "Getting Client Types." );
                var response = await _queryCatalogService.GetClientTypes( );
                var respuesta = new Response<IEnumerable<ClientTypeDto>> {
                    Code = "200", //success
                    Message = "OK", //Mensaje OK
                    Folio = Guid.NewGuid( ).ToString( ),
                    Result = response.Any( ) ? response : new List<ClientTypeDto>( )
                };
                _logger.LogInformation( "Client Types were obtained correctly." );
                return Ok( respuesta );
            } catch( Exception ex ) {
                // log4net
                _logger.LogError( ex, "An error occurred while obtaining the information." );
                var respuestaError = new Response<object> {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid( ).ToString( ),
                    Result = new List<ClientTypeDto>( )
                };
                return StatusCode( 500, respuestaError );
            }
        }

        /// <summary>
        /// Consulta de centros de costo
        /// </summary>
        /// <returns></returns>
        [HttpGet( "v1/cost-centers" )]
        [Authorize(Roles = "CAT_023")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<CostCenterDto>>> GetCostCenters(int page, int pageSize) {
            try {
                _logger.LogInformation( "Getting Cost Centers." );
                var response = await _queryCatalogService.GetCostCenters( );
                var data = response
                    .OrderBy(x => x.CostCenterId)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
                var respuesta = new Response<IEnumerable<CostCenterDto>> {
                    Code = "200", //success
                    Message = "OK", //Mensaje OK
                    Folio = Guid.NewGuid( ).ToString( ),
                    Result = data.Any( ) ? data : new List<CostCenterDto>( )
                };
                _logger.LogInformation( "Cost Centers were obtained correctly." );
                return Ok( respuesta );
            } catch( Exception ex ) {
                // log4net
                _logger.LogError( ex, "An error occurred while obtaining the information." );
                var respuestaError = new Response<object> {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid( ).ToString( ),
                    Result = new List<CostCenterDto>( )
                };
                return StatusCode( 500, respuestaError );
            }
        }

        /// <summary>
        /// Consulta de centros de costo por nombre de cetro de costos
        /// </summary>
        /// <param name="costCenterNumber"></param>
        /// <returns></returns>
        [HttpGet( "v1/cost-centers/{costCenterNumber}" )]
        [Authorize(Roles = "CAT_024")]
        public async Task<ActionResult<IEnumerable<CostCenterDto>>> GetCostCenters( string costCenterNumber ) {
            try {
                _logger.LogInformation( "Getting Cost Centers." );
                var response = await _queryCatalogService.GetCostCenters( costCenterNumber );
                var respuesta = new Response<IEnumerable<CostCenterDto>> {
                    Code = "200", //success
                    Message = "OK", //Mensaje OK
                    Folio = Guid.NewGuid( ).ToString( ),
                    Result = response.Any( ) ? response : new List<CostCenterDto>( )
                };
                _logger.LogInformation( "Cost Centers were obtained correctly." );
                return Ok( respuesta );
            } catch( Exception ex ) {
                // log4net
                _logger.LogError( ex, "An error occurred while obtaining the information." );
                var respuestaError = new Response<object> {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid( ).ToString( ),
                    Result = new List<CostCenterDto>( )
                };
                return StatusCode( 500, respuestaError );
            }
        }

        /// <summary>
        /// Consulta de tipos de moneda
        /// </summary>
        /// <returns></returns>
        [HttpGet("v1/currency-types")]
        [Authorize(Roles = "CAT_075")]
        public async Task<ActionResult<IEnumerable<CurrencyTypeDto>>> GetCurrencyTypes()
        {
            try
            {
                _logger.LogInformation("Getting Currency Types.");
                var response = await _queryCatalogService.GetCurrencyTypes();
                var respuesta = new Response<IEnumerable<CurrencyTypeDto>>
                {
                    Code = "200", //success
                    Message = "OK", //Mensaje OK
                    Folio = Guid.NewGuid().ToString(),
                    Result = response.Any() ? response : new List<CurrencyTypeDto>()
                };
                _logger.LogInformation("Currency Types were obtained correctly.");
                return Ok(respuesta);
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
                    Result = new List<CurrencyTypeDto>()
                };
                return StatusCode(500, respuestaError);
            }
        }

        /// <summary>
        /// Consulta de rubros
        /// </summary>
        /// <returns></returns>
        [HttpGet( "v1/headings" )]
        [Authorize(Roles = "CAT_025")]
        public async Task<ActionResult<IEnumerable<HeadingDto>>> GetHeadings( ) {
            try {
                _logger.LogInformation( "Getting Headings." );
                var response = await _queryCatalogService.GetHeadings( );
                var respuesta = new Response<IEnumerable<HeadingDto>> {
                    Code = "200", //success
                    Message = "OK", //Mensaje OK
                    Folio = Guid.NewGuid( ).ToString( ),
                    Result = response.Any( ) ? response : new List<HeadingDto>( )
                };
                _logger.LogInformation( "Headings were obtained correctly." );
                return Ok( respuesta );
            } catch( Exception ex ) {
                // log4net
                _logger.LogError( ex, "An error occurred while obtaining the information." );
                var respuestaError = new Response<object> {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid( ).ToString( ),
                    Result = new List<HeadingDto>( )
                };
                return StatusCode( 500, respuestaError );
            }
        }

        /// <summary>
        /// Consulta de metodologías
        /// </summary>
        /// <returns></returns>
        [HttpGet( "v1/methodologies" )]
        [Authorize(Roles = "CAT_026")]
        public async Task<ActionResult<IEnumerable<MethodologyDto>>> GetMethodologies( ) {
            try {
                _logger.LogInformation( "Getting Methodologies." );
                var response = await _queryCatalogService.GetMethodologies( );
                var respuesta = new Response<IEnumerable<MethodologyDto>> {
                    Code = "200", //success
                    Message = "OK", //Mensaje OK
                    Folio = Guid.NewGuid( ).ToString( ),
                    Result = response.Any( ) ? response : new List<MethodologyDto>( )
                };
                _logger.LogInformation( "Methodologies were obtained correctly." );
                return Ok( respuesta );
            } catch( Exception ex ) {
                // log4net
                _logger.LogError( ex, "An error occurred while obtaining the information." );
                var respuestaError = new Response<object> {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid( ).ToString( ),
                    Result = new List<MethodologyDto>( )
                };
                return StatusCode( 500, respuestaError );
            }
        }

        /// <summary>
        /// Consulta de gasto contribución utilidad
        /// </summary>
        /// <returns></returns>
        [HttpGet( "v1/percentages" )]
        [Authorize(Roles = "CAT_027")]
        public async Task<ActionResult<IEnumerable<PercentageDto>>> GetPercentages( ) {
            try {
                _logger.LogInformation( "Getting Percentages." );
                var response = await _queryCatalogService.GetPercentages( );
                var respuesta = new Response<IEnumerable<PercentageDto>> {
                    Code = "200", //success
                    Message = "OK", //Mensaje OK
                    Folio = Guid.NewGuid( ).ToString( ),
                    Result = response.Any( ) ? response : new List<PercentageDto>( )
                };
                _logger.LogInformation( "Percentages were obtained correctly." );
                return Ok( respuesta );
            } catch( Exception ex ) {
                // log4net
                _logger.LogError( ex, "An error occurred while obtaining the information." );
                var respuestaError = new Response<object> {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid( ).ToString( ),
                    Result = new List<PercentageDto>( )
                };
                return StatusCode( 500, respuestaError );
            }
        }

        /// <summary>
        /// Consulta de procesos
        /// </summary>
        /// <returns></returns>
        [HttpGet( "v1/process" )]
        [Authorize(Roles = "CAT_028")]
        public async Task<ActionResult<IEnumerable<ProcessDto>>> GetProcess( ) {
            try {
                _logger.LogInformation( "Getting Process." );
                var response = await _queryCatalogService.GetProcess( );
                var respuesta = new Response<IEnumerable<ProcessDto>> {
                    Code = "200", //success
                    Message = "OK", //Mensaje OK
                    Folio = Guid.NewGuid( ).ToString( ),
                    Result = response.Any( ) ? response : new List<ProcessDto>( )
                };
                _logger.LogInformation( "Process were obtained correctly." );
                return Ok( respuesta );
            } catch( Exception ex ) {
                // log4net
                _logger.LogError( ex, "An error occurred while obtaining the information." );
                var respuestaError = new Response<object> {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid( ).ToString( ),
                    Result = new List<ProcessDto>( )
                };
                return StatusCode( 500, respuestaError );
            }
        }

        /// <summary>
        /// Consulta el detalle de los responsables de negocio por id
        /// </summary>
        /// <param name="businessId"></param>
        /// <returns></returns>
        [HttpGet( "v1/project-managers/{businessId}" )]
        [Authorize(Roles = "CAT_029")]
        public async Task<ActionResult<IEnumerable<ProjectManagerDto>>> GetProjectManagers( int businessId ) {
            try {
                _logger.LogInformation( "Getting Project Managers." );
                var response = await _queryCatalogService.GetProjectManagers( businessId );
                var respuesta = new Response<IEnumerable<ProjectManagerDto>> {
                    Code = "200", //success
                    Message = "OK", //Mensaje OK
                    Folio = Guid.NewGuid( ).ToString( ),
                    Result = response.Any( ) ? response : new List<ProjectManagerDto>( )
                };
                _logger.LogInformation( "Project Managers were obtained correctly." );
                return Ok( respuesta );
            } catch( Exception ex ) {
                // log4net
                _logger.LogError( ex, "An error occurred while obtaining the information." );
                var respuestaError = new Response<object> {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid( ).ToString( ),
                    Result = new List<ProjectManagerDto>( )
                };
                return StatusCode( 500, respuestaError );
            }
        }

        /// <summary>
        /// Consulta el detalle de los responsables de negocio por id y clave de empleado
        /// </summary>
        /// <param name="projectManagerId"></param>
        /// <param name="employeeKey"></param>
        /// <returns></returns>
        [HttpGet( "v1/project-managers/{projectManagerId}/employees/{employeeKey}" )]
        [Authorize(Roles = "CAT_030")]
        public async Task<ActionResult<IEnumerable<ProjectManagerDto>>> GetProjectManagers( int projectManagerId, string employeeKey ) {
            try {
                _logger.LogInformation( "Getting Project Managers." );
                var response = await _queryCatalogService.GetProjectManagers( projectManagerId, employeeKey );
                var respuesta = new Response<IEnumerable<ProjectManagerDto>> {
                    Code = "200", //success
                    Message = "OK", //Mensaje OK
                    Folio = Guid.NewGuid( ).ToString( ),
                    Result = response.Any( ) ? response : new List<ProjectManagerDto>( )
                };
                _logger.LogInformation( "Project Managers were obtained correctly." );
                return Ok( respuesta );
            } catch( Exception ex ) {
                // log4net
                _logger.LogError( ex, "An error occurred while obtaining the information." );
                var respuestaError = new Response<object> {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid( ).ToString( ),
                    Result = new List<ProjectManagerDto>( )
                };
                return StatusCode( 500, respuestaError );
            }
        }

        /// <summary>
        /// Consulta de tipos de ahorro
        /// </summary>
        /// <returns></returns>
        [HttpGet("v1/savings-types")]
        [Authorize(Roles = "CAT_076")]
        public async Task<ActionResult<IEnumerable<SavingsTypeDto>>> GetSavingsTypes()
        {
            try
            {
                _logger.LogInformation("Getting Savings Types.");
                var response = await _queryCatalogService.GetSavingsTypes();
                var respuesta = new Response<IEnumerable<SavingsTypeDto>>
                {
                    Code = "200", //success
                    Message = "OK", //Mensaje OK
                    Folio = Guid.NewGuid().ToString(),
                    Result = response.Any() ? response : new List<SavingsTypeDto>()
                };
                _logger.LogInformation("Savings Types were obtained correctly.");
                return Ok(respuesta);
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
                    Result = new List<SavingsTypeDto>()
                };
                return StatusCode(500, respuestaError);
            }
        }

        /// <summary>
        /// Consulta de sociedades
        /// </summary>
        /// <returns></returns>
        [HttpGet( "v1/societies" )]
        [Authorize(Roles = "CAT_031")]
        public async Task<ActionResult<IEnumerable<SocietyDto>>> GetSocieties( ) {
            try {
                _logger.LogInformation( "Getting Societies." );
                var response = await _queryCatalogService.GetSocieties( );
                var respuesta = new Response<IEnumerable<SocietyDto>> {
                    Code = "200", //success
                    Message = "OK", //Mensaje OK
                    Folio = Guid.NewGuid( ).ToString( ),
                    Result = response.Any( ) ? response : new List<SocietyDto>( )
                };
                _logger.LogInformation( "Societies were obtained correctly." );
                return Ok( respuesta );
            } catch( Exception ex ) {
                // log4net
                _logger.LogError( ex, "An error occurred while obtaining the information." );
                var respuestaError = new Response<object> {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid( ).ToString( ),
                    Result = new List<SocietyDto>( )
                };
                return StatusCode( 500, respuestaError );
            }
        }

        /// <summary>
        /// Consulta de sociedades
        /// </summary>
        /// <returns></returns>
        [HttpGet( "v1/status" )]
        [Authorize(Roles = "CAT_032")]
        public async Task<ActionResult<IEnumerable<StatusDto>>> GetStatus( ) {
            try {
                _logger.LogInformation( "Getting Status." );
                var response = await _queryCatalogService.GetStatus( );
                var respuesta = new Response<IEnumerable<StatusDto>> {
                    Code = "200", //success
                    Message = "OK", //Mensaje OK
                    Folio = Guid.NewGuid( ).ToString( ),
                    Result = response.Any( ) ? response : new List<StatusDto>( )
                };
                _logger.LogInformation( "Status were obtained correctly." );
                return Ok( respuesta );
            } catch( Exception ex ) {
                // log4net
                _logger.LogError( ex, "An error occurred while obtaining the information." );
                var respuestaError = new Response<object> {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid( ).ToString( ),
                    Result = new List<StatusDto>( )
                };
                return StatusCode( 500, respuestaError );
            }
        }

        /// <summary>
        /// Consulta de tipos de estudio
        /// </summary>
        /// <param name="businessId"></param>
        /// <returns></returns>
        [HttpGet( "v1/study-types/{businessId}" )]
        [Authorize(Roles = "CAT_033")]
        public async Task<ActionResult<IEnumerable<StudyTypeDto>>> GetStudyTypes( int businessId ) {
            try {
                _logger.LogInformation( "Getting Study Types." );
                var response = await _queryCatalogService.GetStudyTypes( businessId );
                var respuesta = new Response<IEnumerable<StudyTypeDto>> {
                    Code = "200", //success
                    Message = "OK", //Mensaje OK
                    Folio = Guid.NewGuid( ).ToString( ),
                    Result = response.Any( ) ? response : new List<StudyTypeDto>( )
                };
                _logger.LogInformation( "Study Types were obtained correctly." );
                return Ok( respuesta );
            } catch( Exception ex ) {
                // log4net
                _logger.LogError( ex, "An error occurred while obtaining the information." );
                var respuestaError = new Response<object> {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid( ).ToString( ),
                    Result = new List<StudyTypeDto>( )
                };
                return StatusCode( 500, respuestaError );
            }
        }

        /// <summary>
        /// Consulta de usuarios
        /// </summary>
        /// <returns></returns>
        [HttpGet("v1/users-all")]
        [Authorize(Roles = "CAT_073")]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetUsers()
        {
            try
            {
                _logger.LogInformation("Getting Users.");

                var response = await _queryCatalogService.GetUsers(string.Empty);
                var respuesta = new Response<IEnumerable<UserDto>>
                {
                    Code = "200", //success
                    Message = "OK", //Mensaje OK
                    Folio = Guid.NewGuid().ToString(),
                    Result = response.Any() ? response : new List<UserDto>()
                };
                _logger.LogInformation("Users were obtained correctly.");
                return Ok(respuesta);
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
                    Result = new List<UserDto>()
                };
                return StatusCode(500, respuestaError);
            }
        }

        /// <summary>
        /// Consulta de usuarios por id
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpGet( "v1/users" )]
        [Authorize(Roles = "CAT_034")]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetUsers( string userId ) {
            try {
                _logger.LogInformation( "Getting Users." );
                var decryptUser = _queryCatalogService.DecryptUser(userId);
                if (!string.IsNullOrEmpty(decryptUser))
                {
                    var response = await _queryCatalogService.GetUsers(decryptUser);
                    var respuesta = new Response<IEnumerable<UserDto>>
                    {
                        Code = "200", //success
                        Message = "OK", //Mensaje OK
                        Folio = Guid.NewGuid().ToString(),
                        Result = response.Any() ? response : new List<UserDto>()
                    };
                    _logger.LogInformation("Users were obtained correctly.");
                    return Ok(respuesta);
                }
                else
                {
                    var respuesta = new Response<IEnumerable<UserDto>>
                    {
                        Code = "400", //success
                        Message = "El valor del userId ingresado es incorrecto", //Mensaje OK
                        Folio = Guid.NewGuid().ToString(),
                        Result = null
                    };
                    _logger.LogInformation("error in user decryption.");
                    return BadRequest(respuesta);
                }
            } catch( Exception ex ) {
                // log4net
                _logger.LogError( ex, "An error occurred while obtaining the information." );
                var respuestaError = new Response<object> {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid( ).ToString( ),
                    Result = new List<UserDto>( )
                };
                return StatusCode( 500, respuestaError );
            }
        }

        /// <summary>
        /// Consulta de tipos de usuario
        /// </summary>
        /// <returns></returns>
        [HttpGet( "v1/user-types" )]
        [Authorize(Roles = "CAT_035")]
        public async Task<ActionResult<IEnumerable<UserTypeDto>>> GetUserTypes( ) {
            try {
                _logger.LogInformation( "Getting User Types." );
                var response = await _queryCatalogService.GetUserTypes( );
                var respuesta = new Response<IEnumerable<UserTypeDto>> {
                    Code = "200", //success
                    Message = "OK", //Mensaje OK
                    Folio = Guid.NewGuid( ).ToString( ),
                    Result = response.Any( ) ? response : new List<UserTypeDto>( )
                };
                _logger.LogInformation( "User Types were obtained correctly." );
                return Ok( respuesta );
            } catch( Exception ex ) {
                // log4net
                _logger.LogError( ex, "An error occurred while obtaining the information." );
                var respuestaError = new Response<object> {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid( ).ToString( ),
                    Result = new List<UserTypeDto>( )
                };
                return StatusCode( 500, respuestaError );
            }
        }

        /// <summary>
        /// Consulta las zonas
        /// </summary>
        /// <returns></returns>
        [HttpGet( "v1/zones" )]
        [Authorize(Roles = "CAT_036")]
        public async Task<ActionResult<IEnumerable<ZoneDto>>> GetZones( ) {
            try {
                _logger.LogInformation( "Getting Zones." );
                var response = await _queryCatalogService.GetZones( );
                var respuesta = new Response<IEnumerable<ZoneDto>> {
                    Code = "200", //success
                    Message = "OK", //Mensaje OK
                    Folio = Guid.NewGuid( ).ToString( ),
                    Result = response.Any( ) ? response : new List<ZoneDto>( )
                };
                _logger.LogInformation( "Zones were obtained correctly." );
                return Ok( respuesta );
            } catch( Exception ex ) {
                // log4net
                _logger.LogError( ex, "An error occurred while obtaining the information." );
                var respuestaError = new Response<object> {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid( ).ToString( ),
                    Result = new List<ZoneDto>( )
                };
                return StatusCode( 500, respuestaError );
            }
        }

        /// <summary>
        /// Consulta de tipos de facturacion
        /// </summary>
        /// <returns></returns>
        [HttpGet("v1/billing-types")]
        [Authorize(Roles = "CAT_077")]
        public async Task<ActionResult<IEnumerable<BillingTypeDto>>> GetBillingTypes()
        {
            try
            {
                _logger.LogInformation("Getting Billing Types.");
                var response = await _queryCatalogService.GetBillingType();
                var respuesta = new Response<IEnumerable<BillingTypeDto>>
                {
                    Code = "200", //success
                    Message = "OK", //Mensaje OK
                    Folio = Guid.NewGuid().ToString(),
                    Result = response.Any() ? response : new List<BillingTypeDto>()
                };
                _logger.LogInformation("Billing Types were obtained correctly.");
                return Ok(respuesta);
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
                    Result = new List<BillingTypeDto>()
                };
                return StatusCode(500, respuestaError);
            }
        }

        /// <summary>
        /// Consulta de integradores de junta de consejo
        /// </summary>
        /// <returns></returns>
        [HttpGet("v1/integrator-board-meeting")]
        [Authorize(Roles = "CAT_081")]
        public async Task<ActionResult<IEnumerable<IntegratorBoardMeetingDto>>> GetIntegratorBoardMeeting()
        {
            try
            {
                _logger.LogInformation("Getting Integrator Board Meeting.");
                var response = await _queryCatalogService.GetIntegratorBoardMeeting();
                var respuesta = new Response<IEnumerable<IntegratorBoardMeetingDto>>
                {
                    Code = "200", //success
                    Message = "OK", //Mensaje OK
                    Folio = Guid.NewGuid().ToString(),
                    Result = response.Any() ? response : new List<IntegratorBoardMeetingDto>()
                };
                _logger.LogInformation("Integrator Board Meeting were obtained correctly.");
                return Ok(respuesta);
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
                    Result = new List<IntegratorBoardMeetingDto>()
                };
                return StatusCode(500, respuestaError);
            }
        }

        /// <summary>
        /// Consulta de bitacora de integradores de junta de consejo
        /// </summary>
        /// <returns></returns>
        [HttpGet("v1/integrator-board-meeting-log/{integratorBoardMeetingId}")]
        [Authorize(Roles = "CAT_082")]
        public async Task<ActionResult<IEnumerable<IntegratorBoardMeetingLogDto>>> GetIntegratorBoardMeetingLogById(int integratorBoardMeetingId)
        {
            try
            {
                _logger.LogInformation("Getting Integrator Board Meeting Log.");
                var response = await _queryCatalogService.GetIntegratorBoardMeetingLogById(integratorBoardMeetingId);
                var respuesta = new Response<IEnumerable<IntegratorBoardMeetingLogDto>>
                {
                    Code = "200", //success
                    Message = "OK", //Mensaje OK
                    Folio = Guid.NewGuid().ToString(),
                    Result = response.Any() ? response : new List<IntegratorBoardMeetingLogDto>()
                };
                _logger.LogInformation("Integrator Board Meeting Log were obtained correctly.");
                return Ok(respuesta);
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
                    Result = new List<IntegratorBoardMeetingLogDto>()
                };
                return StatusCode(500, respuestaError);
            }
        }

        /// <summary>
        /// Consulta de integradores de junta de consejo
        /// </summary>
        /// <param name="businessId"></param>
        /// <returns></returns>
        [HttpGet("v1/integrator-board-meeting/{businessId}")]
        [Authorize(Roles = "CAT_083")]
        public async Task<ActionResult<IEnumerable<IntegratorBoardMeetingDto>>> GetIntegratorBoardMeeting(int businessId)
        {
            try
            {
                _logger.LogInformation("Getting Integrator Board Meeting.");
                var response = await _queryCatalogService.GetIntegratorBoardMeeting(businessId);
                var respuesta = new Response<IEnumerable<IntegratorBoardMeetingDto>>
                {
                    Code = "200", //success
                    Message = "OK", //Mensaje OK
                    Folio = Guid.NewGuid().ToString(),
                    Result = response.Any() ? response : new List<IntegratorBoardMeetingDto>()
                };
                _logger.LogInformation("Integrator Board Meeting were obtained correctly.");
                return Ok(respuesta);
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
                    Result = new List<IntegratorBoardMeetingDto>()
                };
                return StatusCode(500, respuestaError);
            }
        }

    }
}
