using System;
using System.Collections;
using System.Collections.Generic;
using CareerQuest.Core;
using CareerQuest.Interviews;
using CareerQuest.Services;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace CareerQuest.UI
{
    /// <summary>
    /// CareerQuest V1.1 Interview Room (Sections 10, 11, 12, 13, 23, 24).
    /// Features opposing large student & employer NPC portraits across an unobscured office backdrop,
    /// speaker highlighting, expandable conversation history, A/B/C/Other assisted responses with
    /// editability and provenance tracking, keyboard shortcuts, and honest Live AI / Demonstration / Fallback labels.
    /// </summary>
    public class InterviewRoomController : MonoBehaviour
    {
        private struct ChatEntry
        {
            public string Speaker;
            public string Text;
            public bool IsNpc;
            public string Tag;
        }

        private Canvas _canvas;
        private InterviewStateMachine _sm;
        private CareerRole _role;

        // Top Header & Mode
        private TextMeshProUGUI _progressLabel;
        private Image _modePillBg;
        private TextMeshProUGUI _modePillText;
        private GameObject _fallbackNoticeBar;
        private TextMeshProUGUI _fallbackNoticeText;
        private TextMeshProUGUI _historyBtnLabel;

        // Opposing Conversation Stage
        private Image _playerSpeakerFrame;
        private Image _npcSpeakerFrame;
        private TextMeshProUGUI _npcAckLabel;
        private TextMeshProUGUI _followUpTag;
        private TextMeshProUGUI _questionText;

        // Assisted A/B/C/D Answer Area
        private Transform _optionsRoot;
        private readonly List<Button> _optionButtons = new List<Button>();
        private readonly List<Image> _optionBackgrounds = new List<Image>();
        private List<string> _currentOptions = new List<string>();
        private int _selectedOptionIndex = -1; // 0..2 = A/B/C, 3 = D (Custom)
        private string _selectedPresetOriginalText = string.Empty;

        private GameObject _customInputBox;
        private TMP_InputField _answerInput;
        private TextMeshProUGUI _inputHelperLabel;
        private TextMeshProUGUI _validationLabel;
        private TextMeshProUGUI _thinkingLabel;
        private Button _submitBtn;
        private Button _skipBtn;

        // Expandable Conversation History Drawer
        private GameObject _historyOverlay;
        private RectTransform _historyContent;
        private readonly List<ChatEntry> _history = new List<ChatEntry>();

        private bool _isCompact;

        public string CurrentAnswerText => _answerInput != null ? _answerInput.text : string.Empty;
        public int AssistedOptionCount => _currentOptions.Count;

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
            _isCompact = PixelUITheme.IsPortraitViewport;

            BuildUi(mgr);
            StartCoroutine(BeginInterviewRoutine(mgr));
        }

        private void Update()
        {
            // Keyboard shortcuts for A/B/C/D ONLY when the text field is NOT focused and history modal is closed
            if (_sm == null || _sm.IsSubmitting || _sm.Status != "in_progress") return;
            if (_historyOverlay != null && _historyOverlay.activeSelf) return;
            if (_answerInput != null && _answerInput.isFocused) return;

            var kb = Keyboard.current;
            if (kb == null || _currentOptions.Count == 0) return;

            if (kb.digit1Key.wasPressedThisFrame || kb.aKey.wasPressedThisFrame) SelectOption(0);
            else if (kb.digit2Key.wasPressedThisFrame || kb.bKey.wasPressedThisFrame) SelectOption(1);
            else if (kb.digit3Key.wasPressedThisFrame || kb.cKey.wasPressedThisFrame) SelectOption(2);
            else if (kb.digit4Key.wasPressedThisFrame || kb.dKey.wasPressedThisFrame) SelectOption(3);
        }

        private void BuildUi(GuestSessionManager mgr)
        {
            _canvas = PixelUITheme.CreateResponsiveCanvas("InterviewRoomCanvas", sortOrder: 15);

            // Bright crisp pixel-art office backdrop
            var roomBg = new GameObject("RoomBackdrop", typeof(RectTransform));
            roomBg.transform.SetParent(_canvas.transform, false);
            var bgImg = roomBg.AddComponent<Image>();
            if (PixelUITheme.Catalog?.interviewRoomBg != null)
            {
                bgImg.sprite = PixelUITheme.Catalog.interviewRoomBg;
                bgImg.preserveAspect = false;
                bgImg.color = Color.white;
            }
            else
            {
                bgImg.color = PixelUITheme.Cream;
            }
            PixelUITheme.Stretch(bgImg.rectTransform);

            // Soft translucent lower panel backdrop so the top conversation stage stays bright & unobscured
            var lowerTint = PixelUITheme.CreateSolidBox(_canvas.transform, "LowerBackdrop", new Color(0.078f, 0.141f, 0.188f, 0.86f));
            var ltRt = lowerTint.rectTransform;
            ltRt.anchorMin = new Vector2(0f, 0f);
            ltRt.anchorMax = new Vector2(1f, _isCompact ? 0.64f : 0.56f);
            ltRt.offsetMin = Vector2.zero;
            ltRt.offsetMax = Vector2.zero;

            var root = new GameObject("InterviewRoot", typeof(RectTransform));
            root.transform.SetParent(_canvas.transform, false);
            PixelUITheme.Stretch(root.GetComponent<RectTransform>(), _isCompact ? 10f : 22f, 12f, _isCompact ? 10f : 22f, 10f);
            PixelUITheme.AddVerticalLayout(root, 8f, 0);

            // 1. Clean Top Header Bar
            var header = PixelUITheme.CreatePanel(root.transform, "HeaderBar", dark: true);
            var hle = header.gameObject.AddComponent<LayoutElement>();
            hle.minHeight = 56f;
            hle.preferredHeight = 56f;
            PixelUITheme.AddHorizontalLayout(header.gameObject, 8f, 8, TextAnchor.MiddleLeft);

            PixelUITheme.CreateIcon(header.transform, "RoleIcon", PixelUITheme.Catalog?.GetRoleIcon(_role.id), 34f);

            var roleTag = PixelUITheme.CreateSolidBox(header.transform, "RoleBadge", PixelUITheme.Hex(_role.accentHex));
            var rtle = roleTag.gameObject.AddComponent<LayoutElement>();
            rtle.minWidth = _isCompact ? 98f : 175f;
            rtle.preferredWidth = _isCompact ? 112f : 190f;
            rtle.minHeight = 34f;
            var rtLbl = PixelUITheme.CreateLabel(roleTag.transform, "Txt", _role.name.ToUpperInvariant(), _isCompact ? 10.5f : 13f, PixelUITheme.TextLight, FontStyles.Bold, TextAlignmentOptions.Center);
            PixelUITheme.Stretch(rtLbl.rectTransform, 4, 2, 4, 2);

            if (!_isCompact)
            {
                var npcLbl = PixelUITheme.CreateLabel(header.transform, "NpcName", $"{_role.npc.name} · {_role.npc.company}", 14f, PixelUITheme.CreamHi);
                npcLbl.textWrappingMode = TextWrappingModes.NoWrap;
                npcLbl.overflowMode = TextOverflowModes.Ellipsis;
                npcLbl.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
            }
            else
            {
                var spacer = new GameObject("Spacer", typeof(RectTransform));
                spacer.transform.SetParent(header.transform, false);
                spacer.AddComponent<LayoutElement>().flexibleWidth = 1f;
            }

            _progressLabel = PixelUITheme.CreateLabel(header.transform, "Progress", "Question 1 of 7", _isCompact ? 13f : 16f, PixelUITheme.Gold, FontStyles.Bold, TextAlignmentOptions.Right);
            _progressLabel.textWrappingMode = TextWrappingModes.NoWrap;
            _progressLabel.gameObject.AddComponent<LayoutElement>().minWidth = _isCompact ? 98f : 138f;

            // Consistent Mode Pill (Live AI / Demonstration / Fallback) — compact width prevents mid-word wrapping on 390px mobile
            _modePillBg = PixelUITheme.CreateStatusPill(header.transform, "ModePill", _sm.GetDisplayModeLabel(), PixelUITheme.Teal, minWidth: _isCompact ? 112f : 124f, minHeight: 32f);
            _modePillText = _modePillBg.GetComponentInChildren<TextMeshProUGUI>();
            if (_isCompact && _modePillText != null)
            {
                _modePillText.fontSize = 11.5f;
                _modePillText.textWrappingMode = TextWrappingModes.NoWrap;
            }

            var histBtn = PixelUITheme.CreateButton(header.transform, "HistoryBtn", "History (0)", ToggleHistoryDrawer, "dark", 36f, _isCompact ? 12f : 13f);
            histBtn.gameObject.AddComponent<LayoutElement>().minWidth = _isCompact ? 92f : 104f;
            _historyBtnLabel = histBtn.GetComponentInChildren<TextMeshProUGUI>();
            if (_historyBtnLabel != null) _historyBtnLabel.textWrappingMode = TextWrappingModes.NoWrap;

            var leaveBtn = PixelUITheme.CreateButton(header.transform, "LeaveBtn", "Leave", ConfirmCancel, "cream", 36f, _isCompact ? 12.5f : 13f);
            leaveBtn.gameObject.AddComponent<LayoutElement>().minWidth = _isCompact ? 76f : 84f;
            var leaveTxt = leaveBtn.GetComponentInChildren<TextMeshProUGUI>();
            if (leaveTxt != null) leaveTxt.textWrappingMode = TextWrappingModes.NoWrap;

            // Concise Fallback Notice Bar (hidden unless Live AI fails)
            var fbBar = PixelUITheme.CreateSolidBox(root.transform, "FallbackBanner", PixelUITheme.Wood);
            fbBar.gameObject.AddComponent<LayoutElement>().minHeight = 32f;
            _fallbackNoticeText = PixelUITheme.CreateLabel(fbBar.transform, "Txt", "Live AI is unavailable. Continue in practice mode.", 14f, PixelUITheme.TextLight, FontStyles.Bold, TextAlignmentOptions.Center);
            PixelUITheme.Stretch(_fallbackNoticeText.rectTransform, 8, 2, 8, 2);
            _fallbackNoticeBar = fbBar.gameObject;
            _fallbackNoticeBar.SetActive(false);

            // 2. Two-Person Face-to-Face Conversation Stage (Student Left <-> Question Card <-> Employer Right)
            var stage = new GameObject("ConversationStage", typeof(RectTransform));
            stage.transform.SetParent(root.transform, false);
            var stLe = stage.AddComponent<LayoutElement>();
            stLe.minHeight = _isCompact ? 170f : 162f;
            stLe.preferredHeight = _isCompact ? 185f : 168f;
            stLe.flexibleHeight = 0f;
            PixelUITheme.AddHorizontalLayout(stage, _isCompact ? 8f : 14f, 4, TextAnchor.MiddleCenter);

            float portraitSize = _isCompact ? 76f : 104f;

            // Left Character: Student (You) facing RIGHT
            _playerSpeakerFrame = BuildSpeakerCard(
                stage.transform,
                "StudentSide",
                PixelUITheme.Catalog?.interviewPlayerRight ?? PixelUITheme.Catalog?.portraitPlayer,
                "You",
                "Student",
                portraitSize,
                isNpc: false
            );

            // Center: Prominent Current Question Dialogue Panel (compact vertical footprint so all A/B/C/D options fit below!)
            var qPanel = PixelUITheme.CreatePanel(stage.transform, "QuestionSpeechPanel", dark: false);
            var qLe = qPanel.gameObject.AddComponent<LayoutElement>();
            qLe.flexibleWidth = 1f;
            qLe.minHeight = _isCompact ? 156f : 152f;
            qLe.preferredHeight = _isCompact ? 172f : 158f;
            PixelUITheme.AddVerticalLayout(qPanel.gameObject, 5f, 12);

            _npcAckLabel = PixelUITheme.CreateLabel(qPanel.transform, "AckLine", "", 13f, PixelUITheme.Teal, FontStyles.Italic);
            _npcAckLabel.gameObject.SetActive(false);

            _followUpTag = PixelUITheme.CreateLabel(qPanel.transform, "FollowUpTag", "FOLLOW-UP QUESTION", 12f, PixelUITheme.Wood, FontStyles.Bold);
            _followUpTag.gameObject.SetActive(false);

            _questionText = PixelUITheme.CreateLabel(
                qPanel.transform,
                "CurrentQuestion",
                "Starting practice interview...",
                _isCompact ? 16f : 18f,
                PixelUITheme.Navy,
                FontStyles.Bold
            );
            _questionText.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            // Right Character: Employer NPC facing LEFT
            _npcSpeakerFrame = BuildSpeakerCard(
                stage.transform,
                "InterviewerSide",
                PixelUITheme.Catalog?.GetLargeInterviewPortrait(_role.id),
                _role.npc.name,
                _role.npc.title,
                portraitSize,
                isNpc: true
            );

            // 3. Answer Selection & Custom Response Panel (All A/B/C/D options visible on desktop without scrolling!)
            var answerPanel = PixelUITheme.CreatePanel(root.transform, "AnswerPanel", dark: false);
            answerPanel.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;
            PixelUITheme.AddVerticalLayout(answerPanel.gameObject, 6f, 10);

            var (optScroll, optContent) = PixelUITheme.CreateScrollView(answerPanel.transform, "AnswerScroll", 5f, 3);
            optScroll.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;
            _optionsRoot = optContent;

            // Editable response text area (always available for editing selected A/B/C or writing custom D)
            _customInputBox = new GameObject("ResponseComposer", typeof(RectTransform));
            _customInputBox.transform.SetParent(answerPanel.transform, false);
            PixelUITheme.AddVerticalLayout(_customInputBox, 4f, 0);

            _inputHelperLabel = PixelUITheme.CreateLabel(_customInputBox.transform, "Helper",
                "Select an approach above (or edit it below), or choose D to write your own answer:",
                13f, PixelUITheme.TextMuted);

            _answerInput = PixelUITheme.CreateMultilineInputField(
                _customInputBox.transform,
                "AnswerInput",
                "Type your own response here, or click A, B, or C above to start from an approach...",
                mgr.Config.maxAnswerCharacters
            );
            _answerInput.gameObject.AddComponent<LayoutElement>().minHeight = _isCompact ? 76f : 62f;
            _answerInput.onValueChanged.AddListener(_ =>
            {
                HideValidation();
                if (!string.IsNullOrWhiteSpace(_answerInput.text))
                {
                    SetSpeakerHighlight(playerSpeaking: true);
                }
            });

            _validationLabel = PixelUITheme.CreateLabel(_customInputBox.transform, "ValidationText", "", 13f, PixelUITheme.Danger, FontStyles.Bold);
            _validationLabel.gameObject.SetActive(false);

            // 4. Bottom Action Bar (Thinking status + Skip Question + Submit Answer)
            var actionRow = new GameObject("ActionBar", typeof(RectTransform));
            actionRow.transform.SetParent(answerPanel.transform, false);
            PixelUITheme.AddHorizontalLayout(actionRow, 10f, 0, TextAnchor.MiddleRight);

            _thinkingLabel = PixelUITheme.CreateLabel(actionRow.transform, "ThinkingLabel",
                "Shortcuts: [A/B/C/D] pick · Fictional practice simulation",
                13f, PixelUITheme.TextMuted);
            _thinkingLabel.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            _skipBtn = PixelUITheme.CreateButton(actionRow.transform, "SkipBtn", "Skip Question", OnSkipClicked, "cream", PixelUITheme.MinTouchHeight, 15f);
            _skipBtn.gameObject.AddComponent<LayoutElement>().minWidth = _isCompact ? 128f : 150f;

            _submitBtn = PixelUITheme.CreateButton(actionRow.transform, "SubmitBtn", "Submit Answer", OnSubmitClicked, "teal", PixelUITheme.MinTouchHeight, 16f);
            _submitBtn.gameObject.AddComponent<LayoutElement>().minWidth = _isCompact ? 148f : 175f;

            BuildHistoryDrawer();
            SetSpeakerHighlight(playerSpeaking: false);
        }

        private Image BuildSpeakerCard(
            Transform parent,
            string name,
            Sprite portrait,
            string displayName,
            string subtitle,
            float imgSize,
            bool isNpc)
        {
            var card = PixelUITheme.CreateSolidBox(parent, name, PixelUITheme.Navy);
            var cle = card.gameObject.AddComponent<LayoutElement>();
            float cardW = imgSize + 18f;
            cle.minWidth = cardW;
            cle.preferredWidth = cardW;
            cle.flexibleWidth = 0f;
            PixelUITheme.AddVerticalLayout(card.gameObject, 4f, 8);

            PixelUITheme.CreateIcon(card.transform, "Portrait", portrait, imgSize);
            PixelUITheme.CreateLabel(card.transform, "Name", displayName, _isCompact ? 12f : 14f, PixelUITheme.CreamHi, FontStyles.Bold, TextAlignmentOptions.Center);
            if (!_isCompact)
            {
                var sub = PixelUITheme.CreateLabel(card.transform, "Role", subtitle, 11f, isNpc ? PixelUITheme.Mint : PixelUITheme.Gold, FontStyles.Normal, TextAlignmentOptions.Center);
                sub.textWrappingMode = TextWrappingModes.NoWrap;
                sub.overflowMode = TextOverflowModes.Ellipsis;
            }
            return card;
        }

        private void SetSpeakerHighlight(bool playerSpeaking)
        {
            if (_playerSpeakerFrame != null)
            {
                _playerSpeakerFrame.color = playerSpeaking ? PixelUITheme.Teal : PixelUITheme.Navy;
            }
            if (_npcSpeakerFrame != null)
            {
                _npcSpeakerFrame.color = playerSpeaking ? PixelUITheme.Navy : PixelUITheme.Hex(_role.accentHex);
            }
        }

        private void BuildHistoryDrawer()
        {
            var overlay = PixelUITheme.CreateSolidBox(_canvas.transform, "HistoryOverlay", PixelUITheme.Overlay).gameObject;
            PixelUITheme.Stretch(overlay.GetComponent<RectTransform>());

            var card = PixelUITheme.CreatePanel(overlay.transform, "HistoryCard", dark: false);
            var crt = card.rectTransform;
            crt.anchorMin = new Vector2(0.5f, 0.5f);
            crt.anchorMax = new Vector2(0.5f, 0.5f);
            crt.sizeDelta = PixelUITheme.FitModalSize(700f, 520f);
            PixelUITheme.AddVerticalLayout(card.gameObject, 10f, 18);

            var hdr = PixelUITheme.CreateSolidBox(card.transform, "Hdr", PixelUITheme.Navy);
            hdr.gameObject.AddComponent<LayoutElement>().minHeight = 46f;
            var hTxt = PixelUITheme.CreateLabel(hdr.transform, "Txt", "CONVERSATION HISTORY", 18f, PixelUITheme.CreamHi, FontStyles.Bold, TextAlignmentOptions.Center);
            PixelUITheme.Stretch(hTxt.rectTransform, 8, 2, 8, 2);

            var (scroll, content) = PixelUITheme.CreateScrollView(card.transform, "HistoryScroll", 8f, 6);
            scroll.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;
            _historyContent = content;

            PixelUITheme.CreateButton(card.transform, "CloseHistBtn", "Close History", () => _historyOverlay.SetActive(false), "teal", PixelUITheme.MinTouchHeight);

            _historyOverlay = overlay;
            _historyOverlay.SetActive(false);
        }

        public void ToggleHistoryDrawer()
        {
            if (_historyOverlay == null) return;
            bool next = !_historyOverlay.activeSelf;
            if (next) RefreshHistoryDrawer();
            _historyOverlay.SetActive(next);
        }

        private void RefreshHistoryDrawer()
        {
            if (_historyContent == null) return;
            foreach (Transform child in _historyContent) Destroy(child.gameObject);

            if (_history.Count == 0)
            {
                PixelUITheme.CreateLabel(_historyContent, "Empty", "No messages recorded yet.", 14f, PixelUITheme.TextMuted);
                return;
            }

            foreach (var entry in _history)
            {
                var row = PixelUITheme.CreateSolidBox(
                    _historyContent,
                    "Entry",
                    entry.IsNpc ? PixelUITheme.CreamHi : PixelUITheme.SelectedBg
                );
                PixelUITheme.AddVerticalLayout(row.gameObject, 2f, 10);
                string speakerHeader = string.IsNullOrEmpty(entry.Tag) ? entry.Speaker : $"{entry.Speaker} ({entry.Tag})";
                PixelUITheme.CreateLabel(row.transform, "Spk", speakerHeader, 13f, entry.IsNpc ? PixelUITheme.Teal : PixelUITheme.Navy, FontStyles.Bold);
                PixelUITheme.CreateLabel(row.transform, "Msg", entry.Text, 14f, PixelUITheme.TextDark, FontStyles.Normal, TextAlignmentOptions.Left, allowRichText: false);
            }
        }

        private void RecordHistory(string speaker, string text, bool isNpc, string tag = "")
        {
            if (string.IsNullOrWhiteSpace(text)) return;
            _history.Add(new ChatEntry { Speaker = speaker, Text = text, IsNpc = isNpc, Tag = tag });
            if (_historyBtnLabel != null)
            {
                _historyBtnLabel.text = $"History ({_history.Count})";
            }
        }

        private IEnumerator BeginInterviewRoutine(GuestSessionManager mgr)
        {
            SetControlsInteractable(false, "Interviewer is thinking...");
            var bank = mgr.Content.GetInterviewBank(_role.id);
            RecordHistory(_role.npc.name, bank.openingDialogue, isNpc: true, tag: "Welcome");
            ShowAck(bank.openingDialogue);

            int seq = _sm.ActiveSequenceToken;

            if (mgr.Settings.preferDemoMode)
            {
                _sm.BeginNew(mgr.ActiveSession.sessionId, _role.id, preferDemo: true);
                _sm.SyncFromBackendStart(
                    "demo_" + Guid.NewGuid().ToString("N").Substring(0, 10),
                    "demo",
                    "Demonstration",
                    _sm.CurrentQuestion
                );
                UpdateModeUi("demo", showFallbackBanner: false);
                RefreshQuestionAndOptions();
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

            bool ok = false;
            StartInterviewResDto res = null;

            yield return mgr.ApiClient.StartInterview(req, (success, data, code, error) =>
            {
                ok = success;
                res = data;
            });

            if (seq != _sm.ActiveSequenceToken) yield break;

            if (ok && res != null && res.currentQuestion != null)
            {
                _sm.SyncFromBackendStart(res.interviewId, res.providerMode, res.providerNotice, res.currentQuestion);
                UpdateModeUi(res.providerMode, showFallbackBanner: res.providerMode == "fallback");
            }
            else
            {
                _sm.ActivateOfflineFallback("offline");
                UpdateModeUi("fallback", showFallbackBanner: true);
            }

            RefreshQuestionAndOptions();
            SetControlsInteractable(true);
        }

        private void RefreshQuestionAndOptions()
        {
            var q = _sm.CurrentQuestion;
            if (q == null) return;

            _progressLabel.text = $"Question {q.mainQuestionIndex} of {q.totalMainQuestions}";
            _questionText.text = q.prompt;
            _followUpTag.gameObject.SetActive(q.isFollowUp);
            if (q.isFollowUp)
            {
                _followUpTag.text = $"FOLLOW-UP ({q.followUpCountUsed} of {q.maxFollowUps})";
            }

            RecordHistory(_role.npc.name, q.prompt, isNpc: true, tag: q.isFollowUp ? $"Q{q.mainQuestionIndex} Follow-up" : $"Question {q.mainQuestionIndex}");
            SetSpeakerHighlight(playerSpeaking: false);

            // Rebuild assisted A, B, C, and D options cleanly
            foreach (Transform child in _optionsRoot) Destroy(child.gameObject);
            _optionButtons.Clear();
            _optionBackgrounds.Clear();
            _currentOptions = _sm.GetCurrentAssistedOptions();
            _selectedOptionIndex = -1;
            _selectedPresetOriginalText = string.Empty;
            _answerInput.text = string.Empty;

            if (_currentOptions.Count > 0)
            {
                string[] letters = { "A", "B", "C" };
                for (int i = 0; i < _currentOptions.Count && i < 3; i++)
                {
                    int captured = i;
                    AddOptionCard(letters[i], _currentOptions[i], () => SelectOption(captured));
                }
                AddOptionCard("D", "Other — Write my own answer", () => SelectOption(3));
                _inputHelperLabel.text = "Pick A, B, or C to preview and edit an approach, or pick D to write your own:";
            }
            else
            {
                // Dynamic Live AI follow-up -> free-text response directly (no unrelated canned choices!)
                _selectedOptionIndex = 3;
                _inputHelperLabel.text = "Adaptive follow-up — write your response in your own words:";
            }
        }

        private void AddOptionCard(string letter, string bodyText, Action onClick)
        {
            var cardImg = PixelUITheme.CreateSolidBox(_optionsRoot, "Option_" + letter, PixelUITheme.CreamHi);
            var cle = cardImg.gameObject.AddComponent<LayoutElement>();
            cle.minHeight = _isCompact ? PixelUITheme.MinTouchHeight : 42f;
            PixelUITheme.AddHorizontalLayout(cardImg.gameObject, 10f, 6, TextAnchor.MiddleLeft);

            // Letter badge
            var badge = PixelUITheme.CreateSolidBox(cardImg.transform, "Letter", PixelUITheme.Navy);
            var ble = badge.gameObject.AddComponent<LayoutElement>();
            ble.minWidth = 34f;
            ble.preferredWidth = 34f;
            ble.minHeight = 32f;
            ble.preferredHeight = 32f;
            ble.flexibleWidth = 0f;
            var bTxt = PixelUITheme.CreateLabel(badge.transform, "L", letter, 15f, PixelUITheme.CreamHi, FontStyles.Bold, TextAlignmentOptions.Center);
            PixelUITheme.Stretch(bTxt.rectTransform, 2, 2, 2, 2);

            var lbl = PixelUITheme.CreateLabel(cardImg.transform, "Text", bodyText, _isCompact ? 14f : 15f, PixelUITheme.TextDark);
            lbl.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            var btn = cardImg.gameObject.AddComponent<Button>();
            btn.targetGraphic = cardImg;
            btn.onClick.AddListener(() =>
            {
                GuestSessionManager.Instance?.Audio?.PlaySfx("sfx_ui_click", 0.65f);
                onClick?.Invoke();
            });

            _optionButtons.Add(btn);
            _optionBackgrounds.Add(cardImg);
        }

        public void SelectOption(int index)
        {
            if (index < 0 || index >= _optionBackgrounds.Count) return;
            _selectedOptionIndex = index;
            HideValidation();

            for (int i = 0; i < _optionBackgrounds.Count; i++)
            {
                _optionBackgrounds[i].color = i == index ? PixelUITheme.SelectedBg : PixelUITheme.CreamHi;
            }

            if (index < _currentOptions.Count)
            {
                _selectedPresetOriginalText = _currentOptions[index];
                _answerInput.text = _selectedPresetOriginalText;
                _inputHelperLabel.text = "Selected approach loaded below — you can edit it or press Submit Answer:";
            }
            else
            {
                _selectedPresetOriginalText = string.Empty;
                _answerInput.text = string.Empty;
                _inputHelperLabel.text = "Write your own response below, then press Submit Answer:";
                _answerInput.ActivateInputField();
            }

            SetSpeakerHighlight(playerSpeaking: true);
        }

        private string ResolveAnswerSource(string finalSanitizedText)
        {
            if (_selectedOptionIndex >= 0 && _selectedOptionIndex < _currentOptions.Count && !string.IsNullOrEmpty(_selectedPresetOriginalText))
            {
                return string.Equals(finalSanitizedText.Trim(), _selectedPresetOriginalText.Trim(), StringComparison.Ordinal)
                    ? "preset"
                    : "preset_edited";
            }
            return "custom";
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
            string source = ResolveAnswerSource(answer);
            string tag = source == "preset" ? "Suggested Approach" : (source == "preset_edited" ? "Edited Approach" : "Custom Answer");

            RecordHistory("You", answer, isNpc: false, tag: tag);
            _answerInput.text = string.Empty;
            SetSpeakerHighlight(playerSpeaking: true);
            StartCoroutine(SubmitAnswerRoutine(answer, source));
        }

        private IEnumerator SubmitAnswerRoutine(string answer, string answerSource)
        {
            SetControlsInteractable(false, "Interviewer is thinking...");
            var mgr = GuestSessionManager.Instance;
            int seq = _sm.ActiveSequenceToken;
            string reqId = "ans_" + Guid.NewGuid().ToString("N").Substring(0, 10);

            if (_sm.IsUsingOfflineFallback || mgr.Settings.preferDemoMode)
            {
                yield return new WaitForSecondsRealtime(mgr.Settings.reducedMotion ? 0.04f : 0.22f);
                if (seq != _sm.ActiveSequenceToken) yield break;

                var localOut = _sm.SubmitAnswerLocally(answer, reqId, answerSource);
                HandleStepCompleted(localOut.InterviewerAck, localOut.ProviderMode, localOut.IsCompleted, localOut.Result);
                yield break;
            }

            var dto = new SubmitAnswerReqDto
            {
                sessionId = mgr.ActiveSession.sessionId,
                questionId = _sm.CurrentQuestion.questionId,
                answerText = answer,
                requestId = reqId,
                answerSource = answerSource
            };

            bool ok = false;
            InterviewStepResDto res = null;

            yield return mgr.ApiClient.SubmitAnswer(_sm.InterviewId, dto, (success, data, code, error) =>
            {
                ok = success;
                res = data;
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
                    res.result,
                    answerSource
                );
                HandleStepCompleted(res.interviewerAck, res.providerMode, res.isCompleted, res.result);
            }
            else
            {
                _sm.ActivateOfflineFallback("offline");
                var localOut = _sm.SubmitAnswerLocally(answer, reqId, answerSource);
                HandleStepCompleted(localOut.InterviewerAck, "fallback", localOut.IsCompleted, localOut.Result);
            }
        }

        private void OnSkipClicked()
        {
            if (!_sm.TryLockSubmission()) return;
            HideValidation();
            _answerInput.text = string.Empty;
            RecordHistory("You", "Skipped this question.", isNpc: false, tag: "Skipped");
            StartCoroutine(SkipRoutine());
        }

        private IEnumerator SkipRoutine()
        {
            SetControlsInteractable(false, "Moving to next question...");
            var mgr = GuestSessionManager.Instance;
            int seq = _sm.ActiveSequenceToken;
            string reqId = "skip_" + Guid.NewGuid().ToString("N").Substring(0, 10);

            if (_sm.IsUsingOfflineFallback || mgr.Settings.preferDemoMode)
            {
                yield return new WaitForSecondsRealtime(0.08f);
                if (seq != _sm.ActiveSequenceToken) yield break;

                var localOut = _sm.SkipQuestionLocally(reqId);
                HandleStepCompleted(localOut.InterviewerAck, localOut.ProviderMode, localOut.IsCompleted, localOut.Result);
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
                    res.result,
                    "custom"
                );
                HandleStepCompleted(res.interviewerAck, res.providerMode, res.isCompleted, res.result);
            }
            else
            {
                _sm.ActivateOfflineFallback("offline");
                var localOut = _sm.SkipQuestionLocally(reqId);
                HandleStepCompleted(localOut.InterviewerAck, "fallback", localOut.IsCompleted, localOut.Result);
            }
        }

        private void HandleStepCompleted(string ack, string providerMode, bool isCompleted, InterviewAssessmentResult result)
        {
            var mgr = GuestSessionManager.Instance;
            mgr?.Audio?.PlaySfx("sfx_dialogue_blip", 0.65f);
            ShowAck(ack);
            RecordHistory(_role.npc.name, ack, isNpc: true);
            UpdateModeUi(providerMode, showFallbackBanner: providerMode == "fallback");

            if (isCompleted && result != null)
            {
                _sm.UnlockSubmission();
                mgr.RecordCompletedAssessment(result);
                StartCoroutine(TransitionToResultsRoutine());
                return;
            }

            RefreshQuestionAndOptions();
            _sm.UnlockSubmission();
            SetControlsInteractable(true);
        }

        private IEnumerator TransitionToResultsRoutine()
        {
            SetControlsInteractable(false, "Preparing your results...");
            _questionText.text = "Interview complete! Reviewing the skills your answers showed...";
            _followUpTag.gameObject.SetActive(false);
            yield return new WaitForSecondsRealtime(0.55f);
            GuestSessionManager.Instance?.NavigateTo(SceneNames.ResultsView);
        }

        private void ConfirmCancel()
        {
            CareerQuestModals.ShowConfirmDialog(
                _canvas.transform,
                "Leave Interview?",
                "Leaving now will discard this active interview and return you to the lobby without completion rewards.",
                "Leave Interview",
                "Stay",
                onConfirm: () =>
                {
                    var mgr = GuestSessionManager.Instance;
                    string iid = _sm.InterviewId;
                    bool online = !_sm.IsUsingOfflineFallback;
                    _sm.Cancel();
                    if (online && mgr != null && !string.IsNullOrEmpty(iid) && !iid.StartsWith("local_") && !iid.StartsWith("demo_"))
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
                }
            );
        }

        private void ShowAck(string text)
        {
            if (_npcAckLabel == null) return;
            _npcAckLabel.text = text;
            _npcAckLabel.gameObject.SetActive(!string.IsNullOrWhiteSpace(text));
        }

        private void UpdateModeUi(string mode, bool showFallbackBanner)
        {
            if (_modePillText != null)
            {
                _modePillText.text = mode switch
                {
                    "gemini" => "Live AI",
                    "demo" => "Demonstration",
                    _ => "Fallback"
                };
            }
            if (_modePillBg != null)
            {
                _modePillBg.color = mode == "gemini"
                    ? PixelUITheme.Teal
                    : (mode == "fallback" ? PixelUITheme.Wood : PixelUITheme.NavyMid);
            }
            if (_fallbackNoticeBar != null)
            {
                _fallbackNoticeBar.SetActive(showFallbackBanner);
            }
        }

        private void SetControlsInteractable(bool active, string statusOverride = null)
        {
            if (_submitBtn != null) _submitBtn.interactable = active;
            if (_skipBtn != null) _skipBtn.interactable = active;
            if (_answerInput != null) _answerInput.interactable = active;
            foreach (var b in _optionButtons)
            {
                if (b != null) b.interactable = active;
            }
            if (_thinkingLabel != null)
            {
                _thinkingLabel.text = !string.IsNullOrEmpty(statusOverride)
                    ? statusOverride
                    : (_isCompact ? "Tap A/B/C/D · Practice mode" : "Shortcuts: [A/B/C/D] select · Fictional practice simulation");
            }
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
