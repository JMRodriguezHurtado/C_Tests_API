namespace GSUPAXRADARCatalogs.Core.Entities
{
    /// <summary>
    /// BusinessGroup Entity Class
    /// </summary>
    public class BusinessGroup
    {
        /// <summary>
        /// BusinessGroupId Property
        /// </summary>
        public int? BusinessGroupId { get; set; }
        /// <summary>
        /// BusinessGroupNumber Property
        /// </summary>
        public int? BusinessGroupNumber { get; set; }
        /// <summary>
        /// BusinessGroupDescription Property
        /// </summary>
        public string? BusinessGroupDescription { get; set; }
        /// <summary>
        /// Active Property
        /// </summary>
        public bool? Active { get; set; }

        /// <summary>
        /// ValidateCreate Method
        /// </summary>
        /// <returns></returns>
        public string ValidateCreate( ) {
            if(BusinessGroupNumber == null || BusinessGroupNumber <= 0 ) {
                return "El valor del campo BusinessGroupNumber tiene que ser diferente de null y mayor a cero.";
            }
            if( string.IsNullOrEmpty( BusinessGroupDescription ) || BusinessGroupDescription?.Length >= 200 ) {
                return "El valor del campo BusinessTypeName tiene que ser diferente de null o vacío y con una longitud maxima de 200 caracteres.";
            }
            if( Active == null ) {
                return "El valor del campo Active tiene que ser diferente de null.";
            }
            return string.Empty;
        }

        /// <summary>
        /// ValidateUpdate Method
        /// </summary>
        /// <returns></returns>
        public string ValidateUpdate( ) {
            if( BusinessGroupId == null || BusinessGroupId <= 0 ) {
                return "El valor del campo BusinessGroupId tiene que ser diferente de null y mayor a cero.";
            }
            if(BusinessGroupNumber == null || BusinessGroupNumber <= 0 ) {
                return "El valor del campo BusinessGroupNumber tiene que ser diferente de null y mayor a cero.";
            }
            if( string.IsNullOrEmpty( BusinessGroupDescription ) || BusinessGroupDescription?.Length >= 200 ) {
                return "El valor del campo BusinessTypeName tiene que ser diferente de null o vacío y con una longitud maxima de 200 caracteres.";
            }
            return string.Empty;
        }

        /// <summary>
        /// ValidateDelete Method
        /// </summary>
        /// <returns></returns>
        public string ValidateDelete( ) {
            if( BusinessGroupId == null || BusinessGroupId <= 0 ) {
                return "El valor del campo BusinessGroupId tiene que ser diferente de null y mayor a cero.";
            }
            if( Active == null ) {
                return "El valor del campo Active tiene que ser diferente de null.";
            }
            return string.Empty;
        }
    }
}
