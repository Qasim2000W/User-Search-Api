using DataAccess;
using DTO;
using System.Text;

namespace Business
{
    public class ClsClient
    {
        public Guid? Id { get; set; }
        public StringBuilder? Name { get; set; } = new StringBuilder(string.Empty);
        public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;

        public ClientDTO ClientDTO
        {
            get
            {
                return new ClientDTO(this.Id, this.Name, this.CreatedAt);
            }
        }

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public ClsClient(ClientDTO clientDTO, enMode enMode=enMode.AddNew)
        {
            this.Id = clientDTO.Id;
            this.Name =new StringBuilder(clientDTO.Name);
            this.CreatedAt = clientDTO.CreatedAt;
            this.Mode = enMode;
        }

        public ClsClient()
        {
            this.Id = null;
            this.Name = null;
            this.CreatedAt = null;
        }

        bool _AddnewClient()
        {
            var (newId, createdAt) = ClsClientData.AddClient(this.Name);

            if (newId.HasValue)
            {
                this.Id = newId.Value;
                this.CreatedAt = createdAt ?? DateTime.UtcNow;
                return true;
            }

            return false;
        }

        public static ClsClient? FindClientByID(Guid ClientID)
        {
            return new ClsClient(ClsClientData.GetClientById(ClientID), enMode.Update);
        }

        public static ClsClient? FindClientByName(StringBuilder ClientName)
        {
            return new ClsClient(ClsClientData.GetClientByName(ClientName), enMode.Update);
        }

        bool _UbdateClient()
        {
            return ClsClientData.UpdateClient(this.ClientDTO);
        }

        static public bool DeleteClientByID(Guid ClientID)
        {
            return ClsClientData.DeleteClient(ClientID);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddnewClient())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UbdateClient();
            }

            return false;
        }
    }
}