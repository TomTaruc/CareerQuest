using System;
using CareerQuest.Core;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace CareerQuest.UI
{
    /// <summary>
    /// Cohesive retro pixel-art UI factory and color palette matching CareerQuest's mockups.
    /// Enforces readable typography, touch-friendly sizing, hover/pressed/disabled states,
    /// and safe plain-text rendering for all user-generated content.
    /// </summary>
    public static class PixelUITheme
    {
        public static readonly Color Navy      = Hex("#142430");
        public static readonly Color NavyMid   = Hex("#22384A");
        public static readonly Color Teal      = Hex("#087F78");
        public static readonly Color TealLight = Hex("#1CA59B");
        public static readonly Color Mint      = Hex("#A8D6C8");
        public static readonly Color Cream     = Hex("#EAE2CF");
        public static readonly Color CreamHi   = Hex("#F6F1E5");
        public static readonly Color CreamSh   = Hex("#C4B8A0");
        public static readonly Color Gray      = Hex("#A8B7B7");
        public static readonly Color Wood      = Hex("#B88B61");
        public static readonly Color Gold      = Hex("#E0B854");
        public static readonly Color Danger    = Hex("#B34A4A");
        public static readonly Color TextDark  = Hex("#142430");
        public static readonly Color TextMuted = Hex("#475C6B");
        public static readonly Color TextLight = Hex("#F6F1E5");
        public static readonly Color Overlay   = new Color(0.078f, 0.141f, 0.188f, 0.72f);

        private static CareerQuestAssetCatalog _cachedCatalog;

        public static CareerQuestAssetCatalog Catalog
        {
            get
            {
                if (_cachedCatalog == null)
                {
                    _cachedCatalog = Resources.Load<CareerQuestAssetCatalog>("CareerQuestAssetCatalog");
                }
                return _cachedCatalog;
            }
        }

        public static Color Hex(string hex)
        {
            if (ColorUtility.TryParseHtmlString(hex, out Color c)) return c;
            return Navy;
        }

        public static void EnsureEventSystem()
        {
            if (EventSystem.current != null) return;
            var esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<InputSystemUIInputModule>();
        }

        public static Canvas CreateResponsiveCanvas(string name, int sortOrder = 10)
        {
            EnsureEventSystem();
            var go = new GameObject(name);
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortOrder;

            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            go.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        public static Image CreatePanel(
            Transform parent,
            string name,
            Color? fallbackColor = null,
            bool dark = false)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();

            Sprite s = dark ? Catalog?.panelDark : Catalog?.panelCream;
            if (s != null)
            {
                img.sprite = s;
                img.type = Image.Type.Sliced;
                img.color = fallbackColor ?? Color.white;
            }
            else
            {
                img.color = fallbackColor ?? (dark ? Navy : Cream);
            }
            return img;
        }

        public static Image CreateSolidBox(Transform parent, string name, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.color = color;
            return img;
        }

        public static TextMeshProUGUI CreateLabel(
            Transform parent,
            string name,
            string text,
            float fontSize = 18f,
            Color? color = null,
            FontStyles style = FontStyles.Normal,
            TextAlignmentOptions align = TextAlignmentOptions.Left,
            bool allowRichText = false)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = text ?? string.Empty;
            tmp.fontSize = fontSize;
            tmp.color = color ?? TextDark;
            tmp.fontStyle = style;
            tmp.alignment = align;
            tmp.textWrappingMode = TextWrappingModes.Normal;
            tmp.richText = allowRichText;
            tmp.parseCtrlCharacters = false;
            return tmp;
        }

        public static Button CreateButton(
            Transform parent,
            string name,
            string label,
            Action onClick,
            string variant = "teal",
            float minHeight = 46f,
            float fontSize = 17f)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);

            var le = go.AddComponent<LayoutElement>();
            le.minHeight = minHeight;
            le.preferredHeight = minHeight;

            var img = go.AddComponent<Image>();
            Sprite sprite = variant switch
            {
                "cream" => Catalog?.buttonCream,
                "dark" => Catalog?.buttonDark,
                _ => Catalog?.buttonTeal
            };
            Color baseCol = variant switch
            {
                "cream" => CreamHi,
                "dark" => NavyMid,
                "danger" => Danger,
                _ => Teal
            };
            Color txtCol = variant == "cream" ? TextDark : TextLight;

            if (sprite != null && variant != "danger")
            {
                img.sprite = sprite;
                img.type = Image.Type.Sliced;
                img.color = Color.white;
            }
            else
            {
                img.color = baseCol;
            }

            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            var colors = btn.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(0.92f, 0.96f, 0.95f, 1f);
            colors.pressedColor = new Color(0.78f, 0.85f, 0.84f, 1f);
            colors.disabledColor = new Color(0.62f, 0.65f, 0.66f, 0.7f);
            colors.fadeDuration = 0.08f;
            btn.colors = colors;

            var text = CreateLabel(go.transform, "Label", label, fontSize, txtCol, FontStyles.Bold, TextAlignmentOptions.Center);
            Stretch(text.rectTransform, 14f, 6f, 14f, 6f);

            btn.onClick.AddListener(() =>
            {
                GuestSessionManager.Instance?.Audio?.PlaySfx("sfx_ui_click", 0.75f);
                onClick?.Invoke();
            });

            return btn;
        }

        public static (ScrollRect scroll, RectTransform content) CreateScrollView(
            Transform parent,
            string name,
            float spacing = 10f,
            int pad = 12)
        {
            var root = new GameObject(name, typeof(RectTransform));
            root.transform.SetParent(parent, false);
            var rootBg = root.AddComponent<Image>();
            rootBg.color = new Color(0, 0, 0, 0);

            var scroll = root.AddComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 32f;

            var viewport = new GameObject("Viewport", typeof(RectTransform));
            viewport.transform.SetParent(root.transform, false);
            Stretch(viewport.GetComponent<RectTransform>());
            viewport.AddComponent<RectMask2D>();

            var content = new GameObject("Content", typeof(RectTransform));
            content.transform.SetParent(viewport.transform, false);
            var crt = content.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(0f, 1f);
            crt.anchorMax = new Vector2(1f, 1f);
            crt.pivot = new Vector2(0.5f, 1f);
            crt.offsetMin = Vector2.zero;
            crt.offsetMax = Vector2.zero;

            var vlg = content.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = spacing;
            vlg.padding = new RectOffset(pad, pad, pad, pad);
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var csf = content.AddComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            scroll.viewport = viewport.GetComponent<RectTransform>();
            scroll.content = crt;
            return (scroll, crt);
        }

        public static TMP_InputField CreateMultilineInputField(
            Transform parent,
            string name,
            string placeholderText,
            int charLimit = 1500)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var bg = go.AddComponent<Image>();
            if (Catalog?.panelCream != null)
            {
                bg.sprite = Catalog.panelCream;
                bg.type = Image.Type.Sliced;
                bg.color = Color.white;
            }
            else
            {
                bg.color = CreamHi;
            }

            var textArea = new GameObject("TextArea", typeof(RectTransform));
            textArea.transform.SetParent(go.transform, false);
            Stretch(textArea.GetComponent<RectTransform>(), 12f, 10f, 12f, 10f);
            textArea.AddComponent<RectMask2D>();

            var placeholder = CreateLabel(
                textArea.transform,
                "Placeholder",
                placeholderText,
                16f,
                TextMuted,
                FontStyles.Italic,
                TextAlignmentOptions.TopLeft
            );
            Stretch(placeholder.rectTransform);

            var textComp = CreateLabel(
                textArea.transform,
                "Text",
                string.Empty,
                16f,
                TextDark,
                FontStyles.Normal,
                TextAlignmentOptions.TopLeft,
                allowRichText: false
            );
            Stretch(textComp.rectTransform);

            var field = go.AddComponent<TMP_InputField>();
            field.textViewport = textArea.GetComponent<RectTransform>();
            field.textComponent = textComp;
            field.placeholder = placeholder;
            field.lineType = TMP_InputField.LineType.MultiLineNewline;
            field.characterLimit = charLimit;
            field.richText = false;

            return field;
        }

        public static void Stretch(RectTransform rt, float left = 0, float bottom = 0, float right = 0, float top = 0)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
        }

        public static void AddVerticalLayout(GameObject go, float spacing = 10f, int pad = 16)
        {
            var vlg = go.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = spacing;
            vlg.padding = new RectOffset(pad, pad, pad, pad);
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
        }

        public static void AddHorizontalLayout(GameObject go, float spacing = 10f, int pad = 0, TextAnchor align = TextAnchor.MiddleLeft)
        {
            var hlg = go.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = spacing;
            hlg.padding = new RectOffset(pad, pad, pad, pad);
            hlg.childAlignment = align;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;
        }
    }
}
