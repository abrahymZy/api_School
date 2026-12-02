namespace app_School1.Models
{
    public class Table_student_table
    {
        public int Stu_id { get; set; }
        public string Stu_name { get; set; }     // بدل varchar
        public int Class_id { get; set; }        // غيرنا الاسم للأفضل
        public string phone { get; set; }        // بدل varchar
        public byte[] image { get; set; }        // بدل blob
        public bool state { get; set; }          // بدل boolean
        public string address { get; set; }      // بدل varchar
    }
}