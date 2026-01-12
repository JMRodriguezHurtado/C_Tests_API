namespace GSUPAXRADARCatalogs.Application.DTO
{
    /// <summary>
    /// ProjectManagerDto Data Transfer Object Class
    /// </summary>
    public class ProjectManagerDto
    {
        /// <summary>
        /// ProjectManagerId Property
        /// </summary>
        public int? ProjectManagerId { get; set; }

        /// <summary>
        /// ProjectManagerName Property
        /// </summary>
        public string? ProjectManagerName { get; set; }

        /// <summary>
        /// EmployeeKey Property
        /// </summary>
        public string? EmployeeKey { get; set; }

        /// <summary>
        /// BusinessId Property
        /// </summary>
        public int? BusinessId { get; set; }
    }
}
