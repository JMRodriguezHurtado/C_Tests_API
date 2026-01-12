using System.Security.Policy;

namespace GSUPAXRADARCatalogs.Core.Entities
{
    /// <summary>
    /// ClientType Entity Class
    /// </summary>
    public class ClientType
    {
        /// <summary>
        /// ClientTypeId Property
        /// </summary>
        public int? ClientTypeId { get; set; }
        /// <summary>
        /// ClientTypeName Property
        /// </summary>
        public string? ClientTypeName { get; set; }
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
            if( string.IsNullOrEmpty( ClientTypeName ) || ClientTypeName?.Length >= 100 ) {
                return "El valor del campo ClientTypeName tiene que ser diferente de null o vacío y con una longitud maxima de 100 caracteres.";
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
            if( ClientTypeId == null || ClientTypeId <= 0 ) {
                return "El valor del campo ClientTypeId tiene que ser diferente de null y mayor a cero.";
            }
            if( string.IsNullOrEmpty( ClientTypeName ) || ClientTypeName?.Length >= 100 ) {
                return "El valor del campo ClientTypeName tiene que ser diferente de null o vacío y con una longitud maxima de 100 caracteres.";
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
            if( ClientTypeId == null || ClientTypeId <= 0 ) {
                return "El valor del campo ClientTypeId tiene que ser diferente de null y mayor a cero.";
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
