using System.ComponentModel.DataAnnotations;

namespace Baitap1.Models.ViewModel
{
    public class VMStudent
    {
        [Required]
        public string Name { get; set; }
        public DateOnly Birth { get; set; }
        public string Mssv { get; set; }
        public string Gender { get; set; }
        public string? Description { get; set; }
        public string? ImgUrl { get; set; }
    }
}
