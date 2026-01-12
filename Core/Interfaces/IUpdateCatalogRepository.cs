using GSUPAXRADARCatalogs.Application.DTO;
using GSUPAXRADARCatalogs.Core.Entities;

namespace GSUPAXRADARCatalogs.Core.Interfaces
{
    /// <summary>
    /// IUpdateCatalogRepository Contract
    /// </summary>
    public interface IUpdateCatalogRepository
    {
        /// <summary>
        /// UpdateBusiness Definition Method
        /// </summary>
        /// <param name="businessId"></param>
        /// <param name="costCenterId"></param>
        /// <param name="businessName"></param>
        /// <param name="businessDescription"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        Task<string> UpdateBusiness(int businessId, int costCenterId, string businessName, string businessDescription, string user);

        /// <summary>
        /// UpdateBusinessGroup Definition Method
        /// </summary>
        /// <param name="businessGroupId"></param>
        /// <param name="businessGroupNumber"></param>
        /// <param name="businessGroupDescription"></param>
        /// <returns></returns>
        Task<string> UpdateBusinessGroup(int businessGroupId, int businessGroupNumber, string businessGroupDescription);

        /// <summary>
        /// UpdateBusinessGroup Definition Method
        /// </summary>
        /// <param name="businessTypeId"></param>
        /// <param name="businessTypeName"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        Task<string> UpdateBusinessType(int businessTypeId, string businessTypeName, string updateUser);

        /// <summary>
        /// UpdateClientType Definition Method
        /// </summary>
        /// <param name="clientTypeId"></param>
        /// <param name="clientTypeName"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        Task<string> UpdateClientType(int clientTypeId, string clientTypeName, string updateUser);

        /// <summary>
        /// UpdateCostCenter Definition Method
        /// </summary>
        /// <param name="costCenterId"></param>
        /// <param name="parentCostCenterId"></param>
        /// <param name="costCenterNumber"></param>
        /// <param name="updateUser"></param>
        /// <param name="openingDate"></param>
        /// <param name="closingDate"></param>
        /// <param name="costCenterDescription"></param>
        /// <param name="businessGroupId"></param>
        /// <returns></returns>
        Task<string> UpdateCostCenter(int costCenterId, int parentCostCenterId, string costCenterNumber, string updateUser, DateTime openingDate, DateTime closingDate, string costCenterDescription, int businessGroupId);

        /// <summary>
        /// UpdateCustomerContact Definition Method
        /// </summary>
        /// <param name="customerId"></param>
        /// <param name="customerContactId"></param>
        /// <param name="customerContactName"></param>
        /// <param name="phone"></param>
        /// <param name="email"></param>
        /// <param name="updateUser"></param>
        /// <param name="clientTypeId"></param>
        /// <returns></returns>
        Task<string> UpdateCustomerContact(int customerContactId, int customerId, string customerContactName, string phone, string email, string updateUser, int clientTypeId);

        /// <summary>
        /// UpdateHeading Definition Method
        /// </summary>
        /// <param name="headingId"></param>
        /// <param name="headingName"></param>
        /// <param name="headingOtherSystemId"></param>
        /// <param name="forResearch"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        Task<string> UpdateHeading(int headingId, string headingName, string headingOtherSystemId, bool forResearch, string updateUser);

        /// <summary>
        /// UpdateMethodology Definition Method
        /// </summary>
        /// <param name="methodologyId"></param>
        /// <param name="methodologyName"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        Task<string> UpdateMethodology(int methodologyId, string methodologyName, string updateUser);

        /// <summary>
        /// UpdatePercentage Definition Method
        /// </summary>
        /// <param name="percentageId"></param>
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
        /// <param name="updateUser"></param>
        /// <returns></returns>
        Task<string> UpdatePercentage(int percentageId, int businessId, int zoneId, int businessTypeId, int studyTypeId, decimal grossContribution, decimal spent, decimal contribution, decimal internalClient,
            decimal externalClientFirstInvoice, decimal externalClientSubsequentInvoice, decimal utility, decimal agencyFee, bool shared, string updateUser);

        /// <summary>
        /// UpdatePercentage Definition Method
        /// </summary>
        /// <param name="processId"></param>
        /// <param name="processName"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        Task<string> UpdateProcess(int processId, string processName, string updateUser);

        /// <summary>
        /// UpdateProjectManager Definition Method
        /// </summary>
        /// <param name="projectManagerId"></param>
        /// <param name="employeeKey"></param>
        /// <param name="projectManagerName"></param>
        /// <param name="businessId"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        Task<string> UpdateProjectManager(int projectManagerId, string employeeKey, string projectManagerName, int businessId, string updateUser);

        /// <summary>
        /// UpdateSociety Definition Method
        /// </summary>
        /// <param name="societyId"></param>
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
        /// <param name="updateUser"></param>   
        /// <returns></returns>
        Task<string> UpdateSociety(int societyId, string societyName, string rfc, string street, string innerNumber, string outsideNumber, string suburb, string city, string municipality, int countryId,
            int stateId, string sapNumber, string sppiNumber, string updateUser);

        /// <summary>
        /// UpdateStatus Definition Method
        /// </summary>
        /// <param name="statusId"></param>
        /// <param name="processId"></param>
        /// <param name="statusName"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        Task<string> UpdateStatus(int statusId, int processId, string statusName, string updateUser);

        /// <summary>
        /// UpdateStudyType Definition Method
        /// </summary>
        /// <param name="studyTypeId"></param>
        /// <param name="studyTypeName"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        Task<string> UpdateStudyType(int studyTypeId, string studyTypeName, string updateUser);

        /// <summary>
        /// UpdateUser Definition Method
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="userName"></param>
        /// <param name="email"></param>
        /// <param name="phone"></param>
        /// <param name="businessAreaId"></param>
        /// <param name="roleId"></param>
        /// <param name="updateUser"></param>
        /// <param name="userTypeId"></param>
        /// <returns></returns>
        Task<string> UpdateUser(string userId, string userName, string email, string phone, int businessAreaId, int roleId, string updateUser, int userTypeId);

        /// <summary>
        /// UpdateUserType Definition Method
        /// </summary>
        /// <param name="userTypeId"></param>
        /// <param name="userTypeName"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        Task<string> UpdateUserType(int userTypeId, string userTypeName, string updateUser);

        /// <summary>
        /// UpdateZone Definition Method
        /// </summary>
        /// <param name="zoneId"></param>
        /// <param name="zoneName"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        Task<string> UpdateZone(int zoneId, string zoneName, string updateUser);

        /// <summary>
        /// UpdateIntegratorBoardMeeting Definition Method
        /// </summary>
        /// <param name="businessId"></param>
        /// <param name="integratorBoardMeetingId"></param>
        /// <param name="integratorBoardMeetingName"></param>
        /// <param name="boardMeetingDescription"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        Task<string> UpdateIntegratorBoardMeeting(int businessId, int integratorBoardMeetingId, string integratorBoardMeetingName, string boardMeetingDescription, string user);
    }
}
