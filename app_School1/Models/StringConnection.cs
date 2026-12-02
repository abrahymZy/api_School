namespace app_School1.Models
{
    public class StringConnection
    {
        public static string ConnectionString ()
        {
            return "DData Source=(localdb)\\MSSQLLocalDB;Initial Catalog=DB_school;Integrated Security=True";
            //return "Server=db47793.public.databaseasp.net; Database=db47793; User Id=db47793; Password=gL_9E8k#iF!2; Encrypt=True; TrustServerCertificate=True; MultipleActiveResultSets=True;";
        }
    }
}
