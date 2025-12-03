using KursClient.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace KursClient.Services
{
    public class ArchiveService : BaseService<Archive>
    {
        public override Task Add(Archive obj)
        {
            throw new NotImplementedException();
        }

        public override Task Delete(Archive obj)
        {
            throw new NotImplementedException();
        }

        public override async Task<List<Archive>> GetAll()
        {
            HttpClient httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Add("Authorization",
                "Bearer " + RegisterUser.access_token);
            return (await httpClient.GetFromJsonAsync<List<Archive>>("http://localhost:5280/api/Archive"))!;
        }


        public override Task <List<Archive>> Search(string str)
        {
            throw new NotImplementedException();
        }

        public override Task Update(Archive obj)
        {
            throw new NotImplementedException();
        }
    }
}