using ClinicManagementSystem.Entities.Enums;
using Microsoft.EntityFrameworkCore.Metadata;

namespace ClinicManagementSystem.Entities
{
    public class Doctor : BaseEntity
    {
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public Title Title { get; set; }
        public int YearsOfExperience { get; set; }

        #region Relation Navigation
        public int ClinicID { get; set; }
        public Clinic DoctorClinic { get; set; } = default!;
        #endregion


    }
}
