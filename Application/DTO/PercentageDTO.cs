namespace GSUPAXRADARCatalogs.Application.DTO
{
    /// <summary>
    /// PercentageDto Data Transfer Object Class
    /// </summary>
    public class PercentageDto
    {
        /// <summary>
        /// PercentageId Property
        /// </summary>
        public int PercentageId { get; set; }

        /// <summary>
        /// GrossContribution Property
        /// </summary>
        public decimal? GrossContribution { get; set; }

        /// <summary>
        /// Spent Property
        /// </summary>
        public decimal Spent { get; set; }

        /// <summary>
        /// Contribution Property
        /// </summary>
        public decimal Contribution { get; set; }

        /// <summary>
        /// InternalClient Property
        /// </summary>
        public decimal InternalClient { get; set; }

        /// <summary>
        /// ExternalClientFirstInvoice Property
        /// </summary>
        public decimal ExternalClientFirstInvoice { get; set; }

        /// <summary>
        /// ExternalClientSubsequentInvoice Property
        /// </summary>
        public decimal ExternalClientSubsequentInvoice { get; set; }

        /// <summary>
        /// Utility Property
        /// </summary>
        public decimal Utility { get; set; }

        /// <summary>
        /// AgencyFee Property
        /// </summary>
        public decimal AgencyFee { get; set; }

        /// <summary>
        /// Shared Property
        /// </summary>
        public int Shared { get; set; }

        /// <summary>
        /// Active Property
        /// </summary>
        public bool Active { get; set; }

        /// <summary>
        /// RegisterDate Property
        /// </summary>
        public DateTime? RegisterDate { get; set; }

        /// <summary>
        /// UpdateDate Property
        /// </summary>
        public DateTime? UpdateDate { get; set; }

        /// <summary>
        /// RegisterUser Property
        /// </summary>
        public string? RegisterUser { get; set; }

        /// <summary>
        /// UpdateUser Property
        /// </summary>
        public string? UpdateUser { get; set; }

        /// <summary>
        /// BusinessId Property
        /// </summary>
        public int BusinessId { get; set; }

        /// <summary>
        /// BusinessName Property
        /// </summary>
        public string? BusinessName { get; set; }

        /// <summary>
        /// StudyTypeName Property
        /// </summary>
        public string? StudyTypeName { get; set; }

        /// <summary>
        /// ZoneId Property
        /// </summary>
        public int ZoneId { get; set; }

        /// <summary>
        /// ZoneName Property
        /// </summary>
        public string? ZoneName { get; set; }

        /// <summary> 
        /// BusinessTypeId Property
        /// </summary>
        public int BusinessTypeId { get; set; }

        /// <summary>
        /// BusinessTypeName Property
        /// </summary>
        public string? BusinessTypeName { get; set; }

        /// <summary>
        /// StudyTypeId Property
        /// </summary>
        public int StudyTypeId { get; set; }
    }
}
