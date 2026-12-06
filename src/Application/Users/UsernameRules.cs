using Desic.Domain.Users;
using FluentValidation;

namespace Desic.Application.Users;

internal static class UsernameRules
{
    internal static IRuleBuilderOptions<T, string> ValidUsername<T>(this IRuleBuilder<T, string> ruleBuilder)
        => ruleBuilder
            .NotEmpty()
            .Length(User.MinLengthUsername, User.MaxLengthUsername)
            .Matches(User.RegexUsername);
}
