using System.Security.Policy;

namespace GSUPAXRADARCatalogs.Core.Entities
{
    /// <summary>
    /// BillingType Entity Class
    /// </summary>
    public class BillingType
    {
        /// <summary>
        /// bilingTypeId Property
        /// </summary>
        public int? billingTypeId { get; set; }
        /// <summary>
        /// BusinessTypeName Property
        /// </summary>
        public string? billingType { get; set; }
        /// <summary>
        /// RegisterUser Property
        /// </summary>
        public string? registerUser { get; set; }
        /// <summary>
        /// UpdateUser Property
        /// </summary>
        public string? updateUser { get; set; }
        /// <summary>
        /// Active Property
        /// </summary>
        public bool? active { get; set; }

        /// <summary>
        /// ValidateCreate Method
        /// </summary>
        /// <returns></returns>
        public string ValidateCreate( ) {
            if( string.IsNullOrEmpty(billingType) || billingType?.Length >= 60 ) {
                return "El valor del campo bilingType tiene que ser diferente de null o vacío y con una longitud maxima de 60 caracteres.";
            }
            if( active == null ) {
                return "El valor del campo Active tiene que ser diferente de null.";
            }
            if( string.IsNullOrEmpty(registerUser) || registerUser?.Length >= 20 ) {
                return "El valor del campo RegisterUser tiene que ser diferente de null o vacío y con una longitud maxima de 20 caracteres.";
            }
            return string.Empty;
        }

        /// <summary>
        /// ValidateUpdate Method
        /// </summary>
        /// <returns></returns>
        public string ValidateUpdate( ) {
            if(billingTypeId == null || billingTypeId <= 0 ) {
                return "El valor del campo bilingTypeId tiene que ser diferente de null y mayor a cero.";
            }
            if( string.IsNullOrEmpty(billingType) || billingType?.Length >= 60 ) {
                return "El valor del campo bilingType tiene que ser diferente de null o vacío y con una longitud maxima de 60 caracteres.";
            }
            if( string.IsNullOrEmpty(updateUser) || updateUser?.Length >= 20 ) {
                return "El valor del campo updateUser tiene que ser diferente de null o vacío y con una longitud maxima de 20 caracteres.";
            }
            return string.Empty;
        }

        /// <summary>
        /// ValidateDelete Method
        /// </summary>
        /// <returns></returns>
        public string ValidateDelete( ) {
            if(billingTypeId == null || billingTypeId <= 0 ) {
                return "El valor del campo BusinessTypeId tiene que ser diferente de null y mayor a cero.";
            }
            if( active == null ) {
                return "El valor del campo Active tiene que ser diferente de null.";
            }
            if( string.IsNullOrEmpty(updateUser) || updateUser?.Length >= 20 ) {
                return "El valor del campo updateUser tiene que ser diferente de null o vacío y con una longitud maxima de 20 caracteres.";
            }
            return string.Empty;
        }
    }
}
