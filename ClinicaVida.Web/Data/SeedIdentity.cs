using Microsoft.AspNetCore.Identity;
namespace ClinicaVida.Web.Data;

public static class SeedIdentity
{
    public static async Task CriarPerfisEUsuarioInicialAsync(IServiceProvider services)
    {
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        var users = services.GetRequiredService<UserManager<IdentityUser>>();
        var configuration = services.GetRequiredService<IConfiguration>();
        foreach (var nome in new[] { "Recepcao", "Medico" })
        {
            if (!await roles.RoleExistsAsync(nome))
            {
                var result = await roles.CreateAsync(new IdentityRole(nome));
                if (!result.Succeeded) throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }
        const string email = "recepcao@clinicavida.local";
        var user = await users.FindByEmailAsync(email);
        if (user is null)
        {
            var password = configuration["SeedRecepcao:Senha"] ?? throw new InvalidOperationException("Defina SeedRecepcao:Senha na configuração.");
            user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            var result = await users.CreateAsync(user, password);
            if (!result.Succeeded) throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));
        }
        if (!await users.IsInRoleAsync(user, "Recepcao"))
        {
            var result = await users.AddToRoleAsync(user, "Recepcao");
            if (!result.Succeeded) throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));
        }
    }
}
