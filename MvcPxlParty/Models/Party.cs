using System.ComponentModel.DataAnnotations;

namespace MVCPxlParty.Models
{
    public class Party
    {
        public int Id { get; set; }
        public string EventName { get; set; } = string.Empty;
        [DataType(DataType.Date)]
        public DateTime PartyDate { get; set; }
    }
}
