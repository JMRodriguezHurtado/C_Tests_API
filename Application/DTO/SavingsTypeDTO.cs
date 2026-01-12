namespace GSUPAXRADARCatalogs.Application.DTO
{
    /// <summary>
    /// SavingsTypeDto Entity Class
    /// </summary>
    public class SavingsTypeDto
    {
        /// <summary>
        /// SavingsTypeId Property
        /// </summary>
        public int SavingsTypeId { get; set; }
        /// <summary>
        /// SavingsTypeName Property
        /// </summary>
        public string? SavingsTypeName { get; set; }
        /// <summary>
        /// Active Property
        /// </summary>
        public bool Active { get; set; }
        /// <summary>
        /// RegistrationDate Property
        /// </summary>
        public DateTime RegistrationDate { get; set; }
        /// <summary>
        /// UpdateDate Property
        /// </summary>
        public DateTime? UpdateDate { get; set; }
        /// <summary>
        /// UserCreation Property
        /// </summary>
        public string? UserCreation { get; set; }
        /// <summary>
        /// UserModification Property
        /// </summary>
        public string? UserModification { get; set; }
    }
}
