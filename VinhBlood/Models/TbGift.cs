using System;
using System.Collections.Generic;

namespace VinhBlood.Models;

public partial class TbGift
{
    public int GiftId { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public int Quantity { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<TbDonationGift> TbDonationGifts { get; set; } = new List<TbDonationGift>();
}
