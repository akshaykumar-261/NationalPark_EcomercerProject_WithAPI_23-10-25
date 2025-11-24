using NationalPark_WithAPI_GUI.Repostary.IRepostary;
using Newtonsoft.Json;
using System.Text;

namespace NationalPark_WithAPI_GUI.Repostary
{
    public class Repostary<T> : IRepostary<T> where T : class
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public Repostary(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<bool> CreateAsync(string url, T objToCreate)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, url);
            if (objToCreate != null)
            {
                request.Content = new StringContent(
                    JsonConvert.SerializeObject(objToCreate),
                    Encoding.UTF8,
                    "application/json"
                );
            }

            var client = _httpClientFactory.CreateClient();
            HttpResponseMessage httpResponse = await client.SendAsync(request);
            return httpResponse.StatusCode == System.Net.HttpStatusCode.Created;
        }

        public async Task<bool> DeleteAsync(string url, int id)
        {
            var request = new HttpRequestMessage(HttpMethod.Delete, $"{url}/{id}");
            var client = _httpClientFactory.CreateClient();
            HttpResponseMessage httpResponse = await client.SendAsync(request);
            return httpResponse.StatusCode == System.Net.HttpStatusCode.OK;
        }

        public async Task<IEnumerable<T>> GetAllAsync(string url)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            var client = _httpClientFactory.CreateClient();
            HttpResponseMessage httpResponse = await client.SendAsync(request);

            if (httpResponse.StatusCode == System.Net.HttpStatusCode.OK)
            {
                string jsonString = await httpResponse.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<IEnumerable<T>>(jsonString);
            }
            return null;
        }

        public async Task<T> GetAsync(string url, int id)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{url}/{id}");
            var client = _httpClientFactory.CreateClient();
            HttpResponseMessage httpResponse = await client.SendAsync(request);

            if (httpResponse.StatusCode == System.Net.HttpStatusCode.OK)
            {
                string jsonString = await httpResponse.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<T>(jsonString);
            }
            return null;
        }

        public async Task<bool> UpdateAsync(string url, T objToUpdate)
        {
            var request = new HttpRequestMessage(HttpMethod.Put, url);
            if (objToUpdate != null)
            {
                request.Content = new StringContent(
                    JsonConvert.SerializeObject(objToUpdate),
                    Encoding.UTF8,
                    "application/json"
                );
            }

            var client = _httpClientFactory.CreateClient();
            HttpResponseMessage httpResponse = await client.SendAsync(request);
            return httpResponse.StatusCode == System.Net.HttpStatusCode.NoContent;
        }
    }
}
