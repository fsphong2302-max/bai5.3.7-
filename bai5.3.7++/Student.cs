using System.ComponentModel;

namespace bai5._3._7__
{
    public class Student
    {
        [DisplayName("Mã")]
        public int Id { get; set; }

        [DisplayName("MSSV")]
        public string MSSV { get; set; } = string.Empty;

        [DisplayName("Họ và tên")]
        public required string FullName { get; set; }

        [DisplayName("Điểm")]
        public double Grade { get; set; }

        [Browsable(false)]
        public int ClassId { get; set; } // FK

        [DisplayName("Lớp")]
        public Class? Class { get; set; } // Navigation

        public override string ToString()
        {
            return $"{Id} - {MSSV} - {FullName} - {Grade}";
        }
    }
}
