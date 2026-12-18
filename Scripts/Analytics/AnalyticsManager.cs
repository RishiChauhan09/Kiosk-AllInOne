using System;
using System.Reflection;
using UnityEngine;

// To call :- AnalyticsManager.LogEvent(GameAnalyticsEvent.LauncherStarted);

namespace Arcadelx.Analytics
{
    public static class AnalyticsManager
    {
        private static AnalyticsCoroutineRunner runner;

        private static void Initialize()
        {
            if (runner != null)
                return;

            GameObject obj = new GameObject("[AnalyticsManager]");
            UnityEngine.Object.DontDestroyOnLoad(obj);
            runner = obj.AddComponent<AnalyticsCoroutineRunner>();
        }

        public static void LogEvent(GameAnalyticsEvent gameAnalyticsEvent)
        {
            AnalyticsEventAttribute eventInfo = gameAnalyticsEvent.GetInfo();

            if (eventInfo == null)
            {
                Debug.LogWarning($"Analytics metadata missing for {gameAnalyticsEvent}");
                return;
            }

            Initialize();

            AnalyticsData data = new AnalyticsData
            {
                category = eventInfo.Category.ToString(),
                game_id = Application.productName,
                timestamp = DateTime.UtcNow.ToString("o"),
                error_code = gameAnalyticsEvent.ToString()
            };

            Debug.Log($"Analytics: {data.category} | {gameAnalyticsEvent} | {eventInfo.Message}");

            runner.LogEvent(data);
        }
    }

    [Serializable]
    public class AnalyticsData
    {
        public string device_id;
        public string category;
        public string game_id;
        public string timestamp;
        public string error_code;
    }

    public enum AnalyticsCategory
    {
        Catelog,
        Python,
        Payment,
        Game
    }

    public enum GameAnalyticsEvent
    {
        //--------------------Catelog----------------------------
        [AnalyticsEvent(AnalyticsCategory.Catelog, "Launcher started")]
        LauncherStarted,



        //------------------------Python---------------------------
        [AnalyticsEvent(AnalyticsCategory.Python, "Python disconnected")]
        PythonDisconnected,

        [AnalyticsEvent(AnalyticsCategory.Python, "Python connection failed")]
        PythonConnectionFailed,



        //--------------Payment-------------------------
        [AnalyticsEvent(AnalyticsCategory.Payment, "Payment initiated")]
        PaymentInitiated,

        [AnalyticsEvent(AnalyticsCategory.Payment, "Payment cancelled")]
        PaymentCancelled,

        [AnalyticsEvent(AnalyticsCategory.Payment, "Payment successful")]
        PaymentMade,

        

        //----------------------Game--------------------------
        [AnalyticsEvent(AnalyticsCategory.Game, "Game started")]
        GameStarted,

        [AnalyticsEvent(AnalyticsCategory.Game, "Game ended")]
        GameEnded,
        [AnalyticsEvent(AnalyticsCategory.Game, "Game Replayed")]
        GameReplayed,

    }

    [AttributeUsage(AttributeTargets.Field)]
    public class AnalyticsEventAttribute : Attribute
    {
        public AnalyticsCategory Category { get; }
        public string Message { get; }

        public AnalyticsEventAttribute(AnalyticsCategory category, string message)
        {
            Category = category;
            Message = message;
        }
    }

    public static class AnalyticsEventExtensions
    {
        public static AnalyticsEventAttribute GetInfo(this GameAnalyticsEvent code)
        {
            FieldInfo field = typeof(GameAnalyticsEvent).GetField(code.ToString());

            if (field == null)
                return null;

            return Attribute.GetCustomAttribute(field, typeof(AnalyticsEventAttribute)) as AnalyticsEventAttribute;
        }
    }
}
