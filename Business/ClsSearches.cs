using DataAccess;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business
{
    public class ClsSearches
    {
        public Guid? Id { get; set; }
        public Guid ClientId { get; set; }
        public StringBuilder Keyword { get; set; }
        public StringBuilder ItemId { get; set; }
        public StringBuilder ItemName { get; set; }
        public DateTime? SearchedAt { get; set; }

        public SearchesDto searchesDto
        {
            get
            {
                return new SearchesDto(this.Id, this.ClientId, this.Keyword, this.ItemId, this.ItemName, this.SearchedAt);
            }
        }

        public ClsSearches(SearchesDto searchesDto)
        {
            this.Id = searchesDto.Id;
            this.ClientId = searchesDto.ClientId;
            this.Keyword =new StringBuilder(searchesDto.Keyword);
            this.ItemId = new StringBuilder(searchesDto.ItemId);
            this.ItemName = new StringBuilder(searchesDto.ItemName);
            this.SearchedAt = searchesDto.SearchedAt;
        }

        public bool Save()
        {
            this.Id = ClsSearchesData.Save(this.searchesDto);
            return this.Id != null;
        }

        public static List<SearchesDto> GetTop20Searches(Guid clientId)
        {
            return ClsSearchesData.GetTopSearchesByClient(clientId);
        }
    }
}