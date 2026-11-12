namespace AswaqnaDAL.Models
{
    public class ClientDocumentFile
    {
        public int Id { get; set; }
        public int ClientDocumentId { get; set; }
        public string StorageName { get; set; }
        public string OriginalName { get; set; }
        public string ContentType { get; set; }
        public long Length { get; set; }
        public string FileHash { get; set; }
        public virtual ClientDocument ClientDocument { get; set; }
    }
}
