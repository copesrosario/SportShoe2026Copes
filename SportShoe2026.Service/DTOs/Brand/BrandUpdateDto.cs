using System;
using System.Collections.Generic;
using System.Text;

namespace SportShoe2026.Service.DTOs.Brand
{
    public class BrandUpdateDto
    {
        public int BrandId { get; set; }
        public string BrandName { get; set; } = null!;
    }
}
