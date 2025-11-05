using System.Text;

namespace DTO
{
    public class ClientDTO
    {
        public Guid? Id { get; set; }   
        public string Name { get; set; } =string.Empty;
        public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;

        public ClientDTO(Guid? Id, StringBuilder Name, DateTime? CreatedAt)
        {
            this.Id = Id;
            this.Name = Name.ToString();
            this.CreatedAt = CreatedAt;
        }
    }
}