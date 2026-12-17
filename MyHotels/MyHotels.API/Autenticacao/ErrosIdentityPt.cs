using Microsoft.AspNetCore.Identity;

namespace MyHotels.API.Autenticacao;

// As mensagens do Identity em português (ligado no Program.cs com .AddErrorDescriber<ErrosIdentityPt>()).
public class ErrosIdentityPt : IdentityErrorDescriber
{
    public override IdentityError PasswordTooShort(int length) =>
        new() { Code = nameof(PasswordTooShort), Description = $"A palavra-passe tem de ter pelo menos {length} carateres." };
    public override IdentityError PasswordRequiresDigit() =>
        new() { Code = nameof(PasswordRequiresDigit), Description = "A palavra-passe tem de ter pelo menos um algarismo (0-9)." };
    public override IdentityError PasswordRequiresLower() =>
        new() { Code = nameof(PasswordRequiresLower), Description = "A palavra-passe tem de ter pelo menos uma letra minúscula (a-z)." };
    public override IdentityError PasswordRequiresUpper() =>
        new() { Code = nameof(PasswordRequiresUpper), Description = "A palavra-passe tem de ter pelo menos uma letra maiúscula (A-Z)." };
    public override IdentityError PasswordRequiresNonAlphanumeric() =>
        new() { Code = nameof(PasswordRequiresNonAlphanumeric), Description = "A palavra-passe tem de ter pelo menos um símbolo (por exemplo ! ou .)." };
    public override IdentityError DuplicateEmail(string email) =>
        new() { Code = nameof(DuplicateEmail), Description = $"Já existe uma conta com o email {email}." };
    public override IdentityError DuplicateUserName(string userName) =>
        new() { Code = nameof(DuplicateUserName), Description = $"Já existe uma conta com o email {userName}." };
    public override IdentityError InvalidEmail(string? email) =>
        new() { Code = nameof(InvalidEmail), Description = $"O email {email} não é válido." };
    public override IdentityError InvalidUserName(string? userName) =>
        new() { Code = nameof(InvalidUserName), Description = $"O email {userName} não é válido." };
}