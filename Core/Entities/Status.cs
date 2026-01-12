namespace GSUPAXRADARCatalogs.Core.Entities
{
    /// <summary>
    /// Status Entity Class
    /// </summary>
    public class Status
    {
        /// <summary>
        /// StatusId Property
        /// </summary>
        public int? StatusId { get; set; }

        /// <summary>
        /// ProcessId Property
        /// </summary>
        public int? ProcessId { get; set; }

        /// <summary>
        /// StatusName Property
        /// </summary>
        public string? StatusName { get; set; }

        /// <summary>
        /// ProcessName Property
        /// </summary>
        public string? ProcessName { get; set; }

        /// <summary>
        /// RegisterUser Property
        /// </summary>
        public string? RegisterUser { get; set; }

        /// <summary>
        /// UpdateUser Property
        /// </summary>
        public string? UpdateUser { get; set; }

        /// <summary>
        /// Active Property
        /// </summary>
        public bool? Active { get; set; }

        /// <summary>
        /// ValidateCreate Method
        /// </summary>
        /// <returns></returns>
        public string ValidateCreate( ) {
            if( ProcessId == null || ProcessId <= 0 ) {
                return "El valor del campo ProcessId tiene que ser diferente de null y mayor a cero.";
            }
            if( string.IsNullOrEmpty( StatusName ) || StatusName?.Length >= 200 ) {
                return "El valor del campo StatusName tiene que ser diferente de null o vacío y con una longitud maxima de 200 caracteres.";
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
            if( StatusId == null || StatusId <= 0 ) {
                return "El valor del campo StatusId tiene que ser diferente de null y mayor a cero.";
            }
            if( ProcessId == null || ProcessId <= 0 ) {
                return "El valor del campo ProcessId tiene que ser diferente de null y mayor a cero.";
            }
            if( string.IsNullOrEmpty( StatusName ) || StatusName?.Length >= 200 ) {
                return "El valor del campo StatusName tiene que ser diferente de null o vacío y con una longitud maxima de 200 caracteres.";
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
            if( StatusId == null || StatusId <= 0 ) {
                return "El valor del campo StatusId tiene que ser diferente de null y mayor a cero.";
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
