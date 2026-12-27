using BongoCatMod.Modules;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BongoCatMod.UI
{
    public sealed class ModMenuUI : MonoBehaviour
    {
        private const float PanelWidth = 376f;
        private const float PanelHeight = 618f;
        private const float CardPadX = 12f;
        private const float BaseScale = 1.25f; // Old 125% is now the new 100% baseline
        private const float TextOversample = 1.5f; // Optimal bilinear sweet-spot: crisp without pixel stair-stepping

        private static Canvas _canvas;
        private static RectTransform _panelRect;
        private static bool _isOpen;
        private static bool _isWindowDragging;

        public static bool IsOpen => _isOpen;

        public static bool IsInteracting => _isWindowDragging || DualRangeSlider.IsAnyDragging;

        public static bool ContainsScreenPoint(Vector2 screenBottomLeftPos)
        {
            if (!_isOpen || _panelRect == null)
            {
                return false;
            }
            return RectTransformUtility.RectangleContainsScreenPoint(_panelRect, screenBottomLeftPos, null);
        }

        // Owned Unity assets (destroyed in OnDestroy)
        private GameObject _canvasGo;
        private Font _font;
        private Texture2D _texRounded;
        private Texture2D _texCircle;
        private Sprite _sprRounded;
        private Sprite _sprCircle;

        private float _statsTimer;
        private float _resetConfirmTimer;
        private float _animTime;
        private long _lastClicks = -1;
        private int _lastChests = -1;
        private int _lastEmotes = -1;
        private int _lastCrafts = -1;
        private int _lastCpmInt = -1;
        private bool _lastClickOn;

        // Update badge (bottom-center footer)
        private GameObject _updateBtnGo;
        private Image _updateBtnBorder;
        private Image _updateBtnFill;
        private Text _updateBtnTxt;
        private bool _lastUpdateShown;
        private string _lastUpdateVer;
        private GlowButton _langEn, _langUa, _langRu;

        // Anti-Spy (top standalone card)
        private Image _antiSpyDot;
        private Text _antiSpyTitle, _antiSpyErr;
        private GlowButton _antiSpyToggle;

        // AutoClick
        private Image _clickDot;
        private Text _clickTitle, _clickErr, _clickLiveCpm;
        private GlowButton _clickToggle;
        private ToggleSwitchRow _humanizeSwitch, _boostSwitch;
        private DualRangeSlider _clickSlider;

        // AutoChest
        private Image _chestDot;
        private Text _chestTitle, _chestErr;
        private GlowButton _chestCosBtn, _chestEmBtn;

        // AutoEmoji
        private Image _emojiDot;
        private Text _emojiTitle, _emojiErr;
        private GlowButton _emojiToggle;
        private DualRangeSlider _emojiSlider;

        // AutoCraft
        private Image _craftDot;
        private Text _craftTitle, _craftErr, _craftQualityLbl;
        private GlowButton _craftToggle;
        private ToggleSwitchRow _craftBgSwitch;
        private DualRangeSlider _craftSlider;
        private readonly Image[] _qualityBgs = new Image[4];
        private readonly Text[] _qualityTxts = new Text[4];

        // Footer + Reset + Scale
        private Text _statsText, _footerHint, _scaleValueText, _resetTxt;
        private Image _resetBg;

        // Unified palette by element type (Pixelincorp dark-violet theme)
        private static readonly Color ColWindowBorder = new Color(0.282f, 0.212f, 0.478f, 0.98f); // #48367A
        private static readonly Color ColBg = new Color(0.071f, 0.051f, 0.133f, 0.97f);           // #120D22
        private static readonly Color ColHeader = new Color(0.098f, 0.071f, 0.180f, 1f);          // #19122E
        private static readonly Color ColCardBorder = new Color(0.192f, 0.145f, 0.329f, 1f);      // #312554
        private static readonly Color ColCard = new Color(0.090f, 0.071f, 0.161f, 0.99f);         // #171229
        private static readonly Color ColField = new Color(0.051f, 0.035f, 0.102f, 1f);           // #0D091A
        private static readonly Color ColFieldBorder = new Color(0.227f, 0.173f, 0.388f, 1f);     // #3A2C63
        private static readonly Color ColTrack = new Color(0.153f, 0.122f, 0.259f, 1f);           // #271F42
        private static readonly Color ColUpdateFillA = new Color(0.051f, 0.180f, 0.125f, 1f);     // #0D2E20 (deep emerald fill)
        private static readonly Color ColUpdateFillB = new Color(0.102f, 0.420f, 0.271f, 1f);     // #1A6B45 (rich pulse fill)
        private static readonly Color ColUpdateBorderA = new Color(0.082f, 0.502f, 0.239f, 1f);   // #15803D (emerald border)
        private static readonly Color ColUpdateBorderB = new Color(0.655f, 0.953f, 0.816f, 1f);   // #A7F3D0 (bright mint-white pulse)
        private static readonly Color ColUpdateText = new Color(0.525f, 0.937f, 0.675f, 1f);      // #86EFAC (mint text)
        private static readonly Color ColSlider = new Color(0.145f, 0.588f, 0.831f, 1f);          // #2596D4 (blue sliders & bg craft switch)
        private static readonly Color ColSwitchOff = new Color(0.153f, 0.122f, 0.259f, 1f);       // #271F42
        private static readonly Color ColBtnOn = new Color(0.486f, 0.227f, 0.929f, 1f);           // #7C3AED (purple buttons ON)
        private static readonly Color ColBtnOnBorder = new Color(0.714f, 0.584f, 1.000f, 1f);     // #B695FF (glow border ON)
        private static readonly Color ColBtnOff = new Color(0.137f, 0.106f, 0.231f, 1f);          // #231B3B (dark buttons OFF)
        private static readonly Color ColBtnOffBorder = new Color(0.192f, 0.145f, 0.329f, 1f);    // #312554
        private static readonly Color ColAccentText = new Color(0.714f, 0.584f, 1.000f, 1f);      // #B695FF
        private static readonly Color ColGoldText = new Color(0.961f, 0.718f, 0.192f, 1f);        // #F5B731
        private static readonly Color ColChipOff = new Color(0.137f, 0.106f, 0.231f, 1f);         // #231B3B
        private static readonly Color ColText = new Color(0.945f, 0.933f, 0.980f, 1f);            // #F1EEFA
        private static readonly Color ColMuted = new Color(0.557f, 0.518f, 0.678f, 1f);           // #8E84AD
        private static readonly Color ColError = new Color(0.882f, 0.114f, 0.282f, 1f);           // #E11D48

        // In-game rarity colors (Common, Uncommon, Rare, Epic)
        private static readonly Color[] QualityColors =
        {
            new Color(0.561f, 0.584f, 0.620f, 1f), // #8F959E Common
            new Color(0.357f, 0.749f, 0.122f, 1f), // #5BBF1F Uncommon
            new Color(0.110f, 0.561f, 0.878f, 1f), // #1C8FE0 Rare
            new Color(0.698f, 0.200f, 0.910f, 1f), // #B233E8 Epic
        };

        private void Awake()
        {
            enabled = false;
        }

        public void SetOpen(bool open)
        {
            if (_isOpen == open)
            {
                return;
            }

            if (open && _canvasGo == null)
            {
                BuildUI();
            }

            _isOpen = open;
            enabled = open;
            if (_canvasGo != null)
            {
                _canvasGo.SetActive(open);
            }
            WindowHookModule.SetMenuRenderDemand(open);

            if (open)
            {
                _resetConfirmTimer = 0f;
                ApplyScale(ModConfig.MenuScale.Value, save: false);
                RefreshAll();
                _statsTimer = 0f;
            }
            else
            {
                _isWindowDragging = false;
                _resetConfirmTimer = 0f;
                if (_panelRect != null)
                {
                    ModConfig.MenuX.Value = _panelRect.anchoredPosition.x;
                    ModConfig.MenuY.Value = -_panelRect.anchoredPosition.y;
                }
                ModConfig.Save();
            }
        }

        private void Update()
        {
            if (!_isOpen)
            {
                return;
            }

            float dt = Time.unscaledDeltaTime;
            _animTime += dt;

            // Smooth switch knob & track transitions (stops updating once settled)
            AnimateSwitch(_humanizeSwitch, dt);
            AnimateSwitch(_boostSwitch, dt);
            AnimateSwitch(_craftBgSwitch, dt);

            // Strong clean pulse on the bottom-center update pill border & fill (no boxy outer halo)
            if (_lastUpdateShown && _updateBtnBorder != null)
            {
                float p = (_animTime * 0.95f) % 2f;
                if (p > 1f) p = 2f - p;
                p = p * p * (3f - 2f * p); // smoothstep ease
                _updateBtnBorder.color = LerpColor(ColUpdateBorderA, ColUpdateBorderB, p);
                if (_updateBtnFill != null)
                {
                    _updateBtnFill.color = LerpColor(ColUpdateFillA, ColUpdateFillB, p);
                }
            }

            if (_resetConfirmTimer > 0f)
            {
                _resetConfirmTimer -= dt;
                if (_resetConfirmTimer <= 0f)
                {
                    _resetConfirmTimer = 0f;
                    RefreshResetButton();
                }
            }

            _statsTimer -= dt;
            if (_statsTimer <= 0f)
            {
                _statsTimer = 0.25f;
                RefreshStatsOnly();
            }
        }

        private void ApplyScale(float newScale, bool save)
        {
            float clamped = Mathf.Clamp(Mathf.Round(newScale * 20f) / 20f, ModConfig.MenuScaleAbsMin, ModConfig.MenuScaleAbsMax);
            ModConfig.MenuScale.Value = clamped;

            // Scale relative to BaseScale (so 100% equals the previous 125% size)
            if (_canvas != null)
            {
                _canvas.scaleFactor = clamped * BaseScale;
            }
            if (_panelRect != null)
            {
                _panelRect.localScale = Vector3.one;
            }
            if (_scaleValueText != null)
            {
                _scaleValueText.text = $"{Mathf.RoundToInt(clamped * 100f)}%";
            }
            ClampPanelToScreen();
            if (save)
            {
                ModConfig.Save();
            }
        }

        private void BuildUI()
        {
            _font = Font.CreateDynamicFontFromOSFont(new[] { "Segoe UI", "Arial", "Tahoma" }, 24);
            // High-res padded sprites (128x128 rounded / 64x64 circle, no mipmaps)
            _texRounded = MakeRoundedTex(128, 28f, 2f);
            _texCircle = MakeCircleTex(64);
            _sprRounded = Sprite.Create(_texRounded, new Rect(0f, 0f, 128f, 128f), new Vector2(0.5f, 0.5f), 400f, 0u, SpriteMeshType.FullRect, new Vector4(36f, 36f, 36f, 36f));
            _sprCircle = Sprite.Create(_texCircle, new Rect(0f, 0f, 64f, 64f), new Vector2(0.5f, 0.5f), 200f);

            _canvasGo = new GameObject("AUTOCAT_Canvas", typeof(Canvas), typeof(GraphicRaycaster));
            DontDestroyOnLoad(_canvasGo);
            _canvas = _canvasGo.GetComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.sortingOrder = 32000;
            _canvas.scaleFactor = ModConfig.MenuScale.Value * BaseScale;

            // Outer border frame
            GameObject panelGo = CreateRoundedBox(_canvasGo.transform, "Panel", ColWindowBorder);
            _panelRect = (RectTransform)panelGo.transform;
            _panelRect.anchorMin = new Vector2(0f, 1f);
            _panelRect.anchorMax = new Vector2(0f, 1f);
            _panelRect.pivot = new Vector2(0f, 1f);
            _panelRect.sizeDelta = new Vector2(PanelWidth, PanelHeight);
            _panelRect.anchoredPosition = new Vector2(ModConfig.MenuX.Value, -ModConfig.MenuY.Value);

            // Inner dark background (1px border inset)
            GameObject bgGo = CreateRoundedBox(_panelRect, "PanelBg", ColBg);
            RectTransform bgRt = (RectTransform)bgGo.transform;
            bgRt.anchorMin = Vector2.zero;
            bgRt.anchorMax = Vector2.one;
            bgRt.anchoredPosition = Vector2.zero;
            bgRt.sizeDelta = new Vector2(-2f, -2f);

            BuildHeader(_panelRect);
            BuildAntiSpyCard(_panelRect, 48f);
            BuildAutoClickCard(_panelRect, 100f);
            BuildAutoChestCard(_panelRect, 258f);
            BuildAutoEmojiCard(_panelRect, 310f);
            BuildAutoCraftCard(_panelRect, 398f);
            BuildFooter(_panelRect, 565f);
        }

        private void BuildHeader(RectTransform panel)
        {
            GameObject header = CreateRoundedBox(panel, "Header", ColHeader);
            RectTransform hrt = (RectTransform)header.transform;
            SetTopLeft(hrt, 1f, 1f, PanelWidth - 2f, 39f);
            DragHandle drag = header.AddComponent<DragHandle>();
            drag.Target = panel;

            // Baseline-aligned header hierarchy: AUTOCAT (15pt) > PIXEL (11pt) > by (9pt)
            Text title = CreateText(hrt, "Title", 15, FontStyle.Bold, ColText, TextAnchor.LowerLeft);
            title.text = "AUTOCAT";
            SetTextTopLeft(title.rectTransform, 14f, 6f, 74f, 23f);

            Text byTxt = CreateText(hrt, "ByText", 9, FontStyle.Normal, ColMuted, TextAnchor.LowerLeft);
            byTxt.text = "by";
            SetTextTopLeft(byTxt.rectTransform, 90f, 4.7f, 13f, 23f);

            // Plain clickable PIXEL link (no pill, no underline) with clear hover color shift
            Text pixelTxt = CreateText(hrt, "PixelLink", 11, FontStyle.Bold, ColGoldText, TextAnchor.LowerLeft);
            pixelTxt.text = "PIXEL";
            pixelTxt.raycastTarget = true;
            SetTextTopLeft(pixelTxt.rectTransform, 104f, 5.2f, 42f, 23f);

            Button pixelBtn = pixelTxt.gameObject.AddComponent<Button>();
            pixelBtn.transition = Selectable.Transition.None;
            pixelBtn.targetGraphic = pixelTxt;
            LinkHoverEffect hover = pixelTxt.gameObject.AddComponent<LinkHoverEffect>();
            hover.Label = pixelTxt;
            hover.NormalText = ColGoldText;
            hover.HoverText = Color.white;
            pixelBtn.onClick.AddListener(() =>
            {
                try { Application.OpenURL("https://pixelincorp.com/"); } catch { }
            });

            // Language switcher [EN | UA | RU]
            float btnY = 9f;
            float btnH = 21f;
            _langEn = CreateGlowButton(hrt, "LangEn", "EN", 10);
            SetTopLeft((RectTransform)_langEn.Btn.transform, PanelWidth - 134f, btnY, 32f, btnH);
            _langEn.Btn.onClick.AddListener(() => { ModConfig.Language.Value = LanguageMode.English; ModConfig.Save(); RefreshAll(); });

            _langUa = CreateGlowButton(hrt, "LangUa", "UA", 10);
            SetTopLeft((RectTransform)_langUa.Btn.transform, PanelWidth - 99f, btnY, 32f, btnH);
            _langUa.Btn.onClick.AddListener(() => { ModConfig.Language.Value = LanguageMode.Ukrainian; ModConfig.Save(); RefreshAll(); });

            _langRu = CreateGlowButton(hrt, "LangRu", "RU", 10);
            SetTopLeft((RectTransform)_langRu.Btn.transform, PanelWidth - 64f, btnY, 32f, btnH);
            _langRu.Btn.onClick.AddListener(() => { ModConfig.Language.Value = LanguageMode.Russian; ModConfig.Save(); RefreshAll(); });

            Text closeTxt;
            Button closeBtn = CreateButton(hrt, "Close", "×", 16, FontStyle.Bold, ColMuted, ColHeader, out _, out closeTxt, labelOffsetY: 2.0f);
            SetTopLeft((RectTransform)closeBtn.transform, PanelWidth - 30f, 7f, 24f, 24f);
            closeBtn.onClick.AddListener(() => SetOpen(false));
        }

        private void BuildAntiSpyCard(RectTransform panel, float y)
        {
            RectTransform card = CreateCard(panel, "AntiSpyCard", y, 44f);

            _antiSpyDot = CreateDot(card, "Dot", 7f, ColAccentText);
            SetTopLeft(_antiSpyDot.rectTransform, CardPadX, 20.5f, 7f, 7f);

            _antiSpyTitle = CreateText(card, "Title", 11, FontStyle.Bold, ColText, TextAnchor.MiddleLeft);
            SetTextTopLeft(_antiSpyTitle.rectTransform, CardPadX + 13f, 11f, 150f, 22f);

            _antiSpyErr = CreateText(card, "Err", 10, FontStyle.Bold, ColError, TextAnchor.MiddleLeft);
            SetTextTopLeft(_antiSpyErr.rectTransform, CardPadX + 140f, 11f, 52f, 22f);

            _antiSpyToggle = CreateGlowButton(card, "Toggle", "", 10);
            SetTopLeft((RectTransform)_antiSpyToggle.Btn.transform, card.sizeDelta.x - CardPadX - 58f, 11f, 58f, 22f);
            _antiSpyToggle.Btn.onClick.AddListener(() =>
            {
                ModConfig.BlockRealInput.Value = !ModConfig.BlockRealInput.Value;
                AutoClickModule.ApplyPollingState();
                ModConfig.Save();
                RefreshAll();
            });
        }

        private void BuildAutoClickCard(RectTransform panel, float y)
        {
            RectTransform card = CreateCard(panel, "AutoClickCard", y, 150f);
            float innerW = card.sizeDelta.x - CardPadX * 2f;

            _clickDot = CreateDot(card, "Dot", 7f, ColAccentText);
            SetTopLeft(_clickDot.rectTransform, CardPadX, 18.5f, 7f, 7f);

            _clickTitle = CreateText(card, "Title", 11, FontStyle.Bold, ColText, TextAnchor.MiddleLeft);
            SetTextTopLeft(_clickTitle.rectTransform, CardPadX + 13f, 9f, 110f, 22f);

            _clickErr = CreateText(card, "Err", 10, FontStyle.Bold, ColError, TextAnchor.MiddleLeft);
            SetTextTopLeft(_clickErr.rectTransform, CardPadX + 100f, 9f, 52f, 22f);

            _clickLiveCpm = CreateText(card, "LiveCpm", 10, FontStyle.Bold, ColGoldText, TextAnchor.MiddleRight);
            SetTextTopLeft(_clickLiveCpm.rectTransform, card.sizeDelta.x - CardPadX - 186f, 9f, 122f, 22f);

            _clickToggle = CreateGlowButton(card, "Toggle", "", 10);
            SetTopLeft((RectTransform)_clickToggle.Btn.transform, card.sizeDelta.x - CardPadX - 58f, 9f, 58f, 22f);
            _clickToggle.Btn.onClick.AddListener(() =>
            {
                ModConfig.AutoClickEnabled.Value = !ModConfig.AutoClickEnabled.Value;
                AutoClickModule.ApplyPollingState();
                ModConfig.Save();
                RefreshAll();
            });

            // Human typing simulation toggle switch (purple matching buttons; forced off & dimmed while Boost is ON)
            _humanizeSwitch = CreateToggleSwitch(card, "HumanizeSwitch", CardPadX, 39f, innerW, ColBtnOn);
            _humanizeSwitch.Btn.onClick.AddListener(() =>
            {
                if (ModConfig.AutoClickBoost.Value) return;
                ModConfig.AutoClickHumanize.Value = !ModConfig.AutoClickHumanize.Value;
                AutoClickModule.ApplyPollingState();
                ModConfig.Save();
                RefreshAll();
            });

            // Boost mode toggle switch (gold matching PIXEL; forces human typing off while enabled)
            _boostSwitch = CreateToggleSwitch(card, "BoostSwitch", CardPadX, 66f, innerW, ColGoldText);
            _boostSwitch.Btn.onClick.AddListener(() =>
            {
                ModConfig.AutoClickBoost.Value = !ModConfig.AutoClickBoost.Value;
                AutoClickModule.ApplyPollingState();
                ModConfig.Save();
                RefreshAll();
            });

            _clickSlider = DualRangeSlider.Create(
                card,
                new Rect(CardPadX, 98f, innerW, 44f),
                _font,
                _sprRounded,
                _sprCircle,
                ColField,
                ColFieldBorder,
                ColTrack,
                ColText,
                ColGoldText);
        }

        private void BuildAutoChestCard(RectTransform panel, float y)
        {
            RectTransform card = CreateCard(panel, "AutoChestCard", y, 44f);

            _chestDot = CreateDot(card, "Dot", 7f, ColAccentText);
            SetTopLeft(_chestDot.rectTransform, CardPadX, 20.5f, 7f, 7f);

            _chestTitle = CreateText(card, "Title", 11, FontStyle.Bold, ColText, TextAnchor.MiddleLeft);
            SetTextTopLeft(_chestTitle.rectTransform, CardPadX + 13f, 11f, 110f, 22f);

            _chestErr = CreateText(card, "Err", 10, FontStyle.Bold, ColError, TextAnchor.MiddleLeft);
            SetTextTopLeft(_chestErr.rectTransform, CardPadX + 100f, 11f, 52f, 22f);

            _chestCosBtn = CreateGlowButton(card, "CosBtn", "", 10);
            SetTopLeft((RectTransform)_chestCosBtn.Btn.transform, card.sizeDelta.x - CardPadX - 158f, 11f, 84f, 22f);
            _chestCosBtn.Btn.onClick.AddListener(() =>
            {
                ModConfig.AutoChestCosmetic.Value = !ModConfig.AutoChestCosmetic.Value;
                ModConfig.Save();
                RefreshAll();
            });

            _chestEmBtn = CreateGlowButton(card, "EmBtn", "", 10);
            SetTopLeft((RectTransform)_chestEmBtn.Btn.transform, card.sizeDelta.x - CardPadX - 68f, 11f, 68f, 22f);
            _chestEmBtn.Btn.onClick.AddListener(() =>
            {
                ModConfig.AutoChestEmote.Value = !ModConfig.AutoChestEmote.Value;
                ModConfig.Save();
                RefreshAll();
            });
        }

        private void BuildAutoEmojiCard(RectTransform panel, float y)
        {
            RectTransform card = CreateCard(panel, "AutoEmojiCard", y, 80f);
            float innerW = card.sizeDelta.x - CardPadX * 2f;

            _emojiDot = CreateDot(card, "Dot", 7f, ColAccentText);
            SetTopLeft(_emojiDot.rectTransform, CardPadX, 18.5f, 7f, 7f);

            _emojiTitle = CreateText(card, "Title", 11, FontStyle.Bold, ColText, TextAnchor.MiddleLeft);
            SetTextTopLeft(_emojiTitle.rectTransform, CardPadX + 13f, 9f, 110f, 22f);

            _emojiErr = CreateText(card, "Err", 10, FontStyle.Bold, ColError, TextAnchor.MiddleLeft);
            SetTextTopLeft(_emojiErr.rectTransform, CardPadX + 100f, 9f, 52f, 22f);

            _emojiToggle = CreateGlowButton(card, "Toggle", "", 10);
            SetTopLeft((RectTransform)_emojiToggle.Btn.transform, card.sizeDelta.x - CardPadX - 58f, 9f, 58f, 22f);
            _emojiToggle.Btn.onClick.AddListener(() =>
            {
                bool next = !ModConfig.AutoEmojiEnabled.Value;
                ModConfig.AutoEmojiEnabled.Value = next;
                if (next) AutoEmojiModule.ScheduleNext();
                ModConfig.Save();
                RefreshAll();
            });

            _emojiSlider = DualRangeSlider.Create(
                card,
                new Rect(CardPadX, 34f, innerW, 42f),
                _font,
                _sprRounded,
                _sprCircle,
                ColField,
                ColFieldBorder,
                ColTrack,
                ColText,
                ColGoldText);
        }

        private void BuildAutoCraftCard(RectTransform panel, float y)
        {
            RectTransform card = CreateCard(panel, "AutoCraftCard", y, 162f);
            float innerW = card.sizeDelta.x - CardPadX * 2f;

            _craftDot = CreateDot(card, "Dot", 7f, ColAccentText);
            SetTopLeft(_craftDot.rectTransform, CardPadX, 18.5f, 7f, 7f);

            _craftTitle = CreateText(card, "Title", 11, FontStyle.Bold, ColText, TextAnchor.MiddleLeft);
            SetTextTopLeft(_craftTitle.rectTransform, CardPadX + 13f, 9f, 110f, 22f);

            _craftErr = CreateText(card, "Err", 10, FontStyle.Bold, ColError, TextAnchor.MiddleLeft);
            SetTextTopLeft(_craftErr.rectTransform, CardPadX + 100f, 9f, 52f, 22f);

            _craftToggle = CreateGlowButton(card, "Toggle", "", 10);
            SetTopLeft((RectTransform)_craftToggle.Btn.transform, card.sizeDelta.x - CardPadX - 58f, 9f, 58f, 22f);
            _craftToggle.Btn.onClick.AddListener(() =>
            {
                ModConfig.AutoCraftEnabled.Value = !ModConfig.AutoCraftEnabled.Value;
                ModConfig.Save();
                RefreshAll();
            });

            // Background craft toggle switch (purple matching buttons; disables delay slider when active)
            _craftBgSwitch = CreateToggleSwitch(card, "BgCraftSwitch", CardPadX, 38f, innerW, ColBtnOn);
            _craftBgSwitch.Btn.onClick.AddListener(() =>
            {
                ModConfig.AutoCraftBackground.Value = !ModConfig.AutoCraftBackground.Value;
                if (ModConfig.AutoCraftBackground.Value) AutoCraftModule.NotifyInventoryChanged();
                ModConfig.Save();
                RefreshAll();
            });

            _craftSlider = DualRangeSlider.Create(
                card,
                new Rect(CardPadX, 66f, innerW, 42f),
                _font,
                _sprRounded,
                _sprCircle,
                ColField,
                ColFieldBorder,
                ColTrack,
                ColText,
                ColGoldText);

            _craftQualityLbl = CreateText(card, "QualLbl", 10, FontStyle.Normal, ColMuted, TextAnchor.MiddleLeft);
            SetTextTopLeft(_craftQualityLbl.rectTransform, CardPadX, 112f, innerW, 14f);

            float gap = 5f;
            float chipW = (innerW - gap * 3f) / 4f;
            for (int q = 0; q < 4; q++)
            {
                int captured = q;
                Button btn = CreateButton(card, $"Q_{q}", "", 10, FontStyle.Normal, ColText, ColChipOff, out _qualityBgs[q], out _qualityTxts[q]);
                SetTopLeft((RectTransform)btn.transform, CardPadX + q * (chipW + gap), 132f, chipW, 21f);
                btn.onClick.AddListener(() =>
                {
                    ModConfig.ToggleQuality(captured);
                    ModConfig.Save();
                    RefreshAll();
                });
            }
        }

        private void BuildFooter(RectTransform panel, float y)
        {
            // Top row: [Stats ...]            [−] [100%] [+]
            _statsText = CreateText(panel, "Stats", 9, FontStyle.Bold, ColAccentText, TextAnchor.MiddleLeft);
            SetTextTopLeft(_statsText.rectTransform, 12f, y, 260f, 22f);

            float scaleRight = PanelWidth - 12f;
            Text plusTxt;
            Button plusBtn = CreateButton(panel, "ScalePlus", "+", 12, FontStyle.Bold, ColText, ColChipOff, out _, out plusTxt, labelOffsetY: 2.0f);
            SetTopLeft((RectTransform)plusBtn.transform, scaleRight - 22f, y, 22f, 22f);
            plusBtn.onClick.AddListener(() => ApplyScale(ModConfig.MenuScale.Value + 0.10f, save: true));

            _scaleValueText = CreateText(panel, "ScaleVal", 10, FontStyle.Bold, ColText, TextAnchor.MiddleCenter);
            SetTextTopLeft(_scaleValueText.rectTransform, scaleRight - 64f, y, 40f, 22f);

            Text minusTxt;
            Button minusBtn = CreateButton(panel, "ScaleMinus", "−", 12, FontStyle.Bold, ColText, ColChipOff, out _, out minusTxt, labelOffsetY: 2.0f);
            SetTopLeft((RectTransform)minusBtn.transform, scaleRight - 88f, y, 22f, 22f);
            minusBtn.onClick.AddListener(() => ApplyScale(ModConfig.MenuScale.Value - 0.10f, save: true));

            // Bottom row: [v1.0.0]     [Update v1.0.0]     [Reset]
            float row2Y = y + 25f;
            _footerHint = CreateText(panel, "FooterHint", 10, FontStyle.Normal, ColMuted, TextAnchor.MiddleLeft);
            SetTextTopLeft(_footerHint.rectTransform, 14f, row2Y, 80f, 22f);

            const float updW = 104f;
            float updX = (PanelWidth - updW) * 0.5f;

            GameObject updBorderGo = new GameObject("UpdateBtn", typeof(RectTransform), typeof(Image), typeof(Button));
            updBorderGo.transform.SetParent(panel, false);
            _updateBtnGo = updBorderGo;
            RectTransform updRt = (RectTransform)updBorderGo.transform;
            SetTopLeft(updRt, updX, row2Y, updW, 22f);

            _updateBtnBorder = updBorderGo.GetComponent<Image>();
            _updateBtnBorder.sprite = _sprRounded;
            _updateBtnBorder.type = Image.Type.Sliced;
            _updateBtnBorder.color = ColUpdateBorderA;

            GameObject updInnerGo = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            updInnerGo.transform.SetParent(updRt, false);
            _updateBtnFill = updInnerGo.GetComponent<Image>();
            _updateBtnFill.sprite = _sprRounded;
            _updateBtnFill.type = Image.Type.Sliced;
            _updateBtnFill.color = ColUpdateFillA;
            _updateBtnFill.raycastTarget = false;
            RectTransform updInnerRt = (RectTransform)updInnerGo.transform;
            updInnerRt.anchorMin = Vector2.zero;
            updInnerRt.anchorMax = Vector2.one;
            updInnerRt.anchoredPosition = Vector2.zero;
            updInnerRt.sizeDelta = new Vector2(-2f, -2f);

            _updateBtnTxt = CreateText(updRt, "Label", 10, FontStyle.Bold, ColUpdateText, TextAnchor.MiddleCenter);
            _updateBtnTxt.text = "Update v" + AutocatRunner.PluginVersion;
            RectTransform updTxtRt = _updateBtnTxt.rectTransform;
            updTxtRt.anchorMin = new Vector2(0.5f, 0.5f);
            updTxtRt.anchorMax = new Vector2(0.5f, 0.5f);
            updTxtRt.pivot = new Vector2(0.5f, 0.5f);
            updTxtRt.anchoredPosition = new Vector2(0f, 1.6f);
            updTxtRt.sizeDelta = Vector2.zero;

            Button updateBtn = updBorderGo.GetComponent<Button>();
            updateBtn.transition = Selectable.Transition.None;
            updateBtn.targetGraphic = _updateBtnBorder;
            LinkHoverEffect updHover = updBorderGo.AddComponent<LinkHoverEffect>();
            updHover.Label = _updateBtnTxt;
            updHover.NormalText = ColUpdateText;
            updHover.HoverText = Color.white;
            updateBtn.onClick.AddListener(() =>
            {
                try { Application.OpenURL(UpdateCheckerModule.ReleaseUrl); } catch { }
            });
            _updateBtnGo.SetActive(false);

            Button resetBtn = CreateButton(panel, "ResetBtn", "", 10, FontStyle.Bold, ColMuted, ColChipOff, out _resetBg, out _resetTxt, labelOffsetY: 1.6f);
            SetTopLeft((RectTransform)resetBtn.transform, PanelWidth - 88f, row2Y, 76f, 22f);
            PointerExitCallback resetExit = resetBtn.gameObject.AddComponent<PointerExitCallback>();
            resetExit.OnExit = () =>
            {
                if (_resetConfirmTimer > 0f)
                {
                    _resetConfirmTimer = 0f;
                    RefreshResetButton();
                }
            };
            resetBtn.onClick.AddListener(() =>
            {
                if (_resetConfirmTimer > 0f)
                {
                    _resetConfirmTimer = 0f;
                    ModConfig.ResetToDefaults();
                    AutoClickModule.ApplyPollingState();
                    AutoEmojiModule.ScheduleNext();
                    if (_panelRect != null)
                    {
                        _panelRect.anchoredPosition = new Vector2(ModConfig.MenuX.Value, -ModConfig.MenuY.Value);
                    }
                    ApplyScale(ModConfig.MenuScale.Value, save: false);
                    RefreshAll();
                }
                else
                {
                    _resetConfirmTimer = 4.0f;
                    RefreshResetButton();
                }
            });
        }

        private void RefreshResetButton()
        {
            if (_resetTxt == null || _resetBg == null) return;
            if (_resetConfirmTimer > 0f)
            {
                _resetTxt.text = Localization.ResetConfirmBtn;
                _resetTxt.color = Color.white;
                _resetBg.color = ColError;
            }
            else
            {
                _resetTxt.text = Localization.ResetBtn;
                _resetTxt.color = ColMuted;
                _resetBg.color = ColChipOff;
            }
        }

        private void RefreshAll()
        {
            if (_canvasGo == null) return;

            // Language buttons
            LanguageMode curLang = ModConfig.Language.Value;
            SetGlowState(_langEn, curLang == LanguageMode.English, "EN");
            SetGlowState(_langUa, curLang == LanguageMode.Ukrainian, "UA");
            SetGlowState(_langRu, curLang == LanguageMode.Russian, "RU");

            // Anti-Spy
            bool antiSpyOn = ModConfig.BlockRealInput.Value;
            _antiSpyTitle.text = Localization.AntiSpyTitle;
            ApplyHealth(_antiSpyDot, _antiSpyErr, SessionStats.AutoClick);
            SetGlowState(_antiSpyToggle, antiSpyOn, antiSpyOn ? Localization.On : Localization.Off);

            // AutoClick
            bool clickOn = ModConfig.AutoClickEnabled.Value;
            bool humanize = ModConfig.AutoClickHumanize.Value;
            bool boost = ModConfig.AutoClickBoost.Value;

            _clickTitle.text = Localization.AutoClickTitle;
            ApplyHealth(_clickDot, _clickErr, SessionStats.AutoClick);
            SetGlowState(_clickToggle, clickOn, clickOn ? Localization.On : Localization.Off);

            // Human typing simulation switch: visually OFF & dimmed/non-interactable while Boost is ON
            bool humanActive = humanize && !boost;
            SetSwitchState(_humanizeSwitch, Localization.HumanizeMode, humanActive, interactable: !boost);
            SetSwitchState(_boostSwitch, Localization.BoostMode, boost, interactable: true);

            if (!boost)
            {
                _clickSlider.Configure(
                    Localization.SpeedCpmLabel,
                    ModConfig.AutoClickNormalMin.Value,
                    ModConfig.AutoClickNormalMax.Value,
                    ModConfig.NormalCpmAbsMin,
                    ModConfig.NormalCpmAbsMax,
                    1.0f,
                    isInt: true,
                    ColSlider,
                    (min, max) =>
                    {
                        ModConfig.AutoClickNormalMin.Value = Mathf.RoundToInt(min);
                        ModConfig.AutoClickNormalMax.Value = Mathf.RoundToInt(max);
                    });
            }
            else
            {
                _clickSlider.Configure(
                    Localization.SpeedCpmLabel,
                    ModConfig.AutoClickBoostMin.Value,
                    ModConfig.AutoClickBoostMax.Value,
                    ModConfig.BoostCpmAbsMin,
                    ModConfig.BoostCpmAbsMax,
                    2.6f,
                    isInt: true,
                    ColGoldText,
                    (min, max) =>
                    {
                        ModConfig.AutoClickBoostMin.Value = Mathf.RoundToInt(min);
                        ModConfig.AutoClickBoostMax.Value = Mathf.RoundToInt(max);
                    });
            }

            // AutoChest
            bool cos = ModConfig.AutoChestCosmetic.Value;
            bool em = ModConfig.AutoChestEmote.Value;
            _chestTitle.text = Localization.AutoChestTitle;
            ApplyHealth(_chestDot, _chestErr, SessionStats.AutoChest);
            SetGlowState(_chestCosBtn, cos, Localization.CosmeticChest);
            SetGlowState(_chestEmBtn, em, Localization.EmoteChest);

            // AutoEmoji
            bool emojiOn = ModConfig.AutoEmojiEnabled.Value;
            _emojiTitle.text = Localization.AutoEmojiTitle;
            ApplyHealth(_emojiDot, _emojiErr, SessionStats.AutoEmoji);
            SetGlowState(_emojiToggle, emojiOn, emojiOn ? Localization.On : Localization.Off);
            _emojiSlider.Configure(
                Localization.EmojiIntervalLabel,
                ModConfig.AutoEmojiMinSec.Value,
                ModConfig.AutoEmojiMaxSec.Value,
                ModConfig.EmojiSecAbsMin,
                ModConfig.EmojiSecAbsMax,
                1.6f,
                isInt: false,
                ColSlider,
                (min, max) =>
                {
                    ModConfig.AutoEmojiMinSec.Value = min;
                    ModConfig.AutoEmojiMaxSec.Value = max;
                });

            // AutoCraft
            bool craftOn = ModConfig.AutoCraftEnabled.Value;
            bool bgCraft = ModConfig.AutoCraftBackground.Value;
            _craftTitle.text = Localization.AutoCraftTitle;
            ApplyHealth(_craftDot, _craftErr, SessionStats.AutoCraft);
            SetGlowState(_craftToggle, craftOn, craftOn ? Localization.On : Localization.Off);
            SetSwitchState(_craftBgSwitch, Localization.CraftBackground, bgCraft, interactable: true);

            _craftSlider.Configure(
                Localization.CraftDelayLabel,
                ModConfig.AutoCraftMinDelay.Value,
                ModConfig.AutoCraftMaxDelay.Value,
                ModConfig.CraftDelayAbsMin,
                ModConfig.CraftDelayAbsMax,
                1.0f,
                isInt: false,
                ColSlider,
                (min, max) =>
                {
                    ModConfig.AutoCraftMinDelay.Value = min;
                    ModConfig.AutoCraftMaxDelay.Value = max;
                });
            _craftSlider.SetInteractable(!bgCraft);

            _craftQualityLbl.text = Localization.CraftQualitiesLabel;
            for (int q = 0; q < 4; q++)
            {
                bool selected = ModConfig.IsQualitySelected(q);
                _qualityTxts[q].text = Localization.QualityName(q);
                _qualityTxts[q].fontStyle = selected ? FontStyle.Bold : FontStyle.Normal;
                _qualityTxts[q].color = selected ? Color.white : ColMuted;
                _qualityBgs[q].color = selected ? QualityColors[q] : ColChipOff;
            }

            _scaleValueText.text = $"{Mathf.RoundToInt(ModConfig.MenuScale.Value * 100f)}%";
            _footerHint.text = "v" + AutocatRunner.PluginVersion;
            RefreshResetButton();
            _lastClicks = -1;
            _lastCpmInt = -1;
            RefreshStatsOnly();
        }

        private void RefreshStatsOnly()
        {
            if (_canvasGo == null) return;

            bool showUpdate = UpdateCheckerModule.UpdateAvailable;
            string updateVer = UpdateCheckerModule.LatestVersion;
            if (showUpdate != _lastUpdateShown || updateVer != _lastUpdateVer)
            {
                _lastUpdateShown = showUpdate;
                _lastUpdateVer = updateVer;
                if (_updateBtnGo != null)
                {
                    _updateBtnGo.SetActive(showUpdate);
                    if (showUpdate && _updateBtnTxt != null)
                    {
                        _updateBtnTxt.text = "Update v" + updateVer;
                    }
                }
            }

            bool clickOn = ModConfig.AutoClickEnabled.Value;
            int cpmInt = clickOn ? Mathf.RoundToInt(SessionStats.CurrentCpm) : -1;
            if (clickOn != _lastClickOn || cpmInt != _lastCpmInt)
            {
                _lastClickOn = clickOn;
                _lastCpmInt = cpmInt;
                if (clickOn)
                {
                    string cpmStr = SessionStats.CurrentCpm >= 10000f
                        ? $"{SessionStats.CurrentCpm / 1000f:0.0}k"
                        : $"{SessionStats.CurrentCpm:0}";
                    _clickLiveCpm.text = $"{Localization.CurrentRatePrefix} {cpmStr} {Localization.CpmUnit}";
                }
                else
                {
                    _clickLiveCpm.text = string.Empty;
                }
            }

            if (SessionStats.Clicks != _lastClicks ||
                SessionStats.Chests != _lastChests ||
                SessionStats.Emotes != _lastEmotes ||
                SessionStats.Crafts != _lastCrafts)
            {
                _lastClicks = SessionStats.Clicks;
                _lastChests = SessionStats.Chests;
                _lastEmotes = SessionStats.Emotes;
                _lastCrafts = SessionStats.Crafts;
                _statsText.text =
                    $"{Localization.StatsClicks}: {SessionStats.Clicks}   " +
                    $"{Localization.StatsChests}: {SessionStats.Chests}   " +
                    $"{Localization.StatsEmotes}: {SessionStats.Emotes}   " +
                    $"{Localization.StatsCrafts}: {SessionStats.Crafts}";
            }
        }

        private static void ApplyHealth(Image dot, Text err, ModuleHealth health)
        {
            if (health.State == ModuleState.Error)
            {
                dot.color = ColError;
                err.text = Localization.StatusError;
                err.gameObject.SetActive(true);
            }
            else
            {
                dot.color = ColAccentText;
                err.gameObject.SetActive(false);
            }
        }

        private RectTransform CreateCard(RectTransform panel, string name, float y, float h)
        {
            GameObject borderGo = CreateRoundedBox(panel, name, ColCardBorder);
            RectTransform borderRt = (RectTransform)borderGo.transform;
            SetTopLeft(borderRt, 8f, y, PanelWidth - 16f, h);

            GameObject innerGo = CreateRoundedBox(borderRt, "Fill", ColCard);
            RectTransform innerRt = (RectTransform)innerGo.transform;
            innerRt.anchorMin = Vector2.zero;
            innerRt.anchorMax = Vector2.one;
            innerRt.anchoredPosition = Vector2.zero;
            innerRt.sizeDelta = new Vector2(-2f, -2f);
            return borderRt;
        }

        private GameObject CreateRoundedBox(Transform parent, string name, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            Image img = go.GetComponent<Image>();
            img.sprite = _sprRounded;
            img.type = Image.Type.Sliced;
            img.color = color;
            return go;
        }

        private Image CreateDot(RectTransform parent, string name, float size, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            Image img = go.GetComponent<Image>();
            img.sprite = _sprCircle;
            img.color = color;
            img.raycastTarget = false;
            ((RectTransform)go.transform).sizeDelta = new Vector2(size, size);
            return img;
        }

        private sealed class GlowButton
        {
            public Button Btn;
            public Image Border;
            public Image Bg;
            public Text Txt;
        }

        private GlowButton CreateGlowButton(RectTransform parent, string name, string label, int fontSize)
        {
            GameObject borderGo = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            borderGo.transform.SetParent(parent, false);
            Image borderImg = borderGo.GetComponent<Image>();
            borderImg.sprite = _sprRounded;
            borderImg.type = Image.Type.Sliced;
            borderImg.color = ColBtnOffBorder;

            GameObject innerGo = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            innerGo.transform.SetParent(borderGo.transform, false);
            Image innerImg = innerGo.GetComponent<Image>();
            innerImg.sprite = _sprRounded;
            innerImg.type = Image.Type.Sliced;
            innerImg.color = ColBtnOff;
            innerImg.raycastTarget = false;
            RectTransform innerRt = (RectTransform)innerGo.transform;
            innerRt.anchorMin = Vector2.zero;
            innerRt.anchorMax = Vector2.one;
            innerRt.anchoredPosition = Vector2.zero;
            innerRt.sizeDelta = new Vector2(-2f, -2f);

            Button btn = borderGo.GetComponent<Button>();
            btn.targetGraphic = borderImg;
            ColorBlock cb = btn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(1.12f, 1.12f, 1.12f, 1f);
            cb.pressedColor = new Color(0.86f, 0.86f, 0.86f, 1f);
            cb.selectedColor = Color.white;
            cb.fadeDuration = 0.08f;
            btn.colors = cb;

            Text txt = CreateText((RectTransform)borderGo.transform, "Label", fontSize, FontStyle.Bold, ColMuted, TextAnchor.MiddleCenter);
            txt.text = label;
            RectTransform trt = txt.rectTransform;
            trt.anchorMin = new Vector2(0.5f, 0.5f);
            trt.anchorMax = new Vector2(0.5f, 0.5f);
            trt.pivot = new Vector2(0.5f, 0.5f);
            trt.anchoredPosition = new Vector2(0f, 1.6f);
            trt.sizeDelta = Vector2.zero;

            return new GlowButton { Btn = btn, Border = borderImg, Bg = innerImg, Txt = txt };
        }

        private static void SetGlowState(GlowButton gb, bool on, string label)
        {
            if (gb == null) return;
            gb.Txt.text = label;
            gb.Txt.color = on ? Color.white : ColMuted;
            gb.Bg.color = on ? ColBtnOn : ColBtnOff;
            gb.Border.color = on ? ColBtnOnBorder : ColBtnOffBorder;
        }

        private sealed class ToggleSwitchRow
        {
            public CanvasGroup Group;
            public Button Btn;
            public Text Label;
            public Image TrackBg;
            public RectTransform KnobRt;
            public Color OnColor;
            public bool Initialized;
            public bool TargetOn;
            public float AnimT;
        }

        private ToggleSwitchRow CreateToggleSwitch(RectTransform parent, string name, float x, float y, float width, Color onColor)
        {
            GameObject rowGo = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(CanvasGroup));
            rowGo.transform.SetParent(parent, false);
            RectTransform rowRt = (RectTransform)rowGo.transform;
            SetTopLeft(rowRt, x, y, width, 22f);

            Image hitImg = rowGo.GetComponent<Image>();
            hitImg.color = new Color(0f, 0f, 0f, 0.004f);
            hitImg.raycastTarget = true;

            Button btn = rowGo.GetComponent<Button>();
            btn.transition = Selectable.Transition.None;
            btn.targetGraphic = hitImg;

            CanvasGroup cg = rowGo.GetComponent<CanvasGroup>();

            Text lbl = CreateText(rowRt, "Label", 11, FontStyle.Normal, ColMuted, TextAnchor.MiddleLeft);
            SetTextTopLeft(lbl.rectTransform, 0f, 0f, width - 44f, 22f);

            GameObject trackGo = new GameObject("Track", typeof(RectTransform), typeof(Image));
            trackGo.transform.SetParent(rowRt, false);
            Image trackImg = trackGo.GetComponent<Image>();
            trackImg.sprite = _sprRounded;
            trackImg.type = Image.Type.Sliced;
            trackImg.color = ColSwitchOff;
            trackImg.raycastTarget = false;
            RectTransform trackRt = (RectTransform)trackGo.transform;
            SetTopLeft(trackRt, width - 34f, 2f, 34f, 18f);

            GameObject knobGo = new GameObject("Knob", typeof(RectTransform), typeof(Image));
            knobGo.transform.SetParent(trackRt, false);
            Image knobImg = knobGo.GetComponent<Image>();
            knobImg.sprite = _sprCircle;
            knobImg.color = Color.white;
            knobImg.raycastTarget = false;
            RectTransform knobRt = (RectTransform)knobGo.transform;
            knobRt.anchorMin = new Vector2(0f, 0.5f);
            knobRt.anchorMax = new Vector2(0f, 0.5f);
            knobRt.pivot = new Vector2(0.5f, 0.5f);
            knobRt.sizeDelta = new Vector2(14f, 14f);
            knobRt.anchoredPosition = new Vector2(9f, 0f);

            return new ToggleSwitchRow { Group = cg, Btn = btn, Label = lbl, TrackBg = trackImg, KnobRt = knobRt, OnColor = onColor };
        }

        private static void SetSwitchState(ToggleSwitchRow sw, string label, bool on, bool interactable)
        {
            if (sw == null) return;
            sw.Label.text = label;
            sw.Label.color = on ? ColText : ColMuted;
            sw.TargetOn = on;
            if (!sw.Initialized)
            {
                sw.Initialized = true;
                sw.AnimT = on ? 1f : 0f;
                ApplySwitchVisual(sw);
            }
            sw.Btn.interactable = interactable;
            sw.Group.interactable = interactable;
            sw.Group.alpha = interactable ? 1f : 0.35f;
        }

        private static void AnimateSwitch(ToggleSwitchRow sw, float dt)
        {
            if (sw == null || !sw.Initialized) return;
            float target = sw.TargetOn ? 1f : 0f;
            float diff = target - sw.AnimT;
            if (Mathf.Abs(diff) <= 0.001f)
            {
                return;
            }
            float step = dt * 11f;
            if (step >= Mathf.Abs(diff))
            {
                sw.AnimT = target;
            }
            else
            {
                sw.AnimT += diff > 0f ? step : -step;
            }
            ApplySwitchVisual(sw);
        }

        private static void ApplySwitchVisual(ToggleSwitchRow sw)
        {
            // Smooth cubic ease for soft knob glide & color blend
            float t = Mathf.Clamp01(sw.AnimT);
            float e = t * t * (3f - 2f * t);
            sw.TrackBg.color = LerpColor(ColSwitchOff, sw.OnColor, e);
            sw.KnobRt.anchoredPosition = new Vector2(9f + 16f * e, 0f);
        }

        private static Color LerpColor(Color a, Color b, float t)
        {
            return new Color(
                a.r + (b.r - a.r) * t,
                a.g + (b.g - a.g) * t,
                a.b + (b.b - a.b) * t,
                a.a + (b.a - a.a) * t);
        }

        private Button CreateButton(
            RectTransform parent,
            string name,
            string label,
            int fontSize,
            FontStyle fontStyle,
            Color textColor,
            Color bgColor,
            out Image bgImg,
            out Text txt,
            float labelOffsetY = 1.6f)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            bgImg = go.GetComponent<Image>();
            bgImg.sprite = _sprRounded;
            bgImg.type = Image.Type.Sliced;
            bgImg.color = bgColor;

            Button btn = go.GetComponent<Button>();
            btn.targetGraphic = bgImg;
            ColorBlock cb = btn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(1.12f, 1.12f, 1.12f, 1f);
            cb.pressedColor = new Color(0.86f, 0.86f, 0.86f, 1f);
            cb.selectedColor = Color.white;
            cb.fadeDuration = 0.08f;
            btn.colors = cb;

            txt = CreateText((RectTransform)go.transform, "Label", fontSize, fontStyle, textColor, TextAnchor.MiddleCenter);
            txt.text = label;
            RectTransform trt = txt.rectTransform;
            trt.anchorMin = new Vector2(0.5f, 0.5f);
            trt.anchorMax = new Vector2(0.5f, 0.5f);
            trt.pivot = new Vector2(0.5f, 0.5f);
            trt.anchoredPosition = new Vector2(0f, labelOffsetY);
            trt.sizeDelta = Vector2.zero;
            return btn;
        }

        private Text CreateText(RectTransform parent, string name, int fontSize, FontStyle style, Color color, TextAnchor align)
        {
            // 1.5x oversampling: bilinear sweet spot (crisp glyphs, no blur and no pixel stair-stepping)
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            Text t = go.GetComponent<Text>();
            t.font = _font;
            t.fontSize = Mathf.RoundToInt(fontSize * TextOversample);
            t.fontStyle = style;
            t.color = color;
            t.alignment = align;
            t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.rectTransform.localScale = new Vector3(1f / TextOversample, 1f / TextOversample, 1f);
            return t;
        }

        private static void SetTextTopLeft(RectTransform rt, float x, float y, float w, float h)
        {
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(x, -y);
            rt.sizeDelta = new Vector2(w * TextOversample, h * TextOversample);
        }

        private static void SetTopLeft(RectTransform rt, float x, float y, float w, float h)
        {
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(x, -y);
            rt.sizeDelta = new Vector2(w, h);
        }

        private static void ClampPanelToScreen()
        {
            if (_panelRect == null) return;
            float s = (_canvas != null && _canvas.scaleFactor > 0.01f) ? _canvas.scaleFactor : BaseScale;
            float logicalW = Screen.width / s;
            float logicalH = Screen.height / s;
            float maxX = Mathf.Max(0f, logicalW - PanelWidth);
            float maxY = Mathf.Max(0f, logicalH - PanelHeight);
            float x = Mathf.Clamp(_panelRect.anchoredPosition.x, 0f, maxX);
            float y = Mathf.Clamp(-_panelRect.anchoredPosition.y, 0f, maxY);
            // Snap panel to whole physical pixels to eliminate subpixel text/border softening
            x = Mathf.Round(x * s) / s;
            y = Mathf.Round(y * s) / s;
            _panelRect.anchoredPosition = new Vector2(x, -y);
        }

        private static Texture2D MakeRoundedTex(int size, float radius, float pad)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                hideFlags = HideFlags.HideAndDontSave,
                filterMode = FilterMode.Bilinear
            };

            float maxCoord = size - 1f - pad;
            float minCoord = pad;
            const float aa = 1.6f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = 0f;
                    float dy = 0f;
                    if (x < minCoord + radius) dx = (minCoord + radius) - x;
                    else if (x > maxCoord - radius) dx = x - (maxCoord - radius);
                    if (y < minCoord + radius) dy = (minCoord + radius) - y;
                    else if (y > maxCoord - radius) dy = y - (maxCoord - radius);

                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float alpha = Mathf.Clamp01((radius - dist) / aa + 0.5f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
            tex.Apply(false, true);
            return tex;
        }

        private static Texture2D MakeCircleTex(int size)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                hideFlags = HideFlags.HideAndDontSave,
                filterMode = FilterMode.Bilinear
            };

            float c = (size - 1) * 0.5f;
            float outer = size * 0.5f - 4.5f; // clean transparent margin so circle edge is never clipped
            const float aa = 1.8f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dist = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c));
                    float alpha = Mathf.Clamp01((outer - dist) / aa + 0.5f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
            tex.Apply(false, true);
            return tex;
        }

        private void OnDestroy()
        {
            WindowHookModule.SetMenuRenderDemand(false);
            if (_canvasGo != null) Destroy(_canvasGo);
            if (_sprRounded != null) Destroy(_sprRounded);
            if (_sprCircle != null) Destroy(_sprCircle);
            if (_texRounded != null) Destroy(_texRounded);
            if (_texCircle != null) Destroy(_texCircle);
            if (_font != null) Destroy(_font);
            _canvas = null;
            _panelRect = null;
            _isOpen = false;
            _isWindowDragging = false;
        }

        private sealed class PointerExitCallback : MonoBehaviour, IPointerExitHandler
        {
            public System.Action OnExit;
            public void OnPointerExit(PointerEventData eventData) => OnExit?.Invoke();
        }

        private sealed class LinkHoverEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
        {
            public Text Label;
            public Color NormalText;
            public Color HoverText;

            public void OnPointerEnter(PointerEventData eventData)
            {
                if (Label != null) Label.color = HoverText;
            }

            public void OnPointerExit(PointerEventData eventData)
            {
                if (Label != null) Label.color = NormalText;
            }
        }

        private sealed class DragHandle : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
        {
            public RectTransform Target;
            private Vector2 _offset;

            public void OnBeginDrag(PointerEventData eventData)
            {
                if (Target == null) return;
                _isWindowDragging = true;
                Vector2 local;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(Target, eventData.position, eventData.pressEventCamera, out local);
                _offset = local;
            }

            public void OnDrag(PointerEventData eventData)
            {
                if (Target == null) return;
                RectTransform parent = Target.parent as RectTransform;
                if (parent == null) return;
                Vector2 parentLocal;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, eventData.position, eventData.pressEventCamera, out parentLocal);

                float maxX = Mathf.Max(0f, parent.rect.width - PanelWidth);
                float maxY = Mathf.Max(0f, parent.rect.height - PanelHeight);
                float x = Mathf.Clamp(parentLocal.x - _offset.x + parent.rect.width * 0.5f, 0f, maxX);
                float y = Mathf.Clamp(-(parentLocal.y - _offset.y - parent.rect.height * 0.5f), 0f, maxY);
                Target.anchoredPosition = new Vector2(x, -y);
            }

            public void OnEndDrag(PointerEventData eventData)
            {
                _isWindowDragging = false;
            }
        }
    }
}
