using System;
using System.Text;
using System.Threading.Tasks;
using Codely.Newtonsoft.Json;
using QFramework.Main;
using UnityEngine;
using UnityEngine.Networking;

namespace QFramework.Utility
{
    public interface INetworkUtility : IUtility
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
                var json = JsonConvert.SerializeObject(body);
                var rawData = Encoding.UTF8.GetBytes(json);

                using var request = new UnityWebRequest(url, "POST");
                request.uploadHandler = new UploadHandlerRaw(rawData);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");
                if (!string.IsNullOrEmpty(token))
                    request.SetRequestHeader("Authorization", $"Bearer {token}");

                await request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                    return NetworkResponse<T>.Ok(
                        JsonConvert.DeserializeObject<T>(request.downloadHandler.text),
                        (int)request.responseCode);

                var err = JsonConvert.DeserializeObject<ErrorResult>(request.downloadHandler.text);
                return NetworkResponse<T>.Fail(
                    err?.error ?? request.error, (int)request.responseCode);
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
                using var request = UnityWebRequest.Get(url);
                if (!string.IsNullOrEmpty(token))
                    request.SetRequestHeader("Authorization", $"Bearer {token}");

                await request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                    return NetworkResponse<T>.Ok(
                        JsonConvert.DeserializeObject<T>(request.downloadHandler.text),
                        (int)request.responseCode);

                var err = JsonConvert.DeserializeObject<ErrorResult>(request.downloadHandler.text);
                return NetworkResponse<T>.Fail(
                    err?.error ?? request.error, (int)request.responseCode);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[Network] GET failed: {ex.Message}");
                return NetworkResponse<T>.Fail(ex.Message);
            }
        }
    }
}
