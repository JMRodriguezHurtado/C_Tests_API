namespace GSUPAXRADARCatalogs.Core.Entities
{
    /// <summary>
    /// CustomerContact Entity Class
    /// </summary>
    public class CustomerContact
    {
        /// <summary>
        /// CustomerContactId Property
        /// </summary>
        public int? CustomerContactId { get; set; }
        /// <summary>
        /// CustomerContactName Property
        /// </summary>
        public string? CustomerContactName { get; set; }
        /// <summary>
        /// Phone Property
        /// </summary>
        public string? Phone { get; set; }
        /// <summary>
        /// Email Property
        /// </summary>
        public string? Email { get; set; }
        /// <summary>
        /// CustomerId Property
        /// </summary>
        public int? CustomerId { get; set; }
        /// <summary>
        /// ClientTypeId Property
        /// </summary>
        public int? ClientTypeId { get; set; }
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
        /// ValidateCreate Method
        /// </summary>
        /// <returns></returns>
        public string ValidateCreate( ) {
            if( string.IsNullOrEmpty( CustomerContactName ) || CustomerContactName?.Length >= 100 ) {
                return "El valor del campo CustomerContactName tiene que ser diferente de null o vacío y con una longitud maxima de 100 caracteres.";
            }
            if( string.IsNullOrEmpty( Phone ) || Phone?.Length >= 100 ) {
                return "El valor del campo Phone tiene que ser diferente de null o vacío y con una longitud maxima de 100 caracteres.";
            }
            if( string.IsNullOrEmpty( Email ) || Email?.Length >= 100 ) {
                return "El valor del campo Email tiene que ser diferente de null o vacío y con una longitud maxima de 100 caracteres.";
            }
            if( CustomerId == null || CustomerId <= 0 ) {
                return "El valor del campo CustomerId tiene que ser diferente de null y mayor a cero.";
            }
            if( ClientTypeId == null || ClientTypeId <= 0 ) {
                return "El valor del campo ClientTypeId tiene que ser diferente de null y mayor a cero.";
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
            if( CustomerContactId == null || CustomerContactId <= 0 ) {
                return "El valor del campo CustomerContactId tiene que ser diferente de null y mayor a cero.";
            }
            if( string.IsNullOrEmpty( CustomerContactName ) || CustomerContactName?.Length >= 100 ) {
                return "El valor del campo CustomerContactName tiene que ser diferente de null o vacío y con una longitud maxima de 100 caracteres.";
            }
            if( string.IsNullOrEmpty( Phone ) || Phone?.Length >= 100 ) {
                return "El valor del campo Phone tiene que ser diferente de null o vacío y con una longitud maxima de 100 caracteres.";
            }
            if( string.IsNullOrEmpty( Email ) || Email?.Length >= 100 ) {
                return "El valor del campo Email tiene que ser diferente de null o vacío y con una longitud maxima de 100 caracteres.";
            }
            if( CustomerId == null || CustomerId <= 0 ) {
                return "El valor del campo CustomerId tiene que ser diferente de null y mayor a cero.";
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
            if( CustomerContactId == null || CustomerContactId <= 0 ) {
                return "El valor del campo CustomerContactId tiene que ser diferente de null y mayor a cero.";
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
