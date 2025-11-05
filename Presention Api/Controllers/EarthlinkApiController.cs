using Business;
using DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Earthlink_Task_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EarthlinkApiController : ControllerBase
    {
        [HttpPost("client", Name = "AddNewClient")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<ClientDTO> AddNewClient(string ClientName, DateTime? CreatedAt= null)
        {
            if (string.IsNullOrEmpty(ClientName.ToString()))
            {
                return BadRequest("Bad Request, ClientName is required.");
            }

            ClientDTO clientDTO = new ClientDTO(null, new StringBuilder(ClientName), CreatedAt);
            ClsClient clsClient = new ClsClient(clientDTO);

            if (clsClient.Save())
            {
                clientDTO.Id = clsClient.Id.Value;
                return CreatedAtRoute("GetClientByID", new { ClientID = clientDTO.Id }, clientDTO);
            }
            else
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "internal error server." });
            }
        }


        [HttpGet("id/{ClientID:guid}", Name = "GetClientByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<ClientDTO> GetClientByID(Guid ClientID)
        {
            if (ClientID==Guid.Empty)
            {
                return BadRequest("Bad Request, Not Accept This ID; Is It Empty.");
            }

            ClsClient? clsClient = ClsClient.FindClientByID(ClientID);

            if (clsClient == null)
            {
                return NotFound("No Client Found.");
            }

            return Ok(clsClient.ClientDTO);
        }


        [HttpGet("name/{ClientName}", Name = "GetClientByName")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<ClientDTO> GetClientByName(string ClientName)
        {
            if (string.IsNullOrEmpty(ClientName.ToString()))
            {
                return BadRequest("Bad Request, Not Accept This Client Name; Is It Empty.");
            }

            ClsClient? clsClient = ClsClient.FindClientByName(new StringBuilder(ClientName));

            if (clsClient == null)
            {
                return NotFound("No Client Found.");
            }

            return Ok(clsClient.ClientDTO);
        }


        [HttpPut("update/{ClientID}", Name = "UpdateClient")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<ClientDTO> UpdateClient(Guid ClientID, string ClientName, DateTime CreatedAt)
        {
            if (ClientID == Guid.Empty || string.IsNullOrEmpty(ClientName))
            {
                return BadRequest("Bad Request, invalid parameters.");
            }

            var client = ClsClient.FindClientByID(ClientID);

            if (client == null)
                return NotFound("No Client Found.");

            client.Id = ClientID;
            client.Name = new StringBuilder(ClientName);
            client.CreatedAt = CreatedAt;

            if (client.Save())
                return Ok(client.ClientDTO);
            else
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Internal server error." });
        }

        [HttpDelete("{ClientID}", Name = "DeleteClient")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult DeleteClient(Guid ClientID)
        {
            if (ClientID==Guid.Empty)
            {
                return BadRequest("Bad Request, Not Accept ID Empty.");
            }

            if (ClsClient.DeleteClientByID(ClientID))
                return Ok($"Client With ID: {ClientID} Deleted.");
            else
                return NotFound("No Client Found.");
        }


        [HttpPost("search", Name = "SaveSearch")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<SearchesDto> SaveSearch(Guid ClientId, string Keyword, string ItemId, string ItemName, DateTime? SearchedAt)
        {
            if (ClientId == Guid.Empty || string.IsNullOrEmpty(Keyword))
            {
                return BadRequest("Bad Request, some parameters must be have value no null.");
            }

            SearchesDto searchesDto = new SearchesDto(null, ClientId, new StringBuilder(Keyword), new StringBuilder(ItemId), new StringBuilder(ItemName), 
                                                      SearchedAt);
            ClsSearches clsSearches = new ClsSearches(searchesDto);

            if (clsSearches.Save())
            {
                searchesDto.Id = clsSearches.Id.Value;
                return Ok(searchesDto);
            }
            else
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "internal error server." });
            }
        }

        [HttpGet("top-searches/{clientId:guid}", Name = "GetTopSearchesByClient")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<List<SearchesDto>> GetTopSearchesByClient(Guid clientId)
        {
            if (clientId == Guid.Empty)
                return BadRequest("Invalid Client ID.");

            var searches = ClsSearches.GetTop20Searches(clientId);

            return Ok(searches);
        }
    }
}