using System.ComponentModel.DataAnnotations;

namespace Task2.Models
{
    public class EducationDetail
    {
        public Guid Id { get; set; }
        [Display(Name =" Institution")]
        public string Institution { get; set; }
        [Display(Name = "Degree")]
        public string Degree { get; set; }
        [Display(Name = "Percentage")]
        public decimal Percentage { get; set; }
        [Display(Name = "Year Of Passing")]
        public int YearOfPassing { get; set; }
        
        public int From { get; set; }

        public int To { get; set; }
        public Guid EmployeeId { get; set; }
        public Employee Employee { get; set; }
    }
}
