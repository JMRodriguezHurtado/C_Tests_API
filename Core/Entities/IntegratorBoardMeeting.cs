using System.ComponentModel.DataAnnotations;

namespace GSUPAXRADARCatalogs.Core.Entities
{
    /// <summary>
    /// IntegratorBoardMeeting Entity Class
    /// </summary>
    public class IntegratorBoardMeeting
    {
        /// <summary>
        /// businessId Property
        /// </summary>
        public int? businessId { get; set; }
        /// <summary>
        /// businessName Property
        /// </summary>
        public string? businessName { get; set; }
        /// <summary>
        /// integratorBoardMeetingId Property
        /// </summary>
        public int? integratorBoardMeetingId { get; set; }
        /// <summary>
        /// integratorBoardMeetingName Property
        /// </summary>
        public string? integratorBoardMeetingName { get; set; }
        /// <summary>
        /// integratorBoardMeetingDescription Property
        /// </summary>
        public string? integratorBoardMeetingDescription { get; set; }
        /// <summary>
        /// active Property
        /// </summary>
        public bool? active { get; set; }
        /// <summary>
        /// registerDate Property
        /// </summary>
        public DateTime? registerDate { get; set; }
        /// <summary>
        /// updateDate Property
        /// </summary>
        public DateTime? updateDate { get; set; }
        /// <summary>
        /// User Property
        /// </summary>
        public string? user { get; set; }
        /// <summary>
        /// updatedDate Property
        /// </summary>
        public string? updatedDate { get; set; }

        /// <summary>
        /// ValidateCreate Method
        /// </summary>
        /// <returns></returns>
        public string ValidateCreate( ) {
            if( string.IsNullOrEmpty(integratorBoardMeetingName) || integratorBoardMeetingName?.Length >= 100 ) {
                return "El valor del campo boardMeetingName tiene que ser diferente de null o vacío y con una longitud maxima de 100 caracteres.";
            }
            if( active == null ) {
                return "El valor del campo active tiene que ser diferente de null.";
            }
            if( string.IsNullOrEmpty( user ) ) {
                return "El valor del campo User tiene que ser diferente de null o vacío y con una longitud maxima de 20 caracteres.";
            }
            return string.Empty;
        }

        /// <summary>
        /// ValidateUpdate Method
        /// </summary>
        /// <returns></returns>
        public string ValidateUpdate( ) {
            if(integratorBoardMeetingId == null || integratorBoardMeetingId <= 0 ) {
                return "El valor del campo integratorBoardMeetingId tiene que ser diferente de null y mayor a cero.";
            }
            if( string.IsNullOrEmpty(integratorBoardMeetingName) || integratorBoardMeetingName?.Length >= 100) {
                return "El valor del campo integratorBoardMeetingName tiene que ser diferente de null o vacío y con una longitud maxima de 100 caracteres.";
            }
            if( string.IsNullOrEmpty( user ) ) {
                return "El valor del campo User tiene que ser diferente de null o vacío y con una longitud maxima de 20 caracteres.";
            }
            return string.Empty;
        }

        /// <summary>
        /// ValidateDelete Method
        /// </summary>
        /// <returns></returns>
        public string ValidateDelete( ) {
            if(integratorBoardMeetingId == null || integratorBoardMeetingId <= 0 ) {
                return "El valor del campo integratorBoardMeetingId tiene que ser diferente de null y mayor a cero.";
            }

            if( active == null ) {
                return "El valor del campo Active tiene que ser diferente de null.";
            }
            return string.Empty;
        }
    }
}
