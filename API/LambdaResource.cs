using Amazon.Lambda.Core;
using GSUPAXRADARCatalogs.API.DTO;
using GSUPAXRADARCatalogs.Application.Services;
using GSUPAXRADARCatalogs.Core.Entities;
using Microsoft.VisualBasic;
using System;
using System.ComponentModel;

[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.Json.JsonSerializer))]
namespace GSUPAXRADARCatalogs.API
{
    /// <summary>
    /// LambdaResource Class Lambda
    /// </summary>
    public class LambdaResource
    {
        private readonly IServiceProvider _serviceProvider;

        /// <summary>
        /// LambdaResource Constructor
        /// </summary>
        public LambdaResource()
        {
            _serviceProvider = Configure.CreateHostBuilder(null).Build().Services;
        }

        /// <summary>
        /// Este es el entry point de la Lambda
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<object> LambdaHandler(LambdaRequest request, ILambdaContext context)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Token))
                    return WarningResponse("Token missing");

                var getService = _serviceProvider.GetRequiredService<GetCatalogService>();
                var postService = _serviceProvider.GetRequiredService<PostCatalogService>();
                var putService = _serviceProvider.GetRequiredService<PutCatalogService>();
                var deleteService = _serviceProvider.GetRequiredService<RemoveCatalogService>();

                switch (request.Action)
                {
                    case "GetBusiness":                 
                        return await getService.GetBusiness(request.Token);

                    case "GetBusinessGroups":
                        return await getService.GetBusinessGroups(request.Token);

                    case "GetBusinessTypes":
                        return await getService.GetBusinessTypes(request.Token);

                    case "GetBusinessTypesById":
                        int id = 0;
                        if (request.Parameters != null && request.Parameters.TryGetValue("businessId", out var idVal))
                        {
                            id = Convert.ToInt32(idVal);
                        }
                        return await getService.GetBusinessTypes(id, request.Token);

                    case "GetClientsAll":
                        return await getService.GetClientsAll(request.Token);

                    case "GetClientTypes":
                        return await getService.GetClientTypes(request.Token);

                    case "GetCostCentersPage":
                        int page = 0;
                        int pageSize = 0;
                        if (request.Parameters != null)
                        {
                            if (request.Parameters.TryGetValue("page", out var pageVal))
                                page = Convert.ToInt32(pageVal);
                            if (request.Parameters.TryGetValue("pageSize", out var pageSizeVal))
                                pageSize = Convert.ToInt32(pageSizeVal);
                        }
                        return await getService.GetCostCenters(page, pageSize, request.Token);

                    case "GetCostCentersByNumber":                      
                        string costCenterNumber = "";
                        if (request.Parameters != null && request.Parameters.TryGetValue("costCenterNumber", out var ccVal))                           
                        costCenterNumber = ccVal.ToString()!;

                        return await getService.GetCostCenters(costCenterNumber, request.Token);

                    case "GetCurrencyTypes": 
                        return await getService.GetCurrencyTypes(request.Token);

                    case "GetHeadings": 
                        return await getService.GetHeadings(request.Token);

                    case "GetMethodologies": 
                        return await getService.GetMethodologies(request.Token);

                    case "GetPercentages": 
                        return await getService.GetPercentages(request.Token);

                    case "GetProcess": 
                        return await getService.GetProcess(request.Token);

                    case "GetProjectManagersByBusinessId":
                        {
                            int businessId = 0;
                            if (request.Parameters != null && request.Parameters.TryGetValue("businessId", out var bIdVal))
                                businessId = Convert.ToInt32(bIdVal);
                            return await getService.GetProjectManagers(businessId, request.Token);
                        }

                    case "GetProjectManagersByIdAndKey":
                        int projectManagerId = 0;
                        string employeeKey = "";
                        if (request.Parameters != null)
                        {
                            if (request.Parameters.TryGetValue("projectManagerId", out var pmIdVal))
                                projectManagerId = Convert.ToInt32(pmIdVal);
                            if (request.Parameters.TryGetValue("employeeKey", out var empKeyVal))
                                employeeKey = empKeyVal.ToString();
                        }
                        return await getService.GetProjectManagers(projectManagerId, employeeKey, request.Token);

                    case "GetSavingsTypes": 
                        return await getService.GetSavingsTypes(request.Token);

                    case "GetSocieties": 
                        return await getService.GetSocieties(request.Token);

                    case "GetStatus": 
                        return await getService.GetStatus(request.Token);

                    case "GetStudyTypes":
                        int studyBusinessId = 0;
                        if (request.Parameters != null && request.Parameters.TryGetValue("businessId", out var sbIdVal))
                            studyBusinessId = Convert.ToInt32(sbIdVal);
                        return await getService.GetStudyTypes(studyBusinessId, request.Token);

                    case "GetUsers": 
                        return await getService.GetUsers(request.Token);

                    case "GetUsersById":
                        string userId = "";
                        if (request.Parameters != null && request.Parameters.TryGetValue("userId", out var uIdVal))
                            userId = uIdVal.ToString();
                        return await getService.GetUsers(userId, request.Token);

                    case "GetUserTypes": 
                        return await getService.GetUserTypes(request.Token);

                    case "GetZones": 
                        return await getService.GetZones(request.Token);

                    case "GetBillingType": 
                        return await getService.GetBillingType(request.Token);

                    case "GetIntegratorBoardMeeting": 
                        return await getService.GetIntegratorBoardMeeting(request.Token);

                    case "GetIntegratorBoardMeetingLogById":
                        {
                            int integratorBoardMeetingId = 0;
                            if (request.Parameters != null && request.Parameters.TryGetValue("integratorBoardMeetingId", out var ibmIdVal))
                                integratorBoardMeetingId = Convert.ToInt32(ibmIdVal);
                            return await getService.GetIntegratorBoardMeetingLogById(request.Token, integratorBoardMeetingId);
                        }

                    case "GetIntegratorBoardMeetingByBusinessId":
                        int ibmBusinessId = 0;
                        if (request.Parameters != null && request.Parameters.TryGetValue("businessId", out var ibmBIdVal))
                            ibmBusinessId = Convert.ToInt32(ibmBIdVal);
                        return await getService.GetIntegratorBoardMeeting(request.Token, ibmBusinessId);

                    case "AddBusiness":
                        {
                            int costCenterId = 0;
                            string businessName = "";
                            string businessDescription = "";
                            string user = "";
                            bool active = false;

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("costCenterId", out var ccIdVal))
                                    costCenterId = Convert.ToInt32(ccIdVal);
                                if (request.Parameters.TryGetValue("businessName", out var nameVal))
                                    businessName = nameVal.ToString();
                                if (request.Parameters.TryGetValue("businessDescription", out var descVal))
                                    businessDescription = descVal.ToString();
                                if (request.Parameters.TryGetValue("user", out var userVal))
                                    user = userVal.ToString();
                                if (request.Parameters.TryGetValue("active", out var activeVal))
                                    active = Convert.ToBoolean(activeVal);
                            }

                            var business = new Business
                            {
                                CostCenterId = costCenterId,
                                BusinessName = businessName,
                                BusinessDescription = businessDescription,
                                User = user,
                                Active = active
                            };

                            return await postService.AddBusiness(business, request.Token);
                        }

                    case "AddBusinessGroup":
                        {
                            int BusinessGroupNumber = 0;
                            string BusinessGroupDescription = "";
                            bool Active = false;

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("businessGroupNumber", out var bgNVal))
                                    BusinessGroupNumber = Convert.ToInt32(bgNVal);
                                if (request.Parameters.TryGetValue("businessGroupDescription", out var descVal))
                                    BusinessGroupDescription = descVal.ToString();
                                if (request.Parameters.TryGetValue("active", out var activeVal))
                                    Active = Convert.ToBoolean(activeVal);
                            }

                            var businessGroup = new BusinessGroup
                            {
                                BusinessGroupNumber = BusinessGroupNumber,
                                BusinessGroupDescription = BusinessGroupDescription,
                                Active = Active
                            };

                            return await postService.AddBusinessGroup(businessGroup, request.Token);
                        }

                    case "AddBusinessType":
                        {
                            string BusinessTypeName = "";
                            string RegisterUser = "";
                            bool Active = false;

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("businessTypeName", out var btNVal))
                                    BusinessTypeName = btNVal.ToString();
                                if (request.Parameters.TryGetValue("RegisterUser", out var uVal))
                                    RegisterUser = uVal.ToString();
                                if (request.Parameters.TryGetValue("active", out var activeVal))
                                    Active = Convert.ToBoolean(activeVal);
                            }

                            var businessType = new BusinessType
                            {
                                BusinessTypeName = BusinessTypeName,
                                RegisterUser = RegisterUser,
                                Active = Active
                            };

                            return await postService.AddBusinessType(businessType, request.Token);
                        }

                    case "AddClientType":
                        {
                            string ClientTypeName = "";
                            string RegisterUser = "";
                            bool Active = false;

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("clientTypeName", out var ctNVal))
                                    ClientTypeName = ctNVal.ToString();
                                if (request.Parameters.TryGetValue("RegisterUser", out var uVal))
                                    RegisterUser = uVal.ToString();
                                if (request.Parameters.TryGetValue("active", out var activeVal))
                                    Active = Convert.ToBoolean(activeVal);
                            }

                            var clientType = new ClientType
                            {
                                ClientTypeName = ClientTypeName,
                                RegisterUser = RegisterUser,
                                Active = Active
                            };

                            return await postService.AddClientType(clientType, request.Token);
                        }

                    case "AddCostCenter":
                        {
                            int ParentCostCenterId = 0;
                            string CostCenterNumber = "";
                            string RegisterUser = "";
                            DateTime OpeningDate = DateTime.MinValue;
                            DateTime ClosingDate = DateTime.MinValue;
                            string CostCenterDescription = "";
                            int BusinessGroupId = 0;
                            bool Active = false;

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("parentCostCenterId", out var pccIVal))
                                    ParentCostCenterId = Convert.ToInt32(pccIVal);
                                if (request.Parameters.TryGetValue("costCenterNumber", out var ccNVal))
                                    CostCenterNumber = ccNVal.ToString();
                                if (request.Parameters.TryGetValue("registerUser", out var rUVal))
                                    RegisterUser = rUVal.ToString();
                                if (request.Parameters.TryGetValue("openingDate", out var oDVal))
                                    OpeningDate = Convert.ToDateTime(oDVal);
                                if (request.Parameters.TryGetValue("closingDate", out var cDVal))
                                    ClosingDate = Convert.ToDateTime(cDVal);
                                if (request.Parameters.TryGetValue("costCenterDescription", out var ccDVal))
                                    CostCenterDescription = ccDVal.ToString();
                                if (request.Parameters.TryGetValue("businessGroupId", out var bgIVal))
                                    BusinessGroupId = Convert.ToInt32(bgIVal);
                                if (request.Parameters.TryGetValue("active", out var activeVal))
                                    Active = Convert.ToBoolean(activeVal);
                            }

                            var costCenter = new CostCenter
                            {
                                ParentCostCenterId = ParentCostCenterId,
                                CostCenterNumber = CostCenterNumber,
                                BusinessGroupId = BusinessGroupId,
                                CostCenterDescription = CostCenterDescription,
                                OpeningDate = OpeningDate,
                                ClosingDate = ClosingDate,
                                RegisterUser = RegisterUser,
                                Active = Active
                            };

                            return await postService.AddCostCenter(costCenter, request.Token);
                        }

                    case "AddCustomerContact":
                        {
                            int CustomerId = 0;
                            string CustomerContactName = "";
                            string Phone = "";
                            string Email = "";
                            int ClientTypeId = 0;
                            string RegisterUser = "";
                            bool Active = false;

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("customerId", out var cIVal))
                                    CustomerId = Convert.ToInt32(cIVal);
                                if (request.Parameters.TryGetValue("customerContactName", out var ccNVal))
                                    CustomerContactName = ccNVal.ToString();
                                if (request.Parameters.TryGetValue("phone", out var pVal))
                                    Phone = pVal.ToString();
                                if (request.Parameters.TryGetValue("email", out var eVal))
                                    Email = eVal.ToString();
                                if (request.Parameters.TryGetValue("clientTypeId", out var ctIVal))
                                    ClientTypeId = Convert.ToInt32(ctIVal);
                                if (request.Parameters.TryGetValue("registerUser", out var rUVal))
                                    RegisterUser = rUVal.ToString();
                                if (request.Parameters.TryGetValue("active", out var activeVal))
                                    Active = Convert.ToBoolean(activeVal);
                            }

                            var customerContact = new CustomerContact
                            {
                                CustomerId = CustomerId,
                                CustomerContactName = CustomerContactName,
                                Phone = Phone,
                                Email = Email,
                                ClientTypeId = ClientTypeId,
                                RegisterUser = RegisterUser,
                                Active = Active
                            };

                            return await postService.AddCustomerContact(customerContact, request.Token);
                        }

                    case "AddHeading":
                        {
                            string HeadingName = "";
                            string HeadingOtherSystemId = "";
                            bool ForResearch = false;                   
                            string RegisterUser = "";
                            bool Active = false;

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("headingName", out var hNVal))
                                    HeadingName = hNVal.ToString();
                                if (request.Parameters.TryGetValue("headingOtherSystemId", out var hosIVal))
                                    HeadingOtherSystemId = hosIVal.ToString();
                                if (request.Parameters.TryGetValue("forResearch", out var fRVal))
                                    ForResearch = Convert.ToBoolean(fRVal);                              
                                if (request.Parameters.TryGetValue("registerUser", out var rUVal))
                                    RegisterUser = rUVal.ToString();
                                if (request.Parameters.TryGetValue("active", out var activeVal))
                                    Active = Convert.ToBoolean(activeVal);
                            }

                            var heading = new Heading
                            {
                                HeadingName = HeadingName,
                                HeadingOtherSystemId = HeadingOtherSystemId,
                                ForResearch = ForResearch,
                                RegisterUser = RegisterUser,
                                Active = Active
                            };

                            return await postService.AddHeading(heading, request.Token);
                        }

                    case "AddMethodology":
                        {
                            string MethodologyName = "";
                            string RegisterUser = "";
                            bool Active = false;

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("methodologyName", out var mNVal))
                                    MethodologyName = mNVal.ToString();                              
                                if (request.Parameters.TryGetValue("registerUser", out var rUVal))
                                    RegisterUser = rUVal.ToString();
                                if (request.Parameters.TryGetValue("active", out var activeVal))
                                    Active = Convert.ToBoolean(activeVal);
                            }

                            var methodology = new Methodology
                            {
                                MethodologyName = MethodologyName,                             
                                RegisterUser = RegisterUser,
                                Active = Active
                            };

                            return await postService.AddMethodology(methodology, request.Token);
                        }

                    case "AddPercentage":
                        {
                            int BusinessId = 0;
                            int ZoneId = 0;
                            int BusinessTypeId = 0;
                            int StudyTypeId = 0;
                            decimal GrossContribution = 0;
                            decimal Spent = 0;
                            decimal Contribution = 0;
                            decimal InternalClient = 0;
                            decimal ExternalClientFirstInvoice = 0;
                            decimal ExternalClientSubsequentInvoice = 0;
                            decimal Utility = 0;
                            decimal AgencyFee = 0;
                            bool Shared = false;                          
                            string RegisterUser = "";
                            bool Active = false;

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("businessId", out var bIVal))
                                    BusinessId = Convert.ToInt32(bIVal);
                                if (request.Parameters.TryGetValue("zoneId", out var zIVal))
                                    ZoneId = Convert.ToInt32(zIVal);
                                if (request.Parameters.TryGetValue("businessTypeId", out var btIVal))
                                    BusinessTypeId = Convert.ToInt32(btIVal);
                                if (request.Parameters.TryGetValue("studyTypeId", out var stIVal))
                                    StudyTypeId = Convert.ToInt32(stIVal);
                                if (request.Parameters.TryGetValue("grossContribution", out var gCVal))
                                    GrossContribution = Convert.ToDecimal(gCVal);
                                if (request.Parameters.TryGetValue("spent", out var sVal))
                                    Spent = Convert.ToDecimal(sVal);
                                if (request.Parameters.TryGetValue("contribution", out var cVal))
                                    Contribution = Convert.ToDecimal(cVal);
                                if (request.Parameters.TryGetValue("internalClient", out var iCVal))
                                    InternalClient = Convert.ToDecimal(iCVal);
                                if (request.Parameters.TryGetValue("externalClientFirstInvoice", out var ecfIVal))
                                    ExternalClientFirstInvoice = Convert.ToDecimal(ecfIVal);
                                if (request.Parameters.TryGetValue("externalClientSubsequentInvoice", out var ecsIVal))
                                    ExternalClientSubsequentInvoice = Convert.ToDecimal(ecsIVal);
                                if (request.Parameters.TryGetValue("utility", out var uVal))
                                    Utility = Convert.ToDecimal(uVal);
                                if (request.Parameters.TryGetValue("agencyFee", out var aFVal))
                                    AgencyFee = Convert.ToDecimal(aFVal);
                                if (request.Parameters.TryGetValue("shared", out var shVal))
                                    Shared = Convert.ToBoolean(shVal);
                                if (request.Parameters.TryGetValue("registerUser", out var rUVal))
                                    RegisterUser = rUVal.ToString();
                                if (request.Parameters.TryGetValue("active", out var activeVal))
                                    Active = Convert.ToBoolean(activeVal);
                            }

                            var percentage = new Percentage
                            {
                                BusinessId = BusinessId,
                                ZoneId = ZoneId,
                                BusinessTypeId = BusinessTypeId,
                                StudyTypeId = StudyTypeId,
                                GrossContribution = GrossContribution,
                                Spent = Spent,
                                Contribution = Contribution,
                                InternalClient = InternalClient,
                                ExternalClientFirstInvoice = ExternalClientFirstInvoice,
                                ExternalClientSubsequentInvoice = ExternalClientSubsequentInvoice,
                                Utility = Utility,
                                AgencyFee = AgencyFee,
                                Shared = Shared,
                                RegisterUser = RegisterUser,
                                Active = Active
                            };

                            return await postService.AddPercentage(percentage, request.Token);
                        }

                    case "AddProcess":
                        {
                            string ProcessName = "";
                            string RegisterUser = "";
                            bool Active = false;

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("processName", out var pNVal))
                                    ProcessName = pNVal.ToString();
                                if (request.Parameters.TryGetValue("registerUser", out var rUVal))
                                    RegisterUser = rUVal.ToString();
                                if (request.Parameters.TryGetValue("active", out var activeVal))
                                    Active = Convert.ToBoolean(activeVal);
                            }

                            var process = new Process
                            {
                                ProcessName = ProcessName,
                                RegisterUser = RegisterUser,
                                Active = Active
                            };

                            return await postService.AddProcess(process, request.Token);
                        }

                    case "AddProjectManager":
                        {
                            string EmployeeKey = "";
                            string ProjectManagerName = "";
                            int BusinessId = 0;
                            string RegisterUser = "";
                            bool Active = false;

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("employeeKey", out var eKVal))
                                    EmployeeKey = eKVal.ToString();
                                if (request.Parameters.TryGetValue("projectManagerName", out var pmNVal))
                                    ProjectManagerName = pmNVal.ToString();
                                if (request.Parameters.TryGetValue("businessId", out var bIVal))
                                    BusinessId = Convert.ToInt32(bIVal);
                                if (request.Parameters.TryGetValue("registerUser", out var rUVal))
                                    RegisterUser = rUVal.ToString();
                                if (request.Parameters.TryGetValue("active", out var activeVal))
                                    Active = Convert.ToBoolean(activeVal);
                            }

                            var projectManager = new ProjectManager
                            {
                                EmployeeKey = EmployeeKey,
                                ProjectManagerName = ProjectManagerName,
                                BusinessId = BusinessId,
                                RegisterUser = RegisterUser,
                                Active = Active
                            };

                            return await postService.AddProjectManager(projectManager, request.Token);
                        }

                    case "AddSociety":
                        {
                            string SocietyName = "";
                            string Rfc = "";
                            string Street = "";
                            string InnerNumber = "";
                            string OutsideNumber = "";
                            string Suburb = "";
                            string City = "";
                            string Municipality = "";
                            int CountryId = 0;
                            int StateId = 0;
                            string SapNumber = "";
                            string SppiNumber = "";
                            string RegisterUser = "";
                            bool Active = false;

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("societyName", out var sNVal))
                                    SocietyName = sNVal.ToString();
                                if (request.Parameters.TryGetValue("rfc", out var rfCVal))
                                    Rfc = rfCVal.ToString();
                                if (request.Parameters.TryGetValue("street", out var sVal))
                                    Street = sVal.ToString();
                                if (request.Parameters.TryGetValue("innerNumber", out var iNVal))
                                    InnerNumber = iNVal.ToString();
                                if (request.Parameters.TryGetValue("outsideNumber", out var oNVal))
                                    OutsideNumber = oNVal.ToString();
                                if (request.Parameters.TryGetValue("suburb", out var sbVal))
                                    Suburb = sbVal.ToString();
                                if (request.Parameters.TryGetValue("city", out var cVal))
                                    City = cVal.ToString();
                                if (request.Parameters.TryGetValue("municipality", out var mVal))
                                    Municipality = mVal.ToString();
                                if (request.Parameters.TryGetValue("countryId", out var cIVal))
                                    CountryId = Convert.ToInt32(cIVal);
                                if (request.Parameters.TryGetValue("stateId", out var sIVal))
                                    StateId = Convert.ToInt32(sIVal);
                                if (request.Parameters.TryGetValue("sapNumber", out var spNVal))
                                    SapNumber = spNVal.ToString();
                                if (request.Parameters.TryGetValue("SppiNumber", out var sppiNVal))
                                    SppiNumber = sppiNVal.ToString();
                                if (request.Parameters.TryGetValue("registerUser", out var rUVal))
                                    RegisterUser = rUVal.ToString();
                                if (request.Parameters.TryGetValue("active", out var activeVal))
                                    Active = Convert.ToBoolean(activeVal);
                            }

                            var society = new Society
                            {
                                SocietyName = SocietyName,
                                Rfc = Rfc,
                                Street = Street,
                                InnerNumber = InnerNumber,
                                OutsideNumber = OutsideNumber,
                                Suburb = Suburb,
                                City = City,
                                Municipality = Municipality,
                                CountryId = CountryId,
                                StateId = StateId,
                                SapNumber = SapNumber,
                                SppiNumber = SppiNumber,
                                RegisterUser = RegisterUser,
                                Active = Active
                            };

                            return await postService.AddSociety(society, request.Token);
                        }

                    case "AddStatus":
                        {
                            string StatusName = "";                        
                            int ProcessId = 0;
                            string RegisterUser = "";
                            bool Active = false;

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("statusName", out var sNVal))
                                    StatusName = sNVal.ToString();
                                if (request.Parameters.TryGetValue("processId", out var pIVal))
                                    ProcessId = Convert.ToInt32(pIVal);                              
                                if (request.Parameters.TryGetValue("registerUser", out var rUVal))
                                    RegisterUser = rUVal.ToString();
                                if (request.Parameters.TryGetValue("active", out var activeVal))
                                    Active = Convert.ToBoolean(activeVal);
                            }

                            var status = new Status
                            {
                                StatusName = StatusName,
                                ProcessId = ProcessId,                                
                                RegisterUser = RegisterUser,
                                Active = Active
                            };

                            return await postService.AddStatus(status, request.Token);
                        }

                    case "AddStudyType":
                        {
                            string StudyTypeName = "";
                            string RegisterUser = "";
                            bool Active = false;

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("studyTypeName", out var sNVal))
                                    StudyTypeName = sNVal.ToString();
                                if (request.Parameters.TryGetValue("registerUser", out var rUVal))
                                    RegisterUser = rUVal.ToString();
                                if (request.Parameters.TryGetValue("active", out var activeVal))
                                    Active = Convert.ToBoolean(activeVal);
                            }

                            var studyType = new StudyType
                            {
                                StudyTypeName = StudyTypeName,
                                RegisterUser = RegisterUser,
                                Active = Active
                            };

                            return await postService.AddStudyType(studyType, request.Token);
                        }

                    case "AddUser":
                        {
                            string UserId = "";
                            string UserName = "";
                            string Email = "";
                            string Phone = "";
                            int BusinessAreaId = 0;
                            int RoleId = 0;
                            string RegisterUser = "";
                            int UserTypeId = 0; ;

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("userId", out var uIVal))
                                    UserId = uIVal.ToString();
                                if (request.Parameters.TryGetValue("userName", out var uNVal))
                                    UserName = uNVal.ToString();
                                if (request.Parameters.TryGetValue("email", out var eVal))
                                    Email = eVal.ToString();
                                if (request.Parameters.TryGetValue("phone", out var pVal))
                                    Phone = pVal.ToString();
                                if (request.Parameters.TryGetValue("businessAreaId", out var baIVal))
                                    BusinessAreaId = Convert.ToInt32(baIVal);
                                if (request.Parameters.TryGetValue("roleId", out var rIVal))
                                    RoleId = Convert.ToInt32(rIVal);
                                if (request.Parameters.TryGetValue("registerUser", out var rUVal))
                                    RegisterUser = rUVal.ToString();
                                if (request.Parameters.TryGetValue("userTypeId", out var utIVal))
                                    UserTypeId = Convert.ToInt32(utIVal);
                            }

                            var user = new User
                            {
                                UserId = UserId,
                                UserName = UserName,
                                Email = Email,
                                Phone = Phone,
                                BusinessAreaId = BusinessAreaId,
                                RoleId = RoleId,
                                RegisterUser = RegisterUser,
                                UserTypeId = UserTypeId
                            };

                            return await postService.AddUser(user, request.Token);
                        }

                    case "AddUserType":
                        {
                            string UserTypeName = "";                        
                            string RegisterUser = "";
                            bool Active = false; ;

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("userTypeName", out var utNVal))
                                    UserTypeName = utNVal.ToString();                              
                                if (request.Parameters.TryGetValue("registerUser", out var rUVal))
                                    RegisterUser = rUVal.ToString();
                                if (request.Parameters.TryGetValue("active", out var activeVal))
                                    Active = Convert.ToBoolean(activeVal);
                            }

                            var userType = new UserType
                            {
                                UserTypeName = UserTypeName,                              
                                RegisterUser = RegisterUser,
                                Active = Active
                            };

                            return await postService.AddUserType(userType, request.Token);
                        }

                    case "AddZone":
                        {
                            string ZoneName = "";
                            string RegisterUser = "";
                            bool Active = false; ;

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("zoneName", out var zNVal))
                                    ZoneName = zNVal.ToString();
                                if (request.Parameters.TryGetValue("registerUser", out var rUVal))
                                    RegisterUser = rUVal.ToString();
                                if (request.Parameters.TryGetValue("Active", out var activeVal))
                                    Active = Convert.ToBoolean(activeVal);
                            }

                            var zone = new Zone
                            {
                                ZoneName = ZoneName,
                                RegisterUser = RegisterUser,
                                Active = Active
                            };

                            return await postService.AddZone(zone, request.Token);
                        }

                    case "GetCustomerContacts":
                        {
                            int CustomerId = 0;
                            int CustomerTypeId = 0;
                            int ContactId = 0;

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("customerId", out var cIVal))
                                    CustomerId = Convert.ToInt32(cIVal);
                                if (request.Parameters.TryGetValue("customerTypeId", out var ctIVal))
                                    CustomerTypeId = Convert.ToInt32(ctIVal);
                                if (request.Parameters.TryGetValue("contactId", out var cttVal))
                                    ContactId = Convert.ToInt32(cttVal);
                            }

                            var customerContactRequest = new CustomerContactRequest
                            {
                                CustomerId = CustomerId,
                                CustomerTypeId = CustomerTypeId,
                                ContactId = ContactId
                            };
                            return await postService.GetCustomerContacts(customerContactRequest, request.Token);
                        }

                    case "GetStudyTypesById":
                        {
                            int BusinessId = 0;
                            int ZoneId = 0;
                            int BusinessTypeId = 0;

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("businessId", out var bIVal))
                                    BusinessId = Convert.ToInt32(bIVal);
                                if (request.Parameters.TryGetValue("zoneId", out var zIVal))
                                    ZoneId = Convert.ToInt32(zIVal);
                                if (request.Parameters.TryGetValue("businessTypeId", out var btIVal))
                                    BusinessTypeId = Convert.ToInt32(btIVal);
                            }

                            var studyTypeRequest = new StudyTypeRequest
                            {
                                BusinessId = BusinessId,
                                ZoneId = ZoneId,
                                BusinessTypeId = BusinessTypeId
                            };
                            return await postService.GetStudyTypes(studyTypeRequest, request.Token);
                        }

                    case "AddIntegratorBoardMeeting":
                        {
                            int businessId = 0;
                            string integratorBoardMeetingName = "";
                            string integratorBoardMeetingDescription = "";
                            string user = "";
                            bool active = false;

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("businessId", out var bIVal))
                                    businessId = Convert.ToInt32(bIVal);
                                if (request.Parameters.TryGetValue("integratorBoardMeetingName", out var ibmNVal))
                                    integratorBoardMeetingName = ibmNVal.ToString();
                                if (request.Parameters.TryGetValue("integratorBoardMeetingDescription", out var ibmDVal))
                                    integratorBoardMeetingDescription = ibmDVal.ToString();
                                if (request.Parameters.TryGetValue("user", out var uVal))
                                    user = uVal.ToString();
                                if (request.Parameters.TryGetValue("active", out var activeVal))
                                    active = Convert.ToBoolean(activeVal);
                            }

                            var integratorBoardMeeting = new IntegratorBoardMeeting
                            {
                                businessId = businessId,
                                integratorBoardMeetingName = integratorBoardMeetingName,
                                integratorBoardMeetingDescription = integratorBoardMeetingDescription,
                                user = user,
                                active = active
                            };
                            return await postService.AddIntegratorBoardMeeting(integratorBoardMeeting, request.Token);
                        }

                    case "UpdateBusiness":
                        {
                            int BusinessId = 0;
                            int CostCenterId = 0;
                            string BusinessName = "";
                            string BusinessDescription = "";
                            string User = "";

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("businessId", out var bIVal))
                                    BusinessId = Convert.ToInt32(bIVal);
                                if (request.Parameters.TryGetValue("costCenterId", out var ccIVal))
                                    CostCenterId = Convert.ToInt32(ccIVal);
                                if (request.Parameters.TryGetValue("businessName", out var bNVal))
                                    BusinessName = bNVal.ToString();
                                if (request.Parameters.TryGetValue("businessDescription", out var bDVal))
                                    BusinessDescription = bDVal.ToString();
                                if (request.Parameters.TryGetValue("user", out var uVal))
                                    User = uVal.ToString();
                            }

                            var business = new Business
                            {
                                BusinessId = BusinessId,
                                CostCenterId = CostCenterId,
                                BusinessName = BusinessName,
                                BusinessDescription = BusinessDescription,
                                User = User
                            };
                            return await putService.UpdateBusiness(business, request.Token);
                        }

                    case "UpdateBusinessGroup":
                        {
                            int BusinessGroupId = 0;
                            int BusinessGroupNumber = 0;
                            string BusinessGroupDescription = "";

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("businessGroupId", out var bgIVal))
                                    BusinessGroupId = Convert.ToInt32(bgIVal);
                                if (request.Parameters.TryGetValue("businessGroupNumber", out var bgNVal))
                                    BusinessGroupNumber = Convert.ToInt32(bgNVal);
                                if (request.Parameters.TryGetValue("businessGroupDescription", out var descVal))
                                    BusinessGroupDescription = descVal.ToString();                      
                            }

                            var businessGroup = new BusinessGroup
                            {
                                BusinessGroupId = BusinessGroupId,
                                BusinessGroupNumber = BusinessGroupNumber,
                                BusinessGroupDescription = BusinessGroupDescription,                             
                            };

                            return await putService.UpdateBusinessGroup(businessGroup, request.Token);
                        }

                    case "UpdateBusinessType":
                        {
                            int BusinessTypeId = 0;
                            string BusinessTypeName = "";
                            string UpdateUser = "";

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("businessTypeId", out var btIVal)) 
                                    BusinessTypeId = Convert.ToInt32(btIVal);
                                if (request.Parameters.TryGetValue("businessTypeName", out var btNVal))
                                    BusinessTypeName = btNVal.ToString();
                                if (request.Parameters.TryGetValue("updateUser", out var uVal))
                                    UpdateUser = uVal.ToString();                              
                            }

                            var businessType = new BusinessType
                            {
                                BusinessTypeId = BusinessTypeId,
                                BusinessTypeName = BusinessTypeName,
                                UpdateUser = UpdateUser,
                            };

                            return await putService.UpdateBusinessType(businessType, request.Token);
                        }

                    case "UpdateClientType":
                        {
                            int ClientTypeId = 0;
                            string ClientTypeName = "";
                            string UpdateUser = "";

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("clientTypeId", out var ctIVal))
                                    ClientTypeId = Convert.ToInt32(ctIVal);
                                if (request.Parameters.TryGetValue("clientTypeName", out var ctNVal))
                                    ClientTypeName = ctNVal.ToString();
                                if (request.Parameters.TryGetValue("updateUser", out var uUVal))
                                    UpdateUser = uUVal.ToString();
                            }

                            var clientType = new ClientType
                            {
                                ClientTypeId = ClientTypeId,
                                ClientTypeName = ClientTypeName,
                                UpdateUser = UpdateUser,
                            };

                            return await putService.UpdateClientType(clientType, request.Token);
                        }

                    case "UpdateCostCenter":
                        {
                            int CostCenterId = 0;
                            int ParentCostCenterId = 0;
                            string CostCenterNumber = "";
                            string UpdateUser = "";
                            DateTime OpeningDate = DateTime.MinValue;
                            DateTime ClosingDate = DateTime.MinValue;
                            string CostCenterDescription = "";
                            int BusinessGroupId = 0;

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("costCenterId", out var ccIVal))
                                    CostCenterId = Convert.ToInt32(ccIVal);
                                if (request.Parameters.TryGetValue("parentCostCenterId", out var pccIVal))
                                    ParentCostCenterId = Convert.ToInt32(pccIVal);
                                if (request.Parameters.TryGetValue("costCenterNumber", out var ccNVal))
                                    CostCenterNumber = ccNVal.ToString();
                                if (request.Parameters.TryGetValue("updateUser", out var uUVal))
                                    UpdateUser = uUVal.ToString();
                                if (request.Parameters.TryGetValue("openingDate", out var oDVal))
                                    OpeningDate = Convert.ToDateTime(oDVal);
                                if (request.Parameters.TryGetValue("closingDate", out var cDVal))
                                    ClosingDate = Convert.ToDateTime(cDVal);
                                if (request.Parameters.TryGetValue("costCenterDescription", out var ccDVal))
                                    CostCenterDescription = ccDVal.ToString();
                                if (request.Parameters.TryGetValue("businessGroupId", out var bgIVal))
                                    BusinessGroupId = Convert.ToInt32(bgIVal);
                            }

                            var costCenter = new CostCenter
                            {
                                CostCenterId = CostCenterId,
                                ParentCostCenterId = ParentCostCenterId,
                                CostCenterNumber = CostCenterNumber,
                                BusinessGroupId = BusinessGroupId,
                                CostCenterDescription = CostCenterDescription,
                                OpeningDate = OpeningDate,
                                ClosingDate = ClosingDate,
                                UpdateUser = UpdateUser,
                            };

                            return await putService.UpdateCostCenter(costCenter, request.Token);
                        }

                    case "UpdateCustomerContact":
                        {
                            int CustomerContactId = 0;
                            int CustomerId = 0;
                            string CustomerContactName = "";
                            string Phone = "";
                            string Email = "";
                            int ClientTypeId = 0;
                            string UpdateUser = "";


                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("customerContactId", out var ccIVal))
                                    CustomerContactId = Convert.ToInt32(ccIVal);
                                if (request.Parameters.TryGetValue("customerId", out var cIVal))
                                    CustomerId = Convert.ToInt32(cIVal);
                                if (request.Parameters.TryGetValue("customerContactName", out var ccNVal))
                                    CustomerContactName = ccNVal.ToString();
                                if (request.Parameters.TryGetValue("phone", out var pVal))
                                    Phone = pVal.ToString();
                                if (request.Parameters.TryGetValue("email", out var eVal))
                                    Email = eVal.ToString();
                                if (request.Parameters.TryGetValue("clientTypeId", out var ctIVal))
                                    ClientTypeId = Convert.ToInt32(ctIVal);
                                if (request.Parameters.TryGetValue("UpdateUser", out var uUVal))
                                    UpdateUser = uUVal.ToString();
                            }

                            var customerContact = new CustomerContact
                            {
                                CustomerContactId = CustomerContactId,
                                CustomerId = CustomerId,
                                CustomerContactName = CustomerContactName,
                                Phone = Phone,
                                Email = Email,
                                ClientTypeId = ClientTypeId,
                                UpdateUser = UpdateUser,
                            };

                            return await putService.UpdateCustomerContact(customerContact, request.Token);
                        }

                    case "UpdateHeading":
                        {
                            int HeadingId = 0;
                            string HeadingName = "";
                            string HeadingOtherSystemId = "";
                            bool ForResearch = false;
                            string UpdateUser = "";

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("headingId", out var hIVal))
                                    HeadingId = Convert.ToInt32(hIVal);
                                if (request.Parameters.TryGetValue("headingName", out var hNVal))
                                    HeadingName = hNVal.ToString();
                                if (request.Parameters.TryGetValue("headingOtherSystemId", out var hosIVal))
                                    HeadingOtherSystemId = hosIVal.ToString();
                                if (request.Parameters.TryGetValue("forResearch", out var fRVal))
                                    ForResearch = Convert.ToBoolean(fRVal);
                                if (request.Parameters.TryGetValue("updateUser", out var uUVal))
                                    UpdateUser = uUVal.ToString();
                            }

                            var heading = new Heading
                            {
                                HeadingId = HeadingId,
                                HeadingName = HeadingName,
                                HeadingOtherSystemId = HeadingOtherSystemId,
                                ForResearch = ForResearch,
                                UpdateUser = UpdateUser,
                            };

                            return await putService.UpdateHeading(heading, request.Token);
                        }

                    case "UpdateMethodology":
                        {
                            int MethodologyId = 0;
                            string MethodologyName = "";
                            string UpdateUser = "";

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("MethodologyId", out var mIVal))
                                    MethodologyId = Convert.ToInt32(mIVal);
                                if (request.Parameters.TryGetValue("methodologyName", out var mNVal))
                                    MethodologyName = mNVal.ToString();
                                if (request.Parameters.TryGetValue("updateUser", out var uUVal))
                                    UpdateUser = uUVal.ToString();
                            }

                            var methodology = new Methodology
                            {
                                MethodologyId = MethodologyId,
                                MethodologyName = MethodologyName,
                                UpdateUser = UpdateUser,
                            };

                            return await putService.UpdateMethodology(methodology, request.Token);
                        }

                    case "UpdatePercentage":
                        {
                            int PercentageId = 0;
                            int BusinessId = 0;
                            int ZoneId = 0;
                            int BusinessTypeId = 0;
                            int StudyTypeId = 0;
                            decimal GrossContribution = 0;
                            decimal Spent = 0;
                            decimal Contribution = 0;
                            decimal InternalClient = 0;
                            decimal ExternalClientFirstInvoice = 0;
                            decimal ExternalClientSubsequentInvoice = 0;
                            decimal Utility = 0;
                            decimal AgencyFee = 0;
                            bool Shared = false;
                            string UpdateUser = "";

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("percentageId", out var pIVal))
                                    PercentageId = Convert.ToInt32(pIVal);
                                if (request.Parameters.TryGetValue("businessId", out var bIVal))
                                    BusinessId = Convert.ToInt32(bIVal);
                                if (request.Parameters.TryGetValue("zoneId", out var zIVal))
                                    ZoneId = Convert.ToInt32(zIVal);
                                if (request.Parameters.TryGetValue("businessTypeId", out var btIVal))
                                    BusinessTypeId = Convert.ToInt32(btIVal);
                                if (request.Parameters.TryGetValue("studyTypeId", out var stIVal))
                                    StudyTypeId = Convert.ToInt32(stIVal);
                                if (request.Parameters.TryGetValue("grossContribution", out var gCVal))
                                    GrossContribution = Convert.ToDecimal(gCVal);
                                if (request.Parameters.TryGetValue("spent", out var sVal))
                                    Spent = Convert.ToDecimal(sVal);
                                if (request.Parameters.TryGetValue("contribution", out var cVal))
                                    Contribution = Convert.ToDecimal(cVal);
                                if (request.Parameters.TryGetValue("internalClient", out var iCVal))
                                    InternalClient = Convert.ToDecimal(iCVal);
                                if (request.Parameters.TryGetValue("externalClientFirstInvoice", out var ecfIVal))
                                    ExternalClientFirstInvoice = Convert.ToDecimal(ecfIVal);
                                if (request.Parameters.TryGetValue("externalClientSubsequentInvoice", out var ecsIVal))
                                    ExternalClientSubsequentInvoice = Convert.ToDecimal(ecsIVal);
                                if (request.Parameters.TryGetValue("utility", out var uVal))
                                    Utility = Convert.ToDecimal(uVal);
                                if (request.Parameters.TryGetValue("agencyFee", out var aFVal))
                                    AgencyFee = Convert.ToDecimal(aFVal);
                                if (request.Parameters.TryGetValue("shared", out var shVal))
                                    Shared = Convert.ToBoolean(shVal);
                                if (request.Parameters.TryGetValue("updateUser", out var uUVal))
                                    UpdateUser = uUVal.ToString();
                            }

                            var percentage = new Percentage
                            {
                                PercentageId = PercentageId,
                                BusinessId = BusinessId,
                                ZoneId = ZoneId,
                                BusinessTypeId = BusinessTypeId,
                                StudyTypeId = StudyTypeId,
                                GrossContribution = GrossContribution,
                                Spent = Spent,
                                Contribution = Contribution,
                                InternalClient = InternalClient,
                                ExternalClientFirstInvoice = ExternalClientFirstInvoice,
                                ExternalClientSubsequentInvoice = ExternalClientSubsequentInvoice,
                                Utility = Utility,
                                AgencyFee = AgencyFee,
                                Shared = Shared,
                                UpdateUser = UpdateUser,
                            };

                            return await putService.UpdatePercentage(percentage, request.Token);
                        }

                    case "UpdateProcess":
                        {
                            int ProcessId = 0;
                            string ProcessName = "";
                            string UpdateUser = "";

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("processId", out var pIVal))
                                    ProcessId = Convert.ToInt32(pIVal);
                                if (request.Parameters.TryGetValue("processName", out var pNVal))
                                    ProcessName = pNVal.ToString();
                                if (request.Parameters.TryGetValue("updateUser", out var uUVal))
                                    UpdateUser = uUVal.ToString();                               
                            }

                            var process = new Process
                            {
                                ProcessId = ProcessId,
                                ProcessName = ProcessName,
                                UpdateUser = UpdateUser,
                            };

                            return await putService.UpdateProcess(process, request.Token);
                        }

                    case "UpdateProjectManager":
                        {
                            int ProjectManagerId = 0;
                            string EmployeeKey = "";
                            string ProjectManagerName = "";
                            int BusinessId = 0;
                            string UpdateUser = "";

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("projectManagerId", out var pmIVal))
                                    ProjectManagerId = Convert.ToInt32(pmIVal);
                                if (request.Parameters.TryGetValue("employeeKey", out var eKVal))
                                    EmployeeKey = eKVal.ToString();
                                if (request.Parameters.TryGetValue("projectManagerName", out var pmNVal))
                                    ProjectManagerName = pmNVal.ToString();
                                if (request.Parameters.TryGetValue("businessId", out var bIVal))
                                    BusinessId = Convert.ToInt32(bIVal);
                                if (request.Parameters.TryGetValue("updateUser", out var uUVal))
                                    UpdateUser = uUVal.ToString();
                            }

                            var projectManager = new ProjectManager
                            {
                                ProjectManagerId = ProjectManagerId,
                                EmployeeKey = EmployeeKey,
                                ProjectManagerName = ProjectManagerName,
                                BusinessId = BusinessId,
                                UpdateUser = UpdateUser,
                            };

                            return await putService.UpdateProjectManager(projectManager, request.Token);
                        }

                    case "UpdateSociety":
                        {
                            int SocietyId = 0;
                            string SocietyName = "";
                            string Rfc = "";
                            string Street = "";
                            string InnerNumber = "";
                            string OutsideNumber = "";
                            string Suburb = "";
                            string City = "";
                            string Municipality = "";
                            int CountryId = 0;
                            int StateId = 0;
                            string SapNumber = "";
                            string SppiNumber = "";
                            string UpdateUser = "";

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("societyId", out var soIVal))
                                    SocietyId = Convert.ToInt32(soIVal);
                                if (request.Parameters.TryGetValue("societyName", out var sNVal))
                                    SocietyName = sNVal.ToString();
                                if (request.Parameters.TryGetValue("rfc", out var rfCVal))
                                    Rfc = rfCVal.ToString();
                                if (request.Parameters.TryGetValue("street", out var sVal))
                                    Street = sVal.ToString();
                                if (request.Parameters.TryGetValue("innerNumber", out var iNVal))
                                    InnerNumber = iNVal.ToString();
                                if (request.Parameters.TryGetValue("outsideNumber", out var oNVal))
                                    OutsideNumber = oNVal.ToString();
                                if (request.Parameters.TryGetValue("suburb", out var sbVal))
                                    Suburb = sbVal.ToString();
                                if (request.Parameters.TryGetValue("city", out var cVal))
                                    City = cVal.ToString();
                                if (request.Parameters.TryGetValue("municipality", out var mVal))
                                    Municipality = mVal.ToString();
                                if (request.Parameters.TryGetValue("countryId", out var cIVal))
                                    CountryId = Convert.ToInt32(cIVal);
                                if (request.Parameters.TryGetValue("stateId", out var sIVal))
                                    StateId = Convert.ToInt32(sIVal);
                                if (request.Parameters.TryGetValue("sapNumber", out var spNVal))
                                    SapNumber = spNVal.ToString();
                                if (request.Parameters.TryGetValue("SppiNumber", out var sppiNVal))
                                    SppiNumber = sppiNVal.ToString();
                                if (request.Parameters.TryGetValue("UpdateUser", out var rUVal))
                                    UpdateUser = rUVal.ToString();
                            }

                            var society = new Society
                            {
                                SocietyId = SocietyId,
                                SocietyName = SocietyName,
                                Rfc = Rfc,
                                Street = Street,
                                InnerNumber = InnerNumber,
                                OutsideNumber = OutsideNumber,
                                Suburb = Suburb,
                                City = City,
                                Municipality = Municipality,
                                CountryId = CountryId,
                                StateId = StateId,
                                SapNumber = SapNumber,
                                SppiNumber = SppiNumber,
                                UpdateUser = UpdateUser,
                            };

                            return await putService.UpdateSociety(society, request.Token);
                        }

                    case "UpdateStatus":
                        {
                            int StatusId = 0;
                            string StatusName = "";
                            int ProcessId = 0;
                            string UpdateUser = "";

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("StatusId", out var sIVal))
                                    StatusId = Convert.ToInt32(sIVal);
                                if (request.Parameters.TryGetValue("statusName", out var sNVal))
                                    StatusName = sNVal.ToString();
                                if (request.Parameters.TryGetValue("processId", out var pIVal))
                                    ProcessId = Convert.ToInt32(pIVal);
                                if (request.Parameters.TryGetValue("updateUser", out var rUVal))
                                    UpdateUser = rUVal.ToString();
                            }

                            var status = new Status
                            {
                                StatusId = StatusId,
                                StatusName = StatusName,
                                ProcessId = ProcessId,
                                UpdateUser = UpdateUser,
                            };

                            return await putService.UpdateStatus(status, request.Token);
                        }

                    case "UpdateStudyType":
                        {
                            int StudyTypeId = 0;
                            string StudyTypeName = "";
                            string UpdateUser = "";

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("studyTypeId", out var stIVal))
                                    StudyTypeId = Convert.ToInt32(stIVal);
                                if (request.Parameters.TryGetValue("studyTypeName", out var sNVal))
                                    StudyTypeName = sNVal.ToString();
                                if (request.Parameters.TryGetValue("updateUser", out var uUVal))
                                    UpdateUser = uUVal.ToString();
                            }

                            var studyType = new StudyType
                            {
                                StudyTypeId = StudyTypeId,
                                StudyTypeName = StudyTypeName,
                                UpdateUser = UpdateUser,
                            };

                            return await putService.UpdateStudyType(studyType, request.Token);
                        }

                    case "UpdateUser":
                        {
                            string UserId = "";
                            string UserName = "";
                            string Email = "";
                            string Phone = "";
                            int BusinessAreaId = 0;
                            int RoleId = 0;
                            string UpdateUser = "";
                            int UserTypeId = 0; ;

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("userId", out var uIVal))
                                    UserId = uIVal.ToString();
                                if (request.Parameters.TryGetValue("userName", out var uNVal))
                                    UserName = uNVal.ToString();
                                if (request.Parameters.TryGetValue("email", out var eVal))
                                    Email = eVal.ToString();
                                if (request.Parameters.TryGetValue("phone", out var pVal))
                                    Phone = pVal.ToString();
                                if (request.Parameters.TryGetValue("businessAreaId", out var baIVal))
                                    BusinessAreaId = Convert.ToInt32(baIVal);
                                if (request.Parameters.TryGetValue("roleId", out var rIVal))
                                    RoleId = Convert.ToInt32(rIVal);
                                if (request.Parameters.TryGetValue("updateUser", out var uUVal))
                                    UpdateUser = uUVal.ToString();
                                if (request.Parameters.TryGetValue("userTypeId", out var utIVal))
                                    UserTypeId = Convert.ToInt32(utIVal);
                            }

                            var user = new User
                            {
                                UserId = UserId,
                                UserName = UserName,
                                Email = Email,
                                Phone = Phone,
                                BusinessAreaId = BusinessAreaId,
                                RoleId = RoleId,
                                UpdateUser = UpdateUser,
                                UserTypeId = UserTypeId
                            };

                            return await putService.UpdateUser(user, request.Token);
                        }

                    case "UpdateUserType":
                        {
                            int UserTypeId = 0;
                            string UserTypeName = "";
                            string UpdateUser = "";

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("userTypeId", out var utIVal))
                                    UserTypeId = Convert.ToInt32(utIVal);
                                if (request.Parameters.TryGetValue("userTypeName", out var utNVal))
                                    UserTypeName = utNVal.ToString();
                                if (request.Parameters.TryGetValue("updateUser", out var uUVal))
                                    UpdateUser = uUVal.ToString();
                            }

                            var userType = new UserType
                            {
                                UserTypeId = UserTypeId,
                                UserTypeName = UserTypeName,
                                UpdateUser = UpdateUser,
                            };

                            return await putService.UpdateUserType(userType, request.Token);
                        }

                    case "UpdateZone":
                        {
                            int ZoneId = 0;
                            string ZoneName = "";
                            string UpdateUser = "";

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("zoneId", out var zIVal))
                                    ZoneId = Convert.ToInt32(zIVal);
                                if (request.Parameters.TryGetValue("zoneName", out var zNVal))
                                    ZoneName = zNVal.ToString();
                                if (request.Parameters.TryGetValue("UpdateUser", out var uUVal))
                                    UpdateUser = uUVal.ToString();
                            }

                            var zone = new Zone
                            {
                                ZoneId = ZoneId,
                                ZoneName = ZoneName,
                                UpdateUser = UpdateUser,
                            };

                            return await putService.UpdateZone(zone, request.Token);
                        }

                    case "UpdateIntegratorBoardMeeting":
                        {
                            int businessId = 0;
                            int integratorBoardMeetingId = 0;
                            string integratorBoardMeetingName = "";
                            string integratorBoardMeetingDescription = "";
                            string user = "";

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("integratorBoardMeetingId", out var ibmIVal))
                                    integratorBoardMeetingId = Convert.ToInt32(ibmIVal);
                                if (request.Parameters.TryGetValue("businessId", out var bIVal))
                                    businessId = Convert.ToInt32(bIVal);
                                if (request.Parameters.TryGetValue("integratorBoardMeetingName", out var ibmNVal))
                                    integratorBoardMeetingName = ibmNVal.ToString();
                                if (request.Parameters.TryGetValue("integratorBoardMeetingDescription", out var ibmDVal))
                                    integratorBoardMeetingDescription = ibmDVal.ToString();
                                if (request.Parameters.TryGetValue("user", out var uVal))
                                    user = uVal.ToString();
                            }

                            var integratorBoardMeeting = new IntegratorBoardMeeting
                            {
                                integratorBoardMeetingId = integratorBoardMeetingId,
                                businessId = businessId,
                                integratorBoardMeetingName = integratorBoardMeetingName,
                                integratorBoardMeetingDescription = integratorBoardMeetingDescription,
                                user = user,
                            };
                            return await putService.UpdateIntegratorBoardMeeting(integratorBoardMeeting, request.Token);
                        }
                    case "DeleteBusiness":
                        {
                            int BusinessId = 0;
                            string User = "";
                            bool active = true;

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("businessId", out var bIVal))
                                    BusinessId = Convert.ToInt32(bIVal);                        
                                if (request.Parameters.TryGetValue("User", out var userVal))
                                    User = userVal.ToString();
                                if (request.Parameters.TryGetValue("active", out var activeVal))
                                    active = Convert.ToBoolean(activeVal);
                            }

                            var business = new Business
                            {
                                BusinessId = BusinessId,
                                User = User,
                                Active = active
                            };

                            return await deleteService.DeleteBusiness(business, request.Token);
                        }

                    case "DeleteBusinessGroup":
                        {
                            int BusinessGroupId = 0;
                            bool Active = true;

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("BusinessGroupId", out var bgNVal))
                                    BusinessGroupId = Convert.ToInt32(bgNVal);
                                if (request.Parameters.TryGetValue("active", out var activeVal))
                                    Active = Convert.ToBoolean(activeVal);
                            }

                            var businessGroup = new BusinessGroup
                            {
                                BusinessGroupId = BusinessGroupId,
                                Active = Active
                            };

                            return await deleteService.DeleteBusinessGroup(businessGroup, request.Token);
                        }

                    case "DeleteBusinessType":
                        {
                            int BusinessTypeId = 0;
                            string UpdateUser = "";
                            bool Active = true;

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("BusinessTypeId", out var btIVal))
                                    BusinessTypeId = Convert.ToInt32(btIVal);
                                if (request.Parameters.TryGetValue("UpdateUser", out var uVal))
                                    UpdateUser = uVal.ToString();
                                if (request.Parameters.TryGetValue("active", out var activeVal))
                                    Active = Convert.ToBoolean(activeVal);
                            }

                            var businessType = new BusinessType
                            {
                                BusinessTypeId = BusinessTypeId,
                                UpdateUser = UpdateUser,
                                Active = Active
                            };

                            return await deleteService.DeleteBusinessType(businessType, request.Token);
                        }

                    case "DeleteClientType":
                        {
                            int ClientTypeId = 0;
                            string UpdateUser = "";
                            bool Active = true;

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("clientTypeId", out var ctIVal))
                                    ClientTypeId = Convert.ToInt32(ctIVal);
                                if (request.Parameters.TryGetValue("updateUser", out var uVal))
                                    UpdateUser = uVal.ToString();
                                if (request.Parameters.TryGetValue("active", out var activeVal))
                                    Active = Convert.ToBoolean(activeVal);
                            }

                            var clientType = new ClientType
                            {
                                ClientTypeId = ClientTypeId,
                                UpdateUser = UpdateUser,
                                Active = Active
                            };

                            return await deleteService.DeleteClientType(clientType, request.Token);
                        }

                    case "DeleteCostCenter":
                        {
                            int CostCenterId = 0;
                            string UpdateUser = "";               
                            bool Active = true;

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("costCenterId", out var ccIVal))
                                    CostCenterId = Convert.ToInt32(ccIVal);
                                if (request.Parameters.TryGetValue("updateUser", out var uUVal))
                                    UpdateUser = uUVal.ToString();
                                if (request.Parameters.TryGetValue("active", out var activeVal))
                                    Active = Convert.ToBoolean(activeVal);
                            }

                            var costCenter = new CostCenter
                            {
                                CostCenterId = CostCenterId,
                                UpdateUser = UpdateUser,
                                Active = Active
                            };

                            return await deleteService.DeleteCostCenter(costCenter, request.Token);
                        }

                    case "DeleteCustomerContact":
                        {
                            int CustomerContactId = 0;                      
                            string UpdateUser = "";
                            bool Active = true;

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("customerContactId", out var ccIVal))
                                    CustomerContactId = Convert.ToInt32(ccIVal);                               
                                if (request.Parameters.TryGetValue("updateUser", out var uUVal))
                                    UpdateUser = uUVal.ToString();
                                if (request.Parameters.TryGetValue("active", out var activeVal))
                                    Active = Convert.ToBoolean(activeVal);
                            }

                            var customerContact = new CustomerContact
                            {
                                CustomerContactId = CustomerContactId,                               
                                UpdateUser = UpdateUser,
                                Active = Active
                            };

                            return await deleteService.DeleteCustomerContact(customerContact, request.Token);
                        }

                    case "DeleteHeading":
                        {
                            int HeadingId = 0;
                            string UpdateUser = "";
                            bool Active = true;

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("headingId", out var hIVal))
                                    HeadingId = Convert.ToInt32(hIVal);
                                if (request.Parameters.TryGetValue("updateUser", out var uUVal))
                                    UpdateUser = uUVal.ToString();
                                if (request.Parameters.TryGetValue("active", out var activeVal))
                                    Active = Convert.ToBoolean(activeVal);
                            }

                            var heading = new Heading
                            {
                                HeadingId = HeadingId,
                                UpdateUser = UpdateUser,
                                Active = Active
                            };

                            return await deleteService.DeleteHeading(heading, request.Token);
                        }

                    case "DeleteMethodology":
                        {
                            int MethodologyId = 0;
                            string UpdateUser = "";
                            bool Active = true;

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("methodologyId", out var mIVal))
                                    MethodologyId = Convert.ToInt32(mIVal);
                                if (request.Parameters.TryGetValue("updateUser", out var uUVal))
                                    UpdateUser = uUVal.ToString();
                                if (request.Parameters.TryGetValue("active", out var activeVal))
                                    Active = Convert.ToBoolean(activeVal);
                            }

                            var methodology = new Methodology
                            {
                                MethodologyId = MethodologyId,
                                UpdateUser = UpdateUser,
                                Active = Active
                            };

                            return await deleteService.DeleteMethodology(methodology, request.Token);
                        }

                    case "DeletePercentage":
                        {
                            int PercentageId = 0;                         
                            string UpdateUser = "";
                            bool Active = true;

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("percentageId", out var pIVal))
                                    PercentageId = Convert.ToInt32(pIVal);                               
                                if (request.Parameters.TryGetValue("updateUser", out var uUVal))
                                    UpdateUser = uUVal.ToString();
                                if (request.Parameters.TryGetValue("active", out var activeVal))
                                    Active = Convert.ToBoolean(activeVal);
                            }

                            var percentage = new Percentage
                            {
                                PercentageId = PercentageId,                             
                                UpdateUser = UpdateUser,
                                Active = Active
                            };

                            return await deleteService.DeletePercentage(percentage, request.Token);
                        }

                    case "DeleteProcess":
                        {
                            int ProcessId  = 0;
                            string UpdateUser = "";
                            bool Active = true;

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("processId", out var pIVal))
                                    ProcessId = Convert.ToInt32(pIVal);
                                if (request.Parameters.TryGetValue("updateUser", out var uUVal))
                                    UpdateUser = uUVal.ToString();
                                if (request.Parameters.TryGetValue("active", out var activeVal))
                                    Active = Convert.ToBoolean(activeVal);
                            }

                            var process = new Process
                            {
                                ProcessId = ProcessId,
                                UpdateUser = UpdateUser,
                                Active = Active
                            };

                            return await deleteService.DeleteProcess(process, request.Token);
                        }

                    case "DeleteProjectManager":
                        {
                            int ProjectManagerId = 0;
                            string UpdateUser = "";
                            bool Active = true;

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("projectManagerId", out var pmIVal))
                                    ProjectManagerId = Convert.ToInt32(pmIVal);
                                if (request.Parameters.TryGetValue("updateUser", out var uUVal))
                                    UpdateUser = uUVal.ToString();
                                if (request.Parameters.TryGetValue("active", out var activeVal))
                                    Active = Convert.ToBoolean(activeVal);
                            }

                            var projectManager = new ProjectManager
                            {
                                ProjectManagerId = ProjectManagerId,
                                UpdateUser = UpdateUser,
                                Active = Active
                            };

                            return await deleteService.DeleteProjectManager(projectManager, request.Token);
                        }

                    case "DeleteSociety":
                        {
                            int SocietyId = 0;                          
                            string UpdateUser = "";
                            bool Active = true;

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("SocietyId", out var sIVal))
                                    SocietyId = Convert.ToInt32(sIVal);                               
                                if (request.Parameters.TryGetValue("updateUser", out var uUVal))
                                    UpdateUser = uUVal.ToString();
                                if (request.Parameters.TryGetValue("active", out var activeVal))
                                    Active = Convert.ToBoolean(activeVal);
                            }

                            var society = new Society
                            {
                                SocietyId = SocietyId,                             
                                UpdateUser = UpdateUser,
                                Active = Active
                            };

                            return await deleteService.DeleteSociety(society, request.Token);
                        }

                    case "DeleteStatus":
                        {
                            int StatusId = 0;
                            string UpdateUser = "";
                            bool Active = true;

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("statusId", out var sIVal))
                                    StatusId = Convert.ToInt32(sIVal);
                                if (request.Parameters.TryGetValue("updateUser", out var uUVal))
                                    UpdateUser = uUVal.ToString();
                                if (request.Parameters.TryGetValue("active", out var activeVal))
                                    Active = Convert.ToBoolean(activeVal);
                            }

                            var status = new Status
                            {
                                StatusId = StatusId,
                                UpdateUser = UpdateUser,
                                Active = Active
                            };

                            return await deleteService.DeleteStatus(status, request.Token);
                        }

                    case "DeleteStudyType":
                        {
                            int StudyTypeId = 0;
                            string UpdateUser = "";
                            bool Active = true;

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("StudyTypeId", out var sIVal))
                                    StudyTypeId = Convert.ToInt32(sIVal);
                                if (request.Parameters.TryGetValue("updateUser", out var uUVal))
                                    UpdateUser = uUVal.ToString();
                                if (request.Parameters.TryGetValue("active", out var activeVal))
                                    Active = Convert.ToBoolean(activeVal);
                            }

                            var studyType = new StudyType
                            {
                                StudyTypeId = StudyTypeId,
                                UpdateUser = UpdateUser,
                                Active = Active
                            };

                            return await deleteService.DeleteStudyType(studyType, request.Token);
                        }

                    case "DeleteUser":
                        {
                            string UserId = "";
                            string UpdateUser = "";

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("userId", out var uIVal))
                                    UserId = uIVal.ToString();
                                if (request.Parameters.TryGetValue("updateUser", out var uUVal))
                                    UpdateUser = uUVal.ToString();
                            }

                            var user = new User
                            {
                                UserId = UserId,
                                UpdateUser = UpdateUser,               
                            };

                            return await deleteService.DeleteUser(user, request.Token);
                        }

                    case "DeleteUserType":
                        {
                            int UserTypeId = 0;
                            string UpdateUser = "";
                            bool Active = true; ;

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("userTypeId", out var utIVal))
                                    UserTypeId = Convert.ToInt32(utIVal);
                                if (request.Parameters.TryGetValue("updateUser", out var uUVal))
                                    UpdateUser = uUVal.ToString();
                                if (request.Parameters.TryGetValue("active", out var activeVal))
                                    Active = Convert.ToBoolean(activeVal);
                            }

                            var userType = new UserType
                            {
                                UserTypeId = UserTypeId,
                                UpdateUser = UpdateUser,
                                Active = Active
                            };

                            return await deleteService.DeleteUserType(userType, request.Token);
                        }

                    case "DeleteZone":
                        {
                            int ZoneId = 0;
                            string UpdateUser = "";
                            bool Active = true; ;

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("ZoneId", out var zIVal))
                                    ZoneId = Convert.ToInt32(zIVal);
                                if (request.Parameters.TryGetValue("updateUser", out var uUVal))
                                    UpdateUser = uUVal.ToString();
                                if (request.Parameters.TryGetValue("Active", out var activeVal))
                                    Active = Convert.ToBoolean(activeVal);
                            }

                            var zone = new Zone
                            {
                                ZoneId = ZoneId,
                                UpdateUser = UpdateUser,
                                Active = Active
                            };

                            return await deleteService.DeleteZone(zone, request.Token);
                        }

                    case "DeleteIntegratorBoardMeeting":
                        {
                            int integratorBoardMeetingId = 0;
                            string user = "";
                            bool active = true;

                            if (request.Parameters != null)
                            {
                                if (request.Parameters.TryGetValue("integratorBoardMeetingId", out var ibmIVal))
                                    integratorBoardMeetingId = Convert.ToInt32(ibmIVal);                          
                                if (request.Parameters.TryGetValue("user", out var uVal))
                                    user = uVal.ToString();
                                if (request.Parameters.TryGetValue("active", out var activeVal))
                                    active = Convert.ToBoolean(activeVal);
                            }

                            var integratorBoardMeeting = new IntegratorBoardMeeting
                            {
                                integratorBoardMeetingId = integratorBoardMeetingId,                    
                                user = user,
                                active = active
                            };
                            return await deleteService.DeleteIntegratorBoardMeeting(integratorBoardMeeting, request.Token);
                        }

                    default:
                        return Response<string>.Transform(
                            StatusCodes.Status400BadRequest,
                            $"Unknown action: {request.Action}",
                            string.Empty
                        );
                }
            }
            catch (Exception ex)
            {
                return Response<string>.Transform(
                    StatusCodes.Status500InternalServerError,
                    ex.Message,
                    string.Empty
                );
            }
        }
        private object WarningResponse(string message)
        {
            return new
            {
                success = false,
                warning = true,
                message,
                timestamp = DateTime.UtcNow
            };
        }
    }
}