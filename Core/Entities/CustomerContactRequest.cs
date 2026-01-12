using System;
using System.Diagnostics;

namespace GSUPAXRADARCatalogs.Core.Entities
{
    /// <summary>
    /// CustomerContactRequest Class
    /// </summary>
    public class CustomerContactRequest
    {
        /// <summary>
        /// CustomerId Property
        /// </summary>
        public int CustomerId { get; set; }

        /// <summary>
        /// CustomerTypeId Property
        /// </summary>
        public int CustomerTypeId { get; set; }

        /// <summary>
        /// ContactId Property
        /// </summary>
        public int ContactId { get; set; }

        /// <summary>
        /// ValidateCreate Method
        /// </summary>
        /// <returns></returns>
        public string ValidateQuery()
        {
            if (CustomerId <= 0)
            {
                return "El valor del campo CustomerId tiene que ser diferente de null y mayor a cero.";
            }
            if (CustomerTypeId <= 0)
            {
                return "El valor del campo CustomerTypeId tiene que ser diferente de null y mayor a cero.";
            }
            if (ContactId < 0)
            {
                return "El valor del campo ContactId tiene que ser diferente de null";
            }
            return string.Empty;
        }
    }
}
