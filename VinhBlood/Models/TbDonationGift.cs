using System;
using System.Collections.Generic;

namespace VinhBlood.Models;

public partial class TbDonationGift
{
    public int DonationGiftId { get; set; }

    public int DonationId { get; set; }

    public int GiftId { get; set; }

    public int Quantity { get; set; }

    public DateTime ReceivedDate { get; set; }

    public virtual TbDonation Donation { get; set; } = null!;

    public virtual TbGift Gift { get; set; } = null!;
}
