using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MVCPxlParty.Models;

namespace MVCPxlParty.Data
{
    public class PartyContext : IdentityDbContext
    {
        public PartyContext(DbContextOptions<PartyContext> options) : base(options)
        {

        }
        public DbSet<Party> Parties { get; set; }
    }
}
