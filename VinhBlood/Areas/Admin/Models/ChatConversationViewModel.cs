using VinhBlood.Models;

namespace VinhBlood.Areas.Admin.Models
{
    public class ChatConversationViewModel
    {
        public string Code { get; set; } = string.Empty;
        public TbChat? LastMessage { get; set; }
        public TbDonor? Donor { get; set; }
        public int UnreadCount { get; set; }
        public int TotalMessages { get; set; }
    }
}

