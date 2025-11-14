using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VeterinaryClinic.Entities;
using Microsoft.AspNetCore.Identity;
using VeterinaryClinic.DataAccess; // <-- DbContext için bu EKLENDİ
using Microsoft.EntityFrameworkCore; // <-- AsNoTracking() için bu şart

namespace VeterinaryClinic.Business
{
    public class UserService : IUserService
    {
        private readonly UserManager<User> _userManager;
        private readonly VeterinaryClinicContext _context;

        public UserService(UserManager<User> userManager, VeterinaryClinicContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IEnumerable<CustomerDto>> GetAllCustomersAsync()
        {
            // DbContext'in önbelleği (cache) bize yalan söylüyor olabilir.
            // 'AsNoTracking()' komutu, "Git veritabanına *gerçekten* bak,
            // önbelleği kullanma" demektir.

            // 1. "Customer" rolünün ID'sini (önbelleksiz) bul
            var customerRole = await _context.Roles
                                     .AsNoTracking() // <-- DEĞİŞİKLİK 1
                                     .FirstOrDefaultAsync(r => r.Name == "Customer");

            if (customerRole == null)
            {
                return new List<CustomerDto>();
            }

            // 2. O Role ID'ye sahip tüm User ID'leri (önbelleksiz) bul
            var customerUserIds = await _context.UserRoles
                                        .AsNoTracking() // <-- DEĞİŞİKLİK 2
                                        .Where(ur => ur.RoleId == customerRole.Id)
                                        .Select(ur => ur.UserId)
                                        .ToListAsync();

            // 3. O User ID'lere sahip tüm User'ları (önbelleksiz) bul
            return await _context.Users
                                 .AsNoTracking() // <-- DEĞİŞİKLİK 3
                                 .Where(u => customerUserIds.Contains(u.Id))
                                 .Select(user => new CustomerDto
                                 {
                                     Id = user.Id,
                                     FullName = user.FullName,
                                     Email = user.Email
                                 })
                                 .ToListAsync();
        }
    }
}