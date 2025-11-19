namespace ETLProject.Infrastracture.Services
{
    public interface IELTService
    {
        Task FillTableAsync(string path, CancellationToken cancellationToken = default);
    }
}
