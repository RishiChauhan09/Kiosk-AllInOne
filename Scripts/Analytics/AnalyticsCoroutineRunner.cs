using System;
using System.Collections;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace Arcadelx.Analytics
{
    public class AnalyticsCoroutineRunner : MonoBehaviour
    {
        private const string AnalyticsUrl =
            "https://main.arcadelx.games/api/v1/analytics/event";


        public static string kioskId;

        public void LogEvent(AnalyticsData data)
        {
            StartCoroutine(LogEventCoroutine(data));
        }

        private IEnumerator LogEventCoroutine(AnalyticsData data)
        {
            data.device_id = GetKioskId();
            string jsonData = JsonUtility.ToJson(data);
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);

            using (UnityWebRequest request = new UnityWebRequest(AnalyticsUrl, "POST"))
            {
                request.uploadHandler = new UploadHandlerRaw(bodyRaw);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");
                request.timeout = 15;

                yield return request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    Debug.Log("Analytics sent successfully: " + request.downloadHandler.text);
                }
                else
                {
                    Debug.LogWarning("Analytics upload failed: " + request.error);
                    Debug.LogWarning("Server response: " + request.downloadHandler.text);
                }
            }
        }

        [Serializable]
        private class KioskConfig
        {
            public string server_url;
            public string device_id;
            public string games_dir;
            public int heartbeat_interval_sec;
            public string os_version;
            public string build_version;
            public string agent_version;
        }

        public static string GetKioskId()
        {
            // if(testing) return "ADLX-2026-A008";
#if UNITY_EDITOR
            return "ADLX-2026-A011";
#endif
            if (kioskId != null)
            {
                return kioskId;
            }
            if (File.Exists(configPath))
            {
                string json = File.ReadAllText(configPath);
                KioskConfig config = JsonUtility.FromJson<KioskConfig>(json);

                kioskId = config.device_id;

                Debug.Log($"Kiosk ID: {kioskId}");
            }
            else
            {
                Debug.LogError($"Config file not found: {configPath}");
            }
            return kioskId;
        }

        public static string configPath = "/home/nilee/kiosk/agent/config.json";
    }
}

