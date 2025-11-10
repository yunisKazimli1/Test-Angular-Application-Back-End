namespace AngularTestProjectApi.Application.Interfaces
{
    public interface IAuth
    {
        public Task<string> GetToken();
    }
}
