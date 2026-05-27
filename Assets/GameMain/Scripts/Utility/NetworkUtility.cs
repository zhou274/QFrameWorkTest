using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Codely.Newtonsoft.Json;
using QFramework.Main;
using UnityEngine;

namespace QFramework.Utility
{
    public interface INetworkUtility: IUtility
    {
        Task<NetworkResponse<T>> PostAsync<T>(string url, object body, string token = null);
        Task<NetworkResponse<T>> GetAsync<T>(string url, string token = null);
    }

    public class NetworkUtility : INetworkUtility
    {
        public async Task<NetworkResponse<T>> PostAsync<T>(string url, object body, string token = null)
        {
            try
            {
                using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
                if (!string.IsNullOrEmpty(token))
                    http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var json = JsonConvert.SerializeObject(body);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await http.PostAsync(url, content);
                var responseJson = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                    return NetworkResponse<T>.Ok(JsonConvert.DeserializeObject<T>(responseJson), (int)response.StatusCode);

                var err = JsonConvert.DeserializeObject<ErrorResult>(responseJson);
                return NetworkResponse<T>.Fail(err?.error ?? responseJson, (int)response.StatusCode);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[Network] POST failed: {ex.Message}");
                return NetworkResponse<T>.Fail(ex.Message);
            }
        }

        public async Task<NetworkResponse<T>> GetAsync<T>(string url, string token = null)
        {
            try
            {
                using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
                if (!string.IsNullOrEmpty(token))
                    http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var response = await http.GetAsync(url);
                var json = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                    return NetworkResponse<T>.Ok(JsonConvert.DeserializeObject<T>(json), (int)response.StatusCode);

                var err = JsonConvert.DeserializeObject<ErrorResult>(json);
                return NetworkResponse<T>.Fail(err?.error ?? json, (int)response.StatusCode);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[Network] GET failed: {ex.Message}");
                return NetworkResponse<T>.Fail(ex.Message);
            }
        }
    }
}
