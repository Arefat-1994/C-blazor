using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Blazorm.Data;

namespace Blazorm.Data
{
    public class BlazormContext(DbContextOptions<BlazormContext> options) : IdentityDbContext<BlazormUser>(options)
    {
    }
}
