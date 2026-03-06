using Authentication.Application.DTOs.User;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Authentication.Application.Validations.User
{
    public class GetUserByEmailValidation : AbstractValidator<GetUserByEmailRequest>
    {
        public GetUserByEmailValidation()
        {
            RuleFor(x => x.Email).ValidEmail();
        }
    }
}
