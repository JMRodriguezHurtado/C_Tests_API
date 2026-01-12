using GSUPAXRADARCatalogs.Core.Entities;

namespace GSUPAXRADARCatalogs.Core.Interfaces
{
    /// <summary>
    /// IQueryCatalogRepository Contract
    /// </summary>
    public interface IQueryCatalogRepository
    {
        /// <summary>
        /// GetBusiness Definition Method
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<Business>> GetBusiness( );

        /// <summary>
        /// GetBusinessGroups Definition Method
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<BusinessGroup>> GetBusinessGroups( );

        /// <summary>
        /// GetBusinessGroups Definition Method
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<BusinessType>> GetBusinessTypes( );

        /// <summary>
        /// GetBusinessTypes Definition Method
        /// </summary>
        /// <param name="businessId"></param>
        /// <returns></returns>
        Task<IEnumerable<BusinessType>> GetBusinessTypes( int businessId );

        /// <summary>
        /// GetClientAll Definition Method
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<ClientIntegration>> GetClientsAll();

        /// <summary>
        /// GetClientTypes Definition Method
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<ClientType>> GetClientTypes( );

        /// <summary>
        /// GetCostCenters Definition Method
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<CostCenter>> GetCostCenters( );

        /// <summary>
        /// GetCostCenters Definition Method
        /// </summary>
        /// <param name="costCenterNumber"></param>
        /// <returns></returns>
        Task<IEnumerable<CostCenter>> GetCostCenters( string costCenterNumber );

        /// <summary>
        /// GetCurrencyTypes Definition Method
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<CurrencyType>> GetCurrencyTypes();

        /// <summary>
        /// GetCustomerContacts Definition Method
        /// </summary>
        /// <param name="customerId"></param>
        /// <param name="customerTypeId"></param>
        /// <param name="contactId"></param>
        /// <returns></returns>
        Task<IEnumerable<CustomerContact>> GetCustomerContacts( int customerId, int customerTypeId, int contactId );

        /// <summary>
        /// GetHeadings Definition Method
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<Heading>> GetHeadings( );

        /// <summary>
        /// GetMethodologies Definition Method
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<Methodology>> GetMethodologies( );

        /// <summary>
        /// GetPercentages Definition Method
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<Percentage>> GetPercentages( );

        /// <summary>
        /// GetPercentages Definition Method
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<Process>> GetProcess( );

        /// <summary>
        /// GetProjectManagers Definition Method
        /// </summary>
        /// <param name="businessId"></param>
        /// <returns></returns>
        Task<IEnumerable<ProjectManager>> GetProjectManagers( int businessId );

        /// <summary>
        /// GetProjectManagers Definition Method
        /// </summary>
        /// <param name="projectManagerId"></param>
        /// <param name="employeeKey"></param>
        /// <returns></returns>
        Task<IEnumerable<ProjectManager>> GetProjectManagers( int projectManagerId, string employeeKey );

        /// <summary>
        /// GetSavingsTypes Definition Method
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<SavingsType>> GetSavingsTypes();

        /// <summary>
        /// GetSocieties Definition Method
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<Society>> GetSocieties( );

        /// <summary>
        /// GetStatus Definition Method
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<Status>> GetStatus( );

        /// <summary>
        /// GetStudyTypes Definition Method
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<StudyType>> GetStudyTypes( );

        /// <summary>
        /// GetStudyTypes Definition Method
        /// </summary>
        /// <param name="businessId"></param>
        /// <returns></returns>
        Task<IEnumerable<StudyType>> GetStudyTypes( int businessId );

        /// <summary>
        /// GetStudyTypes Definition Method
        /// </summary>
        /// <param name="businessId"></param>
        /// <param name="zoneId"></param>
        /// <param name="businessTypeId"></param>
        /// <returns></returns>
        Task<IEnumerable<StudyType>> GetStudyTypes( int businessId, int zoneId, int businessTypeId );

        /// <summary> 
        /// GetUsers Definition Method
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<IEnumerable<User>> GetUsers( string? userId );

        /// <summary>
        /// GetUserTypes Definition Method
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<UserType>> GetUserTypes( );

        /// <summary>
        /// GetZones Definition Method
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<Zone>> GetZones( );

        /// <summary>
        /// GetBillingType Definition Method
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<BillingType>> GetBillingType();

        /// <summary>
        /// GetIntegratorBoardMeeting Definition Method
        /// </summary>
        /// <returns></returns>

        Task<IEnumerable<IntegratorBoardMeeting>> GetIntegratorBoardMeeting();

        /// <summary>
        /// GetLogIntegratorBoardMeetingById Definition Method
        /// </summary>
        /// <returns></returns>

        Task<IEnumerable<IntegratorBoardMeetingLog>> GetIntegratorBoardMeetingLogById(int integratorBoardMeetingId);

        /// <summary>
        /// GetIntegratorBoardMeeting Definition Method
        /// </summary>
        /// <returns></returns>

        Task<IEnumerable<IntegratorBoardMeeting>> GetIntegratorBoardMeeting(int businessId);
    }
}
