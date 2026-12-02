namespace app_School1.Models
{
    public class Degrees
    {
        public int Deg_id { get; set; }
        public int Stu_id { get; set; }
        public int Sub_id { get; set; }
        public int Class_id { get; set; }
        public DateTime month { get; set; }

        public decimal Homework_deg { get; set; }
        public decimal Answer_deg { get; set; }
        public decimal Exam_deg { get; set; }
        public decimal Attend_deg { get; set; }

        public decimal total { get; set; } // ممكن تخليه قراءة فقط من DB
        public int part { get; set; }
        public decimal endPart { get; set; }
    }
}