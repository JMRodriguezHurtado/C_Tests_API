namespace GSUPAXRADARCatalogs.Core.Entities
{
    /// <summary>
    /// StudyTypeRequest Class
    /// </summary>
    public class StudyTypeRequest
    {
        /// <summary>
        /// BusinessId Property
        /// </summary>
        public int BusinessId { get; set; }

        /// <summary>
        /// ZoneId Property
        /// </summary>
        public int ZoneId { get; set; }

        /// <summary>
        /// BusinessTypeId Property
        /// </summary>
        public int BusinessTypeId { get; set; }

        /// <summary>
        /// ValidateCreate Method
        /// </summary>
        /// <returns></returns>
        public string ValidateQuery()
        {
            if (BusinessId <= 0)
            {
                return "El valor del campo BusinessId tiene que ser diferente de null y mayor a cero.";
            }
            if (ZoneId <= 0)
            {
                return "El valor del campo ZoneId tiene que ser diferente de null y mayor a cero.";
            }
            if (BusinessTypeId <= 0)
            {
                return "El valor del campo BusinessTypeId tiene que ser diferente de null y mayor a cero.";
            }
            return string.Empty;
        }
    }
}
