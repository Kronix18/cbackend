using CsBackend.Api.Models;

namespace CsBackend.Api.Factories;

public interface IUserFactory
{
    BaseUser CreateUser(string username, string email, string name, string surname, string passwordHash, string role);
}