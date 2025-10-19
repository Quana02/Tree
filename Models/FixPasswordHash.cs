using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using Tree.Models;

namespace Tree.Tools
{
    public class FixPasswordHash
    {
        public static async Task RunAsync(TreeContext context)
        {
            var hasher = new PasswordHasher<User>();
            var users = await context.Users.ToListAsync();

            int fixedCount = 0;

            foreach (var user in users)
            {
                // Password hash hợp lệ trong ASP.NET Identity luôn bắt đầu bằng "AQAAAA"
                if (!user.Passwordhash.StartsWith("AQAAAA"))
                {
                    Console.WriteLine($"🔧 Hashing password for user: {user.Email}");
                    string originalPassword = user.Passwordhash;

                    user.Passwordhash = hasher.HashPassword(user, originalPassword);
                    fixedCount++;
                }
            }

            if (fixedCount > 0)
            {
                await context.SaveChangesAsync();
                Console.WriteLine($"✅ Done! Hashed {fixedCount} password(s).");
            }
            else
            {
                Console.WriteLine("ℹ️ All users already have valid password hashes.");
            }
        }
    }
}
