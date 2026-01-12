using GSUPAXRADARCatalogs.Core.Entities;

namespace GSUPAXRADARCatalogs.Core.Interfaces
{
    /// <summary>
    /// ICreateCatalogRepository Contract
    /// </summary>
    public interface ICreateCatalogRepository
    {
        /// <summary>
        /// CreateBusiness Definition Method
        /// </summary>
        /// <param name="costCenterId"></param>
        /// <param name="businessName"></param>
        /// <param name="businessDescription"></param>
        /// <param name="user"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        Task<string> CreateBusiness(int costCenterId, string businessName, string businessDescription, string user, bool active);

        /// <summary>
        /// CreateBusinessGroup Definition Method
        /// </summary>
        /// <param name="businessGroupNumber"></param>
        /// <param name="businessGroupDescription"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        Task<string> CreateBusinessGroup(int businessGroupNumber, string businessGroupDescription, bool active);

        /// <summary>
        /// CreateBusinessType Definition Method
        /// </summary>
        /// <param name="businessTypeName"></param>
        /// <param name="registerUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        Task<string> CreateBusinessType(string businessTypeName, string registerUser, bool active);

        /// <summary>
        /// CreateClientType Definition Method
        /// </summary>
        /// <param name="clientTypeName"></param>
        /// <param name="registerUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        Task<string> CreateClientType(string clientTypeName, string registerUser, bool active);

        /// <summary>
        /// CreateCostCenter Definition Method
        /// </summary>
        /// <param name="parentCostCenterId"></param>
        /// <param name="costCenterNumber"></param>
        /// <param name="registerUser"></param>
        /// <param name="active"></param>
        /// <param name="openingDate"></param>
        /// <param name="closingDate"></param>
        /// <param name="costCenterDescription"></param>
        /// <param name="businessGroupId"></param>
        /// <returns></returns>
        Task<string> CreateCostCenter(int parentCostCenterId, string costCenterNumber, string registerUser, bool active, DateTime openingDate, DateTime closingDate, string costCenterDescription, int businessGroupId);

        /// <summary>
        /// CreateCustomerContact Definition Method
        /// </summary>
        /// <param name="customerId"></param>
        /// <param name="customerContactName"></param>
        /// <param name="phone"></param>
        /// <param name="email"></param>
        /// <param name="registerUser"></param>
        /// <param name="active"></param>
        /// <param name="clientTypeId"></param>
        /// <returns></returns>
        Task<string> CreateCustomerContact(int customerId, string customerContactName, string phone, string email, string registerUser, bool active, int clientTypeId);

        /// <summary>
        /// CreateHeading Definition Method
        /// </summary>
        /// <param name="headingName"></param>
        /// <param name="headingOtherSystemId"></param>
        /// <param name="forResearch"></param>
        /// <param name="registerUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        Task<string> CreateHeading(string headingName, string headingOtherSystemId, bool forResearch, string registerUser, bool active);

        /// <summary>
        /// CreateMethodology Definition Method
        /// </summary>
        /// <param name="methodologyName"></param>
        /// <param name="registerUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        Task<string> CreateMethodology(string methodologyName, string registerUser, bool active);

        /// <summary>
        /// CreatePercentage Definition Method
        /// </summary>
        /// <param name="businessId"></param>
        /// <param name="zoneId"></param>
        /// <param name="businessTypeId"></param>
        /// <param name="studyTypeId"></param>
        /// <param name="grossContribution"></param>
        /// <param name="spent"></param>
        /// <param name="contribution"></param>
        /// <param name="internalClient"></param>
        /// <param name="externalClientFirstInvoice"></param>
        /// <param name="externalClientSubsequentInvoice"></param>
        /// <param name="utility"></param>
        /// <param name="agencyFee"></param>
        /// <param name="shared"></param>
        /// <param name="registerUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        Task<string> CreatePercentage(int businessId, int zoneId, int businessTypeId, int studyTypeId, decimal grossContribution, decimal spent, decimal contribution, decimal internalClient,
            decimal externalClientFirstInvoice, decimal externalClientSubsequentInvoice, decimal utility, decimal agencyFee, bool shared, string registerUser, bool active);

        /// <summary>
        /// CreateProcess Definition Method
        /// </summary>
        /// <param name="processName"></param>
        /// <param name="registerUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        Task<string> CreateProcess(string processName, string registerUser, bool active);

        /// <summary>
        /// CreateProjectManager Definition Method
        /// </summary>
        /// <param name="employeeKey"></param>
        /// <param name="projectManagerName"></param>
        /// <param name="businessId"></param>
        /// <param name="registerUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        Task<string> CreateProjectManager(string employeeKey, string projectManagerName, int businessId, string registerUser, bool active);

        /// <summary>
        /// CreateSociety Definition Method
        /// </summary>
        /// <param name="societyName"></param>
        /// <param name="rfc"></param>
        /// <param name="street"></param>
        /// <param name="innerNumber"></param>        
        /// <param name="outsideNumber"></param>
        /// <param name="suburb"></param>
        /// <param name="city"></param>
        /// <param name="municipality"></param>
        /// <param name="countryId"></param>        
        /// <param name="stateId"></param>
        /// <param name="sapNumber"></param>
        /// <param name="sppiNumber"></param>
        /// <param name="active"></param>
        /// <param name="registerUser"></param>       
        /// <returns></returns>
        Task<string> CreateSociety(string societyName, string rfc, string street, string innerNumber, string outsideNumber, string suburb, string city, string municipality, int countryId,
            int stateId, string sapNumber, string sppiNumber, bool active, string registerUser);

        /// <summary>
        /// CreateStatus Definition Method
        /// </summary>
        /// <param name="processId"></param>
        /// <param name="statusName"></param>
        /// <param name="registerUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        Task<string> CreateStatus(int processId, string statusName, string registerUser, bool active);

        /// <summary>
        /// CreateStudyType Definition Method
        /// </summary>
        /// <param name="studyTypeName"></param>
        /// <param name="registerUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        Task<string> CreateStudyType(string studyTypeName, string registerUser, bool active);

        /// <summary>
        /// CreateUser Definition Method
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="userName"></param>
        /// <param name="email"></param>
        /// <param name="phone"></param>
        /// <param name="businessAreaId"></param>
        /// <param name="roleId"></param>
        /// <param name="registerUser"></param>
        /// <param name="userTypeId"></param>
        /// <returns></returns>
        Task<string> CreateUser(string userId, string userName, string email, string phone, int businessAreaId, int roleId, string registerUser, int userTypeId);

        /// <summary>
        /// CreateUserType Definition Method
        /// </summary>
        /// <param name="userTypeName"></param>
        /// <param name="registerUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        Task<string> CreateUserType(string userTypeName, string registerUser, bool active);

        /// <summary>
        /// CreateZone Definition Method
        /// </summary>
        /// <param name="zoneName"></param>
        /// <param name="registerUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        Task<string> CreateZone(string zoneName, string registerUser, bool active);

        /// <summary>
        /// CreateIntegratorBoardMeeting Definition Method
        /// </summary>
        /// <param name="businessId"></param>
        /// <param name="integratorBoardMeetingName"></param>
        /// <param name="integratorBoardMeetingDescription"></param>
        /// <param name="user"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        Task<string> CreateIntegratorBoardMeeting(int businessId, string integratorBoardMeetingName, string integratorBoardMeetingDescription, string user, bool active);
    }
}
