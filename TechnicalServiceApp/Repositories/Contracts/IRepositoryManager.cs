namespace TechnicalServiceApp.Repositories.Contracts
{
    public interface IRepositoryManager
    {
        IServiceRequestRepository ServiceRequest { get; }
        void Save();
    }
} 