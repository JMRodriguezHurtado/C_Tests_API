using System.ComponentModel.DataAnnotations;

namespace GSUPAXRADARCatalogs.Core.Entities
{
    /// <summary>
    /// LogIntegratorBoardMeeting Entity Class
    /// </summary>
    public class IntegratorBoardMeetingLog
    {
        /// <summary>
        /// boardMeetingLogId Property
        /// </summary>
        public int? boardMeetingLogId { get; set; }
        /// <summary>
        /// statusId Property
        /// </summary>
        public int? statusId { get; set; }
        /// <summary>
        /// status Property
        /// </summary>
        public string? status { get; set; }
        /// <summary>
        /// detail Property
        /// </summary>
        public string? detail { get; set; }
        /// <summary>
        /// user Property
        /// </summary>
        public string? user { get; set; }
        /// <summary>
        /// registrationDate Property
        /// </summary>
        public DateTime? registrationDate { get; set; }
        /// <summary>
        /// description Property
        /// </summary>
        public string? description { get; set; }
    }
}
