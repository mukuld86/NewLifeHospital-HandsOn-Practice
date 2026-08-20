using NewLifeHospital.DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace NewLifeHospital.DataAccessLayer
{
    public class Repository : IRepository
    {
        private readonly PatientInfoDbContext _dbContext;
        public Repository(PatientInfoDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public List<PatientInfoDetail> GetAllPatients()
        {
            try
            {
                return _dbContext.PatientInfoDetails.ToList();
            }
            catch (Exception)
            {
                return new List<PatientInfoDetail>();
            }
        }

        public bool RegisterForMembership(PatientInfoDetail pObj)
        {
            try
            {
                _dbContext.PatientInfoDetails.Add(pObj);
                _dbContext.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool CancelMembership(int registrationId)
        {
            try
            {
                PatientInfoDetail pObj = _dbContext.PatientInfoDetails.Find(registrationId);
                if (pObj == null)
                {
                    return false;
                }
                _dbContext.Remove(pObj);
                _dbContext.SaveChanges();
                return true;

            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool UpdateEmail(int registrationId, string email)
        {
            try
            {
                PatientInfoDetail pObj = _dbContext.PatientInfoDetails.Find(registrationId);
                if(pObj == null)
                {
                    return false;
                }
                pObj.EmailID = email;
                _dbContext.Update(pObj);
                _dbContext.SaveChanges();
                return true;

            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
