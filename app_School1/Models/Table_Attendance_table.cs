namespace app_School1.Models
{
    public class Attendance
    {
        public int Att_id { get; set; }
        public int Stu_id { get; set; }
        public bool isAttend { get; set; }
        public string because { get; set; }
    }
}