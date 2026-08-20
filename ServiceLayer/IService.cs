using NewLifeHospital.DataAccessLayer.Models;

namespace NewLifeHospital.ServiceLayer
{
    public interface IService
    {
        public List<PatientInfoDetail> GetAllPatients();
        public bool RegisterForMembership(PatientInfoDetail pObj);
        public bool CancelMembership(int registrationId);
        public bool UpdateEmail(int registrationId, string email);
    }
}
