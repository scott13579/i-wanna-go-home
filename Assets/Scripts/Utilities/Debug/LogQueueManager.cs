using System.Collections.Concurrent;
using UnityEngine;

namespace Utilities.Debug
{
    public static class LogQueueManager
    {
        // 어떤 스레드에서도 안전하게 메시지를 추가할 수 있는 ConcurrentQueue 사용
        private static ConcurrentQueue<(LogType type, string message)> _logMessages = new ConcurrentQueue<(LogType type, string message)>();

        /// <summary>
        /// 백그라운드 스레드 또는 메인 스레드에서 안전하게 일반 메시지를 기록합니다.
        /// 실제 출력은 FlushMessages() 호출 시 메인 스레드에서 이루어집니다.
        /// </summary>
        public static void LogBackgroundMessage(string message, string context = "")
        {
            _logMessages.Enqueue((LogType.Log, FormatMessage(message, context)));
        }

        /// <summary>
        /// 백그라운드 스레드 또는 메인 스레드에서 안전하게 경고 메시지를 기록합니다.
        /// 실제 출력은 FlushMessages() 호출 시 메인 스레드에서 이루어집니다.
        /// </summary>
        public static void LogBackgroundWarning(string message, string context = "")
        {
            _logMessages.Enqueue((LogType.Warning, FormatMessage(message, context)));
        }

        /// <summary>
        /// 백그라운드 스레드 또는 메인 스레드에서 안전하게 오류 메시지를 기록합니다.
        /// 실제 출력은 FlushMessages() 호출 시 메인 스레드에서 이루어집니다.
        /// </summary>
        public static void LogBackgroundError(string message, string context = "")
        {
            _logMessages.Enqueue((LogType.Error, FormatMessage(message, context)));
        }
    
        // 필요하다면 Assert, Exception 등 다른 로그 타입도 추가 가능

        /// <summary>
        /// 백그라운드 메시지에 컨텍스트 정보 (예: 출처)를 포함하여 형식을 지정합니다.
        /// </summary>
        private static string FormatMessage(string message, string context)
        {
            if (!string.IsNullOrEmpty(context))
            {
                return $"[{context}] {message}";
            }
            return message;
        }

        /// <summary>
        /// 큐에 쌓인 모든 메시지를 메인 스레드에서 실제 Debug.Log 함수를 사용하여 출력합니다.
        /// 이 메서드는 반드시 메인 스레드에서 호출되어야 합니다.
        /// </summary>
        public static void FlushMessages()
        {
            while (_logMessages.TryDequeue(out var logEntry))
            {
                // 메인 스레드에서 Debug.Log 함수 호출
                switch (logEntry.type)
                {
                    case LogType.Error:
                        UnityEngine.Debug.LogError(logEntry.message);
                        break;
                    case LogType.Warning:
                        UnityEngine.Debug.LogWarning(logEntry.message);
                        break;
                    case LogType.Log:
                    case LogType.Assert: // 현재 Assert 메시지는 Log 타입으로 저장됨
                    case LogType.Exception: // 현재 Exception 메시지는 Log 타입으로 저장됨
                    default:
                        UnityEngine.Debug.Log(logEntry.message);
                        break;
                }
            }
        }
    }
}