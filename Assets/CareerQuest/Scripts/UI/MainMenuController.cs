using CareerQuest.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CareerQuest.UI
{
    /// <summary>
    /// Pixel-art Main Menu matching CareerQuest's visual identity.
    /// Supports Play as Guest (no account), Continue (only when valid save exists),
    /// How to Play, Settings, and Credits.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        private Canvas _canvas;
        private Button _continueBtn;

        private void Start()
        {
            var mgr = GuestSessionManager.EnsureExists();
            mgr.Audio?.PlayLobbyMusic();
            BuildUi(mgr);
        }

        private void BuildUi(GuestSessionManager mgr)
        {
            _canvas = PixelUITheme.CreateResponsiveCanvas("MainMenuCanvas", sortOrder: 10);

            // Warm backdrop image (sideview HQ slightly dimmed behind pixel-art card)
            var bgGo = new GameObject("Backdrop", typeof(RectTransform));
            bgGo.transform.SetParent(_canvas.transform, false);
            var bgImg = bgGo.AddComponent<Image>();
            if (PixelUITheme.Catalog?.sideviewHqBackdrop != null)
            {
                bgImg.sprite = PixelUITheme.Catalog.sideviewHqBackdrop;
                bgImg.preserveAspect = false;
                bgImg.color = new Color(0.86f, 0.90f, 0.89f, 1f);
            }
            else
            {
                bgImg.color = PixelUITheme.Navy;
            }
            PixelUITheme.Stretch(bgImg.rectTransform);

            // Subtle navy veil so HQ backdrop stays bright behind the warm cream menu card
            var veil = PixelUITheme.CreateSolidBox(_canvas.transform, "Veil", new Color(0.078f, 0.141f, 0.188f, 0.34f));
            PixelUITheme.Stretch(veil.rectTransform);

            // Center framed pixel-art menu card
            var card = PixelUITheme.CreatePanel(_canvas.transform, "MenuCard", dark: false);
            var crt = card.rectTransform;
            crt.anchorMin = new Vector2(0.5f, 0.5f);
            crt.anchorMax = new Vector2(0.5f, 0.5f);
            crt.sizeDelta = new Vector2(560f, 540f);
            PixelUITheme.AddVerticalLayout(card.gameObject, 12f, 26);

            // Brand header box
            var header = PixelUITheme.CreateSolidBox(card.transform, "BrandHeader", PixelUITheme.Navy);
            header.gameObject.AddComponent<LayoutElement>().minHeight = 112f;
            PixelUITheme.AddVerticalLayout(header.gameObject, 4f, 14);
            PixelUITheme.CreateLabel(header.transform, "Title", "CAREERQUEST", 38f, PixelUITheme.CreamHi, FontStyles.Bold, TextAlignmentOptions.Center);
            PixelUITheme.CreateLabel(header.transform, "Tagline", "Try the role. Discover your path.", 18f, PixelUITheme.Mint, FontStyles.Italic, TextAlignmentOptions.Center);

            PixelUITheme.CreateLabel(card.transform, "Sub",
                "An AI-powered 2D IT career exploration game for Filipino students — no account required.",
                14f, PixelUITheme.TextMuted, FontStyles.Normal, TextAlignmentOptions.Center);

            // Play as Guest (always primary)
            PixelUITheme.CreateButton(card.transform, "PlayGuestBtn", "Play as Guest", () =>
            {
                mgr.StartFreshGuestSession();
                mgr.NavigateTo(SceneNames.OfficeEntrance);
            }, variant: "teal", minHeight: 52f, fontSize: 19f);

            // Continue (ONLY visible when a valid saved session exists)
            _continueBtn = PixelUITheme.CreateButton(card.transform, "ContinueBtn", "Continue Saved Progress", () =>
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

            PixelUITheme.CreateButton(card.transform, "HowToPlayBtn", "How to Play", () =>
            {
                CareerQuestModals.ShowWelcomeDeskModal(_canvas.transform, null);
            }, variant: "cream", minHeight: 44f, fontSize: 16f);

            PixelUITheme.CreateButton(card.transform, "SettingsBtn", "Settings & Privacy", () =>
            {
                CareerQuestModals.ShowSettingsModal(_canvas.transform, () => RefreshContinueVisibility(mgr));
            }, variant: "cream", minHeight: 44f, fontSize: 16f);

            PixelUITheme.CreateButton(card.transform, "CreditsBtn", "Credits", () =>
            {
                ShowCreditsModal();
            }, variant: "cream", minHeight: 44f, fontSize: 16f);

            PixelUITheme.CreateLabel(card.transform, "Disclaimer",
                "Fictional simulation for educational practice — not an official hiring evaluation or psychological test.",
                12f, PixelUITheme.TextMuted, FontStyles.Normal, TextAlignmentOptions.Center);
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
                "Credits — CareerQuest v1.0",
                "Developed for Group 2 — ITS120P/CM8:\nTaruc • Intal • Valena • Tomaro • Sanglay\n\n" +
                "Engine: Unity 6 LTS (2D Pixel-Art) + Python FastAPI Backend\n" +
                "Art & Audio: Original pixel-art sprites, tilesets, and synthesized retro audio created specifically for CareerQuest (see ASSET_LICENSES.md).\n\n" +
                "All fictional employers and companies exist solely for student career exploration.",
                "Close",
                "Back",
                onConfirm: null
            );
        }
    }
}
