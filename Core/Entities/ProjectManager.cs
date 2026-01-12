namespace GSUPAXRADARCatalogs.Core.Entities
{
    /// <summary>
    /// ProjectManager Entity Class
    /// </summary>
    public class ProjectManager
    {
        /// <summary>
        /// ProjectManagerId Property
        /// </summary>
        public int? ProjectManagerId { get; set; }

        /// <summary>
        /// ProjectManagerName Property
        /// </summary>
        public string? ProjectManagerName { get; set; }

        /// <summary>
        /// EmployeeKey Property
        /// </summary>
        public string? EmployeeKey { get; set; }

        /// <summary>
        /// BusinessId Property
        /// </summary>
        public int? BusinessId { get; set; }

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
            if( string.IsNullOrEmpty( ProjectManagerName ) || ProjectManagerName?.Length >= 200 ) {
                return "El valor del campo ProjectManagerName tiene que ser diferente de null o vacío y con una longitud maxima de 200 caracteres.";
            }
            if( string.IsNullOrEmpty( EmployeeKey ) || EmployeeKey?.Length >= 20 ) {
                return "El valor del campo EmployeeKey tiene que ser diferente de null o vacío y con una longitud maxima de 20 caracteres.";
            }
            if( BusinessId == null || BusinessId <= 0 ) {
                return "El valor del campo BusinessId tiene que ser diferente de null y mayor a cero.";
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
            if( ProjectManagerId == null || ProjectManagerId <= 0 ) {
                return "El valor del campo ProjectManagerId tiene que ser diferente de null y mayor a cero.";
            }
            if( string.IsNullOrEmpty( ProjectManagerName ) || ProjectManagerName?.Length >= 200 ) {
                return "El valor del campo ProjectManagerName tiene que ser diferente de null o vacío y con una longitud maxima de 200 caracteres.";
            }
            if( string.IsNullOrEmpty( EmployeeKey ) || EmployeeKey?.Length >= 20 ) {
                return "El valor del campo EmployeeKey tiene que ser diferente de null o vacío y con una longitud maxima de 20 caracteres.";
            }
            if( BusinessId == null || BusinessId <= 0 ) {
                return "El valor del campo BusinessId tiene que ser diferente de null y mayor a cero.";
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
            if( ProjectManagerId == null || ProjectManagerId <= 0 ) {
                return "El valor del campo ProjectManagerId tiene que ser diferente de null y mayor a cero.";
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
