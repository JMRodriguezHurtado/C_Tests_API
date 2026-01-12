using System;

namespace GSUPAXRADARCatalogs.Core.Entities
{
    /// <summary>
    /// Society Entity Class
    /// </summary>
    public class Society
    {
        /// <summary>
        /// SocietyId Property
        /// </summary>
        public int? SocietyId { get; set; }

        /// <summary>
        /// SocietyName Property
        /// </summary>
        public string? SocietyName { get; set; }

        /// <summary>
        /// Address Property
        /// </summary>
        public string? Address { get; set; }

        /// <summary>
        /// Rfc Property
        /// </summary>
        public string? Rfc { get; set; }

        /// <summary>
        /// Street Property
        /// </summary>
        public string? Street { get; set; }

        /// <summary>
        /// InnerNumber Property
        /// </summary>
        public string? InnerNumber { get; set; }

        /// <summary>
        /// OutsideNumber Property
        /// </summary>
        public string? OutsideNumber { get; set; }

        /// <summary>
        /// Suburb Property
        /// </summary>
        public string? Suburb { get; set; }

        /// <summary>
        /// City Property
        /// </summary>
        public string? City { get; set; }

        /// <summary>
        /// Municipality Property
        /// </summary>
        public string? Municipality { get; set; }

        /// <summary>
        /// StateId Property
        /// </summary>
        public int? StateId { get; set; }

        /// <summary>
        /// CountryId Property
        /// </summary>
        public int? CountryId { get; set; }

        /// <summary>
        /// SapNumber Property
        /// </summary>
        public string? SapNumber { get; set; }

        /// <summary>
        /// SppiNumber Property
        /// </summary>
        public string? SppiNumber { get; set; }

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
        /// CreditorNumber Property
        /// </summary>
        public string? CreditorNumber { get; set; }

        /// <summary>
        /// SocietyDescription Property
        /// </summary>
        public string? SocietyDescription { get; set; }

        /// <summary>
        /// ValidateCreate Method
        /// </summary>
        /// <returns></returns>
        public string ValidateCreate( ) {
            if( string.IsNullOrEmpty( SocietyName ) || SocietyName?.Length >= 100 ) {
                return "El valor del campo SocietyName tiene que ser diferente de null o vacío y con una longitud maxima de 100 caracteres.";
            }
            if( string.IsNullOrEmpty( Rfc ) || Rfc?.Length >= 50 ) {
                return "El valor del campo Rfc tiene que ser diferente de null o vacío y con una longitud maxima de 50 caracteres.";
            }
            if( string.IsNullOrEmpty( Street ) || Street?.Length >= 100 ) {
                return "El valor del campo Street tiene que ser diferente de null o vacío y con una longitud maxima de 100 caracteres.";
            }
            if( string.IsNullOrEmpty( InnerNumber ) || InnerNumber?.Length >= 10 ) {
                return "El valor del campo InnerNumber tiene que ser diferente de null o vacío y con una longitud maxima de 10 caracteres.";
            }
            if( string.IsNullOrEmpty( OutsideNumber ) || OutsideNumber?.Length >= 30 ) {
                return "El valor del campo OutsideNumber tiene que ser diferente de null o vacío y con una longitud maxima de 30 caracteres.";
            }
            if( string.IsNullOrEmpty( Suburb ) || Suburb?.Length >= 50 ) {
                return "El valor del campo Suburb tiene que ser diferente de null o vacío y con una longitud maxima de 50 caracteres.";
            }
            if( string.IsNullOrEmpty( City ) || City?.Length >= 50 ) {
                return "El valor del campo City tiene que ser diferente de null o vacío y con una longitud maxima de 50 caracteres.";
            }
            if( string.IsNullOrEmpty( Municipality ) || Municipality?.Length >= 50 ) {
                return "El valor del campo Municipality tiene que ser diferente de null o vacío y con una longitud maxima de 50 caracteres.";
            }
            if( StateId == null || StateId <= 0 ) {
                return "El valor del campo StateId tiene que ser diferente de null y mayor a cero.";
            }
            if( CountryId == null || CountryId <= 0 ) {
                return "El valor del campo CountryId tiene que ser diferente de null y mayor a cero.";
            }
            if( string.IsNullOrEmpty( SapNumber ) || SapNumber?.Length >= 50 ) {
                return "El valor del campo SapNumber tiene que ser diferente de null o vacío y con una longitud maxima de 50 caracteres.";
            }
            if( string.IsNullOrEmpty( SppiNumber ) || SppiNumber?.Length >= 50 ) {
                return "El valor del campo SppiNumber tiene que ser diferente de null o vacío y con una longitud maxima de 50 caracteres.";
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
            if( SocietyId == null || SocietyId <= 0 ) {
                return "El valor del campo SocietyId tiene que ser diferente de null y mayor a cero.";
            }
            if( string.IsNullOrEmpty( SocietyName ) || SocietyName?.Length >= 100 ) {
                return "El valor del campo SocietyName tiene que ser diferente de null o vacío y con una longitud maxima de 100 caracteres.";
            }
            if( string.IsNullOrEmpty( Rfc ) || Rfc?.Length >= 50 ) {
                return "El valor del campo Rfc tiene que ser diferente de null o vacío y con una longitud maxima de 50 caracteres.";
            }
            if( string.IsNullOrEmpty( Street ) || Street?.Length >= 100 ) {
                return "El valor del campo Street tiene que ser diferente de null o vacío y con una longitud maxima de 100 caracteres.";
            }
            if( string.IsNullOrEmpty( InnerNumber ) || InnerNumber?.Length >= 10 ) {
                return "El valor del campo InnerNumber tiene que ser diferente de null o vacío y con una longitud maxima de 10 caracteres.";
            }
            if( string.IsNullOrEmpty( OutsideNumber ) || OutsideNumber?.Length >= 30 ) {
                return "El valor del campo OutsideNumber tiene que ser diferente de null o vacío y con una longitud maxima de 30 caracteres.";
            }
            if( string.IsNullOrEmpty( Suburb ) || Suburb?.Length >= 50 ) {
                return "El valor del campo Suburb tiene que ser diferente de null o vacío y con una longitud maxima de 50 caracteres.";
            }
            if( string.IsNullOrEmpty( City ) || City?.Length >= 50 ) {
                return "El valor del campo City tiene que ser diferente de null o vacío y con una longitud maxima de 50 caracteres.";
            }
            if( string.IsNullOrEmpty( Municipality ) || Municipality?.Length >= 50 ) {
                return "El valor del campo Municipality tiene que ser diferente de null o vacío y con una longitud maxima de 50 caracteres.";
            }
            if( StateId == null || StateId <= 0 ) {
                return "El valor del campo StateId tiene que ser diferente de null y mayor a cero.";
            }
            if( CountryId == null || CountryId <= 0 ) {
                return "El valor del campo CountryId tiene que ser diferente de null y mayor a cero.";
            }
            if( string.IsNullOrEmpty( SapNumber ) || SapNumber?.Length >= 50 ) {
                return "El valor del campo SapNumber tiene que ser diferente de null o vacío y con una longitud maxima de 50 caracteres.";
            }
            if( string.IsNullOrEmpty( SppiNumber ) || SppiNumber?.Length >= 50 ) {
                return "El valor del campo SppiNumber tiene que ser diferente de null o vacío y con una longitud maxima de 50 caracteres.";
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
            if( SocietyId == null || SocietyId <= 0 ) {
                return "El valor del campo SocietyId tiene que ser diferente de null y mayor a cero.";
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
