using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Authentication.Application.IServices
{
    public interface IMailService
    {
        Task SendOtpMailAsync(string toEmail, string otp, string systemUrl);
        Task SendPasswordChangedMailAsync(string toEmail, string loginUrl);
        Task SendEmailVerificationMailAsync(string toEmail, string otp, string systemUrl);
    }
}
