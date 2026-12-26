namespace ClinicManagementSystem.Entities
{
    public class Clinic:BaseEntity
    {
   
        public string Name { get; set; } = default!;
        public string Speciality { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string Location { get; set; } = default!;

        public bool IsActive { get; set; }

        #region Relation Navigation
        
        public ICollection<Doctor> ClinicDoctors { get; set; } = default!;
        #endregion

    }
}
