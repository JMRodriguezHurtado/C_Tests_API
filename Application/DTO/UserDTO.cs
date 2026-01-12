namespace GSUPAXRADARCatalogs.Application.DTO
{
    /// <summary>
    /// UserDto Data Transfer Object Class
    /// </summary>
    public class UserDto
    {
        /// <summary>
        /// UserId Property
        /// </summary>
        public string? UserId { get; set; }

        /// <summary>
        /// UserName Property
        /// </summary>
        public string? UserName { get; set; }

        /// <summary>
        /// UserPassword Property
        /// </summary>
        public string? UserPassword { get; set; }

        /// <summary>
        /// Email Property
        /// </summary>
        public string? Email { get; set; }

        /// <summary>
        /// RegisterDate Property
        /// </summary>
        public DateTime? RegisterDate { get; set; }

        /// <summary>
        /// LowDate Property
        /// </summary>
        public DateTime? LowDate { get; set; }

        /// <summary>
        /// Phone Property
        /// </summary>
        public string? Phone { get; set; }

        /// <summary>
        /// Active Property
        /// </summary>
        public bool? Active { get; set; }

        /// <summary>
        /// RegisterUser Property
        /// </summary>
        public string? RegisterUser { get; set; }

        /// <summary>
        /// UpdateUser Property
        /// </summary>
        public string? UpdateUser { get; set; }

        /// <summary>
        /// UserTypeId Property
        /// </summary>
        public int? UserTypeId { get; set; }
    }
}
