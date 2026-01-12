using GSUPAXRADARCatalogs.Core.Services;

namespace GSUPAXRADARCatalogs.Core.Entities
{
    /// <summary>
    /// SavingsType Entity Class
    /// </summary>
    public class SavingsType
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

        /// <summary>
        /// Método para la encriptación de campos sensibles
        /// </summary>
        /// <param name="securityKeys"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Encrypt(SecurityKeys securityKeys, string value)
        {
            EncryptECC encryptECC = new();
            var encryptValue = encryptECC.Encrypt(securityKeys?.ECCKey ?? string.Empty, securityKeys?.ECCIv ?? string.Empty, value ?? string.Empty);
            return encryptValue;
        }
    }
}
