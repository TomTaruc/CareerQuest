using System;
using System.Collections;
using CareerQuest.Core;
using CareerQuest.Player;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CareerQuest.UI
{
    /// <summary>
    /// Restrained gameplay HUD shown during exploration scenes:
    /// XP, Badges, Objective hint, Career Journal, Settings, optional Quick Booths accessibility menu,
    /// contextual action prompt button, Badge Toast, and touch D-pad controls.
    /// </summary>
    public class PersistentHudController : MonoBehaviour
    {
        private Canvas _canvas;
        private TextMeshProUGUI _xpText;
        private TextMeshProUGUI _badgeText;
        private TextMeshProUGUI _objectiveText;
        private Button _actionPromptButton;
        private TextMeshProUGUI _actionPromptLabel;
        private GameObject _toastRoot;
        private TextMeshProUGUI _toastText;
        private Image _toastIcon;
        private GameObject _quickBoothDrawer;
        private GameObject _touchControlsRoot;

        private string _sceneName;
        private PlayerInputRouter _inputRouter;
        private Action<string> _onQuickBoothSelected;
        private Action _onModalToggledLock;
        private int _openModalCount;
        private Coroutine _toastRoutine;

        public Canvas Canvas => _canvas;

        public void BuildHud(
            string sceneName,
            PlayerInputRouter inputRouter = null,
            bool showTouchPad = false,
            bool includeQuickBooths = false,
            Action<string> onQuickBoothSelected = null,
            Action onActionButtonClicked = null)
        {
            _sceneName = sceneName;
            _inputRouter = inputRouter;
            _onQuickBoothSelected = onQuickBoothSelected;

            _canvas = PixelUITheme.CreateResponsiveCanvas("CareerQuest_HUD", sortOrder: 30);
            _canvas.transform.SetParent(transform, false);

            bool portrait = PixelUITheme.IsPortraitViewport;

            // Top bar (compact, restrained dark navy frame — adapts cleanly to desktop & mobile portrait)
            var topBar = PixelUITheme.CreatePanel(_canvas.transform, "TopHudBar", dark: true);
            var topRt = topBar.rectTransform;
            topRt.anchorMin = new Vector2(0f, 1f);
            topRt.anchorMax = new Vector2(1f, 1f);
            topRt.pivot = new Vector2(0.5f, 1f);
            topRt.sizeDelta = new Vector2(0f, portrait ? 62f : 56f);
            topRt.anchoredPosition = Vector2.zero;

            PixelUITheme.AddHorizontalLayout(topBar.gameObject, portrait ? 8f : 10f, 8, TextAnchor.MiddleLeft);

            // XP Badge
            _xpText = PixelUITheme.CreateLabel(topBar.transform, "XpText", "0 XP", 16f, PixelUITheme.Gold, FontStyles.Bold);
            _xpText.gameObject.AddComponent<LayoutElement>().minWidth = portrait ? 76f : 86f;

            // Milestone Badges count
            _badgeText = PixelUITheme.CreateLabel(topBar.transform, "BadgeText", "Badges: 0/3", 15f, PixelUITheme.Mint, FontStyles.Bold);
            _badgeText.gameObject.AddComponent<LayoutElement>().minWidth = portrait ? 104f : 112f;

            // Contextual objective (shown cleanly on landscape; spacer on narrow portrait to avoid crowding)
            _objectiveText = PixelUITheme.CreateLabel(topBar.transform, "ObjectiveText", "", 14f, PixelUITheme.CreamHi);
            var objLe = _objectiveText.gameObject.AddComponent<LayoutElement>();
            objLe.flexibleWidth = 1f;
            if (portrait)
            {
                _objectiveText.text = string.Empty;
            }

            float btnH = portrait ? 44f : 38f;
            if (includeQuickBooths)
            {
                var qbBtn = PixelUITheme.CreateButton(topBar.transform, "QuickBoothsBtn", "Offices", ToggleQuickBoothDrawer, "dark", btnH, 14f);
                qbBtn.gameObject.AddComponent<LayoutElement>().minWidth = portrait ? 88f : 96f;
            }

            var journalBtn = PixelUITheme.CreateButton(topBar.transform, "JournalBtn", "Journal", OpenJournal, "teal", btnH, 14f);
            journalBtn.gameObject.AddComponent<LayoutElement>().minWidth = portrait ? 92f : 96f;

            var settingsBtn = PixelUITheme.CreateButton(topBar.transform, "SettingsBtn", "Menu", OpenSettings, "cream", btnH, 14f);
            settingsBtn.gameObject.AddComponent<LayoutElement>().minWidth = portrait ? 80f : 84f;

            // Contextual bottom interaction button ([E] Enter Office / [E] Enter — Role)
            _actionPromptButton = PixelUITheme.CreateButton(
                _canvas.transform,
                "ActionPromptBtn",
                "[E] Interact",
                () => onActionButtonClicked?.Invoke(),
                variant: "teal",
                minHeight: portrait ? 58f : 52f,
                fontSize: portrait ? 18f : 17f
            );
            var actRt = _actionPromptButton.GetComponent<RectTransform>();
            actRt.anchorMin = new Vector2(0.5f, 0f);
            actRt.anchorMax = new Vector2(0.5f, 0f);
            actRt.pivot = new Vector2(0.5f, 0f);
            actRt.sizeDelta = new Vector2(portrait ? 340f : 330f, portrait ? 58f : 52f);
            actRt.anchoredPosition = new Vector2(0f, portrait ? 24f : 18f);
            _actionPromptLabel = _actionPromptButton.GetComponentInChildren<TextMeshProUGUI>();
            _actionPromptButton.gameObject.SetActive(false);

            // Badge unlock toast (top-right below HUD)
            BuildToast();

            // Optional Quick Booths accessibility drawer (for mobile & accessibility users)
            if (includeQuickBooths)
            {
                BuildQuickBoothDrawer();
            }

            // Optional Touch D-Pad (bottom-left for mobile / touch play)
            if (showTouchPad && _inputRouter != null)
            {
                BuildTouchDpad(sceneName == SceneNames.OfficeEntrance);
            }

            SubscribeSessionEvents();
            RefreshHud();
        }

        private void BuildToast()
        {
            var toastPanel = PixelUITheme.CreatePanel(_canvas.transform, "BadgeToast", dark: true);
            var trt = toastPanel.rectTransform;
            trt.anchorMin = new Vector2(1f, 1f);
            trt.anchorMax = new Vector2(1f, 1f);
            trt.pivot = new Vector2(1f, 1f);
            trt.sizeDelta = new Vector2(340f, 64f);
            trt.anchoredPosition = new Vector2(-16f, -66f);
            PixelUITheme.AddHorizontalLayout(toastPanel.gameObject, 10f, 10, TextAnchor.MiddleLeft);

            var icoGo = new GameObject("Icon", typeof(RectTransform));
            icoGo.transform.SetParent(toastPanel.transform, false);
            _toastIcon = icoGo.AddComponent<Image>();
            _toastIcon.preserveAspect = true;
            var ile = icoGo.AddComponent<LayoutElement>();
            ile.minWidth = 36f;
            ile.minHeight = 36f;

            _toastText = PixelUITheme.CreateLabel(toastPanel.transform, "ToastText", "", 14f, PixelUITheme.Gold, FontStyles.Bold);
            _toastText.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            _toastRoot = toastPanel.gameObject;
            _toastRoot.SetActive(false);
        }

        private void BuildQuickBoothDrawer()
        {
            var drawer = PixelUITheme.CreatePanel(_canvas.transform, "QuickBoothDrawer", dark: false);
            var drt = drawer.rectTransform;
            drt.anchorMin = new Vector2(1f, 1f);
            drt.anchorMax = new Vector2(1f, 1f);
            drt.pivot = new Vector2(1f, 1f);
            drt.sizeDelta = new Vector2(276f, 388f);
            drt.anchoredPosition = new Vector2(-14f, -64f);
            PixelUITheme.AddVerticalLayout(drawer.gameObject, 8f, 12);

            PixelUITheme.CreateLabel(drawer.transform, "QBHdr", "Jump to Career Office", 16f, PixelUITheme.Navy, FontStyles.Bold);
            var mgr = GuestSessionManager.Instance;
            if (mgr != null)
            {
                foreach (var role in mgr.Content.GetAllCareersOrdered())
                {
                    string cid = role.id;
                    PixelUITheme.CreateButton(drawer.transform, "QB_" + cid, role.name, () =>
                    {
                        _quickBoothDrawer.SetActive(false);
                        _onQuickBoothSelected?.Invoke(cid);
                    }, variant: "cream", minHeight: 44f, fontSize: 14f);
                }
                PixelUITheme.CreateButton(drawer.transform, "QB_Welcome", "Welcome Desk Guide", () =>
                {
                    _quickBoothDrawer.SetActive(false);
                    _onQuickBoothSelected?.Invoke("welcome_desk");
                }, variant: "teal", minHeight: 44f, fontSize: 14f);
            }

            _quickBoothDrawer = drawer.gameObject;
            _quickBoothDrawer.SetActive(false);
        }

        private void BuildTouchDpad(bool horizontalOnly)
        {
            var pad = new GameObject("TouchDpad", typeof(RectTransform));
            pad.transform.SetParent(_canvas.transform, false);
            var prt = pad.GetComponent<RectTransform>();
            prt.anchorMin = new Vector2(0f, 0f);
            prt.anchorMax = new Vector2(0f, 0f);
            prt.pivot = new Vector2(0f, 0f);
            prt.sizeDelta = new Vector2(138f, 138f);
            prt.anchoredPosition = new Vector2(14f, 12f);

            AddHoldDirectionButton(pad.transform, "LeftBtn", "<", new Vector2(0f, 46f), Vector2.left);
            AddHoldDirectionButton(pad.transform, "RightBtn", ">", new Vector2(92f, 46f), Vector2.right);
            if (!horizontalOnly)
            {
                AddHoldDirectionButton(pad.transform, "UpBtn", "^", new Vector2(46f, 92f), Vector2.up);
                AddHoldDirectionButton(pad.transform, "DownBtn", "v", new Vector2(46f, 0f), Vector2.down);
            }

            _touchControlsRoot = pad;
        }

        private void AddHoldDirectionButton(Transform parent, string name, string caption, Vector2 pos, Vector2 dir)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.zero;
            rt.pivot = Vector2.zero;
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(44f, 44f);

            var img = go.AddComponent<Image>();
            img.color = new Color(0.078f, 0.141f, 0.188f, 0.72f);

            var lbl = PixelUITheme.CreateLabel(go.transform, "Txt", caption, 20f, PixelUITheme.CreamHi, FontStyles.Bold, TextAlignmentOptions.Center);
            PixelUITheme.Stretch(lbl.rectTransform);

            var trig = go.AddComponent<EventTrigger>();
            var down = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
            down.callback.AddListener(_ => _inputRouter?.SetVirtualDirection(dir));
            trig.triggers.Add(down);

            var up = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp };
            up.callback.AddListener(_ => _inputRouter?.ClearVirtualDirection());
            trig.triggers.Add(up);

            var exit = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
            exit.callback.AddListener(_ => _inputRouter?.ClearVirtualDirection());
            trig.triggers.Add(exit);
        }

        public void SetActionPrompt(bool visible, string label = "")
        {
            if (_actionPromptButton == null) return;
            _actionPromptButton.gameObject.SetActive(visible);
            if (visible && _actionPromptLabel != null)
            {
                _actionPromptLabel.text = label;
            }
        }

        public void NotifyModalOpened()
        {
            _openModalCount++;
            _inputRouter?.SetInputLocked(true);
        }

        public void NotifyModalClosed()
        {
            _openModalCount = Mathf.Max(0, _openModalCount - 1);
            if (_openModalCount == 0)
            {
                _inputRouter?.SetInputLocked(false);
            }
        }

        private void ToggleQuickBoothDrawer()
        {
            if (_quickBoothDrawer != null)
            {
                _quickBoothDrawer.SetActive(!_quickBoothDrawer.activeSelf);
            }
        }

        private void OpenJournal()
        {
            NotifyModalOpened();
            CareerQuestModals.ShowCareerJournalModal(_canvas.transform, NotifyModalClosed);
        }

        private void OpenSettings()
        {
            NotifyModalOpened();
            CareerQuestModals.ShowSettingsModal(_canvas.transform, NotifyModalClosed, RefreshHud);
        }

        private void SubscribeSessionEvents()
        {
            var mgr = GuestSessionManager.Instance;
            if (mgr == null) return;
            mgr.OnSessionChanged += RefreshHud;
            mgr.Progression.OnXpAwarded += HandleXpAwarded;
            mgr.Progression.OnBadgeUnlocked += HandleBadgeUnlocked;
        }

        private void OnDestroy()
        {
            var mgr = GuestSessionManager.Instance;
            if (mgr == null) return;
            mgr.OnSessionChanged -= RefreshHud;
            mgr.Progression.OnXpAwarded -= HandleXpAwarded;
            mgr.Progression.OnBadgeUnlocked -= HandleBadgeUnlocked;
        }

        public void RefreshHud()
        {
            var mgr = GuestSessionManager.Instance;
            if (mgr == null || mgr.ActiveSession == null) return;
            var prog = mgr.ActiveSession.progress;
            if (_xpText != null) _xpText.text = $"{prog.explorationXp} XP";
            if (_badgeText != null) _badgeText.text = $"Badges: {prog.unlockedBadgeIds.Count}/3";
            if (_objectiveText != null)
            {
                _objectiveText.text = PixelUITheme.IsPortraitViewport ? string.Empty : mgr.GetCurrentObjectiveHint(_sceneName);
            }
        }

        private void HandleXpAwarded(int amount, string reason)
        {
            RefreshHud();
            GuestSessionManager.Instance?.Audio?.PlaySfx("sfx_xp_chime", 0.7f);
            ShowToast($"+{amount} XP — {reason}", PixelUITheme.Catalog?.iconXpStar);
        }

        private void HandleBadgeUnlocked(BadgeDefinition badge)
        {
            RefreshHud();
            GuestSessionManager.Instance?.Audio?.PlaySfx("sfx_badge_unlock", 0.85f);
            ShowToast($"Badge Earned: {badge.name}!", PixelUITheme.Catalog?.GetBadgeIcon(badge.id));
        }

        private void ShowToast(string message, Sprite icon)
        {
            if (_toastRoot == null) return;
            _toastText.text = message;
            _toastIcon.sprite = icon;
            _toastIcon.enabled = icon != null;
            _toastRoot.SetActive(true);
            if (_toastRoutine != null) StopCoroutine(_toastRoutine);
            _toastRoutine = StartCoroutine(HideToastAfter(3.5f));
        }

        private IEnumerator HideToastAfter(float seconds)
        {
            yield return new WaitForSecondsRealtime(seconds);
            if (_toastRoot != null) _toastRoot.SetActive(false);
        }
    }
}
