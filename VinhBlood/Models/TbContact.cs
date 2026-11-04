using System;
using System.Collections.Generic;

namespace VinhBlood.Models;

public partial class TbContact
{
    public int ContactId { get; set; }

    public int? AccountId { get; set; }

    public string FullName { get; set; } = null!;

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string? Subject { get; set; }

    public string Message { get; set; } = null!;

    public string Status { get; set; } = null!;

    public bool IsRead { get; set; }

    public string? ReplyContent { get; set; }

    public int? RepliedBy { get; set; }

    public DateTime? RepliedDate { get; set; }

    public DateTime CreatedDate { get; set; }

    public virtual TbAccount? Account { get; set; }

    public virtual TbAccount? RepliedByNavigation { get; set; }
}
