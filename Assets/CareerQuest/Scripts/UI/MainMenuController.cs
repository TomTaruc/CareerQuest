using CareerQuest.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CareerQuest.UI
{
    /// <summary>
    /// CareerQuest V1.1 Main Menu (Section 5).
    /// Bright, welcoming pixel-art presentation with subtle ambient motion,
    /// concise 1-line tagline description, strong primary Play as Guest action,
    /// and clean secondary actions.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        private Canvas _canvas;
        private Button _continueBtn;
        private RectTransform _cloudA;
        private RectTransform _cloudB;

        private void Start()
        {
            var mgr = GuestSessionManager.EnsureExists();
            mgr.Audio?.PlayLobbyMusic();
            BuildUi(mgr);
        }

        private void Update()
        {
            if (GuestSessionManager.Instance?.Settings?.reducedMotion == true) return;
            DriftCloud(_cloudA, 18f);
            DriftCloud(_cloudB, 12f);
        }

        private static void DriftCloud(RectTransform rt, float speed)
        {
            if (rt == null) return;
            Vector2 p = rt.anchoredPosition;
            p.x += speed * Time.deltaTime;
            if (p.x > 760f) p.x = -760f;
            rt.anchoredPosition = p;
        }

        private void BuildUi(GuestSessionManager mgr)
        {
            _canvas = PixelUITheme.CreateResponsiveCanvas("MainMenuCanvas", sortOrder: 10);

            // Bright crisp CareerQuest HQ pixel backdrop (no heavy dark tint obscuring artwork)
            var bgGo = new GameObject("Backdrop", typeof(RectTransform));
            bgGo.transform.SetParent(_canvas.transform, false);
            var bgImg = bgGo.AddComponent<Image>();
            if (PixelUITheme.Catalog?.sideviewHqBackdrop != null)
            {
                bgImg.sprite = PixelUITheme.Catalog.sideviewHqBackdrop;
                bgImg.preserveAspect = false;
                bgImg.color = Color.white;
                var arf = bgGo.AddComponent<AspectRatioFitter>();
                arf.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
                arf.aspectRatio = 16f / 9f;
            }
            else
            {
                bgImg.color = PixelUITheme.Navy;
            }
            PixelUITheme.Stretch(bgImg.rectTransform);

            // Subtle ambient pixel clouds drifting across the sky
            _cloudA = CreateUiCloud(_canvas.transform, "AmbientCloudA", PixelUITheme.Catalog?.cloudLarge, new Vector2(-420f, 255f), new Vector2(150f, 54f));
            _cloudB = CreateUiCloud(_canvas.transform, "AmbientCloudB", PixelUITheme.Catalog?.cloudSmall, new Vector2(360f, 220f), new Vector2(105f, 44f));

            // Light soft vignette so the cream menu panel stands out while keeping the HQ building bright
            var veil = PixelUITheme.CreateSolidBox(_canvas.transform, "Veil", new Color(0.078f, 0.141f, 0.188f, 0.22f));
            PixelUITheme.Stretch(veil.rectTransform);

            // Generous, crisp pixel-art menu card sized cleanly to its buttons (no excess bottom gap)
            bool hasSave = mgr.SaveService.HasValidSave();
            var card = PixelUITheme.CreatePanel(_canvas.transform, "MenuCard", dark: false);
            var crt = card.rectTransform;
            crt.anchorMin = new Vector2(0.5f, 0.5f);
            crt.anchorMax = new Vector2(0.5f, 0.5f);
            float cardW = PixelUITheme.IsPortraitViewport ? 580f : 600f;
            float cardH = hasSave ? 500f : 446f;
            crt.sizeDelta = new Vector2(cardW, cardH);
            PixelUITheme.AddVerticalLayout(card.gameObject, PixelUITheme.Space12, 26);

            // Brand header box
            var header = PixelUITheme.CreateSolidBox(card.transform, "BrandHeader", PixelUITheme.Navy);
            var hle = header.gameObject.AddComponent<LayoutElement>();
            hle.minHeight = 114f;
            hle.preferredHeight = 114f;
            PixelUITheme.AddVerticalLayout(header.gameObject, 6f, 16);
            PixelUITheme.CreateLabel(header.transform, "Title", "CareerQuest", 40f, PixelUITheme.CreamHi, FontStyles.Bold, TextAlignmentOptions.Center);
            PixelUITheme.CreateLabel(header.transform, "Tagline", "Try the role. Discover your path.", 19f, PixelUITheme.Mint, FontStyles.Bold, TextAlignmentOptions.Center);

            // One short, natural description (Section 5)
            PixelUITheme.CreateLabel(card.transform, "ShortDesc",
                "Explore IT careers through interviews, workplace challenges, and learning roadmaps.",
                PixelUITheme.TypeBody, PixelUITheme.TextDark, FontStyles.Normal, TextAlignmentOptions.Center);

            // Strong primary action
            PixelUITheme.CreateButton(card.transform, "PlayGuestBtn", "Play as Guest", () =>
            {
                mgr.StartFreshGuestSession();
                mgr.NavigateTo(SceneNames.OfficeEntrance);
            }, variant: "teal", minHeight: 54f, fontSize: 20f);

            // Conditional Continue (only when valid saved progress exists)
            _continueBtn = PixelUITheme.CreateButton(card.transform, "ContinueBtn", "Continue", () =>
            {
                if (mgr.TryContinueSavedSession())
                {
                    string target = mgr.ActiveSession.hasEnteredOffice
                        ? SceneNames.CareerLobby
                        : SceneNames.OfficeEntrance;
                    mgr.NavigateTo(target);
                }
            }, variant: "dark", minHeight: 46f, fontSize: 17f);
            RefreshContinueVisibility(mgr);

            // Clean secondary actions
            var secRow1 = new GameObject("SecondaryRow1", typeof(RectTransform));
            secRow1.transform.SetParent(card.transform, false);
            PixelUITheme.AddHorizontalLayout(secRow1, PixelUITheme.Space12, 0, TextAnchor.MiddleCenter);

            var howBtn = PixelUITheme.CreateButton(secRow1.transform, "HowToPlayBtn", "How to Play", () =>
            {
                CareerQuestModals.ShowWelcomeDeskModal(_canvas.transform, null);
            }, variant: "cream", minHeight: 46f, fontSize: 16f);
            howBtn.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            var setBtn = PixelUITheme.CreateButton(secRow1.transform, "SettingsBtn", "Settings", () =>
            {
                CareerQuestModals.ShowSettingsModal(_canvas.transform, () => RefreshContinueVisibility(mgr));
            }, variant: "cream", minHeight: 46f, fontSize: 16f);
            setBtn.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            PixelUITheme.CreateButton(card.transform, "CreditsBtn", "Credits", ShowCreditsModal, variant: "cream", minHeight: 46f, fontSize: 16f);

            PixelUITheme.CreateLabel(card.transform, "FooterNote",
                "No account needed · Fictional employers for student practice",
                PixelUITheme.TypeCaption, PixelUITheme.TextMuted, FontStyles.Normal, TextAlignmentOptions.Center);
        }

        private static RectTransform CreateUiCloud(Transform parent, string name, Sprite sprite, Vector2 pos, Vector2 size)
        {
            if (sprite == null) return null;
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.sprite = sprite;
            img.preserveAspect = true;
            img.color = new Color(1f, 1f, 1f, 0.85f);
            var rt = img.rectTransform;
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }

        private void RefreshContinueVisibility(GuestSessionManager mgr)
        {
            if (_continueBtn != null)
            {
                _continueBtn.gameObject.SetActive(mgr.SaveService.HasValidSave());
            }
        }

        private void ShowCreditsModal()
        {
            CareerQuestModals.ShowConfirmDialog(
                _canvas.transform,
                "Credits — CareerQuest V1.1",
                "Group 2 — ITS120P/CM8\nAaron James Tomaro · Jeffrey Valena · Joaquin Luis Intal · Seth Jeremy Sanglay · Tom Taruc\n\n" +
                "Built with Unity 6.3 LTS (2D WebGL) and Python FastAPI.\n" +
                "All pixel art, audio, and employer characters are original educational assets created for CareerQuest.",
                "Close",
                "Back",
                onConfirm: null
            );
        }
    }
}
