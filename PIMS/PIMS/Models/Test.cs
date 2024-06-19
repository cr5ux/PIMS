using System.ComponentModel.DataAnnotations;

namespace Patient_IMS.Models
{
    public class Test
    {
        [Key]public int TestID { get; set; }
        public string TestName { get; set; }
        public string TestDescription { get; set; }

        public DateTime RegistrationDate { get; set; }
        public Boolean IsActive { get; set; }

        public List<TestResult> TestResult { get; set; }
    }
}
