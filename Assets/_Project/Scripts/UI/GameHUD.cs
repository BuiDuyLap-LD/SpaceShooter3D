using System.Collections;
using SpaceShooter3D.Combat;
using SpaceShooter3D.Core;
using SpaceShooter3D.Enemies;
using SpaceShooter3D.Player;
using SpaceShooter3D.Progression;
using SpaceShooter3D.VFX;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShooter3D.UI
{
    /// <summary>
    /// Unified Home/Hangar (Tier 1..5 preview + Coin wallet) and In-Match HUD
    /// (Hull, Shield, 60s Survival Timer, Boss HP, EMP, Victory Rewards).
    /// </summary>
    public class GameHUD : MonoBehaviour
    {
        private GameObject _topBar;
        private Slider _hullBar;
        private RectTransform _playerLagFillRt;
        private float _playerTargetRatio = 1f;
        private float _playerLagRatio = 1f;
        private Slider _shieldBar;
        private Slider _xpBar;
        private TMP_Text _playerNameText;

        private GameObject _bossBarRoot;
        private Slider _bossBar;
        private RectTransform _bossLagFillRt;
        private float _bossTargetRatio = 1f;
        private float _bossLagRatio = 1f;
        private TMP_Text _bossNameText;
        private TMP_Text _bossHpText;
        private TMP_Text _bossBadgeText;

        private TMP_Text _hullText;
        private TMP_Text _shieldText;
        private TMP_Text _levelText;
        private TMP_Text _timerText;
        private Outline _timerPillOutline;
        private Slider _timerProgressBar;
        private Image _timerProgressFill;
        private readonly Image[] _timerBossMarkers = new Image[3];
        private TMP_Text _scoreText;
        private TMP_Text _waveText;
        private TMP_Text _empText;
        private Button _empButton;
        private Image _empBgImg;
        private Image _empRingFill;
        private static Sprite _roundedRectSprite;

        // Startup Splash Screen & Match Loading Screen
        private GameObject _splashPanel;
        private TMP_Text _splashTapLabel;
        private GameObject _loadingPanel;
        private TMP_Text _loadingStageText;
        private TMP_Text _loadingSubText;
        private TMP_Text _loadingShipText;
        private TMP_Text _loadingStatusText;
        private TMP_Text _loadingPercentText;
        private Slider _loadingBar;
        private bool _isLoadingMatch;
        private static bool _sessionSplashShown;

        // Home UI (clean demo-inspired hub: no inline shop/upgrade/weapon selection)
        private GameObject _startPanel;
        private TMP_Text _homeLevelText;
        private Slider _homeXpBar;
        private TMP_Text _homeCoinText;
        private TMP_Text _homeGemText;
        private TMP_Text _homeFooterText;

        // Separate Hangar Screen (Demo-style Ship Showcase + Gold Coin Subsystem Upgrades)
        private GameObject _hangarPanel;
        private TMP_Text _hangarLevelText;
        private TMP_Text _hangarCoinText;
        private TMP_Text _hangarGemText;
        private TMP_Text _shipTitleText;
        private TMP_Text _shipStatusBadge;
        private const int HangarStatSegmentCount = 12;
        private readonly Image[,] _hangarStatSegments = new Image[3, HangarStatSegmentCount];
        private readonly float[] _hangarStatMaxVals = { 90f, 500f, 12f };
        private readonly TMP_Text[] _hangarStatVals = new TMP_Text[3];
        private readonly Button[] _subSystemBtns = new Button[3];
        private readonly Outline[] _subSystemOutlines = new Outline[3];
        private readonly TMP_Text[] _subSystemLvTexts = new TMP_Text[3];
        private readonly Button[] _tierButtons = new Button[5];
        private readonly Image[] _tierButtonImages = new Image[5];
        private readonly Outline[] _tierButtonOutlines = new Outline[5];
        private readonly TMP_Text[] _tierButtonLabels = new TMP_Text[5];
        private Button _hangarUpgradeBtn;
        private TMP_Text _hangarUpgradeLbl;
        private int _previewTier = 1;
        private int _selectedSubSystem = 0; // 0 = Vũ khí (Damage), 1 = Động cơ (FireRate), 2 = Giáp (Hull)

        // Separate High-Tier Shop Screen (Demo-style Ship Showcase + Purple Gem Upgrades)
        private GameObject _shopPanel;
        private TMP_Text _shopCoinText;
        private TMP_Text _shopGemText;
        private GameObject _shopShipTabRoot;
        private GameObject _shopGearTabRoot;
        private GameObject _shopResearchTabRoot;
        private GameObject _shopItemsTabRoot;
        private GameObject _pausePanel;
        private TMP_Text _pauseMuteLbl;
        private TMP_Text _homeMuteLbl;
        private static bool _autoReplayNextLoad;
        private TMP_Text _shopRarityText;
        private Image _shopRibbonImg;
        private TMP_Text _shopShipNameText;
        private TMP_Text _shopShipDescText;
        private const int ShopStatSegmentCount = 12;
        private readonly Image[,] _shopStatSegments = new Image[4, ShopStatSegmentCount];
        private readonly Color[] _shopStatColors = { Palette.XpGem, Palette.PlayerLaser, Palette.EnemyPrimary, Palette.GoldAccent };
        private readonly float[] _shopStatMaxVals = { 550f, 250f, 80f, 12f };
        private readonly TMP_Text[] _shopStatVals = new TMP_Text[4];
        private Button _shopActionBtn;
        private Image _shopActionBtnImg;
        private TMP_Text _shopActionLbl;
        private TMP_Text _shopOwnedText;
        private readonly Button[] _shopThumbBtns = new Button[5];
        private readonly Image[] _shopThumbImgs = new Image[5];
        private readonly Outline[] _shopThumbOutlines = new Outline[5];
        private readonly TMP_Text[] _shopThumbLabels = new TMP_Text[5];
        private readonly Outline[] _shopTabOutlines = new Outline[4];
        private int _shopPreviewTier = 1;
        private int _shopActiveTab = 0; // 0 = Chiến cơ, 1 = Trang bị Gem, 2 = Nghiên cứu, 3 = Vật phẩm
        private readonly TMP_Text[] _gearLevelTexts = new TMP_Text[3];
        private readonly Slider[] _gearBars = new Slider[3];
        private readonly Button[] _gearBuyBtns = new Button[3];
        private readonly TMP_Text[] _gearBtnLabels = new TMP_Text[3];

        private readonly TMP_Text[] _researchLevelTexts = new TMP_Text[3];
        private readonly Slider[] _researchBars = new Slider[3];
        private readonly Button[] _researchBuyBtns = new Button[3];
        private readonly TMP_Text[] _researchBtnLabels = new TMP_Text[3];

        private readonly TMP_Text[] _shopItemCountTexts = new TMP_Text[3];
        private readonly Button[] _shopItemBuyBtns = new Button[3];
        private readonly TMP_Text[] _shopItemBtnLabels = new TMP_Text[3];

        private readonly Button[] _inMatchItemBtns = new Button[3];
        private readonly TMP_Text[] _inMatchItemLabels = new TMP_Text[3];
        private readonly Outline[] _inMatchItemOutlines = new Outline[3];

        // Separate Campaign Map Screen (6 Stages matching demo: AST-01..05 + AST-06 BASTION Boss)
        private GameObject _campaignPanel;
        private TMP_Text _campaignLevelText;
        private TMP_Text _campaignCoinText;
        private TMP_Text _campaignGemText;
        private TMP_Text _campaignDetailText;
        private Button _launchStageBtn;
        private TMP_Text _launchStageLbl;
        private readonly Button[] _stageNodeBtns = new Button[6];
        private readonly Image[] _stageNodeImgs = new Image[6];
        private readonly Outline[] _stageNodeOutlines = new Outline[6];
        private readonly TMP_Text[] _stageNodeLabels = new TMP_Text[6];
        private readonly TMP_Text[] _stageLockLabels = new TMP_Text[6];
        private readonly GameObject[] _stageStarGroups = new GameObject[6];
        private readonly Image[,] _stageStarIcons = new Image[6, 6];
        private int _selectedStage = 1;

        // Modals & Overlays
        private GameObject _levelUpPanel;
        private GameObject _endPanel;
        private GameObject _bossBanner;
        private TMP_Text _bossBannerText;
        private float _bossBannerTimer;
        private Image _damageFlashImg;
        private float _damageFlashAlpha;
        private float _scorePunchTimer;
        private TMP_Text _endTitle;
        private RectTransform _endCardRt;
        private Outline _endCardOutline;
        private Image _endBannerImg;
        private readonly Image[,] _endStarIcons = new Image[3, 2];
        private readonly Transform[] _endStarRoots = new Transform[3];
        private TMP_Text _endStatScore;
        private TMP_Text _endStatXp;
        private TMP_Text _endStatStars;
        private TMP_Text _endRewardCoins;
        private TMP_Text _endRewardGems;
        private TMP_Text _endWalletText;

        private TMP_Text _lvlBadgeText;
        private readonly Button[] _choiceButtons = new Button[3];
        private readonly Outline[] _choiceOutlines = new Outline[3];
        private readonly Image[] _choiceIconBorders = new Image[3];
        private readonly TMP_Text[] _choiceIconGlyphs = new TMP_Text[3];
        private readonly Image[] _choiceRarityPills = new Image[3];
        private readonly TMP_Text[] _choiceRarityTexts = new TMP_Text[3];
        private readonly TMP_Text[] _choiceLvTexts = new TMP_Text[3];
        private readonly TMP_Text[] _choiceTitles = new TMP_Text[3];
        private readonly TMP_Text[] _choiceDescs = new TMP_Text[3];
        private readonly Image[,] _choicePips = new Image[3, 5];
        private Button _rerollBtn;
        private TMP_Text _rerollLbl;
        private bool _rerolledThisLevel;

        private PlayerShipController _player;
        private HealthComponent _playerHealth;
        private UpgradeSystem _upgrades;
        private BossController _boss;

        private void Start()
        {
            _player = FindFirstObjectByType<PlayerShipController>();
            if (_player != null)
            {
                _playerHealth = _player.GetComponent<HealthComponent>();
                _playerHealth.HealthChanged += OnPlayerHealthChanged;
                _playerHealth.Damaged += OnPlayerDamaged;
            }

            _upgrades = FindFirstObjectByType<UpgradeSystem>();

            BuildHudHierarchy();

            if (GameLoop.Instance != null)
            {
                GameLoop.Instance.StateChanged += OnStateChanged;
                GameLoop.Instance.ScoreChanged += OnScoreChanged;
                GameLoop.Instance.TimerChanged += OnTimerChanged;
                GameLoop.Instance.XpChanged += OnXpChanged;
                GameLoop.Instance.WaveChanged += OnWaveChanged;
                GameLoop.Instance.StarsChanged += OnStarsChanged;
                OnStateChanged(GameLoop.Instance.State);
                OnTimerChanged(GameLoop.Instance.SurvivalTimeRemaining);
                OnXpChanged(GameLoop.Instance.Level, GameLoop.Instance.CurrentXp, GameLoop.Instance.XpToNextLevel);
                OnStarsChanged(GameLoop.Instance.MatchStars);
            }

            if (_playerHealth != null)
            {
                OnPlayerHealthChanged(_playerHealth.CurrentHull, _playerHealth.MaxHull, _playerHealth.CurrentShield, _playerHealth.MaxShield);
            }

            SelectPreviewTier(PlayerProfile.SelectedTier);

            if (_autoReplayNextLoad)
            {
                _autoReplayNextLoad = false;
                _sessionSplashShown = true;
                if (_splashPanel != null) _splashPanel.SetActive(false);
                BeginMatchWithLoading(PlayerProfile.SelectedStage);
            }
        }

        private void OnDestroy()
        {
            if (_playerHealth != null)
            {
                _playerHealth.HealthChanged -= OnPlayerHealthChanged;
                _playerHealth.Damaged -= OnPlayerDamaged;
            }
            if (GameLoop.Instance != null)
            {
                GameLoop.Instance.StateChanged -= OnStateChanged;
                GameLoop.Instance.ScoreChanged -= OnScoreChanged;
                GameLoop.Instance.TimerChanged -= OnTimerChanged;
                GameLoop.Instance.XpChanged -= OnXpChanged;
                GameLoop.Instance.WaveChanged -= OnWaveChanged;
                GameLoop.Instance.StarsChanged -= OnStarsChanged;
            }
        }

        private void OnPlayerDamaged() => _damageFlashAlpha = 0.28f;

        private void OnScoreChanged(int score)
        {
            if (_scoreText != null)
            {
                _scoreText.text = $"★ {score}";
                _scorePunchTimer = 0.16f;
            }
        }

        private void OnTimerChanged(float secondsRemaining)
        {
            if (_timerText == null) return;
            int total = Mathf.CeilToInt(secondsRemaining);
            int mins = total / 60;
            int secs = total % 60;
            _timerText.text = $"{mins:00}:{secs:00}";

            float duration = GameLoop.Instance != null ? Mathf.Max(1f, GameLoop.Instance.MatchDuration) : 240f;
            float elapsedRatio = Mathf.Clamp01(1f - (secondsRemaining / duration));
            if (_timerProgressBar != null)
                _timerProgressBar.value = elapsedRatio;

            bool bossActive = GameLoop.Instance != null && GameLoop.Instance.BossActive;
            Color stateColor;
            if (total <= 10)
            {
                float pulse = 0.72f + 0.28f * Mathf.PingPong(Time.unscaledTime * 4f, 1f);
                stateColor = new Color(Palette.EnemyPrimary.r, Palette.EnemyPrimary.g, Palette.EnemyPrimary.b, pulse);
            }
            else if (total <= 30 || bossActive)
            {
                stateColor = Palette.GoldAccent;
            }
            else
            {
                stateColor = Palette.PlayerLaser;
            }

            _timerText.color = stateColor;
            if (_timerPillOutline != null)
                _timerPillOutline.effectColor = new Color(stateColor.r, stateColor.g, stateColor.b, 0.90f);
            if (_timerProgressFill != null)
                _timerProgressFill.color = stateColor;

            float[] bossThresholds = { 0.31f, 0.65f, 0.95f };
            for (int i = 0; i < _timerBossMarkers.Length; i++)
            {
                if (_timerBossMarkers[i] == null) continue;
                bool reached = elapsedRatio >= bossThresholds[i] || (GameLoop.Instance != null && GameLoop.Instance.MatchStars > i);
                _timerBossMarkers[i].color = reached ? Palette.GoldAccent : Palette.EnemyPrimary;
            }
        }

        private void Update()
        {
            if (_splashPanel != null && _splashPanel.activeSelf && _splashTapLabel != null)
            {
                float alpha = 0.55f + 0.45f * Mathf.Sin(Time.unscaledTime * 3.2f);
                _splashTapLabel.color = new Color(Palette.OrangeAccent.r, Palette.OrangeAccent.g, Palette.OrangeAccent.b, alpha);
            }

            if (_player != null && _empText != null && _empButton != null)
            {
                string[] itemCodes = { "HP", "SHD", "ATK" };
                Color[] itemColors = { Palette.XpGem, Palette.PlayerLaser, Palette.GoldAccent };
                for (int i = 0; i < 3; i++)
                {
                    if (_inMatchItemBtns[i] == null) continue;
                    int count = PlayerProfile.GetSupportItemCount(i);
                    float cd = _player.GetItemCooldownRemaining(i);
                    bool ready = count > 0 && cd <= 0.01f;
                    _inMatchItemBtns[i].interactable = ready;
                    if (_inMatchItemLabels[i] != null)
                    {
                        _inMatchItemLabels[i].text = cd > 0.05f ? $"{itemCodes[i]}\n{cd:0}s" : $"{itemCodes[i]}\nx{count}";
                        _inMatchItemLabels[i].color = ready ? itemColors[i] : new Color(0.50f, 0.58f, 0.72f, 0.75f);
                    }
                    if (_inMatchItemOutlines[i] != null)
                        _inMatchItemOutlines[i].effectColor = ready ? itemColors[i] : new Color(0.22f, 0.28f, 0.42f, 0.65f);
                }
                if (_player.IsEmpReady)
                {
                    _empText.text = "EMP\nREADY";
                    _empText.color = Palette.PlayerLaser;
                    _empButton.interactable = true;
                    if (_empRingFill != null)
                    {
                        _empRingFill.fillAmount = 1f;
                        _empRingFill.color = Palette.PlayerLaser;
                    }
                    if (_empBgImg != null)
                        _empBgImg.color = new Color(0.06f, 0.14f, 0.28f, 0.96f);
                }
                else
                {
                    float rem = _player.EmpCooldownRemaining;
                    float total = Mathf.Max(0.1f, _player.EmpCooldownTotal);
                    float progress = 1f - Mathf.Clamp01(rem / total);
                    _empText.text = $"EMP\n{rem:0.0}s";
                    _empText.color = Palette.UiText;
                    _empButton.interactable = false;
                    if (_empRingFill != null)
                    {
                        _empRingFill.fillAmount = progress;
                        _empRingFill.color = Palette.PlayerLaser;
                    }
                    if (_empBgImg != null)
                        _empBgImg.color = new Color(0.04f, 0.07f, 0.15f, 0.90f);
                }
            }

            if (GameLoop.Instance != null && GameLoop.Instance.BossActive)
            {
                if (_boss == null)
                {
                    _boss = FindFirstObjectByType<BossController>();
                    if (_boss != null)
                    {
                        _boss.PhaseChanged += OnBossPhaseChanged;
                        _bossTargetRatio = 1f;
                        _bossLagRatio = 1f;
                        _damageFlashAlpha = Mathf.Max(_damageFlashAlpha, 0.36f);
                        if (_bossNameText != null)
                        {
                            _bossNameText.text = $"BOSS {_boss.BossTier} · {_boss.BossDisplayName}";
                        }
                        if (_bossBadgeText != null)
                            _bossBadgeText.text = _boss.BossTier >= 3 ? "BOSS" : $"B{_boss.BossTier}";

                        string msg = _boss.BossTier == 1
                            ? "BOSS 1 XUẤT HIỆN! (Hạ để đạt Sao 1)"
                            : (_boss.BossTier == 2
                                ? "BOSS 2 XUẤT HIỆN! (Hạ để đạt Sao 2)"
                                : "BOSS CUỐI XUẤT HIỆN! (Hạ để đạt Sao 3)");
                        ShowBossBanner(msg);
                    }
                }
                if (_boss != null && _boss.Health != null)
                {
                    _bossBarRoot.SetActive(true);
                    _bossTargetRatio = Mathf.Clamp01(_boss.Health.CurrentHull / Mathf.Max(1f, _boss.Health.MaxHull));
                    _bossBar.value = _bossTargetRatio;
                    if (_bossHpText != null)
                        _bossHpText.text = $"{Mathf.CeilToInt(_boss.Health.CurrentHull)}/{Mathf.CeilToInt(_boss.Health.MaxHull)}";
                }
            }
            else if (_bossBarRoot != null)
            {
                _bossBarRoot.SetActive(false);
                _boss = null;
            }

            // Smooth gold damage-lag trail for Player & Boss health bars
            if (_playerLagFillRt != null)
            {
                _playerLagRatio = _playerLagRatio > _playerTargetRatio
                    ? Mathf.MoveTowards(_playerLagRatio, _playerTargetRatio, Time.unscaledDeltaTime * 0.55f)
                    : _playerTargetRatio;
                _playerLagFillRt.anchorMax = new Vector2(_playerLagRatio, 1f);
            }
            if (_bossLagFillRt != null)
            {
                _bossLagRatio = _bossLagRatio > _bossTargetRatio
                    ? Mathf.MoveTowards(_bossLagRatio, _bossTargetRatio, Time.unscaledDeltaTime * 0.55f)
                    : _bossTargetRatio;
                _bossLagFillRt.anchorMax = new Vector2(_bossLagRatio, 1f);
            }

            if (_bossBanner != null && _bossBanner.activeSelf)
            {
                _bossBannerTimer -= Time.deltaTime;
                if (_bossBannerTimer <= 0f)
                    _bossBanner.SetActive(false);
            }

            if (_damageFlashImg != null && _damageFlashAlpha > 0f)
            {
                _damageFlashAlpha = Mathf.Max(0f, _damageFlashAlpha - Time.unscaledDeltaTime * 1.15f);
                Color c = Palette.EnemyPrimary;
                c.a = _damageFlashAlpha;
                _damageFlashImg.color = c;
            }

            if (_scoreText != null)
            {
                if (_scorePunchTimer > 0f)
                {
                    _scorePunchTimer -= Time.unscaledDeltaTime;
                    _scoreText.transform.localScale = Vector3.one * (1f + (_scorePunchTimer / 0.16f) * 0.22f);
                }
                else if (_scoreText.transform.localScale != Vector3.one)
                {
                    _scoreText.transform.localScale = Vector3.one;
                }
            }
        }

        private void OnPlayerHealthChanged(float hull, float maxHull, float shield, float maxShield)
        {
            _playerTargetRatio = Mathf.Clamp01(hull / Mathf.Max(1f, maxHull));
            if (_hullBar != null) _hullBar.value = _playerTargetRatio;
            if (_shieldBar != null) _shieldBar.value = maxShield > 0f ? shield / maxShield : 0f;
            if (_hullText != null) _hullText.text = $"{Mathf.CeilToInt(hull)}/{Mathf.CeilToInt(maxHull)}";
            if (_shieldText != null) _shieldText.text = $"SHD {Mathf.CeilToInt(shield)}";
        }

        private void OnXpChanged(int level, int cur, int req)
        {
            bool capped = GameLoop.Instance != null && GameLoop.Instance.LevelUpsUsedThisMatch >= GameLoop.Instance.MaxLevelUpsPerMatch;
            if (_levelText != null) _levelText.text = capped ? "MAX" : $"LV {level}";
            if (_xpBar != null) _xpBar.value = capped ? 1f : (float)cur / Mathf.Max(1, req);
        }

        private void OnWaveChanged(int wave, int total)
        {
            if (_waveText != null)
            {
                string stars = FormatStars(GameLoop.Instance != null ? GameLoop.Instance.MatchStars : 0);
                _waveText.text = GameLoop.Instance != null && GameLoop.Instance.BossActive
                    ? $"BOSS {GameLoop.Instance.ActiveBossTier} · {stars}"
                    : $"WAVE {wave}/{total} · {stars}";
            }
        }

        private void OnStarsChanged(int stars)
        {
            if (GameLoop.Instance != null)
                OnWaveChanged(GameLoop.Instance.WaveIndex, GameLoop.Instance.TotalWaves);
        }

        private static string FormatStars(int stars)
        {
            int s = Mathf.Clamp(stars, 0, 3);
            return $"{s}/3 SAO";
        }

        private void OnBossPhaseChanged(bool phaseTwo)
        {
            if (phaseTwo)
                ShowBossBanner("INVASION MOTHERSHIP: Core... exposed...");
        }

        private void ShowBossBanner(string message)
        {
            if (_bossBanner == null || _bossBannerText == null) return;
            _bossBannerText.text = message;
            _bossBanner.SetActive(true);
            _bossBannerTimer = 3.0f;
        }

        private void OnStateChanged(RunState state)
        {
            bool isHome = state == RunState.Ready;
            bool isCombat = state == RunState.Running || state == RunState.LevelUp;

            bool showSplash = isHome && !_sessionSplashShown && _splashPanel != null;
            if (_splashPanel != null)
                _splashPanel.SetActive(showSplash);
            _startPanel.SetActive(isHome && !showSplash);
            if (!isHome && _hangarPanel != null)
                _hangarPanel.SetActive(false);
            if (!isHome && _shopPanel != null)
                _shopPanel.SetActive(false);
            if (!isHome && _campaignPanel != null)
                _campaignPanel.SetActive(false);
            if (!isHome && _loadingPanel != null)
                _loadingPanel.SetActive(false);
            _topBar.SetActive(isCombat);
            _empButton.gameObject.SetActive(isCombat);
            for (int i = 0; i < 3; i++)
                if (_inMatchItemBtns[i] != null) _inMatchItemBtns[i].gameObject.SetActive(isCombat);
            _levelUpPanel.SetActive(state == RunState.LevelUp);
            _endPanel.SetActive(state == RunState.Won || state == RunState.Lost);

            if (isHome)
            {
                RefreshHomeHeader();
            }
            else if (isCombat)
            {
                if (_playerNameText != null)
                    _playerNameText.text = PlayerProfile.GetTierInfo(PlayerProfile.SelectedTier).shipName;
            }
            else if (state == RunState.LevelUp && _upgrades != null)
            {
                SpaceAudio.Instance?.PlayLevelUp();
                _rerolledThisLevel = false;
                if (_rerollBtn != null) _rerollBtn.interactable = true;
                _upgrades.RollChoices();
                RefreshChoices();
            }
            else if (state == RunState.Won || state == RunState.Lost)
            {
                bool won = state == RunState.Won;
                Color theme = won ? Palette.GoldAccent : Palette.EnemyPrimary;
                if (_endCardOutline != null) _endCardOutline.effectColor = theme;
                if (_endBannerImg != null) _endBannerImg.color = theme;
                _endTitle.text = won ? "CHIẾN THẮNG!" : "PHI THUYỀN ĐÃ HỎNG";
                _endTitle.color = Palette.VoidBg;

                int matchCoins = GameLoop.Instance?.MatchCoins ?? 0;
                int bonus = GameLoop.Instance?.VictoryBonusAwarded ?? 0;
                int stageGems = GameLoop.Instance?.StageGemsAwarded ?? 0;
                int xpAwarded = GameLoop.Instance?.PlayerXpAwarded ?? 0;
                int levelsGained = GameLoop.Instance?.PlayerLevelsGained ?? 0;
                int levelGems = GameLoop.Instance?.LevelUpGemsAwarded ?? 0;
                int score = GameLoop.Instance?.Score ?? 0;
                int matchStars = GameLoop.Instance?.MatchStars ?? 0;

                Color dimStar = new Color(0.24f, 0.30f, 0.43f, 0.9f);
                for (int s = 0; s < 3; s++)
                {
                    Color sc = s < matchStars ? Palette.GoldAccent : dimStar;
                    if (_endStarIcons[s, 0] != null) _endStarIcons[s, 0].color = sc;
                    if (_endStarIcons[s, 1] != null) _endStarIcons[s, 1].color = sc;
                }

                if (_endStatScore != null) _endStatScore.text = $"{score:N0}";
                if (_endStatXp != null) _endStatXp.text = $"+{xpAwarded} EXP";
                if (_endStatStars != null) _endStatStars.text = $"{matchStars} / 3";

                int totalCoinsEarned = matchCoins + bonus;
                if (_endRewardCoins != null)
                    _endRewardCoins.text = won ? $"+{totalCoinsEarned:N0} xu\n(Nhặt +{matchCoins} · Màn +{bonus})" : $"+{totalCoinsEarned:N0} xu\n(Nhặt trong trận)";

                int totalGemsEarned = stageGems + levelGems;
                if (_endRewardGems != null)
                {
                    _endRewardGems.text = totalGemsEarned > 0
                        ? $"+{totalGemsEarned:N0} gem\n(Mốc +{stageGems} · Cấp +{levelGems})"
                        : "+0 gem\n(Lên cấp / Boss để nhận)";
                }

                if (_endWalletText != null)
                {
                    string lvUpTag = levelsGained > 0 ? $"<color=#FFD147>LÊN {levelsGained} CẤP (LV {PlayerProfile.PlayerLevel})!</color>  ·  " : "";
                    _endWalletText.text = $"{lvUpTag}Ví hiện có: {PlayerProfile.Coins:N0} xu  |  {PlayerProfile.Gems:N0} gem";
                }

                StartCoroutine(PlayEndCelebration(won, matchStars));
            }
        }

        private void RefreshHomeHeader()
        {
            int lv = PlayerProfile.PlayerLevel;
            int xp = PlayerProfile.PlayerXp;
            int req = PlayerProfile.GetXpForNextPlayerLevel(lv);
            if (_homeLevelText != null)
                _homeLevelText.text = $"LV {lv}";
            if (_homeXpBar != null)
                _homeXpBar.value = (float)xp / Mathf.Max(1, req);
            if (_homeCoinText != null)
                _homeCoinText.text = $"{PlayerProfile.Coins:N0} xu";
            if (_homeGemText != null)
                _homeGemText.text = $"{PlayerProfile.Gems:N0} gem";
            if (_homeFooterText != null)
                _homeFooterText.text = $"Cấp {lv} ({xp}/{req} EXP)  ·  Chiến dịch: {PlayerProfile.GetCompletedStageCount()}/{PlayerProfile.CampaignStages.Length} hoàn thành";
        }

        private void SelectPreviewTier(int tier)
        {
            _previewTier = Mathf.Clamp(tier, 1, 5);
            ShipTierInfo info = PlayerProfile.GetTierInfo(_previewTier);
            if (info.isUnlocked)
            {
                PlayerProfile.SelectedTier = _previewTier;
                _player?.ApplyProfileStats();
            }
            else
            {
                _player?.RefreshVisualModel(_previewTier);
            }

            if (_shipTitleText != null)
                _shipTitleText.text = info.shipName;

            int totalLv = PlayerProfile.GetStatLevel(ShipStatType.Damage)
                        + PlayerProfile.GetStatLevel(ShipStatType.FireRate)
                        + PlayerProfile.GetStatLevel(ShipStatType.Hull);
            if (_shipStatusBadge != null)
            {
                string rank = info.tier == 1 ? "Hạng B" : (info.tier == 2 ? "Hạng A" : (info.tier == 3 ? "Hạng S" : "Hạng SS"));
                _shipStatusBadge.text = info.isUnlocked
                    ? $"{rank} · Cấp {totalLv} / 15"
                    : $"{rank} · Chưa mở khóa (Mở bằng Gem trong Cửa Hàng)";
                _shipStatusBadge.color = info.isUnlocked ? Palette.GoldAccent : Palette.PurpleGem;
            }

            for (int i = 0; i < 5; i++)
            {
                if (_tierButtonImages[i] == null) continue;
                int t = i + 1;
                ShipTierInfo st = PlayerProfile.GetTierInfo(t);
                bool selected = t == _previewTier;
                _tierButtonImages[i].color = selected
                    ? new Color(0.07f, 0.14f, 0.30f, 0.98f)
                    : new Color(0.04f, 0.08f, 0.18f, 0.92f);
                if (_tierButtonOutlines[i] != null)
                {
                    _tierButtonOutlines[i].effectColor = selected ? Palette.PlayerLaser : Palette.HullSecondary;
                    _tierButtonOutlines[i].effectDistance = selected ? new Vector2(3.5f, -3.5f) : new Vector2(2f, -2f);
                }
                if (_tierButtonLabels[i] != null)
                    _tierButtonLabels[i].color = st.isUnlocked ? Palette.UiText : new Color(0.55f, 0.62f, 0.74f, 0.85f);
            }
        }

        private void RefreshChoices()
        {
            if (_lvlBadgeText != null && GameLoop.Instance != null)
                _lvlBadgeText.text = $"Lv {GameLoop.Instance.Level}";

            for (int i = 0; i < 3; i++)
            {
                if (i < _upgrades.CurrentChoices.Count)
                {
                    var opt = _upgrades.CurrentChoices[i];
                    bool isRare = opt.rarity == "RARE";
                    Color accent = isRare ? Palette.PlayerLaser : new Color(0.45f, 0.56f, 0.74f, 1f);

                    if (_choiceOutlines[i] != null)
                    {
                        _choiceOutlines[i].effectColor = isRare ? Palette.PlayerLaser : Palette.HullSecondary;
                        _choiceOutlines[i].effectDistance = isRare ? new Vector2(3.5f, -3.5f) : new Vector2(2f, -2f);
                    }
                    if (_choiceIconBorders[i] != null)
                        _choiceIconBorders[i].color = new Color(accent.r * 0.25f, accent.g * 0.25f, accent.b * 0.25f, 0.95f);
                    if (_choiceIconGlyphs[i] != null)
                    {
                        _choiceIconGlyphs[i].text = opt.id switch
                        {
                            "cannon_dmg" => "ATK",
                            "fire_rate" => "SPD",
                            "attack_drone" => "DRN",
                            "spread_shot" => "3X",
                            "hull_repair" => "+HP",
                            _ => "EMP"
                        };
                        _choiceIconGlyphs[i].color = accent;
                    }
                    if (_choiceRarityPills[i] != null)
                        _choiceRarityPills[i].color = isRare ? new Color(0.08f, 0.42f, 0.58f, 0.95f) : new Color(0.20f, 0.26f, 0.38f, 0.95f);
                    if (_choiceRarityTexts[i] != null)
                        _choiceRarityTexts[i].text = opt.rarity;
                    if (_choiceLvTexts[i] != null)
                        _choiceLvTexts[i].text = $"LV {opt.currentStacks + 1}/{opt.maxStacks}";

                    _choiceTitles[i].text = opt.title;
                    _choiceDescs[i].text = opt.description;

                    int nextStack = opt.currentStacks + 1;
                    for (int p = 0; p < 5; p++)
                    {
                        if (_choicePips[i, p] == null) continue;
                        bool active = p < opt.maxStacks;
                        _choicePips[i, p].gameObject.SetActive(active);
                        if (active)
                        {
                            _choicePips[i, p].color = p < nextStack
                                ? (isRare ? Palette.PlayerLaser : Palette.GoldAccent)
                                : new Color(0.20f, 0.26f, 0.38f, 0.9f);
                        }
                    }

                    _choiceButtons[i].gameObject.SetActive(true);
                }
                else
                {
                    _choiceButtons[i].gameObject.SetActive(false);
                }
            }
        }

        private void BuildHudHierarchy()
        {
            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 0.5f;
            gameObject.AddComponent<GraphicRaycaster>();

            // Fullscreen red damage flash overlay
            var flashObj = CreatePanel("DamageFlash", transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(Palette.EnemyPrimary.r, Palette.EnemyPrimary.g, Palette.EnemyPrimary.b, 0f));
            _damageFlashImg = flashObj.GetComponent<Image>();
            _damageFlashImg.raycastTarget = false;

            // Top Combat HUD bar (Left: Stylized Green Player Bar | Right: Stylized Red Boss Bar | Center-Bottom: Timer/Score/Wave)
            _topBar = CreatePanel("TopBar", transform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -172f), new Vector2(0f, 0f), new Color(0.03f, 0.05f, 0.12f, 0.72f));

            // LEFT: Stylized Player Health Bar (Green + Gold damage-lag + Emblem + Nameplate)
            var playerHpGroup = CreatePanel("PlayerHpGroup", _topBar.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(22f, -104f), new Vector2(490f, -14f), new Color(0f, 0f, 0f, 0f));
            playerHpGroup.GetComponent<Image>().raycastTarget = false;

            _hullBar = CreateStylizedBar("HullBar", playerHpGroup.transform, new Vector2(48f, -26f), new Vector2(396f, 30f), Palette.XpGem, Palette.XpGem, out _playerLagFillRt);
            _hullText = CreateCenteredLabel("HullText", _hullBar.transform, Vector2.zero, new Vector2(360f, 28f), "125/125", 20, Palette.UiText);
            _hullText.fontStyle = FontStyles.Bold;

            _shieldBar = CreateBar("ShieldBar", playerHpGroup.transform, new Vector2(54f, -49f), new Vector2(290f, 9f), Palette.PlayerLaser);
            _shieldText = CreateLabel("ShieldText", playerHpGroup.transform, new Vector2(352f, -49f), new Vector2(110f, 22f), "SHD 40", 16, Palette.PlayerLaser);
            _shieldText.fontStyle = FontStyles.Bold;

            var playerNameBg = CreatePanel("PlayerNameBg", playerHpGroup.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(54f, -86f), new Vector2(340f, -58f), new Color(0.06f, 0.10f, 0.22f, 0.92f));
            _playerNameText = CreateLabel("PlayerNameTxt", playerNameBg.transform, new Vector2(16f, -14f), new Vector2(270f, 24f), "STAR SPARROW MK-I", 17, new Color(0.76f, 0.88f, 1f, 0.95f));
            _playerNameText.fontStyle = FontStyles.Bold;

            var playerEmblem = CreatePill("PlayerEmblem", playerHpGroup.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(32f, -38f), new Vector2(58f, 58f), new Color(0.06f, 0.14f, 0.28f, 0.98f), Palette.XpGem);
            _levelText = CreateCenteredLabel("LevelText", playerEmblem.transform, Vector2.zero, new Vector2(54f, 44f), "LV 1", 18, Palette.GoldAccent);
            _levelText.fontStyle = FontStyles.Bold;

            _xpBar = CreateBar("XpBar", playerHpGroup.transform, new Vector2(54f, -94f), new Vector2(286f, 6f), Palette.GoldAccent);
            bool showRoguelite = GameLoop.Instance != null && GameLoop.Instance.IsRogueliteEnabled;
            _xpBar.gameObject.SetActive(showRoguelite);

            // RIGHT: Stylized Boss Health Bar (Red + Gold damage-lag + Emblem + Nameplate; ONLY visible for 3 main Bosses)
            _bossBarRoot = CreatePanel("BossBarRoot", _topBar.transform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-490f, -104f), new Vector2(-22f, -14f), new Color(0f, 0f, 0f, 0f));
            _bossBarRoot.GetComponent<Image>().raycastTarget = false;

            _bossBar = CreateStylizedBar("BossBar", _bossBarRoot.transform, new Vector2(22f, -26f), new Vector2(396f, 30f), Palette.EnemyPrimary, Palette.BossAccent, out _bossLagFillRt);
            _bossHpText = CreateCenteredLabel("BossHpText", _bossBar.transform, Vector2.zero, new Vector2(360f, 28f), "1600/1600", 20, Palette.UiText);
            _bossHpText.fontStyle = FontStyles.Bold;

            var bossNameBg = CreatePanel("BossNameBg", _bossBarRoot.transform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-340f, -84f), new Vector2(-54f, -52f), new Color(0.14f, 0.04f, 0.10f, 0.94f));
            _bossNameText = CreateLabel("BossNameTxt", bossNameBg.transform, new Vector2(10f, -16f), new Vector2(265f, 26f), "BOSS 1 · VANGUARD", 18, new Color(1f, 0.78f, 0.82f, 0.98f));
            _bossNameText.fontStyle = FontStyles.Bold;
            _bossNameText.alignment = TextAlignmentOptions.MidlineRight;

            var bossEmblem = CreatePill("BossEmblem", _bossBarRoot.transform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-32f, -38f), new Vector2(58f, 58f), new Color(0.22f, 0.05f, 0.12f, 0.98f), Palette.EnemyPrimary);
            _bossBadgeText = CreateCenteredLabel("BossBadgeTxt", bossEmblem.transform, Vector2.zero, new Vector2(54f, 44f), "BOSS", 16, Palette.GoldAccent);
            _bossBadgeText.fontStyle = FontStyles.Bold;
            _bossBarRoot.SetActive(false);

            // Second Row: Pause Button + Stylized Pill Timer with 3-Boss Progress Bar, Score & Wave/Stars
            var pauseBtn = CreateOutlinedButton("PauseBtn", _topBar.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(-148f, -54f), new Vector2(64f, 64f), new Color(0.04f, 0.08f, 0.19f, 0.94f), Palette.PlayerLaser, out TMP_Text pauseLbl);
            pauseLbl.text = "||";
            pauseLbl.fontSize = 26;
            pauseLbl.fontStyle = FontStyles.Bold;
            pauseBtn.onClick.AddListener(OpenPauseMenu);

            var timerPill = CreatePill("TimerPill", _topBar.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -54f), new Vector2(192f, 68f), new Color(0.04f, 0.08f, 0.19f, 0.94f), Palette.PlayerLaser);
            _timerPillOutline = timerPill.GetComponent<Outline>();

            _timerText = CreateCenteredLabel("TimerText", timerPill.transform, new Vector2(0f, 10f), new Vector2(170f, 36f), "04:00", 29, Palette.PlayerLaser);
            _timerText.fontStyle = FontStyles.Bold;
            _timerText.raycastTarget = false;

            _timerProgressBar = CreateBar("TimerProgressBar", timerPill.transform, new Vector2(16f, -52f), new Vector2(160f, 7f), Palette.PlayerLaser);
            _timerProgressBar.maxValue = 1f;
            _timerProgressBar.value = 0f;
            if (_timerProgressBar.fillRect != null)
                _timerProgressFill = _timerProgressBar.fillRect.GetComponent<Image>();

            float[] bossMarkerAnchors = { 0.31f, 0.65f, 0.96f };
            for (int i = 0; i < 3; i++)
            {
                var markerGo = new GameObject($"BossMarker_{i}", typeof(RectTransform), typeof(Image));
                markerGo.transform.SetParent(_timerProgressBar.transform, false);
                var mRt = markerGo.GetComponent<RectTransform>();
                mRt.anchorMin = new Vector2(bossMarkerAnchors[i], 0.5f);
                mRt.anchorMax = new Vector2(bossMarkerAnchors[i], 0.5f);
                mRt.anchoredPosition = Vector2.zero;
                mRt.sizeDelta = new Vector2(10f, 10f);
                mRt.localRotation = Quaternion.Euler(0f, 0f, 45f);
                var mImg = markerGo.GetComponent<Image>();
                mImg.color = Palette.EnemyPrimary;
                mImg.raycastTarget = false;
                _timerBossMarkers[i] = mImg;
            }
            _scoreText = CreateLabel("ScoreText", _topBar.transform, new Vector2(30f, -138f), new Vector2(240f, 32f), "★ 0", 24, Palette.GoldAccent);
            _scoreText.fontStyle = FontStyles.Bold;
            _waveText = CreateLabel("WaveText", _topBar.transform, new Vector2(0f, -138f), new Vector2(340f, 32f), "WAVE 1/3 · 0/3 SAO", 22, Palette.UiText);
            var waveRt = _waveText.GetComponent<RectTransform>();
            waveRt.anchorMin = new Vector2(1f, 1f);
            waveRt.anchorMax = new Vector2(1f, 1f);
            waveRt.pivot = new Vector2(1f, 0.5f);
            waveRt.anchoredPosition = new Vector2(-30f, -138f);
            _waveText.alignment = TextAlignmentOptions.MidlineRight;
            _waveText.fontStyle = FontStyles.Bold;

            // Boss dialogue / warning toast
            _bossBanner = CreatePanel("BossBanner", transform, new Vector2(0.1f, 0f), new Vector2(0.9f, 0f), new Vector2(0f, 220f), new Vector2(0f, 300f), new Color(0.08f, 0.04f, 0.14f, 0.90f));
            _bossBannerText = CreateCenteredLabel("BossBannerText", _bossBanner.transform, Vector2.zero, new Vector2(800, 64), "", 26, Palette.GoldAccent);
            _bossBanner.SetActive(false);

            // Circular Radial-Fill EMP Button bottom right
            _empButton = CreateButton("EmpButton", transform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-118f, 118f), new Vector2(160f, 160f), new Color(0.06f, 0.14f, 0.28f, 0.96f), out _empText);
            _empBgImg = _empButton.GetComponent<Image>();
            _empBgImg.sprite = CreateCircleSprite(false);
            _empBgImg.type = Image.Type.Simple;

            var trackGo = new GameObject("EmpRingTrack", typeof(RectTransform), typeof(Image));
            trackGo.transform.SetParent(_empButton.transform, false);
            var trackRt = trackGo.GetComponent<RectTransform>();
            trackRt.anchorMin = Vector2.zero;
            trackRt.anchorMax = Vector2.one;
            trackRt.offsetMin = Vector2.zero;
            trackRt.offsetMax = Vector2.zero;
            var trackImg = trackGo.GetComponent<Image>();
            trackImg.sprite = CreateCircleSprite(true);
            trackImg.color = new Color(0.18f, 0.26f, 0.44f, 0.85f);
            trackImg.raycastTarget = false;

            var ringGo = new GameObject("EmpRingFill", typeof(RectTransform), typeof(Image));
            ringGo.transform.SetParent(_empButton.transform, false);
            var ringRt = ringGo.GetComponent<RectTransform>();
            ringRt.anchorMin = Vector2.zero;
            ringRt.anchorMax = Vector2.one;
            ringRt.offsetMin = Vector2.zero;
            ringRt.offsetMax = Vector2.zero;
            _empRingFill = ringGo.GetComponent<Image>();
            _empRingFill.sprite = CreateCircleSprite(true);
            _empRingFill.type = Image.Type.Filled;
            _empRingFill.fillMethod = Image.FillMethod.Radial360;
            _empRingFill.fillOrigin = (int)Image.Origin360.Top;
            _empRingFill.fillClockwise = true;
            _empRingFill.fillAmount = 1f;
            _empRingFill.color = Palette.PlayerLaser;
            _empRingFill.raycastTarget = false;

            _empText.transform.SetAsLastSibling();
            _empText.text = "EMP\nREADY";
            _empText.fontSize = 23;
            _empText.fontStyle = FontStyles.Bold;
            _empText.color = Palette.PlayerLaser;
            _empButton.onClick.AddListener(() => _player?.TriggerEmpPulse());

            // 3 Quick Support Item Circular Buttons at bottom-left
            string[] quickCodes = { "HP\nx0", "SHD\nx0", "ATK\nx0" };
            Color[] quickCols = { Palette.XpGem, Palette.PlayerLaser, Palette.GoldAccent };
            for (int i = 0; i < 3; i++)
            {
                int itemIdx = i;
                var iBtn = CreateOutlinedButton($"QuickItemBtn_{i}", transform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(82f + i * 116f, 96f), new Vector2(98f, 98f), new Color(0.05f, 0.10f, 0.22f, 0.94f), quickCols[i], out TMP_Text iLbl);
                var iImg = iBtn.GetComponent<Image>();
                iImg.sprite = CreateCircleSprite(false);
                iImg.type = Image.Type.Simple;
                iLbl.text = quickCodes[i];
                iLbl.fontSize = 20;
                iLbl.fontStyle = FontStyles.Bold;
                iLbl.color = quickCols[i];
                _inMatchItemBtns[i] = iBtn;
                _inMatchItemLabels[i] = iLbl;
                _inMatchItemOutlines[i] = iBtn.GetComponent<Outline>();
                iBtn.onClick.AddListener(() => _player?.TryUseSupportItem(itemIdx));
            }

            // HOME SCREEN (Clean demo-inspired hub: top LV/Xu/Gem pills, title, 3D ship center, 3 navigation buttons)
            _startPanel = CreatePanel("StartPanel", transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.02f, 0.04f, 0.10f, 0.14f));

            // Top Resource & Level Pill Bar
            var topPillRow = CreatePanel("HomeTopBar", _startPanel.transform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -155f), new Vector2(0f, 0f), new Color(0f, 0f, 0f, 0f));
            topPillRow.GetComponent<Image>().raycastTarget = false;

            var lvPill = CreatePill("LevelPill", topPillRow.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(145f, 10f), new Vector2(190f, 62f), new Color(0.05f, 0.09f, 0.20f, 0.92f), Palette.PlayerLaser);
            _homeLevelText = CreateCenteredLabel("HomeLevelText", lvPill.transform, Vector2.zero, new Vector2(170f, 52f), "LV 1", 28, Palette.UiText);
            _homeLevelText.fontStyle = FontStyles.Bold;

            _homeXpBar = CreateBar("HomeXpBar", topPillRow.transform, new Vector2(52f, -112f), new Vector2(186f, 10f), Palette.PlayerLaser);
            _homeXpBar.value = 0f;

            var coinPill = CreatePill("CoinPill", topPillRow.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-375f, 10f), new Vector2(235f, 62f), new Color(0.05f, 0.09f, 0.20f, 0.92f), Palette.PlayerLaser);
            _homeCoinText = CreateCenteredLabel("HomeCoins", coinPill.transform, Vector2.zero, new Vector2(215f, 52f), "0 xu", 26, Palette.GoldAccent);
            _homeCoinText.fontStyle = FontStyles.Bold;

            var gemPill = CreatePill("GemPill", topPillRow.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-135f, 10f), new Vector2(215f, 62f), new Color(0.05f, 0.09f, 0.20f, 0.92f), Palette.PlayerLaser);
            _homeGemText = CreateCenteredLabel("HomeGems", gemPill.transform, Vector2.zero, new Vector2(195f, 52f), "0 gem", 26, Palette.PurpleGem);
            _homeGemText.fontStyle = FontStyles.Bold;

            // Title (GALAXY / STRIKE) anchored to top so it fits both portrait & landscape cleanly
            var titleMain = CreateCenteredLabel("TitleGalaxy", _startPanel.transform, Vector2.zero, new Vector2(920f, 100f), "GALAXY", 82, Palette.PlayerLaser);
            var titleMainRt = titleMain.GetComponent<RectTransform>();
            titleMainRt.anchorMin = new Vector2(0.5f, 1f);
            titleMainRt.anchorMax = new Vector2(0.5f, 1f);
            titleMainRt.anchoredPosition = new Vector2(0f, -210f);
            titleMain.fontStyle = FontStyles.Bold;
            titleMain.characterSpacing = 12f;
            titleMain.raycastTarget = false;

            var titleSub = CreateCenteredLabel("TitleStrike", _startPanel.transform, Vector2.zero, new Vector2(760f, 68f), "STRIKE", 46, Palette.OrangeAccent);
            var titleSubRt = titleSub.GetComponent<RectTransform>();
            titleSubRt.anchorMin = new Vector2(0.5f, 1f);
            titleSubRt.anchorMax = new Vector2(0.5f, 1f);
            titleSubRt.anchoredPosition = new Vector2(0f, -288f);
            titleSub.fontStyle = FontStyles.Bold;
            titleSub.characterSpacing = 18f;
            titleSub.raycastTarget = false;

            // Bottom Navigation Stack (only opens separate screens, leaves center open for 3D ship)
            Color btnFill = new Color(0.04f, 0.08f, 0.18f, 0.98f);
            var campaignBtn = CreateOutlinedButton("HomeCampaignBtn", _startPanel.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 232f), new Vector2(820f, 104f), btnFill, Palette.OrangeAccent, out TMP_Text campLbl);
            campLbl.text = "CHIẾN DỊCH";
            campLbl.fontSize = 36;
            campLbl.fontStyle = FontStyles.Bold;
            campLbl.color = Palette.UiText;
            campaignBtn.onClick.AddListener(OpenCampaignScreen);

            var hangarBtn = CreateOutlinedButton("HomeHangarBtn", _startPanel.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-210f, 120f), new Vector2(400f, 84f), btnFill, Palette.PlayerLaser, out TMP_Text hangarLbl);
            hangarLbl.text = "HANGAR";
            hangarLbl.fontSize = 28;
            hangarLbl.fontStyle = FontStyles.Bold;
            hangarLbl.color = Palette.UiText;
            hangarBtn.onClick.AddListener(OpenHangarScreen);

            var shopBtn = CreateOutlinedButton("HomeShopBtn", _startPanel.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(210f, 120f), new Vector2(400f, 84f), btnFill, Palette.PlayerLaser, out TMP_Text shopLbl);
            shopLbl.text = "CỬA HÀNG";
            shopLbl.fontSize = 28;
            shopLbl.fontStyle = FontStyles.Bold;
            shopLbl.color = Palette.UiText;
            shopBtn.onClick.AddListener(OpenShopScreen);

            _homeFooterText = CreateCenteredLabel("HomeFooter", _startPanel.transform, Vector2.zero, new Vector2(920f, 44f), "Cấp 1 (0/100 EXP)  ·  Chiến dịch: 0/5 hoàn thành", 23, new Color(0.72f, 0.80f, 0.94f, 0.96f));
            var footerRt = _homeFooterText.GetComponent<RectTransform>();
            footerRt.anchorMin = new Vector2(0.5f, 0f);
            footerRt.anchorMax = new Vector2(0.5f, 0f);
            footerRt.anchoredPosition = new Vector2(0f, 44f);
            _homeFooterText.raycastTarget = false;

            var muteBtn = CreateOutlinedButton("HomeMuteBtn", _startPanel.transform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-108f, 44f), new Vector2(164f, 46f), btnFill, Palette.HullSecondary, out _homeMuteLbl);
            _homeMuteLbl.fontSize = 19;
            _homeMuteLbl.fontStyle = FontStyles.Bold;
            UpdateMuteLabels();
            muteBtn.onClick.AddListener(() =>
            {
                SpaceAudio.Instance?.ToggleMute();
                UpdateMuteLabels();
            });

            BuildHangarScreen();
            BuildShopScreen();
            BuildCampaignScreen();
            BuildPauseMenu();
            BuildSplashScreen();
            BuildLoadingScreen();

            // Level Up 1-of-3 Panel (Demo-inspired Gold Banner + 3 Rarity Cards + Stack Pips + Reroll)
            _levelUpPanel = CreatePanel("LevelUpPanel", transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.02f, 0.04f, 0.10f, 0.90f));

            var lvCircle = CreatePill("LvlBadge", _levelUpPanel.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 445f), new Vector2(116f, 76f), Palette.GoldAccent, Palette.UiText);
            _lvlBadgeText = CreateCenteredLabel("LvlBadgeTxt", lvCircle.transform, Vector2.zero, new Vector2(110f, 60f), "Lv 1", 30, Palette.VoidBg);
            _lvlBadgeText.fontStyle = FontStyles.Bold;

            var lvlBanner = CreatePanel("LvlBanner", _levelUpPanel.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-330f, 325f), new Vector2(330f, 395f), Palette.GoldAccent);
            var lvlHeader = CreateCenteredLabel("LvlHeader", lvlBanner.transform, Vector2.zero, new Vector2(640f, 64f), "LEVEL UP!", 44, Palette.VoidBg);
            lvlHeader.fontStyle = FontStyles.Bold;
            lvlHeader.characterSpacing = 6f;

            CreateCenteredLabel("LvlSub", _levelUpPanel.transform, new Vector2(0f, 290f), new Vector2(700f, 44f), "Chọn 1 trong 3 nâng cấp", 24, new Color(0.76f, 0.84f, 0.96f, 0.95f));

            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                float y = 165f - i * 195f;
                _choiceButtons[i] = CreateOutlinedButton($"Choice_{i}", _levelUpPanel.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, y), new Vector2(860f, 174f), new Color(0.05f, 0.09f, 0.20f, 0.96f), Palette.HullSecondary, out TMP_Text unusedLbl);
                Destroy(unusedLbl.gameObject);
                _choiceOutlines[i] = _choiceButtons[i].GetComponent<Outline>();

                // Left Icon Box
                var iconBox = CreatePill($"ChoiceIcon_{i}", _choiceButtons[i].transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(78f, 0f), new Vector2(112f, 112f), new Color(0.08f, 0.14f, 0.28f, 0.98f), Palette.PlayerLaser);
                _choiceIconBorders[i] = iconBox.GetComponent<Image>();
                _choiceIconGlyphs[i] = CreateCenteredLabel($"ChoiceGlyph_{i}", iconBox.transform, Vector2.zero, new Vector2(104f, 60f), "ATK", 28, Palette.PlayerLaser);
                _choiceIconGlyphs[i].fontStyle = FontStyles.Bold;
                _choiceIconGlyphs[i].raycastTarget = false;

                // Rarity Pill (top-left of text area)
                var rarPill = CreatePill($"ChoiceRar_{i}", _choiceButtons[i].transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(215f, -30f), new Vector2(126f, 30f), Palette.HullSecondary, new Color(0.35f, 0.45f, 0.65f, 0.8f));
                _choiceRarityPills[i] = rarPill.GetComponent<Image>();
                _choiceRarityTexts[i] = CreateCenteredLabel($"ChoiceRarTxt_{i}", rarPill.transform, Vector2.zero, new Vector2(120f, 28f), "COMMON", 17, Palette.UiText);
                _choiceRarityTexts[i].fontStyle = FontStyles.Bold;
                _choiceRarityTexts[i].raycastTarget = false;

                // Level Pill (top-right)
                var choiceLvPill = CreatePill($"ChoiceLvPill_{i}", _choiceButtons[i].transform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-78f, -30f), new Vector2(110f, 30f), new Color(0.09f, 0.14f, 0.26f, 0.96f), Palette.HullSecondary);
                _choiceLvTexts[i] = CreateCenteredLabel($"ChoiceLvTxt_{i}", choiceLvPill.transform, Vector2.zero, new Vector2(104f, 28f), "LV 1/2", 18, Palette.UiText);
                _choiceLvTexts[i].fontStyle = FontStyles.Bold;
                _choiceLvTexts[i].raycastTarget = false;

                // Title
                _choiceTitles[i] = CreateLabel($"ChoiceTitle_{i}", _choiceButtons[i].transform, new Vector2(152f, -66f), new Vector2(560f, 38f), "Upgrade", 28, Palette.UiText);
                _choiceTitles[i].fontStyle = FontStyles.Bold;
                _choiceTitles[i].raycastTarget = false;

                // Stack Pips (up to 5 segments)
                for (int p = 0; p < 5; p++)
                {
                    var pipGo = new GameObject($"Pip_{i}_{p}", typeof(RectTransform), typeof(Image));
                    pipGo.transform.SetParent(_choiceButtons[i].transform, false);
                    var pRt = pipGo.GetComponent<RectTransform>();
                    pRt.anchorMin = new Vector2(0f, 1f);
                    pRt.anchorMax = new Vector2(0f, 1f);
                    pRt.pivot = new Vector2(0f, 0.5f);
                    pRt.anchoredPosition = new Vector2(152f + p * 38f, -96f);
                    pRt.sizeDelta = new Vector2(30f, 8f);
                    var pImg = pipGo.GetComponent<Image>();
                    pImg.raycastTarget = false;
                    _choicePips[i, p] = pImg;
                }

                // Description
                _choiceDescs[i] = CreateLabel($"ChoiceDesc_{i}", _choiceButtons[i].transform, new Vector2(152f, -134f), new Vector2(670f, 44f), "Description", 21, new Color(0.70f, 0.78f, 0.92f, 0.95f));
                _choiceDescs[i].textWrappingMode = TextWrappingModes.Normal;
                _choiceDescs[i].raycastTarget = false;

                _choiceButtons[i].onClick.AddListener(() => _upgrades?.Choose(idx));
            }

            _rerollBtn = CreateOutlinedButton("RerollBtn", _levelUpPanel.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -372f), new Vector2(860f, 76f), new Color(0.05f, 0.09f, 0.20f, 0.96f), Palette.HullSecondary, out _rerollLbl);
            _rerollLbl.text = "ĐỔI LỰA CHỌN (1 lần)";
            _rerollLbl.fontSize = 25;
            _rerollLbl.fontStyle = FontStyles.Bold;
            _rerollBtn.onClick.AddListener(() =>
            {
                if (_rerolledThisLevel) return;
                _rerolledThisLevel = true;
                _rerollBtn.interactable = false;
                _upgrades?.RollChoices();
                RefreshChoices();
            });

            // End Panel (Celebration Card + 3 Stars + Stat & Reward Cards + Fireworks)
            _endPanel = CreatePanel("EndPanel", transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.02f, 0.03f, 0.09f, 0.88f));

            var endCard = CreatePanel("EndCard", _endPanel.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-420f, -340f), new Vector2(420f, 340f), new Color(0.04f, 0.07f, 0.16f, 0.97f));
            _endCardRt = endCard.GetComponent<RectTransform>();
            _endCardOutline = endCard.AddComponent<Outline>();
            _endCardOutline.effectColor = Palette.GoldAccent;
            _endCardOutline.effectDistance = new Vector2(3.5f, -3.5f);

            var endBanner = CreatePanel("EndBanner", endCard.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(-340f, -84f), new Vector2(340f, -18f), Palette.GoldAccent);
            _endBannerImg = endBanner.GetComponent<Image>();
            _endTitle = CreateCenteredLabel("EndTitle", endBanner.transform, Vector2.zero, new Vector2(660f, 60f), "CHIẾN THẮNG!", 40, Palette.VoidBg);
            _endTitle.fontStyle = FontStyles.Bold;
            _endTitle.characterSpacing = 4f;

            // 3 Large Vector Stars
            for (int s = 0; s < 3; s++)
            {
                float sx = (s - 1) * 95f;
                var starRoot = new GameObject($"EndStar_{s}", typeof(RectTransform));
                starRoot.transform.SetParent(endCard.transform, false);
                var srRt = starRoot.GetComponent<RectTransform>();
                srRt.anchorMin = new Vector2(0.5f, 1f);
                srRt.anchorMax = new Vector2(0.5f, 1f);
                srRt.anchoredPosition = new Vector2(sx, -138f);
                srRt.sizeDelta = new Vector2(64f, 64f);
                _endStarRoots[s] = starRoot.transform;

                var a = new GameObject("A", typeof(RectTransform), typeof(Image));
                a.transform.SetParent(starRoot.transform, false);
                a.GetComponent<RectTransform>().sizeDelta = new Vector2(40f, 40f);
                _endStarIcons[s, 0] = a.GetComponent<Image>();
                _endStarIcons[s, 0].raycastTarget = false;

                var b = new GameObject("B", typeof(RectTransform), typeof(Image));
                b.transform.SetParent(starRoot.transform, false);
                var bRt = b.GetComponent<RectTransform>();
                bRt.sizeDelta = new Vector2(40f, 40f);
                bRt.localRotation = Quaternion.Euler(0f, 0f, 45f);
                _endStarIcons[s, 1] = b.GetComponent<Image>();
                _endStarIcons[s, 1].raycastTarget = false;
            }

            // Row 1: 3 Stat Pills (Score, EXP, Stars)
            string[] endStatTitles = { "ĐIỂM SỐ", "KINH NGHIỆM", "SỐ SAO" };
            TMP_Text[] statTargets = new TMP_Text[3];
            for (int i = 0; i < 3; i++)
            {
                float x = (i - 1) * 256f;
                var pill = CreatePill($"EndStat_{i}", endCard.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(x, 78f), new Vector2(236f, 92f), new Color(0.06f, 0.10f, 0.22f, 0.96f), Palette.HullSecondary);
                var hdr = CreateCenteredLabel($"EndStatHdr_{i}", pill.transform, new Vector2(0f, 22f), new Vector2(220f, 28f), endStatTitles[i], 18, new Color(0.65f, 0.76f, 0.92f, 0.95f));
                hdr.fontStyle = FontStyles.Bold;
                statTargets[i] = CreateCenteredLabel($"EndStatVal_{i}", pill.transform, new Vector2(0f, -14f), new Vector2(220f, 38f), "0", 28, i == 0 ? Palette.UiText : (i == 1 ? Palette.XpGem : Palette.GoldAccent));
                statTargets[i].fontStyle = FontStyles.Bold;
            }
            _endStatScore = statTargets[0];
            _endStatXp = statTargets[1];
            _endStatStars = statTargets[2];

            // Row 2: 2 Reward Cards (Gold Coins & Purple Gems)
            var coinBox = CreatePill("EndCoinBox", endCard.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-190f, -55f), new Vector2(364f, 124f), new Color(0.08f, 0.10f, 0.20f, 0.96f), Palette.GoldAccent);
            var coinHdr = CreateCenteredLabel("EndCoinHdr", coinBox.transform, new Vector2(0f, 34f), new Vector2(340f, 28f), "ĐỒNG VÀNG NHẬN ĐƯỢC", 18, Palette.GoldAccent);
            coinHdr.fontStyle = FontStyles.Bold;
            _endRewardCoins = CreateCenteredLabel("EndCoinVal", coinBox.transform, new Vector2(0f, -14f), new Vector2(340f, 62f), "+0 xu", 23, Palette.UiText);
            _endRewardCoins.fontStyle = FontStyles.Bold;

            var gemBox = CreatePill("EndGemBox", endCard.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(190f, -55f), new Vector2(364f, 124f), new Color(0.09f, 0.07f, 0.20f, 0.96f), Palette.PurpleGem);
            var gemHdr = CreateCenteredLabel("EndGemHdr", gemBox.transform, new Vector2(0f, 34f), new Vector2(340f, 28f), "GEMS TÍM NHẬN ĐƯỢC", 18, Palette.PurpleGem);
            gemHdr.fontStyle = FontStyles.Bold;
            _endRewardGems = CreateCenteredLabel("EndGemVal", gemBox.transform, new Vector2(0f, -14f), new Vector2(340f, 62f), "+0 gem", 23, Palette.UiText);
            _endRewardGems.fontStyle = FontStyles.Bold;

            _endWalletText = CreateCenteredLabel("EndWallet", endCard.transform, new Vector2(0f, -155f), new Vector2(760f, 40f), "Ví hiện có: 0 xu | 0 gem", 23, new Color(0.78f, 0.86f, 0.98f, 0.96f));

            var replayBtn = CreateOutlinedButton("ReplayBtn", endCard.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-185f, -245f), new Vector2(340f, 84f), new Color(0.06f, 0.12f, 0.22f, 0.98f), Palette.OrangeAccent, out TMP_Text replayLbl);
            replayLbl.text = "CHƠI LẠI";
            replayLbl.color = Palette.OrangeAccent;
            replayLbl.fontSize = 27;
            replayLbl.fontStyle = FontStyles.Bold;
            replayBtn.onClick.AddListener(() =>
            {
                _autoReplayNextLoad = true;
                GameLoop.Instance?.RestartRun();
            });

            var restartBtn = CreateOutlinedButton("RestartBtn", endCard.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(185f, -245f), new Vector2(360f, 84f), new Color(0.05f, 0.11f, 0.24f, 0.98f), Palette.PlayerLaser, out TMP_Text restartLbl);
            restartLbl.text = "VỀ MÀN CHÍNH";
            restartLbl.color = Palette.PlayerLaser;
            restartLbl.fontSize = 25;
            restartLbl.fontStyle = FontStyles.Bold;
            restartBtn.onClick.AddListener(() => GameLoop.Instance?.RestartRun());
        }

        private IEnumerator PlayEndCelebration(bool won, int stars)
        {
            if (_endCardRt != null)
            {
                float t = 0f;
                const float dur = 0.24f;
                while (t < dur)
                {
                    t += Time.unscaledDeltaTime;
                    float p = Mathf.Clamp01(t / dur);
                    float s = Mathf.Lerp(0.84f, 1f, 1f - (1f - p) * (1f - p));
                    _endCardRt.localScale = Vector3.one * s;
                    yield return null;
                }
                _endCardRt.localScale = Vector3.one;
            }

            if (won)
            {
                SpaceAudio.Instance?.PlayLevelUp();
                Vector3[] bursts = { new Vector3(-3.2f, 0f, 3.8f), new Vector3(3.2f, 0f, 3.8f), new Vector3(0f, 0f, 4.6f) };
                Color[] colors = { Palette.GoldAccent, Palette.PlayerLaser, Palette.PurpleGem };
                for (int i = 0; i < bursts.Length; i++)
                {
                    CombatVfx.SpawnExplosion(bursts[i], colors[i], 1.35f);
                    if (i < stars && _endStarRoots[i] != null)
                        _endStarRoots[i].localScale = Vector3.one * 1.25f;
                    yield return new WaitForSecondsRealtime(0.16f);
                    if (i < _endStarRoots.Length && _endStarRoots[i] != null)
                        _endStarRoots[i].localScale = Vector3.one;
                }
            }
        }

        private static Sprite CreateCircleSprite(bool ringOnly)
        {
            const int size = 128;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            float half = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x - half) / half;
                    float dy = (y - half) / half;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float a;
                    if (ringOnly)
                    {
                        float outer = Mathf.Clamp01((0.98f - d) / 0.04f);
                        float inner = Mathf.Clamp01((d - 0.80f) / 0.04f);
                        a = Mathf.Min(outer, inner);
                    }
                    else
                    {
                        a = Mathf.Clamp01((0.96f - d) / 0.04f);
                    }
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        }

        private GameObject CreatePanel(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
            go.GetComponent<Image>().color = color;
            return go;
        }

        private Slider CreateBar(string name, Transform parent, Vector2 pos, Vector2 size, Color fillColor)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Slider));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            go.GetComponent<Image>().color = new Color(0.12f, 0.16f, 0.28f, 0.9f);

            var fillArea = new GameObject("FillArea", typeof(RectTransform));
            fillArea.transform.SetParent(go.transform, false);
            var faRt = fillArea.GetComponent<RectTransform>();
            faRt.anchorMin = Vector2.zero;
            faRt.anchorMax = Vector2.one;
            faRt.offsetMin = Vector2.zero;
            faRt.offsetMax = Vector2.zero;

            var fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fill.transform.SetParent(fillArea.transform, false);
            var fRt = fill.GetComponent<RectTransform>();
            fRt.anchorMin = Vector2.zero;
            fRt.anchorMax = Vector2.one;
            fRt.offsetMin = Vector2.zero;
            fRt.offsetMax = Vector2.zero;
            fill.GetComponent<Image>().color = fillColor;

            var slider = go.GetComponent<Slider>();
            slider.fillRect = fRt;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 1f;
            slider.interactable = false;
            return slider;
        }

        private Slider CreateStylizedBar(string name, Transform parent, Vector2 pos, Vector2 size, Color fillColor, Color borderColor, out RectTransform lagFillRt)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Outline), typeof(Slider));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var bgImg = go.GetComponent<Image>();
            bgImg.color = new Color(0.07f, 0.10f, 0.18f, 0.96f);
            bgImg.raycastTarget = false;
            var outline = go.GetComponent<Outline>();
            outline.effectColor = borderColor;
            outline.effectDistance = new Vector2(2.5f, -2.5f);

            var fillArea = new GameObject("FillArea", typeof(RectTransform));
            fillArea.transform.SetParent(go.transform, false);
            var faRt = fillArea.GetComponent<RectTransform>();
            faRt.anchorMin = Vector2.zero;
            faRt.anchorMax = Vector2.one;
            faRt.offsetMin = new Vector2(3f, 3f);
            faRt.offsetMax = new Vector2(-3f, -3f);

            var lagGo = new GameObject("LagFill", typeof(RectTransform), typeof(Image));
            lagGo.transform.SetParent(fillArea.transform, false);
            lagFillRt = lagGo.GetComponent<RectTransform>();
            lagFillRt.anchorMin = Vector2.zero;
            lagFillRt.anchorMax = Vector2.one;
            lagFillRt.offsetMin = Vector2.zero;
            lagFillRt.offsetMax = Vector2.zero;
            var lagImg = lagGo.GetComponent<Image>();
            lagImg.color = Palette.GoldAccent;
            lagImg.raycastTarget = false;

            var fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fill.transform.SetParent(fillArea.transform, false);
            var fRt = fill.GetComponent<RectTransform>();
            fRt.anchorMin = Vector2.zero;
            fRt.anchorMax = Vector2.one;
            fRt.offsetMin = Vector2.zero;
            fRt.offsetMax = Vector2.zero;
            var fillImg = fill.GetComponent<Image>();
            fillImg.color = fillColor;
            fillImg.raycastTarget = false;

            var slider = go.GetComponent<Slider>();
            slider.fillRect = fRt;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 1f;
            slider.interactable = false;
            return slider;
        }

        private TMP_Text CreateLabel(string name, Transform parent, Vector2 pos, Vector2 size, string text, float fontSize, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;

            var tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.color = color;
            tmp.alignment = TextAlignmentOptions.MidlineLeft;
            return tmp;
        }

        private TMP_Text CreateCenteredLabel(string name, Transform parent, Vector2 pos, Vector2 size, string text, float fontSize, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;

            var tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.color = color;
            tmp.alignment = TextAlignmentOptions.Center;
            return tmp;
        }

        private static Sprite GetRoundedRectSprite()
        {
            if (_roundedRectSprite != null) return _roundedRectSprite;
            const int size = 64;
            const float radius = 16f;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            float max = size - 1f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = Mathf.Max(0f, Mathf.Abs(x - max * 0.5f) - (max * 0.5f - radius));
                    float dy = Mathf.Max(0f, Mathf.Abs(y - max * 0.5f) - (max * 0.5f - radius));
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01((radius - dist) * 0.85f + 0.5f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            tex.Apply();
            _roundedRectSprite = Sprite.Create(
                tex,
                new Rect(0, 0, size, size),
                new Vector2(0.5f, 0.5f),
                100f,
                0,
                SpriteMeshType.FullRect,
                new Vector4(radius, radius, radius, radius));
            return _roundedRectSprite;
        }

        private Button CreateButton(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size, Color bgColor, out TMP_Text label)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;

            var img = go.GetComponent<Image>();
            img.sprite = GetRoundedRectSprite();
            img.type = Image.Type.Sliced;
            img.color = bgColor;

            var btn = go.GetComponent<Button>();
            var cb = btn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(1.18f, 1.18f, 1.18f, 1f);
            cb.pressedColor = new Color(0.82f, 0.82f, 0.82f, 1f);
            cb.disabledColor = new Color(0.60f, 0.60f, 0.65f, 0.72f);
            btn.colors = cb;

            label = CreateCenteredLabel("Label", go.transform, Vector2.zero, size - new Vector2(20, 10), "", 28, Palette.UiText);
            return btn;
        }

        private GameObject CreatePill(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size, Color bgColor, Color borderColor)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Outline));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var img = go.GetComponent<Image>();
            img.sprite = GetRoundedRectSprite();
            img.type = Image.Type.Sliced;
            img.color = bgColor;
            img.raycastTarget = false;
            var outline = go.GetComponent<Outline>();
            outline.effectColor = borderColor;
            outline.effectDistance = new Vector2(2f, -2f);
            return go;
        }

        private Button CreateOutlinedButton(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size, Color bgColor, Color borderColor, out TMP_Text label)
        {
            var btn = CreateButton(name, parent, anchorMin, anchorMax, pos, size, bgColor, out label);
            var outline = btn.gameObject.AddComponent<Outline>();
            outline.effectColor = borderColor;
            outline.effectDistance = new Vector2(3f, -3f);
            return btn;
        }

        private void OpenHangarScreen()
        {
            _startPanel.SetActive(false);
            _hangarPanel.SetActive(true);
            _previewTier = PlayerProfile.SelectedTier;
            RefreshHangarScreen();
        }

        private void CloseHangarScreen()
        {
            _hangarPanel.SetActive(false);
            _startPanel.SetActive(true);
            _player?.RefreshVisualModel();
            RefreshHomeHeader();
        }

        private void BuildHangarScreen()
        {
            // Transparent upper-center so live 3D StarSparrow ship hovers in view!
            _hangarPanel = CreatePanel("HangarPanel", transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.02f, 0.04f, 0.11f, 0.22f));

            // Top Pill Bar matching demo
            var topBar = CreatePanel("HangarTopBar", _hangarPanel.transform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -130f), new Vector2(0f, 0f), new Color(0.03f, 0.05f, 0.14f, 0.85f));
            var backBtn = CreateOutlinedButton("BackFromHangarBtn", topBar.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(82f, 0f), new Vector2(86f, 54f), new Color(0.05f, 0.09f, 0.20f, 0.94f), Palette.PlayerLaser, out TMP_Text backLbl);
            backLbl.text = "←";
            backLbl.fontSize = 30;
            backBtn.onClick.AddListener(CloseHangarScreen);

            var lvPill = CreatePill("HangarLevelPill", topBar.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(215f, 0f), new Vector2(150f, 54f), new Color(0.05f, 0.09f, 0.20f, 0.94f), Palette.PlayerLaser);
            _hangarLevelText = CreateCenteredLabel("HangarLevelTxt", lvPill.transform, Vector2.zero, new Vector2(140f, 44f), "LV 1", 25, Palette.UiText);
            _hangarLevelText.fontStyle = FontStyles.Bold;

            var coinPill = CreatePill("HangarCoinPill", topBar.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-365f, 0f), new Vector2(215f, 54f), new Color(0.05f, 0.09f, 0.20f, 0.94f), Palette.PlayerLaser);
            _hangarCoinText = CreateCenteredLabel("HangarCoins", coinPill.transform, Vector2.zero, new Vector2(200f, 44f), "0 xu", 24, Palette.GoldAccent);
            _hangarCoinText.fontStyle = FontStyles.Bold;

            var gemPill = CreatePill("HangarGemPill", topBar.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-135f, 0f), new Vector2(205f, 54f), new Color(0.05f, 0.09f, 0.20f, 0.94f), Palette.PlayerLaser);
            _hangarGemText = CreateCenteredLabel("HangarGems", gemPill.transform, Vector2.zero, new Vector2(190f, 44f), "0 gem", 24, Palette.PurpleGem);
            _hangarGemText.fontStyle = FontStyles.Bold;

            var hangarTitle = CreateLabel("HangarTitle", _hangarPanel.transform, new Vector2(48f, -158f), new Vector2(500f, 52f), "HANGAR", 38, Palette.UiText);
            hangarTitle.fontStyle = FontStyles.Bold;
            hangarTitle.raycastTarget = false;

            // Bottom Dock (Grouped Rounded Info Box + 3 Ship Pills + NÂNG CẤP Button)
            var dock = CreatePanel("HangarBottomDock", _hangarPanel.transform, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 0f), new Vector2(0f, 580f), new Color(0.03f, 0.06f, 0.15f, 0.93f));

            var hangarBox = CreatePill("HangarInfoBox", dock.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 112f), new Vector2(880f, 324f), new Color(0.05f, 0.09f, 0.20f, 0.96f), Palette.PlayerLaser);

            _shipTitleText = CreateCenteredLabel("ShipTitle", hangarBox.transform, new Vector2(0f, 128f), new Vector2(840f, 44f), "STAR SPARROW MK-I", 32, Palette.UiText);
            _shipTitleText.fontStyle = FontStyles.Bold;
            _shipStatusBadge = CreateCenteredLabel("ShipBadge", hangarBox.transform, new Vector2(0f, 94f), new Vector2(820f, 32f), "Hạng B · Cấp 0 / 15", 21, Palette.GoldAccent);

            // 3 Segmented Stat Bars (Sát thương, Giáp, Tốc độ bắn) divided into 12 crisp blocks
            string[] statLabels = { "Sát thương", "Giáp", "Tốc độ bắn" };
            for (int i = 0; i < 3; i++)
            {
                float rowY = 54f - i * 36f;
                var lbl = CreateLabel($"HangarStatLbl_{i}", hangarBox.transform, Vector2.zero, new Vector2(180f, 30f), statLabels[i], 21, new Color(0.76f, 0.84f, 0.96f, 0.95f));
                var lblRt = lbl.GetComponent<RectTransform>();
                lblRt.anchorMin = new Vector2(0.5f, 0.5f);
                lblRt.anchorMax = new Vector2(0.5f, 0.5f);
                lblRt.pivot = new Vector2(0f, 0.5f);
                lblRt.anchoredPosition = new Vector2(-395f, rowY);

                var segRow = new GameObject($"HangarStatSegRow_{i}", typeof(RectTransform));
                segRow.transform.SetParent(hangarBox.transform, false);
                var rowRt = segRow.GetComponent<RectTransform>();
                rowRt.anchorMin = new Vector2(0.5f, 0.5f);
                rowRt.anchorMax = new Vector2(0.5f, 0.5f);
                rowRt.pivot = new Vector2(0f, 0.5f);
                rowRt.anchoredPosition = new Vector2(-195f, rowY);
                rowRt.sizeDelta = new Vector2(450f, 18f);

                const float segW = 32f;
                const float segGap = 6f;
                for (int s = 0; s < HangarStatSegmentCount; s++)
                {
                    var segGo = new GameObject($"Seg_{s}", typeof(RectTransform), typeof(Image));
                    segGo.transform.SetParent(segRow.transform, false);
                    var sRt = segGo.GetComponent<RectTransform>();
                    sRt.anchorMin = new Vector2(0f, 0.5f);
                    sRt.anchorMax = new Vector2(0f, 0.5f);
                    sRt.pivot = new Vector2(0f, 0.5f);
                    sRt.anchoredPosition = new Vector2(s * (segW + segGap), 0f);
                    sRt.sizeDelta = new Vector2(segW, 16f);

                    var sImg = segGo.GetComponent<Image>();
                    sImg.sprite = GetRoundedRectSprite();
                    sImg.type = Image.Type.Sliced;
                    sImg.color = new Color(0.10f, 0.16f, 0.28f, 0.92f);
                    sImg.raycastTarget = false;
                    _hangarStatSegments[i, s] = sImg;
                }

                _hangarStatVals[i] = CreateLabel($"HangarStatVal_{i}", hangarBox.transform, Vector2.zero, new Vector2(130f, 30f), "0", 21, Palette.UiText);
                var valRt = _hangarStatVals[i].GetComponent<RectTransform>();
                valRt.anchorMin = new Vector2(0.5f, 0.5f);
                valRt.anchorMax = new Vector2(0.5f, 0.5f);
                valRt.pivot = new Vector2(1f, 0.5f);
                valRt.anchoredPosition = new Vector2(395f, rowY);
                _hangarStatVals[i].alignment = TextAlignmentOptions.MidlineRight;
            }

            // 3 Subsystem Cards inside HangarInfoBox: Vũ khí | Động cơ | Giáp
            string[] subNames = { "Vũ khí", "Động cơ", "Giáp" };
            for (int i = 0; i < 3; i++)
            {
                int subIdx = i;
                float x = (i - 1) * 268f;
                _subSystemBtns[i] = CreateOutlinedButton($"SubSysBtn_{i}", hangarBox.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(x, -98f), new Vector2(246f, 94f), new Color(0.04f, 0.08f, 0.18f, 0.96f), Palette.HullSecondary, out TMP_Text subLbl);
                Destroy(subLbl.gameObject);
                _subSystemOutlines[i] = _subSystemBtns[i].GetComponent<Outline>();

                var topT = CreateCenteredLabel($"SubSysName_{i}", _subSystemBtns[i].transform, new Vector2(0f, 18f), new Vector2(220f, 34f), subNames[i], 23, Palette.UiText);
                topT.fontStyle = FontStyles.Bold;
                topT.raycastTarget = false;

                _subSystemLvTexts[i] = CreateCenteredLabel($"SubSysLv_{i}", _subSystemBtns[i].transform, new Vector2(0f, -18f), new Vector2(220f, 30f), "Cấp 0", 21, Palette.GoldAccent);
                _subSystemLvTexts[i].raycastTarget = false;

                _subSystemBtns[i].onClick.AddListener(() =>
                {
                    _selectedSubSystem = subIdx;
                    RefreshHangarScreen();
                });
            }

            // 5 Ship Quick-Select Pills (MK-I .. MK-V)
            string[] shipLabels = { "MK-I", "MK-II", "MK-III", "MK-IV", "MK-V" };
            for (int i = 0; i < 5; i++)
            {
                int tierNum = i + 1;
                float x = (i - 2) * 176f;
                _tierButtons[i] = CreateOutlinedButton($"HangarShipBtn_{tierNum}", dock.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(x, -118f), new Vector2(162f, 54f), new Color(0.04f, 0.08f, 0.18f, 0.94f), Palette.HullSecondary, out _tierButtonLabels[i]);
                _tierButtonImages[i] = _tierButtons[i].GetComponent<Image>();
                _tierButtonOutlines[i] = _tierButtons[i].GetComponent<Outline>();
                _tierButtonLabels[i].text = shipLabels[i];
                _tierButtonLabels[i].fontSize = 20;
                _tierButtonLabels[i].fontStyle = FontStyles.Bold;
                _tierButtons[i].onClick.AddListener(() =>
                {
                    SelectPreviewTier(tierNum);
                    RefreshHangarScreen();
                });
            }

            // Bottom Primary Upgrade Button (orange border matching demo)
            _hangarUpgradeBtn = CreateOutlinedButton("HangarUpgradeBtn", dock.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -210f), new Vector2(820f, 92f), new Color(0.04f, 0.08f, 0.18f, 0.98f), Palette.OrangeAccent, out _hangarUpgradeLbl);
            _hangarUpgradeLbl.text = "NÂNG CẤP · 50 xu";
            _hangarUpgradeLbl.color = Palette.OrangeAccent;
            _hangarUpgradeLbl.fontSize = 32;
            _hangarUpgradeLbl.fontStyle = FontStyles.Bold;
            _hangarUpgradeBtn.onClick.AddListener(() =>
            {
                ShipStatType st = _selectedSubSystem == 0 ? ShipStatType.Damage : (_selectedSubSystem == 1 ? ShipStatType.FireRate : ShipStatType.Hull);
                if (PlayerProfile.TryUpgradeStat(st))
                {
                    SpaceAudio.Instance?.PlayLevelUp();
                    _player?.ApplyProfileStats();
                    RefreshHangarScreen();
                }
            });

            _hangarPanel.SetActive(false);
        }

        private void OpenShopScreen()
        {
            _startPanel.SetActive(false);
            _shopPanel.SetActive(true);
            _shopPreviewTier = PlayerProfile.SelectedTier;
            SelectShopTab(0);
        }

        private void CloseShopScreen()
        {
            _shopPanel.SetActive(false);
            _startPanel.SetActive(true);
            _player?.RefreshVisualModel();
            RefreshHomeHeader();
        }

        private void SelectShopTab(int tab)
        {
            _shopActiveTab = Mathf.Clamp(tab, 0, 3);
            if (_shopShipTabRoot != null) _shopShipTabRoot.SetActive(_shopActiveTab == 0);
            if (_shopGearTabRoot != null) _shopGearTabRoot.SetActive(_shopActiveTab == 1);
            if (_shopResearchTabRoot != null) _shopResearchTabRoot.SetActive(_shopActiveTab == 2);
            if (_shopItemsTabRoot != null) _shopItemsTabRoot.SetActive(_shopActiveTab == 3);

            for (int i = 0; i < 4; i++)
            {
                if (_shopTabOutlines[i] == null) continue;
                bool active = i == _shopActiveTab;
                _shopTabOutlines[i].effectColor = active ? Palette.PurpleGem : Palette.PlayerLaser;
                _shopTabOutlines[i].effectDistance = active ? new Vector2(3.5f, -3.5f) : new Vector2(2f, -2f);
            }

            RefreshShopScreen();
        }

        private void BuildShopScreen()
        {
            // Transparent center so 3D StarSparrow ship hovers in view between < and > arrows
            _shopPanel = CreatePanel("ShopPanel", transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.02f, 0.04f, 0.11f, 0.25f));

            // Top Header matching demo: <- | CỬA HÀNG  +  [xu] [gem]
            var topBar = CreatePanel("ShopTopBar", _shopPanel.transform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -155f), new Vector2(0f, 0f), new Color(0.03f, 0.05f, 0.14f, 0.88f));
            var backBtn = CreateOutlinedButton("BackFromShopBtn", topBar.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(76f, 22f), new Vector2(78f, 54f), new Color(0.06f, 0.10f, 0.22f, 0.96f), Palette.PlayerLaser, out TMP_Text backLbl);
            backLbl.text = "←";
            backLbl.fontSize = 30;
            backBtn.onClick.AddListener(CloseShopScreen);

            var title = CreateLabel("ShopTitle", topBar.transform, new Vector2(134f, -54f), new Vector2(400f, 48f), "| CỬA HÀNG", 34, Palette.UiText);
            title.fontStyle = FontStyles.Bold;
            title.raycastTarget = false;

            var coinPill = CreatePill("ShopCoinPill", topBar.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-365f, -18f), new Vector2(215f, 52f), new Color(0.05f, 0.09f, 0.20f, 0.94f), Palette.GoldAccent);
            _shopCoinText = CreateCenteredLabel("ShopCoins", coinPill.transform, Vector2.zero, new Vector2(200f, 44f), "0 xu", 23, Palette.GoldAccent);
            _shopCoinText.fontStyle = FontStyles.Bold;

            var gemPill = CreatePill("ShopGemPill", topBar.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-135f, -18f), new Vector2(205f, 52f), new Color(0.05f, 0.09f, 0.20f, 0.94f), Palette.PurpleGem);
            _shopGemText = CreateCenteredLabel("ShopGems", gemPill.transform, Vector2.zero, new Vector2(190f, 44f), "0 gem", 23, Palette.PurpleGem);
            _shopGemText.fontStyle = FontStyles.Bold;

            // TAB 0: SHIP SHOWCASE (Demo Layout)
            _shopShipTabRoot = CreatePanel("ShopShipTab", _shopPanel.transform, Vector2.zero, Vector2.one, Vector2.zero, new Vector2(0f, -155f), new Color(0f, 0f, 0f, 0f));
            _shopShipTabRoot.GetComponent<Image>().raycastTarget = false;

            // Left / Right Carousel Arrows around the 3D ship (upper-center showcase zone)
            var prevBtn = CreateOutlinedButton("ShopPrevShipBtn", _shopShipTabRoot.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(78f, 235f), new Vector2(74f, 74f), new Color(0.05f, 0.09f, 0.20f, 0.88f), Palette.PlayerLaser, out TMP_Text prevLbl);
            prevLbl.text = "<";
            prevLbl.fontSize = 34;
            prevLbl.fontStyle = FontStyles.Bold;
            prevBtn.onClick.AddListener(() =>
            {
                _shopPreviewTier = _shopPreviewTier <= 1 ? 5 : _shopPreviewTier - 1;
                RefreshShopScreen();
            });

            var nextBtn = CreateOutlinedButton("ShopNextShipBtn", _shopShipTabRoot.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-78f, 235f), new Vector2(74f, 74f), new Color(0.05f, 0.09f, 0.20f, 0.88f), Palette.PlayerLaser, out TMP_Text nextLbl);
            nextLbl.text = ">";
            nextLbl.fontSize = 34;
            nextLbl.fontStyle = FontStyles.Bold;
            nextBtn.onClick.AddListener(() =>
            {
                _shopPreviewTier = _shopPreviewTier >= 5 ? 1 : _shopPreviewTier + 1;
                RefreshShopScreen();
            });

            // Bottom Card Panel (Compact dock so 3D showcase ship is 100% unobstructed)
            var bottomDock = CreatePanel("ShopBottomDock", _shopShipTabRoot.transform, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 0f), new Vector2(0f, 520f), new Color(0.03f, 0.06f, 0.15f, 0.93f));

            var shopInfoBox = CreatePill("ShopInfoBox", bottomDock.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 92f), new Vector2(880f, 340f), new Color(0.05f, 0.09f, 0.20f, 0.96f), Palette.PurpleGem);

            _shopRarityText = CreateCenteredLabel("ShopRarity", shopInfoBox.transform, new Vector2(0f, 160f), new Vector2(500f, 30f), "COMMON", 21, Palette.PlayerLaser);
            _shopRarityText.fontStyle = FontStyles.Bold;
            _shopRarityText.characterSpacing = 6f;

            var ribbonGo = CreatePill("ShopNameRibbon", shopInfoBox.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 118f), new Vector2(540f, 50f), Palette.BossAccent, Palette.UiText);
            _shopRibbonImg = ribbonGo.GetComponent<Image>();
            _shopRibbonImg.raycastTarget = false;
            _shopShipNameText = CreateCenteredLabel("ShopShipName", ribbonGo.transform, Vector2.zero, new Vector2(520f, 44f), "STAR SPARROW MK-I", 29, Palette.UiText);
            _shopShipNameText.fontStyle = FontStyles.Bold;

            _shopShipDescText = CreateCenteredLabel("ShopShipDesc", shopInfoBox.transform, new Vector2(0f, 74f), new Vector2(840f, 32f), "", 20, new Color(0.70f, 0.78f, 0.92f, 0.95f));

            // 4 Segmented Stat Bars (Hull, Shield, Damage, Fire Rate) divided into 12 crisp blocks
            string[] statLabels = { "Hull", "Shield", "Damage", "Fire Rate" };

            for (int i = 0; i < 4; i++)
            {
                float rowY = 32f - i * 36f;
                var lbl = CreateLabel($"ShopStatLbl_{i}", shopInfoBox.transform, Vector2.zero, new Vector2(170f, 30f), statLabels[i], 22, Palette.UiText);
                var lblRt = lbl.GetComponent<RectTransform>();
                lblRt.anchorMin = new Vector2(0.5f, 0.5f);
                lblRt.anchorMax = new Vector2(0.5f, 0.5f);
                lblRt.pivot = new Vector2(0f, 0.5f);
                lblRt.anchoredPosition = new Vector2(-395f, rowY);

                var segRow = new GameObject($"ShopStatSegRow_{i}", typeof(RectTransform));
                segRow.transform.SetParent(shopInfoBox.transform, false);
                var rowRt = segRow.GetComponent<RectTransform>();
                rowRt.anchorMin = new Vector2(0.5f, 0.5f);
                rowRt.anchorMax = new Vector2(0.5f, 0.5f);
                rowRt.pivot = new Vector2(0f, 0.5f);
                rowRt.anchoredPosition = new Vector2(-205f, rowY);
                rowRt.sizeDelta = new Vector2(440f, 18f);

                const float segW = 31f;
                const float segGap = 6f;
                for (int s = 0; s < ShopStatSegmentCount; s++)
                {
                    var segGo = new GameObject($"Seg_{s}", typeof(RectTransform), typeof(Image));
                    segGo.transform.SetParent(segRow.transform, false);
                    var sRt = segGo.GetComponent<RectTransform>();
                    sRt.anchorMin = new Vector2(0f, 0.5f);
                    sRt.anchorMax = new Vector2(0f, 0.5f);
                    sRt.pivot = new Vector2(0f, 0.5f);
                    sRt.anchoredPosition = new Vector2(s * (segW + segGap), 0f);
                    sRt.sizeDelta = new Vector2(segW, 16f);

                    var sImg = segGo.GetComponent<Image>();
                    sImg.sprite = GetRoundedRectSprite();
                    sImg.type = Image.Type.Sliced;
                    sImg.color = new Color(0.10f, 0.16f, 0.28f, 0.92f);
                    sImg.raycastTarget = false;
                    _shopStatSegments[i, s] = sImg;
                }

                _shopStatVals[i] = CreateLabel($"ShopStatVal_{i}", shopInfoBox.transform, Vector2.zero, new Vector2(140f, 30f), "125", 21, Palette.UiText);
                var valRt = _shopStatVals[i].GetComponent<RectTransform>();
                valRt.anchorMin = new Vector2(0.5f, 0.5f);
                valRt.anchorMax = new Vector2(0.5f, 0.5f);
                valRt.pivot = new Vector2(1f, 0.5f);
                valRt.anchoredPosition = new Vector2(395f, rowY);
                _shopStatVals[i].alignment = TextAlignmentOptions.MidlineRight;
            }

            // Primary Action Button cleanly inside bottom of ShopInfoBox
            _shopActionBtn = CreateOutlinedButton("ShopActionBtn", shopInfoBox.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -138f), new Vector2(780f, 66f), Palette.XpGem, Palette.UiText, out _shopActionLbl);
            _shopActionBtnImg = _shopActionBtn.GetComponent<Image>();
            _shopActionLbl.fontSize = 26;
            _shopActionLbl.fontStyle = FontStyles.Bold;
            _shopActionLbl.color = Palette.VoidBg;
            _shopActionBtn.onClick.AddListener(OnShopActionClicked);

            // 4 Sub-Tab Buttons: CHIẾN CƠ | TRANG BỊ GEM | NGHIÊN CỨU | VẬT PHẨM
            string[] tabTitles = { "CHIẾN CƠ", "TRANG BỊ GEM", "NGHIÊN CỨU", "VẬT PHẨM" };
            for (int i = 0; i < 4; i++)
            {
                int tabIdx = i;
                float tx = -336f + i * 224f;
                var tabBtn = CreateOutlinedButton($"ShopSubTab_{i}", bottomDock.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(tx, -112f), new Vector2(208f, 48f), new Color(0.05f, 0.09f, 0.22f, 0.96f), Palette.PlayerLaser, out TMP_Text tLbl);
                tLbl.text = tabTitles[i];
                tLbl.fontSize = 18;
                tLbl.fontStyle = FontStyles.Bold;
                _shopTabOutlines[i] = tabBtn.GetComponent<Outline>();
                tabBtn.onClick.AddListener(() => SelectShopTab(tabIdx));
            }

            // Owned X/5 + 5-Ship Thumbnail Strip
            _shopOwnedText = CreateCenteredLabel("ShopOwnedTxt", bottomDock.transform, new Vector2(0f, -158f), new Vector2(400f, 30f), "Sở hữu: 1/5", 20, new Color(0.68f, 0.78f, 0.92f, 0.95f));

            for (int i = 0; i < 5; i++)
            {
                int tierNum = i + 1;
                float x = (i - 2) * 182f;
                _shopThumbBtns[i] = CreateOutlinedButton($"ShopThumb_{tierNum}", bottomDock.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(x, -226f), new Vector2(166f, 84f), Palette.UiPanel, Palette.HullSecondary, out _shopThumbLabels[i]);
                _shopThumbImgs[i] = _shopThumbBtns[i].GetComponent<Image>();
                _shopThumbOutlines[i] = _shopThumbBtns[i].GetComponent<Outline>();
                _shopThumbLabels[i].fontSize = 20;
                _shopThumbLabels[i].fontStyle = FontStyles.Bold;
                _shopThumbBtns[i].onClick.AddListener(() =>
                {
                    _shopPreviewTier = tierNum;
                    RefreshShopScreen();
                });
            }

            // TAB 1 & 2: HIGH-TIER GEM GEAR UPGRADES
            _shopGearTabRoot = CreatePanel("ShopGearTab", _shopPanel.transform, Vector2.zero, Vector2.one, Vector2.zero, new Vector2(0f, -155f), new Color(0.03f, 0.05f, 0.13f, 0.95f));

            var backToShipsBtn = CreateOutlinedButton("ShopBackToShipsBtn", _shopGearTabRoot.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -44f), new Vector2(460f, 52f), new Color(0.05f, 0.09f, 0.22f, 0.96f), Palette.PlayerLaser, out TMP_Text btsLbl);
            btsLbl.text = "← QUAY LẠI XEM CHIẾN CƠ";
            btsLbl.fontSize = 22;
            btsLbl.fontStyle = FontStyles.Bold;
            backToShipsBtn.onClick.AddListener(() => SelectShopTab(0));

            var note = CreateCenteredLabel("ShopNote", _shopGearTabRoot.transform, new Vector2(0f, 240f), new Vector2(920f, 64f),
                "Trang bị cấp cao chỉ mở khóa & nâng cấp bằng GEMS TÍM (nhận khi lên Level hoặc hạ Boss)",
                22, Palette.UiText);

            for (int i = 0; i < PlayerProfile.HighTierGears.Length; i++)
            {
                HighTierGearInfo gear = PlayerProfile.HighTierGears[i];
                float y = 105f - i * 195f;
                var card = CreatePanel($"ShopGearCard_{i}", _shopGearTabRoot.transform, new Vector2(0.05f, 0.5f), new Vector2(0.95f, 0.5f), new Vector2(0f, y - 82f), new Vector2(0f, y + 82f), Palette.UiPanel);
                var outline = card.AddComponent<Outline>();
                outline.effectColor = new Color(Palette.PurpleGem.r, Palette.PurpleGem.g, Palette.PurpleGem.b, 0.6f);
                outline.effectDistance = new Vector2(2f, -2f);

                var nameLbl = CreateLabel($"GearName_{i}", card.transform, new Vector2(30, -32), new Vector2(540, 38), gear.gearName, 26, Palette.PurpleGem);
                nameLbl.fontStyle = FontStyles.Bold;

                _gearLevelTexts[i] = CreateLabel($"GearLv_{i}", card.transform, new Vector2(30, -72), new Vector2(560, 32), "Chưa mở khóa", 22, Palette.GoldAccent);

                var descLbl = CreateLabel($"GearDesc_{i}", card.transform, new Vector2(30, -110), new Vector2(610, 42), gear.description, 19, Palette.UiText);
                descLbl.textWrappingMode = TextWrappingModes.Normal;

                _gearBars[i] = CreateBar($"GearBar_{i}", card.transform, new Vector2(30, -142), new Vector2(520, 18), Palette.PurpleGem);
                _gearBars[i].maxValue = gear.maxLevel;

                int capturedIdx = i;
                _gearBuyBtns[i] = CreateButton($"GearBuyBtn_{i}", card.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-145f, 0f), new Vector2(235f, 110f), Palette.PurpleGem, out _gearBtnLabels[i]);
                _gearBtnLabels[i].color = Palette.VoidBg;
                _gearBtnLabels[i].fontSize = 22;
                _gearBtnLabels[i].fontStyle = FontStyles.Bold;
                _gearBuyBtns[i].onClick.AddListener(() =>
                {
                    if (PlayerProfile.TryUpgradeHighTierGear(capturedIdx))
                    {
                        SpaceAudio.Instance?.PlayLevelUp();
                        _player?.ApplyProfileStats();
                        RefreshShopScreen();
                    }
                });
            }

            _shopGearTabRoot.SetActive(false);

            // TAB 2: RESEARCH TECHS (Bought with Gold Coins)
            _shopResearchTabRoot = CreatePanel("ShopResearchTab", _shopPanel.transform, Vector2.zero, Vector2.one, Vector2.zero, new Vector2(0f, -155f), new Color(0.03f, 0.05f, 0.13f, 0.95f));

            var backFromResBtn = CreateOutlinedButton("ShopBackFromResBtn", _shopResearchTabRoot.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -44f), new Vector2(460f, 52f), new Color(0.05f, 0.09f, 0.22f, 0.96f), Palette.PlayerLaser, out TMP_Text bfrLbl);
            bfrLbl.text = "← QUAY LẠI XEM CHIẾN CƠ";
            bfrLbl.fontSize = 22;
            bfrLbl.fontStyle = FontStyles.Bold;
            backFromResBtn.onClick.AddListener(() => SelectShopTab(0));

            CreateCenteredLabel("ResearchNote", _shopResearchTabRoot.transform, new Vector2(0f, 240f), new Vector2(920f, 64f),
                "Công nghệ Nghiên cứu áp dụng chung cho toàn bộ Chiến cơ (Nâng cấp bằng XU)",
                22, Palette.UiText);

            for (int i = 0; i < PlayerProfile.ResearchTechs.Length; i++)
            {
                HighTierGearInfo tech = PlayerProfile.ResearchTechs[i];
                float y = 105f - i * 195f;
                var card = CreatePanel($"ShopResCard_{i}", _shopResearchTabRoot.transform, new Vector2(0.05f, 0.5f), new Vector2(0.95f, 0.5f), new Vector2(0f, y - 82f), new Vector2(0f, y + 82f), Palette.UiPanel);
                var outline = card.AddComponent<Outline>();
                outline.effectColor = new Color(Palette.GoldAccent.r, Palette.GoldAccent.g, Palette.GoldAccent.b, 0.65f);
                outline.effectDistance = new Vector2(2f, -2f);

                var nameLbl = CreateLabel($"ResName_{i}", card.transform, new Vector2(30, -32), new Vector2(540, 38), tech.gearName, 26, Palette.GoldAccent);
                nameLbl.fontStyle = FontStyles.Bold;

                _researchLevelTexts[i] = CreateLabel($"ResLv_{i}", card.transform, new Vector2(30, -72), new Vector2(560, 32), "Chưa nghiên cứu", 22, Palette.PlayerLaser);

                var descLbl = CreateLabel($"ResDesc_{i}", card.transform, new Vector2(30, -110), new Vector2(610, 42), tech.description, 19, Palette.UiText);
                descLbl.textWrappingMode = TextWrappingModes.Normal;

                _researchBars[i] = CreateBar($"ResBar_{i}", card.transform, new Vector2(30, -142), new Vector2(520, 18), Palette.GoldAccent);
                _researchBars[i].maxValue = tech.maxLevel;

                int capturedIdx = i;
                _researchBuyBtns[i] = CreateButton($"ResBuyBtn_{i}", card.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-145f, 0f), new Vector2(235f, 110f), Palette.GoldAccent, out _researchBtnLabels[i]);
                _researchBtnLabels[i].color = Palette.VoidBg;
                _researchBtnLabels[i].fontSize = 22;
                _researchBtnLabels[i].fontStyle = FontStyles.Bold;
                _researchBuyBtns[i].onClick.AddListener(() =>
                {
                    if (PlayerProfile.TryUpgradeResearch(capturedIdx))
                    {
                        SpaceAudio.Instance?.PlayLevelUp();
                        RefreshShopScreen();
                    }
                });
            }

            _shopResearchTabRoot.SetActive(false);

            // TAB 3: SUPPORT ITEMS (Consumables bought with Gold Coins)
            _shopItemsTabRoot = CreatePanel("ShopItemsTab", _shopPanel.transform, Vector2.zero, Vector2.one, Vector2.zero, new Vector2(0f, -155f), new Color(0.03f, 0.05f, 0.13f, 0.95f));

            var backFromItemsBtn = CreateOutlinedButton("ShopBackFromItemsBtn", _shopItemsTabRoot.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -44f), new Vector2(460f, 52f), new Color(0.05f, 0.09f, 0.22f, 0.96f), Palette.PlayerLaser, out TMP_Text bfiLbl);
            bfiLbl.text = "← QUAY LẠI XEM CHIẾN CƠ";
            bfiLbl.fontSize = 22;
            bfiLbl.fontStyle = FontStyles.Bold;
            backFromItemsBtn.onClick.AddListener(() => SelectShopTab(0));

            CreateCenteredLabel("ItemsNote", _shopItemsTabRoot.transform, new Vector2(0f, 240f), new Vector2(920f, 64f),
                "Vật phẩm hỗ trợ kích hoạt nhanh ở góc dưới trái trong trận (Tối đa 9 cái/loại)",
                22, Palette.UiText);

            Color[] itemCardColors = { Palette.XpGem, Palette.PlayerLaser, Palette.GoldAccent };
            for (int i = 0; i < PlayerProfile.SupportItems.Length; i++)
            {
                HighTierGearInfo item = PlayerProfile.SupportItems[i];
                float y = 105f - i * 195f;
                var card = CreatePanel($"ShopItemCard_{i}", _shopItemsTabRoot.transform, new Vector2(0.05f, 0.5f), new Vector2(0.95f, 0.5f), new Vector2(0f, y - 82f), new Vector2(0f, y + 82f), Palette.UiPanel);
                var outline = card.AddComponent<Outline>();
                outline.effectColor = new Color(itemCardColors[i].r, itemCardColors[i].g, itemCardColors[i].b, 0.7f);
                outline.effectDistance = new Vector2(2f, -2f);

                var nameLbl = CreateLabel($"ItemName_{i}", card.transform, new Vector2(30, -32), new Vector2(540, 38), item.gearName, 26, itemCardColors[i]);
                nameLbl.fontStyle = FontStyles.Bold;

                _shopItemCountTexts[i] = CreateLabel($"ItemCnt_{i}", card.transform, new Vector2(30, -74), new Vector2(560, 34), "Đang có: 0/9", 22, Palette.GoldAccent);

                var descLbl = CreateLabel($"ItemDesc_{i}", card.transform, new Vector2(30, -118), new Vector2(610, 44), item.description, 19, Palette.UiText);
                descLbl.textWrappingMode = TextWrappingModes.Normal;

                int capturedIdx = i;
                _shopItemBuyBtns[i] = CreateButton($"ItemBuyBtn_{i}", card.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-145f, 0f), new Vector2(235f, 110f), itemCardColors[i], out _shopItemBtnLabels[i]);
                _shopItemBtnLabels[i].color = Palette.VoidBg;
                _shopItemBtnLabels[i].fontSize = 22;
                _shopItemBtnLabels[i].fontStyle = FontStyles.Bold;
                _shopItemBuyBtns[i].onClick.AddListener(() =>
                {
                    if (PlayerProfile.TryBuySupportItem(capturedIdx))
                    {
                        SpaceAudio.Instance?.PlayPickup();
                        RefreshShopScreen();
                    }
                });
            }

            _shopItemsTabRoot.SetActive(false);
            _shopPanel.SetActive(false);
        }

        private void OnShopActionClicked()
        {
            ShipTierInfo info = PlayerProfile.GetTierInfo(_shopPreviewTier);
            if (info.isUnlocked)
            {
                PlayerProfile.SelectedTier = _shopPreviewTier;
                _player?.ApplyProfileStats();
                SpaceAudio.Instance?.PlayLevelUp();
                RefreshShopScreen();
            }
            else if (PlayerProfile.TryUnlockShipTier(_shopPreviewTier))
            {
                _player?.ApplyProfileStats();
                SpaceAudio.Instance?.PlayLevelUp();
                RefreshShopScreen();
            }
        }

        private void RefreshShopScreen()
        {
            if (_shopCoinText != null)
                _shopCoinText.text = $"{PlayerProfile.Coins:N0} xu";
            if (_shopGemText != null)
                _shopGemText.text = $"{PlayerProfile.Gems:N0} gem";

            // Refresh Ship Showcase Tab
            _player?.RefreshVisualModel(_shopPreviewTier);
            ShipTierInfo info = PlayerProfile.GetTierInfo(_shopPreviewTier);
            Color tierColor = _shopPreviewTier switch
            {
                1 => Palette.HullSecondary,
                2 => Palette.XpGem,
                3 => Palette.PlayerLaser,
                4 => Palette.BossAccent,
                _ => Palette.GoldAccent
            };

            if (_shopRarityText != null)
            {
                _shopRarityText.text = $"* {info.rarityLabel} *";
                _shopRarityText.color = _shopPreviewTier == 1 ? Palette.PlayerLaser : tierColor;
            }
            if (_shopRibbonImg != null)
                _shopRibbonImg.color = tierColor;
            if (_shopShipNameText != null)
                _shopShipNameText.text = info.shipName;
            if (_shopShipDescText != null)
                _shopShipDescText.text = info.perkDescription;

            float[] shopVals = { info.hull, info.shield, info.damage, info.fireRate };
            Color emptyShopSeg = new Color(0.10f, 0.16f, 0.28f, 0.92f);
            for (int i = 0; i < 4; i++)
            {
                int filled = Mathf.Clamp(Mathf.RoundToInt((shopVals[i] / _shopStatMaxVals[i]) * ShopStatSegmentCount), 1, ShopStatSegmentCount);
                for (int s = 0; s < ShopStatSegmentCount; s++)
                {
                    if (_shopStatSegments[i, s] == null) continue;
                    _shopStatSegments[i, s].color = s < filled ? _shopStatColors[i] : emptyShopSeg;
                }
            }

            if (_shopStatVals[0] != null)
            {
                _shopStatVals[0].text = $"{info.hull:0}";
                _shopStatVals[1].text = $"{info.shield:0}";
                _shopStatVals[2].text = $"{info.damage:0}";
                _shopStatVals[3].text = $"{info.fireRate:0.0}/s";
            }

            if (_shopActionBtn != null)
            {
                bool isSelected = info.isUnlocked && PlayerProfile.SelectedTier == _shopPreviewTier;
                if (isSelected)
                {
                    _shopActionLbl.text = "ĐANG SỬ DỤNG";
                    _shopActionBtnImg.color = Palette.HullSecondary;
                    _shopActionLbl.color = Palette.UiText;
                    _shopActionBtn.interactable = false;
                }
                else if (info.isUnlocked)
                {
                    _shopActionLbl.text = "CHỌN PHI THUYỀN";
                    _shopActionBtnImg.color = Palette.XpGem;
                    _shopActionLbl.color = Palette.VoidBg;
                    _shopActionBtn.interactable = true;
                }
                else
                {
                    _shopActionLbl.text = $"MỞ KHÓA · {info.gemUnlockCost} GEM TÍM";
                    _shopActionBtnImg.color = Palette.PurpleGem;
                    _shopActionLbl.color = Palette.VoidBg;
                    _shopActionBtn.interactable = PlayerProfile.Gems >= info.gemUnlockCost;
                }
            }

            if (_shopOwnedText != null)
                _shopOwnedText.text = $"Sở hữu {PlayerProfile.GetUnlockedShipCount()}/5";

            for (int i = 0; i < 5; i++)
            {
                if (_shopThumbImgs[i] == null) continue;
                int t = i + 1;
                ShipTierInfo st = PlayerProfile.GetTierInfo(t);
                bool isPreview = t == _shopPreviewTier;
                bool isEquipped = st.isUnlocked && t == PlayerProfile.SelectedTier;
                string tag = isEquipped ? "ĐANG DÙNG" : (st.isUnlocked ? "ĐÃ MỞ" : $"{st.gemUnlockCost} GEM");
                _shopThumbLabels[i].text = $"MK-{t}\n{tag}";
                _shopThumbLabels[i].color = st.isUnlocked ? Palette.UiText : Palette.PurpleGem;
                _shopThumbImgs[i].color = isPreview ? new Color(0.10f, 0.16f, 0.34f, 0.98f) : new Color(0.05f, 0.08f, 0.18f, 0.92f);
                if (_shopThumbOutlines[i] != null)
                {
                    _shopThumbOutlines[i].effectColor = isPreview ? Palette.PurpleGem : (st.isUnlocked ? Palette.PlayerLaser : Palette.HullSecondary);
                    _shopThumbOutlines[i].effectDistance = isPreview ? new Vector2(3.5f, -3.5f) : new Vector2(2f, -2f);
                }
            }

            // Refresh High-Tier Gem Gear Tab
            for (int i = 0; i < PlayerProfile.HighTierGears.Length; i++)
            {
                HighTierGearInfo gear = PlayerProfile.HighTierGears[i];
                int lv = PlayerProfile.GetHighTierGearLevel(i);
                bool isMax = lv >= gear.maxLevel;
                int cost = PlayerProfile.GetHighTierGearCost(i);

                _gearLevelTexts[i].text = lv == 0 ? "Trạng thái: Chưa mở khóa" : $"Cấp hiện tại: LV {lv}/{gear.maxLevel}";
                _gearBars[i].value = lv;

                if (isMax)
                {
                    _gearBtnLabels[i].text = "TỐI ĐA";
                    _gearBuyBtns[i].interactable = false;
                }
                else
                {
                    string action = lv == 0 ? "MỞ KHÓA" : "NÂNG CẤP";
                    _gearBtnLabels[i].text = $"{action}\n{cost} GEM";
                    _gearBuyBtns[i].interactable = PlayerProfile.Gems >= cost;
                }
            }

            // Refresh Research Tech Tab
            for (int i = 0; i < PlayerProfile.ResearchTechs.Length; i++)
            {
                HighTierGearInfo tech = PlayerProfile.ResearchTechs[i];
                int lv = PlayerProfile.GetResearchLevel(i);
                bool isMax = lv >= tech.maxLevel;
                int cost = PlayerProfile.GetResearchCost(i);

                if (_researchLevelTexts[i] != null)
                    _researchLevelTexts[i].text = lv == 0 ? "Trạng thái: Chưa nghiên cứu" : $"Cấp hiện tại: LV {lv}/{tech.maxLevel}";
                if (_researchBars[i] != null)
                    _researchBars[i].value = lv;

                if (isMax)
                {
                    _researchBtnLabels[i].text = "TỐI ĐA";
                    _researchBuyBtns[i].interactable = false;
                }
                else
                {
                    _researchBtnLabels[i].text = $"NGHIÊN CỨU\n{cost:N0} XU";
                    _researchBuyBtns[i].interactable = PlayerProfile.Coins >= cost;
                }
            }

            // Refresh Support Items Tab
            for (int i = 0; i < PlayerProfile.SupportItems.Length; i++)
            {
                HighTierGearInfo item = PlayerProfile.SupportItems[i];
                int count = PlayerProfile.GetSupportItemCount(i);
                bool isFull = count >= PlayerProfile.MaxSupportItemStack;
                int cost = item.unlockGemCost;

                if (_shopItemCountTexts[i] != null)
                    _shopItemCountTexts[i].text = $"Đang có: {count}/{PlayerProfile.MaxSupportItemStack}";

                if (isFull)
                {
                    _shopItemBtnLabels[i].text = "ĐẦY KHO";
                    _shopItemBuyBtns[i].interactable = false;
                }
                else
                {
                    _shopItemBtnLabels[i].text = $"MUA\n{cost:N0} XU";
                    _shopItemBuyBtns[i].interactable = PlayerProfile.Coins >= cost;
                }
            }
        }

        private void BuildPauseMenu()
        {
            _pausePanel = CreatePanel("PausePanel", transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.02f, 0.04f, 0.11f, 0.88f));
            var card = CreatePill("PauseCard", _pausePanel.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(640f, 520f), new Color(0.04f, 0.08f, 0.19f, 0.98f), Palette.PlayerLaser);

            var title = CreateCenteredLabel("PauseTitle", card.transform, new Vector2(0f, 195f), new Vector2(560f, 54f), "TẠM DỪNG", 40, Palette.PlayerLaser);
            title.fontStyle = FontStyles.Bold;
            title.characterSpacing = 6f;

            var resumeBtn = CreateOutlinedButton("ResumeBtn", card.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 88f), new Vector2(480f, 76f), new Color(0.05f, 0.12f, 0.24f, 0.98f), Palette.XpGem, out TMP_Text resLbl);
            resLbl.text = "TIẾP TỤC CHIẾN ĐẤU";
            resLbl.color = Palette.XpGem;
            resLbl.fontSize = 26;
            resLbl.fontStyle = FontStyles.Bold;
            resumeBtn.onClick.AddListener(ClosePauseMenu);

            var muteBtn = CreateOutlinedButton("PauseMuteBtn", card.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -6f), new Vector2(480f, 72f), new Color(0.05f, 0.10f, 0.22f, 0.98f), Palette.GoldAccent, out _pauseMuteLbl);
            _pauseMuteLbl.fontSize = 24;
            _pauseMuteLbl.fontStyle = FontStyles.Bold;
            UpdateMuteLabels();
            muteBtn.onClick.AddListener(() =>
            {
                SpaceAudio.Instance?.ToggleMute();
                UpdateMuteLabels();
            });

            var replayBtn = CreateOutlinedButton("PauseReplayBtn", card.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -98f), new Vector2(480f, 72f), new Color(0.05f, 0.10f, 0.22f, 0.98f), Palette.OrangeAccent, out TMP_Text repLbl);
            repLbl.text = "CHƠI LẠI MÀN NÀY";
            repLbl.color = Palette.OrangeAccent;
            repLbl.fontSize = 24;
            repLbl.fontStyle = FontStyles.Bold;
            replayBtn.onClick.AddListener(() =>
            {
                Time.timeScale = 1f;
                _autoReplayNextLoad = true;
                GameLoop.Instance?.RestartRun();
            });

            var homeBtn = CreateOutlinedButton("PauseHomeBtn", card.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -190f), new Vector2(480f, 72f), new Color(0.06f, 0.08f, 0.18f, 0.98f), Palette.EnemyPrimary, out TMP_Text homeLbl);
            homeLbl.text = "VỀ MÀN HÌNH CHÍNH";
            homeLbl.color = Palette.EnemyPrimary;
            homeLbl.fontSize = 24;
            homeLbl.fontStyle = FontStyles.Bold;
            homeBtn.onClick.AddListener(() =>
            {
                Time.timeScale = 1f;
                GameLoop.Instance?.RestartRun();
            });

            _pausePanel.SetActive(false);
        }

        private void OpenPauseMenu()
        {
            if (GameLoop.Instance == null || GameLoop.Instance.State != RunState.Running) return;
            Time.timeScale = 0f;
            UpdateMuteLabels();
            if (_pausePanel != null) _pausePanel.SetActive(true);
        }

        private void ClosePauseMenu()
        {
            if (_pausePanel != null) _pausePanel.SetActive(false);
            if (GameLoop.Instance != null && GameLoop.Instance.State == RunState.Running)
                Time.timeScale = 1f;
        }

        private void UpdateMuteLabels()
        {
            bool muted = SpaceAudio.Instance != null && SpaceAudio.Instance.IsMuted;
            string txt = muted ? "ÂM THANH: TẮT" : "ÂM THANH: BẬT";
            Color c = muted ? Palette.EnemyPrimary : Palette.GoldAccent;
            if (_pauseMuteLbl != null) { _pauseMuteLbl.text = txt; _pauseMuteLbl.color = c; }
            if (_homeMuteLbl != null) { _homeMuteLbl.text = txt; _homeMuteLbl.color = c; }
        }

        private void OpenCampaignScreen()
        {
            _startPanel.SetActive(false);
            _campaignPanel.SetActive(true);
            RefreshCampaignScreen();
        }

        private void CloseCampaignScreen()
        {
            _campaignPanel.SetActive(false);
            _startPanel.SetActive(true);
            RefreshHomeHeader();
        }

        private void BuildCampaignScreen()
        {
            _campaignPanel = CreatePanel("CampaignPanel", transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.02f, 0.04f, 0.11f, 0.98f));

            // Top Pill Bar matching demo
            var topBar = CreatePanel("CampaignTopBar", _campaignPanel.transform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -130f), new Vector2(0f, 0f), new Color(0f, 0f, 0f, 0f));
            topBar.GetComponent<Image>().raycastTarget = false;

            var backBtn = CreateOutlinedButton("BackFromCampaignBtn", topBar.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(82f, 0f), new Vector2(86f, 56f), new Color(0.05f, 0.09f, 0.20f, 0.94f), Palette.PlayerLaser, out TMP_Text backLbl);
            backLbl.text = "←";
            backLbl.fontSize = 30;
            backBtn.onClick.AddListener(CloseCampaignScreen);

            var lvPill = CreatePill("CampLevelPill", topBar.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(215f, 0f), new Vector2(150f, 56f), new Color(0.05f, 0.09f, 0.20f, 0.94f), Palette.PlayerLaser);
            _campaignLevelText = CreateCenteredLabel("CampLevelTxt", lvPill.transform, Vector2.zero, new Vector2(140f, 46f), "LV 1", 25, Palette.UiText);
            _campaignLevelText.fontStyle = FontStyles.Bold;

            var coinPill = CreatePill("CampCoinPill", topBar.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-365f, 0f), new Vector2(220f, 56f), new Color(0.05f, 0.09f, 0.20f, 0.94f), Palette.PlayerLaser);
            _campaignCoinText = CreateCenteredLabel("CampaignCoins", coinPill.transform, Vector2.zero, new Vector2(205f, 46f), "0 xu", 24, Palette.GoldAccent);
            _campaignCoinText.fontStyle = FontStyles.Bold;

            var gemPill = CreatePill("CampGemPill", topBar.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-135f, 0f), new Vector2(205f, 56f), new Color(0.05f, 0.09f, 0.20f, 0.94f), Palette.PlayerLaser);
            _campaignGemText = CreateCenteredLabel("CampaignGems", gemPill.transform, Vector2.zero, new Vector2(190f, 46f), "0 gem", 24, Palette.PurpleGem);
            _campaignGemText.fontStyle = FontStyles.Bold;

            // Chapter Title
            var chapterTitle = CreateLabel("CampaignTitle", _campaignPanel.transform, new Vector2(48f, -158f), new Vector2(960f, 56f), "CHƯƠNG 1 · TIỀN TUYẾN", 38, Palette.UiText);
            chapterTitle.fontStyle = FontStyles.Bold;
            chapterTitle.raycastTarget = false;

            // Scrollable Stage List Container (works cleanly on both 16:9 and 9:16)
            var scrollGo = new GameObject("CampaignScroll", typeof(RectTransform), typeof(ScrollRect));
            scrollGo.transform.SetParent(_campaignPanel.transform, false);
            var scrollRt = scrollGo.GetComponent<RectTransform>();
            scrollRt.anchorMin = new Vector2(0.04f, 0f);
            scrollRt.anchorMax = new Vector2(0.96f, 1f);
            scrollRt.offsetMin = new Vector2(0f, 195f);
            scrollRt.offsetMax = new Vector2(0f, -205f);

            var viewport = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(Mask));
            viewport.transform.SetParent(scrollGo.transform, false);
            var vpRt = viewport.GetComponent<RectTransform>();
            vpRt.anchorMin = Vector2.zero;
            vpRt.anchorMax = Vector2.one;
            vpRt.offsetMin = Vector2.zero;
            vpRt.offsetMax = Vector2.zero;
            viewport.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.01f);
            viewport.GetComponent<Mask>().showMaskGraphic = false;

            var content = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            content.transform.SetParent(viewport.transform, false);
            var contentRt = content.GetComponent<RectTransform>();
            contentRt.anchorMin = new Vector2(0f, 1f);
            contentRt.anchorMax = new Vector2(1f, 1f);
            contentRt.pivot = new Vector2(0.5f, 1f);
            contentRt.anchoredPosition = Vector2.zero;
            contentRt.sizeDelta = new Vector2(0f, 0f);

            var vlg = content.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 18f;
            vlg.padding = new RectOffset(6, 6, 8, 8);
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var csf = content.GetComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var scroll = scrollGo.GetComponent<ScrollRect>();
            scroll.viewport = vpRt;
            scroll.content = contentRt;
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;

            // 6 Stage Cards (AST-01 .. AST-06 BASTION)
            for (int i = 0; i < PlayerProfile.CampaignStages.Length; i++)
            {
                int stageNum = i + 1;
                CampaignStageInfo st = PlayerProfile.CampaignStages[i];
                float cardH = st.isBossStage ? 168f : 128f;

                var cardBtn = CreateOutlinedButton($"StageNode_{stageNum}", content.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(0f, cardH), Palette.UiPanel, Palette.HullSecondary, out TMP_Text unusedLbl);
                Destroy(unusedLbl.gameObject);

                var le = cardBtn.gameObject.AddComponent<LayoutElement>();
                le.preferredHeight = cardH;

                _stageNodeBtns[i] = cardBtn;
                _stageNodeImgs[i] = cardBtn.GetComponent<Image>();
                _stageNodeOutlines[i] = cardBtn.GetComponent<Outline>();

                // Left text block
                if (st.isBossStage)
                {
                    var bossTag = CreateLabel($"StageBossTag_{stageNum}", cardBtn.transform, new Vector2(30f, -26f), new Vector2(200f, 28f), "BOSS", 20, Palette.EnemyPrimary);
                    bossTag.fontStyle = FontStyles.Bold;
                    bossTag.raycastTarget = false;

                    _stageNodeLabels[i] = CreateLabel($"StageTitle_{stageNum}", cardBtn.transform, new Vector2(30f, -68f), new Vector2(640f, 44f), st.code, 34, Palette.UiText);
                    _stageNodeLabels[i].fontStyle = FontStyles.Bold;
                    _stageNodeLabels[i].raycastTarget = false;

                    var sub = CreateLabel($"StageSub_{stageNum}", cardBtn.transform, new Vector2(30f, -118f), new Vector2(640f, 36f), st.subtitle, 22, new Color(0.68f, 0.75f, 0.88f, 0.92f));
                    sub.raycastTarget = false;
                }
                else
                {
                    _stageNodeLabels[i] = CreateLabel($"StageTitle_{stageNum}", cardBtn.transform, new Vector2(30f, -40f), new Vector2(620f, 42f), st.code, 30, Palette.UiText);
                    _stageNodeLabels[i].fontStyle = FontStyles.Bold;
                    _stageNodeLabels[i].raycastTarget = false;

                    var sub = CreateLabel($"StageSub_{stageNum}", cardBtn.transform, new Vector2(30f, -86f), new Vector2(620f, 34f), st.subtitle, 22, new Color(0.62f, 0.71f, 0.86f, 0.90f));
                    sub.raycastTarget = false;
                }

                // Right star icons (3 vector 8-point stars) + lock badge
                _stageLockLabels[i] = CreateLabel($"StageLock_{stageNum}", cardBtn.transform, new Vector2(0f, 0f), new Vector2(180f, 50f), "Khóa", 24, new Color(0.55f, 0.62f, 0.74f, 0.85f));
                var lockRt = _stageLockLabels[i].GetComponent<RectTransform>();
                lockRt.anchorMin = new Vector2(1f, 0.5f);
                lockRt.anchorMax = new Vector2(1f, 0.5f);
                lockRt.pivot = new Vector2(1f, 0.5f);
                lockRt.anchoredPosition = new Vector2(-28f, 0f);
                _stageLockLabels[i].alignment = TextAlignmentOptions.MidlineRight;
                _stageLockLabels[i].raycastTarget = false;

                var starGroup = new GameObject($"StageStarGroup_{stageNum}", typeof(RectTransform));
                starGroup.transform.SetParent(cardBtn.transform, false);
                var sgRt = starGroup.GetComponent<RectTransform>();
                sgRt.anchorMin = new Vector2(1f, 0.5f);
                sgRt.anchorMax = new Vector2(1f, 0.5f);
                sgRt.pivot = new Vector2(1f, 0.5f);
                sgRt.anchoredPosition = new Vector2(-28f, 0f);
                sgRt.sizeDelta = new Vector2(130f, 40f);
                _stageStarGroups[i] = starGroup;

                for (int s = 0; s < 3; s++)
                {
                    float sx = -92f + s * 36f;
                    var a = new GameObject($"Star_{s}_A", typeof(RectTransform), typeof(Image));
                    a.transform.SetParent(starGroup.transform, false);
                    var aRt = a.GetComponent<RectTransform>();
                    aRt.anchorMin = new Vector2(1f, 0.5f);
                    aRt.anchorMax = new Vector2(1f, 0.5f);
                    aRt.anchoredPosition = new Vector2(sx, 0f);
                    aRt.sizeDelta = new Vector2(18f, 18f);
                    var aImg = a.GetComponent<Image>();
                    aImg.raycastTarget = false;

                    var b = new GameObject($"Star_{s}_B", typeof(RectTransform), typeof(Image));
                    b.transform.SetParent(starGroup.transform, false);
                    var bRt = b.GetComponent<RectTransform>();
                    bRt.anchorMin = new Vector2(1f, 0.5f);
                    bRt.anchorMax = new Vector2(1f, 0.5f);
                    bRt.anchoredPosition = new Vector2(sx, 0f);
                    bRt.sizeDelta = new Vector2(18f, 18f);
                    bRt.localRotation = Quaternion.Euler(0f, 0f, 45f);
                    var bImg = b.GetComponent<Image>();
                    bImg.raycastTarget = false;

                    _stageStarIcons[i, s * 2] = aImg;
                    _stageStarIcons[i, s * 2 + 1] = bImg;
                }

                cardBtn.onClick.AddListener(() => SelectCampaignStage(stageNum));
            }

            // Bottom Detail + RA TRẬN Button (orange border matching demo)
            _campaignDetailText = CreateCenteredLabel("CampaignDetail", _campaignPanel.transform, Vector2.zero, new Vector2(940f, 44f), "", 22, new Color(0.75f, 0.83f, 0.96f, 0.95f));
            var detailRt = _campaignDetailText.GetComponent<RectTransform>();
            detailRt.anchorMin = new Vector2(0.5f, 0f);
            detailRt.anchorMax = new Vector2(0.5f, 0f);
            detailRt.anchoredPosition = new Vector2(0f, 154f);
            _campaignDetailText.raycastTarget = false;

            _launchStageBtn = CreateOutlinedButton("LaunchStageBtn", _campaignPanel.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 76f), new Vector2(860f, 96f), new Color(0.04f, 0.08f, 0.18f, 0.98f), Palette.OrangeAccent, out _launchStageLbl);
            _launchStageLbl.text = "RA TRẬN";
            _launchStageLbl.color = Palette.OrangeAccent;
            _launchStageLbl.fontSize = 34;
            _launchStageLbl.fontStyle = FontStyles.Bold;
            _launchStageBtn.onClick.AddListener(() =>
            {
                BeginMatchWithLoading(_selectedStage);
            });

            _campaignPanel.SetActive(false);
        }

        private void BuildSplashScreen()
        {
            _splashPanel = CreatePanel("SplashPanel", transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.02f, 0.03f, 0.09f, 0.96f));

            var badgePill = CreatePill("SplashBadge", _splashPanel.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 250f), new Vector2(380f, 48f), new Color(0.06f, 0.11f, 0.25f, 0.96f), Palette.PlayerLaser);
            var badgeTxt = CreateCenteredLabel("SplashBadgeTxt", badgePill.transform, Vector2.zero, new Vector2(360f, 40f), "3D SPACE SHOOTER", 20, Palette.PlayerLaser);
            badgeTxt.fontStyle = FontStyles.Bold;
            badgeTxt.characterSpacing = 4f;

            var title1 = CreateCenteredLabel("SplashTitle1", _splashPanel.transform, new Vector2(0f, 130f), new Vector2(920f, 120f), "GALAXY", 104, Palette.PlayerLaser);
            title1.fontStyle = FontStyles.Bold;
            title1.characterSpacing = 14f;

            var title2 = CreateCenteredLabel("SplashTitle2", _splashPanel.transform, new Vector2(0f, 28f), new Vector2(820f, 80f), "STRIKE", 64, Palette.OrangeAccent);
            title2.fontStyle = FontStyles.Bold;
            title2.characterSpacing = 22f;

            var subTxt = CreateCenteredLabel("SplashSub", _splashPanel.transform, new Vector2(0f, -65f), new Vector2(800f, 44f), "6 Màn Chiến Dịch · 5 Chiến Cơ · Hệ Thống Nâng Cấp Roguelite", 22, new Color(0.74f, 0.84f, 0.98f, 0.92f));
            subTxt.raycastTarget = false;

            var startBtn = CreateOutlinedButton("SplashStartBtn", _splashPanel.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -210f), new Vector2(560f, 96f), new Color(0.04f, 0.09f, 0.22f, 0.98f), Palette.OrangeAccent, out _splashTapLabel);
            _splashTapLabel.text = "CHẠM ĐỂ KHỞI ĐỘNG";
            _splashTapLabel.fontSize = 32;
            _splashTapLabel.fontStyle = FontStyles.Bold;
            _splashTapLabel.color = Palette.OrangeAccent;

            startBtn.onClick.AddListener(DismissSplashScreen);

            var versionTxt = CreateCenteredLabel("SplashVersion", _splashPanel.transform, new Vector2(0f, -340f), new Vector2(600f, 36f), "UNITY 6 URP · READY FOR LAUNCH", 18, new Color(0.45f, 0.55f, 0.72f, 0.85f));
            versionTxt.raycastTarget = false;

            _splashPanel.SetActive(!_sessionSplashShown);
        }

        private void DismissSplashScreen()
        {
            _sessionSplashShown = true;
            SpaceAudio.Instance?.PlayLevelUp();
            if (_splashPanel != null) _splashPanel.SetActive(false);
            if (_startPanel != null) _startPanel.SetActive(true);
            RefreshHomeHeader();
        }

        private void BuildLoadingScreen()
        {
            _loadingPanel = CreatePanel("LoadingPanel", transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.02f, 0.04f, 0.11f, 0.99f));

            var tagPill = CreatePill("LoadTag", _loadingPanel.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 225f), new Vector2(360f, 46f), new Color(0.06f, 0.11f, 0.24f, 0.96f), Palette.PlayerLaser);
            var tagTxt = CreateCenteredLabel("LoadTagTxt", tagPill.transform, Vector2.zero, new Vector2(340f, 38f), "ĐANG TRIỂN KHAI NHIỆM VỤ", 20, Palette.PlayerLaser);
            tagTxt.fontStyle = FontStyles.Bold;

            _loadingStageText = CreateCenteredLabel("LoadStageTxt", _loadingPanel.transform, new Vector2(0f, 130f), new Vector2(900f, 64f), "AST-01 · QUỸ ĐẠO TRÁI ĐẤT", 42, Palette.UiText);
            _loadingStageText.fontStyle = FontStyles.Bold;

            _loadingSubText = CreateCenteredLabel("LoadSubTxt", _loadingPanel.transform, new Vector2(0f, 66f), new Vector2(860f, 40f), "3 Boss đặc biệt · Đội hình Trinh sát", 23, new Color(0.70f, 0.80f, 0.95f, 0.92f));

            var shipPill = CreatePill("LoadShipPill", _loadingPanel.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -10f), new Vector2(560f, 62f), new Color(0.05f, 0.09f, 0.21f, 0.96f), Palette.GoldAccent);
            _loadingShipText = CreateCenteredLabel("LoadShipTxt", shipPill.transform, Vector2.zero, new Vector2(540f, 44f), "CHIẾN CƠ: STAR SPARROW MK-I", 24, Palette.GoldAccent);
            _loadingShipText.fontStyle = FontStyles.Bold;

            _loadingBar = CreateBar("LoadingBar", _loadingPanel.transform, new Vector2(0f, 0f), new Vector2(760f, 20f), Palette.PlayerLaser);
            var lbRt = _loadingBar.GetComponent<RectTransform>();
            lbRt.anchorMin = new Vector2(0.5f, 0.5f);
            lbRt.anchorMax = new Vector2(0.5f, 0.5f);
            lbRt.pivot = new Vector2(0.5f, 0.5f);
            lbRt.anchoredPosition = new Vector2(0f, -135f);
            _loadingBar.maxValue = 1f;
            _loadingBar.value = 0f;

            _loadingPercentText = CreateCenteredLabel("LoadPctTxt", _loadingPanel.transform, new Vector2(0f, -178f), new Vector2(200f, 40f), "0%", 26, Palette.PlayerLaser);
            _loadingPercentText.fontStyle = FontStyles.Bold;

            _loadingStatusText = CreateCenteredLabel("LoadStatusTxt", _loadingPanel.transform, new Vector2(0f, -226f), new Vector2(820f, 40f), "Đang khởi động lò phản ứng...", 22, new Color(0.75f, 0.85f, 0.98f, 0.94f));

            _loadingPanel.SetActive(false);
        }

        private void BeginMatchWithLoading(int stageIndex)
        {
            if (_isLoadingMatch) return;
            PlayerProfile.SelectedStage = Mathf.Clamp(stageIndex, 1, PlayerProfile.CampaignStages.Length);
            StartCoroutine(LoadMatchRoutine(PlayerProfile.SelectedStage));
        }

        private IEnumerator LoadMatchRoutine(int stageIndex)
        {
            _isLoadingMatch = true;
            if (_campaignPanel != null) _campaignPanel.SetActive(false);
            if (_startPanel != null) _startPanel.SetActive(false);
            if (_loadingPanel != null) _loadingPanel.SetActive(true);

            CampaignStageInfo st = PlayerProfile.CampaignStages[Mathf.Clamp(stageIndex - 1, 0, PlayerProfile.CampaignStages.Length - 1)];
            ShipTierInfo ship = PlayerProfile.GetTierInfo(PlayerProfile.SelectedTier);

            if (_loadingStageText != null) _loadingStageText.text = $"{st.code} · {st.stageName.ToUpperInvariant()}";
            if (_loadingSubText != null) _loadingSubText.text = st.subtitle;
            if (_loadingShipText != null) _loadingShipText.text = $"CHIẾN CƠ: {ship.shipName}";

            FindFirstObjectByType<WaveSpawner>()?.ApplyStageEnvironment(stageIndex);

            const float loadDuration = 1.25f;
            float elapsed = 0f;
            while (elapsed < loadDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float p = Mathf.Clamp01(elapsed / loadDuration);
                if (_loadingBar != null) _loadingBar.value = p;
                if (_loadingPercentText != null) _loadingPercentText.text = $"{Mathf.RoundToInt(p * 100f)}%";

                if (_loadingStatusText != null)
                {
                    if (p < 0.35f) _loadingStatusText.text = "Đang khởi động lò phản ứng...";
                    else if (p < 0.70f) _loadingStatusText.text = "Đang đồng bộ hệ thống vũ khí & khiên...";
                    else if (p < 0.95f) _loadingStatusText.text = "Đang thiết lập tọa độ chiến trường...";
                    else _loadingStatusText.text = "SẴN SÀNG KHAI HỎA!";
                }
                yield return null;
            }

            if (_loadingPanel != null) _loadingPanel.SetActive(false);
            _isLoadingMatch = false;
            GameLoop.Instance?.StartRun();
        }

        private void RefreshCampaignScreen()
        {
            if (_campaignLevelText != null)
                _campaignLevelText.text = $"LV {PlayerProfile.PlayerLevel}";
            if (_campaignCoinText != null)
                _campaignCoinText.text = $"{PlayerProfile.Coins:N0} xu";
            if (_campaignGemText != null)
                _campaignGemText.text = $"{PlayerProfile.Gems:N0} gem";

            for (int i = 0; i < PlayerProfile.CampaignStages.Length; i++)
            {
                CampaignStageInfo st = PlayerProfile.CampaignStages[i];
                bool unlocked = PlayerProfile.IsStageUnlocked(st.stageIndex);
                int stars = PlayerProfile.GetStageStars(st.stageIndex);

                if (!unlocked)
                {
                    _stageLockLabels[i].gameObject.SetActive(true);
                    _stageStarGroups[i].SetActive(false);
                }
                else
                {
                    _stageLockLabels[i].gameObject.SetActive(false);
                    _stageStarGroups[i].SetActive(true);
                    Color dimStar = new Color(0.24f, 0.30f, 0.43f, 0.9f);
                    for (int s = 0; s < 3; s++)
                    {
                        Color c = s < stars ? Palette.GoldAccent : dimStar;
                        if (_stageStarIcons[i, s * 2] != null) _stageStarIcons[i, s * 2].color = c;
                        if (_stageStarIcons[i, s * 2 + 1] != null) _stageStarIcons[i, s * 2 + 1].color = c;
                    }
                }
            }

            SelectCampaignStage(PlayerProfile.SelectedStage);
        }

        private void SelectCampaignStage(int stageIndex)
        {
            _selectedStage = Mathf.Clamp(stageIndex, 1, PlayerProfile.CampaignStages.Length);
            CampaignStageInfo st = PlayerProfile.CampaignStages[_selectedStage - 1];
            bool unlocked = PlayerProfile.IsStageUnlocked(st.stageIndex);
            bool canPlay = unlocked && st.isImplemented;

            for (int i = 0; i < PlayerProfile.CampaignStages.Length; i++)
            {
                if (_stageNodeImgs[i] == null) continue;
                bool isSel = (i + 1) == _selectedStage;
                CampaignStageInfo nodeSt = PlayerProfile.CampaignStages[i];
                bool nodeUnlocked = PlayerProfile.IsStageUnlocked(nodeSt.stageIndex);

                if (nodeSt.isBossStage)
                {
                    _stageNodeImgs[i].color = isSel ? new Color(0.24f, 0.07f, 0.12f, 0.98f) : new Color(0.16f, 0.05f, 0.09f, 0.94f);
                    if (_stageNodeOutlines[i] != null)
                    {
                        _stageNodeOutlines[i].effectColor = Palette.EnemyPrimary;
                        _stageNodeOutlines[i].effectDistance = isSel ? new Vector2(3.5f, -3.5f) : new Vector2(2f, -2f);
                    }
                }
                else
                {
                    _stageNodeImgs[i].color = isSel
                        ? new Color(0.07f, 0.14f, 0.30f, 0.98f)
                        : (nodeUnlocked ? new Color(0.05f, 0.09f, 0.21f, 0.94f) : new Color(0.04f, 0.07f, 0.16f, 0.88f));
                    if (_stageNodeOutlines[i] != null)
                    {
                        _stageNodeOutlines[i].effectColor = isSel
                            ? Palette.PlayerLaser
                            : (nodeUnlocked ? new Color(0.18f, 0.62f, 0.85f, 0.85f) : Palette.HullSecondary);
                        _stageNodeOutlines[i].effectDistance = isSel ? new Vector2(3.5f, -3.5f) : new Vector2(2f, -2f);
                    }
                }
            }

            string gemReward = st.rewardGems > 0 ? $" · +{st.rewardGems} Gem tím" : "";
            if (canPlay)
            {
                FindFirstObjectByType<WaveSpawner>()?.ApplyStageEnvironment(_selectedStage);
                _campaignDetailText.text = $"{st.code} · Thưởng: +{st.rewardCoins} Xu{gemReward} · 3 Boss = 3 Sao";
                _launchStageLbl.text = "RA TRẬN";
                _launchStageLbl.color = Palette.OrangeAccent;
                _launchStageBtn.interactable = true;
            }
            else if (!unlocked)
            {
                _campaignDetailText.text = $"{st.code} · Chưa mở khóa (Cần vượt qua màn trước)";
                _launchStageLbl.text = "CHƯA MỞ KHÓA";
                _launchStageLbl.color = new Color(0.55f, 0.62f, 0.75f, 0.9f);
                _launchStageBtn.interactable = false;
            }
            else
            {
                _campaignDetailText.text = $"{st.code} · Thưởng: +{st.rewardCoins} Xu{gemReward} · Đang cập nhật nội dung";
                _launchStageLbl.text = "ĐANG CẬP NHẬT";
                _launchStageLbl.color = new Color(0.55f, 0.62f, 0.75f, 0.9f);
                _launchStageBtn.interactable = false;
            }
        }

        private void RefreshHangarScreen()
        {
            if (_hangarLevelText != null)
                _hangarLevelText.text = $"LV {PlayerProfile.PlayerLevel}";
            if (_hangarCoinText != null)
                _hangarCoinText.text = $"{PlayerProfile.Coins:N0} xu";
            if (_hangarGemText != null)
                _hangarGemText.text = $"{PlayerProfile.Gems:N0} gem";

            SelectPreviewTier(_previewTier);

            float dmg = PlayerProfile.GetEffectiveDamage();
            float hull = PlayerProfile.GetEffectiveHull();
            float fr = PlayerProfile.GetEffectiveFireRateDisplay();

            float[] statVals = { dmg, hull, fr };
            Color emptySeg = new Color(0.10f, 0.16f, 0.28f, 0.92f);
            for (int i = 0; i < 3; i++)
            {
                int filled = Mathf.Clamp(Mathf.RoundToInt((statVals[i] / _hangarStatMaxVals[i]) * HangarStatSegmentCount), 1, HangarStatSegmentCount);
                for (int s = 0; s < HangarStatSegmentCount; s++)
                {
                    if (_hangarStatSegments[i, s] == null) continue;
                    if (s < filled)
                        _hangarStatSegments[i, s].color = s >= HangarStatSegmentCount - 3 ? Palette.GoldAccent : Palette.PlayerLaser;
                    else
                        _hangarStatSegments[i, s].color = emptySeg;
                }
            }

            if (_hangarStatVals[0] != null)
            {
                _hangarStatVals[0].text = $"{dmg:0}";
                _hangarStatVals[1].text = $"{hull:0}";
                _hangarStatVals[2].text = $"{fr:0.0}";
            }

            ShipStatType[] subStats = { ShipStatType.Damage, ShipStatType.FireRate, ShipStatType.Hull };
            for (int i = 0; i < 3; i++)
            {
                int lv = PlayerProfile.GetStatLevel(subStats[i]);
                if (_subSystemLvTexts[i] != null)
                    _subSystemLvTexts[i].text = $"Cấp {lv}";
                if (_subSystemOutlines[i] != null)
                {
                    bool sel = i == _selectedSubSystem;
                    _subSystemOutlines[i].effectColor = sel ? Palette.PlayerLaser : Palette.HullSecondary;
                    _subSystemOutlines[i].effectDistance = sel ? new Vector2(3.5f, -3.5f) : new Vector2(2f, -2f);
                }
            }

            ShipStatType activeStat = subStats[Mathf.Clamp(_selectedSubSystem, 0, 2)];
            int curLv = PlayerProfile.GetStatLevel(activeStat);
            bool isMax = curLv >= PlayerProfile.MaxStatLevel;
            if (isMax)
            {
                _hangarUpgradeLbl.text = "ĐÃ TỐI ĐA";
                _hangarUpgradeLbl.color = new Color(0.55f, 0.62f, 0.75f, 0.9f);
                _hangarUpgradeBtn.interactable = false;
            }
            else
            {
                int cost = PlayerProfile.GetNextUpgradeCost(activeStat);
                bool canAfford = PlayerProfile.CanAffordUpgrade(activeStat);
                _hangarUpgradeLbl.text = $"NÂNG CẤP · {cost:N0} xu";
                _hangarUpgradeLbl.color = canAfford ? Palette.OrangeAccent : new Color(0.65f, 0.55f, 0.45f, 0.85f);
                _hangarUpgradeBtn.interactable = canAfford;
            }
        }
    }
}
