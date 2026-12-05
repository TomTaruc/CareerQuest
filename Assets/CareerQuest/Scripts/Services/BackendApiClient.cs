using System;
using System.Collections;
using System.Text;
using CareerQuest.Core;
using UnityEngine;
using UnityEngine.Networking;

namespace CareerQuest.Services
{
    [Serializable]
    public class StartInterviewReqDto
    {
        public string sessionId;
        public string careerId;
        public string requestId;
        public string preferredMode;
    }

    [Serializable]
    public class StartInterviewResDto
    {
        public string interviewId;
        public string sessionId;
        public string originalRoleId;
        public string careerName;
        public string npcName;
        public string npcCompany;
        public string openingDialogue;
        public string disclaimer;
        public string status;
        public string providerMode;
        public string providerNotice;
        public QuestionPayload currentQuestion;
    }

    [Serializable]
    public class SubmitAnswerReqDto
    {
        public string sessionId;
        public string questionId;
        public string answerText;
        public string requestId;
        public string answerSource = "custom";
    }

    [Serializable]
    public class SkipQuestionReqDto
    {
        public string sessionId;
        public string questionId;
        public string requestId;
    }

    [Serializable]
    public class LifecycleReqDto
    {
        public string sessionId;
        public string requestId;
    }

    [Serializable]
    public class InterviewStepResDto
    {
        public string interviewId;
        public string sessionId;
        public string status;
        public string providerMode;
        public string providerNotice;
        public string interviewerAck;
        public string recordedResponseId;
        public bool isCompleted;
        public QuestionPayload nextQuestion;
        public InterviewAssessmentResult result;
        public bool idempotentReplay;
    }

    [Serializable]
    public class HealthResDto
    {
        public string status;
        public string configuredProvider;
        public string activeProvider;
        public bool geminiConfigured;
        public string geminiModel;
        public int careersLoaded;
    }

    /// <summary>
    /// UnityWebRequest client for CareerQuest's FastAPI backend.
    /// Never holds or sends any AI API keys from the client.
    /// </summary>
    public class BackendApiClient
    {
        public string BaseUrl { get; set; }
        public int TimeoutSeconds { get; set; }

        public BackendApiClient(string baseUrl, int timeoutSeconds = 12)
        {
            BaseUrl = (baseUrl ?? "http://127.0.0.1:8000").TrimEnd('/');
            TimeoutSeconds = Mathf.Clamp(timeoutSeconds, 3, 30);
        }

        public IEnumerator GetHealth(Action<bool, HealthResDto, string> callback)
        {
            using (var req = UnityWebRequest.Get($"{BaseUrl}/api/v1/health"))
            {
                req.timeout = TimeoutSeconds;
                yield return req.SendWebRequest();
                if (req.result == UnityWebRequest.Result.Success && req.responseCode == 200)
                {
                    try
                    {
                        var dto = JsonUtility.FromJson<HealthResDto>(req.downloadHandler.text);
                        callback?.Invoke(true, dto, null);
                    }
                    catch (Exception ex)
                    {
                        callback?.Invoke(false, null, $"Malformed health response: {ex.Message}");
                    }
                }
                else
                {
                    callback?.Invoke(false, null, req.error ?? $"HTTP {req.responseCode}");
                }
            }
        }

        public IEnumerator StartInterview(
            StartInterviewReqDto payload,
            Action<bool, StartInterviewResDto, long, string> callback)
        {
            yield return PostJson("/api/v1/interviews/start", payload.sessionId, payload, callback);
        }

        public IEnumerator SubmitAnswer(
            string interviewId,
            SubmitAnswerReqDto payload,
            Action<bool, InterviewStepResDto, long, string> callback)
        {
            yield return PostJson($"/api/v1/interviews/{interviewId}/answer", payload.sessionId, payload, callback);
        }

        public IEnumerator SkipQuestion(
            string interviewId,
            SkipQuestionReqDto payload,
            Action<bool, InterviewStepResDto, long, string> callback)
        {
            yield return PostJson($"/api/v1/interviews/{interviewId}/skip", payload.sessionId, payload, callback);
        }

        public IEnumerator CancelInterview(
            string interviewId,
            LifecycleReqDto payload,
            Action<bool, string, long, string> callback)
        {
            string url = $"{BaseUrl}/api/v1/interviews/{interviewId}/cancel";
            byte[] body = Encoding.UTF8.GetBytes(JsonUtility.ToJson(payload));
            using (var req = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST))
            {
                req.uploadHandler = new UploadHandlerRaw(body);
                req.downloadHandler = new DownloadHandlerBuffer();
                req.SetRequestHeader("Content-Type", "application/json");
                req.SetRequestHeader("X-Session-Id", payload.sessionId ?? "");
                req.timeout = TimeoutSeconds;

                yield return req.SendWebRequest();
                bool ok = req.result == UnityWebRequest.Result.Success && req.responseCode >= 200 && req.responseCode < 300;
                callback?.Invoke(ok, req.downloadHandler?.text, req.responseCode, req.error);
            }
        }

        private IEnumerator PostJson<TReq, TRes>(
            string path,
            string sessionId,
            TReq payload,
            Action<bool, TRes, long, string> callback) where TRes : class
        {
            string url = BaseUrl + path;
            string json = JsonUtility.ToJson(payload);
            byte[] bytes = Encoding.UTF8.GetBytes(json);

            using (var req = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST))
            {
                req.uploadHandler = new UploadHandlerRaw(bytes);
                req.downloadHandler = new DownloadHandlerBuffer();
                req.SetRequestHeader("Content-Type", "application/json");
                if (!string.IsNullOrEmpty(sessionId))
                {
                    req.SetRequestHeader("X-Session-Id", sessionId);
                }
                req.timeout = TimeoutSeconds;

                yield return req.SendWebRequest();

                if (req.result == UnityWebRequest.Result.Success && req.responseCode >= 200 && req.responseCode < 300)
                {
                    try
                    {
                        TRes parsed = JsonUtility.FromJson<TRes>(req.downloadHandler.text);
                        callback?.Invoke(parsed != null, parsed, req.responseCode, parsed == null ? "Empty response" : null);
                    }
                    catch (Exception ex)
                    {
                        callback?.Invoke(false, null, req.responseCode, $"Invalid JSON: {ex.Message}");
                    }
                }
                else
                {
                    string errText = !string.IsNullOrEmpty(req.downloadHandler?.text)
                        ? req.downloadHandler.text
                        : req.error;
                    callback?.Invoke(false, null, req.responseCode, errText);
                }
            }
        }
    }
}
