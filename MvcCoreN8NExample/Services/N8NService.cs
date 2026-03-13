using MvcCoreN8NExample.Models;

namespace MvcCoreN8NExample.Services
{
    public class N8NService
    {
        public async Task<Response> Execute(string web)
        {
            string urlHost = "http://localhost:5678/";
            string request = "webhook-test/probando";

            using (HttpClient client = new HttpClient())
            {
                Data data = new Data
                {
                    PaginaWeb = web
                };
                client.BaseAddress = new Uri(urlHost);
                var response = await client.PostAsJsonAsync(request, data);
                //extraemos los datos de la respuesta mapeando con Response con los Tags JsonProperty
                Response datos = await response.Content.ReadAsAsync<Response>();
                return datos;
            }
        }
    }
}
