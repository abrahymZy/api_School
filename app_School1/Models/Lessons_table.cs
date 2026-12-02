namespace app_School1.Models
{
    public class Lessons
    {
        public int Less_id { get; set; }
        public int Class_id { get; set; }
        public int Lec_id { get; set; }

        public byte[] lesson_file { get; set; }   // بدل blob
        public string Lesson_title { get; set; }   // بدل varchar
        public string day { get; set; }
        public DateTime lesson_date { get; set; }  // بدل string date
    }
}