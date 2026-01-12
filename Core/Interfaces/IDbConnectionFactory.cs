using System.Data;

namespace GSUPAXRADARCatalogs.Core.Interfaces
{
    /// <summary>
    /// IDbConnectionFactory Contract
    /// </summary>
    public interface IDbConnectionFactory
    {
        /// <summary>
        /// CreateConnection Definition Method
        /// </summary>
        /// <returns></returns>
        IDbConnection CreateConnection();
    }
}
