// VeterinaryClinic.Business projesindeki IUserService.cs dosyasını aç

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VeterinaryClinic.Business
{
    public interface IUserService
    {
        // Artık Task<IEnumerable<User>> değil:
        Task<IEnumerable<CustomerDto>> GetAllCustomersAsync();
    }
}