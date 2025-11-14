// VeterinaryClinic.Business projesine Add -> Class -> CustomerDto.cs

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VeterinaryClinic.Business
{
    // UI'ın (Panelin) ihtiyacı olan "hafif" Kullanıcı modeli.
    public class CustomerDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
    }
}