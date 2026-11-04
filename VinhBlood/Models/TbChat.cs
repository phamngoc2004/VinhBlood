using System;
using System.Collections.Generic;

namespace VinhBlood.Models;

public partial class TbChat
{
    public int ChatId { get; set; }

    public string ConversationCode { get; set; } = null!;

    public int? DonorId { get; set; }

    public string SenderType { get; set; } = null!;

    public string? SenderName { get; set; }

    public string Message { get; set; } = null!;

    public string ChatType { get; set; } = null!;

    public bool IsRead { get; set; }

    public string Status { get; set; } = null!;

    public DateTime CreatedDate { get; set; }

    public virtual TbDonor? Donor { get; set; }
}
