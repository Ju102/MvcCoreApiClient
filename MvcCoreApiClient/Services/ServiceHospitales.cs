using MvcCoreApiClient.Models;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace MvcCoreApiClient.Services
{
    public class ServiceHospitales
    {
        private string ApiUrl { get; set; }

        // Necesitamos indicar el tipo de datos que vamos a leer
        private MediaTypeWithQualityHeaderValue header;

        public ServiceHospitales(IConfiguration configuration)
        {

            this.ApiUrl = configuration.GetValue<string>("ApiUrls:ApiHospitales");
            this.header = new MediaTypeWithQualityHeaderValue("application/json");
        }

        public async Task<List<Hospital>> GetHospitalesAsync()
        {
            // Se utilizan la clase HttpClient para las peticiones.
            using (HttpClient client = new HttpClient())
            {
                string request = "api/hospitales/";

                // Indicamos el host.
                client.BaseAddress = new Uri(this.ApiUrl);

                // Indicamos los datos que vamos a consumir. Limpiamos las cabeceras por norma.
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(this.header);

                // Realizamos la petición y capturamos una respuesta.
                HttpResponseMessage response = await client.GetAsync(request);

                // En la respuesta se tiene la clave si se quiere personalizar errores.
                // response.StatusCode => con esto se puede personalizar el error.
                if (response.IsSuccessStatusCode)
                {
                    // Se recupera el contenido en JSON.
                    string json = await response.Content.ReadAsStringAsync();

                    // Mediante Newtonsoft, se deserializa.
                    List<Hospital> hospitales = JsonConvert.DeserializeObject<List<Hospital>>(json);
                    return hospitales;
                }
                else
                {
                    return null;
                }
            }
        }

        public async Task<Hospital> FindHospitalAsync(int idHospital)
        {
            using (HttpClient client = new HttpClient())
            {
                string request = "api/hospitales/" + idHospital;

                client.BaseAddress = new Uri(this.ApiUrl);
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(this.header);

                HttpResponseMessage response = await client.GetAsync(request);

                if (response.IsSuccessStatusCode)
                {
                    // Si las propiedades del model y del json se llaman igual, no es necesario decorar con [JsonProperty] ni utilizar JsonConvert
                    //string json = await response.Content.ReadAsStringAsync();

                    //Hospital hospital = JsonConvert.DeserializeObject<Hospital>(json);
                    //return hospital;
                    Hospital hospital = await response.Content.ReadAsAsync<Hospital>();
                    return hospital;
                }
                else
                {
                    return null;
                }
            }
        }
    }
}
