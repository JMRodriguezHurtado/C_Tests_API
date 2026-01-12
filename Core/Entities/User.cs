using GSUPAXRADARCatalogs.Core.Services;

namespace GSUPAXRADARCatalogs.Core.Entities
{
    /// <summary>
    /// User Entity Class
    /// </summary>
    public class User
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
        public byte[ ]? UserPassword { get; set; }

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

        /// <summary>
        /// RoleId Property
        /// </summary>
        public int? RoleId { get; set; }

        /// <summary>
        /// BusinessAreaId Property
        /// </summary>
        public int? BusinessAreaId { get; set; }

        /// <summary>
        /// ValidateCreate Method
        /// </summary>
        /// <returns></returns>
        public string ValidateCreate( ) {
            if( string.IsNullOrEmpty( UserId ) || UserId?.Length >= 20 ) {
                return "El valor del campo UserId tiene que ser diferente de null o vacío y con una longitud maxima de 20 caracteres.";
            }
            if( string.IsNullOrEmpty( UserName ) || UserName?.Length >= 100 ) {
                return "El valor del campo UserName tiene que ser diferente de null o vacío y con una longitud maxima de 100 caracteres.";
            }
            if( string.IsNullOrEmpty( Email ) || Email?.Length >= 1000 ) {
                return "El valor del campo Email tiene que ser diferente de null o vacío y con una longitud maxima de 1000 caracteres.";
            }
            if( string.IsNullOrEmpty( Phone ) || Phone?.Length >= 50 ) {
                return "El valor del campo Email tiene que ser diferente de null o vacío y con una longitud maxima de 50 caracteres.";
            }
            if( string.IsNullOrEmpty( RegisterUser ) || RegisterUser?.Length >= 20 ) {
                return "El valor del campo RegisterUser tiene que ser diferente de null o vacío y con una longitud maxima de 20 caracteres.";
            }
            if( UserTypeId == null || UserTypeId <= 0 ) {
                return "El valor del campo UserTypeId tiene que ser diferente de null y mayor a cero.";
            }
            if( RoleId == null || RoleId <= 0 ) {
                return "El valor del campo RoleId tiene que ser diferente de null y mayor a cero.";
            }
            if( BusinessAreaId == null || BusinessAreaId <= 0 ) {
                return "El valor del campo BusinessAreaId tiene que ser diferente de null y mayor a cero.";
            }
            return string.Empty;
        }

        /// <summary>
        /// ValidateUpdate Method
        /// </summary>
        /// <returns></returns>
        public string ValidateUpdate( ) {
            if( string.IsNullOrEmpty( UserId ) || UserId?.Length >= 20 ) {
                return "El valor del campo UserId tiene que ser diferente de null o vacío y con una longitud maxima de 20 caracteres.";
            }
            if( string.IsNullOrEmpty( UserName ) || UserName?.Length >= 100 ) {
                return "El valor del campo UserName tiene que ser diferente de null o vacío y con una longitud maxima de 100 caracteres.";
            }
            if( string.IsNullOrEmpty( Email ) || Email?.Length >= 1000 ) {
                return "El valor del campo Email tiene que ser diferente de null o vacío y con una longitud maxima de 1000 caracteres.";
            }
            if( string.IsNullOrEmpty( Phone ) || Phone?.Length >= 50 ) {
                return "El valor del campo Email tiene que ser diferente de null o vacío y con una longitud maxima de 50 caracteres.";
            }
            if( string.IsNullOrEmpty( UpdateUser ) || UpdateUser?.Length >= 20 ) {
                return "El valor del campo UpdateUser tiene que ser diferente de null o vacío y con una longitud maxima de 20 caracteres.";
            }
            if( UserTypeId == null || UserTypeId <= 0 ) {
                return "El valor del campo UserTypeId tiene que ser diferente de null y mayor a cero.";
            }
            if( RoleId == null || RoleId <= 0 ) {
                return "El valor del campo RoleId tiene que ser diferente de null y mayor a cero.";
            }
            if( BusinessAreaId == null || BusinessAreaId <= 0 ) {
                return "El valor del campo BusinessAreaId tiene que ser diferente de null y mayor a cero.";
            }
            return string.Empty;
        }

        /// <summary>
        /// ValidateDelete Method
        /// </summary>
        /// <returns></returns>
        public string ValidateDelete( ) {
            if( string.IsNullOrEmpty( UserId ) || UserId?.Length >= 20 ) {
                return "El valor del campo UserId tiene que ser diferente de null o vacío y con una longitud maxima de 20 caracteres.";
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
