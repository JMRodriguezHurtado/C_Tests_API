namespace GSUPAXRADARCatalogs.Application.DTO
{
    /// <summary>
    /// CostCenterDto Data Transfer Object Class
    /// </summary>
    public class CostCenterDto
    {
        /// <summary>
        /// CostCenterId Property
        /// </summary>
        public int CostCenterId { get; set; }

        /// <summary>
        /// ParentCostCenterId Property
        /// </summary>
        public int ParentCostCenterId { get; set; }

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
        public DateTime OpeningDate { get; set; }

        /// <summary>
        /// ClosingDate Property
        /// </summary>
        public DateTime ClosingDate { get; set; }

        /// <summary>
        /// BusinessGroupId Property
        /// </summary>
        public int BusinessGroupId { get; set; }

        /// <summary>
        /// BusinessGroupName Property
        /// </summary>
        public string? BusinessGroupName { get; set; }
    }
}
