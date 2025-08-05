using eAgenda.Dominio.ModuloAutenticacao;
using FluentResults;
using Microsoft.AspNetCore.Identity;
using System.Data;

namespace eAgenda.Aplicacao.AuthService;

public class AuthService
{
    readonly UserManager<Usuario> _userManager;
    readonly SignInManager<Usuario> _signInManager;

    public AuthService(
        UserManager<Usuario> userManager,
        SignInManager<Usuario> signInManager
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    /// <summary>
    /// Registro para usuário padrão.
    /// </summary>
    /// <param name="user"> Login</param>
    /// <param name="password"> Senha</param>
    /// <returns></returns>
    public async Task<Result<Usuario>> RegisterAsync(Usuario user, string password)
    {
        var userResult = await _userManager.CreateAsync(user, password);

        if (!userResult.Succeeded)
            return Result.Fail(
                userResult.Errors.Select(failure => new Error(failure.Description)));

        return Result.Ok(user);
    }

    /// <summary>
    /// Autenticação para usuário.
    /// </summary>
    /// <param name="user"> Login</param>
    /// <param name="password"> Senha</param>
    /// <returns></returns>
    public async Task<Result<Usuario>> AuthAsync(string user, string password)
    {
        var loginResult = await _signInManager.PasswordSignInAsync(
            userName: user,
            password: password,
            isPersistent: false,
            lockoutOnFailure: true);

        #region Errors
        var errors = new List<IError>();

        if (loginResult.IsLockedOut)
            errors.Add(new Error("O acesso para este usuário foi bloqueado."));

        if (loginResult.IsNotAllowed)
            errors.Add(new Error("O acesso para este usuário não é permitido."));

        if (!loginResult.Succeeded)
            errors.Add(new Error("O login ou a senha estão incorretas."));

        if (errors.Count > 0)
            return Result.Fail(errors);
        #endregion


        var userAuth = await _userManager.FindByNameAsync(user);

        if (userAuth is null)
            return Result.Fail("Não foi possível encontrar o usuário");

        return Result.Ok(userAuth);
    }
    /// <summary>
    /// Logout de usuário.
    /// </summary>
    /// <returns></returns>
    public async Task<Result> LogoutAsync()
    {
        await _signInManager.SignOutAsync();

        return Result.Ok();
    }
}
