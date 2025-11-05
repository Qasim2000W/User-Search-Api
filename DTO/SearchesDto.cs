using System.Text;

namespace DTO
{
    public class SearchesDto
    {
        public Guid? Id { get; set; }
        public Guid ClientId { get; set; }
        public string Keyword { get; set; }
        public string ItemId { get; set; }
        public string ItemName { get; set; }
        public DateTime? SearchedAt { get; set; }

        public SearchesDto(Guid? Id, Guid ClientId, StringBuilder Keyword, StringBuilder ItemId, StringBuilder ItemName, DateTime? SearchedAt)
        {
            this.Id = Id;
            this.ClientId = ClientId;
            this.Keyword = Keyword.ToString();
            this.ItemId = ItemId.ToString();
            this.ItemName = ItemName.ToString();
            this.SearchedAt = SearchedAt;
        }
    }
}