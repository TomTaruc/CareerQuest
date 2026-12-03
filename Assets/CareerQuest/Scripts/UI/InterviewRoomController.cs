using System;
using System.Collections;
using CareerQuest.Core;
using CareerQuest.Interviews;
using CareerQuest.Services;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CareerQuest.UI
{
    /// <summary>
    /// Controls the pixel-art Interview Room scene (Presentation p.1 & p.4).
    /// Connects to the FastAPI backend when available and falls back seamlessly to
    /// deterministic local practice mode while preserving every submitted answer.
    /// </summary>
    public class InterviewRoomController : MonoBehaviour
    {
        private Canvas _canvas;
        private InterviewStateMachine _sm;
        private CareerRole _role;

        private TextMeshProUGUI _progressLabel;
        private TextMeshProUGUI _modeBannerLabel;
        private Image _modeBannerBg;
        private TextMeshProUGUI _questionText;
        private TextMeshProUGUI _followUpBadge;
        private TextMeshProUGUI _validationLabel;
        private TMP_InputField _answerInput;
        private Button _submitBtn;
        private Button _skipBtn;
        private Button _cancelBtn;
        private RectTransform _transcriptContent;
        private ScrollRect _transcriptScroll;

        private void Start()
        {
            var mgr = GuestSessionManager.EnsureExists();
            string careerId = string.IsNullOrEmpty(mgr.ActiveSession.originalRoleId)
                ? "software_developer"
                : mgr.ActiveSession.originalRoleId;

            _role = mgr.Content.GetCareer(careerId) ?? mgr.Content.GetAllCareersOrdered()[0];
            _sm = new InterviewStateMachine(
                mgr.Content,
                mgr.AssessmentEngine,
                mgr.Config.maxAnswerCharacters,
                mgr.Config.maxFollowUpsPerInterview
            );
            _sm.BeginNew(mgr.ActiveSession.sessionId, _role.id, mgr.Settings.preferDemoMode);

            BuildUi(mgr);
            StartCoroutine(BeginInterviewRoutine(mgr));
        }

        private void BuildUi(GuestSessionManager mgr)
        {
            _canvas = PixelUITheme.CreateResponsiveCanvas("InterviewRoomCanvas", sortOrder: 15);

            // Top visual backdrop reproducing Group 2 Presentation p.1 interview room
            var roomBg = new GameObject("RoomBackdrop", typeof(RectTransform));
            roomBg.transform.SetParent(_canvas.transform, false);
            var bgImg = roomBg.AddComponent<Image>();
            if (PixelUITheme.Catalog?.interviewRoomBg != null)
            {
                bgImg.sprite = PixelUITheme.Catalog.interviewRoomBg;
                bgImg.preserveAspect = false;
            }
            else
            {
                bgImg.color = PixelUITheme.Cream;
            }
            PixelUITheme.Stretch(bgImg.rectTransform);

            // Subtle translucent navy tint ONLY over the lower dialogue/input area so seated NPCs stay bright!
            var lowerTint = PixelUITheme.CreateSolidBox(_canvas.transform, "LowerTint", new Color(0.078f, 0.141f, 0.188f, 0.80f));
            var ltRt = lowerTint.rectTransform;
            ltRt.anchorMin = new Vector2(0f, 0f);
            ltRt.anchorMax = new Vector2(1f, 0.52f);
            ltRt.offsetMin = Vector2.zero;
            ltRt.offsetMax = Vector2.zero;

            // Main vertical layout container
            var root = new GameObject("InterviewRoot", typeof(RectTransform));
            root.transform.SetParent(_canvas.transform, false);
            PixelUITheme.Stretch(root.GetComponent<RectTransform>(), 24f, 14f, 24f, 14f);
            PixelUITheme.AddVerticalLayout(root, 8f, 0);

            // 1. Top dark-navy Room Header bar
            var header = PixelUITheme.CreatePanel(root.transform, "RoomHeader", dark: true);
            var hle = header.gameObject.AddComponent<LayoutElement>();
            hle.minHeight = 64f;
            hle.preferredHeight = 64f;
            PixelUITheme.AddHorizontalLayout(header.gameObject, 12f, 8, TextAnchor.MiddleLeft);

            var portraitGo = new GameObject("NpcPortrait", typeof(RectTransform));
            portraitGo.transform.SetParent(header.transform, false);
            var pImg = portraitGo.AddComponent<Image>();
            pImg.sprite = PixelUITheme.Catalog?.GetPortraitForCareer(_role.id);
            pImg.preserveAspect = true;
            var ple = portraitGo.AddComponent<LayoutElement>();
            ple.minWidth = 46f;
            ple.minHeight = 46f;
            ple.preferredWidth = 46f;
            ple.preferredHeight = 46f;
            ple.flexibleWidth = 0f;
            ple.flexibleHeight = 0f;

            var roleBadge = PixelUITheme.CreateSolidBox(header.transform, "RoleTag", PixelUITheme.Hex(_role.accentHex));
            var rble = roleBadge.gameObject.AddComponent<LayoutElement>();
            rble.minWidth = 135f;
            rble.preferredWidth = 165f;
            rble.minHeight = 36f;
            var rbTxt = PixelUITheme.CreateLabel(roleBadge.transform, "Txt", _role.name.ToUpperInvariant(), 12f, PixelUITheme.TextLight, FontStyles.Bold, TextAlignmentOptions.Center);
            PixelUITheme.Stretch(rbTxt.rectTransform, 6, 2, 6, 2);

            var npcInfo = PixelUITheme.CreateLabel(header.transform, "NpcInfo",
                $"{_role.npc.name} • {_role.npc.company}",
                14f, PixelUITheme.CreamHi);
            npcInfo.textWrappingMode = TextWrappingModes.NoWrap;
            npcInfo.overflowMode = TextOverflowModes.Ellipsis;
            npcInfo.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            _progressLabel = PixelUITheme.CreateLabel(header.transform, "Progress", "Question 1 / 7", 16f, PixelUITheme.Gold, FontStyles.Bold, TextAlignmentOptions.Right);
            _progressLabel.gameObject.AddComponent<LayoutElement>().minWidth = 140f;

            _cancelBtn = PixelUITheme.CreateButton(header.transform, "CancelBtn", "Leave Room", ConfirmCancel, "cream", 36f, 14f);
            _cancelBtn.gameObject.AddComponent<LayoutElement>().minWidth = 118f;

            // 2. Honest AI Mode / Fallback Notice Banner
            _modeBannerBg = PixelUITheme.CreateSolidBox(root.transform, "ModeBanner", PixelUITheme.NavyMid);
            _modeBannerBg.gameObject.AddComponent<LayoutElement>().minHeight = 32f;
            _modeBannerLabel = PixelUITheme.CreateLabel(_modeBannerBg.transform, "ModeText",
                _sm.ProviderNotice, 13f, PixelUITheme.Mint, FontStyles.Normal, TextAlignmentOptions.Center);
            PixelUITheme.Stretch(_modeBannerLabel.rectTransform, 10, 2, 10, 2);

            // 3. Open window spacer showing the pixel-art Interview Room characters across the desk
            var roomPeek = new GameObject("RoomVisualWindow", typeof(RectTransform));
            roomPeek.transform.SetParent(root.transform, false);
            var peekLe = roomPeek.AddComponent<LayoutElement>();
            peekLe.minHeight = 160f;
            peekLe.preferredHeight = 190f;

            // 4. Transcript + Active Question Card (warm pixel-art cream panel)
            var dialoguePanel = PixelUITheme.CreatePanel(root.transform, "DialoguePanel", dark: false);
            dialoguePanel.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;
            PixelUITheme.AddVerticalLayout(dialoguePanel.gameObject, 8f, 14);

            var (_scroll, _content) = PixelUITheme.CreateScrollView(dialoguePanel.transform, "TranscriptScroll", 8f, 4);
            _transcriptScroll = _scroll;
            _transcriptContent = _content;
            _scroll.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            // Current Question highlight box
            var qBox = PixelUITheme.CreateSolidBox(dialoguePanel.transform, "CurrentQuestionBox", PixelUITheme.Navy);
            qBox.gameObject.AddComponent<LayoutElement>().minHeight = 76f;
            PixelUITheme.AddVerticalLayout(qBox.gameObject, 4f, 10);

            _followUpBadge = PixelUITheme.CreateLabel(qBox.transform, "FollowUpTag", "", 12f, PixelUITheme.Gold, FontStyles.Bold);
            _followUpBadge.gameObject.SetActive(false);

            _questionText = PixelUITheme.CreateLabel(qBox.transform, "QuestionText",
                "Preparing your practice interview...", 17f, PixelUITheme.CreamHi, FontStyles.Bold);

            // 5. Response Input + Action Buttons
            var inputRow = new GameObject("InputSection", typeof(RectTransform));
            inputRow.transform.SetParent(root.transform, false);
            PixelUITheme.AddVerticalLayout(inputRow, 6f, 0);

            _answerInput = PixelUITheme.CreateMultilineInputField(
                inputRow.transform,
                "AnswerInput",
                "Type your response in your own words (school projects or hypothetical steps are welcome)...",
                mgr.Config.maxAnswerCharacters
            );
            _answerInput.gameObject.AddComponent<LayoutElement>().minHeight = 86f;

            _validationLabel = PixelUITheme.CreateLabel(inputRow.transform, "ValidationText", "", 13f, PixelUITheme.Gold, FontStyles.Bold);
            _validationLabel.gameObject.SetActive(false);

            var actionRow = new GameObject("ActionRow", typeof(RectTransform));
            actionRow.transform.SetParent(inputRow.transform, false);
            PixelUITheme.AddHorizontalLayout(actionRow, 10f, 0, TextAnchor.MiddleRight);

            var disclaimerLbl = PixelUITheme.CreateLabel(actionRow.transform, "Disclaimer",
                "Practice simulation only — skip any question anytime.", 12f, PixelUITheme.CreamSh);
            disclaimerLbl.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            _skipBtn = PixelUITheme.CreateButton(actionRow.transform, "SkipBtn", "Skip Question", OnSkipClicked, "cream", 44f, 15f);
            _skipBtn.gameObject.AddComponent<LayoutElement>().minWidth = 150f;

            _submitBtn = PixelUITheme.CreateButton(actionRow.transform, "SubmitBtn", "Send Answer", OnSubmitClicked, "teal", 44f, 16f);
            _submitBtn.gameObject.AddComponent<LayoutElement>().minWidth = 170f;
        }

        private IEnumerator BeginInterviewRoutine(GuestSessionManager mgr)
        {
            SetControlsInteractable(false);
            var bank = mgr.Content.GetInterviewBank(_role.id);
            AppendMessage(_role.npc.name, bank.openingDialogue, isNpc: true);

            int seq = _sm.ActiveSequenceToken;

            if (mgr.Settings.preferDemoMode)
            {
                _sm.ActivateOfflineFallback("Demonstration Mode selected");
                _sm.BeginNew(mgr.ActiveSession.sessionId, _role.id, preferDemo: true);
                _sm.SyncFromBackendStart(
                    "demo_" + Guid.NewGuid().ToString("N").Substring(0, 10),
                    "demo",
                    "Demonstration Mode active: using deterministic local practice responses. No answers are sent externally.",
                    _sm.CurrentQuestion
                );
                // Mark local execution
                _sm.ActivateOfflineFallback("Demonstration Mode");
                // Keep mode label honest as "demo"
                UpdateModeBanner("demo", "Demonstration Mode active: deterministic local practice responses (no external AI calls).");
                RefreshQuestionUi();
                SetControlsInteractable(true);
                yield break;
            }

            var req = new StartInterviewReqDto
            {
                sessionId = mgr.ActiveSession.sessionId,
                careerId = _role.id,
                requestId = "start_" + Guid.NewGuid().ToString("N").Substring(0, 10),
                preferredMode = "auto"
            };

            bool done = false;
            bool ok = false;
            StartInterviewResDto res = null;
            string err = null;

            yield return mgr.ApiClient.StartInterview(req, (success, data, code, error) =>
            {
                done = true;
                ok = success;
                res = data;
                err = error;
            });

            if (!done || seq != _sm.ActiveSequenceToken) yield break;

            if (ok && res != null && res.currentQuestion != null)
            {
                _sm.SyncFromBackendStart(res.interviewId, res.providerMode, res.providerNotice, res.currentQuestion);
                UpdateModeBanner(res.providerMode, res.providerNotice);
            }
            else
            {
                _sm.ActivateOfflineFallback(string.IsNullOrEmpty(err) ? "server unreachable" : "backend offline");
                UpdateModeBanner("fallback", _sm.ProviderNotice);
            }

            RefreshQuestionUi();
            SetControlsInteractable(true);
        }

        private void OnSubmitClicked()
        {
            if (!_sm.TryLockSubmission()) return;

            var validation = _sm.ValidateAnswer(_answerInput.text);
            if (!validation.IsValid)
            {
                _sm.UnlockSubmission();
                ShowValidation(validation.ErrorMessage);
                return;
            }

            HideValidation();
            string answer = validation.SanitizedText;
            _answerInput.text = string.Empty;
            AppendMessage("You", answer, isNpc: false);
            StartCoroutine(SubmitAnswerRoutine(answer));
        }

        private IEnumerator SubmitAnswerRoutine(string answer)
        {
            SetControlsInteractable(false);
            var mgr = GuestSessionManager.Instance;
            int seq = _sm.ActiveSequenceToken;
            string reqId = "ans_" + Guid.NewGuid().ToString("N").Substring(0, 10);

            if (_sm.IsUsingOfflineFallback || mgr.Settings.preferDemoMode)
            {
                yield return new WaitForSecondsRealtime(mgr.Settings.reducedMotion ? 0.05f : 0.25f);
                if (seq != _sm.ActiveSequenceToken) yield break;

                var localOut = _sm.SubmitAnswerLocally(answer, reqId);
                HandleStepCompleted(localOut.InterviewerAck, localOut.ProviderMode, localOut.ProviderNotice, localOut.IsCompleted, localOut.Result);
                yield break;
            }

            var dto = new SubmitAnswerReqDto
            {
                sessionId = mgr.ActiveSession.sessionId,
                questionId = _sm.CurrentQuestion.questionId,
                answerText = answer,
                requestId = reqId
            };

            bool ok = false;
            InterviewStepResDto res = null;
            string err = null;

            yield return mgr.ApiClient.SubmitAnswer(_sm.InterviewId, dto, (success, data, code, error) =>
            {
                ok = success;
                res = data;
                err = error;
            });

            if (seq != _sm.ActiveSequenceToken) yield break;

            if (ok && res != null)
            {
                _sm.ApplyBackendStep(
                    answer,
                    isSkipped: false,
                    res.recordedResponseId,
                    res.providerMode,
                    res.providerNotice,
                    res.isCompleted,
                    res.nextQuestion,
                    res.result
                );
                HandleStepCompleted(res.interviewerAck, res.providerMode, res.providerNotice, res.isCompleted, res.result);
            }
            else
            {
                // Network failure mid-interview: preserve ALL progress & seamlessly continue in Fallback Mode!
                _sm.ActivateOfflineFallback("connection interrupted");
                var localOut = _sm.SubmitAnswerLocally(answer, reqId);
                HandleStepCompleted(localOut.InterviewerAck, "fallback", _sm.ProviderNotice, localOut.IsCompleted, localOut.Result);
            }
        }

        private void OnSkipClicked()
        {
            if (!_sm.TryLockSubmission()) return;
            HideValidation();
            _answerInput.text = string.Empty;
            AppendMessage("You", "[Skipped this question]", isNpc: false);
            StartCoroutine(SkipRoutine());
        }

        private IEnumerator SkipRoutine()
        {
            SetControlsInteractable(false);
            var mgr = GuestSessionManager.Instance;
            int seq = _sm.ActiveSequenceToken;
            string reqId = "skip_" + Guid.NewGuid().ToString("N").Substring(0, 10);

            if (_sm.IsUsingOfflineFallback || mgr.Settings.preferDemoMode)
            {
                yield return new WaitForSecondsRealtime(0.1f);
                if (seq != _sm.ActiveSequenceToken) yield break;

                var localOut = _sm.SkipQuestionLocally(reqId);
                HandleStepCompleted(localOut.InterviewerAck, localOut.ProviderMode, localOut.ProviderNotice, localOut.IsCompleted, localOut.Result);
                yield break;
            }

            var dto = new SkipQuestionReqDto
            {
                sessionId = mgr.ActiveSession.sessionId,
                questionId = _sm.CurrentQuestion.questionId,
                requestId = reqId
            };

            bool ok = false;
            InterviewStepResDto res = null;

            yield return mgr.ApiClient.SkipQuestion(_sm.InterviewId, dto, (success, data, code, error) =>
            {
                ok = success;
                res = data;
            });

            if (seq != _sm.ActiveSequenceToken) yield break;

            if (ok && res != null)
            {
                _sm.ApplyBackendStep(
                    "",
                    isSkipped: true,
                    res.recordedResponseId,
                    res.providerMode,
                    res.providerNotice,
                    res.isCompleted,
                    res.nextQuestion,
                    res.result
                );
                HandleStepCompleted(res.interviewerAck, res.providerMode, res.providerNotice, res.isCompleted, res.result);
            }
            else
            {
                _sm.ActivateOfflineFallback("connection interrupted");
                var localOut = _sm.SkipQuestionLocally(reqId);
                HandleStepCompleted(localOut.InterviewerAck, "fallback", _sm.ProviderNotice, localOut.IsCompleted, localOut.Result);
            }
        }

        private void HandleStepCompleted(
            string ack,
            string providerMode,
            string providerNotice,
            bool isCompleted,
            InterviewAssessmentResult result)
        {
            var mgr = GuestSessionManager.Instance;
            mgr?.Audio?.PlaySfx("sfx_dialogue_blip", 0.65f);
            AppendMessage(_role.npc.name, ack, isNpc: true);
            UpdateModeBanner(providerMode, providerNotice);

            if (isCompleted && result != null)
            {
                _sm.UnlockSubmission();
                mgr.RecordCompletedAssessment(result);
                StartCoroutine(TransitionToResultsRoutine());
                return;
            }

            RefreshQuestionUi();
            _sm.UnlockSubmission();
            SetControlsInteractable(true);
            _answerInput.ActivateInputField();
        }

        private IEnumerator TransitionToResultsRoutine()
        {
            SetControlsInteractable(false);
            _questionText.text = "Practice interview complete! Preparing your evidence-based skills snapshot...";
            _followUpBadge.gameObject.SetActive(false);
            yield return new WaitForSecondsRealtime(0.75f);
            GuestSessionManager.Instance?.NavigateTo(SceneNames.ResultsView);
        }

        private void ConfirmCancel()
        {
            CareerQuestModals.ShowConfirmDialog(
                _canvas.transform,
                "Leave Practice Interview?",
                "Your current practice interview will be cancelled safely and you will return to the Career Fair Lobby.",
                "Leave Interview",
                "Stay",
                onConfirm: () =>
                {
                    var mgr = GuestSessionManager.Instance;
                    string iid = _sm.InterviewId;
                    bool online = !_sm.IsUsingOfflineFallback;
                    _sm.Cancel();
                    if (online && mgr != null && !string.IsNullOrEmpty(iid) && !iid.StartsWith("local_"))
                    {
                        mgr.StartCoroutine(mgr.ApiClient.CancelInterview(
                            iid,
                            new LifecycleReqDto
                            {
                                sessionId = mgr.ActiveSession.sessionId,
                                requestId = "cancel_" + Guid.NewGuid().ToString("N").Substring(0, 8)
                            },
                            null
                        ));
                    }
                    mgr?.NavigateTo(SceneNames.CareerLobby);
                },
                destructive: false
            );
        }

        private void RefreshQuestionUi()
        {
            var q = _sm.CurrentQuestion;
            if (q == null) return;
            _progressLabel.text = $"Question {q.mainQuestionIndex} / {q.totalMainQuestions}";
            _questionText.text = q.prompt;

            if (q.isFollowUp)
            {
                _followUpBadge.gameObject.SetActive(true);
                _followUpBadge.text = $"ADAPTIVE FOLLOW-UP ({q.followUpCountUsed}/{q.maxFollowUps}) — does not increase question total";
            }
            else
            {
                _followUpBadge.gameObject.SetActive(false);
            }
        }

        private void UpdateModeBanner(string mode, string notice)
        {
            if (_modeBannerLabel == null) return;
            _modeBannerLabel.text = string.IsNullOrWhiteSpace(notice)
                ? $"Mode: {mode}"
                : notice;
            _modeBannerBg.color = mode == "gemini"
                ? PixelUITheme.Teal
                : (mode == "fallback" ? PixelUITheme.Wood : PixelUITheme.NavyMid);
        }

        private void AppendMessage(string speaker, string message, bool isNpc)
        {
            var row = PixelUITheme.CreateSolidBox(
                _transcriptContent,
                "Msg",
                isNpc ? PixelUITheme.CreamHi : new Color(0.84f, 0.92f, 0.90f, 1f)
            );
            PixelUITheme.AddVerticalLayout(row.gameObject, 2f, 8);
            PixelUITheme.CreateLabel(row.transform, "Speaker", speaker, 13f, isNpc ? PixelUITheme.Teal : PixelUITheme.Navy, FontStyles.Bold);
            // User-generated text ALWAYS has allowRichText = false to prevent markup injection
            PixelUITheme.CreateLabel(row.transform, "Body", message, 14f, PixelUITheme.TextDark, FontStyles.Normal, TextAlignmentOptions.Left, allowRichText: false);

            Canvas.ForceUpdateCanvases();
            if (_transcriptScroll != null)
            {
                _transcriptScroll.verticalNormalizedPosition = 0f;
            }
        }

        private void SetControlsInteractable(bool active)
        {
            if (_submitBtn != null) _submitBtn.interactable = active;
            if (_skipBtn != null) _skipBtn.interactable = active;
            if (_answerInput != null) _answerInput.interactable = active;
        }

        private void ShowValidation(string msg)
        {
            if (_validationLabel == null) return;
            _validationLabel.text = msg;
            _validationLabel.gameObject.SetActive(true);
        }

        private void HideValidation()
        {
            if (_validationLabel != null) _validationLabel.gameObject.SetActive(false);
        }
    }
}
