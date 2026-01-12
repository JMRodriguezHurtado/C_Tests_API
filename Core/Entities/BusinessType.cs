using System.Security.Policy;

namespace GSUPAXRADARCatalogs.Core.Entities
{
    /// <summary>
    /// BusinessType Entity Class
    /// </summary>
    public class BusinessType
    {
        /// <summary>
        /// BusinessTypeId Property
        /// </summary>
        public int? BusinessTypeId { get; set; }
        /// <summary>
        /// BusinessTypeName Property
        /// </summary>
        public string? BusinessTypeName { get; set; }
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
            if( string.IsNullOrEmpty( BusinessTypeName ) || BusinessTypeName?.Length >= 60 ) {
                return "El valor del campo BusinessTypeName tiene que ser diferente de null o vacío y con una longitud maxima de 60 caracteres.";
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
            if( BusinessTypeId == null || BusinessTypeId <= 0 ) {
                return "El valor del campo BusinessTypeId tiene que ser diferente de null y mayor a cero.";
            }
            if( string.IsNullOrEmpty( BusinessTypeName ) || BusinessTypeName?.Length >= 60 ) {
                return "El valor del campo BusinessTypeName tiene que ser diferente de null o vacío y con una longitud maxima de 60 caracteres.";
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
            if( BusinessTypeId == null || BusinessTypeId <= 0 ) {
                return "El valor del campo BusinessTypeId tiene que ser diferente de null y mayor a cero.";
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
