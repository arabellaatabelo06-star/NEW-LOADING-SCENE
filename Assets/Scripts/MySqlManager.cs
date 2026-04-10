using UnityEngine;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine.Networking;

public static class MySqlManager
{
    private static readonly string REGISTER_USER_URL = "http://localhost/UnitySaranganiBackend/GetInfoUser.php";
    private static readonly string LOGIN_USER_URL = "http://localhost/UnitySaranganiBackend/LoginInfoUser.php";

    public static async Task<bool> RegisterUser(string email, string password, string username)
    {
        return await SendPostRequest(REGISTER_USER_URL, new Dictionary<string, string>()
        {
            { "email", email },
            { "username", username },
            { "password", password }
        });
    }

    public static async Task<bool> LoginUser(string email, string password)
    {
        return await SendPostRequest(LOGIN_USER_URL, new Dictionary<string, string>()
        {
            { "email", email },
            { "password", password }
        });
    }

    private static async Task<bool> SendPostRequest(string url, Dictionary<string, string> data)
    {
        using (UnityWebRequest request = UnityWebRequest.Post(url, data))
        {
            var operation = request.SendWebRequest();

            while (!operation.isDone)
                await Task.Yield();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Request failed: " + request.error);
                Debug.LogError("URL: " + url);
                return false;
            }

            string response = request.downloadHandler.text;
            string cleanResponse = response.Trim();

            Debug.Log("Raw server response: [" + response + "]");
            Debug.Log("Clean server response: [" + cleanResponse + "]");

            return cleanResponse.Equals("success", System.StringComparison.OrdinalIgnoreCase);
        }
    }
}