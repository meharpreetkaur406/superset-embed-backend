using System.Text;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Net;

namespace SupersetBackend.Services
{
    public class SupersetService
    {
        private readonly HttpClient _http;

        private const string SUPERSET_URL = "http://192.168.127.113:8088";
        private const string USERNAME = "admin";
        private const string PASSWORD = "rbh";

        public SupersetService(HttpClient http)
        {
            _http = http;
        }

        public async Task<dynamic> GetLoginData()
        {
            // Login
            var loginPayload = new
            {
                username = USERNAME,
                password = PASSWORD,
                provider = "db",
                refresh = true
            };

            var loginRes = await _http.PostAsync(
                $"{SUPERSET_URL}/api/v1/security/login",
                new StringContent(JsonConvert.SerializeObject(loginPayload), Encoding.UTF8, "application/json")
            );

            var loginJson = await loginRes.Content.ReadAsStringAsync();
            dynamic loginData = JsonConvert.DeserializeObject(loginJson);

            return loginData;
        }

        public async Task<string> GetCSRFToken(string accessToken)
        {
            var csrfReq = new HttpRequestMessage(HttpMethod.Get,
                $"{SUPERSET_URL}/api/v1/security/csrf_token/");

            csrfReq.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", accessToken);

            var csrfRes = await _http.SendAsync(csrfReq);
            Console.WriteLine("Cookies stored:");
            var csrfJson = await csrfRes.Content.ReadAsStringAsync();

            dynamic csrfData = JsonConvert.DeserializeObject(csrfJson);
            string csrfToken = csrfData.result;

            return csrfToken;
        }

        public async Task<string> GetGuestToken()
        {
            // Get the access token
            dynamic loginData = await GetLoginData();

            if (loginData == null || loginData.access_token == null)
            {
                throw new Exception("Superset login failed: access_token missing");
            }

            string accessToken = loginData.access_token;
            Console.WriteLine("access token : "+ accessToken);

            string csrfToken = await GetCSRFToken(accessToken);

            // Guest Token
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", accessToken);
            
            _http.DefaultRequestHeaders.Add("X-CSRFToken", csrfToken);
            _http.DefaultRequestHeaders.Add("Referer", SUPERSET_URL);

            var guestPayload = new
            {   
                user = new
                {
                    username = "admin"
                },
                resources = new[] {
                    new { type = "dashboard", id = "533b8b78-95be-4a5e-8e56-c53ad863e3d4" }
                },
                rls = new object[] { }
            };

            var guestRes = await _http.PostAsync(
                $"{SUPERSET_URL}/api/v1/security/guest_token/",
                new StringContent(JsonConvert.SerializeObject(guestPayload), Encoding.UTF8, "application/json")
            );

            var guestJson = await guestRes.Content.ReadAsStringAsync();
            dynamic guestData = JsonConvert.DeserializeObject(guestJson);

            return guestData.token;
        }

        // public async Task<dynamic> GetMyDetailsFromSuperset()
        // {
        //     dynamic loginData = await GetLoginData();

        //     if (loginData?.access_token == null)
        //         throw new Exception("Login failed");

        //     Console.WriteLine("-------login data:" + loginData);

        //     string accessToken = loginData.access_token;
        //     string csrfToken = await GetCSRFToken(accessToken);

        //     var request = new HttpRequestMessage(
        //         HttpMethod.Get,
        //         $"{SUPERSET_URL}/api/v1/me"
        //     );

        //     Console.WriteLine("access token : "+ accessToken);
        //     Console.WriteLine("csrf token: "+ csrfToken);

        //     request.Headers.Authorization =
        //         new AuthenticationHeaderValue("Bearer", accessToken);

        //     request.Headers.Add("X-CSRFToken", csrfToken);

        //     Console.WriteLine("----------request url with headers: " + request);


        //     var response = await _http.SendAsync(request);
        //     Console.WriteLine("----------response: " + response);
        //     var json = await response.Content.ReadAsStringAsync();

        //     Console.WriteLine("----------json" + json);

        //     if (!response.IsSuccessStatusCode)
        //     {
        //         throw new Exception($"Dashboard fetch failed: {json}");
        //     }

        //     dynamic dashboardData = JsonConvert.DeserializeObject(json);

        //     return dashboardData;
        // }

        // public async void CreateDatasetInSuperset()
        // {
        //     // var datasetPayload = new
        //     // {   
        //     //     database: 2,
        //     //     sql: @"SELECT * FROM common_db_object"
        //     // };

        //     await _http.PostAsync(
        //         $"{SUPERSET_URL}/api/v1/dataset",
        //         new StringContent(JsonConvert.SerializeObject(datasetPayload), Encoding.UTF8, "application/json")
        //     );
        // }

        public async Task<string> GetEmbeddedId()
        {   
            Console.WriteLine("---------------inside the get embed id service function");
            dynamic loginData = await GetLoginData();

            if (loginData?.access_token == null)
                throw new Exception("Login failed");

            Console.WriteLine("-------login data:" + loginData);

            string accessToken = loginData.access_token;

            Console.WriteLine("-----------access token: "+ accessToken);

            var request = new HttpRequestMessage(
                HttpMethod.Get,
                $"{SUPERSET_URL}/api/v1/dashboard/1/embedded"
            );

            Console.WriteLine("----------request url: " + request);
            string guestToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJ1c2VyIjp7InVzZXJuYW1lIjoiYWRtaW4ifSwicmVzb3VyY2VzIjpbeyJ0eXBlIjoiZGFzaGJvYXJkIiwiaWQiOiI1MzNiOGI3OC05NWJlLTRhNWUtOGU1Ni1jNTNhZDg2M2UzZDQifV0sInJsc19ydWxlcyI6W10sImlhdCI6MTc3MTkzNTE2OC4yOTQ4MDIyLCJleHAiOjE3NzE5MzU0NjguMjk0ODAyMiwiYXVkIjoiaHR0cDovLzAuMC4wLjA6ODA4MC8iLCJ0eXBlIjoiZ3Vlc3QifQ.OsU-flbvMPVouCgjHzWrTx9pI5jeLKQQtU56MWVYuk4";

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", accessToken);

            Console.WriteLine("----------request url with headers: " + request);


            var response = await _http.SendAsync(request);
            Console.WriteLine("----------response: " + response);
            var json = await response.Content.ReadAsStringAsync();

            Console.WriteLine("----------json" + json);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Dashboard fetch failed: {json}");
            }

            dynamic dashboardData = JsonConvert.DeserializeObject(json);
            Console.WriteLine("-----------------------dashboardDataa: "+ dashboardData);

            Console.WriteLine("-----------------------embedded id: " + dashboardData.result.uuid);

            return dashboardData.result.uuid;
        }
    }
}