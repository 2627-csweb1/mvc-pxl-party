using Microsoft.EntityFrameworkCore;
using MVCPxlParty.Models;

namespace MVCPxlParty.Data
{
    public class SeedData
    {
        public static void EnsurePopulated(WebApplication app)
        {
            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<PartyContext>();
                context.Database.Migrate();
                if (context != null && !context.Parties.Any())
                {
                    var party = new Party();
                    party.EventName = "Nurse night";
                    party.PartyDate = new DateTime(2000, 3, 1);
                    context.Parties.Add(party);
                    party = new Party();
                    party.EventName = "Student take off";
                    party.PartyDate = new DateTime(2026, 9, 15);
                    context.Parties.Add(party);
                    context.SaveChanges();
                }
            }
        }
    }
}
