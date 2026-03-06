using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Authentication.Application.DTOs.User
{
    public class GetUserByEmailResponse
    {
        public int Id { get; set; }

        public string Email { get; set; } = null!;

        public string? Status { get; set; }

        public string? PasswordResetOtp { get; set; }

        public DateTime? PasswordResetOtpExpiry { get; set; }
    }
}
