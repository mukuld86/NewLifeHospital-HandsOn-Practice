using NewLifeHospital.DataAccessLayer;
using NewLifeHospital.DataAccessLayer.Models;

namespace NewLifeHospital.ServiceLayer
{
    public class Service : IService
    {
        private readonly IRepository _repository;
        public Service(IRepository repository)
        {
            _repository = repository;
        }
        public List<PatientInfoDetail> GetAllPatients()
        {
            return _repository.GetAllPatients();
        }
        public bool CancelMembership(int registrationId)
        {
            return _repository.CancelMembership(registrationId);
        }

        public bool RegisterForMembership(PatientInfoDetail pObj)
        {
            return _repository.RegisterForMembership(pObj);
        }

        public bool UpdateEmail(int registrationId, string email)
        {
            return _repository.UpdateEmail(registrationId, email);
        }
    }
}
