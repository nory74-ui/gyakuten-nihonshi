using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

namespace AsukaHistoryCourt
{
    /// <summary>
    /// 『逆転日本史 〜第1話：逆転の飛鳥時代〜』
    /// 添付された『逆転裁判』のタイトル画面（黒背景＋白指差しシルエット＋紫グラデ白縁ロゴ）および
    /// 法廷・探偵プレイ画面（フルスクリーン背景＋大判立ち絵＋木製手すり＋紫紺台形ネームプレート付き半透明黒メッセージ枠＋ギザギザ爆発吹き出し『異議あり！』『待った！』）を完全再現。
    /// </summary>
    public class AsukaCourtGameManager : MonoBehaviour
    {
        public enum GamePhase
        {
            Title,
            Opening,
            Investigation,
            Court,
            Ending
        }

        public enum CourtCameraAngle
        {
            WitnessStand, // 証人席（蘇我 馬子）
            DefenseBench, // 弁護席（史堂 レイ）
            CoCounsel     // 助手席（古文 ミオ）
        }

        public enum CharacterEmotion
        {
            Normal,   // 通常
            Smile,    // 笑顔・自信
            Sweat,    // 焦り・冷や汗
            Shocked,  // 驚き・ショック
            Thinking, // 考え中・考察
            Pointing, // 指差し（異議あり！）
            Damage,   // 大ショック・論破ダメージ
            Laugh     // 高笑い・嘲笑
        }

        [Header("現在のゲーム状態")]
        public GamePhase currentPhase = GamePhase.Title;

        // エピソード管理システム（第1話：飛鳥 / 第2話：奈良 / 第3話：平安 / 第4話：鎌倉）
        public const string ClearedEpisodePrefKey = "Gyakuten_ClearedEpisode";
        public const string HardModePrefKey = "Gyakuten_HardMode";
        private bool _isHardMode = false;
        private Button _titleDifficultyBtn;
        private Text _titleDifficultyBtnText;
        private Image _titleDifficultyBtnFill;
        private int _currentEpisodeNumber = 1;
        private EpisodeData _currentEpisodeData;
        private GameObject _episodeSelectModalPanel;
        private Text _endingHeaderText;
        private Text _endingSummarySheetText;
        private Button _endingNextEraBtn;
        private ScrollRect _endingSummaryScrollRect;
        private RectTransform _endingSummaryContentRect;
        private class EpisodeCardEntry
        {
            public int episodeNumber;
            public int requiredClearedEpisode;
            public GameObject cardObject;
            public RectTransform cardRect;
            public GameObject lockedMask;
            public Text statusBadge;
            public Button playBtn;
            public Button courtBtn;
        }
        private const int EpisodesPerPage = 2;
        private int _episodeSelectPage = 0;
        private readonly List<EpisodeCardEntry> _episodeCards = new List<EpisodeCardEntry>();
        private Button _epSelectPrevPageBtn;
        private Button _epSelectNextPageBtn;
        private Text _epSelectPageLabel;

        // データベース
        private List<EvidenceItem> _allEvidences;
        private HashSet<string> _collectedEvidenceIds = new HashSet<string>();
        private HashSet<string> _inspectedSpotIds = new HashSet<string>();
        private HashSet<string> _talkedTopicIds = new HashSet<string>();
        private List<LocationData> _locations;
        private List<CrossExaminationRound> _courtRounds;

        // サウンド＆フォント＆画像キャッシュ
        private RetroSoundPlayer _sound;
        private Font _jpFont;
        private Sprite _whiteSprite;
        private Dictionary<string, Sprite> _spriteCache = new Dictionary<string, Sprite>();

        // ルートUI要素
        private Canvas _mainCanvas;
        private RectTransform _shakeContainer;
        private Image _flashOverlay;
        private Button _globalMuteButton;
        private Text _globalMuteButtonText;
        private Image _globalMuteButtonFill;

        // 各パートのパネル
        private GameObject _titlePanel;
        private GameObject _openingPanel;
        private GameObject _investigationPanel;
        private GameObject _courtPanel;
        private GameObject _endingPanel;
        private GameObject _evidenceModalPanel;
        private GameObject _cutInOverlayPanel;

        // オープニング演出用UI（アニメ調：教室で居眠り➔時空の渦➔飛鳥時代へタイムスリップ）
        private Image _opBgImage;
        private Image _opIllustrationImage;
        private RectTransform _opIlluRect;
        private Image _opCharacterImage;
        private RectTransform _opCharRect;
        private RectTransform _opTopEyelidBar;
        private RectTransform _opBottomEyelidBar;
        private GameObject _opEpisodeTitleBanner;
        private Text _opEpisodeTitleText;
        private Text _opEraYearText;
        private Text _opVisualArtText;
        private Text _opSpeakerText;
        private Text _opBodyText;
        private Coroutine _opCoroutine;
        private Coroutine _opBgMotionCoroutine;
        private Coroutine _opEyelidCoroutine;
        private Coroutine _flashShakeCoroutine;
        private Coroutine _cutInCoroutine;
        private bool _opAdvanceRequested = false;
        private bool _isTypingText = false;
        private bool _skipCurrentTyping = false;
        private bool _isPlayingCutIn = false;

        // 探偵パート用UI
        private int _currentLocationIndex = 0;
        private Image _invFieldBackgroundImage;
        private Image _invStandingCharImage;
        private Text _invLocationTitleText;
        private Text _invProgressText;
        private RectTransform _invHotspotContainer;
        private GameObject _invMoveOverlayPanel;
        private GameObject _invTalkOverlayPanel;
        private Transform _invTalkListContainer;
        private Text _invSpeakerText;
        private Text _invDialogueText;
        private Button _invNextLineButton;
        private Button _invGoToCourtButton;
        private List<Button> _locationTabButtons = new List<Button>();
        private Queue<string> _invDialogueQueue = new Queue<string>();
        private Action _onInvDialogueFinished;
        private Coroutine _typingCoroutine;

        // 法廷パート用UI（参照画像1〜4 完全再現）
        private int _currentRoundIndex = 0;
        private int _currentStatementIndex = 0;
        private int _roundHintCount = 0;
        private int _playerTrustLife = 5;
        private const int MaxTrustLife = 5;
        private bool _isInCourtConversation = false;
        private bool _isShowingFinalChoice = false;
        private GameObject _courtChoicePanel;
        private Text _courtChoiceHeaderText;
        private Button[] _courtChoiceButtons = new Button[3];
        private Image[] _penaltyBarSegments = new Image[MaxTrustLife];
        private Button _topLeftPressBtn;
        private Button _topRightPresentBtn;
        private Button _topCourtRecordBtn;
        private Button _topMioHintBtn;
        private RectTransform _courtBgRect;
        private GameObject _witnessStageGroup;
        private GameObject _defenseStageGroup;
        private GameObject _counselStageGroup;
        private Image _witnessPortraitImage;
        private Image _defensePortraitImage;
        private Image _counselPortraitImage;
        private Text _witnessEffectEmojiText;
        private Text _statementIndexDotsText;
        private Image _courtSpeakerPlateImg;
        private Text _courtSpeakerText;
        private Text _courtDialogueText;
        private GameObject _courtCrossExamArrows;
        private Button _courtNextLineBtn;
        private Button _courtWholeBoxNextBtn;
        private Queue<string> _courtDialogueQueue = new Queue<string>();
        private Action _onCourtDialogueFinished;

        // 法廷記録（史料ファイル）モーダル用UI
        private bool _isSelectingEvidenceToPresent = false;
        private bool _isEvidenceGalleryMode = false;
        private string _selectedEvidenceId = "";
        private int _evidenceModalViewingEpisode = 1;
        private Button _evidenceTabEp1Btn;
        private Button _evidenceTabEp2Btn;
        private Button _evidenceTabEp3Btn;
        private Button _evidenceTabEp4Btn;
        private Transform _evidenceListContainer;
        private Text _evidenceModalHeaderText;
        private Image _evidenceDetailPreviewImage;
        private Text _evidenceDetailIconText;
        private Text _evidenceDetailTitleText;
        private Text _evidenceDetailSubText;
        private Text _evidenceDetailDescText;
        private Text _evidenceDetailExamText;
        private Button _presentEvidenceConfirmButton;

        // ギザギザ爆発吹き出しカットイン（「異議あり！」「待った！」）用UI
        private Image _cutInBurstImage;
        private RectTransform _cutInBurstRect;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoBootOnPlay()
        {
            if (FindFirstObjectByType<AsukaCourtGameManager>() == null)
            {
                GameObject sysObj = new GameObject("AsukaHistoryCourtSystem");
                sysObj.AddComponent<AsukaCourtGameManager>();
            }
        }

        public int GetMaxClearedEpisode()
        {
            return PlayerPrefs.GetInt(ClearedEpisodePrefKey, 0);
        }

        public void MarkEpisodeCleared(int epNum)
        {
            int cur = GetMaxClearedEpisode();
            if (epNum > cur)
            {
                PlayerPrefs.SetInt(ClearedEpisodePrefKey, epNum);
                PlayerPrefs.Save();
            }
        }

        public void LoadEpisode(int epNum)
        {
            _currentEpisodeNumber = epNum;
            _currentEpisodeData = HistoryDatabase.GetEpisode(epNum);
            _allEvidences = _currentEpisodeData.evidences;
            _locations = _currentEpisodeData.locations;
            _courtRounds = _currentEpisodeData.courtRounds;

            _collectedEvidenceIds.Clear();
            _inspectedSpotIds.Clear();
            _talkedTopicIds.Clear();
            _currentLocationIndex = 0;
            _currentRoundIndex = 0;
            _currentStatementIndex = 0;
            _playerTrustLife = MaxTrustLife;

            UpdateEpisodeDynamicUI();
        }

        private void UpdateEpisodeDynamicUI()
        {
            if (_locationTabButtons != null)
            {
                for (int i = 0; i < _locationTabButtons.Count; i++)
                {
                    bool hasLoc = _locations != null && i < _locations.Count;
                    _locationTabButtons[i].gameObject.SetActive(hasLoc);
                    if (hasLoc)
                    {
                        Text btnTxt = _locationTabButtons[i].GetComponentInChildren<Text>();
                        if (btnTxt != null)
                        {
                            btnTxt.text = GetLocationTabButtonLabel(i);
                        }
                    }
                }
            }

            if (_invGoToCourtButton != null)
            {
                Text courtBtnTxt = _invGoToCourtButton.GetComponentInChildren<Text>();
                if (courtBtnTxt != null)
                {
                    courtBtnTxt.text = $"⚖️ 第{_currentEpisodeNumber}話 法廷へ進む";
                }
            }
        }

        private string GetLocationTabButtonLabel(int locIndex)
        {
            if (_locations != null && locIndex >= 0 && locIndex < _locations.Count)
            {
                LocationData loc = _locations[locIndex];
                return $"{loc.title} — {loc.eraYear}";
            }
            return $"場所 {locIndex + 1}";
        }

        private void Awake()
        {
            _isHardMode = PlayerPrefs.GetInt(HardModePrefKey, 0) == 1;
            InitializeResources();
            LoadEpisode(1);
            EnsureCameraAndEventSystem();
            BuildAllGameUI();
            UpdateEpisodeDynamicUI();
            UpdateMuteButtonVisual();
            UpdateDifficultyButtonVisual();
            SwitchPhase(GamePhase.Title);
        }

        private void Update()
        {
            HandleBrowserAudioUnlock();
            HandleKeyboardShortcuts();
        }

        private void HandleBrowserAudioUnlock()
        {
            if (_sound == null) return;

            bool userInteracted = false;
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                userInteracted = true;
            }
            else if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
            {
                userInteracted = true;
            }
            else if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
            {
                userInteracted = true;
            }

            if (userInteracted)
            {
                _sound.EnsureBgmPlayingAfterUserGesture();
            }
        }

        private void HandleKeyboardShortcuts()
        {
            Keyboard kb = Keyboard.current;
            if (kb == null) return;

            // Mキー：いつでも音ON/OFF（ミュート切替）
            if (kb.mKey.wasPressedThisFrame)
            {
                OnToggleSoundMute();
                return;
            }

            // Esc / Xキー：モーダルやサブメニューを閉じる
            if (kb.escapeKey.wasPressedThisFrame || kb.xKey.wasPressedThisFrame)
            {
                if (_evidenceModalPanel != null && _evidenceModalPanel.activeSelf)
                {
                    _sound.PlayClick();
                    _evidenceModalPanel.SetActive(false);
                    return;
                }
                if (_episodeSelectModalPanel != null && _episodeSelectModalPanel.activeSelf)
                {
                    CloseEpisodeSelectModal();
                    return;
                }
                if (currentPhase == GamePhase.Investigation)
                {
                    if (_invMoveOverlayPanel != null && _invMoveOverlayPanel.activeSelf)
                    {
                        _sound.PlayClick();
                        _invMoveOverlayPanel.SetActive(false);
                        _invHotspotContainer.gameObject.SetActive(true);
                        return;
                    }
                    if (_invTalkOverlayPanel != null && _invTalkOverlayPanel.activeSelf)
                    {
                        _sound.PlayClick();
                        _invTalkOverlayPanel.SetActive(false);
                        _invHotspotContainer.gameObject.SetActive(true);
                        return;
                    }
                }
                return;
            }

            // エピソード選択モーダル表示中は左右キーでページ切替のみ受け付ける
            if (_episodeSelectModalPanel != null && _episodeSelectModalPanel.activeSelf)
            {
                if (kb.leftArrowKey.wasPressedThisFrame || kb.aKey.wasPressedThisFrame)
                {
                    ChangeEpisodeSelectPage(-1);
                }
                else if (kb.rightArrowKey.wasPressedThisFrame || kb.dKey.wasPressedThisFrame)
                {
                    ChangeEpisodeSelectPage(1);
                }
                return;
            }

            // モーダル表示中またはカットイン中は以降のショートカットを抑止
            if ((_evidenceModalPanel != null && _evidenceModalPanel.activeSelf) ||
                _isPlayingCutIn)
            {
                return;
            }

            // 最終推理3択の表示中は数字キー 1〜3 のみ受け付ける
            if (_isShowingFinalChoice)
            {
                if (kb.digit1Key.wasPressedThisFrame || kb.numpad1Key.wasPressedThisFrame) OnSelectFinalChoice(0);
                else if (kb.digit2Key.wasPressedThisFrame || kb.numpad2Key.wasPressedThisFrame) OnSelectFinalChoice(1);
                else if (kb.digit3Key.wasPressedThisFrame || kb.numpad3Key.wasPressedThisFrame) OnSelectFinalChoice(2);
                return;
            }

            // E / Tabキー：探偵・法廷パートで法廷記録を開く
            if (kb.eKey.wasPressedThisFrame || kb.tabKey.wasPressedThisFrame)
            {
                if (currentPhase == GamePhase.Investigation)
                {
                    _sound.PlayClick();
                    OpenEvidenceModal(false);
                    return;
                }
                if (currentPhase == GamePhase.Court)
                {
                    _sound.PlayClick();
                    OpenEvidenceModal(!_isInCourtConversation);
                    return;
                }
            }

            // Space / Enter / Zキー：セリフ送り・文字送りスキップ・証言送り
            if (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame || kb.zKey.wasPressedThisFrame)
            {
                switch (currentPhase)
                {
                    case GamePhase.Opening:
                        OnClickAdvanceOpening();
                        break;
                    case GamePhase.Investigation:
                        OnClickNextInvestigationDialogue();
                        break;
                    case GamePhase.Court:
                        if (_isTypingText)
                        {
                            _skipCurrentTyping = true;
                        }
                        else if (_isInCourtConversation)
                        {
                            OnClickNextCourtConversationLine();
                        }
                        else
                        {
                            ChangeStatement(1);
                        }
                        break;
                }
                return;
            }

            // 法廷尋問中の操作（左右キーで証言移動、P/Qキーで「待った！」）
            if (currentPhase == GamePhase.Court && !_isInCourtConversation)
            {
                if (kb.leftArrowKey.wasPressedThisFrame || kb.aKey.wasPressedThisFrame)
                {
                    ChangeStatement(-1);
                }
                else if (kb.rightArrowKey.wasPressedThisFrame || kb.dKey.wasPressedThisFrame)
                {
                    ChangeStatement(1);
                }
                else if (kb.pKey.wasPressedThisFrame || kb.qKey.wasPressedThisFrame)
                {
                    OnClickPressStatement();
                }
            }

            // エンディングまとめ画面のキーボードスクロール操作
            if (currentPhase == GamePhase.Ending)
            {
                if (kb.upArrowKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame)
                {
                    ScrollEndingSummary(180f);
                }
                else if (kb.downArrowKey.wasPressedThisFrame || kb.sKey.wasPressedThisFrame)
                {
                    ScrollEndingSummary(-180f);
                }
                else if (kb.pageUpKey.wasPressedThisFrame)
                {
                    ScrollEndingSummary(460f);
                }
                else if (kb.pageDownKey.wasPressedThisFrame)
                {
                    ScrollEndingSummary(-460f);
                }
            }
        }

        private void OnToggleSoundMute()
        {
            if (_sound == null) return;
            bool muted = _sound.ToggleAllMute();
            if (!muted)
            {
                _sound.PlayClick();
            }
            UpdateMuteButtonVisual();
        }

        private void UpdateMuteButtonVisual()
        {
            if (_sound == null || _globalMuteButtonText == null) return;
            bool muted = _sound.IsMuted;
            _globalMuteButtonText.text = muted ? "🔇 消音" : "🔊 音ON";
            if (_globalMuteButtonFill != null)
            {
                _globalMuteButtonFill.color = muted
                    ? new Color(0.45f, 0.16f, 0.18f, 0.94f)
                    : new Color(0.14f, 0.36f, 0.42f, 0.94f);
            }
        }

        private void OnToggleDifficultyMode()
        {
            _sound.PlayClick();
            _isHardMode = !_isHardMode;
            PlayerPrefs.SetInt(HardModePrefKey, _isHardMode ? 1 : 0);
            PlayerPrefs.Save();
            UpdateDifficultyButtonVisual();
        }

        private void UpdateDifficultyButtonVisual()
        {
            if (_titleDifficultyBtnText == null) return;
            _titleDifficultyBtnText.text = _isHardMode
                ? "🔥 本格推理モード（ミス5回でやり直し）"
                : "🔰 学習モード（ペナルティ終了なし）";
            if (_titleDifficultyBtnFill != null)
            {
                _titleDifficultyBtnFill.color = _isHardMode
                    ? new Color(0.62f, 0.14f, 0.28f, 0.95f)
                    : new Color(0.14f, 0.44f, 0.32f, 0.95f);
            }
        }

        private void InitializeResources()
        {
            _sound = gameObject.GetComponent<RetroSoundPlayer>();
            if (_sound == null)
            {
                _sound = gameObject.AddComponent<RetroSoundPlayer>();
            }
            _sound.Initialize();

            // 1. プロジェクトに同梱された日本語フォント (Assets/Resources/Fonts/JpGameFont.otf) を最優先でロード
            //    これにより WebGL（ブラウザ版）・スマホ（iOS/Android）・他のPC（Windows/Mac）でも文字化けせず確実に表示！
            _jpFont = Resources.Load<Font>("Fonts/JpGameFont");

            // 2. 万が一見つからない場合はOSフォントから動的生成
            if (_jpFont == null)
            {
                string[] jpFontCandidates = new string[]
                {
                    "Hiragino Sans",
                    "Hiragino Kaku Gothic ProN",
                    "YuGothic",
                    "Yu Gothic",
                    "Meiryo",
                    "MS Gothic",
                    "Noto Sans CJK JP",
                    "Arial Unicode MS",
                    "Arial"
                };
                _jpFont = Font.CreateDynamicFontFromOSFont(jpFontCandidates, 40);
            }

            if (_jpFont == null)
            {
                _jpFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }

            Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            tex.SetPixels(new Color[] { Color.white, Color.white, Color.white, Color.white });
            tex.Apply();
            _whiteSprite = Sprite.Create(tex, new Rect(0, 0, 2, 2), new Vector2(0.5f, 0.5f));
        }

        private Sprite LoadIllustrationSprite(string resourceName)
        {
            if (string.IsNullOrEmpty(resourceName)) return null;
            if (_spriteCache.TryGetValue(resourceName, out Sprite cached) && cached != null)
            {
                return cached;
            }

            string path = "Images/" + resourceName;
            Sprite sp = Resources.Load<Sprite>(path);
            if (sp == null)
            {
                Texture2D tex = Resources.Load<Texture2D>(path);
                if (tex != null)
                {
                    sp = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
                }
            }

            if (sp != null)
            {
                _spriteCache[resourceName] = sp;
            }
            return sp;
        }

        private Sprite LoadIllustrationSpriteWithFallback(string resourceName)
        {
            Sprite sp = LoadIllustrationSprite(resourceName);
            if (sp != null) return sp;

            string fallbackName = resourceName switch
            {
                "loc_heian_palace" => "loc_asuka_palace",
                "loc_byodoin" => "loc_horyuji",
                "loc_kamakura_shrine" => "loc_heian_palace",
                "loc_kamakura_temple" => "loc_horyuji",
                "loc_hakata_genko" => "loc_naniwa_port",
                _ => "loc_asuka_palace"
            };
            sp = LoadIllustrationSprite(fallbackName);
            if (sp == null && fallbackName != "loc_asuka_palace")
            {
                sp = LoadIllustrationSprite("loc_asuka_palace");
            }
            return sp;
        }

        private void LoadDatabase()
        {
            _allEvidences = AsukaEpisodeDatabase.GetAllEvidences();
            _locations = AsukaEpisodeDatabase.GetAllLocations();
            _courtRounds = AsukaEpisodeDatabase.GetCourtRounds();
        }

        private void EnsureCameraAndEventSystem()
        {
            if (Camera.main == null)
            {
                GameObject camObj = new GameObject("Main Camera");
                camObj.tag = "MainCamera";
                Camera cam = camObj.AddComponent<Camera>();
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = Color.black;
                cam.orthographic = true;
                camObj.AddComponent<AudioListener>();
            }

            if (FindFirstObjectByType<EventSystem>() == null)
            {
                GameObject esObj = new GameObject("EventSystem");
                esObj.AddComponent<EventSystem>();
                esObj.AddComponent<InputSystemUIInputModule>();
            }
        }

        /// <summary>
        /// 発言者名を逆転裁判のネームプレート風（『レイ』『ミオ』『馬子』など短く端的な表記）に整形
        /// </summary>
        private string FormatShortSpeakerName(string rawSpeaker)
        {
            if (string.IsNullOrEmpty(rawSpeaker)) return "";
            if (rawSpeaker.Contains("史堂") || rawSpeaker == "レイ") return "レイ";
            if (rawSpeaker.Contains("古文") || rawSpeaker == "ミオ") return "ミオ";
            if (rawSpeaker.Contains("馬子")) return "馬子";
            if (rawSpeaker.Contains("妹子")) return "小野妹子";
            if (rawSpeaker.Contains("中大兄")) return "中大兄皇子";
            if (rawSpeaker.Contains("道長")) return "道長";
            if (rawSpeaker.Contains("頼通")) return "頼通";
            if (rawSpeaker.Contains("紫式部")) return "紫式部";
            if (rawSpeaker.Contains("清少納言")) return "清少納言";
            if (rawSpeaker.Contains("晴明")) return "安倍晴明";
            if (rawSpeaker.Contains("道真")) return "道真";
            if (rawSpeaker.Contains("武士")) return "武士";
            if (rawSpeaker.Contains("将門")) return "平将門";
            if (rawSpeaker.Contains("純友")) return "藤原純友";
            if (rawSpeaker.Contains("頼朝")) return "頼朝";
            if (rawSpeaker.Contains("義経")) return "源義経";
            if (rawSpeaker.Contains("政子")) return "北条政子";
            if (rawSpeaker.Contains("後鳥羽")) return "後鳥羽上皇";
            if (rawSpeaker.Contains("運慶")) return "運慶";
            if (rawSpeaker.Contains("親鸞")) return "親鸞";
            if (rawSpeaker.Contains("日蓮")) return "日蓮";
            if (rawSpeaker.Contains("時宗")) return "北条時宗";
            if (rawSpeaker.Contains("白河") || rawSpeaker.Contains("上皇")) return "白河上皇";
            if (rawSpeaker.Contains("桓武")) return "桓武天皇";
            if (rawSpeaker.Contains("田村麻呂")) return "田村麻呂";
            if (rawSpeaker.Contains("仲麻呂")) return "仲麻呂";
            if (rawSpeaker.Contains("藤原")) return (_currentEpisodeNumber == 3) ? "道長" : "仲麻呂";
            if (rawSpeaker.Contains("行基")) return "行基";
            if (rawSpeaker.Contains("鑑真")) return "鑑真";
            if (rawSpeaker.Contains("農民")) return "農民";
            if (rawSpeaker.Contains("裁判長")) return "裁判長";
            return rawSpeaker;
        }

        // =====================================================================
        // 全パートのUI自動構築
        // =====================================================================
        private void BuildAllGameUI()
        {
            Transform oldCanvas = transform.Find("GameCanvas");
            if (oldCanvas != null)
            {
                Destroy(oldCanvas.gameObject);
            }

            GameObject canvasObj = new GameObject("GameCanvas");
            canvasObj.transform.SetParent(transform, false);
            _mainCanvas = canvasObj.AddComponent<Canvas>();
            _mainCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _mainCanvas.sortingOrder = 10;

            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            canvasObj.AddComponent<GraphicRaycaster>();

            _shakeContainer = CreatePanel(canvasObj.transform, "ShakeContainer", new Color(0, 0, 0, 0));
            SetStretch(_shakeContainer);

            _titlePanel = BuildTitlePanel(_shakeContainer);
            _openingPanel = BuildOpeningPanel(_shakeContainer);
            _investigationPanel = BuildInvestigationPanel(_shakeContainer);
            _courtPanel = BuildCourtPanel(_shakeContainer);
            _endingPanel = BuildEndingPanel(_shakeContainer);
            _evidenceModalPanel = BuildEvidenceModalPanel(_shakeContainer);
            _cutInOverlayPanel = BuildCutInOverlay(_shakeContainer);
            _episodeSelectModalPanel = BuildEpisodeSelectModalPanel(_shakeContainer);

            // 全画面共通・右上常設のサウンドON/OFF（ミュート）ボタン（Mキーでも切替可能）
            _globalMuteButton = CreateAceCornerButton(
                canvasObj.transform,
                "GlobalMuteBtn",
                "🔊 音ON",
                new Color(0.14f, 0.36f, 0.42f, 0.94f),
                Vector2.zero,
                Vector2.zero,
                22
            );
            SetAnchor(_globalMuteButton.GetComponent<RectTransform>(), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-68f, -38f), new Vector2(118f, 54f));
            _globalMuteButtonText = _globalMuteButton.GetComponentInChildren<Text>();
            if (_globalMuteButtonText != null)
            {
                _globalMuteButtonText.resizeTextMinSize = 15;
                _globalMuteButtonText.resizeTextMaxSize = 22;
            }
            _globalMuteButtonFill = _globalMuteButton.transform.Find("InnerFill")?.GetComponent<Image>();
            _globalMuteButton.onClick.AddListener(OnToggleSoundMute);

            RectTransform flashRect = CreatePanel(canvasObj.transform, "FlashOverlay", new Color(1f, 1f, 1f, 0f));
            SetStretch(flashRect);
            _flashOverlay = flashRect.GetComponent<Image>();
            _flashOverlay.raycastTarget = false;
        }

        // =====================================================================
        // ① タイトル画面の構築（古代宮殿＋主役両脇配置＋豪華ゴールドロゴ＆アクリルUI）
        // =====================================================================
        private GameObject BuildTitlePanel(Transform parent)
        {
            RectTransform panel = CreatePanel(parent, "TitlePanel", Color.black);
            SetStretch(panel);

            // 1. フルスクリーン美麗宮殿背景（飛鳥宮の荘厳な情景）
            RectTransform bgRt = CreatePanel(panel, "TitleBg", Color.white);
            SetStretch(bgRt);
            Image bgImg = bgRt.GetComponent<Image>();
            bgImg.raycastTarget = false;
            Sprite bgSp = LoadIllustrationSprite("loc_asuka_palace");
            if (bgSp != null)
            {
                bgImg.sprite = bgSp;
            }

            // 2. シネマティック・ダークグラデーションオーバーレイ（奥行きと視認性の向上）
            RectTransform overlayRt = CreatePanel(panel, "TitleDarkOverlay", new Color(0.03f, 0.06f, 0.14f, 0.48f));
            SetStretch(overlayRt);
            overlayRt.GetComponent<Image>().raycastTarget = false;

            // 3. 左手前：主人公「史堂 レイ」（自信に満ちた笑顔の立ち絵）
            RectTransform reiRt = CreatePanel(panel, "TitleCharRei", Color.white);
            reiRt.pivot = new Vector2(0.5f, 0f);
            SetAnchor(reiRt, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(250f, -30f), new Vector2(580f, 850f));
            Image reiImg = reiRt.GetComponent<Image>();
            reiImg.preserveAspect = true;
            reiImg.raycastTarget = false;
            Sprite reiSp = LoadIllustrationSprite("char_rei_smile");
            if (reiSp != null)
            {
                reiImg.sprite = reiSp;
            }

            // 4. 右手前：パートナー「古文 ミオ」（明るい笑顔の立ち絵）
            RectTransform mioRt = CreatePanel(panel, "TitleCharMio", Color.white);
            mioRt.pivot = new Vector2(0.5f, 0f);
            SetAnchor(mioRt, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-250f, -30f), new Vector2(580f, 850f));
            Image mioImg = mioRt.GetComponent<Image>();
            mioImg.preserveAspect = true;
            mioImg.raycastTarget = false;
            Sprite mioSp = LoadIllustrationSprite("char_mio_smile");
            if (mioSp != null)
            {
                mioImg.sprite = mioSp;
            }

            // 5. 中央上部：『逆転日本史』ゴールド3Dロゴ
            RectTransform logoRt = CreatePanel(panel, "TitleLogo", Color.white);
            SetAnchor(logoRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 185f), new Vector2(1080f, 480f));
            Image logoImg = logoRt.GetComponent<Image>();
            logoImg.preserveAspect = true;
            logoImg.raycastTarget = false;
            Sprite logoSp = LoadIllustrationSprite("title_logo_gyakuten");
            if (logoSp != null)
            {
                logoImg.sprite = logoSp;
            }

            // 6. 中央：サブタイトル帯（歴史学習×本格逆転法廷）
            RectTransform subBanner = CreateAceDialogueStyleBox(panel, "TitleSubBanner", new Color(0.08f, 0.06f, 0.22f, 0.94f));
            SetAnchor(subBanner, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -16f), new Vector2(1100f, 58f));
            Text subText = CreateText(
                subBanner,
                "TitleSubText",
                "⚖️ 古代・中世の法廷で、歴史の真実を暴け！ 〜飛鳥・奈良・平安・鎌倉編〜 ⚖️",
                28,
                FontStyle.Bold,
                new Color(1f, 0.90f, 0.42f),
                TextAnchor.MiddleCenter
            );
            SetPadding(subText.rectTransform, 14f, 14f, 4f, 4f);
            subText.horizontalOverflow = HorizontalWrapMode.Wrap;
            subText.verticalOverflow = VerticalWrapMode.Truncate;
            subText.lineSpacing = 1.0f;
            subText.resizeTextForBestFit = true;
            subText.resizeTextMinSize = 18;
            subText.resizeTextMaxSize = 28;

            Outline subOutline = subText.gameObject.AddComponent<Outline>();
            subOutline.effectColor = new Color(0f, 0f, 0.1f, 0.95f);
            subOutline.effectDistance = new Vector2(2f, -2f);

            // 7. メインボタン1：『① 第1話から はじめる』（飛鳥時代編）
            Button startBtn = CreateAceCornerButton(
                panel,
                "StartBtn_Hajimekara",
                "▶ ① 第1話から はじめる",
                new Color(0.85f, 0.28f, 0.12f, 0.96f),
                new Vector2(0f, -100f),
                new Vector2(500f, 76f),
                33
            );
            startBtn.onClick.AddListener(() =>
            {
                _sound.PlayClick();
                StartNewGameEpisode(1);
            });

            // 8. メインボタン2：『エピソード選択（時代の復習）』
            Button epSelectBtn = CreateAceCornerButton(
                panel,
                "EpisodeSelectBtn",
                "📖 エピソード選択（第1〜4話）",
                new Color(0.12f, 0.48f, 0.38f, 0.96f),
                new Vector2(0f, -190f),
                new Vector2(500f, 74f),
                31
            );
            epSelectBtn.onClick.AddListener(() =>
            {
                _sound.PlayClick();
                OpenEpisodeSelectModal();
            });

            // 9. サブボタン1：『法廷パートから』（直接尋問対決へ直行）
            Button courtDirectBtn = CreateAceCornerButton(
                panel,
                "CourtDirectBtn",
                "⚖️ 法廷へ直行",
                new Color(0.20f, 0.28f, 0.58f, 0.96f),
                new Vector2(-130f, -275f),
                new Vector2(230f, 62f),
                26
            );
            courtDirectBtn.onClick.AddListener(() =>
            {
                _sound.PlayClick();
                StartCourtDirectly();
            });

            // 10. サブボタン2：『法廷記録』（史料図鑑）
            Button recordDirectBtn = CreateAceCornerButton(
                panel,
                "RecordDirectBtn",
                "📁 法廷記録",
                new Color(0.48f, 0.32f, 0.10f, 0.96f),
                new Vector2(130f, -275f),
                new Vector2(230f, 62f),
                26
            );
            recordDirectBtn.onClick.AddListener(() =>
            {
                _sound.PlayClick();
                OpenEvidenceModal(false, isGalleryMode: true);
            });

            // 10.5 左上：難易度モード切替ボタン（🔰 学習モード ⇄ 🔥 本格推理モード）
            _titleDifficultyBtn = CreateAceCornerButton(
                panel,
                "DifficultyModeBtn",
                "🔰 学習モード（ペナルティ終了なし）",
                new Color(0.14f, 0.44f, 0.32f, 0.95f),
                Vector2.zero,
                Vector2.zero,
                22
            );
            SetAnchor(_titleDifficultyBtn.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(225f, -38f), new Vector2(420f, 54f));
            _titleDifficultyBtnText = _titleDifficultyBtn.GetComponentInChildren<Text>();
            if (_titleDifficultyBtnText != null)
            {
                _titleDifficultyBtnText.resizeTextMinSize = 17;
                _titleDifficultyBtnText.resizeTextMaxSize = 22;
            }
            _titleDifficultyBtnFill = _titleDifficultyBtn.transform.Find("InnerFill")?.GetComponent<Image>();
            _titleDifficultyBtn.onClick.AddListener(OnToggleDifficultyMode);

            // 11. 最下部コピーライト表記
            Text copyText = CreateText(
                panel,
                "CopyrightText",
                "© GYAKUTEN NIHONSHI PROJECT 2026 ALL RIGHTS RESERVED.",
                26,
                FontStyle.Bold,
                new Color(0.88f, 0.92f, 1f, 0.85f),
                TextAnchor.MiddleCenter
            );
            SetAnchor(copyText.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 32f), new Vector2(1600f, 40f));

            return panel.gameObject;
        }

        private Button CreateSpriteOrTextButton(Transform parent, string name, string spriteName, string fallbackText, Vector2 pos, Vector2 size, int fontSize)
        {
            RectTransform rt = CreatePanel(parent, name, Color.white);
            SetAnchor(rt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), pos, size);
            Image img = rt.GetComponent<Image>();
            Sprite sp = LoadIllustrationSprite(spriteName);
            if (sp != null)
            {
                img.sprite = sp;
                img.preserveAspect = true;
            }
            else
            {
                img.color = new Color(0, 0, 0, 0);
                Text txt = CreateText(rt, "Label", fallbackText, fontSize, FontStyle.Bold, new Color(0.32f, 0.24f, 0.72f), TextAnchor.MiddleCenter);
                Outline o = txt.gameObject.AddComponent<Outline>();
                o.effectColor = Color.white;
                o.effectDistance = new Vector2(3f, -3f);
            }

            Button btn = rt.gameObject.AddComponent<Button>();
            ColorBlock cb = btn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(1f, 0.96f, 0.65f, 1f);
            cb.pressedColor = new Color(0.75f, 0.75f, 0.75f, 1f);
            btn.colors = cb;
            return btn;
        }

        // =====================================================================
        // ② アニメ調オープニング演出パネル
        //    （現代の教室で居眠り ➔ まぶたが閉じる ➔ 時空の渦 ➔ 目覚めると飛鳥時代！）
        // =====================================================================
        private GameObject BuildOpeningPanel(Transform parent)
        {
            RectTransform panel = CreatePanel(parent, "OpeningPanel", Color.black);
            SetStretch(panel);
            _opBgImage = panel.GetComponent<Image>();

            // フルスクリーン背景イラスト（アニメカメラワーク用に少し大きめに配置）
            RectTransform illuRect = CreatePanel(panel, "OpIllustration", Color.white);
            SetAnchor(illuRect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(2060f, 1160f));
            _opIlluRect = illuRect;
            _opIllustrationImage = illuRect.GetComponent<Image>();

            // 大判キャラクター立ち絵
            RectTransform charRect = CreatePanel(panel, "OpCharSprite", Color.white);
            SetAnchor(charRect, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 460f), new Vector2(820f, 860f));
            _opCharRect = charRect;
            _opCharacterImage = charRect.GetComponent<Image>();
            _opCharacterImage.preserveAspect = true;
            _opCharacterImage.raycastTarget = false;

            // アニメの「まぶた開閉（居眠り〜目覚め）」＆シネマスコープ演出用の黒バー（上下）
            RectTransform topBar = CreatePanel(panel, "OpTopEyelidBar", Color.black);
            SetAnchor(topBar, new Vector2(0f, 1f), new Vector2(1f, 1f), Vector2.zero, new Vector2(0f, 0f));
            topBar.pivot = new Vector2(0.5f, 1f);
            topBar.GetComponent<Image>().raycastTarget = false;
            _opTopEyelidBar = topBar;

            RectTransform bottomBar = CreatePanel(panel, "OpBottomEyelidBar", Color.black);
            SetAnchor(bottomBar, new Vector2(0f, 0f), new Vector2(1f, 0f), Vector2.zero, new Vector2(0f, 0f));
            bottomBar.pivot = new Vector2(0.5f, 0f);
            bottomBar.GetComponent<Image>().raycastTarget = false;
            _opBottomEyelidBar = bottomBar;

            // 左上：アニメ場面・時代テロップボックス
            RectTransform eraBox = CreateAceDialogueStyleBox(panel, "OpEraBox", new Color(0.03f, 0.05f, 0.12f, 0.88f));
            SetAnchor(eraBox, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(610f, -72f), new Vector2(1140f, 120f));
            _opEraYearText = CreateText(eraBox, "OpEraYearText", "", 30, FontStyle.Bold, new Color(0.35f, 1f, 0.50f), TextAnchor.MiddleLeft);
            SetPadding(_opEraYearText.rectTransform, 24f, 24f, 8f, 60f);
            _opEraYearText.lineSpacing = 1.0f;
            _opEraYearText.resizeTextForBestFit = true;
            _opEraYearText.resizeTextMinSize = 18;
            _opEraYearText.resizeTextMaxSize = 30;
            _opVisualArtText = CreateText(eraBox, "OpVisualArtText", "", 25, FontStyle.Bold, new Color(1f, 0.94f, 0.72f), TextAnchor.MiddleLeft);
            SetPadding(_opVisualArtText.rectTransform, 24f, 24f, 62f, 8f);
            _opVisualArtText.lineSpacing = 1.0f;
            _opVisualArtText.resizeTextForBestFit = true;
            _opVisualArtText.resizeTextMinSize = 16;
            _opVisualArtText.resizeTextMaxSize = 25;

            // 下部：アニメ第1話・第2話サブタイトル・アイキャッチバナー（レイの顔に被らないようメッセージウィンドウ直上に配置）
            RectTransform epBanner = CreateAceDialogueStyleBox(panel, "OpEpisodeTitleBanner", new Color(0.06f, 0.05f, 0.20f, 0.96f));
            SetAnchor(epBanner, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 355f), new Vector2(1660f, 104f));
            _opEpisodeTitleText = CreateText(epBanner, "OpEpisodeTitleText", "🎬 第1話：逆転の飛鳥時代 〜聖徳太子から大化の改新へ〜", 38, FontStyle.Bold, new Color(1f, 0.92f, 0.38f), TextAnchor.MiddleCenter);
            SetPadding(_opEpisodeTitleText.rectTransform, 20f, 20f, 10f, 10f);
            _opEpisodeTitleText.horizontalOverflow = HorizontalWrapMode.Wrap;
            _opEpisodeTitleText.verticalOverflow = VerticalWrapMode.Truncate;
            _opEpisodeTitleText.resizeTextForBestFit = true;
            _opEpisodeTitleText.resizeTextMinSize = 24;
            _opEpisodeTitleText.resizeTextMaxSize = 38;

            Outline epOutline = _opEpisodeTitleText.gameObject.AddComponent<Outline>();
            epOutline.effectColor = new Color(0f, 0f, 0.1f, 0.95f);
            epOutline.effectDistance = new Vector2(2f, -2f);

            _opEpisodeTitleBanner = epBanner.gameObject;
            _opEpisodeTitleBanner.SetActive(false);

            // 右上スキップボタン（ミュートボタンと重ならないよう左へ整列）
            Button skipBtn = CreateAceCornerButton(panel, "SkipOpBtn", "SKIP ▶▶", new Color(0.16f, 0.18f, 0.34f, 0.94f), Vector2.zero, Vector2.zero, 28);
            SetAnchor(skipBtn.GetComponent<RectTransform>(), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-255f, -50f), new Vector2(210f, 62f));
            skipBtn.onClick.AddListener(() =>
            {
                _sound.PlayClick();
                FinishOpeningAndStartInvestigation();
            });

            // 逆転裁判メッセージウィンドウ（クリックまたは『▶』ボタンでも読み進め可能）
            BuildAceDialogueWindow(panel, "OpDialogueBox", out _, out _opSpeakerText, out _opBodyText, out Button opNextBtn, out Button opWholeBoxBtn);
            opNextBtn.onClick.AddListener(OnClickAdvanceOpening);
            opWholeBoxBtn.onClick.AddListener(OnClickAdvanceOpening);

            return panel.gameObject;
        }

        private void OnClickAdvanceOpening()
        {
            if (_isTypingText)
            {
                _skipCurrentTyping = true;
            }
            else
            {
                _sound.PlayClick();
                _opAdvanceRequested = true;
            }
        }

        // =====================================================================
        // ③ 探偵パート（フルスクリーン背景＋古文ミオ立ち絵＋逆転裁判メッセージ枠＋4コマンド）
        // =====================================================================
        private GameObject BuildInvestigationPanel(Transform parent)
        {
            RectTransform panel = CreatePanel(parent, "InvestigationPanel", Color.black);
            SetStretch(panel);

            // フルスクリーン背景イラスト
            RectTransform bgImgRect = CreatePanel(panel, "LocationIllustration", Color.white);
            SetStretch(bgImgRect);
            _invFieldBackgroundImage = bgImgRect.GetComponent<Image>();

            // 右側に助手・古文ミオ（または史堂レイ）の大判立ち絵
            RectTransform standingCharRect = CreatePanel(panel, "InvStandingChar", Color.white);
            SetAnchor(standingCharRect, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-310f, 440f), new Vector2(640f, 760f));
            _invStandingCharImage = standingCharRect.GetComponent<Image>();
            _invStandingCharImage.preserveAspect = true;
            _invStandingCharImage.raycastTarget = false;
            Sprite mioSp = LoadIllustrationSprite("char_mio_normal");
            if (mioSp != null) _invStandingCharImage.sprite = mioSp;

            // ホットスポット配置コンテナ
            _invHotspotContainer = CreatePanel(panel, "HotspotContainer", new Color(0, 0, 0, 0));
            SetStretch(_invHotspotContainer);

            // 左上：現在地プレート＆入手史料数
            RectTransform locPlate = CreateAceDialogueStyleBox(panel, "InvLocationPlate", new Color(0.05f, 0.06f, 0.14f, 0.90f));
            SetAnchor(locPlate, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(400f, -50f), new Vector2(760f, 74f));
            _invLocationTitleText = CreateText(locPlate, "InvLocTitle", "① 飛鳥の朝廷（604年頃）", 28, FontStyle.Bold, new Color(0.40f, 1f, 0.55f), TextAnchor.MiddleLeft);
            SetPadding(_invLocationTitleText.rectTransform, 20f, 185f, 6f, 6f);
            _invLocationTitleText.lineSpacing = 1.0f;
            _invLocationTitleText.resizeTextForBestFit = true;
            _invLocationTitleText.resizeTextMinSize = 18;
            _invLocationTitleText.resizeTextMaxSize = 28;
            _invProgressText = CreateText(locPlate, "InvProgress", "史料 0/7", 28, FontStyle.Bold, new Color(1f, 0.92f, 0.45f), TextAnchor.MiddleRight);
            SetPadding(_invProgressText.rectTransform, 575f, 20f, 6f, 6f);
            _invProgressText.lineSpacing = 1.0f;
            _invProgressText.resizeTextForBestFit = true;
            _invProgressText.resizeTextMinSize = 18;
            _invProgressText.resizeTextMaxSize = 28;

            // 右上：『法廷パートへ進む』＆『法廷記録』アイコンボタン（ミュートボタンの左に整列）
            _invGoToCourtButton = CreateAceCornerButton(panel, "GoToCourtBtn", "⚖️ 法廷へ進む", new Color(0.75f, 0.12f, 0.15f, 0.95f), Vector2.zero, Vector2.zero, 28);
            SetAnchor(_invGoToCourtButton.GetComponent<RectTransform>(), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-495f, -50f), new Vector2(320f, 66f));
            _invGoToCourtButton.onClick.AddListener(() =>
            {
                _sound.PlayClick();
                UnlockAllEvidences();
                StartCourtMode();
            });

            Button topRecordBtn = CreateAceCornerButton(panel, "InvRecordBtn", "📁 法廷記録", new Color(0.32f, 0.24f, 0.12f, 0.95f), Vector2.zero, Vector2.zero, 28);
            SetAnchor(topRecordBtn.GetComponent<RectTransform>(), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-230f, -50f), new Vector2(185f, 66f));
            topRecordBtn.onClick.AddListener(() =>
            {
                _sound.PlayClick();
                OpenEvidenceModal(false);
            });

            // 『移動する』サブメニューオーバーレイ
            RectTransform moveOverlay = CreateAceDialogueStyleBox(panel, "MoveOverlayPanel", new Color(0.04f, 0.06f, 0.14f, 0.96f));
            SetAnchor(moveOverlay, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-140f, 130f), new Vector2(980f, 430f));
            _invMoveOverlayPanel = moveOverlay.gameObject;

            Text moveHeader = CreateText(moveOverlay, "MoveHeader", "【 移動する場所を選択 】", 32, FontStyle.Bold, new Color(1f, 0.92f, 0.45f), TextAnchor.UpperCenter);
            moveHeader.rectTransform.anchoredPosition = new Vector2(0f, -16f);
            moveHeader.resizeTextForBestFit = true;
            moveHeader.resizeTextMinSize = 22;
            moveHeader.resizeTextMaxSize = 32;

            _locationTabButtons.Clear();
            for (int i = 0; i < 4; i++)
            {
                int idx = i;
                string label = GetLocationTabButtonLabel(i);
                Button locBtn = CreateAceCornerButton(moveOverlay, "MoveLoc_" + i, label, new Color(0.18f, 0.24f, 0.46f, 0.96f), Vector2.zero, Vector2.zero, 26);
                Text btnText = locBtn.GetComponentInChildren<Text>();
                if (btnText != null)
                {
                    btnText.resizeTextMinSize = 15;
                    btnText.resizeTextMaxSize = 26;
                }
                float yOffset = 98f - (i * 78f);
                SetAnchor(locBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, yOffset), new Vector2(880f, 66f));
                locBtn.onClick.AddListener(() =>
                {
                    _sound.PlayClick();
                    _invMoveOverlayPanel.SetActive(false);
                    SelectInvestigationLocation(idx);
                });
                _locationTabButtons.Add(locBtn);
            }
            _invMoveOverlayPanel.SetActive(false);

            // 『話す』サブメニューオーバーレイ
            RectTransform talkOverlay = CreateAceDialogueStyleBox(panel, "TalkOverlayPanel", new Color(0.04f, 0.08f, 0.14f, 0.96f));
            SetAnchor(talkOverlay, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-140f, 130f), new Vector2(980f, 370f));
            _invTalkOverlayPanel = talkOverlay.gameObject;

            Text talkHeader = CreateText(talkOverlay, "TalkHeader", "【 話す 】", 32, FontStyle.Bold, new Color(0.45f, 1f, 0.75f), TextAnchor.UpperCenter);
            talkHeader.rectTransform.anchoredPosition = new Vector2(0f, -16f);
            talkHeader.resizeTextForBestFit = true;
            talkHeader.resizeTextMinSize = 22;
            talkHeader.resizeTextMaxSize = 32;

            RectTransform talkList = CreatePanel(talkOverlay, "TalkListContainer", new Color(0, 0, 0, 0));
            SetStretch(talkList);
            _invTalkListContainer = talkList;
            _invTalkOverlayPanel.SetActive(false);

            // 逆転裁判 探偵パート4コマンドバー（メッセージウィンドウのすぐ上・見やすい30px文字）
            RectTransform cmdBar = CreatePanel(panel, "InvCommandStrip", new Color(0, 0, 0, 0));
            SetAnchor(cmdBar, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(140f, 332f), new Vector2(1220f, 60f));

            string[] cmdLabels = { "調べる", "移動する", "話す", "つきつける" };
            Action[] cmdActions =
            {
                () =>
                {
                    _sound.PlayClick();
                    _invMoveOverlayPanel.SetActive(false);
                    _invTalkOverlayPanel.SetActive(false);
                    _invHotspotContainer.gameObject.SetActive(true);
                    StartInvestigationDialogue("ミオ", new string[] { "ミオ：「画面内の『🔍 調べる』カードをタップすると、その人物や史料を調査できるよ！」" }, null);
                },
                () =>
                {
                    _sound.PlayClick();
                    _invTalkOverlayPanel.SetActive(false);
                    bool showMove = !_invMoveOverlayPanel.activeSelf;
                    _invMoveOverlayPanel.SetActive(showMove);
                    _invHotspotContainer.gameObject.SetActive(!showMove);
                },
                () =>
                {
                    _sound.PlayClick();
                    _invMoveOverlayPanel.SetActive(false);
                    ToggleTalkMenuOverlay();
                },
                () =>
                {
                    _sound.PlayClick();
                    OpenEvidenceModal(false);
                }
            };

            for (int i = 0; i < 4; i++)
            {
                int idx = i;
                Button cBtn = CreateAceCornerButton(cmdBar, "InvCmd_" + i, cmdLabels[i], new Color(0.16f, 0.20f, 0.38f, 0.95f), Vector2.zero, Vector2.zero, 30);
                float xPos = -435f + (i * 290f);
                SetAnchor(cBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(xPos, 0f), new Vector2(270f, 56f));
                cBtn.onClick.AddListener(() => cmdActions[idx]());
            }

            // 逆転裁判メッセージウィンドウ（参照画像1 & 3 完全再現）
            BuildAceDialogueWindow(panel, "InvDialogueBox", out _, out _invSpeakerText, out _invDialogueText, out _invNextLineButton, out Button invWholeBoxBtn);
            _invNextLineButton.onClick.AddListener(OnClickNextInvestigationDialogue);
            invWholeBoxBtn.onClick.AddListener(OnClickNextInvestigationDialogue);

            return panel.gameObject;
        }

        // =====================================================================
        // ④ 法廷パート（参照画像1〜4 の『逆転裁判』プレイ画面を完全再現！）
        // =====================================================================
        private GameObject BuildCourtPanel(Transform parent)
        {
            RectTransform panel = CreatePanel(parent, "CourtPanel", Color.black);
            SetStretch(panel);

            // 1. フルスクリーン法廷背景（カメラアングル切替時に左右へパン）
            RectTransform bgRect = CreatePanel(panel, "CourtBgPanning", Color.white);
            SetAnchor(bgRect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(2240f, 1120f));
            _courtBgRect = bgRect;
            Sprite courtBgSp = LoadIllustrationSprite("bg_courtroom");
            if (courtBgSp != null)
            {
                bgRect.GetComponent<Image>().sprite = courtBgSp;
            }

            // --- カメラ①：証人席（正面・蘇我 馬子） ---
            RectTransform witnessGroup = CreatePanel(panel, "WitnessStageGroup", new Color(0, 0, 0, 0));
            SetStretch(witnessGroup);
            _witnessStageGroup = witnessGroup.gameObject;

            RectTransform witnessCharRt = CreatePanel(witnessGroup, "WitnessCharSprite", Color.white);
            SetAnchor(witnessCharRt, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 480f), new Vector2(780f, 860f));
            _witnessPortraitImage = witnessCharRt.GetComponent<Image>();
            _witnessPortraitImage.preserveAspect = true;
            _witnessPortraitImage.raycastTarget = false;
            Sprite umakoSp = LoadIllustrationSprite("char_umako_normal");
            if (umakoSp != null) _witnessPortraitImage.sprite = umakoSp;

            _witnessEffectEmojiText = CreateText(witnessGroup, "WitnessEffectEmoji", "", 84, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            SetAnchor(_witnessEffectEmojiText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(260f, 220f), new Vector2(220f, 140f));

            // --- カメラ②：弁護席（参照画像1 & 2 & 4 完全再現：左側に史堂レイが大きく立ち、右へ指を突き出す構図！） ---
            RectTransform defenseGroup = CreatePanel(panel, "DefenseStageGroup", new Color(0, 0, 0, 0));
            SetStretch(defenseGroup);
            _defenseStageGroup = defenseGroup.gameObject;

            RectTransform defenseCharRt = CreatePanel(defenseGroup, "DefenseCharSprite", Color.white);
            SetAnchor(defenseCharRt, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-80f, 520f), new Vector2(1060f, 880f));
            _defensePortraitImage = defenseCharRt.GetComponent<Image>();
            _defensePortraitImage.preserveAspect = true;
            _defensePortraitImage.raycastTarget = false;
            Sprite reiSp = LoadIllustrationSprite("char_rei_normal");
            if (reiSp != null) _defensePortraitImage.sprite = reiSp;

            // --- カメラ③：助手席（古文 ミオ） ---
            RectTransform counselGroup = CreatePanel(panel, "CounselStageGroup", new Color(0, 0, 0, 0));
            SetStretch(counselGroup);
            _counselStageGroup = counselGroup.gameObject;

            RectTransform counselCharRt = CreatePanel(counselGroup, "CounselCharSprite", Color.white);
            SetAnchor(counselCharRt, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 495f), new Vector2(780f, 840f));
            _counselPortraitImage = counselCharRt.GetComponent<Image>();
            _counselPortraitImage.preserveAspect = true;
            _counselPortraitImage.raycastTarget = false;
            Sprite mioSp = LoadIllustrationSprite("char_mio_normal");
            if (mioSp != null) _counselPortraitImage.sprite = mioSp;

            // -----------------------------------------------------------------
            // 2. 逆転裁判の法廷木製手すり・机（参照画像2・3・4の下部木製バー完全再現）
            // -----------------------------------------------------------------
            RectTransform woodRail = CreatePanel(panel, "CourtWoodenRailing", new Color(0.46f, 0.24f, 0.08f, 1f));
            SetAnchor(woodRail, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 280f), new Vector2(0f, 74f));
            RectTransform woodHighlight = CreatePanel(woodRail, "WoodTopHighlight", new Color(0.68f, 0.38f, 0.14f, 1f));
            SetAnchor(woodHighlight, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -6f), new Vector2(0f, 12f));
            RectTransform woodShadow = CreatePanel(woodRail, "WoodBottomShadow", new Color(0.22f, 0.10f, 0.03f, 1f));
            SetAnchor(woodShadow, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 10f), new Vector2(0f, 20f));

            // -----------------------------------------------------------------
            // 3. 上部左右コーナーUI（大きく見やすい文字サイズに改善）
            // -----------------------------------------------------------------
            _topLeftPressBtn = CreateAceCornerButton(panel, "TopLeftPressBtn", "待った! (ゆさぶる)", new Color(0.14f, 0.44f, 0.28f, 0.95f), Vector2.zero, Vector2.zero, 29);
            SetAnchor(_topLeftPressBtn.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(175f, -48f), new Vector2(300f, 66f));
            _topLeftPressBtn.onClick.AddListener(OnClickPressStatement);

            RectTransform gaugeFrame = CreateAceDialogueStyleBox(panel, "PenaltyGaugeFrame", new Color(0.06f, 0.08f, 0.14f, 0.90f));
            SetAnchor(gaugeFrame, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(460f, -48f), new Vector2(245f, 56f));
            for (int i = 0; i < MaxTrustLife; i++)
            {
                RectTransform seg = CreatePanel(gaugeFrame, "Seg_" + i, new Color(0.22f, 0.96f, 0.38f, 1f));
                float segX = -92f + (i * 46f);
                SetAnchor(seg, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(segX, 0f), new Vector2(38f, 28f));
                _penaltyBarSegments[i] = seg.GetComponent<Image>();
            }

            // 中央上：尋問中の証言ドット表示（● ○ ○）
            RectTransform dotsBox = CreateAceDialogueStyleBox(panel, "StatementDotsBox", new Color(0.04f, 0.06f, 0.14f, 0.88f));
            SetAnchor(dotsBox, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(-125f, -48f), new Vector2(300f, 56f));
            _statementIndexDotsText = CreateText(dotsBox, "DotsText", "証言  ● ○ ○", 28, FontStyle.Bold, new Color(0.35f, 1f, 0.50f), TextAnchor.MiddleCenter);
            SetPadding(_statementIndexDotsText.rectTransform, 12f, 12f, 4f, 4f);
            _statementIndexDotsText.lineSpacing = 1.0f;
            _statementIndexDotsText.resizeTextForBestFit = true;
            _statementIndexDotsText.resizeTextMinSize = 18;
            _statementIndexDotsText.resizeTextMaxSize = 28;

            // 右上コーナー：『異議あり！（つきつける）』＋『法廷記録』＋『相談』（右端ミュートボタンの左に整列）
            _topRightPresentBtn = CreateAceCornerButton(panel, "TopRightPresentBtn", "異議あり! (つきつける)", new Color(0.82f, 0.12f, 0.14f, 0.96f), Vector2.zero, Vector2.zero, 28);
            SetAnchor(_topRightPresentBtn.GetComponent<RectTransform>(), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-655f, -48f), new Vector2(340f, 66f));
            _topRightPresentBtn.onClick.AddListener(() =>
            {
                if (_isInCourtConversation || _isPlayingCutIn) return;
                _sound.PlayClick();
                OpenEvidenceModal(true);
            });

            _topCourtRecordBtn = CreateAceCornerButton(panel, "TopCourtRecordBtn", "📁 法廷記録", new Color(0.32f, 0.22f, 0.12f, 0.95f), Vector2.zero, Vector2.zero, 27);
            SetAnchor(_topCourtRecordBtn.GetComponent<RectTransform>(), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-375f, -48f), new Vector2(190f, 66f));
            _topCourtRecordBtn.onClick.AddListener(() =>
            {
                if (_isPlayingCutIn) return;
                _sound.PlayClick();
                OpenEvidenceModal(!_isInCourtConversation);
            });

            _topMioHintBtn = CreateAceCornerButton(panel, "TopMioHintBtn", "💡 ミオ", new Color(0.16f, 0.36f, 0.46f, 0.95f), Vector2.zero, Vector2.zero, 27);
            SetAnchor(_topMioHintBtn.GetComponent<RectTransform>(), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-200f, -48f), new Vector2(130f, 66f));
            _topMioHintBtn.onClick.AddListener(OnClickPartnerHint);

            // -----------------------------------------------------------------
            // 4. 逆転裁判 下部メッセージウィンドウ（参照画像1・3・4 完全再現！）
            // -----------------------------------------------------------------
            BuildAceDialogueWindow(
                panel,
                "CourtDialogueBox",
                out _courtSpeakerPlateImg,
                out _courtSpeakerText,
                out _courtDialogueText,
                out _courtNextLineBtn,
                out _courtWholeBoxNextBtn
            );
            _courtNextLineBtn.onClick.AddListener(() =>
            {
                if (_isPlayingCutIn || _isShowingFinalChoice) return;
                if (_isInCourtConversation)
                {
                    OnClickNextCourtConversationLine();
                }
                else if (_isTypingText)
                {
                    _skipCurrentTyping = true;
                }
                else
                {
                    ChangeStatement(1);
                }
            });
            _courtWholeBoxNextBtn.onClick.AddListener(() =>
            {
                if (_isPlayingCutIn || _isShowingFinalChoice) return;
                if (_isTypingText)
                {
                    _skipCurrentTyping = true;
                    return;
                }
                if (_isInCourtConversation)
                {
                    OnClickNextCourtConversationLine();
                }
                else
                {
                    ChangeStatement(1);
                }
            });

            // 尋問中の証言送り＆下部クイック操作バー（文字サイズ28pxに拡大＆見やすい配置）
            RectTransform examStrip = CreatePanel(panel, "CrossExamQuickStrip", new Color(0, 0, 0, 0));
            SetAnchor(examStrip, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-530f, 326f), new Vector2(960f, 56f));
            _courtCrossExamArrows = examStrip.gameObject;

            Button prevBtn = CreateAceCornerButton(examStrip, "PrevStmtBtn", "◀ 前の証言", new Color(0.14f, 0.18f, 0.34f, 0.96f), Vector2.zero, Vector2.zero, 28);
            SetAnchor(prevBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-360f, 0f), new Vector2(205f, 54f));
            prevBtn.onClick.AddListener(() => ChangeStatement(-1));

            Button nextBtn = CreateAceCornerButton(examStrip, "NextStmtBtn", "次の証言 ▶", new Color(0.14f, 0.18f, 0.34f, 0.96f), Vector2.zero, Vector2.zero, 28);
            SetAnchor(nextBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-140f, 0f), new Vector2(205f, 54f));
            nextBtn.onClick.AddListener(() => ChangeStatement(1));

            Button botPressBtn = CreateAceCornerButton(examStrip, "BotPressBtn", "ゆさぶる", new Color(0.14f, 0.44f, 0.28f, 0.96f), Vector2.zero, Vector2.zero, 28);
            SetAnchor(botPressBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(75f, 0f), new Vector2(195f, 54f));
            botPressBtn.onClick.AddListener(OnClickPressStatement);

            Button botPresentBtn = CreateAceCornerButton(examStrip, "BotPresentBtn", "つきつける", new Color(0.82f, 0.12f, 0.14f, 0.96f), Vector2.zero, Vector2.zero, 28);
            SetAnchor(botPresentBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(295f, 0f), new Vector2(220f, 54f));
            botPresentBtn.onClick.AddListener(() =>
            {
                if (_isInCourtConversation || _isPlayingCutIn || _isShowingFinalChoice) return;
                _sound.PlayClick();
                OpenEvidenceModal(true);
            });

            // -----------------------------------------------------------------
            // 5. クライマックス最終推理3択オーバーレイパネル
            // -----------------------------------------------------------------
            RectTransform choiceBox = CreateAceDialogueStyleBox(panel, "CourtFinalChoicePanel", new Color(0.04f, 0.06f, 0.16f, 0.96f));
            SetAnchor(choiceBox, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 80f), new Vector2(1060f, 380f));
            _courtChoicePanel = choiceBox.gameObject;

            _courtChoiceHeaderText = CreateText(choiceBox, "ChoiceHeader", "⚡ 決定的な推理を選択せよ！（キー 1〜3 でも選択可）", 30, FontStyle.Bold, new Color(1f, 0.90f, 0.38f), TextAnchor.UpperCenter);
            SetAnchor(_courtChoiceHeaderText.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -30f), new Vector2(-40f, 54f));
            _courtChoiceHeaderText.lineSpacing = 1.0f;
            _courtChoiceHeaderText.resizeTextForBestFit = true;
            _courtChoiceHeaderText.resizeTextMinSize = 20;
            _courtChoiceHeaderText.resizeTextMaxSize = 30;

            for (int i = 0; i < 3; i++)
            {
                int capturedChoice = i;
                Button choiceBtn = CreateAceCornerButton(choiceBox, "FinalChoiceBtn_" + i, "", new Color(0.16f, 0.24f, 0.50f, 0.97f), Vector2.zero, Vector2.zero, 30);
                float yPos = 80f - (i * 92f);
                SetAnchor(choiceBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, yPos), new Vector2(960f, 74f));
                choiceBtn.onClick.AddListener(() => OnSelectFinalChoice(capturedChoice));
                _courtChoiceButtons[i] = choiceBtn;
            }
            _courtChoicePanel.SetActive(false);

            return panel.gameObject;
        }

        /// <summary>
        /// 参照画像1〜4の逆転裁判メッセージウィンドウを完全再現する共通ビルダー。
        /// 文字が小さくなりすぎないよう大判40pxフォントに統一し、枠内で綺麗に改行して表示！
        /// </summary>
        private RectTransform BuildAceDialogueWindow(
            Transform parent,
            string name,
            out Image speakerPlateImage,
            out Text speakerNameText,
            out Text bodyText,
            out Button rightArrowBoxBtn,
            out Button wholeBoxClickBtn)
        {
            RectTransform container = CreatePanel(parent, name, new Color(0, 0, 0, 0));
            SetAnchor(container, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 154f), new Vector2(1840f, 284f));

            // メインの黒半透明メッセージボックス（白銀の細枠つき）
            RectTransform mainBox = CreateAceDialogueStyleBox(container, "MainTextBox", new Color(0.03f, 0.03f, 0.06f, 0.90f));
            SetPadding(mainBox, 0f, 150f, 0f, 0f);

            wholeBoxClickBtn = mainBox.gameObject.AddComponent<Button>();
            wholeBoxClickBtn.transition = Selectable.Transition.None;

            // 左上にピタッと重なる紫紺の台形ネームプレート（『ナルホド』『ミツルギ』完全再現）
            RectTransform namePlate = CreatePanel(mainBox, "TrapezoidNamePlate", Color.white);
            SetAnchor(namePlate, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(170f, 26f), new Vector2(340f, 58f));
            speakerPlateImage = namePlate.GetComponent<Image>();
            Sprite trapSp = LoadIllustrationSprite("ui_nameplate_trap");
            if (trapSp != null)
            {
                speakerPlateImage.sprite = trapSp;
            }
            else
            {
                speakerPlateImage.color = new Color(0.27f, 0.29f, 0.56f, 0.96f);
            }

            speakerNameText = CreateText(namePlate, "SpeakerName", "レイ", 32, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            SetPadding(speakerNameText.rectTransform, 14f, 26f, 2f, 2f);
            speakerNameText.lineSpacing = 1.0f;
            speakerNameText.resizeTextForBestFit = true;
            speakerNameText.resizeTextMinSize = 20;
            speakerNameText.resizeTextMaxSize = 32;
            speakerNameText.verticalOverflow = VerticalWrapMode.Truncate;

            // メインセリフテキスト：大判38px（最小24pxまで自動調整）＆枠内で自然改行して見切れ防止！
            bodyText = CreateText(mainBox, "DialogueBodyText", "", 38, FontStyle.Bold, Color.white, TextAnchor.UpperLeft);
            SetPadding(bodyText.rectTransform, 36f, 52f, 18f, 14f);
            bodyText.lineSpacing = 1.04f;
            bodyText.supportRichText = true;
            bodyText.horizontalOverflow = HorizontalWrapMode.Wrap;
            bodyText.verticalOverflow = VerticalWrapMode.Truncate;
            bodyText.resizeTextForBestFit = true;
            bodyText.resizeTextMinSize = 24;
            bodyText.resizeTextMaxSize = 38;

            Shadow textShadow = bodyText.gameObject.AddComponent<Shadow>();
            textShadow.effectColor = new Color(0f, 0f, 0f, 0.95f);
            textShadow.effectDistance = new Vector2(2f, -2f);

            // メイン枠内右下の小さな白い三角マーク『▶』
            Text smallArrow = CreateText(mainBox, "BottomRightSmallArrow", "▶", 28, FontStyle.Bold, new Color(0.92f, 0.92f, 0.96f, 0.9f), TextAnchor.LowerRight);
            SetPadding(smallArrow.rectTransform, 20f, 20f, 20f, 14f);

            // 右端に並ぶ独立した『▶』送りボタン枠
            RectTransform rightBox = CreateAceDialogueStyleBox(container, "RightArrowBox", new Color(0.05f, 0.06f, 0.12f, 0.92f));
            SetAnchor(rightBox, new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(-70f, 0f), new Vector2(140f, 0f));
            rightArrowBoxBtn = rightBox.gameObject.AddComponent<Button>();
            CreateText(rightBox, "BigPlayArrow", "▶", 56, FontStyle.Bold, new Color(0.95f, 0.92f, 0.80f), TextAnchor.MiddleCenter);

            return container;
        }

        private RectTransform CreateAceDialogueStyleBox(Transform parent, string name, Color fillColor)
        {
            RectTransform outer = CreatePanel(parent, name, new Color(0.84f, 0.86f, 0.92f, 0.95f));
            RectTransform inner = CreatePanel(outer, "InnerFill", fillColor);
            SetAnchor(inner, Vector2.zero, Vector2.one, Vector2.zero, new Vector2(-5f, -5f));
            inner.GetComponent<Image>().raycastTarget = false;
            return outer;
        }

        private Button CreateAceCornerButton(Transform parent, string name, string label, Color bgColor, Vector2 pos, Vector2 size, int fontSize)
        {
            RectTransform rt = CreateAceDialogueStyleBox(parent, name, bgColor);
            SetAnchor(rt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), pos, size);
            Button btn = rt.gameObject.AddComponent<Button>();
            Text txt = CreateText(rt, "Label", label, fontSize, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            SetPadding(txt.rectTransform, 10f, 10f, 4f, 4f);
            txt.horizontalOverflow = HorizontalWrapMode.Wrap;
            txt.verticalOverflow = VerticalWrapMode.Truncate;
            txt.lineSpacing = 1.02f;
            txt.resizeTextForBestFit = true;
            txt.resizeTextMinSize = Mathf.Max(14, fontSize - 10);
            txt.resizeTextMaxSize = fontSize;
            return btn;
        }

        // =====================================================================
        // ⑤ エンディング ＆ 飛鳥時代テスト対策まとめシート
        // =====================================================================
        private GameObject BuildEndingPanel(Transform parent)
        {
            RectTransform panel = CreatePanel(parent, "EndingPanel", new Color(0.04f, 0.06f, 0.12f, 1f));
            SetStretch(panel);

            Sprite horyujiSp = LoadIllustrationSprite("loc_horyuji");
            if (horyujiSp != null)
            {
                RectTransform bgArt = CreatePanel(panel, "EndingBgArt", new Color(0.25f, 0.28f, 0.38f, 1f));
                SetStretch(bgArt);
                bgArt.GetComponent<Image>().sprite = horyujiSp;
            }

            _endingHeaderText = CreateText(panel, "EndingHeader", "🎊 完全勝訴！『逆転日本史』クリア！ 🎊", 40, FontStyle.Bold, new Color(1f, 0.90f, 0.38f), TextAnchor.MiddleCenter);
            SetAnchor(_endingHeaderText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -50f), new Vector2(1600f, 68f));
            _endingHeaderText.lineSpacing = 1.0f;
            _endingHeaderText.resizeTextForBestFit = true;
            _endingHeaderText.resizeTextMinSize = 24;
            _endingHeaderText.resizeTextMaxSize = 40;

            Text scrollHint = CreateText(panel, "EndingScrollHint", "↕ マウスホイール・ドラッグ・右の ▲▼ / ↑↓キーでスクロールして全文を読めます", 22, FontStyle.Bold, new Color(0.76f, 0.93f, 1f), TextAnchor.MiddleCenter);
            SetAnchor(scrollHint.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 422f), new Vector2(1500f, 38f));
            scrollHint.lineSpacing = 1.0f;
            scrollHint.resizeTextForBestFit = true;
            scrollHint.resizeTextMinSize = 16;
            scrollHint.resizeTextMaxSize = 22;

            RectTransform summaryBox = CreateAceDialogueStyleBox(panel, "SummarySheetBox", new Color(0.04f, 0.06f, 0.14f, 0.94f));
            SetAnchor(summaryBox, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 32f), new Vector2(1740f, 724f));

            RectTransform viewportRect = CreatePanel(summaryBox, "SummaryScrollViewport", new Color(0f, 0f, 0f, 0f));
            SetPadding(viewportRect, 28f, 104f, 18f, 18f);
            Image vpImg = viewportRect.GetComponent<Image>();
            vpImg.color = new Color(0f, 0f, 0f, 0f);
            vpImg.raycastTarget = true;
            viewportRect.gameObject.AddComponent<RectMask2D>();

            GameObject contentGo = new GameObject("SummaryScrollContent", typeof(RectTransform));
            contentGo.transform.SetParent(viewportRect, false);
            _endingSummaryContentRect = contentGo.GetComponent<RectTransform>();
            _endingSummaryContentRect.anchorMin = new Vector2(0f, 1f);
            _endingSummaryContentRect.anchorMax = new Vector2(1f, 1f);
            _endingSummaryContentRect.pivot = new Vector2(0.5f, 1f);
            _endingSummaryContentRect.anchoredPosition = Vector2.zero;
            _endingSummaryContentRect.sizeDelta = new Vector2(0f, 688f);

            _endingSummarySheetText = CreateText(_endingSummaryContentRect, "SummarySheetText", "", 32, FontStyle.Bold, new Color(0.96f, 1f, 0.93f), TextAnchor.UpperLeft);
            RectTransform sheetTextRect = _endingSummarySheetText.rectTransform;
            sheetTextRect.anchorMin = new Vector2(0f, 1f);
            sheetTextRect.anchorMax = new Vector2(1f, 1f);
            sheetTextRect.pivot = new Vector2(0.5f, 1f);
            sheetTextRect.anchoredPosition = new Vector2(0f, -12f);
            sheetTextRect.sizeDelta = new Vector2(-24f, 660f);
            _endingSummarySheetText.horizontalOverflow = HorizontalWrapMode.Wrap;
            _endingSummarySheetText.verticalOverflow = VerticalWrapMode.Overflow;
            _endingSummarySheetText.lineSpacing = 1.12f;
            _endingSummarySheetText.resizeTextForBestFit = false;
            _endingSummarySheetText.raycastTarget = false;

            _endingSummaryScrollRect = viewportRect.gameObject.AddComponent<ScrollRect>();
            _endingSummaryScrollRect.viewport = viewportRect;
            _endingSummaryScrollRect.content = _endingSummaryContentRect;
            _endingSummaryScrollRect.horizontal = false;
            _endingSummaryScrollRect.vertical = true;
            _endingSummaryScrollRect.movementType = ScrollRect.MovementType.Clamped;
            _endingSummaryScrollRect.scrollSensitivity = 48f;
            _endingSummaryScrollRect.inertia = true;
            _endingSummaryScrollRect.decelerationRate = 0.12f;

            Button scrollUpBtn = CreateAceCornerButton(summaryBox, "SummaryScrollUpBtn", "▲", new Color(0.18f, 0.34f, 0.56f, 0.96f), Vector2.zero, Vector2.zero, 26);
            SetAnchor(scrollUpBtn.GetComponent<RectTransform>(), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-52f, -46f), new Vector2(68f, 56f));
            scrollUpBtn.onClick.AddListener(() =>
            {
                _sound.PlayClick();
                ScrollEndingSummary(240f);
            });

            Button scrollDownBtn = CreateAceCornerButton(summaryBox, "SummaryScrollDownBtn", "▼", new Color(0.18f, 0.34f, 0.56f, 0.96f), Vector2.zero, Vector2.zero, 26);
            SetAnchor(scrollDownBtn.GetComponent<RectTransform>(), new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-52f, 46f), new Vector2(68f, 56f));
            scrollDownBtn.onClick.AddListener(() =>
            {
                _sound.PlayClick();
                ScrollEndingSummary(-240f);
            });

            RectTransform sbRect = CreatePanel(summaryBox, "SummaryScrollbar", new Color(0.12f, 0.16f, 0.28f, 0.92f));
            sbRect.anchorMin = new Vector2(1f, 0f);
            sbRect.anchorMax = new Vector2(1f, 1f);
            sbRect.offsetMin = new Vector2(-66f, 86f);
            sbRect.offsetMax = new Vector2(-38f, -86f);

            RectTransform slidingArea = CreatePanel(sbRect, "SlidingArea", new Color(0f, 0f, 0f, 0f));
            SetStretch(slidingArea);
            slidingArea.GetComponent<Image>().raycastTarget = false;

            RectTransform handleRect = CreatePanel(slidingArea, "Handle", new Color(0.56f, 0.80f, 1f, 0.95f));
            SetStretch(handleRect);

            Scrollbar scrollbar = sbRect.gameObject.AddComponent<Scrollbar>();
            scrollbar.handleRect = handleRect;
            scrollbar.targetGraphic = handleRect.GetComponent<Image>();
            scrollbar.direction = Scrollbar.Direction.BottomToTop;
            _endingSummaryScrollRect.verticalScrollbar = scrollbar;
            _endingSummaryScrollRect.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;

            // 中央：『次の時代へタイムスリップ！』（第1話クリア時）
            _endingNextEraBtn = CreateAceCornerButton(panel, "NextEraBtn", "⚡ 次の時代へタイムスリップ！（第2話・奈良時代へ）", new Color(0.85f, 0.20f, 0.15f, 0.98f), Vector2.zero, Vector2.zero, 32);
            SetAnchor(_endingNextEraBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 114f), new Vector2(860f, 72f));
            _endingNextEraBtn.onClick.AddListener(() =>
            {
                _sound.PlayClick();
                StartNewGameEpisode(2);
            });

            Button openFileBtn = CreateAceCornerButton(panel, "ReviewEvidencesBtn", "📁 法廷記録を見返す", new Color(0.16f, 0.44f, 0.32f, 0.96f), Vector2.zero, Vector2.zero, 28);
            SetAnchor(openFileBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-360f, 38f), new Vector2(420f, 54f));
            openFileBtn.onClick.AddListener(() =>
            {
                _sound.PlayClick();
                OpenEvidenceModal(false, isGalleryMode: true);
            });

            Button returnTitleBtn = CreateAceCornerButton(panel, "ReturnTitleBtn", "🏠 タイトル画面へ戻る", new Color(0.24f, 0.28f, 0.45f, 0.96f), Vector2.zero, Vector2.zero, 28);
            SetAnchor(returnTitleBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(360f, 38f), new Vector2(420f, 54f));
            returnTitleBtn.onClick.AddListener(() =>
            {
                _sound.PlayClick();
                SwitchPhase(GamePhase.Title);
            });

            return panel.gameObject;
        }

        private void RefreshEndingSummaryScrollContent()
        {
            if (_endingSummarySheetText == null || _endingSummaryContentRect == null || _endingSummaryScrollRect == null)
                return;

            Canvas.ForceUpdateCanvases();
            float viewportHeight = _endingSummaryScrollRect.viewport != null && _endingSummaryScrollRect.viewport.rect.height > 1f
                ? _endingSummaryScrollRect.viewport.rect.height
                : 688f;

            float textHeight = _endingSummarySheetText.preferredHeight;
            if (textHeight <= 1f && !string.IsNullOrEmpty(_endingSummarySheetText.text))
            {
                TextGenerationSettings settings = _endingSummarySheetText.GetGenerationSettings(new Vector2(1584f, 0f));
                textHeight = _endingSummarySheetText.cachedTextGeneratorForLayout.GetPreferredHeight(_endingSummarySheetText.text, settings)
                    / Mathf.Max(1f, _endingSummarySheetText.pixelsPerUnit);
            }

            _endingSummarySheetText.rectTransform.sizeDelta = new Vector2(-24f, textHeight + 24f);
            _endingSummaryContentRect.sizeDelta = new Vector2(0f, Mathf.Max(viewportHeight, textHeight + 56f));
            LayoutRebuilder.ForceRebuildLayoutImmediate(_endingSummaryContentRect);
            Canvas.ForceUpdateCanvases();
            _endingSummaryScrollRect.velocity = Vector2.zero;
            _endingSummaryScrollRect.verticalNormalizedPosition = 1f;
        }

        private void ScrollEndingSummary(float deltaPixels)
        {
            if (_endingSummaryScrollRect == null || _endingSummaryContentRect == null || _endingSummaryScrollRect.viewport == null)
                return;

            float scrollableHeight = _endingSummaryContentRect.rect.height - _endingSummaryScrollRect.viewport.rect.height;
            if (scrollableHeight <= 1f)
                return;

            _endingSummaryScrollRect.velocity = Vector2.zero;
            _endingSummaryScrollRect.verticalNormalizedPosition = Mathf.Clamp01(
                _endingSummaryScrollRect.verticalNormalizedPosition + (deltaPixels / scrollableHeight));
        }

        // =====================================================================
        // 📁 法廷記録モーダルウィンドウ（文字を大きく・枠内で改行して表示）
        // =====================================================================
        private GameObject BuildEvidenceModalPanel(Transform parent)
        {
            RectTransform modalBg = CreatePanel(parent, "EvidenceModalPanel", new Color(0f, 0f, 0f, 0.85f));
            SetStretch(modalBg);

            RectTransform window = CreateAceDialogueStyleBox(modalBg, "ModalWindow", new Color(0.06f, 0.08f, 0.16f, 0.98f));
            SetAnchor(window, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1760f, 940f));

            RectTransform headerBar = CreatePanel(window, "ModalHeader", new Color(0.27f, 0.29f, 0.56f, 1f));
            SetAnchor(headerBar, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -44f), new Vector2(-6f, 82f));

            _evidenceModalHeaderText = CreateText(headerBar, "ModalHeaderText", "📁 【 法廷記録 】重要史料ファイル", 30, FontStyle.Bold, Color.white, TextAnchor.MiddleLeft);
            SetPadding(_evidenceModalHeaderText.rectTransform, 26f, 825f, 4f, 4f);
            _evidenceModalHeaderText.lineSpacing = 1.0f;
            _evidenceModalHeaderText.resizeTextForBestFit = true;
            _evidenceModalHeaderText.resizeTextMinSize = 18;
            _evidenceModalHeaderText.resizeTextMaxSize = 30;

            // 右側タブ：第1話（飛鳥）・第2話（奈良）・第3話（平安）・第4話（鎌倉）をいつでも切り替えて鑑賞可能！
            // headerBar幅=1754px（右端基準）:
            // Close(-85, w140 -> [-155,-15]), Ep4(-257, w180), Ep3(-447, w180), Ep2(-637, w180), Ep1(-827, w180)
            _evidenceTabEp1Btn = CreateAceCornerButton(headerBar, "EvidenceTabEp1", "📜 第1話（飛鳥）", new Color(0.85f, 0.45f, 0.15f, 0.98f), Vector2.zero, Vector2.zero, 20);
            SetAnchor(_evidenceTabEp1Btn.GetComponent<RectTransform>(), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-827f, 0f), new Vector2(180f, 56f));
            _evidenceTabEp1Btn.onClick.AddListener(() =>
            {
                _sound.PlayClick();
                SwitchEvidenceModalEpisode(1);
            });

            _evidenceTabEp2Btn = CreateAceCornerButton(headerBar, "EvidenceTabEp2", "🌸 第2話（奈良）", new Color(0.18f, 0.24f, 0.45f, 0.96f), Vector2.zero, Vector2.zero, 20);
            SetAnchor(_evidenceTabEp2Btn.GetComponent<RectTransform>(), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-637f, 0f), new Vector2(180f, 56f));
            _evidenceTabEp2Btn.onClick.AddListener(() =>
            {
                _sound.PlayClick();
                SwitchEvidenceModalEpisode(2);
            });

            _evidenceTabEp3Btn = CreateAceCornerButton(headerBar, "EvidenceTabEp3", "🌙 第3話（平安）", new Color(0.18f, 0.24f, 0.45f, 0.96f), Vector2.zero, Vector2.zero, 20);
            SetAnchor(_evidenceTabEp3Btn.GetComponent<RectTransform>(), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-447f, 0f), new Vector2(180f, 56f));
            _evidenceTabEp3Btn.onClick.AddListener(() =>
            {
                _sound.PlayClick();
                SwitchEvidenceModalEpisode(3);
            });

            _evidenceTabEp4Btn = CreateAceCornerButton(headerBar, "EvidenceTabEp4", "⚔️ 第4話（鎌倉）", new Color(0.18f, 0.24f, 0.45f, 0.96f), Vector2.zero, Vector2.zero, 20);
            SetAnchor(_evidenceTabEp4Btn.GetComponent<RectTransform>(), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-257f, 0f), new Vector2(180f, 56f));
            _evidenceTabEp4Btn.onClick.AddListener(() =>
            {
                _sound.PlayClick();
                SwitchEvidenceModalEpisode(4);
            });

            Button closeBtn = CreateAceCornerButton(headerBar, "CloseModalBtn", "✖ 戻る", new Color(0.22f, 0.14f, 0.20f, 0.96f), Vector2.zero, Vector2.zero, 25);
            SetAnchor(closeBtn.GetComponent<RectTransform>(), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-85f, 0f), new Vector2(140f, 56f));
            closeBtn.onClick.AddListener(() =>
            {
                _sound.PlayClick();
                _evidenceModalPanel.SetActive(false);
            });

            RectTransform listPanel = CreateAceDialogueStyleBox(window, "EvidenceListPanel", new Color(0.04f, 0.05f, 0.10f, 1f));
            SetAnchor(listPanel, new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(345f, -44f), new Vector2(630f, -120f));
            _evidenceListContainer = listPanel;

            RectTransform detailPanel = CreateAceDialogueStyleBox(window, "EvidenceDetailPanel", new Color(0.09f, 0.11f, 0.20f, 1f));
            SetAnchor(detailPanel, new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(-540f, -44f), new Vector2(1020f, -120f));

            RectTransform previewBox = CreateAceDialogueStyleBox(detailPanel, "DetailPreviewBox", new Color(0.04f, 0.05f, 0.10f, 1f));
            SetAnchor(previewBox, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(195f, -125f), new Vector2(310f, 190f));
            RectTransform previewInner = CreatePanel(previewBox, "DetailPreviewImg", Color.white);
            SetAnchor(previewInner, Vector2.zero, Vector2.one, Vector2.zero, new Vector2(-6f, -6f));
            _evidenceDetailPreviewImage = previewInner.GetComponent<Image>();
            _evidenceDetailPreviewImage.preserveAspect = true;

            _evidenceDetailIconText = CreateText(previewBox, "IconText", "👑", 42, FontStyle.Bold, Color.white, TextAnchor.LowerRight);
            SetAnchor(_evidenceDetailIconText.rectTransform, Vector2.zero, Vector2.one, new Vector2(-10f, 8f), new Vector2(-16f, -16f));

            _evidenceDetailTitleText = CreateText(detailPanel, "DetailTitle", "史料を選択してください", 36, FontStyle.Bold, new Color(1f, 0.92f, 0.45f), TextAnchor.MiddleLeft);
            SetAnchor(_evidenceDetailTitleText.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(175f, -82f), new Vector2(-390f, 76f));
            _evidenceDetailTitleText.lineSpacing = 1.0f;
            _evidenceDetailTitleText.resizeTextForBestFit = true;
            _evidenceDetailTitleText.resizeTextMinSize = 20;
            _evidenceDetailTitleText.resizeTextMaxSize = 36;

            _evidenceDetailSubText = CreateText(detailPanel, "DetailSub", "", 26, FontStyle.Bold, new Color(0.45f, 1f, 0.65f), TextAnchor.MiddleLeft);
            SetAnchor(_evidenceDetailSubText.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(175f, -162f), new Vector2(-390f, 56f));
            _evidenceDetailSubText.lineSpacing = 1.0f;
            _evidenceDetailSubText.resizeTextForBestFit = true;
            _evidenceDetailSubText.resizeTextMinSize = 16;
            _evidenceDetailSubText.resizeTextMaxSize = 26;

            _evidenceDetailDescText = CreateText(detailPanel, "DetailDesc", "", 32, FontStyle.Bold, Color.white, TextAnchor.UpperLeft);
            SetAnchor(_evidenceDetailDescText.rectTransform, new Vector2(0f, 0.5f), new Vector2(1f, 0.5f), new Vector2(0f, 18f), new Vector2(-80f, 296f));
            _evidenceDetailDescText.lineSpacing = 1.04f;
            _evidenceDetailDescText.horizontalOverflow = HorizontalWrapMode.Wrap;
            _evidenceDetailDescText.resizeTextForBestFit = true;
            _evidenceDetailDescText.resizeTextMinSize = 18;
            _evidenceDetailDescText.resizeTextMaxSize = 32;

            RectTransform examBox = CreateAceDialogueStyleBox(detailPanel, "ExamPointBox", new Color(0.18f, 0.12f, 0.04f, 0.98f));
            SetAnchor(examBox, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 188f), new Vector2(940f, 140f));
            _evidenceDetailExamText = CreateText(examBox, "ExamPointText", "", 28, FontStyle.Bold, new Color(1f, 0.90f, 0.38f), TextAnchor.MiddleCenter);
            SetPadding(_evidenceDetailExamText.rectTransform, 20f, 20f, 10f, 10f);
            _evidenceDetailExamText.lineSpacing = 1.02f;
            _evidenceDetailExamText.horizontalOverflow = HorizontalWrapMode.Wrap;
            _evidenceDetailExamText.resizeTextForBestFit = true;
            _evidenceDetailExamText.resizeTextMinSize = 16;
            _evidenceDetailExamText.resizeTextMaxSize = 28;

            _presentEvidenceConfirmButton = CreateAceCornerButton(detailPanel, "PresentConfirmBtn", "👉 【 つきつける 】（異議あり！）", new Color(0.84f, 0.12f, 0.14f, 0.98f), Vector2.zero, Vector2.zero, 36);
            SetAnchor(_presentEvidenceConfirmButton.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 62f), new Vector2(860f, 84f));
            _presentEvidenceConfirmButton.onClick.AddListener(OnConfirmPresentEvidence);

            modalBg.gameObject.SetActive(false);
            return modalBg.gameObject;
        }

        // =====================================================================
        // 📖 エピソード選択・時代復習モーダル画面の構築
        // =====================================================================
        private GameObject BuildEpisodeSelectModalPanel(Transform parent)
        {
            _episodeCards.Clear();

            RectTransform modalBg = CreatePanel(parent, "EpisodeSelectModalPanel", new Color(0f, 0f, 0f, 0.88f));
            SetStretch(modalBg);

            RectTransform window = CreateAceDialogueStyleBox(modalBg, "ModalWindow", new Color(0.06f, 0.08f, 0.16f, 0.98f));
            SetAnchor(window, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1760f, 940f));

            RectTransform headerBar = CreatePanel(window, "ModalHeader", new Color(0.20f, 0.35f, 0.55f, 1f));
            SetAnchor(headerBar, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -44f), new Vector2(-6f, 82f));

            Text headerTxt = CreateText(headerBar, "ModalHeaderText", "📖 【 エピソード選択・時代の復習 】クリアした時代をいつでも再挑戦！", 34, FontStyle.Bold, Color.white, TextAnchor.MiddleLeft);
            SetAnchor(headerTxt.rectTransform, new Vector2(0f, 0f), new Vector2(0.8f, 1f), new Vector2(35f, 0f), new Vector2(-35f, 0f));
            headerTxt.lineSpacing = 1.0f;
            headerTxt.resizeTextForBestFit = true;
            headerTxt.resizeTextMinSize = 22;
            headerTxt.resizeTextMaxSize = 34;

            Button closeBtn = CreateAceCornerButton(headerBar, "CloseModalBtn", "✖ 閉じる", new Color(0.22f, 0.14f, 0.20f, 0.96f), Vector2.zero, Vector2.zero, 28);
            SetAnchor(closeBtn.GetComponent<RectTransform>(), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-120f, 0f), new Vector2(180f, 58f));
            closeBtn.onClick.AddListener(() =>
            {
                CloseEpisodeSelectModal();
            });

            Text subDesc = CreateText(window, "SubDesc", "各時代の重要史料と法廷バトルを復習しよう！（◀ ▶ ボタン・← → キーでページ切替）", 24, FontStyle.Normal, new Color(0.85f, 0.90f, 1f), TextAnchor.MiddleCenter);
            SetAnchor(subDesc.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -110f), new Vector2(1640f, 46f));
            subDesc.lineSpacing = 1.0f;
            subDesc.resizeTextForBestFit = true;
            subDesc.resizeTextMinSize = 18;
            subDesc.resizeTextMaxSize = 24;

            // -----------------------------------------------------------------
            // 2カード/ページ 拡大レイアウト（将来の第5話以降もページ追加でそのまま対応可能）
            // -----------------------------------------------------------------
            CreateEpisodeCard(
                window,
                episodeNumber: 1,
                requiredClearedEpisode: 0,
                cardBgColor: new Color(0.08f, 0.14f, 0.26f, 0.95f),
                pointsBgColor: new Color(0.04f, 0.08f, 0.16f, 0.85f),
                title: "🌸 第1話：逆転の飛鳥時代",
                subtitle: "604年〜645年頃（推古朝・聖徳太子・大化の改新）",
                pointsText: "📝【歴史の重要学習ポイント】\n" +
                    "・聖徳太子の政治（冠位十二階・十七条の憲法）\n" +
                    "・小野妹子の遣隋使派遣と法隆寺（飛鳥文化）\n" +
                    "・中大兄皇子と中臣鎌足の大化の改新（公地公民）\n" +
                    "・大豪族・蘇我馬子のウソを暴き、正しい歴史を取り戻せ！",
                lockMessage: null);

            CreateEpisodeCard(
                window,
                episodeNumber: 2,
                requiredClearedEpisode: 1,
                cardBgColor: new Color(0.14f, 0.10f, 0.26f, 0.95f),
                pointsBgColor: new Color(0.08f, 0.04f, 0.16f, 0.85f),
                title: "🌸 第2話：逆転の奈良時代",
                subtitle: "710年〜752年頃（平城京・天平文化・大仏造立）",
                pointsText: "📝【歴史の重要学習ポイント】\n" +
                    "・平城京遷都（710年・長安を手本）と大宝律令・和同開珎\n" +
                    "・農民の重税（租・庸・調・防人）と逃亡の真相\n" +
                    "・墾田永年私財法（743年）と荘園（私有地）の始まり\n" +
                    "・聖武天皇の鎮護国家と大仏造立、行基・鑑真の活躍！",
                lockMessage: "🔒\n【 第1話（飛鳥時代）を\nクリアすると解放！ 】\nまずは第1話をクリアして歴史を進めよう！");

            CreateEpisodeCard(
                window,
                episodeNumber: 3,
                requiredClearedEpisode: 2,
                cardBgColor: new Color(0.18f, 0.08f, 0.22f, 0.95f),
                pointsBgColor: new Color(0.10f, 0.04f, 0.14f, 0.85f),
                title: "🌙 第3話：逆転の平安時代",
                subtitle: "794年〜1185年頃（平安京・国風文化・摂関政治〜院政）",
                pointsText: "📝【歴史の重要学習ポイント】\n" +
                    "・平安京遷都（794年）と遣唐使廃止（894年・菅原道真）\n" +
                    "・国風文化（紫式部・清少納言・かな文字・平等院鳳凰堂）\n" +
                    "・藤原道長の摂関政治と、陰陽師・安倍晴明が見抜く時代の変化\n" +
                    "・武士の台頭、白河上皇の院政、そして保元・平治の乱へ！",
                lockMessage: "🔒\n【 第2話（奈良時代）を\nクリアすると解放！ 】\n第2話をクリアして平安時代へ進もう！");

            CreateEpisodeCard(
                window,
                episodeNumber: 4,
                requiredClearedEpisode: 3,
                cardBgColor: new Color(0.08f, 0.16f, 0.18f, 0.95f),
                pointsBgColor: new Color(0.04f, 0.08f, 0.10f, 0.85f),
                title: "⚔️ 第4話：いざ鎌倉！逆転の鎌倉時代",
                subtitle: "1185年〜1333年（幕府成立・執権政治・元寇）",
                pointsText: "📝【歴史の重要学習ポイント】\n" +
                    "・守護・地頭（1185）と征夷大将軍（1192）・封建制度\n" +
                    "・承久の乱（後鳥羽上皇 vs 北条政子）と御成敗式目\n" +
                    "・運慶の金剛力士像・親鸞・日蓮ら鎌倉新仏教と二毛作\n" +
                    "・北条時宗の元寇防塁、永仁の徳政令と幕府滅亡へ！",
                lockMessage: "🔒\n【 第3話（平安時代）を\nクリアすると解放！ 】\n第3話をクリアして鎌倉時代へ進もう！");

            // 下部ページネーションバー
            _epSelectPrevPageBtn = CreateAceCornerButton(window, "EpPrevPageBtn", "◀ 前の時代", new Color(0.18f, 0.32f, 0.54f, 0.98f), Vector2.zero, Vector2.zero, 26);
            SetAnchor(_epSelectPrevPageBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-350f, 58f), new Vector2(280f, 62f));
            _epSelectPrevPageBtn.onClick.AddListener(() => ChangeEpisodeSelectPage(-1));

            _epSelectPageLabel = CreateText(window, "EpPageLabel", "ページ 1 / 2（第1〜2話）", 28, FontStyle.Bold, new Color(1f, 0.92f, 0.55f), TextAnchor.MiddleCenter);
            SetAnchor(_epSelectPageLabel.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 58f), new Vector2(390f, 62f));
            _epSelectPageLabel.lineSpacing = 1.0f;
            _epSelectPageLabel.resizeTextForBestFit = true;
            _epSelectPageLabel.resizeTextMinSize = 20;
            _epSelectPageLabel.resizeTextMaxSize = 28;

            _epSelectNextPageBtn = CreateAceCornerButton(window, "EpNextPageBtn", "次の時代 ▶", new Color(0.18f, 0.32f, 0.54f, 0.98f), Vector2.zero, Vector2.zero, 26);
            SetAnchor(_epSelectNextPageBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(350f, 58f), new Vector2(280f, 62f));
            _epSelectNextPageBtn.onClick.AddListener(() => ChangeEpisodeSelectPage(1));

            modalBg.gameObject.SetActive(false);
            return modalBg.gameObject;
        }

        private void CreateEpisodeCard(
            Transform parent,
            int episodeNumber,
            int requiredClearedEpisode,
            Color cardBgColor,
            Color pointsBgColor,
            string title,
            string subtitle,
            string pointsText,
            string lockMessage)
        {
            RectTransform card = CreateAceDialogueStyleBox(parent, $"EpisodeCard{episodeNumber}", cardBgColor);
            SetAnchor(card, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -18f), new Vector2(810f, 630f));

            Text epTitle = CreateText(card, $"Ep{episodeNumber}Title", title, 32, FontStyle.Bold, new Color(1f, 0.90f, 0.40f), TextAnchor.MiddleCenter);
            SetAnchor(epTitle.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -42f), new Vector2(766f, 60f));
            epTitle.lineSpacing = 1.0f;
            epTitle.resizeTextForBestFit = true;
            epTitle.resizeTextMinSize = 24;
            epTitle.resizeTextMaxSize = 32;

            Text epSub = CreateText(card, $"Ep{episodeNumber}Sub", subtitle, 24, FontStyle.Bold, new Color(0.84f, 0.91f, 0.98f), TextAnchor.MiddleCenter);
            SetAnchor(epSub.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -98f), new Vector2(766f, 44f));
            epSub.lineSpacing = 1.0f;
            epSub.resizeTextForBestFit = true;
            epSub.resizeTextMinSize = 18;
            epSub.resizeTextMaxSize = 24;

            bool defaultUnlocked = requiredClearedEpisode <= 0;
            Text statusBadge = CreateText(
                card,
                $"Ep{episodeNumber}Badge",
                defaultUnlocked ? "🔓 解放中（いつでも復習可能）" : "🔒 未解放",
                24,
                FontStyle.Bold,
                defaultUnlocked ? new Color(0.35f, 0.95f, 0.45f) : new Color(0.95f, 0.55f, 0.45f),
                TextAnchor.MiddleCenter);
            SetAnchor(statusBadge.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -146f), new Vector2(766f, 44f));
            statusBadge.lineSpacing = 1.0f;
            statusBadge.resizeTextForBestFit = true;
            statusBadge.resizeTextMinSize = 18;
            statusBadge.resizeTextMaxSize = 24;

            RectTransform pointsBox = CreatePanel(card, $"PointsBox{episodeNumber}", pointsBgColor);
            SetAnchor(pointsBox, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -342f), new Vector2(766f, 332f));
            Text pointsTxt = CreateText(pointsBox, $"Ep{episodeNumber}PointsTxt", pointsText, 25, FontStyle.Bold, new Color(0.94f, 0.97f, 1f), TextAnchor.UpperLeft);
            SetPadding(pointsTxt.rectTransform, 22f, 22f, 16f, 16f);
            pointsTxt.lineSpacing = 1.08f;
            pointsTxt.resizeTextForBestFit = true;
            pointsTxt.resizeTextMinSize = 20;
            pointsTxt.resizeTextMaxSize = 25;

            Button playBtn = CreateAceCornerButton(card, $"Ep{episodeNumber}PlayBtn", "🎬 最初からプレイ", new Color(0.82f, 0.18f, 0.15f, 0.98f), Vector2.zero, Vector2.zero, 26);
            SetAnchor(playBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-194f, 60f), new Vector2(368f, 76f));
            playBtn.onClick.AddListener(() =>
            {
                if (requiredClearedEpisode > 0 && GetMaxClearedEpisode() < requiredClearedEpisode) return;
                _sound.PlayClick();
                _episodeSelectModalPanel.SetActive(false);
                StartNewGameEpisode(episodeNumber);
            });

            Button courtBtn = CreateAceCornerButton(card, $"Ep{episodeNumber}CourtBtn", "⚖️ 法廷へ直行", new Color(0.15f, 0.45f, 0.35f, 0.98f), Vector2.zero, Vector2.zero, 26);
            SetAnchor(courtBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(194f, 60f), new Vector2(368f, 76f));
            courtBtn.onClick.AddListener(() =>
            {
                if (requiredClearedEpisode > 0 && GetMaxClearedEpisode() < requiredClearedEpisode) return;
                _sound.PlayClick();
                _episodeSelectModalPanel.SetActive(false);
                LoadEpisode(episodeNumber);
                UnlockAllEvidences();
                StartCourtMode();
            });

            GameObject lockedMaskGo = null;
            if (requiredClearedEpisode > 0)
            {
                RectTransform lockMask = CreatePanel(card, $"Ep{episodeNumber}LockedMask", new Color(0f, 0f, 0f, 0.82f));
                SetStretch(lockMask);
                lockedMaskGo = lockMask.gameObject;

                Text lockTxt = CreateText(
                    lockMask,
                    $"LockTxt{episodeNumber}",
                    string.IsNullOrEmpty(lockMessage) ? $"🔒\n【 第{requiredClearedEpisode}話をクリアすると解放！ 】" : lockMessage,
                    30,
                    FontStyle.Bold,
                    new Color(1f, 0.85f, 0.45f),
                    TextAnchor.MiddleCenter);
                SetPadding(lockTxt.rectTransform, 32f, 32f, 24f, 24f);
                lockTxt.lineSpacing = 1.25f;
                lockTxt.resizeTextForBestFit = true;
                lockTxt.resizeTextMinSize = 22;
                lockTxt.resizeTextMaxSize = 30;
            }

            _episodeCards.Add(new EpisodeCardEntry
            {
                episodeNumber = episodeNumber,
                requiredClearedEpisode = requiredClearedEpisode,
                cardObject = card.gameObject,
                cardRect = card,
                lockedMask = lockedMaskGo,
                statusBadge = statusBadge,
                playBtn = playBtn,
                courtBtn = courtBtn
            });
        }

        private void ChangeEpisodeSelectPage(int delta)
        {
            int totalPages = Mathf.Max(1, (_episodeCards.Count + EpisodesPerPage - 1) / EpisodesPerPage);
            int nextPage = Mathf.Clamp(_episodeSelectPage + delta, 0, totalPages - 1);
            if (nextPage == _episodeSelectPage) return;

            _sound.PlayClick();
            _episodeSelectPage = nextPage;
            RefreshEpisodeSelectPage();
        }

        private void RefreshEpisodeSelectPage()
        {
            int totalPages = Mathf.Max(1, (_episodeCards.Count + EpisodesPerPage - 1) / EpisodesPerPage);
            _episodeSelectPage = Mathf.Clamp(_episodeSelectPage, 0, totalPages - 1);

            int startIdx = _episodeSelectPage * EpisodesPerPage;
            int endIdx = Mathf.Min(startIdx + EpisodesPerPage, _episodeCards.Count);
            int visibleCount = Mathf.Max(0, endIdx - startIdx);

            for (int i = 0; i < _episodeCards.Count; i++)
            {
                EpisodeCardEntry entry = _episodeCards[i];
                bool visible = i >= startIdx && i < endIdx;
                if (entry.cardObject != null) entry.cardObject.SetActive(visible);

                if (visible && entry.cardRect != null)
                {
                    int slot = i - startIdx;
                    float xPos = (visibleCount == 1) ? 0f : (slot == 0 ? -425f : 425f);
                    entry.cardRect.anchoredPosition = new Vector2(xPos, -18f);
                }
            }

            bool hasPrev = _episodeSelectPage > 0;
            bool hasNext = _episodeSelectPage < totalPages - 1;
            if (_epSelectPrevPageBtn != null)
            {
                _epSelectPrevPageBtn.interactable = hasPrev;
                Image fill = _epSelectPrevPageBtn.transform.Find("InnerFill")?.GetComponent<Image>();
                if (fill != null) fill.color = hasPrev ? new Color(0.18f, 0.32f, 0.54f, 0.98f) : new Color(0.14f, 0.18f, 0.28f, 0.42f);
            }
            if (_epSelectNextPageBtn != null)
            {
                _epSelectNextPageBtn.interactable = hasNext;
                Image fill = _epSelectNextPageBtn.transform.Find("InnerFill")?.GetComponent<Image>();
                if (fill != null) fill.color = hasNext ? new Color(0.18f, 0.32f, 0.54f, 0.98f) : new Color(0.14f, 0.18f, 0.28f, 0.42f);
            }

            if (_epSelectPageLabel != null)
            {
                if (visibleCount > 0)
                {
                    int firstEp = _episodeCards[startIdx].episodeNumber;
                    int lastEp = _episodeCards[endIdx - 1].episodeNumber;
                    string epRange = firstEp == lastEp ? $"第{firstEp}話" : $"第{firstEp}〜{lastEp}話";
                    _epSelectPageLabel.text = $"ページ {_episodeSelectPage + 1} / {totalPages}（{epRange}）";
                }
                else
                {
                    _epSelectPageLabel.text = $"ページ {_episodeSelectPage + 1} / {totalPages}";
                }
            }
        }

        private void OpenEpisodeSelectModal()
        {
            int cleared = GetMaxClearedEpisode();
            for (int i = 0; i < _episodeCards.Count; i++)
            {
                EpisodeCardEntry entry = _episodeCards[i];
                bool unlocked = entry.requiredClearedEpisode <= 0 || cleared >= entry.requiredClearedEpisode;
                if (entry.lockedMask != null) entry.lockedMask.SetActive(!unlocked);
                if (entry.statusBadge != null)
                {
                    if (entry.requiredClearedEpisode <= 0)
                    {
                        entry.statusBadge.text = "🔓 解放中（いつでも復習可能）";
                        entry.statusBadge.color = new Color(0.35f, 0.95f, 0.45f);
                    }
                    else
                    {
                        entry.statusBadge.text = unlocked
                            ? "🔓 解放済み（いつでも復習可能）"
                            : $"🔒 未解放（第{entry.requiredClearedEpisode}話クリアで解放！）";
                        entry.statusBadge.color = unlocked
                            ? new Color(0.35f, 0.95f, 0.45f)
                            : new Color(0.95f, 0.55f, 0.45f);
                    }
                }
                if (entry.playBtn != null) entry.playBtn.interactable = unlocked;
                if (entry.courtBtn != null) entry.courtBtn.interactable = unlocked;
            }

            int totalPages = Mathf.Max(1, (_episodeCards.Count + EpisodesPerPage - 1) / EpisodesPerPage);
            _episodeSelectPage = Mathf.Clamp((_currentEpisodeNumber - 1) / EpisodesPerPage, 0, totalPages - 1);
            RefreshEpisodeSelectPage();

            _episodeSelectModalPanel.SetActive(true);
        }

        private void CloseEpisodeSelectModal()
        {
            _sound.PlayClick();
            if (_episodeSelectModalPanel != null)
            {
                _episodeSelectModalPanel.SetActive(false);
            }
        }

        // =====================================================================
        // 💥 参照画像2 & 4 完全再現！法廷シーン上に直接炸裂するギザギザ爆発吹き出し
        // =====================================================================
        private GameObject BuildCutInOverlay(Transform parent)
        {
            RectTransform overlay = CreatePanel(parent, "CutInOverlay", new Color(0f, 0f, 0f, 0f));
            SetStretch(overlay);
            overlay.GetComponent<Image>().raycastTarget = false;

            RectTransform burstRt = CreatePanel(overlay, "SpikyStarburstImg", Color.white);
            SetAnchor(burstRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(180f, 60f), new Vector2(1060f, 795f));
            _cutInBurstRect = burstRt;
            _cutInBurstImage = burstRt.GetComponent<Image>();
            _cutInBurstImage.preserveAspect = true;
            _cutInBurstImage.raycastTarget = false;

            overlay.gameObject.SetActive(false);
            return overlay.gameObject;
        }

        // =====================================================================
        // フェーズ切り替え＆ゲーム進行ロジック
        // =====================================================================
        private void StopAllEffectCoroutines()
        {
            if (_opEyelidCoroutine != null)
            {
                StopCoroutine(_opEyelidCoroutine);
                _opEyelidCoroutine = null;
            }
            if (_flashShakeCoroutine != null)
            {
                StopCoroutine(_flashShakeCoroutine);
                _flashShakeCoroutine = null;
            }
            if (_cutInCoroutine != null)
            {
                StopCoroutine(_cutInCoroutine);
                _cutInCoroutine = null;
            }
            if (_typingCoroutine != null)
            {
                StopCoroutine(_typingCoroutine);
                _typingCoroutine = null;
            }
            _isPlayingCutIn = false;
            _isTypingText = false;
            _skipCurrentTyping = false;
            _isShowingFinalChoice = false;

            if (_opTopEyelidBar != null) _opTopEyelidBar.sizeDelta = Vector2.zero;
            if (_opBottomEyelidBar != null) _opBottomEyelidBar.sizeDelta = Vector2.zero;
            if (_flashOverlay != null) _flashOverlay.color = new Color(1f, 1f, 1f, 0f);
            if (_shakeContainer != null) _shakeContainer.anchoredPosition = Vector2.zero;
            if (_cutInOverlayPanel != null) _cutInOverlayPanel.SetActive(false);
            if (_courtChoicePanel != null) _courtChoicePanel.SetActive(false);
        }

        private void TriggerEyelids(float targetHeight, float duration)
        {
            if (_opEyelidCoroutine != null) StopCoroutine(_opEyelidCoroutine);
            _opEyelidCoroutine = StartCoroutine(AnimateEyelidsRoutine(targetHeight, duration));
        }

        private void TriggerFlashAndShake(float duration, float magnitude)
        {
            if (_flashShakeCoroutine != null) StopCoroutine(_flashShakeCoroutine);
            _flashShakeCoroutine = StartCoroutine(FlashAndShakeRoutine(duration, magnitude));
        }

        public void SwitchPhase(GamePhase nextPhase)
        {
            StopAllEffectCoroutines();

            currentPhase = nextPhase;
            _titlePanel.SetActive(nextPhase == GamePhase.Title);
            _openingPanel.SetActive(nextPhase == GamePhase.Opening);
            _investigationPanel.SetActive(nextPhase == GamePhase.Investigation);
            _courtPanel.SetActive(nextPhase == GamePhase.Court);
            _endingPanel.SetActive(nextPhase == GamePhase.Ending);
            _evidenceModalPanel.SetActive(false);
            _cutInOverlayPanel.SetActive(false);

            switch (nextPhase)
            {
                case GamePhase.Title:
                    _sound.PlayBgm(RetroSoundPlayer.BgmTrack.Title);
                    break;
                case GamePhase.Opening:
                    _sound.PlayBgm(RetroSoundPlayer.BgmTrack.Opening);
                    break;
                case GamePhase.Investigation:
                    _sound.PlayBgm(RetroSoundPlayer.BgmTrack.Investigation);
                    break;
                case GamePhase.Court:
                    _sound.PlayBgm(RetroSoundPlayer.BgmTrack.CrossExamination);
                    break;
                case GamePhase.Ending:
                    _sound.PlayBgm(RetroSoundPlayer.BgmTrack.Ending);
                    MarkEpisodeCleared(_currentEpisodeNumber);
                    if (_endingHeaderText != null && _currentEpisodeData != null)
                        _endingHeaderText.text = _currentEpisodeData.endingHeader;
                    if (_endingSummarySheetText != null && _currentEpisodeData != null)
                    {
                        _endingSummarySheetText.text = _currentEpisodeData.endingSummaryContent;
                        RefreshEndingSummaryScrollContent();
                    }
                    if (_endingNextEraBtn != null)
                    {
                        if (_currentEpisodeNumber == 1)
                        {
                            _endingNextEraBtn.gameObject.SetActive(true);
                            Text btnTxt = _endingNextEraBtn.GetComponentInChildren<Text>();
                            if (btnTxt != null) btnTxt.text = "⚡ 次の時代へタイムスリップ！（第2話・奈良時代へ）";
                            _endingNextEraBtn.onClick.RemoveAllListeners();
                            _endingNextEraBtn.onClick.AddListener(() =>
                            {
                                _sound.PlayClick();
                                StartNewGameEpisode(2);
                            });
                        }
                        else if (_currentEpisodeNumber == 2)
                        {
                            _endingNextEraBtn.gameObject.SetActive(true);
                            Text btnTxt = _endingNextEraBtn.GetComponentInChildren<Text>();
                            if (btnTxt != null) btnTxt.text = "⚡ 次の時代へタイムスリップ！（第3話・平安時代へ）";
                            _endingNextEraBtn.onClick.RemoveAllListeners();
                            _endingNextEraBtn.onClick.AddListener(() =>
                            {
                                _sound.PlayClick();
                                StartNewGameEpisode(3);
                            });
                        }
                        else if (_currentEpisodeNumber == 3)
                        {
                            _endingNextEraBtn.gameObject.SetActive(true);
                            Text btnTxt = _endingNextEraBtn.GetComponentInChildren<Text>();
                            if (btnTxt != null) btnTxt.text = "⚡ 次の時代へタイムスリップ！（第4話・鎌倉時代へ）";
                            _endingNextEraBtn.onClick.RemoveAllListeners();
                            _endingNextEraBtn.onClick.AddListener(() =>
                            {
                                _sound.PlayClick();
                                StartNewGameEpisode(4);
                            });
                        }
                        else
                        {
                            _endingNextEraBtn.gameObject.SetActive(true);
                            Text btnTxt = _endingNextEraBtn.GetComponentInChildren<Text>();
                            if (btnTxt != null) btnTxt.text = "🎉 全4時代クリア！おめでとう！";
                            _endingNextEraBtn.onClick.RemoveAllListeners();
                            _endingNextEraBtn.onClick.AddListener(() =>
                            {
                                _sound.PlayClick();
                                SwitchPhase(GamePhase.Title);
                            });
                        }
                    }
                    break;
            }
        }

        private void StartNewGameFull()
        {
            StartNewGameEpisode(1);
        }

        public void StartNewGameEpisode(int epNum)
        {
            LoadEpisode(epNum);
            SwitchPhase(GamePhase.Opening);
            if (_opCoroutine != null) StopCoroutine(_opCoroutine);
            if (_opBgMotionCoroutine != null) StopCoroutine(_opBgMotionCoroutine);
            _opBgMotionCoroutine = StartCoroutine(AnimateOpeningBgCameraRoutine());
            _opCoroutine = StartCoroutine(PlayOpeningMovieRoutine());
        }

        private void StartCourtDirectly()
        {
            LoadEpisode(1);
            UnlockAllEvidences();
            StartCourtMode();
        }

        private void UnlockAllEvidences()
        {
            foreach (var ev in _allEvidences)
            {
                _collectedEvidenceIds.Add(ev.id);
            }
        }

        // =====================================================================
        // 🎬 アニメ調オープニング演出
        //    Scene 1: 現代の中学校・歴史教室で授業中にうとうと居眠り…💤
        //    Scene 2: まぶたが閉じ、光り輝く古文書とともに時空の渦へタイムスリップ！
        //    Scene 3: 目を覚ますと1400年前の『飛鳥時代（西暦604年）』！ミオと合流し飛鳥時代へ突入！
        // =====================================================================
        private IEnumerator AnimateOpeningBgCameraRoutine()
        {
            float t = 0f;
            while (currentPhase == GamePhase.Opening)
            {
                t += Time.deltaTime;
                if (_opIlluRect != null)
                {
                    float scale = 1.03f + Mathf.Sin(t * 0.45f) * 0.03f;
                    float panX = Mathf.Sin(t * 0.30f) * 28f;
                    float panY = Mathf.Cos(t * 0.25f) * 14f;
                    _opIlluRect.localScale = new Vector3(scale, scale, 1f);
                    _opIlluRect.anchoredPosition = new Vector2(panX, panY);
                }
                yield return null;
            }
        }

        private IEnumerator PlayOpeningCutRoutine(string speaker, string text, float autoWaitSeconds = 3.8f)
        {
            _opSpeakerText.text = FormatShortSpeakerName(speaker);
            _opAdvanceRequested = false;

            CharacterEmotion emotion = DetectEmotionFromText(speaker, text);
            string cleanText = StripEmotionTags(text);

            if (_opCharacterImage != null)
            {
                Sprite sp = null;
                if (speaker.Contains("レイ") || speaker.Contains("史堂"))
                {
                    sp = GetReiSprite(emotion);
                }
                else if (speaker.Contains("ミオ") || speaker.Contains("古文"))
                {
                    sp = GetMioSprite(emotion);
                }
                else if (speaker.Contains("清少納言"))
                {
                    sp = GetSeishonagonSprite(emotion);
                }
                else if (speaker.Contains("晴明"))
                {
                    sp = GetSeimeiSprite(emotion);
                }
                else if (speaker.Contains("義経") || speaker.Contains("政子") || speaker.Contains("後鳥羽") || speaker.Contains("運慶") || speaker.Contains("親鸞") || speaker.Contains("日蓮") || speaker.Contains("時宗"))
                {
                    sp = GetEpisode4GuestSprite(speaker, emotion);
                }
                else if (speaker.Contains("頼朝") || speaker.Contains("道長") || speaker.Contains("仲麻呂") || speaker.Contains("藤原") || speaker.Contains("馬子") || speaker.Contains("蘇我"))
                {
                    sp = GetWitnessSprite(emotion);
                }

                if (sp != null)
                {
                    _opCharacterImage.sprite = sp;
                    _opCharacterImage.gameObject.SetActive(true);
                }
            }

            if (_typingCoroutine != null) StopCoroutine(_typingCoroutine);
            yield return TypeTextRoutine(_opBodyText, cleanText);

            float timer = 0f;
            while (!_opAdvanceRequested && timer < autoWaitSeconds)
            {
                timer += Time.deltaTime;
                yield return null;
            }
            _opAdvanceRequested = false;
        }

        private IEnumerator AnimateEyelidsRoutine(float targetHeight, float duration)
        {
            float startH = _opTopEyelidBar.sizeDelta.y;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float h = Mathf.SmoothStep(startH, targetHeight, elapsed / duration);
                _opTopEyelidBar.sizeDelta = new Vector2(0f, h);
                _opBottomEyelidBar.sizeDelta = new Vector2(0f, h);
                yield return null;
            }
            _opTopEyelidBar.sizeDelta = new Vector2(0f, targetHeight);
            _opBottomEyelidBar.sizeDelta = new Vector2(0f, targetHeight);
        }

        private IEnumerator PlayOpeningMovieRoutine()
        {
            if (_currentEpisodeNumber == 2)
            {
                yield return PlayOpeningMovieEpisode2Routine();
                yield break;
            }
            if (_currentEpisodeNumber == 3)
            {
                yield return PlayOpeningMovieEpisode3Routine();
                yield break;
            }
            if (_currentEpisodeNumber == 4)
            {
                yield return PlayOpeningMovieEpisode4Routine();
                yield break;
            }
            Sprite classroomSp = LoadIllustrationSprite("bg_op_classroom");
            Sprite timewarpSp = LoadIllustrationSprite("bg_op_timewarp");
            Sprite mioNormalSp = GetMioSprite(CharacterEmotion.Normal);
            Sprite mioSmileSp = GetMioSprite(CharacterEmotion.Smile);
            Sprite mioShockedSp = GetMioSprite(CharacterEmotion.Shocked);
            Sprite reiNormalSp = GetReiSprite(CharacterEmotion.Normal);
            Sprite reiSmileSp = GetReiSprite(CharacterEmotion.Smile);
            Sprite reiSweatSp = GetReiSprite(CharacterEmotion.Sweat);
            Sprite reiPointSp = GetReiSprite(CharacterEmotion.Pointing);
            Sprite umakoLaughSp = GetWitnessSprite(CharacterEmotion.Laugh);
            Sprite asukaSp = LoadIllustrationSprite("loc_asuka_palace");
            Sprite portSp = LoadIllustrationSprite("loc_naniwa_port");
            Sprite horyujiSp = LoadIllustrationSprite("loc_horyuji");
            Sprite itabukiSp = LoadIllustrationSprite("loc_itabuki");

            _opEpisodeTitleBanner.SetActive(false);
            _opTopEyelidBar.sizeDelta = new Vector2(0f, 36f);
            _opBottomEyelidBar.sizeDelta = new Vector2(0f, 36f);
            _opCharacterImage.gameObject.SetActive(true);
            _opCharacterImage.color = Color.white;
            _opCharRect.anchoredPosition = new Vector2(0f, 460f);
            _opCharRect.localRotation = Quaternion.identity;

            // -----------------------------------------------------------------
            // 【Scene 1】現代・中学校の歴史教室（ポカポカ陽気の授業中〜居眠り）
            // -----------------------------------------------------------------
            if (classroomSp != null) _opIllustrationImage.sprite = classroomSp;
            else if (asukaSp != null) _opIllustrationImage.sprite = asukaSp;
            _opIllustrationImage.color = Color.white;
            if (reiSmileSp != null) _opCharacterImage.sprite = reiSmileSp;

            _opEraYearText.text = "📍 現代（西暦2026年） 中学校・歴史教室";
            _opVisualArtText.text = "日本史の授業：『飛鳥時代（聖徳太子・遣隋使・大化の改新）』";

            yield return PlayOpeningCutRoutine(
                "レイ",
                "僕の名前は史堂 レイ！\n証拠や史料から真実を突き止めるのが大好きな中学生だ。"
            );

            // だんだん眠くなってまぶたが少し重くなる演出
            TriggerEyelids(175f, 1.1f);
            _opVisualArtText.text = "窓から差し込むポカポカ陽気……だんだんまぶたが重くなっていく……";
            _opCharRect.localRotation = Quaternion.Euler(0f, 0f, -3.5f);
            _opCharRect.anchoredPosition = new Vector2(0f, 430f);
            if (reiNormalSp != null) _opCharacterImage.sprite = reiNormalSp;

            yield return PlayOpeningCutRoutine(
                "レイ",
                "今は日本史の授業中。黒板には『飛鳥時代・聖徳太子・大化の改新』かぁ……\nふわぁぁ……なんだか猛烈に眠くなってきたぞ……"
            );

            // 机に突っ伏して居眠り＆まぶたが完全に閉じる演出
            _opVisualArtText.text = "机の上でうとうと居眠り中……💤";
            _opCharRect.localRotation = Quaternion.Euler(0f, 0f, -8f);
            _opCharRect.anchoredPosition = new Vector2(0f, 380f);
            if (reiSweatSp != null) _opCharacterImage.sprite = reiSweatSp;
            TriggerEyelids(560f, 1.5f);

            yield return PlayOpeningCutRoutine(
                "レイ",
                "うとうと……あれ？ 机の上の日本史の資料集が\n急にまばゆい黄金色の光を放ち始めたような……スヤァ……💤",
                3.2f
            );

            // -----------------------------------------------------------------
            // 【Scene 2】まばゆい光と時空の渦（タイムスリップ演出！）
            // -----------------------------------------------------------------
            _sound.PlayEvidenceGet();
            TriggerFlashAndShake(0.45f, 20f);
            if (timewarpSp != null) _opIllustrationImage.sprite = timewarpSp;
            _opCharacterImage.gameObject.SetActive(false);
            _opCharRect.localRotation = Quaternion.identity;
            _opCharRect.anchoredPosition = new Vector2(0f, 460f);

            // 時空の渦のなかで一度ハッと目を開ける
            yield return AnimateEyelidsRoutine(90f, 0.55f);

            string[] eras = new string[]
            {
                "🌀 西暦 2026年（令和・現代の教室）",
                "🌀 西暦 1868年（明治維新）",
                "🌀 西暦 1603年（江戸幕府成立）",
                "🌀 西暦 1185年（鎌倉幕府）",
                "🌀 西暦 794年（平安京）",
                "🌀 西暦 710年（平城京）",
                "⚡ 西暦 604年（飛鳥時代・推古天皇の世）"
            };

            for (int i = 0; i < eras.Length; i++)
            {
                _sound.PlayWarpTick();
                _opEraYearText.text = eras[i];
                _opVisualArtText.text = (i < eras.Length - 1)
                    ? "まばゆい光の渦に包まれ、時代がどんどん遡っていく……！！"
                    : "時空ゲートが1400年前の『飛鳥時代』へ到達！！";
                yield return new WaitForSeconds(0.24f);
            }

            // タイムスリップ中にミオのショック声！
            if (mioShockedSp != null) _opCharacterImage.sprite = mioShockedSp;
            _opCharacterImage.gameObject.SetActive(true);
            yield return PlayOpeningCutRoutine(
                "？？？",
                "――レイくん！ 起きて、レイくん！！\n大変よ、私たちがいた教室が時空の渦に飲み込まれていくわ！？",
                3.0f
            );
            _opCharacterImage.gameObject.SetActive(false);

            // まぶたが一度閉じてホワイトアウト
            yield return AnimateEyelidsRoutine(560f, 0.35f);

            // -----------------------------------------------------------------
            // 【Scene 3】目を覚ますと、そこは1400年前の『飛鳥時代』！
            // -----------------------------------------------------------------
            if (asukaSp != null) _opIllustrationImage.sprite = asukaSp;
            _opCharacterImage.gameObject.SetActive(true);
            if (reiSweatSp != null) _opCharacterImage.sprite = reiSweatSp;

            _opEraYearText.text = "📍 西暦604年・飛鳥の都（推古天皇の朝廷前）";
            _opVisualArtText.text = "教室で居眠りしていたはずが……目を覚ますと1400年前の飛鳥時代！？";

            // アニメの「ハッと目を覚ます（まぶたをパチパチ開ける）」演出
            yield return AnimateEyelidsRoutine(260f, 0.35f);
            yield return AnimateEyelidsRoutine(420f, 0.20f);
            TriggerFlashAndShake(0.30f, 14f);
            yield return AnimateEyelidsRoutine(0f, 0.45f);

            yield return PlayOpeningCutRoutine(
                "レイ",
                "……ん？ ……あれっ！？ 教室の机じゃないぞ！？\n朱色の宮殿に、紫や青の冠をかぶった役人たち……ここはいったいどこだ！？"
            );

            // 助手・古文ミオが笑顔で駆け寄る！
            if (mioSmileSp != null) _opCharacterImage.sprite = mioSmileSp;
            _sound.PlayClick();
            _opVisualArtText.text = "古文歴史研究部のパートナー・古文ミオが駆け寄ってくる！";

            yield return PlayOpeningCutRoutine(
                "ミオ",
                "レイくん、やっと目が覚めたのね！！\n信じられないかもしれないけど、ここは大昔の日本――『飛鳥時代』の都よ！"
            );

            // 蘇我馬子が出現し、飛鳥時代の歴史改ざんを高笑い宣言！
            _sound.PlayDamage();
            TriggerFlashAndShake(0.45f, 24f);
            if (itabukiSp != null) _opIllustrationImage.sprite = itabukiSp;
            if (umakoLaughSp != null) _opCharacterImage.sprite = umakoLaughSp;
            _opEraYearText.text = "⚠️ 歴史改ざん警報：飛鳥時代（593年〜645年）";
            _opVisualArtText.text = "飛鳥の大豪族・蘇我馬子が歴史を都合よく書き換えている！";

            yield return PlayOpeningCutRoutine(
                "馬子",
                "フハハハハ！聖徳太子の政治も、遣隋使も、645年の大化の改新も……\n飛鳥時代の歴史はすべて、この蘇我 馬子の一族の栄光に書き換えてくれるわ！"
            );

            // 飛鳥時代の舞台モンタージュ（難波津 ➔ 法隆寺 ➔ 飛鳥の朝廷）＋アニメ第1話タイトル表示！
            if (portSp != null) _opIllustrationImage.sprite = portSp;
            yield return new WaitForSeconds(0.28f);
            if (horyujiSp != null) _opIllustrationImage.sprite = horyujiSp;
            yield return new WaitForSeconds(0.28f);
            if (asukaSp != null) _opIllustrationImage.sprite = asukaSp;

            if (reiPointSp != null) _opCharacterImage.sprite = reiPointSp;
            _sound.PlayEvidenceGet();
            _opEraYearText.text = "📍 西暦604年・飛鳥の朝廷（推古天皇の宮）";
            _opVisualArtText.text = "まずは飛鳥の都を調査して『正しい歴史史料』を集めよう！";
            if (_opEpisodeTitleText != null) _opEpisodeTitleText.text = "🎬 第1話：逆転の飛鳥時代 〜聖徳太子から大化の改新へ〜";
            _opEpisodeTitleBanner.SetActive(true);

            yield return PlayOpeningCutRoutine(
                "レイ",
                "そんなデタラメな歴史改ざんは絶対に許さない！\nミオ、飛鳥の時代を調査して『歴史史料』を集め、法廷で馬子のウソを論破しよう！",
                4.2f
            );

            _opEpisodeTitleBanner.SetActive(false);
            FinishOpeningAndStartInvestigation();
        }

        private IEnumerator PlayOpeningMovieEpisode2Routine()
        {
            Sprite timewarpSp = LoadIllustrationSprite("bg_op_timewarp");
            Sprite palaceSp = LoadIllustrationSprite("loc_asuka_palace");
            Sprite daibutsuSiteSp = LoadIllustrationSprite("loc_horyuji");
            Sprite mioNormalSp = GetMioSprite(CharacterEmotion.Normal);
            Sprite mioSmileSp = GetMioSprite(CharacterEmotion.Smile);
            Sprite mioShockedSp = GetMioSprite(CharacterEmotion.Shocked);
            Sprite reiNormalSp = GetReiSprite(CharacterEmotion.Normal);
            Sprite reiSmileSp = GetReiSprite(CharacterEmotion.Smile);
            Sprite reiSweatSp = GetReiSprite(CharacterEmotion.Sweat);
            Sprite reiPointSp = GetReiSprite(CharacterEmotion.Pointing);
            Sprite nakamaroLaughSp = GetWitnessSprite(CharacterEmotion.Laugh);

            _opEpisodeTitleBanner.SetActive(false);
            _opTopEyelidBar.sizeDelta = new Vector2(0f, 36f);
            _opBottomEyelidBar.sizeDelta = new Vector2(0f, 36f);
            _opCharacterImage.gameObject.SetActive(true);
            _opCharacterImage.color = Color.white;
            _opCharRect.anchoredPosition = new Vector2(0f, 460f);
            _opCharRect.localRotation = Quaternion.identity;

            // Scene 1: 飛鳥時代から奈良時代へのタイムワープ
            if (timewarpSp != null) _opIllustrationImage.sprite = timewarpSp;
            _opIllustrationImage.color = Color.white;
            if (reiSweatSp != null) _opCharacterImage.sprite = reiSweatSp;
            _sound.PlayDamage();
            _opEraYearText.text = "🌀 時空の裂け目（タイムワープ発動！）";
            _opVisualArtText.text = "飛鳥時代を救った瞬間、歴史の古文書が再び激しく発光！新たな時代へ加速する！";

            yield return PlayOpeningCutRoutine(
                "レイ",
                "うわぁぁっ！？飛鳥時代の歴史を正したと思ったら、また古文書が光りだしたぞ！\n時空の渦に吸い込まれていく……！！"
            );

            if (mioShockedSp != null) _opCharacterImage.sprite = mioShockedSp;
            yield return PlayOpeningCutRoutine(
                "ミオ",
                "レイくん、しっかり掴まって！\n歴史の改ざんは飛鳥だけじゃなかったんだ……！次の時代へタイムスリップするよ〜っ！"
            );

            // Scene 2: 平城京到着（710年）
            TriggerFlashAndShake(0.4f, 15f);
            if (palaceSp != null) _opIllustrationImage.sprite = palaceSp;
            if (mioSmileSp != null) _opCharacterImage.sprite = mioSmileSp;
            _sound.PlayClearFanfare();
            _opEraYearText.text = "📍 西暦710年 新都・平城京（朱雀大路）";
            _opVisualArtText.text = "元明天皇が唐の長安を手本に造営した壮大な条坊制の都！東西に市が栄えている！";

            yield return PlayOpeningCutRoutine(
                "ミオ",
                "着いたよ！ここは西暦710年、元明天皇によって造営された新都【平城京（へいじょうきょう）】！\n唐の長安を手本にした碁盤の目の大都市だよ！"
            );

            if (reiSmileSp != null) _opCharacterImage.sprite = reiSmileSp;
            yield return PlayOpeningCutRoutine(
                "レイ",
                "すごい……！朱雀大路が真っ直ぐ伸びて、市では【和同開珎】でお買い物をしている！\n【大宝律令（701年）】で国のかたちも整った時代だね！"
            );

            // Scene 3: 東大寺大仏殿と藤原仲麻呂の陰謀（743年）
            if (daibutsuSiteSp != null) _opIllustrationImage.sprite = daibutsuSiteSp;
            if (nakamaroLaughSp != null) _opCharacterImage.sprite = nakamaroLaughSp;
            _sound.PlayDamage();
            _opEraYearText.text = "📍 西暦743年 東大寺・大仏殿建立現場";
            _opVisualArtText.text = "聖武天皇が発注した盧舎那大仏の建設現場。しかし権勢貴族・藤原仲麻呂が暗躍…！";

            yield return PlayOpeningCutRoutine(
                "仲麻呂",
                "フハハハハ！怪僧・行基め！農民を唆して朝廷の税（租・庸・調）を拒否させ、大仏の資材を着服した罪で捕縛してやる！\n墾田永年私財法も大仏の金銅も、すべて我が藤原氏のものよ！"
            );

            if (mioShockedSp != null) _opCharacterImage.sprite = mioShockedSp;
            yield return PlayOpeningCutRoutine(
                "ミオ",
                "そんなのデタラメです！行基先生は民衆のためにため池や橋を造り、大仏建立に協力している仏教の指導者なのに……！"
            );

            // Scene 4: レイの反撃宣言
            if (reiPointSp != null) _opCharacterImage.sprite = reiPointSp;
            _sound.PlayEvidenceGet();
            _opEraYearText.text = "📍 西暦743年 奈良時代（平城京・天平文化）";
            _opVisualArtText.text = "平城京・東大寺・農村・唐招提寺を調査して、仲麻呂の野望を法廷で打ち砕け！";
            if (_opEpisodeTitleText != null) _opEpisodeTitleText.text = "🎬 第2話：咲くやこの花、逆転の奈良時代 〜平城京と大仏建立の真実〜";
            _opEpisodeTitleBanner.SetActive(true);

            yield return PlayOpeningCutRoutine(
                "レイ",
                "藤原仲麻呂……その横暴な言いがかり、法廷で必ず論破してみせる！\nミオ、奈良時代を調査して【大宝律令】【和同開珎】【租庸調】【墾田永年私財法】の真実の史料を集めよう！",
                4.2f
            );

            _opEpisodeTitleBanner.SetActive(false);
            FinishOpeningAndStartInvestigation();
        }

        private IEnumerator PlayOpeningMovieEpisode3Routine()
        {
            Sprite timewarpSp = LoadIllustrationSprite("bg_op_timewarp");
            Sprite heianPalaceSp = LoadIllustrationSpriteWithFallback("loc_heian_palace");
            Sprite byodoinSp = LoadIllustrationSpriteWithFallback("loc_byodoin");
            Sprite mioSmileSp = GetMioSprite(CharacterEmotion.Smile);
            Sprite mioShockedSp = GetMioSprite(CharacterEmotion.Shocked);
            Sprite reiSmileSp = GetReiSprite(CharacterEmotion.Smile);
            Sprite reiSweatSp = GetReiSprite(CharacterEmotion.Sweat);
            Sprite reiPointSp = GetReiSprite(CharacterEmotion.Pointing);
            Sprite michinagaLaughSp = GetWitnessSprite(CharacterEmotion.Laugh);

            _opEpisodeTitleBanner.SetActive(false);
            _opTopEyelidBar.sizeDelta = new Vector2(0f, 36f);
            _opBottomEyelidBar.sizeDelta = new Vector2(0f, 36f);
            _opCharacterImage.gameObject.SetActive(true);
            _opCharacterImage.color = Color.white;
            _opCharRect.anchoredPosition = new Vector2(0f, 460f);
            _opCharRect.localRotation = Quaternion.identity;

            // Scene 1: 奈良時代から満月の平安京へタイムワープ
            if (timewarpSp != null) _opIllustrationImage.sprite = timewarpSp;
            _opIllustrationImage.color = Color.white;
            if (reiSweatSp != null) _opCharacterImage.sprite = reiSweatSp;
            _sound.PlayDamage();
            _opEraYearText.text = "🌀 時空の裂け目（新たな時代へタイムワープ！）";
            _opVisualArtText.text = "奈良時代の真実を取り戻した直後、古文書が銀色の月光を放ち再び時空が歪む！";

            yield return PlayOpeningCutRoutine(
                "レイ",
                "うわぁっ！？平城京の歴史を守ったばかりなのに、古文書が満月みたいに光りだしたぞ！\nまた次の時代へタイムスリップする……！！"
            );

            if (mioShockedSp != null) _opCharacterImage.sprite = mioShockedSp;
            yield return PlayOpeningCutRoutine(
                "ミオ",
                "レイくん、しっかり掴まって！ 西暦794年、あの『鳴くよウグイス平安京』の時代――平安時代で大きな歴史改ざんが起きているみたい！"
            );

            // Scene 2: 満月の平安京・土御門殿に到着
            TriggerFlashAndShake(0.4f, 15f);
            if (heianPalaceSp != null) _opIllustrationImage.sprite = heianPalaceSp;
            if (mioSmileSp != null) _opCharacterImage.sprite = mioSmileSp;
            _sound.PlayClearFanfare();
            _opEraYearText.text = "🌙 西暦1008年頃 平安京・土御門殿（寝殿造）";
            _opVisualArtText.text = "満月が池に映る雅やかな寝殿造の邸宅。かな文字の文学や国風文化が花開く都！";

            yield return PlayOpeningCutRoutine(
                "ミオ",
                "着いたよ！ここは西暦794年に桓武天皇が遷都した【平安京】！ そして目の前の豪華な寝殿造は、藤原道長の屋敷・土御門殿よ！"
            );

            if (reiSmileSp != null) _opCharacterImage.sprite = reiSmileSp;
            yield return PlayOpeningCutRoutine(
                "レイ",
                "すごい……！池に満月が映って幻想的だ！ 紫式部の『源氏物語』や清少納言の『枕草子』みたいな【国風文化】が栄えた時代だね！"
            );

            // Scene 3: 藤原道長の出現＆「偽書」差し押さえ宣言
            TriggerFlashAndShake(0.45f, 22f);
            if (michinagaLaughSp != null) _opCharacterImage.sprite = michinagaLaughSp;
            _sound.PlayDamage();
            _opEraYearText.text = "⚠️ 歴史改ざん警報：平安時代（794年〜1086年頃）";
            _opVisualArtText.text = "平安の最高権力者・藤原道長が、かな文字の文学と道真の文書を「偽書」と断罪！";

            yield return PlayOpeningCutRoutine(
                "道長",
                "フフ…この世をば我が世とぞ思ふ望月の、欠けたることもなしと思へば――。紫式部の『源氏物語』も菅原道真の文書も、すべて『偽書』としてこの藤原道長が差し押さえる！"
            );

            yield return PlayOpeningCutRoutine(
                "道長",
                "平安の文化も政も、すべて唐の真似と我ら藤原の永遠の摂関政治あってこそ。歴史は我が望月のごとく、永遠に書き換えさせぬぞ！"
            );

            if (mioShockedSp != null) _opCharacterImage.sprite = mioShockedSp;
            yield return PlayOpeningCutRoutine(
                "ミオ",
                "ええっ！？そんなのひどい！ 894年に菅原道真が遣唐使の停止を進言して、かな文字の『源氏物語』や『枕草子』が生まれたのに……偽書だなんて大嘘よ！"
            );

            // Scene 4: 舞台モンタージュ＆レイの反撃宣言＋アイキャッチバナー
            if (byodoinSp != null) _opIllustrationImage.sprite = byodoinSp;
            yield return new WaitForSeconds(0.28f);
            if (heianPalaceSp != null) _opIllustrationImage.sprite = heianPalaceSp;

            if (reiPointSp != null) _opCharacterImage.sprite = reiPointSp;
            _sound.PlayEvidenceGet();
            _opEraYearText.text = "📍 平安時代（平安京・土御門殿・平等院鳳凰堂・地方の荘園）";
            _opVisualArtText.text = "平安の都から宇治・地方の荘園まで調査して、摂関政治と国風文化の真実を集めよう！";
            if (_opEpisodeTitleText != null) _opEpisodeTitleText.text = "🎬 第3話：望月の夜、逆転の平安時代 〜摂関政治の謎と国風文化〜";
            _opEpisodeTitleBanner.SetActive(true);

            yield return PlayOpeningCutRoutine(
                "レイ",
                "その【望月のウソ】、法廷で暴いてみせる！\nミオ、平安京・土御門殿・平等院鳳凰堂・地方の荘園を調査して、道長の歴史改ざんを論破する史料を集めよう！",
                4.2f
            );

            _opEpisodeTitleBanner.SetActive(false);
            FinishOpeningAndStartInvestigation();
        }

        private IEnumerator PlayOpeningMovieEpisode4Routine()
        {
            Sprite timewarpSp = LoadIllustrationSprite("bg_op_timewarp");
            Sprite kamakuraShrineSp = LoadIllustrationSpriteWithFallback("loc_kamakura_shrine");
            Sprite hakataGenkoSp = LoadIllustrationSpriteWithFallback("loc_hakata_genko");
            Sprite mioSmileSp = GetMioSprite(CharacterEmotion.Smile);
            Sprite mioShockedSp = GetMioSprite(CharacterEmotion.Shocked);
            Sprite reiSmileSp = GetReiSprite(CharacterEmotion.Smile);
            Sprite reiSweatSp = GetReiSprite(CharacterEmotion.Sweat);
            Sprite reiPointSp = GetReiSprite(CharacterEmotion.Pointing);
            Sprite yoritomoLaughSp = GetWitnessSprite(CharacterEmotion.Laugh);

            _opEpisodeTitleBanner.SetActive(false);
            _opTopEyelidBar.sizeDelta = new Vector2(0f, 36f);
            _opBottomEyelidBar.sizeDelta = new Vector2(0f, 36f);
            _opCharacterImage.gameObject.SetActive(true);
            _opCharacterImage.color = Color.white;
            _opCharRect.anchoredPosition = new Vector2(0f, 460f);
            _opCharRect.localRotation = Quaternion.identity;

            if (timewarpSp != null) _opIllustrationImage.sprite = timewarpSp;
            _opIllustrationImage.color = Color.white;
            if (reiSweatSp != null) _opCharacterImage.sprite = reiSweatSp;
            _sound.PlayDamage();
            _opEraYearText.text = "🌀 時空の裂け目（新たな時代へタイムワープ！）";
            _opVisualArtText.text = "平安時代の真実を守った直後、古文書が刀剣のごとき蒼い光を放ち再び時空が開く！";

            yield return PlayOpeningCutRoutine(
                "レイ",
                "うわぁっ！？平安京の歴史を取り戻したばかりなのに、また古文書が激しく光りだしたぞ！\n今度はどんな時代へ飛ぶんだ……！？"
            );

            if (mioShockedSp != null) _opCharacterImage.sprite = mioShockedSp;
            yield return PlayOpeningCutRoutine(
                "ミオ",
                "レイくん、掴まって！1185年の壇ノ浦の戦い――ついに武士が政治の主役になる『鎌倉時代』で、大きな歴史改ざんが始まっているよ！"
            );

            TriggerFlashAndShake(0.4f, 15f);
            if (kamakuraShrineSp != null) _opIllustrationImage.sprite = kamakuraShrineSp;
            if (mioSmileSp != null) _opCharacterImage.sprite = mioSmileSp;
            _sound.PlayClearFanfare();
            _opEraYearText.text = "⚔️ 西暦1192年 鎌倉・鶴岡八幡宮（武士の都）";
            _opVisualArtText.text = "三方を山に、南を海に囲まれた天然の要害・鎌倉！武士の世が幕を開ける！";

            yield return PlayOpeningCutRoutine(
                "ミオ",
                "着いたよ！ここは源氏が幕府を開いた武士の都・【鎌倉】！1185年に【守護・地頭】が置かれ、1192年に【源頼朝】が【征夷大将軍】になった時代だよ！"
            );

            if (reiSmileSp != null) _opCharacterImage.sprite = reiSmileSp;
            yield return PlayOpeningCutRoutine(
                "レイ",
                "すごい熱気だ！将軍の【御恩】と御家人の【奉公】――【封建制度】で結ばれた武士たちの都なんだね！"
            );

            TriggerFlashAndShake(0.45f, 22f);
            if (yoritomoLaughSp != null) _opCharacterImage.sprite = yoritomoLaughSp;
            _sound.PlayDamage();
            _opEraYearText.text = "⚠️ 歴史改ざん警報：鎌倉時代（1185年〜1333年）";
            _opVisualArtText.text = "初代将軍・源頼朝が「源氏永遠支配と元寇の無傷勝利」へ歴史を書き換え宣言！";

            yield return PlayOpeningCutRoutine(
                "頼朝",
                "フハハハ！この源頼朝が築いた幕府に曇りも衰退もなし！源氏将軍は永遠に続き、元の大軍すら1ミリも傷つかず退けた完璧な歴史に書き換えてくれよう！"
            );

            if (mioShockedSp != null) _opCharacterImage.sprite = mioShockedSp;
            yield return PlayOpeningCutRoutine(
                "ミオ",
                "そんなの嘘ばっかり！源氏は3代で絶えて北条氏の【執権政治】になったし、【元寇】の恩賞不足と【永仁の徳政令】で幕府は崩れていくのに……！"
            );

            if (hakataGenkoSp != null) _opIllustrationImage.sprite = hakataGenkoSp;
            yield return new WaitForSeconds(0.28f);
            if (kamakuraShrineSp != null) _opIllustrationImage.sprite = kamakuraShrineSp;

            if (reiPointSp != null) _opCharacterImage.sprite = reiPointSp;
            _sound.PlayEvidenceGet();
            _opEraYearText.text = "📍 鎌倉時代（鎌倉・京都・東大寺南大門・博多湾）";
            _opVisualArtText.text = "源義経・北条政子・後鳥羽上皇・運慶・親鸞・日蓮・北条時宗から真実を集めよう！";
            if (_opEpisodeTitleText != null) _opEpisodeTitleText.text = "⚔️ 第4話：いざ鎌倉！逆転の鎌倉時代 〜武士の世の誕生と元寇の真実〜";
            _opEpisodeTitleBanner.SetActive(true);

            yield return PlayOpeningCutRoutine(
                "レイ",
                "その都合のいい書き換え、法廷で暴いてみせる！\nミオ、鎌倉から京都・博多湾まで調査して、頼朝さんの矛盾を打ち砕く史料を集めよう！",
                4.2f
            );

            _opEpisodeTitleBanner.SetActive(false);
            FinishOpeningAndStartInvestigation();
        }

        private void FinishOpeningAndStartInvestigation()
        {
            if (_opCoroutine != null)
            {
                StopCoroutine(_opCoroutine);
                _opCoroutine = null;
            }
            if (_opBgMotionCoroutine != null)
            {
                StopCoroutine(_opBgMotionCoroutine);
                _opBgMotionCoroutine = null;
            }
            StopAllEffectCoroutines();
            if (_opEpisodeTitleBanner != null) _opEpisodeTitleBanner.SetActive(false);

            SwitchPhase(GamePhase.Investigation);
            SelectInvestigationLocation(0);
        }

        // =====================================================================
        // 🔍 探偵パート制御
        // =====================================================================
        private void SelectInvestigationLocation(int locationIdx)
        {
            _currentLocationIndex = Mathf.Clamp(locationIdx, 0, _locations.Count - 1);
            LocationData loc = _locations[_currentLocationIndex];

            _invMoveOverlayPanel.SetActive(false);
            _invTalkOverlayPanel.SetActive(false);
            _invHotspotContainer.gameObject.SetActive(true);

            _invLocationTitleText.text = loc.title;

            Sprite locSprite = LoadIllustrationSpriteWithFallback(loc.imageResourceName);
            if (locSprite != null)
            {
                _invFieldBackgroundImage.sprite = locSprite;
                _invFieldBackgroundImage.color = Color.white;
            }

            UpdateInvestigationProgressUI();

            for (int i = 0; i < _locationTabButtons.Count; i++)
            {
                Image btnImg = _locationTabButtons[i].transform.Find("InnerFill")?.GetComponent<Image>();
                if (btnImg != null)
                {
                    btnImg.color = (i == _currentLocationIndex)
                        ? new Color(0.68f, 0.36f, 0.10f, 0.96f)
                        : new Color(0.18f, 0.24f, 0.46f, 0.96f);
                }
            }

            RebuildHotspotButtons();
            StartInvestigationDialogue("ミオ", new string[] { loc.introText }, null);
        }

        /// <summary>
        /// 探偵パートの『調べる』カードが互いに重なったり右側の立ち絵と被ったりしないよう、
        /// 上下に十分な間隔（155px差）をあけて左〜中央エリアへ整列配置する。
        /// </summary>
        private void RebuildHotspotButtons()
        {
            foreach (Transform child in _invHotspotContainer)
            {
                Destroy(child.gameObject);
            }

            LocationData loc = _locations[_currentLocationIndex];
            int spotCount = loc.spots.Count;

            for (int i = 0; i < spotCount; i++)
            {
                InvestigationSpot capturedSpot = loc.spots[i];
                bool isDone = _inspectedSpotIds.Contains(capturedSpot.spotId) ||
                              (!string.IsNullOrEmpty(capturedSpot.rewardEvidenceId) && _collectedEvidenceIds.Contains(capturedSpot.rewardEvidenceId));

                string btnLabel = isDone
                    ? $"✅ {capturedSpot.icon} 【調査済】{capturedSpot.label}"
                    : $"🔍 {capturedSpot.icon} 【調べる】{capturedSpot.label}";
                Color btnColor = isDone
                    ? new Color(0.10f, 0.38f, 0.26f, 0.95f)
                    : new Color(0.78f, 0.26f, 0.08f, 0.96f);

                // カード同士が絶対に重ならず、右側のミオ立ち絵（x >= +330）や下部コマンドバー（y <= -178）とも被らない座標を計算
                Vector2 cardPos;
                Vector2 cardSize = new Vector2(640f, 94f);
                if (spotCount == 1)
                {
                    cardPos = new Vector2(-260f, 150f);
                }
                else if (spotCount == 2)
                {
                    // 1枚目は左上寄り(y=225)、2枚目は中央寄り(y=70)で縦に155px離す
                    float xPos = -310f + (i * 100f);
                    float yPos = 225f - (i * 155f);
                    cardPos = new Vector2(xPos, yPos);
                }
                else
                {
                    // 3個以上でも左〜中央エリア（x右端 <= +60、y下端 >= -100）に綺麗に収める
                    cardSize = new Vector2(640f, 84f);
                    float stepY = Mathf.Min(116f, 360f / Mathf.Max(1, spotCount - 1));
                    float xPos = -310f + (i * 25f);
                    float yPos = 270f - (i * stepY);
                    cardPos = new Vector2(xPos, yPos);
                }

                Button spotBtn = CreateAceCornerButton(_invHotspotContainer, "Spot_" + capturedSpot.spotId, btnLabel, btnColor, cardPos, cardSize, 26);
                spotBtn.onClick.AddListener(() => OnClickInvestigationSpot(capturedSpot));
            }
        }

        private void ToggleTalkMenuOverlay()
        {
            if (_invTalkOverlayPanel.activeSelf)
            {
                _invTalkOverlayPanel.SetActive(false);
                _invHotspotContainer.gameObject.SetActive(true);
                return;
            }

            _invTalkOverlayPanel.SetActive(true);
            _invHotspotContainer.gameObject.SetActive(false);
            foreach (Transform child in _invTalkListContainer)
            {
                Destroy(child.gameObject);
            }

            LocationData loc = _locations[_currentLocationIndex];
            int topicCount = loc.talkTopics.Count;

            RectTransform talkPanelRt = _invTalkOverlayPanel.GetComponent<RectTransform>();
            float panelH = Mathf.Clamp(180f + topicCount * 82f, 370f, 540f);
            if (talkPanelRt != null)
            {
                talkPanelRt.sizeDelta = new Vector2(980f, panelH);
            }

            float topReserved = 76f;
            float bottomReserved = 92f;
            float availH = panelH - topReserved - bottomReserved;
            float spacing = (topicCount <= 3) ? 14f : 10f;
            float btnH = Mathf.Min(66f, (availH - spacing * Mathf.Max(0, topicCount - 1)) / Mathf.Max(1, topicCount));
            btnH = Mathf.Max(46f, btnH);
            float totalH = topicCount * btnH + Mathf.Max(0, topicCount - 1) * spacing;
            float topY = (panelH * 0.5f) - topReserved - ((availH - totalH) * 0.5f) - (btnH * 0.5f);
            int topicFontSize = (btnH >= 60f) ? 28 : 24;

            for (int i = 0; i < topicCount; i++)
            {
                TalkTopic topic = loc.talkTopics[i];
                bool talked = _talkedTopicIds.Contains(topic.topicId);
                string label = (talked ? "☑️ " : "💬 ") + topic.title;
                Color bg = talked ? new Color(0.12f, 0.28f, 0.24f, 0.96f) : new Color(0.16f, 0.42f, 0.32f, 0.96f);

                float yPos = topY - (i * (btnH + spacing));
                Button tBtn = CreateAceCornerButton(_invTalkListContainer, "Topic_" + i, label, bg, new Vector2(0f, yPos), new Vector2(860f, btnH), topicFontSize);
                tBtn.onClick.AddListener(() =>
                {
                    _sound.PlayClick();
                    _talkedTopicIds.Add(topic.topicId);
                    _invTalkOverlayPanel.SetActive(false);
                    _invHotspotContainer.gameObject.SetActive(true);
                    StartInvestigationDialogue("ミオ", topic.dialogueLines, null);
                });
            }

            float closeY = -(panelH * 0.5f) + 46f;
            Button closeTalkBtn = CreateAceCornerButton(_invTalkListContainer, "CloseTalkBtn", "✖ 戻る", new Color(0.32f, 0.16f, 0.20f, 0.96f), new Vector2(0f, closeY), new Vector2(240f, 54f), 26);
            closeTalkBtn.onClick.AddListener(() =>
            {
                _sound.PlayClick();
                _invTalkOverlayPanel.SetActive(false);
                _invHotspotContainer.gameObject.SetActive(true);
            });
        }

        private void OnClickInvestigationSpot(InvestigationSpot spot)
        {
            _invMoveOverlayPanel.SetActive(false);
            _invTalkOverlayPanel.SetActive(false);
            _invHotspotContainer.gameObject.SetActive(true);
            _inspectedSpotIds.Add(spot.spotId);

            List<string> linesToPlay = new List<string>(spot.dialogueLines);

            // 会話の途中で別ボタンを押したり場所移動しても取りこぼさないよう、クリックした瞬間に史料を確実に入手！
            if (!string.IsNullOrEmpty(spot.rewardEvidenceId))
            {
                bool isNew = _collectedEvidenceIds.Add(spot.rewardEvidenceId);
                EvidenceItem item = GetEvidenceById(spot.rewardEvidenceId);
                if (item != null)
                {
                    if (isNew)
                    {
                        _sound.PlayEvidenceGet();
                    }
                    else
                    {
                        _sound.PlayClick();
                    }

                    string msg = isNew
                        ? $"法廷記録：「📁 法廷記録に【{item.iconSymbol} {item.title}】を追加した！（現在 {_collectedEvidenceIds.Count}/{_allEvidences.Count} 種）\n{item.examPoint}」"
                        : $"法廷記録：「📁 【{item.iconSymbol} {item.title}】は登録済みだ。（現在 {_collectedEvidenceIds.Count}/{_allEvidences.Count} 種）\n{item.examPoint}」";
                    linesToPlay.Add(msg);
                }
            }
            else
            {
                _sound.PlayClick();
            }

            UpdateInvestigationProgressUI();
            RebuildHotspotButtons();

            StartInvestigationDialogue(spot.speakerName, linesToPlay.ToArray(), null);
        }

        private void UpdateInvestigationProgressUI()
        {
            int count = _collectedEvidenceIds.Count;
            int total = _allEvidences.Count;
            _invProgressText.text = $"史料 {count}/{total}";

            Text courtBtnTxt = _invGoToCourtButton.GetComponentInChildren<Text>();
            if (count >= total)
            {
                courtBtnTxt.text = "⚖️ 全史料入手！法廷へ";
            }
            else
            {
                courtBtnTxt.text = $"⚖️ 法廷へ ({count}/{total})";
            }
        }

        private void StartInvestigationDialogue(string speaker, string[] lines, Action onComplete)
        {
            _invSpeakerText.text = FormatShortSpeakerName(speaker);
            _invDialogueQueue.Clear();
            foreach (string line in lines)
            {
                _invDialogueQueue.Enqueue(line);
            }
            _onInvDialogueFinished = onComplete;
            ShowNextInvestigationLine();
        }

        private void OnClickNextInvestigationDialogue()
        {
            if (_isTypingText)
            {
                _skipCurrentTyping = true;
                return;
            }
            _sound.PlayClick();
            ShowNextInvestigationLine();
        }

        private void ShowNextInvestigationLine()
        {
            if (_invDialogueQueue.Count > 0)
            {
                string rawLine = _invDialogueQueue.Dequeue();
                string speaker = _invSpeakerText.text;
                string body = rawLine;

                int colonIdx = rawLine.IndexOf("：「");
                if (colonIdx > 0)
                {
                    speaker = rawLine.Substring(0, colonIdx);
                    body = rawLine.Substring(colonIdx + 2);
                    if (body.EndsWith("」"))
                    {
                        body = body.Substring(0, body.Length - 1);
                    }
                }
                _invSpeakerText.text = FormatShortSpeakerName(speaker);

                CharacterEmotion emotion = DetectEmotionFromText(speaker, body);
                body = StripEmotionTags(body);

                if (_invStandingCharImage != null)
                {
                    Sprite sp;
                    if (speaker.Contains("レイ") || speaker.Contains("史堂"))
                    {
                        sp = GetReiSprite(emotion);
                    }
                    else if (speaker.Contains("清少納言"))
                    {
                        sp = GetSeishonagonSprite(emotion);
                    }
                    else if (speaker.Contains("晴明"))
                    {
                        sp = GetSeimeiSprite(emotion);
                    }
                    else if (speaker.Contains("義経") || speaker.Contains("政子") || speaker.Contains("後鳥羽") || speaker.Contains("運慶") || speaker.Contains("親鸞") || speaker.Contains("日蓮") || speaker.Contains("時宗"))
                    {
                        sp = GetEpisode4GuestSprite(speaker, emotion);
                    }
                    else if (speaker.Contains("蘇我") || speaker.Contains("馬子") || speaker.Contains("仲麻呂") || speaker.Contains("道長") || speaker.Contains("頼朝") || (speaker.Contains("藤原") && !speaker.Contains("純友") && !speaker.Contains("頼通")))
                    {
                        sp = GetWitnessSprite(emotion);
                    }
                    else
                    {
                        sp = GetMioSprite(emotion);
                    }
                    if (sp != null) _invStandingCharImage.sprite = sp;
                }

                if (_typingCoroutine != null) StopCoroutine(_typingCoroutine);
                _typingCoroutine = StartCoroutine(TypeTextRoutine(_invDialogueText, body));
            }
            else
            {
                Action cb = _onInvDialogueFinished;
                _onInvDialogueFinished = null;
                cb?.Invoke();
            }
        }

        // =====================================================================
        // ⚖️ 法廷パート制御（参照画像1〜4 完全再現）
        // =====================================================================
        private void StartCourtMode()
        {
            SwitchPhase(GamePhase.Court);
            _playerTrustLife = MaxTrustLife;
            UpdateTrustLifeUI();
            StartCourtRound(0);
        }

        private void StartCourtRound(int roundIdx)
        {
            _currentRoundIndex = roundIdx;
            _currentStatementIndex = 0;
            _roundHintCount = 0;
            _isShowingFinalChoice = false;
            if (_courtChoicePanel != null) _courtChoicePanel.SetActive(false);

            CrossExaminationRound round = _courtRounds[_currentRoundIndex];
            // リトライ時にも初期状態から遊べるよう、ゆさぶり追加証言をリセット
            round.statements.RemoveAll(s => s.isAddedStatement);

            _sound.PlayBgm(RetroSoundPlayer.BgmTrack.CrossExamination);
            SetWitnessExpression("normal");
            SwitchCourtCamera(CourtCameraAngle.WitnessStand);

            PlayCourtConversation(round.introDialogue, () =>
            {
                EnterCrossExaminationState();
            });
        }

        private string GetCurrentRoundHint(CrossExaminationRound round)
        {
            if (_roundHintCount == 0 && !string.IsNullOrEmpty(round.partnerHintSoft))
            {
                _roundHintCount++;
                return round.partnerHintSoft;
            }
            _roundHintCount++;
            return round.partnerHint;
        }

        private bool ApplyCourtPenaltyAndCheckGameOver()
        {
            if (_isHardMode)
            {
                _playerTrustLife = Mathf.Max(0, _playerTrustLife - 1);
                UpdateTrustLifeUI();
                return _playerTrustLife <= 0;
            }
            else
            {
                _playerTrustLife = Mathf.Max(1, _playerTrustLife - 1);
                UpdateTrustLifeUI();
                return false;
            }
        }

        private void SetCourtActionButtonsState(bool canExamine, bool allowRecordButton)
        {
            if (_courtCrossExamArrows != null) _courtCrossExamArrows.SetActive(canExamine);
            if (_topLeftPressBtn != null) _topLeftPressBtn.gameObject.SetActive(canExamine);
            if (_topRightPresentBtn != null) _topRightPresentBtn.gameObject.SetActive(canExamine);
            if (_topMioHintBtn != null) _topMioHintBtn.gameObject.SetActive(canExamine);
            if (_topCourtRecordBtn != null) _topCourtRecordBtn.interactable = allowRecordButton;
        }

        private void EnterCrossExaminationState()
        {
            _isPlayingCutIn = false;
            _isShowingFinalChoice = false;
            _isInCourtConversation = false;
            if (_courtChoicePanel != null) _courtChoicePanel.SetActive(false);
            SetCourtActionButtonsState(canExamine: true, allowRecordButton: true);
            _sound.PlayBgm(RetroSoundPlayer.BgmTrack.CrossExamination);
            SetWitnessExpression("normal");
            SwitchCourtCamera(CourtCameraAngle.WitnessStand);
            DisplayCurrentStatement();
        }

        private void DisplayCurrentStatement()
        {
            CrossExaminationRound round = _courtRounds[_currentRoundIndex];
            _currentStatementIndex = Mathf.Clamp(_currentStatementIndex, 0, round.statements.Count - 1);
            TestimonyStatement stmt = round.statements[_currentStatementIndex];

            string dots = "";
            for (int i = 0; i < round.statements.Count; i++)
            {
                dots += (i == _currentStatementIndex) ? "● " : "○ ";
            }
            _statementIndexDotsText.text = stmt.isAddedStatement
                ? $"★追加 {dots.Trim()}"
                : $"尋問中 {dots.Trim()}";

            SwitchCourtCamera(CourtCameraAngle.WitnessStand);
            _courtSpeakerText.text = FormatShortSpeakerName(round.witnessName);

            // 証言内容のニュアンスに合わせた証人の表情
            CharacterEmotion stmtEmotion = DetectEmotionFromText(round.witnessName, stmt.text);
            SetWitnessEmotion(stmtEmotion, withEffects: false);

            // 通常の証言は鮮やかなグリーン、ゆさぶりで引き出した追加証言はシアン発光で強調！
            _courtDialogueText.color = stmt.isAddedStatement
                ? new Color(0.35f, 0.96f, 1f, 1f)
                : new Color(0.28f, 1f, 0.42f, 1f);

            if (_typingCoroutine != null) StopCoroutine(_typingCoroutine);
            _typingCoroutine = StartCoroutine(TypeTextRoutine(_courtDialogueText, stmt.text));
        }

        private void ChangeStatement(int delta)
        {
            if (_isInCourtConversation || _isPlayingCutIn || _isShowingFinalChoice) return;
            _sound.PlayClick();
            CrossExaminationRound round = _courtRounds[_currentRoundIndex];
            _currentStatementIndex = (_currentStatementIndex + delta + round.statements.Count) % round.statements.Count;
            DisplayCurrentStatement();
        }

        private void OnClickPressStatement()
        {
            if (_isInCourtConversation || _isPlayingCutIn || _isShowingFinalChoice) return;
            _isPlayingCutIn = true;
            _isInCourtConversation = true;
            SetCourtActionButtonsState(canExamine: false, allowRecordButton: false);
            _sound.PlayHoldIt();

            CrossExaminationRound round = _courtRounds[_currentRoundIndex];
            TestimonyStatement stmt = round.statements[_currentStatementIndex];

            // 弁護席の史堂レイに切り替えて『待った！』のギザギザ爆発吹き出しを炸裂！
            SwitchCourtCamera(CourtCameraAngle.DefenseBench);
            SetReiEmotion(CharacterEmotion.Pointing);

            if (_cutInCoroutine != null) StopCoroutine(_cutInCoroutine);
            _cutInCoroutine = StartCoroutine(PlaySpikyCutInRoutine("burst_matta", new Vector2(220f, 80f), () =>
            {
                _isPlayingCutIn = false;
                SetWitnessEmotion(CharacterEmotion.Sweat, withEffects: false);

                bool willUnlockNewStatement = stmt.unlockedStatementAfterPress != null &&
                                              !round.statements.Contains(stmt.unlockedStatementAfterPress);

                PlayCourtConversation(stmt.pressReactionLines, () =>
                {
                    if (willUnlockNewStatement)
                    {
                        stmt.unlockedStatementAfterPress.isAddedStatement = true;
                        int insertIdx = _currentStatementIndex + 1;
                        round.statements.Insert(insertIdx, stmt.unlockedStatementAfterPress);
                        _currentStatementIndex = insertIdx;
                        _sound.PlayEvidenceGet();
                    }
                    EnterCrossExaminationState();
                });
            }));
        }

        private void OnConfirmPresentEvidence()
        {
            if (_isPlayingCutIn || _isShowingFinalChoice || string.IsNullOrEmpty(_selectedEvidenceId)) return;

            _isPlayingCutIn = true;
            _isInCourtConversation = true;
            SetCourtActionButtonsState(canExamine: false, allowRecordButton: false);
            _evidenceModalPanel.SetActive(false);
            _sound.StopBgm();
            _sound.PlayObjection();

            CrossExaminationRound round = _courtRounds[_currentRoundIndex];
            TestimonyStatement stmt = round.statements[_currentStatementIndex];
            EvidenceItem presentedItem = GetEvidenceById(_selectedEvidenceId);

            bool isCorrect = stmt.validEvidenceIds != null && stmt.validEvidenceIds.Contains(_selectedEvidenceId);

            // 参照画像2 & 4 完全再現：弁護席の史堂レイが指を突き出し、ギザギザの爆発吹き出し『異議あり！』が画面上にドカンと炸裂！
            SwitchCourtCamera(CourtCameraAngle.DefenseBench);
            SetReiEmotion(CharacterEmotion.Pointing);

            if (_cutInCoroutine != null) StopCoroutine(_cutInCoroutine);
            _cutInCoroutine = StartCoroutine(PlaySpikyCutInRoutine("burst_igiari", new Vector2(180f, 70f), () =>
            {
                _isPlayingCutIn = false;
                if (isCorrect)
                {
                    _sound.PlayClearFanfare();
                    _sound.PlayBgm(RetroSoundPlayer.BgmTrack.Pursuit);

                    // つきつけ成功時：証人は大ダメージ、ミオは笑顔で大喜び！
                    SetWitnessEmotion(CharacterEmotion.Damage, withEffects: true);
                    SetMioEmotion(CharacterEmotion.Smile);

                    if (round.finalChoice != null)
                    {
                        PlayCourtConversation(round.breakthroughDialogue, () =>
                        {
                            ShowFinalChoiceQuestion(round);
                        });
                    }
                    else
                    {
                        List<string> lines = new List<string>(round.breakthroughDialogue);
                        lines.Add($"裁判長：「{round.summaryPoint}」");
                        PlayCourtConversation(lines.ToArray(), () => AdvanceAfterRoundCleared());
                    }
                }
                else
                {
                    _sound.PlayDamage();
                    TriggerFlashAndShake(0.35f, 18f);
                    bool retryRound = ApplyCourtPenaltyAndCheckGameOver();

                    // つきつけ失敗時：証人は高笑い、レイは冷や汗、ミオはショック！
                    SetWitnessEmotion(CharacterEmotion.Laugh, withEffects: false);
                    SetReiEmotion(CharacterEmotion.Sweat);
                    SetMioEmotion(CharacterEmotion.Shocked);

                    string witnessWrongLine = _currentEpisodeNumber switch
                    {
                        4 => "源 頼朝：「[laugh]フッ……笑止な！この源頼朝の前で、そのような見当違いの史料を掲げるとはな！」",
                        3 => "藤原 道長：「[laugh]フフ…実に滑稽よな。満ち足りた望月の前で、そのような的はずれな史料を掲げるとは…雅のかけらもないわ！」",
                        2 => "藤原 仲麻呂：「[laugh]フッハハハ！甘いぞ小僧！我が藤原の前にそのような史料など無力よ！」",
                        _ => "蘇我 馬子：「[laugh]フッフッフ…甘いぞ小僧！今の私の証言と、その史料は直接矛盾しておらんわ！」"
                    };

                    List<string> wrongLines = new List<string>
                    {
                        $"史堂 レイ：「[sweat]この『{presentedItem.title}』を見れば、証言と食い違っています！」",
                        witnessWrongLine,
                        $"古文 ミオ：「[think]うーん、今の証言（{_currentStatementIndex + 1}番目）と『{presentedItem.title}』の組み合わせじゃなかったみたい…」"
                    };

                    if (retryRound)
                    {
                        wrongLines.Add("裁判長：「静粛に！弁護人の信頼ゲージが尽きた！頭を冷やして、この尋問を最初からやり直したまえ！」");
                        PlayCourtConversation(wrongLines.ToArray(), () =>
                        {
                            _playerTrustLife = MaxTrustLife;
                            UpdateTrustLifeUI();
                            StartCourtRound(_currentRoundIndex);
                        });
                    }
                    else
                    {
                        wrongLines.Add(GetCurrentRoundHint(round));
                        PlayCourtConversation(wrongLines.ToArray(), () =>
                        {
                            EnterCrossExaminationState();
                        });
                    }
                }
            }));
        }

        private void ShowFinalChoiceQuestion(CrossExaminationRound round)
        {
            FinalChoiceQuestion q = round.finalChoice;
            if (q == null || _courtChoicePanel == null)
            {
                AdvanceAfterRoundCleared();
                return;
            }

            _isShowingFinalChoice = true;
            _isInCourtConversation = true;
            SetCourtActionButtonsState(canExamine: false, allowRecordButton: true);

            _courtSpeakerText.text = FormatShortSpeakerName(q.speakerName);
            _courtDialogueText.color = new Color(1f, 0.92f, 0.45f, 1f);
            if (_typingCoroutine != null) StopCoroutine(_typingCoroutine);
            _typingCoroutine = StartCoroutine(TypeTextRoutine(_courtDialogueText, q.promptText));

            for (int i = 0; i < _courtChoiceButtons.Length; i++)
            {
                bool hasOpt = q.options != null && i < q.options.Length;
                _courtChoiceButtons[i].gameObject.SetActive(hasOpt);
                if (hasOpt)
                {
                    Text btnTxt = _courtChoiceButtons[i].GetComponentInChildren<Text>();
                    if (btnTxt != null) btnTxt.text = q.options[i];
                }
            }
            _courtChoicePanel.SetActive(true);
        }

        private void OnSelectFinalChoice(int selectedIndex)
        {
            if (!_isShowingFinalChoice || _isPlayingCutIn) return;

            CrossExaminationRound round = _courtRounds[_currentRoundIndex];
            FinalChoiceQuestion q = round.finalChoice;
            if (q == null) return;

            _isShowingFinalChoice = false;
            _courtChoicePanel.SetActive(false);

            if (selectedIndex == q.correctIndex)
            {
                _isPlayingCutIn = true;
                SetCourtActionButtonsState(canExamine: false, allowRecordButton: false);
                _sound.PlayObjection();
                SwitchCourtCamera(CourtCameraAngle.DefenseBench);
                SetReiEmotion(CharacterEmotion.Pointing);

                if (_cutInCoroutine != null) StopCoroutine(_cutInCoroutine);
                _cutInCoroutine = StartCoroutine(PlaySpikyCutInRoutine("burst_igiari", new Vector2(180f, 70f), () =>
                {
                    _isPlayingCutIn = false;
                    _sound.PlayClearFanfare();
                    SetWitnessEmotion(CharacterEmotion.Damage, withEffects: true);
                    SetMioEmotion(CharacterEmotion.Smile);

                    List<string> lines = new List<string>(q.correctDialogue);
                    lines.Add($"裁判長：「{round.summaryPoint}」");
                    PlayCourtConversation(lines.ToArray(), () => AdvanceAfterRoundCleared());
                }));
            }
            else
            {
                _sound.PlayDamage();
                TriggerFlashAndShake(0.35f, 18f);
                bool retryRound = ApplyCourtPenaltyAndCheckGameOver();
                SetWitnessEmotion(CharacterEmotion.Laugh, withEffects: false);
                SetReiEmotion(CharacterEmotion.Sweat);

                List<string> wrongLines = new List<string>(q.wrongDialogue);
                if (retryRound)
                {
                    wrongLines.Add("裁判長：「静粛に！信頼ゲージが尽きたため、この尋問を最初からやり直したまえ！」");
                    PlayCourtConversation(wrongLines.ToArray(), () =>
                    {
                        _playerTrustLife = MaxTrustLife;
                        UpdateTrustLifeUI();
                        StartCourtRound(_currentRoundIndex);
                    });
                }
                else
                {
                    PlayCourtConversation(wrongLines.ToArray(), () =>
                    {
                        ShowFinalChoiceQuestion(round);
                    });
                }
            }
        }

        private void AdvanceAfterRoundCleared()
        {
            if (_currentRoundIndex + 1 < _courtRounds.Count)
            {
                StartCourtRound(_currentRoundIndex + 1);
            }
            else
            {
                _sound.PlayClearFanfare();
                SwitchPhase(GamePhase.Ending);
            }
        }

        private void OnClickPartnerHint()
        {
            if (_isInCourtConversation || _isPlayingCutIn || _isShowingFinalChoice) return;
            _sound.PlayClick();
            CrossExaminationRound round = _courtRounds[_currentRoundIndex];
            string hintText = GetCurrentRoundHint(round);
            PlayCourtConversation(new string[] { hintText }, () =>
            {
                EnterCrossExaminationState();
            });
        }

        private void PlayCourtConversation(string[] lines, Action onFinished)
        {
            _isInCourtConversation = true;
            SetCourtActionButtonsState(canExamine: false, allowRecordButton: true);

            _courtDialogueQueue.Clear();
            foreach (string line in lines)
            {
                _courtDialogueQueue.Enqueue(line);
            }
            _onCourtDialogueFinished = onFinished;
            ShowNextCourtConversationLine();
        }

        private void OnClickNextCourtConversationLine()
        {
            if (_isTypingText)
            {
                _skipCurrentTyping = true;
                return;
            }
            _sound.PlayClick();
            ShowNextCourtConversationLine();
        }

        private void ShowNextCourtConversationLine()
        {
            if (_courtDialogueQueue.Count > 0)
            {
                string rawLine = _courtDialogueQueue.Dequeue();
                string speaker = "裁判長";
                string body = rawLine;

                int colonIdx = rawLine.IndexOf("：「");
                if (colonIdx > 0)
                {
                    speaker = rawLine.Substring(0, colonIdx);
                    body = rawLine.Substring(colonIdx + 2);
                    if (body.EndsWith("」"))
                    {
                        body = body.Substring(0, body.Length - 1);
                    }
                }

                _courtSpeakerText.text = FormatShortSpeakerName(speaker);
                _courtDialogueText.color = Color.white;

                CharacterEmotion emotion = DetectEmotionFromText(speaker, body);
                body = StripEmotionTags(body);

                if (speaker.Contains("史堂") || speaker.Contains("レイ"))
                {
                    SwitchCourtCamera(CourtCameraAngle.DefenseBench);
                    SetReiEmotion(emotion);
                }
                else if (speaker.Contains("古文") || speaker.Contains("ミオ"))
                {
                    SwitchCourtCamera(CourtCameraAngle.CoCounsel);
                    SetMioEmotion(emotion);
                }
                else if (speaker.Contains("清少納言"))
                {
                    SwitchCourtCamera(CourtCameraAngle.WitnessStand);
                    if (_witnessPortraitImage != null)
                    {
                        Sprite sp = GetSeishonagonSprite(emotion);
                        if (sp != null)
                        {
                            _witnessPortraitImage.sprite = sp;
                            _witnessPortraitImage.color = Color.white;
                            _witnessPortraitImage.rectTransform.localRotation = Quaternion.identity;
                            if (_witnessEffectEmojiText != null) _witnessEffectEmojiText.text = "";
                        }
                    }
                }
                else if (speaker.Contains("晴明"))
                {
                    SwitchCourtCamera(CourtCameraAngle.WitnessStand);
                    if (_witnessPortraitImage != null)
                    {
                        Sprite sp = GetSeimeiSprite(emotion);
                        if (sp != null)
                        {
                            _witnessPortraitImage.sprite = sp;
                            _witnessPortraitImage.color = Color.white;
                            _witnessPortraitImage.rectTransform.localRotation = Quaternion.identity;
                            if (_witnessEffectEmojiText != null) _witnessEffectEmojiText.text = "";
                        }
                    }
                }
                else if (speaker.Contains("義経") || speaker.Contains("政子") || speaker.Contains("後鳥羽") || speaker.Contains("運慶") || speaker.Contains("親鸞") || speaker.Contains("日蓮") || speaker.Contains("時宗"))
                {
                    SwitchCourtCamera(CourtCameraAngle.WitnessStand);
                    if (_witnessPortraitImage != null)
                    {
                        Sprite sp = GetEpisode4GuestSprite(speaker, emotion);
                        if (sp != null)
                        {
                            _witnessPortraitImage.sprite = sp;
                            _witnessPortraitImage.color = Color.white;
                            _witnessPortraitImage.rectTransform.localRotation = Quaternion.identity;
                            if (_witnessEffectEmojiText != null) _witnessEffectEmojiText.text = "";
                        }
                    }
                }
                else if (speaker.Contains("蘇我") || speaker.Contains("馬子") || speaker.Contains("仲麻呂") || speaker.Contains("道長") || speaker.Contains("頼朝") || (speaker.Contains("藤原") && !speaker.Contains("純友") && !speaker.Contains("頼通")))
                {
                    SwitchCourtCamera(CourtCameraAngle.WitnessStand);
                    SetWitnessEmotion(emotion);
                }
                else
                {
                    SwitchCourtCamera(CourtCameraAngle.WitnessStand);
                }

                if (_typingCoroutine != null) StopCoroutine(_typingCoroutine);
                _typingCoroutine = StartCoroutine(TypeTextRoutine(_courtDialogueText, body));
            }
            else
            {
                Action cb = _onCourtDialogueFinished;
                _onCourtDialogueFinished = null;
                cb?.Invoke();
            }
        }

        private void SwitchCourtCamera(CourtCameraAngle angle)
        {
            _witnessStageGroup.SetActive(angle == CourtCameraAngle.WitnessStand);
            _defenseStageGroup.SetActive(angle == CourtCameraAngle.DefenseBench);
            _counselStageGroup.SetActive(angle == CourtCameraAngle.CoCounsel);

            if (_courtBgRect != null)
            {
                switch (angle)
                {
                    case CourtCameraAngle.DefenseBench:
                        _courtBgRect.anchoredPosition = new Vector2(150f, 0f);
                        break;
                    case CourtCameraAngle.CoCounsel:
                        _courtBgRect.anchoredPosition = new Vector2(-150f, 0f);
                        break;
                    default:
                        _courtBgRect.anchoredPosition = Vector2.zero;
                        break;
                }
            }
        }

        // =====================================================================
        // 🎭 キャラクター感情・表情管理システム（逆転裁判完全再現）
        // =====================================================================
        public Sprite GetReiSprite(CharacterEmotion emotion)
        {
            string res = emotion switch
            {
                CharacterEmotion.Pointing => "char_rei_pointing",
                CharacterEmotion.Sweat or CharacterEmotion.Shocked => "char_rei_sweat",
                CharacterEmotion.Smile => "char_rei_smile",
                _ => "char_rei_normal"
            };
            Sprite sp = LoadIllustrationSprite(res);
            if (sp == null) sp = LoadIllustrationSprite("char_rei_normal");
            return sp;
        }

        public Sprite GetMioSprite(CharacterEmotion emotion)
        {
            string res = emotion switch
            {
                CharacterEmotion.Smile => "char_mio_smile",
                CharacterEmotion.Shocked or CharacterEmotion.Damage => "char_mio_shocked",
                CharacterEmotion.Thinking => "char_mio_thinking",
                _ => "char_mio_normal"
            };
            Sprite sp = LoadIllustrationSprite(res);
            if (sp == null) sp = LoadIllustrationSprite("char_mio_normal");
            return sp;
        }

        public Sprite GetWitnessSprite(CharacterEmotion emotion)
        {
            if (_currentEpisodeNumber == 4)
            {
                string resY = emotion switch
                {
                    CharacterEmotion.Sweat => "char_yoritomo_sweat",
                    CharacterEmotion.Damage or CharacterEmotion.Shocked => "char_yoritomo_damage",
                    CharacterEmotion.Laugh or CharacterEmotion.Smile => "char_yoritomo_laugh",
                    _ => "char_yoritomo_normal"
                };
                Sprite spY = LoadIllustrationSprite(resY);
                if (spY != null) return spY;
            }

            if (_currentEpisodeNumber == 3 || _currentEpisodeNumber == 4)
            {
                string resM = emotion switch
                {
                    CharacterEmotion.Sweat => "char_michinaga_sweat",
                    CharacterEmotion.Damage or CharacterEmotion.Shocked => "char_michinaga_damage",
                    CharacterEmotion.Laugh or CharacterEmotion.Smile => "char_michinaga_laugh",
                    _ => "char_michinaga_normal"
                };
                Sprite spM = LoadIllustrationSprite(resM);
                if (spM != null) return spM;
            }

            if (_currentEpisodeNumber == 2 || _currentEpisodeNumber == 3)
            {
                string resN = emotion switch
                {
                    CharacterEmotion.Sweat => "char_nakamaro_sweat",
                    CharacterEmotion.Damage or CharacterEmotion.Shocked => "char_nakamaro_damage",
                    CharacterEmotion.Laugh or CharacterEmotion.Smile => "char_nakamaro_laugh",
                    _ => "char_nakamaro_normal"
                };
                Sprite spN = LoadIllustrationSprite(resN);
                if (spN != null) return spN;
            }

            string res = emotion switch
            {
                CharacterEmotion.Sweat => "char_umako_sweat",
                CharacterEmotion.Damage or CharacterEmotion.Shocked => "char_umako_damage",
                CharacterEmotion.Laugh or CharacterEmotion.Smile => "char_umako_laugh",
                _ => "char_umako_normal"
            };
            Sprite sp = LoadIllustrationSprite(res);
            if (sp == null) sp = LoadIllustrationSprite("char_umako_normal");
            return sp;
        }

        public Sprite GetSeishonagonSprite(CharacterEmotion emotion = CharacterEmotion.Normal)
        {
            Sprite sp = LoadIllustrationSprite("char_seishonagon");
            if (sp != null) return sp;
            return GetMioSprite(emotion);
        }

        public Sprite GetSeimeiSprite(CharacterEmotion emotion = CharacterEmotion.Normal)
        {
            Sprite sp = LoadIllustrationSprite("char_seimei");
            if (sp != null) return sp;
            return GetWitnessSprite(CharacterEmotion.Normal);
        }

        public Sprite GetEpisode4GuestSprite(string speaker, CharacterEmotion emotion = CharacterEmotion.Normal)
        {
            string resName = "";
            if (speaker.Contains("義経")) resName = "char_yoshitsune";
            else if (speaker.Contains("政子")) resName = "char_masako";
            else if (speaker.Contains("後鳥羽")) resName = "char_gotoba";
            else if (speaker.Contains("運慶")) resName = "char_unkei";
            else if (speaker.Contains("親鸞")) resName = "char_shinran";
            else if (speaker.Contains("日蓮")) resName = "char_nichiren";
            else if (speaker.Contains("時宗")) resName = "char_tokimune";

            if (!string.IsNullOrEmpty(resName))
            {
                Sprite sp = LoadIllustrationSprite(resName);
                if (sp != null) return sp;
            }
            return GetMioSprite(emotion);
        }

        public void SetReiEmotion(CharacterEmotion emotion)
        {
            Sprite sp = GetReiSprite(emotion);
            if (_defensePortraitImage != null && sp != null)
            {
                _defensePortraitImage.sprite = sp;
            }
        }

        public void SetMioEmotion(CharacterEmotion emotion)
        {
            Sprite sp = GetMioSprite(emotion);
            if (_counselPortraitImage != null && sp != null)
            {
                _counselPortraitImage.sprite = sp;
            }
            if (_invStandingCharImage != null && sp != null)
            {
                _invStandingCharImage.sprite = sp;
            }
        }

        public void SetWitnessEmotion(CharacterEmotion emotion, bool withEffects = true)
        {
            Sprite sp = GetWitnessSprite(emotion);
            if (_witnessPortraitImage != null && sp != null)
            {
                _witnessPortraitImage.sprite = sp;
                RectTransform rt = _witnessPortraitImage.rectTransform;

                if (emotion == CharacterEmotion.Damage || emotion == CharacterEmotion.Shocked)
                {
                    _witnessPortraitImage.color = new Color(1f, 0.90f, 0.90f, 1f);
                    rt.localRotation = Quaternion.Euler(0, 0, -3.5f);
                    if (_witnessEffectEmojiText != null) _witnessEffectEmojiText.text = "💥💦";
                    if (withEffects) TriggerFlashAndShake(0.35f, 20f);
                }
                else if (emotion == CharacterEmotion.Sweat)
                {
                    _witnessPortraitImage.color = new Color(0.95f, 0.95f, 1f, 1f);
                    rt.localRotation = Quaternion.Euler(0, 0, -1.5f);
                    if (_witnessEffectEmojiText != null) _witnessEffectEmojiText.text = "💦";
                }
                else if (emotion == CharacterEmotion.Laugh)
                {
                    _witnessPortraitImage.color = Color.white;
                    rt.localRotation = Quaternion.Euler(0, 0, 1.5f);
                    if (_witnessEffectEmojiText != null) _witnessEffectEmojiText.text = "✨";
                }
                else
                {
                    _witnessPortraitImage.color = Color.white;
                    rt.localRotation = Quaternion.identity;
                    if (_witnessEffectEmojiText != null) _witnessEffectEmojiText.text = "";
                }
            }
        }

        private void SetWitnessExpression(string state)
        {
            CharacterEmotion emotion = state switch
            {
                "shocked" or "damage" => CharacterEmotion.Damage,
                "sweat" or "flustered" => CharacterEmotion.Sweat,
                "smug" or "laugh" => CharacterEmotion.Laugh,
                _ => CharacterEmotion.Normal
            };
            SetWitnessEmotion(emotion, withEffects: false);
        }

        private CharacterEmotion DetectEmotionFromText(string speaker, string body)
        {
            if (string.IsNullOrEmpty(body)) return CharacterEmotion.Normal;

            // 1. タグによる明示的指定
            if (body.Contains("[smile]")) return CharacterEmotion.Smile;
            if (body.Contains("[sweat]")) return CharacterEmotion.Sweat;
            if (body.Contains("[shock]")) return CharacterEmotion.Shocked;
            if (body.Contains("[damage]")) return CharacterEmotion.Damage;
            if (body.Contains("[laugh]")) return CharacterEmotion.Laugh;
            if (body.Contains("[point]")) return CharacterEmotion.Pointing;
            if (body.Contains("[think]")) return CharacterEmotion.Thinking;
            if (body.Contains("[normal]")) return CharacterEmotion.Normal;

            // 2. 発話者ごとのセリフ文脈に応じた自動判定

            // 源 頼朝（第4話・鎌倉時代 証人/対立者）
            if (speaker.Contains("頼朝"))
            {
                if (body.Contains("なにィ") || body.Contains("グワ") || body.Contains("ぐわ") ||
                    body.Contains("ぐぬぬ") || body.Contains("なんだと") || body.Contains("うわぁ") ||
                    body.Contains("論破") || body.Contains("見抜かれた") || body.Contains("完全敗北") ||
                    body.Contains("絶え"))
                    return CharacterEmotion.Damage;

                if (body.Contains("ぬっ") || body.Contains("うっ") || body.Contains("うぐ") ||
                    body.Contains("ええい") || body.Contains("くっ") || body.Contains("黙れ") ||
                    body.Contains("小癪な") || body.Contains("むっ"))
                    return CharacterEmotion.Sweat;

                if (body.Contains("フッ") || body.Contains("フハハ") || body.Contains("笑止") ||
                    body.Contains("当然") || body.Contains("盤石") || body.Contains("フン"))
                    return CharacterEmotion.Laugh;

                return CharacterEmotion.Normal;
            }

            // 藤原 道長（第3話・平安時代 証人/対立者）
            if (speaker.Contains("道長") || (_currentEpisodeNumber == 3 && speaker.Contains("藤原") && !speaker.Contains("純友") && !speaker.Contains("頼通")))
            {
                if (body.Contains("なにィ") || body.Contains("グワ") || body.Contains("ぐわ") ||
                    body.Contains("馬鹿な") || body.Contains("バカな") || body.Contains("ありえぬ") ||
                    body.Contains("オオオ") || body.Contains("なんということ") || body.Contains("ウソだ") ||
                    body.Contains("ぬわ") || body.Contains("敗北") || body.Contains("失脚") ||
                    body.Contains("うわぁ") || body.Contains("食い違っている") || body.Contains("暴かれる") ||
                    body.Contains("矛盾") || body.Contains("なんだと") || body.Contains("論破された") ||
                    body.Contains("欠けて") || body.Contains("崩れる") || body.Contains("そんなはずは") ||
                    body.Contains("望月が") || body.Contains("冠が") || body.Contains("おのれ"))
                    return CharacterEmotion.Damage;

                if (body.Contains("…っ") || body.Contains("ぬっ") || body.Contains("ぐぬぬ") ||
                    body.Contains("なに") || body.Contains("証拠") || body.Contains("根拠") ||
                    body.Contains("まさか") || body.Contains("何を言う") || body.Contains("言いがかり") ||
                    body.Contains("どこに") || body.Contains("違う") || body.Contains("弁解") ||
                    body.Contains("動揺") || body.Contains("百歩譲ろう") || body.Contains("ええい") ||
                    body.Contains("小癪な") || body.Contains("把握していたとは") || body.Contains("無礼") ||
                    body.Contains("たかが") || body.Contains("戯れ言") || body.Contains("黙れ"))
                    return CharacterEmotion.Sweat;

                if (body.Contains("フッ") || body.Contains("フフ") || body.Contains("フハハ") ||
                    body.Contains("ハッハッハ") || body.Contains("ホホ") || body.Contains("クク") ||
                    body.Contains("笑止") || body.Contains("たわけ") || body.Contains("愚か") ||
                    body.Contains("望月") || body.Contains("我が世") || body.Contains("栄華") ||
                    body.Contains("雅") || body.Contains("偽書") || body.Contains("差し押さえ") ||
                    body.Contains("摂関") || body.Contains("永遠") || body.Contains("当然") ||
                    body.Contains("不要") || body.Contains("フン") || body.Contains("無意味") ||
                    body.Contains("権力") || body.Contains("我ら貴族") || body.Contains("甘いぞ") ||
                    body.Contains("無力") || body.Contains("満月") || body.Contains("滑稽"))
                    return CharacterEmotion.Laugh;

                return CharacterEmotion.Normal;
            }

            // 藤原 仲麻呂（第2話・奈良時代 証人/対立者）
            if (speaker.Contains("仲麻呂") || speaker.Contains("藤原"))
            {
                if (body.Contains("なにィ") || body.Contains("グワ") || body.Contains("ぐわ") ||
                    body.Contains("馬鹿な") || body.Contains("バカな") || body.Contains("ありえぬ") ||
                    body.Contains("オオオ") || body.Contains("なんということ") || body.Contains("ウソだ") ||
                    body.Contains("ぬわ") || body.Contains("敗北") || body.Contains("失脚") ||
                    body.Contains("うわぁ") || body.Contains("食い違っている") || body.Contains("暴かれる") ||
                    body.Contains("矛盾") || body.Contains("なんだと") || body.Contains("論破された"))
                    return CharacterEmotion.Damage;

                if (body.Contains("…っ") || body.Contains("ぬっ") || body.Contains("ぐぬぬ") ||
                    body.Contains("なに") || body.Contains("証拠") || body.Contains("根拠") ||
                    body.Contains("まさか") || body.Contains("何を言う") || body.Contains("言いがかり") ||
                    body.Contains("どこに") || body.Contains("違う") || body.Contains("弁解") ||
                    body.Contains("動揺") || body.Contains("百歩譲ろう") || body.Contains("ええい") ||
                    body.Contains("小癪な") || body.Contains("把握していたとは"))
                    return CharacterEmotion.Sweat;

                if (body.Contains("フッ") || body.Contains("フハハ") || body.Contains("ハッハッハ") ||
                    body.Contains("笑止") || body.Contains("たわけ") || body.Contains("愚か") ||
                    body.Contains("平民") || body.Contains("我が藤原") || body.Contains("死罪") ||
                    body.Contains("当然") || body.Contains("怠け者") || body.Contains("朝廷の威光") ||
                    body.Contains("捕縛") || body.Contains("私のもの") || body.Contains("栄華") ||
                    body.Contains("不要") || body.Contains("怪僧") || body.Contains("フン") ||
                    body.Contains("決まっておる") || body.Contains("無意味") || body.Contains("権力") ||
                    body.Contains("我ら貴族") || body.Contains("甘いぞ") || body.Contains("無力"))
                    return CharacterEmotion.Laugh;

                return CharacterEmotion.Normal;
            }

            // 蘇我 馬子（第1話・飛鳥時代 証人/対立者）
            if (speaker.Contains("馬子") || speaker.Contains("蘇我"))
            {
                if (body.Contains("なにィ") || body.Contains("ぐわ") || body.Contains("グワ") ||
                    body.Contains("うわぁ") || body.Contains("バカな") || body.Contains("ありえぬ") ||
                    body.Contains("ぐぬぬ") || body.Contains("そんなはず") || body.Contains("ぬわ") ||
                    body.Contains("敗北") || body.Contains("オオオ") || body.Contains("なんという") ||
                    body.Contains("論破された"))
                    return CharacterEmotion.Damage;

                if (body.Contains("フッ") || body.Contains("フハハ") || body.Contains("ハッハッハ") ||
                    body.Contains("笑止") || body.Contains("たわけ") || body.Contains("愚か") ||
                    body.Contains("小僧") || body.Contains("栄光") || body.Contains("書き換えて") ||
                    body.Contains("我が蘇我") || body.Contains("権勢") || body.Contains("不要") ||
                    body.Contains("当然") || body.Contains("フン") || body.Contains("甘いぞ"))
                    return CharacterEmotion.Laugh;

                if (body.Contains("…っ") || body.Contains("ぬっ") || body.Contains("根拠") ||
                    body.Contains("証拠") || body.Contains("まさか") || body.Contains("何を言う") ||
                    body.Contains("言いがかり") || body.Contains("どこに") || body.Contains("違う") ||
                    body.Contains("動揺") || body.Contains("ええい") || body.Contains("把握していたとは"))
                    return CharacterEmotion.Sweat;

                return CharacterEmotion.Normal;
            }

            // 史堂 レイ（主人公・弁護人）
            if (speaker.Contains("レイ") || speaker.Contains("史堂"))
            {
                if (body.Contains("異議あり") || body.Contains("くらえ") || body.Contains("食らえ") ||
                    body.Contains("つきつけ") || body.Contains("証拠です") || body.Contains("真実") ||
                    body.Contains("矛盾") || body.Contains("論破") || body.Contains("許さない") ||
                    body.Contains("暴く") || body.Contains("打ち砕") || body.Contains("解き明か") ||
                    body.Contains("証明") || body.Contains("間違い") || body.Contains("あなた自身だ") ||
                    body.Contains("待った") || body.Contains("食い違っています") || body.Contains("明らかにする") ||
                    body.Contains("つきつけるぞ"))
                    return CharacterEmotion.Pointing;

                if (body.Contains("しまっ") || body.Contains("うぐ") || body.Contains("くっ") ||
                    body.Contains("そんな…") || body.Contains("まずい") || body.Contains("どうすれば") ||
                    body.Contains("どこだ") || body.Contains("あれっ") || body.Contains("冷や汗") ||
                    body.Contains("ピンチ") || body.Contains("うわぁ") || body.Contains("ええっ") ||
                    body.Contains("吸い込まれて") || body.Contains("眠くなってきた") || body.Contains("スヤァ") ||
                    body.Contains("うとうと") || body.Contains("ふわぁ"))
                    return CharacterEmotion.Sweat;

                if (body.Contains("なるほど") || body.Contains("わかりました") || body.Contains("やった") ||
                    body.Contains("よし") || body.Contains("任せて") || body.Contains("僕の名前は") ||
                    body.Contains("すごい") || body.Contains("大好きな") || body.Contains("完成形だ") ||
                    body.Contains("行こう") || body.Contains("証明できるぞ") || body.Contains("お任せ") ||
                    body.Contains("勝訴") || body.Contains("ただいま"))
                    return CharacterEmotion.Smile;

                return CharacterEmotion.Normal;
            }

            // 古文 ミオ（ヒロイン・パートナー助手）
            if (speaker.Contains("ミオ") || speaker.Contains("古文"))
            {
                if (body.Contains("ええー") || body.Contains("えっ") || body.Contains("キャー") ||
                    body.Contains("きゃあ") || body.Contains("うそ") || body.Contains("大変") ||
                    body.Contains("危ない") || body.Contains("飲み込まれて") || body.Contains("信じられない") ||
                    body.Contains("ひどい") || body.Contains("まさか") || body.Contains("助けて") ||
                    body.Contains("タイムスリップするよ") || body.Contains("そんなのデタラメ") ||
                    body.Contains("大嘘") || body.Contains("ピンチ"))
                    return CharacterEmotion.Shocked;

                if (body.Contains("うーん") || body.Contains("たしか") || body.Contains("調べて") ||
                    body.Contains("記録による") || body.Contains("史料") || body.Contains("古代") ||
                    body.Contains("組み合わせ") || body.Contains("教科書") || body.Contains("歴史書") ||
                    body.Contains("条文") || body.Contains("木簡") || body.Contains("確かめ") ||
                    body.Contains("推理") || body.Contains("手本にした") || body.Contains("仕組み") ||
                    body.Contains("定められた") || body.Contains("造営された") || body.Contains("思想だね") ||
                    body.Contains("高僧だよ") || body.Contains("買い占めて") || body.Contains("荷札") ||
                    body.Contains("日誌") || body.Contains("戒本"))
                    return CharacterEmotion.Thinking;

                if (body.Contains("レイくん") || body.Contains("頑張って") || body.Contains("やった") ||
                    body.Contains("さすが") || body.Contains("すごい") || body.Contains("任せて") ||
                    body.Contains("目が覚めた") || body.Contains("見て") || body.Contains("着いたよ") ||
                    body.Contains("解明") || body.Contains("おめでとう") || body.Contains("つきつけるよ") ||
                    body.Contains("つきつけよう") || body.Contains("暴こう") || body.Contains("勝訴") ||
                    body.Contains("無実が証明"))
                    return CharacterEmotion.Smile;

                return CharacterEmotion.Normal;
            }

            return CharacterEmotion.Normal;
        }

        private string StripEmotionTags(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            return Regex.Replace(text, @"\[(smile|sweat|shock|damage|laugh|point|think|normal)\]", "");
        }

        private void UpdateTrustLifeUI()
        {
            for (int i = 0; i < MaxTrustLife; i++)
            {
                if (_penaltyBarSegments[i] != null)
                {
                    _penaltyBarSegments[i].color = (i < _playerTrustLife)
                        ? new Color(0.20f, 0.95f, 0.38f, 1f)
                        : new Color(0.22f, 0.12f, 0.14f, 0.75f);
                }
            }
        }

        // =====================================================================
        // 📁 法廷記録モーダル制御
        // =====================================================================
        private void SwitchEvidenceModalEpisode(int epNum)
        {
            _evidenceModalViewingEpisode = epNum;
            RefreshEvidenceModalUI();
        }

        private void OpenEvidenceModal(bool isPresentMode, bool isGalleryMode = false)
        {
            _isSelectingEvidenceToPresent = isPresentMode;
            _isEvidenceGalleryMode = isGalleryMode && !isPresentMode;
            _evidenceModalPanel.SetActive(true);

            // 図鑑モード以外は現在の話数に固定（未到達エピソードのネタバレを防止）
            _evidenceModalViewingEpisode = _currentEpisodeNumber;

            RefreshEvidenceModalUI();
        }

        private void RefreshEvidenceModalUI()
        {
            bool isPresent = _isSelectingEvidenceToPresent;
            bool showEpisodeTabs = _isEvidenceGalleryMode && !isPresent;

            // タブの表示/非表示（タイトル・エンディングからの図鑑閲覧時のみ切り替え可能）
            if (_evidenceTabEp1Btn != null) _evidenceTabEp1Btn.gameObject.SetActive(showEpisodeTabs);
            if (_evidenceTabEp2Btn != null) _evidenceTabEp2Btn.gameObject.SetActive(showEpisodeTabs);
            if (_evidenceTabEp3Btn != null) _evidenceTabEp3Btn.gameObject.SetActive(showEpisodeTabs);
            if (_evidenceTabEp4Btn != null) _evidenceTabEp4Btn.gameObject.SetActive(showEpisodeTabs);

            // タブの背景色を更新（選択中の時代をハイライト）
            if (showEpisodeTabs)
            {
                Image tab1Img = _evidenceTabEp1Btn?.transform.Find("InnerFill")?.GetComponent<Image>();
                Image tab2Img = _evidenceTabEp2Btn?.transform.Find("InnerFill")?.GetComponent<Image>();
                Image tab3Img = _evidenceTabEp3Btn?.transform.Find("InnerFill")?.GetComponent<Image>();
                Image tab4Img = _evidenceTabEp4Btn?.transform.Find("InnerFill")?.GetComponent<Image>();
                if (tab1Img != null)
                {
                    tab1Img.color = (_evidenceModalViewingEpisode == 1)
                        ? new Color(0.85f, 0.45f, 0.15f, 0.98f) // 選択中ゴールド朱色
                        : new Color(0.18f, 0.24f, 0.45f, 0.96f);
                }
                if (tab2Img != null)
                {
                    tab2Img.color = (_evidenceModalViewingEpisode == 2)
                        ? new Color(0.85f, 0.45f, 0.15f, 0.98f) // 選択中ゴールド朱色
                        : new Color(0.18f, 0.24f, 0.45f, 0.96f);
                }
                if (tab3Img != null)
                {
                    tab3Img.color = (_evidenceModalViewingEpisode == 3)
                        ? new Color(0.85f, 0.45f, 0.15f, 0.98f) // 選択中ゴールド朱色
                        : new Color(0.18f, 0.24f, 0.45f, 0.96f);
                }
                if (tab4Img != null)
                {
                    tab4Img.color = (_evidenceModalViewingEpisode == 4)
                        ? new Color(0.85f, 0.45f, 0.15f, 0.98f) // 選択中ゴールド朱色
                        : new Color(0.18f, 0.24f, 0.45f, 0.96f);
                }
            }

            // 表示対象エピソードの証拠品リストを取得
            List<EvidenceItem> list = _evidenceModalViewingEpisode switch
            {
                1 => HistoryDatabase.GetEpisode1Asuka().evidences,
                2 => HistoryDatabase.GetEpisode2Nara().evidences,
                3 => HistoryDatabase.GetEpisode3Heian().evidences,
                4 => HistoryDatabase.GetEpisode4Kamakura().evidences,
                _ => _allEvidences
            };

            string eraTitle = _evidenceModalViewingEpisode switch
            {
                1 => "飛鳥時代",
                2 => "奈良時代",
                3 => "平安時代",
                4 => "鎌倉時代",
                _ => "日本史"
            };
            _evidenceModalHeaderText.text = isPresent
                ? $"👉 【 法廷記録 】矛盾を暴く『{eraTitle}の史料』を選んで【つきつける】！"
                : $"📁 【 法廷記録 】{eraTitle}の重要史料ファイル（全{list.Count}種）";
            SetPadding(_evidenceModalHeaderText.rectTransform, 26f, showEpisodeTabs ? 935f : 175f, 4f, 4f);

            _presentEvidenceConfirmButton.gameObject.SetActive(isPresent);

            foreach (Transform child in _evidenceListContainer)
            {
                if (child.name == "InnerFill") continue;
                Destroy(child.gameObject);
            }

            // 証拠品数（7件・8件以上）に応じて listPanel（高さ820px・安全領域770px）内に重なり・見切れゼロで動的配置
            int itemCount = Mathf.Max(1, list.Count);
            const float availListHeight = 770f;
            float itemSpacing = (itemCount <= 7) ? 12f : Mathf.Max(6f, 10f - (itemCount - 8) * 1f);
            float itemHeight = Mathf.Min(92f, (availListHeight - itemSpacing * (itemCount - 1)) / itemCount);
            itemHeight = Mathf.Max(44f, itemHeight);
            float itemStepY = itemHeight + itemSpacing;
            float totalListHeight = itemCount * itemHeight + (itemCount - 1) * itemSpacing;
            float listStartY = (totalListHeight * 0.5f) - (itemHeight * 0.5f);
            int itemFontSize = (itemHeight >= 86f) ? 28 : (itemHeight >= 74f ? 25 : (itemHeight >= 60f ? 22 : 19));

            string firstAvailableId = "";
            for (int i = 0; i < list.Count; i++)
            {
                EvidenceItem ev = list[i];
                // 図鑑モード時は全アンロック、ゲームプレイ中（探偵・法廷）は所持済み史料のみ表示
                bool isUnlocked = _isEvidenceGalleryMode || _collectedEvidenceIds.Contains(ev.id);
                if (isUnlocked && string.IsNullOrEmpty(firstAvailableId))
                {
                    firstAvailableId = ev.id;
                }

                string btnText = isUnlocked
                    ? $"{ev.iconSymbol} {ev.title}"
                    : "🔒 ？？？（探偵パートで入手）";
                Color btnColor = isUnlocked ? ev.badgeColor : new Color(0.20f, 0.20f, 0.26f);

                float yPos = listStartY - (i * itemStepY);
                Button itemBtn = CreateAceCornerButton(_evidenceListContainer, "EvItem_" + ev.id, btnText, btnColor, new Vector2(0f, yPos), new Vector2(580f, itemHeight), itemFontSize);
                Text itemBtnTxt = itemBtn.GetComponentInChildren<Text>();
                if (itemBtnTxt != null)
                {
                    itemBtnTxt.resizeTextMinSize = Mathf.Max(14, itemFontSize - 8);
                    itemBtnTxt.resizeTextMaxSize = itemFontSize;
                }

                string capturedId = ev.id;
                itemBtn.interactable = isUnlocked;
                itemBtn.onClick.AddListener(() =>
                {
                    _sound.PlayClick();
                    SelectEvidenceInModal(capturedId);
                });
            }

            if (!string.IsNullOrEmpty(firstAvailableId))
            {
                SelectEvidenceInModal(firstAvailableId);
            }
            else
            {
                _selectedEvidenceId = "";
                _evidenceDetailIconText.text = "🔍";
                _evidenceDetailTitleText.text = "まだ史料を入手していません";
                _evidenceDetailSubText.text = "探偵パートで『🔍調べる』ボタンを押して史料を集めよう！";
                _evidenceDetailDescText.text = WrapTextForBox($"4箇所を調査すると、全部で{list.Count}つの重要歴史史料が法廷記録に登録されます。", 30);
                _evidenceDetailExamText.text = WrapTextForBox("★ヒント：画面上のオレンジ色の『調べる』ボタンをタップしよう！", 32);
                _presentEvidenceConfirmButton.interactable = false;
            }
        }

        private void SelectEvidenceInModal(string evidenceId)
        {
            _selectedEvidenceId = evidenceId;
            EvidenceItem item = GetEvidenceById(evidenceId);
            if (item == null) return;

            Sprite previewSp = LoadIllustrationSpriteWithFallback(item.imageResourceName);
            if (previewSp != null && _evidenceDetailPreviewImage != null)
            {
                _evidenceDetailPreviewImage.sprite = previewSp;
                _evidenceDetailPreviewImage.color = Color.white;
            }

            _evidenceDetailIconText.text = item.iconSymbol;
            _evidenceDetailTitleText.text = item.title;
            _evidenceDetailSubText.text = item.subtitle;
            _evidenceDetailDescText.text = WrapTextForBox(item.description, 30);
            _evidenceDetailExamText.text = WrapTextForBox(item.examPoint, 32);
            _presentEvidenceConfirmButton.interactable = true;
        }

        private EvidenceItem GetEvidenceById(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            EvidenceItem found = _allEvidences?.Find(e => e.id == id);
            if (found != null) return found;

            var ep1 = HistoryDatabase.GetEpisode1Asuka().evidences;
            found = ep1.Find(e => e.id == id);
            if (found != null) return found;

            var ep2 = HistoryDatabase.GetEpisode2Nara().evidences;
            found = ep2.Find(e => e.id == id);
            if (found != null) return found;

            var ep3 = HistoryDatabase.GetEpisode3Heian().evidences;
            found = ep3.Find(e => e.id == id);
            if (found != null) return found;

            var ep4 = HistoryDatabase.GetEpisode4Kamakura().evidences;
            return ep4.Find(e => e.id == id);
        }

        /// <summary>
        /// 文字が小さくなりすぎないよう、枠内の横幅（1行あたり maxCharsPerLine 文字目安）に合わせて
        /// 句読点や括弧の区切りで自然に改行（\n）を挿入するヘルパー。
        /// </summary>
        private static string WrapTextForBox(string rawText, int maxCharsPerLine = 34)
        {
            if (string.IsNullOrEmpty(rawText)) return "";

            string[] paragraphs = rawText.Split('\n');
            List<string> wrappedLines = new List<string>();
            const string breakAfterChars = "、。！？】』）… ";
            const string noStartChars = "、。！？】』）ーっッぁぃぅぇぉゃゅょ…";

            foreach (string para in paragraphs)
            {
                string remaining = para.TrimEnd('\r');
                while (remaining.Length > maxCharsPerLine)
                {
                    int splitPos = maxCharsPerLine;

                    // 22文字目〜maxCharsPerLine文字目の間に句読点・閉じ括弧があればそこで綺麗に改行する
                    int minSearch = Mathf.Max(18, maxCharsPerLine - 11);
                    for (int i = maxCharsPerLine - 1; i >= minSearch; i--)
                    {
                        if (breakAfterChars.IndexOf(remaining[i]) >= 0)
                        {
                            splitPos = i + 1;
                            break;
                        }
                    }

                    // 行頭禁則処理（句読点や閉じ括弧が次の行頭に来ないようにする）
                    while (splitPos < remaining.Length && noStartChars.IndexOf(remaining[splitPos]) >= 0)
                    {
                        splitPos++;
                    }

                    if (splitPos >= remaining.Length)
                    {
                        break;
                    }

                    wrappedLines.Add(remaining.Substring(0, splitPos));
                    remaining = remaining.Substring(splitPos);
                }

                if (remaining.Length > 0 || para.Length == 0)
                {
                    wrappedLines.Add(remaining);
                }
            }

            return string.Join("\n", wrappedLines);
        }

        // =====================================================================
        // 共通演出コルーチン（文字タイプ表示・ギザギザ爆発吹き出しカットイン・画面揺れ＆フラッシュ）
        // =====================================================================
        private IEnumerator TypeTextRoutine(Text targetText, string fullText)
        {
            string wrappedText = WrapTextForBox(fullText, 38);
            targetText.text = "";
            _isTypingText = true;
            _skipCurrentTyping = false;

            for (int i = 0; i < wrappedText.Length; i++)
            {
                if (_skipCurrentTyping)
                {
                    break;
                }
                targetText.text = wrappedText.Substring(0, i + 1);

                if (i % 2 == 0 && wrappedText[i] != '\n')
                {
                    _sound.PlayBlip();
                }
                yield return new WaitForSeconds(0.016f);
            }

            targetText.text = wrappedText;
            _isTypingText = false;
            _skipCurrentTyping = false;
        }

        private IEnumerator PlaySpikyCutInRoutine(string burstSpriteName, Vector2 burstOffset, Action onComplete)
        {
            Sprite burstSp = LoadIllustrationSprite(burstSpriteName);
            if (burstSp != null)
            {
                _cutInBurstImage.sprite = burstSp;
            }
            _cutInBurstRect.anchoredPosition = burstOffset;
            _cutInOverlayPanel.SetActive(true);

            TriggerFlashAndShake(0.50f, 28f);

            float elapsed = 0f;
            float duration = 0.85f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                float scale = (t < 0.18f)
                    ? Mathf.Lerp(1.65f, 0.96f, t / 0.18f)
                    : Mathf.Lerp(0.96f, 1.04f, (t - 0.18f) / 0.82f);
                _cutInBurstRect.localScale = new Vector3(scale, scale, 1f);
                yield return null;
            }
            _cutInBurstRect.localScale = Vector3.one;
            _cutInOverlayPanel.SetActive(false);
            onComplete?.Invoke();
        }

        private IEnumerator FlashAndShakeRoutine(float duration, float magnitude)
        {
            _flashOverlay.color = new Color(1f, 1f, 1f, 0.88f);
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float progress = elapsed / duration;
                _flashOverlay.color = new Color(1f, 1f, 1f, Mathf.Lerp(0.88f, 0f, progress));

                float damper = 1f - progress;
                float offsetX = UnityEngine.Random.Range(-1f, 1f) * magnitude * damper;
                float offsetY = UnityEngine.Random.Range(-1f, 1f) * magnitude * damper;
                _shakeContainer.anchoredPosition = new Vector2(offsetX, offsetY);
                yield return null;
            }
            _flashOverlay.color = new Color(1f, 1f, 1f, 0f);
            _shakeContainer.anchoredPosition = Vector2.zero;
        }

        // =====================================================================
        // UIパーツ生成ヘルパー
        // =====================================================================
        private RectTransform CreatePanel(Transform parent, string name, Color color)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            RectTransform rt = obj.AddComponent<RectTransform>();
            Image img = obj.AddComponent<Image>();
            img.sprite = _whiteSprite;
            img.color = color;
            return rt;
        }

        private Text CreateText(Transform parent, string name, string content, int fontSize, FontStyle style, Color color, TextAnchor alignment)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            RectTransform rt = obj.AddComponent<RectTransform>();
            SetStretch(rt);

            Text txt = obj.AddComponent<Text>();
            txt.font = _jpFont;
            txt.text = content;
            txt.fontSize = fontSize;
            txt.fontStyle = style;
            txt.color = color;
            txt.alignment = alignment;
            txt.horizontalOverflow = HorizontalWrapMode.Wrap;
            txt.verticalOverflow = VerticalWrapMode.Truncate;
            txt.lineSpacing = 1.20f;
            txt.raycastTarget = false;
            return txt;
        }

        private static void SetStretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = Vector2.zero;
        }

        private static void SetPadding(RectTransform rt, float left, float right, float top, float bottom)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
        }

        private static void SetAnchor(RectTransform rt, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 sizeDelta)
        {
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = sizeDelta;
        }
    }
}
