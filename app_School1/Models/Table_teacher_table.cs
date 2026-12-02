namespace app_School1.Models
{
    public class Table_teacher_table
    {
        public int Teach_id { get; set; }
        public string Teach_name { get; set; }   // بدل varchar
        public byte[] image { get; set; }        // بدل blob
        public bool state { get; set; }          // بدل boolean
        public string phone { get; set; }        // بدل varchar
    }
}