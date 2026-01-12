using GSUPAXRADARCatalogs.Core.Services;

namespace GSUPAXRADARCatalogs.Core.Entities
{
    /// <summary>
    /// Percentage Entity Class
    /// </summary>
    public class Percentage
    {
        /// <summary>
        /// PercentageId Property
        /// </summary>
        public int? PercentageId { get; set; }

        /// <summary>
        /// GrossContribution Property
        /// </summary>
        public decimal? GrossContribution { get; set; }

        /// <summary>
        /// Spent Property
        /// </summary>
        public decimal? Spent { get; set; }

        /// <summary>
        /// Contribution Property
        /// </summary>
        public decimal? Contribution { get; set; }

        /// <summary>
        /// InternalClient Property
        /// </summary>
        public decimal? InternalClient { get; set; }

        /// <summary>
        /// ExternalClientFirstInvoice Property
        /// </summary>
        public decimal? ExternalClientFirstInvoice { get; set; }

        /// <summary>
        /// ExternalClientSubsequentInvoice Property
        /// </summary>
        public decimal? ExternalClientSubsequentInvoice { get; set; }

        /// <summary>
        /// Utility Property
        /// </summary>
        public decimal? Utility { get; set; }

        /// <summary>
        /// AgencyFee Property
        /// </summary>
        public decimal? AgencyFee { get; set; }

        /// <summary>
        /// Shared Property
        /// </summary>
        public bool? Shared { get; set; }

        /// <summary>
        /// Active Property
        /// </summary>
        public bool? Active { get; set; }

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
        public int? BusinessId { get; set; }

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
        public int? ZoneId { get; set; }

        /// <summary>
        /// ZoneName Property
        /// </summary>
        public string? ZoneName { get; set; }

        /// <summary>
        /// BusinessTypeId Property
        /// </summary>
        public int? BusinessTypeId { get; set; }

        /// <summary>
        /// BusinessTypeName Property
        /// </summary>
        public string? BusinessTypeName { get; set; }

        /// <summary>
        /// StudyTypeId Property
        /// </summary>
        public int? StudyTypeId { get; set; }


        /// <summary>
        /// ValidateCreate Method
        /// </summary>
        /// <returns></returns>
        public string ValidateCreate( ) {
            if( BusinessId == null || BusinessId <= 0 ) {
                return "El valor del campo BusinessId tiene que ser diferente de null y mayor a cero.";
            }
            if( ZoneId == null || ZoneId <= 0 ) {
                return "El valor del campo ZoneId tiene que ser diferente de null y mayor a cero.";
            }
            if( BusinessTypeId == null || BusinessTypeId <= 0 ) {
                return "El valor del campo BusinessTypeId tiene que ser diferente de null y mayor a cero.";
            }
            if( StudyTypeId == null || StudyTypeId <= 0 ) {
                return "El valor del campo StudyTypeId tiene que ser diferente de null y mayor a cero.";
            }
            if( Shared == null ) {
                return "El valor del campo Shared tiene que ser diferente de null.";
            }
            if( Active == null ) {
                return "El valor del campo Active tiene que ser diferente de null.";
            }
            if( string.IsNullOrEmpty( RegisterUser ) || RegisterUser?.Length >= 20 ) {
                return "El valor del campo RegisterUser tiene que ser diferente de null o vacío y con una longitud maxima de 20 caracteres.";
            }
            return string.Empty;
        }

        /// <summary>
        /// ValidateUpdate Method
        /// </summary>
        /// <returns></returns>
        public string ValidateUpdate( ) {
            if( PercentageId == null || PercentageId <= 0 ) {
                return "El valor del campo PercentageId tiene que ser diferente de null y mayor a cero.";
            }
            if( BusinessId == null || BusinessId <= 0 ) {
                return "El valor del campo BusinessId tiene que ser diferente de null y mayor a cero.";
            }
            if( ZoneId == null || ZoneId <= 0 ) {
                return "El valor del campo ZoneId tiene que ser diferente de null y mayor a cero.";
            }
            if( BusinessTypeId == null || BusinessTypeId <= 0 ) {
                return "El valor del campo BusinessTypeId tiene que ser diferente de null y mayor a cero.";
            }
            if( StudyTypeId == null || StudyTypeId <= 0 ) {
                return "El valor del campo StudyTypeId tiene que ser diferente de null y mayor a cero.";
            }
            if( Shared == null ) {
                return "El valor del campo Shared tiene que ser diferente de null.";
            }
            if( Active == null ) {
                return "El valor del campo Active tiene que ser diferente de null.";
            }
            if( string.IsNullOrEmpty( UpdateUser ) || UpdateUser?.Length >= 20 ) {
                return "El valor del campo UpdateUser tiene que ser diferente de null o vacío y con una longitud maxima de 20 caracteres.";
            }
            return string.Empty;
        }

        /// <summary>
        /// ValidateDelete Method
        /// </summary>
        /// <returns></returns>
        public string ValidateDelete( ) {
            if( PercentageId == null || PercentageId <= 0 ) {
                return "El valor del campo PercentageId tiene que ser diferente de null y mayor a cero.";
            }
            if( string.IsNullOrEmpty( UpdateUser ) || UpdateUser?.Length >= 20 ) {
                return "El valor del campo UpdateUser tiene que ser diferente de null o vacío y con una longitud maxima de 20 caracteres.";
            }
            return string.Empty;
        }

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
