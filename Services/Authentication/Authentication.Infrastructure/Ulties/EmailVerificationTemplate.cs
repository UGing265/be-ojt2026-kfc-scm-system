using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Authentication.Infrastructure.Ulties
{
    public class EmailVerificationTemplate
    {
        public static string Build(string userName, string to, string otp, string systemUrl)
        {
            return $@"
            <!DOCTYPE html>
            <html lang='en'>
            <head>
                <meta charset='UTF-8'>
                <title>Verify Your Email</title>
            </head>
            <body style='font-family: Arial, sans-serif; color: #333;'>
                <div style='max-width:600px; margin:auto; padding:20px; border:1px solid #ddd; border-radius:8px;'>
                    <h2 style='color:#28a745;'>Verify Your Email Address</h2>
                    <p>Hi <strong>{userName}</strong>,</p>
                    <p>Thank you for registering with <b>KFC System Management</b>.</p>
                    <p>Your email verification code is:</p>
                    <h1 style='letter-spacing:5px; background:#f1f1f1; padding:10px; display:inline-block; color:#28a745;'>{otp}</h1>
                    <p>This code will expire after 30 minutes.</p>
                    <p>If you didn't create an account, please ignore this email.</p>
                    <a href='{systemUrl}' 
                       style='display:inline-block; background:#28a745; color:#fff; text-decoration:none; 
                              padding:10px 20px; border-radius:5px; margin-top:10px;'>Verify Email</a>
                    <p style='margin-top:20px; font-size:12px; color:#888;'>© {DateTime.Now.Year} KFC System Management</p>
                </div>
            </body>
            </html>";
        }
    }
}
