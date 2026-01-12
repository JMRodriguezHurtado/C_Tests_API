using GSUPAXRADARCatalogs.Core.Services;

namespace GSUPAXRADARCatalogs.Core.Entities
{
    /// <summary>
    /// Heading Entity Class
    /// </summary>
    public class Heading
    {
        /// <summary>
        /// HeadingId Property
        /// </summary>
        public int? HeadingId { get; set; }
        /// <summary>
        /// HeadingName Property
        /// </summary>
        public string? HeadingName { get; set; }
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
        /// ForResearch Property
        /// </summary>
        public bool? ForResearch { get; set; }
        /// <summary>
        /// HeadingOtherSystemId Property
        /// </summary>
        public string? HeadingOtherSystemId { get; set; }

        /// <summary>
        /// ValidateCreate Method
        /// </summary>
        /// <returns></returns>
        public string ValidateCreate( ) {
            if( string.IsNullOrEmpty( HeadingName ) || HeadingName?.Length >= 50 ) {
                return "El valor del campo BusinessName tiene que ser diferente de null o vacío y con una longitud maxima de 50 caracteres.";
            }
            if( Active == null ) {
                return "El valor del campo Active tiene que ser diferente de null.";
            }
            if( string.IsNullOrEmpty( RegisterUser ) || RegisterUser?.Length >= 20 ) {
                return "El valor del campo RegisterUser tiene que ser diferente de null o vacío y con una longitud maxima de 20 caracteres.";
            }
            if( ForResearch == null ) {
                return "El valor del campo ForResearch tiene que ser diferente de null.";
            }
            if( string.IsNullOrEmpty( HeadingOtherSystemId ) && HeadingOtherSystemId?.Length >= 50 ) {
                return "El valor del campo HeadingOtherSystemId tiene que ser diferente de null o vacío y con una longitud maxima de 50 caracteres.";
            }
            return string.Empty;
        }

        /// <summary>
        /// ValidateUpdate Method
        /// </summary>
        /// <returns></returns>
        public string ValidateUpdate( ) {
            if( HeadingId == null || HeadingId <= 0 ) {
                return "El valor del campo HeadingId tiene que ser diferente de null y mayor a cero.";
            }
            if( string.IsNullOrEmpty( HeadingName ) || HeadingName?.Length >= 50 ) {
                return "El valor del campo BusinessName tiene que ser diferente de null o vacío y con una longitud maxima de 50 caracteres.";
            }
            if( string.IsNullOrEmpty( UpdateUser ) || UpdateUser?.Length >= 20 ) {
                return "El valor del campo UpdateUser tiene que ser diferente de null o vacío y con una longitud maxima de 20 caracteres.";
            }
            if( ForResearch == null ) {
                return "El valor del campo ForResearch tiene que ser diferente de null.";
            }
            if( string.IsNullOrEmpty( HeadingOtherSystemId ) && HeadingOtherSystemId?.Length >= 50 ) {
                return "El valor del campo HeadingOtherSystemId tiene que ser diferente de null o vacío y con una longitud maxima de 50 caracteres.";
            }
            return string.Empty;
        }

        /// <summary>
        /// ValidateDelete Method
        /// </summary>
        /// <returns></returns>
        public string ValidateDelete( ) {
            if( HeadingId == null || HeadingId <= 0 ) {
                return "El valor del campo HeadingId tiene que ser diferente de null y mayor a cero.";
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
