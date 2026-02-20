using AbleEaseDomain.Enums;

namespace AbleEaseDomain.Entities
{
    public class Relative : User
    {
        public Gender Gender { get; set; }
        public DateTime BirthDate { get; set; }
        public Patient? Patient { get; set; }
        public List<MedicalInfo> medicalInfo { get; set; } = new List<MedicalInfo>();
    }
}