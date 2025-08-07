using TechnicalServiceApp.Repositories.Contracts;

namespace TechnicalServiceApp.Repositories
{
    public class RepositoryManager : IRepositoryManager
    {
        private readonly RepositoryContext _context;
        private readonly IServiceRequestRepository _serviceRequestRepository;

        public RepositoryManager(RepositoryContext context, IServiceRequestRepository serviceRequestRepository)
        {
            _context = context;
            _serviceRequestRepository = serviceRequestRepository;
        }

        public IServiceRequestRepository ServiceRequest => _serviceRequestRepository;

        public void Save()
        {
            _context.SaveChanges();
        }
    }
} 