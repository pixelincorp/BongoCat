using System;
using UnityEngine.Networking;

namespace BongoCatMod.Modules
{
    public static class UpdateCheckerModule
    {
        private const string LatestReleaseApiUrl = "https://api.github.com/repos/pixelincorp/AUTOCAT/releases/latest";
        private const string FallbackReleaseUrl = "https://github.com/pixelincorp/AUTOCAT/releases/latest";
        private const float InitialDelaySec = 5f;
        private const float CheckIntervalSec = 300f;

        private static UnityWebRequest _activeRequest;
        private static UnityWebRequestAsyncOperation _activeOp;
        private static float _timer;
        private static bool _loggedError;

        public static bool UpdateAvailable { get; private set; }
        public static string LatestVersion { get; private set; } = string.Empty;
        public static string ReleaseUrl { get; private set; } = FallbackReleaseUrl;

        public static void Initialize()
        {
            UpdateAvailable = false;
            LatestVersion = string.Empty;
            ReleaseUrl = FallbackReleaseUrl;
            _timer = InitialDelaySec;
            _loggedError = false;
        }

        public static void Tick(float dt)
        {
            if (_activeRequest != null)
            {
                if (_activeOp != null && _activeOp.isDone)
                {
                    FinishRequest();
                }
                return;
            }

            _timer -= dt;
            if (_timer <= 0f)
            {
                _timer = CheckIntervalSec;
                StartRequest();
            }
        }

        public static void Shutdown()
        {
            DisposeActiveRequest();
        }

        private static void StartRequest()
        {
            try
            {
                _activeRequest = UnityWebRequest.Get(LatestReleaseApiUrl);
                _activeOp = _activeRequest.SendWebRequest();
            }
            catch (Exception ex)
            {
                DisposeActiveRequest();
                if (!_loggedError)
                {
                    _loggedError = true;
                    ModLogger.Error($"[UpdateChecker] Failed to start check: {ex.Message}");
                }
            }
        }

        private static void FinishRequest()
        {
            try
            {
                if (_activeRequest.result == UnityWebRequest.Result.Success && _activeRequest.responseCode == 200)
                {
                    DownloadHandler dh = _activeRequest.downloadHandler;
                    string json = dh != null ? dh.text : null;
                    if (!string.IsNullOrEmpty(json))
                    {
                        ProcessJson(json);
                    }
                }
                else if (!_loggedError)
                {
                    _loggedError = true;
                    ModLogger.Info($"[UpdateChecker] Check returned HTTP {_activeRequest.responseCode} ({_activeRequest.result}).");
                }
            }
            catch (Exception ex)
            {
                if (!_loggedError)
                {
                    _loggedError = true;
                    ModLogger.Error($"[UpdateChecker] Failed to parse response: {ex.Message}");
                }
            }
            finally
            {
                DisposeActiveRequest();
            }
        }

        private static void ProcessJson(string json)
        {
            string tag = ExtractJsonString(json, "tag_name");
            if (string.IsNullOrEmpty(tag))
            {
                return;
            }

            string remoteVer = NormalizeVersion(tag);
            string localVer = NormalizeVersion(AutocatRunner.PluginVersion);
            if (CompareVersions(remoteVer, localVer) > 0)
            {
                string url = ExtractJsonString(json, "html_url");
                if (string.IsNullOrEmpty(url))
                {
                    url = FallbackReleaseUrl;
                }

                bool wasNew = !UpdateAvailable || LatestVersion != remoteVer;
                UpdateAvailable = true;
                LatestVersion = remoteVer;
                ReleaseUrl = url;

                if (wasNew)
                {
                    ModLogger.Info($"[UpdateChecker] Update available: v{remoteVer} -> {url}");
                }
            }
            else
            {
                UpdateAvailable = false;
                LatestVersion = remoteVer;
            }
        }

        private static void DisposeActiveRequest()
        {
            if (_activeRequest != null)
            {
                try { _activeRequest.Dispose(); } catch { }
                _activeRequest = null;
            }
            _activeOp = null;
        }

        private static string ExtractJsonString(string json, string key)
        {
            string needle = "\"" + key + "\"";
            int idx = json.IndexOf(needle, StringComparison.Ordinal);
            if (idx < 0) return null;

            idx = json.IndexOf(':', idx + needle.Length);
            if (idx < 0) return null;

            idx = json.IndexOf('"', idx + 1);
            if (idx < 0) return null;

            int start = idx + 1;
            int end = start;
            while (end < json.Length)
            {
                char c = json[end];
                if (c == '\\')
                {
                    end += 2;
                    continue;
                }
                if (c == '"')
                {
                    break;
                }
                end++;
            }

            if (end >= json.Length) return null;
            return json.Substring(start, end - start).Replace("\\/", "/");
        }

        private static string NormalizeVersion(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return "0.0.0";
            string s = raw.Trim();
            if (s.StartsWith("v", StringComparison.OrdinalIgnoreCase))
            {
                s = s.Substring(1);
            }
            int dash = s.IndexOf('-');
            if (dash >= 0) s = s.Substring(0, dash);
            return s.Trim();
        }

        private static int CompareVersions(string a, string b)
        {
            int[] pa = ParseParts(a);
            int[] pb = ParseParts(b);
            for (int i = 0; i < 3; i++)
            {
                if (pa[i] != pb[i])
                {
                    return pa[i] > pb[i] ? 1 : -1;
                }
            }
            return 0;
        }

        private static int[] ParseParts(string v)
        {
            int[] parts = new int[3];
            if (string.IsNullOrEmpty(v)) return parts;
            string[] split = v.Split('.');
            for (int i = 0; i < 3 && i < split.Length; i++)
            {
                int val;
                if (int.TryParse(split[i], out val))
                {
                    parts[i] = val;
                }
            }
            return parts;
        }
    }
}

