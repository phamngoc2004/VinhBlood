using System;
using System.Collections.Generic;

namespace VinhBlood.Models;

public partial class TbStock
{
    public int StockId { get; set; }

    public int BloodTypeId { get; set; }

    public int Quantity { get; set; }

    public int MinimumQuantity { get; set; }

    public DateTime UpdatedDate { get; set; }

    public virtual TbBloodType BloodType { get; set; } = null!;
}
