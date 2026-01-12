using GSUPAXRADARCatalogs.Core.Entities;

namespace GSUPAXRADARCatalogs.Core.Interfaces
{
    /// <summary>
    /// IDeleteCatalogRepository Contract
    /// </summary>
    public interface IDeleteCatalogRepository
    {
        /// <summary>
        /// DeleteBusiness Definition Method
        /// </summary>
        /// <param name="businessId"></param>
        /// <param name="user"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        Task<string> DeleteBusiness(int businessId, string user, bool active);

        /// <summary>
        /// DeleteBusinessGroup Definition Method
        /// </summary>
        /// <param name="businessGroupId"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        Task<string> DeleteBusinessGroup(int businessGroupId, bool active);

        /// <summary>
        /// DeleteBusinessType Definition Method
        /// </summary>
        /// <param name="businessTypeId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        Task<string> DeleteBusinessType(int businessTypeId, string updateUser, bool active);

        /// <summary>
        /// DeleteClientType Definition Method
        /// </summary>
        /// <param name="clientTypeId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        Task<string> DeleteClientType(int clientTypeId, string updateUser, bool active);

        /// <summary>
        /// DeleteCostCenter Definition Method
        /// </summary>
        /// <param name="costCenterId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        Task<string> DeleteCostCenter(int costCenterId, string updateUser, bool active);

        /// <summary>
        /// DeleteCustomerContact Definition Method
        /// </summary>
        /// <param name="customerContactId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        Task<string> DeleteCustomerContact(int customerContactId, string updateUser, bool active);

        /// <summary>
        /// DeleteHeading Definition Method
        /// </summary>
        /// <param name="headingId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        Task<string> DeleteHeading(int headingId, string updateUser, bool active);

        /// <summary>
        /// DeleteMethodology Definition Method
        /// </summary>
        /// <param name="methodologyId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        Task<string> DeleteMethodology(int methodologyId, string updateUser, bool active);

        /// <summary>
        /// DeletePercentage Definition Method
        /// </summary>
        /// <param name="percentageId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        Task<string> DeletePercentage(int percentageId, string updateUser, bool active);

        /// <summary>
        /// DeleteProcess Definition Method
        /// </summary>
        /// <param name="processId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        Task<string> DeleteProcess(int processId, string updateUser, bool active);

        /// <summary>
        /// DeleteProjectManager Definition Method
        /// </summary>
        /// <param name="projectManagerId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        Task<string> DeleteProjectManager(int projectManagerId, string updateUser, bool active);

        /// <summary>
        /// DeleteSociety Definition Method
        /// </summary>
        /// <param name="societyId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        Task<string> DeleteSociety(int societyId, string updateUser, bool active);

        /// <summary>
        /// DeleteStatus Definition Method
        /// </summary>
        /// <param name="statusId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        Task<string> DeleteStatus(int statusId, string updateUser, bool active);

        /// <summary>
        /// DeleteStudyType Definition Method
        /// </summary>
        /// <param name="studyTypeId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        Task<string> DeleteStudyType(int studyTypeId, string updateUser, bool active);

        /// <summary> 
        /// DeleteUser Definition Method
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="updateUser"></param>
        /// <returns></returns>
        Task<string> DeleteUser(string userId, string updateUser);

        /// <summary>
        /// DeleteUserType Definition Method
        /// </summary>
        /// <param name="userTypeId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        Task<string> DeleteUserType(int userTypeId, string updateUser, bool active);

        /// <summary>
        /// DeleteZone Definition Method
        /// </summary>
        /// <param name="zoneId"></param>
        /// <param name="updateUser"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        Task<string> DeleteZone(int zoneId, string updateUser, bool active);

        /// <summary>
        /// DeleteIntegratorBoardMeeting  Definition Method
        /// </summary>
        /// <param name="integratorBoardMeetingId"></param>
        /// <param name="user"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        Task<string> DeleteIntegratorBoardMeeting(int integratorBoardMeetingId, string user, bool active);
    }
}
    