using Microsoft.AspNetCore.Identity;
using SakkMester.Models;

namespace SakkMester.Data
{
    public static class DbInitializer
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            context.Database.EnsureCreated();

            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            var adminEmail = "admin@sakkmester.hu";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(adminUser, "Admin123!");
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }

            if (!context.SubscriptionPlans.Any())
            {
                context.SubscriptionPlans.AddRange(
                    new SubscriptionPlan
                    {
                        Name = "Ingyenes",
                        Description = "Kezdőknek, akik most ismerkednek a sakkal.",
                        MonthlyPrice = 0,
                        TierLevel = 0,
                        Features = "Alap megnyitási útmutatók;Napi 3 taktikai feladvány;Közösségi fórum"
                    },
                    new SubscriptionPlan
                    {
                        Name = "Arany",
                        Description = "Rendszeres játékosoknak a gyors fejlődéshez.",
                        MonthlyPrice = 1990,
                        TierLevel = 1,
                        Features = "Korlátlan taktikai feladványok;Alap és középhaladó leckék;Nincs reklám"
                    },
                    new SubscriptionPlan
                    {
                        Name = "Platina",
                        Description = "Komolyabb stratégiák és mélyebb elemzések.",
                        MonthlyPrice = 3490,
                        TierLevel = 2,
                        Features = "Minden Arany funkció;Haladó középjáték-stratégiák;Részletes játszmaelemzés"
                    },
                    new SubscriptionPlan
                    {
                        Name = "Gyémánt",
                        Description = "Minden tartalom korlátlanul, mesterszintű képzéssel.",
                        MonthlyPrice = 4990,
                        TierLevel = 3,
                        Features = "Minden Platina funkció;Nagymesteri kurzusok;Teljes végjáték-tréner;Személyre szabott edzésterv"
                    }
                );
                await context.SaveChangesAsync();
            }

            if (!context.Categories.Any())
            {
                context.Categories.AddRange(
                    new Category { Name = "Megnyitások" },
                    new Category { Name = "Taktika" },
                    new Category { Name = "Középjáték" },
                    new Category { Name = "Végjátékok" }
                );
                await context.SaveChangesAsync();
            }

            if (!context.ChessLessons.Any())
            {
                var megnyitas = context.Categories.First(c => c.Name == "Megnyitások").Id;
                var taktika = context.Categories.First(c => c.Name == "Taktika").Id;
                var kozepjatek = context.Categories.First(c => c.Name == "Középjáték").Id;
                var vegjatek = context.Categories.First(c => c.Name == "Végjátékok").Id;

                context.ChessLessons.AddRange(
                    new ChessLesson
                    {
                        Title = "Az olasz megnyitás alapjai",
                        Content = "Az 1.e4 e5 2.Hf3 Hc6 3.Fc4 lépéssorozat a sakk egyik legrégebbi és legstabilabb megnyitása. Célja a centrum gyors elfoglalása és az f7 pont támadása.",
                        CategoryId = megnyitas,
                        RequiredTierLevel = 0 
                    },
                    new ChessLesson
                    {
                        Title = "Kettős támadás és kötés",
                        Content = "A huszárvilla és a futókötés a két leggyakoribb taktikai motívum. Ebben a leckében megnézzük, hogyan kényszeríthetjük ki őket a középjátékban.",
                        CategoryId = taktika,
                        RequiredTierLevel = 1 
                    },
                    new ChessLesson
                    {
                        Title = "A szicíliai védelem – Sárkány változat",
                        Content = "A Sárkány változat éles, kétélű állásokat eredményez, ahol a sötét fianchettózott futó a hosszú átlón uralja a táblát.",
                        CategoryId = megnyitas,
                        RequiredTierLevel = 2 
                    },
                    new ChessLesson
                    {
                        Title = "Gyalogszerkezetek és gyenge mezők",
                        Content = "Hogyan használjuk ki az ellenfél elszigetelt gyalogját és foglaljunk el erős bástya- vagy huszártámaszpontokat a középjátékban.",
                        CategoryId = kozepjatek,
                        RequiredTierLevel = 2 
                    },
                    new ChessLesson
                    {
                        Title = "Lucena- és Philidor-állás (Bástyavégjátékok)",
                        Content = "A bástyavégjátékok két legfontosabb elméleti állása. A hídépítés (Lucena) ismerete kötelező a nyeréshez, a Philidor-állás pedig a biztos döntetlen kulcsa.",
                        CategoryId = vegjatek,
                        RequiredTierLevel = 3 
                    }
                );
                await context.SaveChangesAsync();
            }
        }
    }
}