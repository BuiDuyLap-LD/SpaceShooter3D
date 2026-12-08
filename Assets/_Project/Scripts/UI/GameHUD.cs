using SpaceShooter3D.Combat;
using SpaceShooter3D.Core;
using SpaceShooter3D.Enemies;
using SpaceShooter3D.Player;
using SpaceShooter3D.Progression;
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
        private Slider _shieldBar;
        private Slider _xpBar;
        private Slider _bossBar;
        private GameObject _bossBarRoot;

        private TMP_Text _hullText;
        private TMP_Text _shieldText;
        private TMP_Text _levelText;
        private TMP_Text _timerText;
        private TMP_Text _scoreText;
        private TMP_Text _waveText;
        private TMP_Text _empText;
        private Button _empButton;

        // Home / Hangar UI
        private GameObject _startPanel;
        private TMP_Text _homeCoinText;
        private TMP_Text _shipTitleText;
        private TMP_Text _shipStatusBadge;
        private TMP_Text _shipStatsText;
        private TMP_Text _shipPerkText;
        private Button _openUpgradeBtn;
        private Button _playButton;
        private readonly Button[] _tierButtons = new Button[5];
        private readonly Image[] _tierButtonImages = new Image[5];
        private int _previewTier = 1;

        // Separate Ship Upgrade Screen (Tier 1)
        private GameObject _upgradeScreenPanel;
        private TMP_Text _upgradeCoinText;
        private readonly TMP_Text[] _statLevelTexts = new TMP_Text[3];
        private readonly TMP_Text[] _statValueTexts = new TMP_Text[3];
        private readonly Slider[] _statBars = new Slider[3];
        private readonly Button[] _statUpgradeBtns = new Button[3];
        private readonly TMP_Text[] _statBtnLabels = new TMP_Text[3];

        // Separate Campaign Map Screen (5 Stages)
        private GameObject _campaignPanel;
        private TMP_Text _campaignProgressText;
        private TMP_Text _campaignCoinText;
        private TMP_Text _campaignDetailText;
        private Button _launchStageBtn;
        private TMP_Text _launchStageLbl;
        private readonly Button[] _stageNodeBtns = new Button[5];
        private readonly Image[] _stageNodeImgs = new Image[5];
        private readonly TMP_Text[] _stageNodeLabels = new TMP_Text[5];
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
        private TMP_Text _endScore;

        private readonly Button[] _choiceButtons = new Button[3];
        private readonly TMP_Text[] _choiceTitles = new TMP_Text[3];
        private readonly TMP_Text[] _choiceDescs = new TMP_Text[3];
        private Button _rerollBtn;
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
                OnStateChanged(GameLoop.Instance.State);
                OnTimerChanged(GameLoop.Instance.SurvivalTimeRemaining);
                OnXpChanged(GameLoop.Instance.Level, GameLoop.Instance.CurrentXp, GameLoop.Instance.XpToNextLevel);
            }

            if (_playerHealth != null)
            {
                OnPlayerHealthChanged(_playerHealth.CurrentHull, _playerHealth.MaxHull, _playerHealth.CurrentShield, _playerHealth.MaxShield);
            }

            SelectPreviewTier(PlayerProfile.SelectedTier);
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
            _timerText.color = total <= 10 ? Palette.GoldAccent : Palette.PlayerLaser;
        }

        private void Update()
        {
            if (_player != null && _empText != null && _empButton != null)
            {
                if (_player.IsEmpReady)
                {
                    _empText.text = "EMP\nREADY";
                    _empButton.interactable = true;
                }
                else
                {
                    _empText.text = $"EMP\n{_player.EmpCooldownRemaining:0.0}s";
                    _empButton.interactable = false;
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
                        ShowBossBanner("INVASION MOTHERSHIP APPROACHING!");
                    }
                }
                if (_boss != null && _boss.Health != null)
                {
                    _bossBarRoot.SetActive(true);
                    _bossBar.value = _boss.Health.CurrentHull / Mathf.Max(1f, _boss.Health.MaxHull);
                }
            }
            else if (_bossBarRoot != null)
            {
                _bossBarRoot.SetActive(false);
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
            if (_hullBar != null) _hullBar.value = hull / Mathf.Max(1f, maxHull);
            if (_shieldBar != null) _shieldBar.value = maxShield > 0f ? shield / maxShield : 0f;
            if (_hullText != null) _hullText.text = $"{Mathf.CeilToInt(hull)}";
            if (_shieldText != null) _shieldText.text = $"{Mathf.CeilToInt(shield)}";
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
                _waveText.text = GameLoop.Instance != null && GameLoop.Instance.BossActive ? "BOSS" : $"WAVE {wave}/{total}";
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

            _startPanel.SetActive(isHome);
            if (!isHome && _upgradeScreenPanel != null)
                _upgradeScreenPanel.SetActive(false);
            if (!isHome && _campaignPanel != null)
                _campaignPanel.SetActive(false);
            _topBar.SetActive(isCombat);
            _empButton.gameObject.SetActive(isCombat);
            _levelUpPanel.SetActive(state == RunState.LevelUp);
            _endPanel.SetActive(state == RunState.Won || state == RunState.Lost);

            if (isHome)
            {
                if (_homeCoinText != null)
                    _homeCoinText.text = $"COIN: {PlayerProfile.Coins}";
                SelectPreviewTier(_previewTier);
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
                _endTitle.text = won ? "CHÚC MỪNG CHIẾN THẮNG!" : "PHI THUYỀN ĐÃ HỎNG";
                _endTitle.color = won ? Palette.GoldAccent : Palette.EnemyPrimary;

                int matchCoins = GameLoop.Instance?.MatchCoins ?? 0;
                int bonus = GameLoop.Instance?.VictoryBonusAwarded ?? 0;
                int score = GameLoop.Instance?.Score ?? 0;
                _endScore.text =
                    $"Điểm số: {score}\n" +
                    $"Coin nhặt trong trận: +{matchCoins}\n" +
                    (won ? $"Thưởng qua màn: +{bonus} Coin\n" : "") +
                    $"Tổng Coin hiện có: {PlayerProfile.Coins}";
            }
        }

        private void SelectPreviewTier(int tier)
        {
            _previewTier = Mathf.Clamp(tier, 1, 5);
            ShipTierInfo info = PlayerProfile.GetTierInfo(_previewTier);

            if (_shipTitleText != null)
                _shipTitleText.text = $"CẤP {info.tier} · {info.shipName}";

            if (_shipStatusBadge != null)
            {
                _shipStatusBadge.text = info.isUnlocked
                    ? "ĐÃ MỞ KHÓA · SẴN SÀNG XUẤT KÍCH"
                    : $"ĐANG CẬP NHẬT (Tạm khóa · Cần {info.upgradeCost} Coin)";
                _shipStatusBadge.color = info.isUnlocked ? Palette.XpGem : Palette.GoldAccent;
            }

            if (_shipStatsText != null)
            {
                float hull = info.tier == 1 ? PlayerProfile.GetEffectiveHull() : info.hull;
                float dmg = info.tier == 1 ? PlayerProfile.GetEffectiveDamage() : info.damage;
                float fr = info.tier == 1 ? PlayerProfile.GetEffectiveFireRateDisplay() : info.fireRate;
                _shipStatsText.text =
                    $"Hull: {hull:0}   |   Shield: {info.shield:0}\n" +
                    $"Damage: {dmg:0}   |   Fire Rate: {fr:0.0}/s";
            }

            if (_shipPerkText != null)
            {
                _shipPerkText.text = $"Đặc quyền: {info.perkTitle}\n{info.perkDescription}";
            }

            if (_openUpgradeBtn != null)
                _openUpgradeBtn.interactable = info.isUnlocked;

            if (_playButton != null)
            {
                _playButton.interactable = info.isUnlocked;
            }

            for (int i = 0; i < 5; i++)
            {
                if (_tierButtonImages[i] == null) continue;
                bool selected = (i + 1) == _previewTier;
                bool unlocked = PlayerProfile.GetTierInfo(i + 1).isUnlocked;
                _tierButtonImages[i].color = selected
                    ? (unlocked ? Palette.XpGem : Palette.GoldAccent)
                    : (unlocked ? Palette.HullSecondary : new Color(0.12f, 0.14f, 0.22f, 0.9f));
            }
        }

        private void RefreshChoices()
        {
            for (int i = 0; i < 3; i++)
            {
                if (i < _upgrades.CurrentChoices.Count)
                {
                    var opt = _upgrades.CurrentChoices[i];
                    _choiceTitles[i].text = $"[{opt.rarity}] {opt.title}  (LV {opt.currentStacks + 1}/{opt.maxStacks})";
                    _choiceDescs[i].text = opt.description;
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

            // Top Combat HUD bar
            _topBar = CreatePanel("TopBar", transform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -155f), new Vector2(0f, 0f), new Color(0.04f, 0.06f, 0.14f, 0.78f));
            _hullBar = CreateBar("HullBar", _topBar.transform, new Vector2(30, -35), new Vector2(460, 26), Palette.EnemyPrimary);
            _hullText = CreateLabel("HullText", _topBar.transform, new Vector2(500, -35), new Vector2(100, 32), "125", 24, Palette.UiText);

            _shieldBar = CreateBar("ShieldBar", _topBar.transform, new Vector2(600, -35), new Vector2(360, 26), Palette.PlayerLaser);
            _shieldText = CreateLabel("ShieldText", _topBar.transform, new Vector2(975, -35), new Vector2(90, 32), "40", 24, Palette.UiText);

            _levelText = CreateLabel("LevelText", _topBar.transform, new Vector2(30, -95), new Vector2(95, 34), "LV 1", 24, Palette.GoldAccent);
            _xpBar = CreateBar("XpBar", _topBar.transform, new Vector2(130, -95), new Vector2(240, 22), Palette.XpGem);
            bool showRoguelite = GameLoop.Instance != null && GameLoop.Instance.IsRogueliteEnabled;
            _levelText.gameObject.SetActive(showRoguelite);
            _xpBar.gameObject.SetActive(showRoguelite);

            _timerText = CreateLabel("TimerText", _topBar.transform, new Vector2(435, -95), new Vector2(150, 42), "01:00", 34, Palette.PlayerLaser);
            _timerText.fontStyle = FontStyles.Bold;
            _scoreText = CreateLabel("ScoreText", _topBar.transform, new Vector2(615, -95), new Vector2(220, 36), "★ 0", 26, Palette.GoldAccent);
            _waveText = CreateLabel("WaveText", _topBar.transform, new Vector2(855, -95), new Vector2(200, 36), "WAVE 1/3", 24, Palette.UiText);

            // Boss HP bar
            _bossBarRoot = CreatePanel("BossBarRoot", transform, new Vector2(0.15f, 1f), new Vector2(0.85f, 1f), new Vector2(0f, -215f), new Vector2(0f, -170f), new Color(0.15f, 0.04f, 0.12f, 0.85f));
            _bossBar = CreateBar("BossBar", _bossBarRoot.transform, new Vector2(16, -22), new Vector2(720, 22), Palette.BossAccent);
            _bossBarRoot.SetActive(false);

            // Boss dialogue / warning toast
            _bossBanner = CreatePanel("BossBanner", transform, new Vector2(0.1f, 0f), new Vector2(0.9f, 0f), new Vector2(0f, 220f), new Vector2(0f, 300f), new Color(0.08f, 0.04f, 0.14f, 0.90f));
            _bossBannerText = CreateCenteredLabel("BossBannerText", _bossBanner.transform, Vector2.zero, new Vector2(800, 64), "", 26, Palette.GoldAccent);
            _bossBanner.SetActive(false);

            // EMP Button bottom right
            _empButton = CreateButton("EmpButton", transform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-115f, 115f), new Vector2(150f, 150f), Palette.HullSecondary, out _empText);
            _empText.text = "EMP\nREADY";
            _empText.fontSize = 24;
            _empButton.onClick.AddListener(() => _player?.TriggerEmpPulse());

            // HOME / HANGAR SCREEN (transparent center so 3D StarSparrow ship hovers in view!)
            _startPanel = CreatePanel("StartPanel", transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.02f, 0.03f, 0.08f, 0.22f));
            var homeHeader = CreatePanel("HomeHeader", _startPanel.transform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -200f), new Vector2(0f, 0f), new Color(0.04f, 0.06f, 0.14f, 0.82f));
            var title = CreateCenteredLabel("Title", homeHeader.transform, new Vector2(0, 22), new Vector2(880, 80), "SPACE SHOOTER 3D", 54, Palette.PlayerLaser);
            title.fontStyle = FontStyles.Bold;
            _homeCoinText = CreateCenteredLabel("HomeCoins", homeHeader.transform, new Vector2(0, -45), new Vector2(600, 48), "COIN: 0", 32, Palette.GoldAccent);
            _homeCoinText.fontStyle = FontStyles.Bold;

            // Bottom Hangar Card (Ship Tier 1..5, Stats, Perks, Play Button)
            var hangarCard = CreatePanel("HangarCard", _startPanel.transform, new Vector2(0.05f, 0f), new Vector2(0.95f, 0f), new Vector2(0f, 40f), new Vector2(0f, 680f), new Color(0.05f, 0.08f, 0.18f, 0.90f));
            _shipTitleText = CreateCenteredLabel("ShipTitle", hangarCard.transform, new Vector2(0, 245), new Vector2(880, 54), "CẤP 1 · STAR SPARROW MK-I", 34, Palette.UiText);
            _shipTitleText.fontStyle = FontStyles.Bold;
            _shipStatusBadge = CreateCenteredLabel("ShipBadge", hangarCard.transform, new Vector2(0, 195), new Vector2(860, 40), "ĐÃ MỞ KHÓA", 24, Palette.XpGem);
            _shipStatsText = CreateCenteredLabel("ShipStats", hangarCard.transform, new Vector2(0, 125), new Vector2(860, 76), "", 25, Palette.UiText);
            _shipPerkText = CreateCenteredLabel("ShipPerk", hangarCard.transform, new Vector2(0, 40), new Vector2(860, 80), "", 22, Palette.PlayerLaser);

            // Tier 1..5 buttons
            for (int i = 0; i < 5; i++)
            {
                int tierNum = i + 1;
                float x = (i - 2) * 175f;
                _tierButtons[i] = CreateButton($"TierBtn_{tierNum}", hangarCard.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(x, -65f), new Vector2(158f, 76f), Palette.HullSecondary, out TMP_Text tierLbl);
                _tierButtonImages[i] = _tierButtons[i].GetComponent<Image>();
                bool unlocked = PlayerProfile.GetTierInfo(tierNum).isUnlocked;
                tierLbl.text = unlocked ? $"LV {tierNum}" : $"LV {tierNum}\n(Khóa)";
                tierLbl.fontSize = 22;
                tierLbl.color = unlocked ? Palette.VoidBg : Palette.UiText;
                _tierButtons[i].onClick.AddListener(() => SelectPreviewTier(tierNum));
            }

            _openUpgradeBtn = CreateButton("OpenUpgradeBtn", hangarCard.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-215f, -195f), new Vector2(400, 96), Palette.GoldAccent, out TMP_Text upgLbl);
            upgLbl.text = "NÂNG CẤP VŨ KHÍ";
            upgLbl.color = Palette.VoidBg;
            upgLbl.fontSize = 28;
            upgLbl.fontStyle = FontStyles.Bold;
            _openUpgradeBtn.onClick.AddListener(OpenUpgradeScreen);

            _playButton = CreateButton("StartBtn", hangarCard.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(215f, -195f), new Vector2(400, 96), Palette.XpGem, out TMP_Text startLbl);
            startLbl.text = "BẢN ĐỒ MÀN CHƠI";
            startLbl.color = Palette.VoidBg;
            startLbl.fontSize = 28;
            startLbl.fontStyle = FontStyles.Bold;
            _playButton.onClick.AddListener(OpenCampaignScreen);

            BuildUpgradeScreen();
            BuildCampaignScreen();

            // Level Up 1-of-3 Panel (kept intact for future Roguelite re-enable)
            _levelUpPanel = CreatePanel("LevelUpPanel", transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.02f, 0.04f, 0.10f, 0.88f));
            var lvlHeader = CreateCenteredLabel("LvlHeader", _levelUpPanel.transform, new Vector2(0, 420), new Vector2(700, 90), "LEVEL UP!", 58, Palette.GoldAccent);
            lvlHeader.fontStyle = FontStyles.Bold;
            CreateCenteredLabel("LvlSub", _levelUpPanel.transform, new Vector2(0, 345), new Vector2(700, 50), "Chọn 1 nâng cấp", 28, Palette.UiText);

            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                float y = 180f - i * 195f;
                _choiceButtons[i] = CreateButton($"Choice_{i}", _levelUpPanel.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, y), new Vector2(760, 160), Palette.UiPanel, out _);
                _choiceTitles[i] = CreateCenteredLabel($"ChoiceTitle_{i}", _choiceButtons[i].transform, new Vector2(0, 32), new Vector2(700, 50), "Upgrade", 30, Palette.PlayerLaser);
                _choiceDescs[i] = CreateCenteredLabel($"ChoiceDesc_{i}", _choiceButtons[i].transform, new Vector2(0, -25), new Vector2(700, 60), "Description", 24, Palette.UiText);
                _choiceButtons[i].onClick.AddListener(() => _upgrades?.Choose(idx));
            }

            _rerollBtn = CreateButton("RerollBtn", _levelUpPanel.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -390), new Vector2(380, 80), Palette.HullSecondary, out TMP_Text rerollLbl);
            rerollLbl.text = "ĐỔI LỰA CHỌN (1 lần)";
            rerollLbl.fontSize = 24;
            _rerollBtn.onClick.AddListener(() =>
            {
                if (_rerolledThisLevel) return;
                _rerolledThisLevel = true;
                _rerollBtn.interactable = false;
                _upgrades?.RollChoices();
                RefreshChoices();
            });

            // End Panel (Victory Celebration + Coin Rewards + Return to Home)
            _endPanel = CreatePanel("EndPanel", transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.03f, 0.04f, 0.10f, 0.90f));
            _endTitle = CreateCenteredLabel("EndTitle", _endPanel.transform, new Vector2(0, 220), new Vector2(920, 110), "CHÚC MỪNG CHIẾN THẮNG!", 54, Palette.GoldAccent);
            _endTitle.fontStyle = FontStyles.Bold;
            _endScore = CreateCenteredLabel("EndScore", _endPanel.transform, new Vector2(0, 30), new Vector2(820, 240), "", 34, Palette.UiText);
            var restartBtn = CreateButton("RestartBtn", _endPanel.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -180), new Vector2(440, 96), Palette.PlayerLaser, out TMP_Text restartLbl);
            restartLbl.text = "VỀ MÀN HÌNH CHÍNH";
            restartLbl.color = Palette.VoidBg;
            restartLbl.fontSize = 30;
            restartLbl.fontStyle = FontStyles.Bold;
            restartBtn.onClick.AddListener(() => GameLoop.Instance?.RestartRun());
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

        private Button CreateButton(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size, Color bgColor, out TMP_Text label)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            go.GetComponent<Image>().color = bgColor;

            label = CreateCenteredLabel("Label", go.transform, Vector2.zero, size - new Vector2(20, 10), "", 28, Palette.UiText);
            return go.GetComponent<Button>();
        }

        private void OpenUpgradeScreen()
        {
            _startPanel.SetActive(false);
            _upgradeScreenPanel.SetActive(true);
            RefreshUpgradeScreen();
        }

        private void CloseUpgradeScreen()
        {
            _upgradeScreenPanel.SetActive(false);
            _startPanel.SetActive(true);
            if (_homeCoinText != null)
                _homeCoinText.text = $"COIN: {PlayerProfile.Coins}";
            SelectPreviewTier(1);
        }

        private void BuildUpgradeScreen()
        {
            _upgradeScreenPanel = CreatePanel("UpgradeScreenPanel", transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.03f, 0.05f, 0.12f, 0.94f));

            var header = CreatePanel("UpgradeHeader", _upgradeScreenPanel.transform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -210f), new Vector2(0f, 0f), new Color(0.06f, 0.09f, 0.20f, 0.95f));
            var backBtn = CreateButton("BackFromUpgradeBtn", header.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(120f, 0f), new Vector2(180f, 76f), Palette.HullSecondary, out TMP_Text backLbl);
            backLbl.text = "← QUAY LẠI";
            backLbl.fontSize = 24;
            backBtn.onClick.AddListener(CloseUpgradeScreen);

            var title = CreateCenteredLabel("UpgradeTitle", header.transform, new Vector2(60f, 26f), new Vector2(720, 60), "NÂNG CẤP PHI THUYỀN CẤP 1", 36, Palette.PlayerLaser);
            title.fontStyle = FontStyles.Bold;
            _upgradeCoinText = CreateCenteredLabel("UpgradeCoins", header.transform, new Vector2(60f, -34f), new Vector2(500, 48), "COIN: 0", 30, Palette.GoldAccent);
            _upgradeCoinText.fontStyle = FontStyles.Bold;

            string[] statNames = { "MÁU (HULL)", "TỐC ĐỘ BẮN (FIRE RATE)", "SÁT THƯƠNG (DAMAGE)" };
            Color[] barColors = { Palette.EnemyPrimary, Palette.PlayerLaser, Palette.GoldAccent };
            ShipStatType[] statTypes = { ShipStatType.Hull, ShipStatType.FireRate, ShipStatType.Damage };

            for (int i = 0; i < 3; i++)
            {
                float y = 240f - i * 310f;
                var card = CreatePanel($"UpgradeCard_{i}", _upgradeScreenPanel.transform, new Vector2(0.06f, 0.5f), new Vector2(0.94f, 0.5f), new Vector2(0f, y - 125f), new Vector2(0f, y + 125f), Palette.UiPanel);

                var nameLbl = CreateLabel($"StatName_{i}", card.transform, new Vector2(36, -42), new Vector2(460, 46), statNames[i], 30, Palette.UiText);
                nameLbl.fontStyle = FontStyles.Bold;

                _statLevelTexts[i] = CreateLabel($"StatLv_{i}", card.transform, new Vector2(520, -42), new Vector2(180, 46), "LV 0/5", 28, Palette.GoldAccent);
                _statValueTexts[i] = CreateLabel($"StatVal_{i}", card.transform, new Vector2(36, -104), new Vector2(580, 44), "", 26, Palette.PlayerLaser);

                _statBars[i] = CreateBar($"StatBar_{i}", card.transform, new Vector2(36, -172), new Vector2(560, 28), barColors[i]);
                _statBars[i].maxValue = PlayerProfile.MaxStatLevel;

                ShipStatType capturedStat = statTypes[i];
                _statUpgradeBtns[i] = CreateButton($"StatBuyBtn_{i}", card.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-155f, 0f), new Vector2(250f, 130f), Palette.XpGem, out _statBtnLabels[i]);
                _statBtnLabels[i].color = Palette.VoidBg;
                _statBtnLabels[i].fontSize = 24;
                _statBtnLabels[i].fontStyle = FontStyles.Bold;
                _statUpgradeBtns[i].onClick.AddListener(() =>
                {
                    if (PlayerProfile.TryUpgradeStat(capturedStat))
                    {
                        SpaceAudio.Instance?.PlayLevelUp();
                        _player?.ApplyProfileStats();
                        RefreshUpgradeScreen();
                    }
                });
            }

            _upgradeScreenPanel.SetActive(false);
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
            if (_homeCoinText != null)
                _homeCoinText.text = $"COIN: {PlayerProfile.Coins}";
        }

        private void BuildCampaignScreen()
        {
            _campaignPanel = CreatePanel("CampaignPanel", transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.02f, 0.04f, 0.11f, 0.95f));

            var header = CreatePanel("CampaignHeader", _campaignPanel.transform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -220f), new Vector2(0f, 0f), new Color(0.05f, 0.08f, 0.18f, 0.96f));
            var backBtn = CreateButton("BackFromCampaignBtn", header.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(120f, 25f), new Vector2(180f, 74f), Palette.HullSecondary, out TMP_Text backLbl);
            backLbl.text = "← QUAY LẠI";
            backLbl.fontSize = 24;
            backBtn.onClick.AddListener(CloseCampaignScreen);

            var title = CreateCenteredLabel("CampaignTitle", header.transform, new Vector2(60f, 40f), new Vector2(640, 56), "| CAMPAIGN · WORLD 1", 36, Palette.UiText);
            title.fontStyle = FontStyles.Bold;
            _campaignProgressText = CreateCenteredLabel("CampaignProg", header.transform, new Vector2(-120f, -35f), new Vector2(420, 44), "EARTH ORBIT · 0/5", 25, Palette.XpGem);
            _campaignCoinText = CreateCenteredLabel("CampaignCoins", header.transform, new Vector2(240f, -35f), new Vector2(300, 44), "COIN: 0", 26, Palette.GoldAccent);

            // Zig-zag node coordinates (bottom 1-1 -> top 1-5 Boss, matching reference screenshot)
            Vector2[] nodePos =
            {
                new Vector2(-200f, -380f), // 1-1
                new Vector2(200f, -190f),  // 1-2
                new Vector2(-200f, 0f),    // 1-3
                new Vector2(200f, 190f),   // 1-4
                new Vector2(0f, 390f)      // 1-5 Boss
            };

            // Golden path connectors between consecutive nodes
            for (int i = 0; i < nodePos.Length - 1; i++)
            {
                Vector2 a = nodePos[i];
                Vector2 b = nodePos[i + 1];
                Vector2 mid = (a + b) * 0.5f;
                Vector2 diff = b - a;
                float len = diff.magnitude;
                float angle = Mathf.Atan2(diff.y, diff.x) * Mathf.Rad2Deg;

                var line = new GameObject($"PathLine_{i + 1}", typeof(RectTransform), typeof(Image));
                line.transform.SetParent(_campaignPanel.transform, false);
                var rt = line.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = mid;
                rt.sizeDelta = new Vector2(len, 10f);
                rt.localRotation = Quaternion.Euler(0f, 0f, angle);
                line.GetComponent<Image>().color = new Color(Palette.GoldAccent.r, Palette.GoldAccent.g, Palette.GoldAccent.b, 0.65f);
            }

            // 5 Stage Nodes
            for (int i = 0; i < 5; i++)
            {
                int stageNum = i + 1;
                CampaignStageInfo st = PlayerProfile.CampaignStages[i];
                Vector2 sz = st.isBossStage ? new Vector2(360f, 128f) : new Vector2(330f, 112f);

                _stageNodeBtns[i] = CreateButton($"StageNode_{stageNum}", _campaignPanel.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), nodePos[i], sz, Palette.UiPanel, out _stageNodeLabels[i]);
                _stageNodeImgs[i] = _stageNodeBtns[i].GetComponent<Image>();
                _stageNodeLabels[i].fontSize = 22;
                _stageNodeBtns[i].onClick.AddListener(() => SelectCampaignStage(stageNum));
            }

            // Bottom detail & Launch bar
            var footer = CreatePanel("CampaignFooter", _campaignPanel.transform, new Vector2(0.05f, 0f), new Vector2(0.95f, 0f), new Vector2(0f, 36f), new Vector2(0f, 290f), new Color(0.05f, 0.08f, 0.18f, 0.94f));
            _campaignDetailText = CreateCenteredLabel("CampaignDetail", footer.transform, new Vector2(0f, 52f), new Vector2(880, 96), "", 24, Palette.UiText);
            _launchStageBtn = CreateButton("LaunchStageBtn", footer.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -62f), new Vector2(460f, 90f), Palette.XpGem, out _launchStageLbl);
            _launchStageLbl.color = Palette.VoidBg;
            _launchStageLbl.fontSize = 30;
            _launchStageLbl.fontStyle = FontStyles.Bold;
            _launchStageBtn.onClick.AddListener(() =>
            {
                PlayerProfile.SelectedStage = _selectedStage;
                GameLoop.Instance?.StartRun();
            });

            _campaignPanel.SetActive(false);
        }

        private void RefreshCampaignScreen()
        {
            if (_campaignCoinText != null)
                _campaignCoinText.text = $"COIN: {PlayerProfile.Coins}";
            if (_campaignProgressText != null)
                _campaignProgressText.text = $"EARTH ORBIT · {PlayerProfile.GetCompletedStageCount()}/5";

            for (int i = 0; i < 5; i++)
            {
                CampaignStageInfo st = PlayerProfile.CampaignStages[i];
                bool unlocked = PlayerProfile.IsStageUnlocked(st.stageIndex);
                bool completed = PlayerProfile.IsStageCompleted(st.stageIndex);
                int best = PlayerProfile.GetStageBestScore(st.stageIndex);

                string statusLine;
                if (!st.isImplemented)
                    statusLine = unlocked ? "Đang cập nhật" : "Chưa mở khóa";
                else if (completed)
                    statusLine = $"✓ Đã qua · Best: {best}";
                else
                    statusLine = "Sẵn sàng!";

                string bossTag = st.isBossStage ? " [BOSS]" : "";
                _stageNodeLabels[i].text = $"{st.code} {st.stageName}{bossTag}\n{statusLine}";
                _stageNodeLabels[i].color = (unlocked && st.isImplemented) ? Palette.UiText : new Color(0.65f, 0.70f, 0.80f, 0.9f);

                _stageNodeImgs[i].color = (unlocked && st.isImplemented)
                    ? Palette.HullSecondary
                    : (st.isBossStage ? new Color(0.22f, 0.08f, 0.18f, 0.92f) : new Color(0.10f, 0.13f, 0.22f, 0.92f));
            }

            SelectCampaignStage(PlayerProfile.SelectedStage);
        }

        private void SelectCampaignStage(int stageIndex)
        {
            _selectedStage = Mathf.Clamp(stageIndex, 1, 5);
            CampaignStageInfo st = PlayerProfile.CampaignStages[_selectedStage - 1];
            bool unlocked = PlayerProfile.IsStageUnlocked(st.stageIndex);
            bool canPlay = unlocked && st.isImplemented;

            for (int i = 0; i < 5; i++)
            {
                if (_stageNodeImgs[i] == null) continue;
                bool isSel = (i + 1) == _selectedStage;
                CampaignStageInfo nodeSt = PlayerProfile.CampaignStages[i];
                bool nodePlayable = PlayerProfile.IsStageUnlocked(nodeSt.stageIndex) && nodeSt.isImplemented;
                _stageNodeImgs[i].color = isSel
                    ? (nodePlayable ? new Color(0.14f, 0.45f, 0.62f, 1f) : new Color(0.28f, 0.22f, 0.35f, 1f))
                    : (nodePlayable ? Palette.HullSecondary : (nodeSt.isBossStage ? new Color(0.22f, 0.08f, 0.18f, 0.92f) : new Color(0.10f, 0.13f, 0.22f, 0.92f)));
            }

            if (canPlay)
            {
                _campaignDetailText.text = $"Màn {st.code}: {st.stageName}  ·  Thưởng qua màn: +{st.rewardCoins} Coin\nMục tiêu: Sinh tồn 60 giây hoặc hạ Boss";
                _launchStageLbl.text = $"XUẤT KÍCH ({st.code})";
                _launchStageBtn.interactable = true;
            }
            else if (!unlocked)
            {
                _campaignDetailText.text = $"Màn {st.code}: {st.stageName}  ·  Chưa mở khóa\nCần vượt qua màn {st.stageIndex - 1} trước (Nội dung đang cập nhật)";
                _launchStageLbl.text = "CHƯA MỞ KHÓA";
                _launchStageBtn.interactable = false;
            }
            else
            {
                _campaignDetailText.text = $"Màn {st.code}: {st.stageName}  ·  Đã mở khóa tiến độ!\nNội dung màn chơi mới đang được cập nhật";
                _launchStageLbl.text = "ĐANG CẬP NHẬT";
                _launchStageBtn.interactable = false;
            }
        }

        private void RefreshUpgradeScreen()
        {
            if (_upgradeCoinText != null)
                _upgradeCoinText.text = $"COIN: {PlayerProfile.Coins}";

            ShipStatType[] statTypes = { ShipStatType.Hull, ShipStatType.FireRate, ShipStatType.Damage };
            for (int i = 0; i < 3; i++)
            {
                ShipStatType st = statTypes[i];
                int lv = PlayerProfile.GetStatLevel(st);
                bool isMax = lv >= PlayerProfile.MaxStatLevel;
                int cost = PlayerProfile.GetNextUpgradeCost(st);
                bool canAfford = PlayerProfile.CanAffordUpgrade(st);

                _statLevelTexts[i].text = $"LV {lv}/{PlayerProfile.MaxStatLevel}";
                _statBars[i].value = lv;

                if (st == ShipStatType.Hull)
                {
                    float cur = PlayerProfile.GetEffectiveHull();
                    _statValueTexts[i].text = isMax ? $"Hiện tại: {cur:0} (TỐI ĐA)" : $"Hiện tại: {cur:0}  →  {cur + 25:0}";
                }
                else if (st == ShipStatType.FireRate)
                {
                    float cur = PlayerProfile.GetEffectiveFireRateDisplay();
                    float next = PlayerProfile.Tiers[0].fireRate * (1f + (lv + 1) * 0.10f);
                    _statValueTexts[i].text = isMax ? $"Hiện tại: {cur:0.0}/s (TỐI ĐA)" : $"Hiện tại: {cur:0.0}/s  →  {next:0.0}/s";
                }
                else
                {
                    float cur = PlayerProfile.GetEffectiveDamage();
                    _statValueTexts[i].text = isMax ? $"Hiện tại: {cur:0} (TỐI ĐA)" : $"Hiện tại: {cur:0}  →  {cur + 4:0}";
                }

                if (isMax)
                {
                    _statBtnLabels[i].text = "TỐI ĐA";
                    _statUpgradeBtns[i].interactable = false;
                }
                else
                {
                    _statBtnLabels[i].text = $"NÂNG CẤP\n{cost} COIN";
                    _statUpgradeBtns[i].interactable = canAfford;
                }
            }
        }
    }
}
