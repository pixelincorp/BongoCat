using System;

namespace UnityEngine.Networking
{
    public class DownloadHandler : IDisposable
    {
        public string text => null;
        public void Dispose() { }
    }

    public class UnityWebRequestAsyncOperation : AsyncOperation
    {
        public UnityWebRequest webRequest => null;
    }

    public class UnityWebRequest : IDisposable
    {
        public enum Result
        {
            InProgress = 0,
            Success = 1,
            ConnectionError = 2,
            ProtocolError = 3,
            DataProcessingError = 4
        }

        public Result result => Result.InProgress;
        public long responseCode => 0;
        public bool isDone => false;
        public DownloadHandler downloadHandler { get; set; }

        public static UnityWebRequest Get(string uri) => null;
        public UnityWebRequestAsyncOperation SendWebRequest() => null;
        public void Dispose() { }
    }
}

