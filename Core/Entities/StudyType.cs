using System.Diagnostics;

namespace GSUPAXRADARCatalogs.Core.Entities
{
    /// <summary>
    /// StudyType Entity Class
    /// </summary>
    public class StudyType
    {
        /// <summary>
        /// StudyTypeId Property
        /// </summary>
        public int? StudyTypeId { get; set; }

        /// <summary>
        /// StudyTypeName Property
        /// </summary>
        public string? StudyTypeName { get; set; }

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
            if( string.IsNullOrEmpty( StudyTypeName ) || StudyTypeName?.Length >= 50 ) {
                return "El valor del campo StudyTypeName tiene que ser diferente de null o vacío y con una longitud maxima de 50 caracteres.";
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
            if( StudyTypeId == null || StudyTypeId <= 0 ) {
                return "El valor del campo StudyTypeId tiene que ser diferente de null y mayor a cero.";
            }
            if( string.IsNullOrEmpty( StudyTypeName ) || StudyTypeName?.Length >= 50 ) {
                return "El valor del campo StudyTypeName tiene que ser diferente de null o vacío y con una longitud maxima de 50 caracteres.";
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
            if( StudyTypeId == null || StudyTypeId <= 0 ) {
                return "El valor del campo StudyTypeId tiene que ser diferente de null y mayor a cero.";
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
