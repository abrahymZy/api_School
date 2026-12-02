namespace app_School1.Models
{
    public class Messages
    {
        public int Msg_id { get; set; }
        public string Msg_text { get; set; }

        public int from_user { get; set; }
        public int to_user { get; set; }

        public int Msg_type { get; set; }
        public DateTime sent_date { get; set; }
    }
}