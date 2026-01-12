namespace GSUPAXRADARCatalogs.Core.Entities
{
    /// <summary>
    /// CostCenter Entity Class
    /// </summary>
    public class CostCenter
    {
        /// <summary>
        /// CostCenterId Property
        /// </summary>
        public int? CostCenterId { get; set; }
        /// <summary>
        /// ParentCostCenterId Property
        /// </summary>
        public int? ParentCostCenterId { get; set; }
        /// <summary>
        /// CostCenterDescription Property
        /// </summary>
        public string? CostCenterDescription { get; set; }
        /// <summary>
        /// CostCenterNumber Property
        /// </summary>
        public string? CostCenterNumber { get; set; }
        /// <summary>
        /// ParentCostCenterName Property
        /// </summary>
        public string? ParentCostCenterName { get; set; }
        /// <summary>
        /// OpeningDate Property
        /// </summary>
        public DateTime? OpeningDate { get; set; }
        /// <summary>
        /// ClosingDate Property
        /// </summary>
        public DateTime? ClosingDate { get; set; }
        /// <summary>
        /// BusinessGroupId Property
        /// </summary>
        public int? BusinessGroupId { get; set; }
        /// <summary>
        /// BusinessGroupName Property
        /// </summary>
        public string? BusinessGroupName { get; set; }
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
            if( ParentCostCenterId == null || ParentCostCenterId <= 0 ) {
                return "El valor del campo ParentCostCenterId tiene que ser diferente de null y mayor a cero.";
            }
            if( BusinessGroupId == null || BusinessGroupId <= 0 ) {
                return "El valor del campo BusinessGroupId tiene que ser diferente de null y mayor a cero.";
            }
            if( string.IsNullOrEmpty( CostCenterDescription ) || CostCenterDescription?.Length >= 100 ) {
                return "El valor del campo CostCenterDescription tiene que ser diferente de null o vacío y con una longitud maxima de 100 caracteres.";
            }
            if( string.IsNullOrEmpty( CostCenterNumber ) || CostCenterNumber?.Length >= 100 ) {
                return "El valor del campo CostCenterNumber tiene que ser diferente de null o vacío y con una longitud maxima de 100 caracteres.";
            }
            if( OpeningDate == null ) {
                return "El valor del campo OpeningDate tiene que ser diferente de null.";
            }
            if( ClosingDate == null ) {
                return "El valor del campo ClosingDate tiene que ser diferente de null.";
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
            if( CostCenterId == null || CostCenterId <= 0 ) {
                return "El valor del campo CostCenterId tiene que ser diferente de null y mayor a cero.";
            }
            if( ParentCostCenterId == null || ParentCostCenterId <= 0 ) {
                return "El valor del campo ParentCostCenterId tiene que ser diferente de null y mayor a cero.";
            }
            if( BusinessGroupId == null || BusinessGroupId <= 0 ) {
                return "El valor del campo BusinessGroupId tiene que ser diferente de null y mayor a cero.";
            }
            if( string.IsNullOrEmpty( CostCenterDescription ) || CostCenterDescription?.Length >= 100 ) {
                return "El valor del campo CostCenterDescription tiene que ser diferente de null o vacío y con una longitud maxima de 100 caracteres.";
            }
            if( string.IsNullOrEmpty( CostCenterNumber ) || CostCenterNumber?.Length >= 100 ) {
                return "El valor del campo CostCenterNumber tiene que ser diferente de null o vacío y con una longitud maxima de 100 caracteres.";
            }
            if( OpeningDate == null ) {
                return "El valor del campo OpeningDate tiene que ser diferente de null.";
            }
            if( ClosingDate == null ) {
                return "El valor del campo ClosingDate tiene que ser diferente de null.";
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
            if( CostCenterId == null || CostCenterId <= 0 ) {
                return "El valor del campo CostCenterId tiene que ser diferente de null y mayor a cero.";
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
