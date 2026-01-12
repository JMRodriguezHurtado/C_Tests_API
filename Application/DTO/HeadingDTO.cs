namespace GSUPAXRADARCatalogs.Application.DTO
{
    /// <summary>
    /// HeadingDto Data Transfer Object Class
    /// </summary>
    public class HeadingDto
    {
        /// <summary>
        /// HeadingId Property
        /// </summary>
        public int HeadingId { get; set; }

        /// <summary>
        /// HeadingName Property
        /// </summary>
        public string? HeadingName { get; set; }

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
        /// ForResearch Property
        /// </summary>
        public bool ForResearch { get; set; }

        /// <summary>
        /// HeadingOtherSystemId Property
        /// </summary>
        public string? HeadingOtherSystemId { get; set; }
    }
}
