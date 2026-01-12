namespace GSUPAXRADARCatalogs.Core.Interfaces
{
    /// <summary>
    /// ILoggerManager Contract
    /// </summary>
    public interface ILoggerManager
    {
        /// <summary>
        /// LogInfo Definition Method
        /// </summary>
        /// <param name="message"></param>
        void LogInfo(string message);

        /// <summary>
        /// LogWarn Definition Method
        /// </summary>
        /// <param name="message"></param>
        void LogWarn(string message);

        /// <summary>
        /// LogDebug Definition Method
        /// </summary>
        /// <param name="message"></param>
        void LogDebug(string message);

        /// <summary>
        /// LogError Definition Method
        /// </summary>
        /// <param name="message"></param>
        void LogError(string message);
    }
}
