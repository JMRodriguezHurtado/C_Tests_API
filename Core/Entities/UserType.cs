namespace GSUPAXRADARCatalogs.Core.Entities
{
    /// <summary>
    /// UserType Entity Class
    /// </summary>
    public class UserType
    {
        /// <summary>
        /// UserTypeId Property
        /// </summary>
        public int? UserTypeId { get; set; }

        /// <summary>
        /// UserTypeName Property
        /// </summary>
        public string? UserTypeName { get; set; }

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
        /// User Property
        /// </summary>
        public string? User { get; set; }

        /// <summary>
        /// ValidateCreate Method
        /// </summary>
        /// <returns></returns>
        public string ValidateCreate( ) {
            if( string.IsNullOrEmpty( UserTypeName ) || UserTypeName?.Length >= 50 ) {
                return "El valor del campo UserTypeName tiene que ser diferente de null o vacío y con una longitud maxima de 50 caracteres.";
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
            if( UserTypeId == null || UserTypeId <= 0 ) {
                return "El valor del campo UserTypeId tiene que ser diferente de null y mayor a cero.";
            }
            if( string.IsNullOrEmpty( UserTypeName ) || UserTypeName?.Length >= 50 ) {
                return "El valor del campo UserTypeName tiene que ser diferente de null o vacío y con una longitud maxima de 50 caracteres.";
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
            if( UserTypeId == null || UserTypeId <= 0 ) {
                return "El valor del campo UserTypeId tiene que ser diferente de null y mayor a cero.";
            }
            if( Active == null ) {
                return "El valor del campo Active tiene que ser diferente de null.";
            }
            if( string.IsNullOrEmpty( UpdateUser ) || UpdateUser?.Length >= 20 ) {
                return "El valor del campo UpdateUser tiene que ser diferente de null o vacío y con una longitud maxima de 20 caracteres.";
            }
            return string.Empty;
        }
    }
}
