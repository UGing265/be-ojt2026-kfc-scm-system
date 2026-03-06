using Authentication.Application.IRepositories;
using Authentication.Domain.Entities;
using Authentication.Infrastructure.Data;
using Authentication.Infrastructure.Ulties;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Authentication.Infrastructure.Repositories
{
    public class EmailRepository : IEmailRepository
    {
        private AuthenticationDbContext _context;

        public EmailRepository(AuthenticationDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<string?> GetForgotPasswordTemplate(string email, string to, string otp, string systemUrl)
        {
            var user = await GetUserByEmailAsync(email);
            if (user == null) { throw new Exception("User not found"); }

            return ForgotPasswordTemplate.Build(
                userName: user.Username,
                to: to,
                otp: otp,
                systemUrl: systemUrl
            );
        }

        public async Task<string?> GetPasswordChangedTemplate(string email, string to, string loginUrl)
        {
            var user = await GetUserByEmailAsync(email);
            if (user == null) throw new Exception("User not found");

            return PasswordChangedTemplate.Build(
                user.Username,
                to,
                loginUrl: loginUrl
            );
        }
    }
}
