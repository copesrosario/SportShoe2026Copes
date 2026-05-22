using Microsoft.EntityFrameworkCore.Update.Internal;
using SportShoe2026.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SportShoe2026.Data.Interfaces
{
    public interface ISizeRepository
    {
        List<SIZe> GetAll();
        void Update (SIZe size);
        bool ExistSize (decimal number, int sizeId);
        SIZe? GetById(int id);
    }
}
