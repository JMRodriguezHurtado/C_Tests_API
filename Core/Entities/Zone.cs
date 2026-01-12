namespace GSUPAXRADARCatalogs.Core.Entities
{
    /// <summary>
    /// Zone Entity Class
    /// </summary>
    public class Zone
    {
        /// <summary>
        /// ZoneId Property
        /// </summary>
        public int? ZoneId { get; set; }

        /// <summary>
        /// ZoneName Property
        /// </summary>
        public string? ZoneName { get; set; }

        /// <summary>
        /// RegisterUser Property
        /// </summary>
        public string? RegisterUser { get; set; }

        /// <summary>
        /// UpdateUser Property
        /// </summary>
        public string? UpdateUser { get; set; }

        /// <summary>
        /// Active UpdateUser
        /// </summary>
        public bool? Active { get; set; }

        /// <summary>
        /// ValidateCreate Method
        /// </summary>
        /// <returns></returns>
        public string ValidateCreate( ) {
            if( string.IsNullOrEmpty( ZoneName ) || ZoneName?.Length >= 60 ) {
                return "El valor del campo ZoneName tiene que ser diferente de null o vacío y con una longitud maxima de 60 caracteres.";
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
            if( ZoneId == null || ZoneId <= 0 ) {
                return "El valor del campo ZoneId tiene que ser diferente de null y mayor a cero.";
            }
            if( string.IsNullOrEmpty( ZoneName ) || ZoneName?.Length >= 60 ) {
                return "El valor del campo ZoneName tiene que ser diferente de null o vacío y con una longitud maxima de 60 caracteres.";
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
            if( ZoneId == null || ZoneId <= 0 ) {
                return "El valor del campo ZoneId tiene que ser diferente de null y mayor a cero.";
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
