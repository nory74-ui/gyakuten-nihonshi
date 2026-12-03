using System;
using System.Collections.Generic;
using UnityEngine;

namespace AsukaHistoryCourt
{
    /// <summary>
    /// 歴史史料（法廷記録・証拠品）データ
    /// </summary>
    [Serializable]
    public class EvidenceItem
    {
        public string id;
        public string title;
        public string subtitle;
        public string iconSymbol;
        public string imageResourceName; // Resources/Images/ 内の画像名
        public Color badgeColor;
        [TextArea(3, 6)]
        public string description;
        public string examPoint; // テスト対策の重要ポイント
    }

    /// <summary>
    /// 探偵パートの調査対象（ホットスポット）
    /// </summary>
    [Serializable]
    public class InvestigationSpot
    {
        public string spotId;
        public string label;
        public string icon;
        public Vector2 normalizedPos; // 画面内の配置座標
        public string speakerName;
        [TextArea(3, 6)]
        public string[] dialogueLines;
        public string rewardEvidenceId; // 入手できる史料ID（なければ空）
    }

    /// <summary>
    /// 探偵パートの「話す」コマンド用トピック
    /// </summary>
    [Serializable]
    public class TalkTopic
    {
        public string topicId;
        public string title;
        public string[] dialogueLines;
    }

    /// <summary>
    /// 探偵パートのロケーション（場所）
    /// </summary>
    [Serializable]
    public class LocationData
    {
        public string locationId;
        public string title;
        public string eraYear;
        public string imageResourceName; // Resources/Images/ 内の背景画像名
        public Color bgTopColor;
        public Color bgBottomColor;
        public string sceneryArt;
        public string introText;
        public List<InvestigationSpot> spots = new List<InvestigationSpot>();
        public List<TalkTopic> talkTopics = new List<TalkTopic>();
    }

    /// <summary>
    /// 法廷パートの1つの証言（Statement）
    /// </summary>
    [Serializable]
    public class TestimonyStatement
    {
        public string text;
        [TextArea(2, 5)]
        public string[] pressReactionLines; // 「ゆさぶる」したときの会話
        public string addedStatementAfterPress; // 互換用（テキストのみの簡易追加）
        public TestimonyStatement unlockedStatementAfterPress; // 「ゆさぶる」で新たに追加される新証言オブジェクト
        public bool isAddedStatement = false; // ゆさぶりによって追加された証言かどうか
        public List<string> validEvidenceIds = new List<string>(); // この証言に「つきつける」と正解になる史料IDリスト
    }

    /// <summary>
    /// 法廷クライマックスの推理3択問題
    /// </summary>
    [Serializable]
    public class FinalChoiceQuestion
    {
        public string speakerName = "裁判長";
        public string promptText;
        public string[] options;
        public int correctIndex;
        public string[] wrongDialogue;
        public string[] correctDialogue;
    }

    /// <summary>
    /// 法廷パートの1ラウンド分の尋問データ
    /// </summary>
    [Serializable]
    public class CrossExaminationRound
    {
        public int roundNumber;
        public string themeTitle;
        public string witnessName;
        public string witnessTitle;
        public string[] introDialogue;
        public List<TestimonyStatement> statements = new List<TestimonyStatement>();
        public string partnerHintSoft; // 1回目ヒント（方向性のみ・自分で考える余地を残す）
        public string partnerHint;     // 2回目以降の核心ヒント（詰み防止）
        public string[] breakthroughDialogue; // 論破成功時の会話
        public FinalChoiceQuestion finalChoice; // 論破直後のクライマックス推理3択（任意）
        public string summaryPoint; // 論破後の歴史まとめポイント
    }

    /// <summary>
    /// 1つのエピソード（時代）の全データパッケージ
    /// </summary>
    [Serializable]
    public class EpisodeData
    {
        public int episodeNumber;
        public string episodeId;
        public string title;
        public string subtitle;
        public string eraName;
        public string witnessName;
        public string witnessTitle;
        public string endingHeader;
        [TextArea(4, 10)]
        public string endingSummaryContent;
        public List<EvidenceItem> evidences = new List<EvidenceItem>();
        public List<LocationData> locations = new List<LocationData>();
        public List<CrossExaminationRound> courtRounds = new List<CrossExaminationRound>();
    }

    /// <summary>
    /// 全エピソード統合データベース（第1話：飛鳥時代 / 第2話：奈良時代 / 第3話：平安時代）
    /// </summary>
    public static class HistoryDatabase
    {
        public static EpisodeData GetEpisode(int episodeNumber)
        {
            switch (episodeNumber)
            {
                case 1:
                    return GetEpisode1Asuka();
                case 2:
                    return GetEpisode2Nara();
                case 3:
                    return GetEpisode3Heian();
                default:
                    return GetEpisode1Asuka();
            }
        }

        // =====================================================================
        // 📜 第1話：逆転の飛鳥時代（604年〜645年頃）
        // =====================================================================
        public static EpisodeData GetEpisode1Asuka()
        {
            EpisodeData ep = new EpisodeData
            {
                episodeNumber = 1,
                episodeId = "ep1_asuka",
                title = "第1話：逆転の飛鳥時代",
                subtitle = "〜聖徳太子の政治と大化の改新〜",
                eraName = "飛鳥時代（西暦604年〜645年頃）",
                witnessName = "蘇我 馬子",
                witnessTitle = "飛鳥の大豪族・大臣",
                endingHeader = "🎊 完全勝訴！『逆転日本史』第1話・飛鳥時代クリア！ 🎊",
                endingSummaryContent =
                    "📝【史堂レイ＆古文ミオの飛鳥時代・最重要まとめノート】\n" +
                    "① 聖徳太子（厩戸王）の政治（593年〜）\n" +
                    "  ・推古天皇の【摂政（せっしょう）】となり、豪族の蘇我馬子と協力して政治を行う。\n" +
                    "  ・【冠位十二階（603年）】：家柄ではなく、【個人の能力や功績】で役人を登用した制度。\n" +
                    "  ・【十七条の憲法（604年）】：『和を以て貴しとなす』。豪族の争いを抑え、【天皇中心の国づくり】を目指した。\n" +
                    "② 外交と飛鳥文化（607年〜）\n" +
                    "  ・【遣隋使（607年）】：【小野妹子】を中国の【隋（ずい）】へ派遣。対等な外交と先進文化・制度の吸収を図った。\n" +
                    "  ・【法隆寺】と【飛鳥文化】：斑鳩に建てられた世界最古の木造建築。日本最初の仏教文化が栄えた。\n" +
                    "③ 大化の改新（645年〜）\n" +
                    "  ・645年（乙巳の変）、【中大兄皇子（のちの天智天皇）】と【中臣鎌足（のちの藤原鎌足）】が【蘇我氏】を倒す。\n" +
                    "  ・豪族が私有していた土地と人民を廃止し、すべて国（天皇）のものにする【公地公民（こうちこうみん）】を打ち出した！",
                evidences = AsukaEpisodeDatabase.GetAllEvidences(),
                locations = AsukaEpisodeDatabase.GetAllLocations(),
                courtRounds = AsukaEpisodeDatabase.GetCourtRounds()
            };
            return ep;
        }

        // =====================================================================
        // 🌸 第2話：咲くやこの花、逆転の奈良時代（710年〜752年頃）
        // =====================================================================
        public static EpisodeData GetEpisode2Nara()
        {
            EpisodeData ep = new EpisodeData
            {
                episodeNumber = 2,
                episodeId = "ep2_nara",
                title = "第2話：咲くやこの花、逆転の奈良時代",
                subtitle = "〜大仏建立の危機と天平の謎〜",
                eraName = "奈良時代（西暦710年〜752年頃）",
                witnessName = "藤原 仲麻呂",
                witnessTitle = "奈良の権勢貴族・大納言",
                endingHeader = "🎊 完全勝訴！『逆転日本史』第2話・奈良時代クリア！ 🎊",
                endingSummaryContent =
                    "📝【史堂レイ＆古文ミオの奈良時代・最重要まとめノート】\n" +
                    "① 平城京と律令国家（710年〜）\n" +
                    "  ・【平城京（710年・元明天皇）】：唐の都【長安】を手本にした碁盤の目の都。\n" +
                    "  ・【大宝律令（701年）】に基づき、中央に二官八省、全国を国・郡・里に区分。\n" +
                    "  ・【和同開珎（708年）】：唐の開元通宝を手本にした貨幣で、都の市で流通。\n" +
                    "② 重税と農民の苦しみ（租・庸・調と防人）\n" +
                    "  ・【租（そ）】：収穫の約3%の稲。\n" +
                    "  ・【庸（よう）】：都での労役の代わりの布。\n" +
                    "  ・【調（ちょう）】：地方の特産物（絹や海産物）。自力で都まで運ぶ重労働！\n" +
                    "  ・【雑徭（年間60日の労役）】や【防人（北九州の警備3年）】の負担で、多くの農民が口分田を捨てて逃亡した。\n" +
                    "③ 土地制度の変化と墾田永年私財法（743年）\n" +
                    "  ・農民の逃亡と口分田不足を補うため、743年に【墾田永年私財法】を発布。\n" +
                    "  ・開墾した土地の【永久私有】を認めたため、貴族や寺院が大土地を私有化。\n" +
                    "  ・これがのちの【荘園（しょうえん）】となり、【公地公民】が崩れる原因となった！\n" +
                    "④ 天平文化と聖武天皇の鎮護国家\n" +
                    "  ・天然痘（疫病）の大流行や反乱などの社会不安を仏教で鎮めるため【国分寺・国分尼寺】を各国に建立。\n" +
                    "  ・都に【東大寺】を建て【大仏（盧舎那仏）】を造立。\n" +
                    "  ・民衆を指導して社会事業を行い大仏に協力した【行基】と、唐から失明を乗り越えて戒律を伝えた【鑑真（唐招提寺）】！",
                evidences = GetNaraEvidences(),
                locations = GetNaraLocations(),
                courtRounds = GetNaraCourtRounds()
            };
            return ep;
        }

        private static List<EvidenceItem> GetNaraEvidences()
        {
            return new List<EvidenceItem>
            {
                new EvidenceItem
                {
                    id = "ev_taiho",
                    title = "大宝律令の木簡",
                    subtitle = "701年制定・律令国家の法典",
                    iconSymbol = "📜",
                    imageResourceName = "loc_asuka_palace",
                    badgeColor = new Color(0.35f, 0.45f, 0.85f),
                    description = "701年に制定された法典。刑罰の決まり（律）と政治の決まり（令）を整備。中央に二官八省を置き、全国を国・郡・里に分けて国司を派遣した。",
                    examPoint = "【大宝律令（701年）】と【二官八省】。唐の律令にならい、天皇を中心とする律令国家の支配体制が完成した。"
                },
                new EvidenceItem
                {
                    id = "ev_wado",
                    title = "和同開珎（わどうかいちん）",
                    subtitle = "708年発行・日本初の流通貨幣",
                    iconSymbol = "🪙",
                    imageResourceName = "loc_asuka_palace",
                    badgeColor = new Color(0.85f, 0.65f, 0.15f),
                    description = "【708年】に朝廷が発行した銀銭・銅銭（743年の大仏造立より35年も前！）。唐の『開元通宝』を手本に鋳造され、平城京の市での取引や、工事の正規の給料としても支払われた。",
                    examPoint = "708年発行の【和同開珎】。大仏造立（743年）よりずっと前から流通していた正規の貨幣であり、平城京の『東西の市』で使われた。"
                },
                new EvidenceItem
                {
                    id = "ev_soyotyo",
                    title = "租・庸・調の荷札（木簡）",
                    subtitle = "農民に課された三大税の過酷な記録",
                    iconSymbol = "🌾",
                    imageResourceName = "loc_naniwa_port",
                    badgeColor = new Color(0.75f, 0.35f, 0.15f),
                    description = "稲を納める【租】（収穫の約3%）、布の【庸】、特産物の【調】。都への運搬は朝廷の支給ではなく、農民が【自費・自力】で何十日も歩いて運び、行き倒れも続出した。さらに年間60日の【雑徭】や北九州警備3年の【防人】も課された。",
                    examPoint = "【租】＝稲、【庸】＝布、【調】＝特産物（自力で都へ運搬！）。【雑徭】・【防人】の過酷な負担から多くの農民が口分田を捨てて逃亡した。"
                },
                new EvidenceItem
                {
                    id = "ev_daibutsu",
                    title = "大仏造立の詔（みことのり）",
                    subtitle = "743年・聖武天皇の鎮護国家の勅令",
                    iconSymbol = "📜",
                    imageResourceName = "loc_horyuji",
                    badgeColor = new Color(0.85f, 0.75f, 0.25f),
                    description = "743年、聖武天皇が出した勅令。『一枝の草、一握りの土を持ち寄り、国の平安を祈ろう』と記され、天然痘の疫病や飢饉を仏教の力で救う【鎮護国家】を願った。",
                    examPoint = "聖武天皇の【鎮護国家（ちんごこっか）】。社会不安を鎮めるため、都に【東大寺・大仏】、各国に【国分寺・国分尼寺】を建てた。"
                },
                new EvidenceItem
                {
                    id = "ev_konden",
                    title = "墾田永年私財法の布告",
                    subtitle = "743年・新開墾地の永久私有を認めた法令",
                    iconSymbol = "🗺️",
                    imageResourceName = "loc_itabuki",
                    badgeColor = new Color(0.25f, 0.65f, 0.35f),
                    description = "【743年】に出された法令。それまでの723年『三世一身の法』（開墾地は三代で国へ返還）を改め、新しく開墾した土地の【永久私有】を認めた。これにより貴族や大寺院が逃亡農民を使って私有地（荘園）を買い占めるようになった。",
                    examPoint = "743年【墾田永年私財法】。「三代限り（三世一身の法）」から【永久私有】へ転換し、公地公民が崩れて【荘園（しょうえん）】が生まれた。"
                },
                new EvidenceItem
                {
                    id = "ev_gyoki",
                    title = "行基のため池日誌",
                    subtitle = "民衆の英雄・行基の社会事業記録",
                    iconSymbol = "📘",
                    imageResourceName = "loc_naniwa_port",
                    badgeColor = new Color(0.20f, 0.55f, 0.75f),
                    description = "行基が民衆と造ったため池や橋、布施屋の記録。大仏の資材を着服した記録は一切なく、むしろ民の喜捨で正しく運営されていた。",
                    examPoint = "【行基（ぎょうき）】。弾圧を乗り越えて民衆に仏教と社会事業（池・橋）を広め、のちに聖武天皇に招かれて【大僧正】となり大仏造立に尽力。"
                },
                new EvidenceItem
                {
                    id = "ev_ganjin",
                    title = "鑑真の戒本（かいほん）",
                    subtitle = "唐の高僧・鑑真が伝えた正統な戒律",
                    iconSymbol = "📿",
                    imageResourceName = "loc_horyuji",
                    badgeColor = new Color(0.65f, 0.25f, 0.65f),
                    description = "唐から5度の渡航失敗と失明を乗り越えて来日した鑑真の教え。東大寺に戒壇を設け、行基や聖武天皇の志を讃えた証言が記されている。",
                    examPoint = "【鑑真（がんじん）】。唐から【失明】しながらも来日し、日本の僧に正しい【戒律】を伝えた。のちに【唐招提寺】を建立。"
                }
            };
        }

        private static List<LocationData> GetNaraLocations()
        {
            return new List<LocationData>
            {
                // ロケーション①：平城京 朱雀大路（710年）
                new LocationData
                {
                    locationId = "loc_nara_heijokyo",
                    title = "① 平城京 朱雀大路（710年〜）",
                    eraYear = "西暦710年（元明天皇の平城京遷都）",
                    imageResourceName = "loc_asuka_palace",
                    bgTopColor = new Color(0.08f, 0.12f, 0.25f),
                    bgBottomColor = new Color(0.35f, 0.22f, 0.15f),
                    sceneryArt = "唐の都・長安を手本にした碁盤の目の大都市！中央を貫く朱雀大路と賑わう東市・西市",
                    introText = "【平城京（へいじょうきょう）】：710年に奈良に造営された都。唐の長安を手本とした条坊制の壮大な大路が広がっている！",
                    spots = new List<InvestigationSpot>
                    {
                        new InvestigationSpot
                        {
                            spotId = "spot_heijo_market",
                            label = "大路の市場（和同開珎の取引）",
                            icon = "🪙",
                            normalizedPos = new Vector2(0.25f, 0.45f),
                            speakerName = "ミオ",
                            dialogueLines = new string[]
                            {
                                "古文 ミオ：「見てレイくん！市場で丸くて四角い穴のあいたお金が使われているよ！」",
                                "史堂 レイ：「これは……【和同開珎（わどうかいちん）】だね！708年に発行された日本最初の流通貨幣だ！」",
                                "古文 ミオ：「唐の『開元通宝』を手本にしたんだよね。都の市で米や布の売買に使われているんだ！」"
                            },
                            rewardEvidenceId = "ev_wado"
                        },
                        new InvestigationSpot
                        {
                            spotId = "spot_heijo_board",
                            label = "朱雀門前の高札（律令の布告）",
                            icon = "📜",
                            normalizedPos = new Vector2(0.65f, 0.55f),
                            speakerName = "レイ",
                            dialogueLines = new string[]
                            {
                                "史堂 レイ：「門の前に国の決まりがびっしり書かれた板が立っているぞ。」",
                                "古文 ミオ：「これは【大宝律令（701年）】の条文だよ！二官八省の仕組みや、全国を国・郡・里に分けるきまりが定められたんだ。」",
                                "史堂 レイ：「刑罰の『律』と政治の『令』。天皇を中心とする律令国家の土台になった超重要法典だね！」"
                            },
                            rewardEvidenceId = "ev_taiho"
                        }
                    },
                    talkTopics = new List<TalkTopic>
                    {
                        new TalkTopic
                        {
                            topicId = "topic_nara_heijo",
                            title = "平城京の都市計画について",
                            dialogueLines = new string[]
                            {
                                "史堂 レイ：「平城京は本当に広いね！道路が碁盤の目のように整然と並んでいるよ。」",
                                "古文 ミオ：「710年、元明天皇の時に奈良に造営された新都だよ！唐の都【長安】をお手本にしたんだ。」",
                                "史堂 レイ：「中央に幅80メートル以上の朱雀大路があって、東市・西市の市では【和同開珎】でお買い物が行われているね！」"
                            }
                        },
                        new TalkTopic
                        {
                            topicId = "topic_nara_taiho",
                            title = "大宝律令と律令国家のしくみ",
                            dialogueLines = new string[]
                            {
                                "史堂 レイ：「701年に制定された【大宝律令】によって、天皇中心の国の形が完成したんだね。」",
                                "古文 ミオ：「中央には【二官八省】が置かれ、全国を国・郡・里に区分して、都から【国司】が派遣されたんだよ！」",
                                "史堂 レイ：「刑罰の『律』と政治の『令』。まさに法に基づいた国づくり（律令国家）の完成形だ！」"
                            }
                        }
                    }
                },

                // ロケーション②：東大寺 大仏殿建設現場（743年）
                new LocationData
                {
                    locationId = "loc_nara_daibutsu",
                    title = "② 東大寺 大仏殿建設現場（743年〜）",
                    eraYear = "西暦743年（聖武天皇の大仏造立の詔）",
                    imageResourceName = "loc_horyuji",
                    bgTopColor = new Color(0.12f, 0.10f, 0.22f),
                    bgBottomColor = new Color(0.45f, 0.35f, 0.18f),
                    sceneryArt = "巨大な大仏の鋳造工事とそびえ立つ木組み足場！都中の人々が息を呑んで見上げる聖域",
                    introText = "【東大寺 大仏殿】：聖武天皇の命により、銅の盧舎那仏（大仏）が造られている現場。疫病や社会不安を鎮める祈りが込められている。",
                    spots = new List<InvestigationSpot>
                    {
                        new InvestigationSpot
                        {
                            spotId = "spot_daibutsu_edict",
                            label = "大仏造立の御触書",
                            icon = "📜",
                            normalizedPos = new Vector2(0.40f, 0.60f),
                            speakerName = "レイ",
                            dialogueLines = new string[]
                            {
                                "史堂 レイ：「『一枝の草、一握りの土を持ち寄り、仏の力で国の平安を祈ろう』……」",
                                "古文 ミオ：「聖武天皇が出した【大仏造立の詔（743年）】だよ！当時、天然痘の流行や反乱で国中が大混乱していたんだ。」",
                                "史堂 レイ：「仏教の力で国を安定させようとした【鎮護国家（ちんごこっか）】の思想だね。各国には国分寺・国分尼寺も建てられたんだ！」"
                            },
                            rewardEvidenceId = "ev_daibutsu"
                        }
                    },
                    talkTopics = new List<TalkTopic>
                    {
                        new TalkTopic
                        {
                            topicId = "topic_nara_shomu",
                            title = "聖武天皇の『鎮護国家』と大仏造立",
                            dialogueLines = new string[]
                            {
                                "史堂 レイ：「これほど巨大な仏像を造るなんて、想像を絶する国家事業だね。」",
                                "古文 ミオ：「聖武天皇は、当時大流行した天然痘（疫病）や飢饉などの社会不安を仏教の力で鎮めようとしたんだ。」",
                                "古文 ミオ：「それを【鎮護国家（ちんごこっか）】というの。都に【東大寺】と【大仏】、各国に【国分寺・国分尼寺】を建てたんだよ！」"
                            }
                        },
                        new TalkTopic
                        {
                            topicId = "topic_nara_gyoki_talk",
                            title = "民衆の英雄・行基の協力",
                            dialogueLines = new string[]
                            {
                                "古文 ミオ：「行基先生は、弾圧を受けながらも民衆のためにため池や橋を造る社会事業を行った高僧だよ！」",
                                "史堂 レイ：「聖武天皇も行基先生の人望を認めて最高位の『大僧正』に任命し、大仏建立の協力を求めたんだね。」",
                                "古文 ミオ：「行基先生が大仏の銅を盗むはずがないよ！真実を必ず明らかにしよう！」"
                            }
                        }
                    }
                },

                // ロケーション③：行基のため池・開墾地
                new LocationData
                {
                    locationId = "loc_nara_field",
                    title = "③ 奈良郊外の農村と新開墾地（743年〜）",
                    eraYear = "西暦743年（墾田永年私財法と農民の逃亡）",
                    imageResourceName = "loc_naniwa_port",
                    bgTopColor = new Color(0.15f, 0.20f, 0.12f),
                    bgBottomColor = new Color(0.42f, 0.38f, 0.22f),
                    sceneryArt = "行基と民衆が築いたため池と広大な水田。しかし重税に喘ぎ逃げ出す農民の姿も…",
                    introText = "【農村と開墾地】：行基が民衆と開墾した土地。朝廷の重税（租・庸・調）に苦しむ農民が集まっている。",
                    spots = new List<InvestigationSpot>
                    {
                        new InvestigationSpot
                        {
                            spotId = "spot_field_farmer",
                            label = "ため池のほとりで休む逃亡農民",
                            icon = "🌾",
                            normalizedPos = new Vector2(0.25f, 0.40f),
                            speakerName = "農民",
                            dialogueLines = new string[]
                            {
                                "農民：「稲の【租】だけならまだしも……布を納める【庸】や、絹や魚を都へ運ぶ【調】が重すぎるんだ！」",
                                "農民：「何十日もかけて自力で運ばされ、年間60日もタダ働きさせられ、しまいには九州の防人にまで取られる……もう口分田にはいられねえ！」",
                                "史堂 レイ：「農民が逃げ出したのは、この過酷すぎる【租・庸・調】と【防人・雑徭】のせいだったんだ！」"
                            },
                            rewardEvidenceId = "ev_soyotyo"
                        },
                        new InvestigationSpot
                        {
                            spotId = "spot_field_konden",
                            label = "墾田永年私財法の布告板",
                            icon = "🗺️",
                            normalizedPos = new Vector2(0.55f, 0.50f),
                            speakerName = "レイ",
                            dialogueLines = new string[]
                            {
                                "史堂 レイ：「【墾田永年私財法（743年）】……新しく開墾した土地は永久に自分のものにしてよい！？」",
                                "古文 ミオ：「口分田不足を解決するための法律だけど、お金や力のある貴族や大寺院が農民を使って大土地を買い占めているの。」",
                                "史堂 レイ：「これがのちの【荘園（しょうえん）】になって、【公地公民】が崩れる大転換点になったんだね！」"
                            },
                            rewardEvidenceId = "ev_konden"
                        },
                        new InvestigationSpot
                        {
                            spotId = "spot_field_gyoki_diary",
                            label = "行基の小屋の工事記録",
                            icon = "📘",
                            normalizedPos = new Vector2(0.80f, 0.35f),
                            speakerName = "ミオ",
                            dialogueLines = new string[]
                            {
                                "古文 ミオ：「行基先生が書き残した【ため池日誌】があるわ！橋やため池をどこに造ったか克明に記されている！」",
                                "史堂 レイ：「大仏の銅や金を横領した記録なんてどこにもない！資材はすべて民衆の真心と正しい献金で賄われているぞ！」"
                            },
                            rewardEvidenceId = "ev_gyoki"
                        }
                    },
                    talkTopics = new List<TalkTopic>
                    {
                        new TalkTopic
                        {
                            topicId = "topic_nara_tax",
                            title = "農民を苦しめた三大税（租・庸・調）と防人",
                            dialogueLines = new string[]
                            {
                                "史堂 レイ：「班田収授法で口分田がもらえたのに、どうして農民は逃げ出したのかな？」",
                                "古文 ミオ：「税があまりにも過酷だったからだよ！収穫の約3%の稲を納める【租】！」",
                                "古文 ミオ：「都での労役の代わりの布を納める【庸】、地方の特産物を都まで運ぶ【調】！」",
                                "史堂 レイ：「さらに年間60日の労役【雑徭】や、3年間の北九州警備【防人】まであって、耐えきれず逃亡したんだね。」"
                            }
                        },
                        new TalkTopic
                        {
                            topicId = "topic_nara_konden",
                            title = "墾田永年私財法（743年）と荘園の始まり",
                            dialogueLines = new string[]
                            {
                                "古文 ミオ：「農民の逃亡で田んぼが荒れたため、743年に【墾田永年私財法】が出されたよ。」",
                                "史堂 レイ：「新しく開墾した土地は永久に私有してよいという法令だね。」",
                                "古文 ミオ：「でも、貴族や大寺院が貧しい農民を使って大土地を開墾し、私有地【荘園（しょうえん）】を広げていったんだ。」",
                                "史堂 レイ：「これによって、土地と人民はすべて国のものという【公地公民】が崩れていったんだね！」"
                            }
                        }
                    }
                },

                // ロケーション④：唐招提寺・鑑真の庵
                new LocationData
                {
                    locationId = "loc_nara_toshodaiji",
                    title = "④ 唐招提寺・鑑真の庵（759年〜）",
                    eraYear = "西暦759年（鑑真が唐招提寺を創建）",
                    imageResourceName = "loc_itabuki",
                    bgTopColor = new Color(0.18f, 0.12f, 0.22f),
                    bgBottomColor = new Color(0.30f, 0.25f, 0.35f),
                    sceneryArt = "静寂に包まれた天平の寺院。唐から命がけで渡海した高僧・鑑真が静かに経典を説く場所",
                    introText = "【唐招提寺（とうしょうだいじ）】：唐の高僧・鑑真が創建した寺院。失明しながらも日本の仏教に正しい戒律を授けた。",
                    spots = new List<InvestigationSpot>
                    {
                        new InvestigationSpot
                        {
                            spotId = "spot_ganjin_temple",
                            label = "鑑真が授けた戒律の書",
                            icon = "📿",
                            normalizedPos = new Vector2(0.45f, 0.50f),
                            speakerName = "ミオ",
                            dialogueLines = new string[]
                            {
                                "古文 ミオ：「鑑真和上は5回も海難事故に遭い、失明しながらも日本へ来てくださった唐の高僧なの。」",
                                "鑑真の弟子：「鑑真和上は東大寺に戒壇を設け、聖武天皇にも戒律を授けられました。そして行基大僧正の慈悲の心こそ仏の教えそのものであると仰せです。」",
                                "史堂 レイ：「この【鑑真の戒本】があれば、行基先生が正統な大仏建立の指導者であることを証明できるぞ！」"
                            },
                            rewardEvidenceId = "ev_ganjin"
                        }
                    },
                    talkTopics = new List<TalkTopic>
                    {
                        new TalkTopic
                        {
                            topicId = "topic_nara_ganjin",
                            title = "鑑真和上の不屈の渡日と戒律",
                            dialogueLines = new string[]
                            {
                                "古文 ミオ：「鑑真和上は、正しい仏教の戒律を授けるため唐から招かれた高僧だよ。」",
                                "史堂 レイ：「5回も航海が難破して失明しながら、6回目に命がけで日本へ渡ってきてくれたんだ！」",
                                "古文 ミオ：「奈良に【唐招提寺】を建てて、多くの人々に仏教の正しい教えを広めたんだよ。」"
                            }
                        },
                        new TalkTopic
                        {
                            topicId = "topic_nara_tenpyo",
                            title = "天平文化とシルクロードの国際色",
                            dialogueLines = new string[]
                            {
                                "史堂 レイ：「奈良時代の文化は、聖武天皇のころの年号をとって【天平文化（てんぴょうぶんか）】と呼ばれるね。」",
                                "古文 ミオ：「【遣唐使】が唐の先進文化をもたらし、仏教を中心とした国際色豊かな文化が花開いたんだ！」",
                                "史堂 レイ：「東大寺の【正倉院】には、シルクロードを通って伝わった宝物が大切に保存されているんだよ。」"
                            }
                        }
                    }
                }
            };
        }

        private static List<CrossExaminationRound> GetNaraCourtRounds()
        {
            return new List<CrossExaminationRound>
            {
                // 第1尋問：重税と農民逃亡の真相（運搬負担の巧妙なウソ）
                new CrossExaminationRound
                {
                    roundNumber = 1,
                    themeTitle = "第1尋問：農民逃亡の真相について",
                    witnessName = "藤原 仲麻呂",
                    witnessTitle = "奈良の権勢貴族・大納言",
                    introDialogue = new string[]
                    {
                        "藤原 仲麻呂：「フッ……朝廷の許可なく民を集める怪僧・行基め！農民たちをたぶらかし、口分田を捨てて逃亡させた罪は免れぬ！」",
                        "史堂 レイ：「行基先生が農民を逃亡させたなんてウソだ！一見もっともらしい証言の中から、小さな矛盾を見つけ出すぞ！」"
                    },
                    statements = new List<TestimonyStatement>
                    {
                        new TestimonyStatement
                        {
                            text = "① 朝廷は【班田収授法】により、6歳以上の男女に口分田を与えて生活を保障している。",
                            pressReactionLines = new string[]
                            {
                                "史堂 レイ：「待った！口分田は一生もらえるのではなく、亡くなったら国に返す決まりですよね？」",
                                "藤原 仲麻呂：「うむ、そこは律令の定めた通りだ。だが生きている間は田を耕して暮らせるのだぞ！」"
                            },
                            validEvidenceIds = new List<string>()
                        },
                        new TestimonyStatement
                        {
                            text = "② 農民に課された稲の税【租】は収穫のわずか約3%に過ぎず、重い負担ではない。",
                            pressReactionLines = new string[]
                            {
                                "史堂 レイ：「待った！たしかに稲の『租』は約3%ですが、農民の税はそれだけじゃないはずです！」",
                                "藤原 仲麻呂：「フン、もちろん布の『庸』や特産物の『調』もあることは知っているぞ。だが、次の証言を聞け！」"
                            },
                            validEvidenceIds = new List<string>()
                        },
                        new TestimonyStatement
                        {
                            text = "③ 特産物の【調】や布の【庸】も、朝廷が馬と旅費を支給して都へ運ばせていたから逃げるはずがない！",
                            pressReactionLines = new string[]
                            {
                                "史堂 レイ：「待った！本当に朝廷が運搬の旅費や馬を支給していたのですか！？」",
                                "藤原 仲麻呂：「当然だ！農民が自費で何十日も歩いて運ぶ苦労や、雑徭・防人といった重い労役など一切ないのだ！」",
                                "古文 ミオ：「今、決定的なウソをついたよレイくん！新しく追加された証言をよく見て、史料をつきつけよう！」"
                            },
                            unlockedStatementAfterPress = new TestimonyStatement
                            {
                                text = "【追加証言】農民が自力で都まで運ぶ苦労も、雑徭や防人のような過酷な労役も一切ないのだ！",
                                isAddedStatement = true,
                                pressReactionLines = new string[]
                                {
                                    "史堂 レイ：「待った！その発言、取り消せませんよ！」",
                                    "藤原 仲麻呂：「くっ…取り消す必要などない！それが朝廷の常識だ！」"
                                },
                                validEvidenceIds = new List<string> { "ev_soyotyo" }
                            },
                            validEvidenceIds = new List<string> { "ev_soyotyo" }
                        }
                    },
                    partnerHintSoft = "古文 ミオ：「レイくん！1番目と2番目は史実どおりの引っかけだよ！3番目の証言の『都への運び方』が怪しいみたい。法廷記録の中身をよく読むか【ゆさぶる】してみよう！」",
                    partnerHint = "古文 ミオ：「レイくん！特産物の【調】は農民が自費・自力で運ぶ重労働だったんだよ！3番目の証言（または追加証言）に『租・庸・調の荷札（木簡）』を【つきつける】だ！」",
                    breakthroughDialogue = new string[]
                    {
                        "史堂 レイ：「異議あり！！藤原仲麻呂さん、朝廷が馬や旅費を支給したなど真っ赤なウソです！」",
                        "藤原 仲麻呂：「な、なにィ！？そんな木簡をどこから持ってきた！？」",
                        "史堂 レイ：「この【租・庸・調の荷札】を見てください！農民たちは収穫の3%の【租】だけでなく、特産物の【調】や布の【庸】を【自費・自力】で何十日も歩いて都へ運ばされ、行き倒れまで出ていたのです！」",
                        "史堂 レイ：「さらに年間60日の【雑徭】や北九州警備3年の【防人】まで課されていた！農民が口分田を捨てたのは行基先生のせいではなく、過酷な税と労役に耐えられなかったからです！」",
                        "藤原 仲麻呂：「ぐぬぬぬ……！税の運搬の実態まで暴いてくるとは……！」"
                    },
                    summaryPoint = "✅ 第1尋問クリア：農民は『租』だけでなく、自力で運ぶ『調・庸』や『雑徭・防人』の過酷な負担に苦しみ、口分田から逃亡した！"
                },

                // 第2尋問：真犯人の動機（723年・三世一身の法 vs 743年・墾田永年私財法！ゆさぶり必須！）
                new CrossExaminationRound
                {
                    roundNumber = 2,
                    themeTitle = "第2尋問：消えた大仏資材と真犯人の動機",
                    witnessName = "藤原 仲麻呂",
                    witnessTitle = "奈良の権勢貴族・大納言",
                    introDialogue = new string[]
                    {
                        "藤原 仲麻呂：「フン、農民のことはよかろう。だが大仏造立の銅と黄金が倉から消えたのは事実！行基を疑わぬなら、私に資材を奪う動機があるとでも言うのか？」",
                        "古文 ミオ：「レイくん、今度の証言はパッと見どれもスキがなさそうだよ…！怪しいところを【待った！（ゆさぶる）】で問い詰めてボロを引き出そう！」"
                    },
                    statements = new List<TestimonyStatement>
                    {
                        new TestimonyStatement
                        {
                            text = "① 大仏造立のために全国から集められた銅と黄金の一部が、都の倉から消えているのは事実だ。",
                            pressReactionLines = new string[]
                            {
                                "史堂 レイ：「待った！その倉を管理していたのは、あなたたち朝廷の貴族ですよね？」",
                                "藤原 仲麻呂：「フッ、管理していただけで盗んではおらん。証拠もなく貴族を疑うな！」"
                            },
                            validEvidenceIds = new List<string>()
                        },
                        new TestimonyStatement
                        {
                            text = "② 一方で行基は民衆を集め、ため池や橋などの大規模な開墾工事を行っていたのも紛れもない事実だ。",
                            pressReactionLines = new string[]
                            {
                                "史堂 レイ：「待った！行基先生の工事記録を見れば、資材を着服していないことは明らかですよ！」",
                                "藤原 仲麻呂：「フン、記録などどうとでも書ける。それより私には逃亡農民を使って土地を開墾させる理由などない！」"
                            },
                            validEvidenceIds = new List<string>()
                        },
                        new TestimonyStatement
                        {
                            text = "③ 貴族である私には、逃亡農民を囲い込んで新しい土地を開墾させる動機など何一つないのだ！",
                            pressReactionLines = new string[]
                            {
                                "史堂 レイ：「待った！貴族が新しい土地を開墾すれば、莫大な財産になるじゃないですか！」",
                                "藤原 仲麻呂：「[laugh]ハッハッハ！歴史を知らぬ小僧め！723年の『三世一身の法』で、開墾した土地は三代たてば国に没収されるのだ！」",
                                "藤原 仲麻呂：「[laugh]土地の【永久私有】など法律で禁じられているのだから、貴族が土地を買い占める動機などあるはずがないわ！」",
                                "古文 ミオ：「[smile]出たよレイくん！『永久私有は禁じられている』って言った！723年の古い法律で言い逃れしてるよ！追加された証言に史料をつきつけよう！」"
                            },
                            unlockedStatementAfterPress = new TestimonyStatement
                            {
                                text = "【追加証言】開墾した土地は三代で国に返還する決まりで、土地の『永久私有』は法で禁じられているのだ！",
                                isAddedStatement = true,
                                pressReactionLines = new string[]
                                {
                                    "史堂 レイ：「待った！723年の『三世一身の法』のあと、743年に新しい法律が出たはずですよ！」",
                                    "藤原 仲麻呂：「[sweat]ぬっ…！そ、そのような法令、私は知らぬぞ！」"
                                },
                                validEvidenceIds = new List<string> { "ev_konden" }
                            },
                            validEvidenceIds = new List<string>()
                        }
                    },
                    partnerHintSoft = "古文 ミオ：「レイくん、今はどの証言にも直接の矛盾が隠れているみたい！『動機など何一つない！』と言い張る3番目の証言を【待った！（ゆさぶる）】で問い詰めてみよう！」",
                    partnerHint = "古文 ミオ：「レイくん！3番目をゆさぶって出てきた【追加証言（永久私有は禁じられている）】は723年の古いルールだよ！743年の『墾田永年私財法の布告』を【つきつける】んだ！」",
                    breakthroughDialogue = new string[]
                    {
                        "史堂 レイ：「異議あり！！藤原仲麻呂さん、それは723年（三世一身の法）の古いルールです！」",
                        "藤原 仲麻呂：「グワァァッ！？な、なんだとォッ！？」",
                        "史堂 レイ：「【743年】に朝廷が出したこの【墾田永年私財法】を見てください！新しく開墾した土地は三代限りではなく【永久に私有してよい】とルールが変わったのです！」",
                        "史堂 レイ：「さらに【行基のため池日誌】には着服の痕跡などゼロ！逃亡農民を囲い込み、消えた資材を使って大土地【荘園（しょうえん）】を広げようとした真犯人は……あなた自身だ！！」",
                        "藤原 仲麻呂：「バ、バカなァァァッ！？三世一身の法とのすり替えを見破られただとォォッ！？」"
                    },
                    summaryPoint = "✅ 第2尋問クリア：743年の『墾田永年私財法』で『三世一身の法』が改められ、開墾地の永久私有が認められたことで貴族や寺院の『荘園』が広がり、公地公民が崩れていった！"
                },

                // 第3尋問：和同開珎（708年）の年代トリック ＋ クライマックス推理3択！
                new CrossExaminationRound
                {
                    roundNumber = 3,
                    themeTitle = "第3尋問：消えた銅の行方と大仏の願い（最終尋問）",
                    witnessName = "藤原 仲麻呂",
                    witnessTitle = "絶体絶命の権勢貴族",
                    introDialogue = new string[]
                    {
                        "藤原 仲麻呂：「ええい、黙れ小僧！だが決定的な物的証拠がある！行基の工事小屋から見つかった大量の銅銭こそ、大仏の銅を盗んだ証拠だ！」",
                        "古文 ミオ：「レイくん、これが最後の尋問だよ！仲麻呂の『銅銭』の証言、年号をよく計算すると重大な矛盾が隠れてるはずだよ！」"
                    },
                    statements = new List<TestimonyStatement>
                    {
                        new TestimonyStatement
                        {
                            text = "① 行基の工事小屋から、金属でできた大量の銅銭が見つかったのは紛れもない事実だ。",
                            pressReactionLines = new string[]
                            {
                                "史堂 レイ：「待った！その銅銭は、行基先生が工事の労働者に配るための正当な給料だったんじゃないですか？」",
                                "藤原 仲麻呂：「フン、労働者に配った銭そのものが、大仏の銅を盗んで鋳造した偽銭なのだ！」"
                            },
                            validEvidenceIds = new List<string>()
                        },
                        new TestimonyStatement
                        {
                            text = "② 743年の大仏造立の詔のあと、行基が朝廷の銅を盗み出して勝手に作った『和同開珎』に違いない！",
                            pressReactionLines = new string[]
                            {
                                "史堂 レイ：「待った！『和同開珎』が743年の大仏の銅から作られたと断言するのですか！？」",
                                "藤原 仲麻呂：「そうだ！743年に大仏の銅を集める前には、そんな銅銭など都に存在しなかったはずだ！」",
                                "古文 ミオ：「[smile]年代が完全にズレてるよレイくん！『和同開珎』が発行された年号を史料で確かめてつきつけよう！」"
                            },
                            unlockedStatementAfterPress = new TestimonyStatement
                            {
                                text = "【追加証言】大仏の銅が集められた743年より前には、『和同開珎』など存在しなかったのだ！",
                                isAddedStatement = true,
                                pressReactionLines = new string[]
                                {
                                    "史堂 レイ：「待った！和同開珎の発行年は743年よりずっと前ですよ！」",
                                    "藤原 仲麻呂：「[sweat]な、なんだと…！？まさかそんなはずは…！」"
                                },
                                validEvidenceIds = new List<string> { "ev_wado" }
                            },
                            validEvidenceIds = new List<string> { "ev_wado" }
                        },
                        new TestimonyStatement
                        {
                            text = "③ ゆえに行基に大仏建立を導く資格はなく、聖武天皇も唐の高僧も彼を認めるはずがないのだ！",
                            pressReactionLines = new string[]
                            {
                                "史堂 レイ：「待った！聖武天皇も行基先生を最高位の『大僧正』に任じ、唐の鑑真和上もその慈悲を讃えていますよ！」",
                                "藤原 仲麻呂：「[sweat]ぐぬっ…！そ、それは別の話だ！まずは2番目の銅銭の証拠をどう説明する！」"
                            },
                            validEvidenceIds = new List<string>()
                        }
                    },
                    partnerHintSoft = "古文 ミオ：「レイくん！2番目の証言の『年号』に注目して！大仏造立の詔（743年）と、あの有名な銅銭が発行された年はどっちが先だったかな？」",
                    partnerHint = "古文 ミオ：「レイくん！【和同開珎】が発行されたのは【708年】！743年の大仏造立より35年も前だよ！2番目の証言（または追加証言）に『和同開珎』を【つきつける】だ！」",
                    breakthroughDialogue = new string[]
                    {
                        "史堂 レイ：「異議あり！！藤原仲麻呂さん、その推理には35年もの巨大な『年代の矛盾』があります！」",
                        "藤原 仲麻呂：「グワァァァァッ！！35年の矛盾だとォォッ！？」",
                        "史堂 レイ：「この【和同開珎】の発行年は【708年】！743年の大仏造立の詔より、なんと35年も前から平城京の市で流通していた朝廷公認の貨幣なのです！」",
                        "史堂 レイ：「行基先生の工事現場にあった和同開珎は、大仏の銅を盗んだものではなく、民衆への正規の報酬！そして唐から失明を乗り越えて来日した【鑑真】和上も、行基先生の慈悲の心を認めています！」",
                        "裁判長：「見事な論破だ！弁護人よ、最後にトドメとして示せ！聖武天皇が疫病や飢饉から国を救うため、東大寺の大仏や国分寺を建立したその仏教政治の思想を何と呼ぶ！？」"
                    },
                    finalChoice = new FinalChoiceQuestion
                    {
                        speakerName = "裁判長",
                        promptText = "【最終推理】聖武天皇が仏教の力で国家の平安を願った思想（東大寺大仏・国分寺建立）を何と呼ぶ？",
                        options = new string[]
                        {
                            "① 公地公民（こうちこうみん）",
                            "② 鎮護国家（ちんごこっか）",
                            "③ 班田収授（はんでんしゅうじゅ）"
                        },
                        correctIndex = 1,
                        wrongDialogue = new string[]
                        {
                            "藤原 仲麻呂：「[laugh]フハハ！最後の一手で間違えるとは詰めが甘いぞ小僧！」",
                            "古文 ミオ：「[think]惜しいよレイくん！『仏教の力で国を鎮め守る』という意味の四字熟語を『大仏造立の詔』から思い出して、もう一度選ぼう！」"
                        },
                        correctDialogue = new string[]
                        {
                            "史堂 レイ：「それは……【鎮護国家（ちんごこっか）】です！！聖武天皇はすべての民を救うために大仏を建て、民衆の英雄・行基先生を【大僧正】に招いたのです！」",
                            "藤原 仲麻呂：「う、うわぁぁぁぁっ！！年代の矛盾も、荘園の企みも、すべて論破されたァァ……！我が不正の帳簿が露見して失脚するぅぅ〜〜っ！！（完全敗北）」",
                            "古文 ミオ：「やったねレイくん！行基先生の無実が証明されて、大仏建立の正しい歴史が守られたよ！」",
                            "裁判長：「静粛に！これにて判決を言い渡す！行基を無罪とし、弁護人・史堂レイの完全勝訴とする！」"
                        }
                    },
                    summaryPoint = "✅ 第3尋問クリア：708年発行の『和同開珎』で年代矛盾を論破！聖武天皇は『鎮護国家』を掲げて東大寺大仏を建立し、行基を『大僧正』に任じた！"
                }
            };
        }

        // =====================================================================
        // 🌕 第3話：望月の夜、逆転の平安時代（794年〜1185年頃）
        // =====================================================================
        public static EpisodeData GetEpisode3Heian()
        {
            EpisodeData ep = new EpisodeData
            {
                episodeNumber = 3,
                episodeId = "ep3_heian",
                title = "第3話：望月の夜、逆転の平安時代",
                subtitle = "〜摂関政治の謎と国風文化〜",
                eraName = "平安時代（西暦794年〜1185年頃）",
                witnessName = "藤原 道長",
                witnessTitle = "平安の最高権力者・摂政",
                endingHeader = "🎊 完全勝訴！『逆転日本史』第3話・平安時代クリア！ 🎊",
                endingSummaryContent =
                    "📝【史堂レイ＆古文ミオの平安時代・最重要まとめノート】\n" +
                    "① 平安京と東北経営（794年〜）\n" +
                    "  ・【平安京（794年・桓武天皇）】：仏教勢力の影響を避けて京都へ遷都。「鳴くよ（794）ウグイス平安京」。\n" +
                    "  ・【坂上田村麻呂】：【征夷大将軍】に任命され、東北地方の蝦夷（えみし）を服属させて朝廷の支配を広げた。\n" +
                    "② 遣唐使廃止と国風文化（894年〜）\n" +
                    "  ・【遣唐使の停止（894年）】：【菅原道真】の建議により、衰退した唐への遣唐使を廃止（「白紙（894）に戻そう遣唐使」）。\n" +
                    "  ・【国風文化】：日本の風土や生活に合わせて発達した独自の文化。【かな文字】が生まれ、紫式部『源氏物語』、清少納言『枕草子』、紀貫之ら『古今和歌集』が誕生！\n" +
                    "  ・貴族の邸宅は【寝殿造】。阿弥陀如来に極楽往生を願う【浄土信仰】が広まり、道長の子・【藤原頼通】が宇治に【平等院鳳凰堂（1053年）】を建立した。\n" +
                    "③ 摂関政治と荘園の拡大\n" +
                    "  ・【摂関政治】：藤原氏が娘を天皇の后にし、天皇が幼い間は【摂政】、成人後は【関白】として政治を独占！\n" +
                    "  ・【藤原道長】（「望月の歌」）と子の【藤原頼通】の時代に全盛期を迎え、地方から寄進された私有地【荘園】が莫大な富を支えた。\n" +
                    "④ 武士の台頭・院政・保元・平治の乱（10世紀〜12世紀）\n" +
                    "  ・関東の【平将門の乱】・瀬戸内海の【藤原純友の乱】（承平・天慶の乱）の鎮圧で【武士】が台頭！\n" +
                    "  ・【1086年・院政の開始】：【白河上皇】が天皇を退いたあとも上皇として政治を行う【院政】を始め、藤原氏の摂関政治は衰えていった！\n" +
                    "  ・【保元の乱（1156年）・平治の乱（1159年）】：朝廷の勢力争いに源氏・平氏が動員され、勝利した【平清盛】が武士初の【太政大臣】となり【平氏政権】を樹立（摂関政治→院政→武士の世へ）！",
                evidences = GetHeianEvidences(),
                locations = GetHeianLocations(),
                courtRounds = GetHeianCourtRounds()
            };
            return ep;
        }

        private static List<EvidenceItem> GetHeianEvidences()
        {
            return new List<EvidenceItem>
            {
                new EvidenceItem
                {
                    id = "ev_heiankyo",
                    title = "平安京の造営図と征夷大将軍の任命書",
                    subtitle = "794年遷都・桓武天皇と坂上田村麻呂",
                    iconSymbol = "🏯",
                    imageResourceName = "loc_heian_palace",
                    badgeColor = new Color(0.55f, 0.25f, 0.78f),
                    description = "【794年】、桓武天皇が奈良の仏教勢力の影響を避けて政治を立て直すため京都に造営した【平安京】の都市図と、東北地方の蝦夷（えみし）へ派遣された【征夷大将軍・坂上田村麻呂】の任命書。",
                    examPoint = "【794年 平安京遷都（桓武天皇）】と【坂上田村麻呂（征夷大将軍）】。「鳴くよ（794）ウグイス平安京」でバッチリ暗記！"
                },
                new EvidenceItem
                {
                    id = "ev_kentoshi_stop",
                    title = "菅原道真の遣唐使停止建議書",
                    subtitle = "894年・唐の衰退により遣唐使を廃止",
                    iconSymbol = "✉️",
                    imageResourceName = "loc_heian_palace",
                    badgeColor = new Color(0.20f, 0.50f, 0.85f),
                    description = "【894年】、遣唐大使に任命された【菅原道真】が「唐は内乱で衰退しており、命がけで渡海してまで学ぶべきものは少ない」として朝廷へ進言した建議書。これを機に【遣唐使】が廃止（停止）され、日本独自の【国風文化】が発達する大きな契機となった。",
                    examPoint = "【894年 遣唐使の停止（菅原道真）】。「白紙（894）に戻そう遣唐使」。唐の衰退が理由で、以後は日本独自の【国風文化】が花開いた。"
                },
                new EvidenceItem
                {
                    id = "ev_kokufu_kana",
                    title = "『源氏物語』と『枕草子』の写本",
                    subtitle = "かな文字が花開かせた国風文化の名作",
                    iconSymbol = "📖",
                    imageResourceName = "loc_heian_palace",
                    badgeColor = new Color(0.85f, 0.35f, 0.55f),
                    description = "唐の漢字だけを使うのではなく、漢字をもとに日本で発明された【かな文字（ひらがな・カタカナ）】で綴られた文学の写本。紫式部の長編小説【源氏物語】、清少納言の随筆【枕草子】、紀貫之らが編さんした【古今和歌集】など、日本語の豊かな表現が花開いた。",
                    examPoint = "【かな文字】と【国風文化】！紫式部『源氏物語』・清少納言『枕草子』・紀貫之ら『古今和歌集』の3点セットはテスト超頻出！"
                },
                new EvidenceItem
                {
                    id = "ev_sekkan_kakeizu",
                    title = "藤原氏・摂関政治の系図",
                    subtitle = "摂政・関白と荘園による権力独占の仕組み",
                    iconSymbol = "👑",
                    imageResourceName = "loc_heian_palace",
                    badgeColor = new Color(0.85f, 0.65f, 0.15f),
                    description = "藤原氏が自分の娘を天皇の后（きさき）にし、生まれた子を天皇に立てて外祖父として政治を握った【摂関政治】の系図。天皇が幼い間は【摂政】、成人したあとは【関白】となって実権を独占した。さらに全国の地方豪族から寄進された私有地【荘園】が藤原氏に集中し、朝廷の給料をはるかに超える莫大な富をもたらした。",
                    examPoint = "【摂関政治】：幼時は【摂政】、成人後は【関白】として政治を独占。地方から寄進された私有地【荘園】が藤原氏の莫大な財源となった。"
                },
                new EvidenceItem
                {
                    id = "ev_byodoin",
                    title = "平等院鳳凰堂の建立記",
                    subtitle = "1053年・藤原頼通が宇治に建立した極楽浄土",
                    iconSymbol = "🏛️",
                    imageResourceName = "loc_byodoin",
                    badgeColor = new Color(0.80f, 0.45f, 0.15f),
                    description = "【1053年】、藤原道長の子である【藤原頼通（よりみち）】が京都・宇治に建立した阿弥陀堂の記録。「阿弥陀如来を信じて念仏を唱えれば、死後に極楽浄土へ往生できる」という【浄土信仰】の広まりを象徴し、極楽浄土の宮殿をこの世に再現した国風文化の傑作。",
                    examPoint = "【平等院鳳凰堂（1053年）】を建立したのは道長ではなく子の【藤原頼通】！阿弥陀如来をまつる【浄土信仰】と国風文化の代表建築。"
                },
                new EvidenceItem
                {
                    id = "ev_bushi_ran",
                    title = "承平・天慶の乱の報告書",
                    subtitle = "10世紀・平将門と藤原純友の乱と武士の台頭",
                    iconSymbol = "⚔️",
                    imageResourceName = "loc_itabuki",
                    badgeColor = new Color(0.75f, 0.20f, 0.22f),
                    description = "10世紀半ば、関東で【平将門（たいらのまさかど）】が「新皇」を名乗って反乱を起こし、瀬戸内海では【藤原純友（ふじわらのすみとも）】が海賊を率いて反乱を起こした記録（承平・天慶の乱）。都の貴族だけでは鎮圧できず、地方の有力な【武士】の力を借りてようやく平定されたことで、武士が歴史の表舞台へ台頭した。",
                    examPoint = "関東の【平将門の乱】と瀬戸内海の【藤原純友の乱】（承平・天慶の乱）。鎮圧に活躍した【武士】の力が高まり、のちの源氏・平氏へつながる！"
                },
                new EvidenceItem
                {
                    id = "ev_insei_record",
                    title = "白河上皇の院政の記録",
                    subtitle = "1086年開始・上皇による政治と摂関政治の終焉",
                    iconSymbol = "📜",
                    imageResourceName = "loc_asuka_palace",
                    badgeColor = new Color(0.30f, 0.45f, 0.78f),
                    description = "【1086年】、藤原氏と外戚関係の薄い【白河上皇】が、天皇の位を幼い子に譲って【上皇】となったあとも政治の実権を握り続けた【院政（いんせい）】の開始記録。上皇は北面の武士を警護に置き、藤原氏の摂関政治は急速に力を失って終焉へ向かった。",
                    examPoint = "【1086年 院政の開始（白河上皇）】。天皇を退いた【上皇】が実権を握る仕組みで、藤原氏の【摂関政治】が衰える決定打となった！"
                },
                new EvidenceItem
                {
                    id = "ev_hogen_heiji",
                    title = "保元・平治の乱の記録",
                    subtitle = "1156年・1159年・武士が政治の実権を握る転換点",
                    iconSymbol = "🗡️",
                    imageResourceName = "loc_itabuki",
                    badgeColor = new Color(0.82f, 0.28f, 0.18f),
                    description = "【1156年・保元の乱】と【1159年・平治の乱】の戦乱の記録。上皇・天皇・藤原氏の激しい勢力争いを解決するため源氏・平氏の武士が動員され、勝ち抜いた【平清盛】が1167年に武士として初めて【太政大臣】となった。摂関政治→院政→保元・平治の乱を経て、ついに武士が政治の実権を握る【平氏政権】の時代へと移り変わった。",
                    examPoint = "【1156年 保元の乱】・【1159年 平治の乱】！朝廷の内紛を武力で制した【平清盛】が武士初の【太政大臣】となり【平氏政権】を樹立。摂関政治→院政→武士の世へ！"
                }
            };
        }

        private static List<LocationData> GetHeianLocations()
        {
            return new List<LocationData>
            {
                // ロケーション①：平安京・大内裏（794年〜894年）
                new LocationData
                {
                    locationId = "loc_heian_dairi",
                    title = "① 平安京・大内裏（794年〜894年）",
                    eraYear = "西暦794年〜894年（平安京遷都と遣唐使の停止）",
                    imageResourceName = "loc_heian_palace",
                    bgTopColor = new Color(0.08f, 0.08f, 0.22f),
                    bgBottomColor = new Color(0.32f, 0.16f, 0.28f),
                    sceneryArt = "朱塗りの大極殿と碁盤の目に広がる京都の都！平安400年の歴史が幕を開けた朝廷の中心",
                    introText = "【平安京・大内裏（だいだいり）】：794年に桓武天皇が遷都した京都の宮殿。100年後の894年には、外交の大転換となる建議書がここに届けられた！",
                    spots = new List<InvestigationSpot>
                    {
                        new InvestigationSpot
                        {
                            spotId = "spot_heian_map",
                            label = "大極殿の造営図と将軍任命書",
                            icon = "🏯",
                            normalizedPos = new Vector2(0.26f, 0.48f),
                            speakerName = "レイ",
                            dialogueLines = new string[]
                            {
                                "史堂 レイ：「見てミオ！碁盤の目に設計された都の図面と、将軍への任命書が並んでいるよ！」",
                                "古文 ミオ：「これは【794年】に【桓武天皇】が京都に造った【平安京】の造営図だね！奈良の仏教勢力の影響を避けて政治を立て直すために遷都したんだ。」",
                                "史堂 レイ：「それにこっちは【坂上田村麻呂】を【征夷大将軍】に任命した文書だ！東北地方の蝦夷を服属させるため派遣されたんだね！」"
                            },
                            rewardEvidenceId = "ev_heiankyo"
                        },
                        new InvestigationSpot
                        {
                            spotId = "spot_heian_kentoshi",
                            label = "遣唐大使・菅原道真の建議書",
                            icon = "✉️",
                            normalizedPos = new Vector2(0.68f, 0.54f),
                            speakerName = "ミオ",
                            dialogueLines = new string[]
                            {
                                "古文 ミオ：「あっ！『唐は内乱で衰えているため、遣唐使の派遣を停止すべきである』と書かれた書状があるわ！」",
                                "史堂 レイ：「差出人は【菅原道真】、年号は【894年】……『白紙（894）に戻そう遣唐使』だ！」",
                                "古文 ミオ：「この建議で【遣唐使】が廃止されて、唐の真似から離れた日本独自の【国風文化】が花開くきっかけになったんだよ！」"
                            },
                            rewardEvidenceId = "ev_kentoshi_stop"
                        }
                    },
                    talkTopics = new List<TalkTopic>
                    {
                        new TalkTopic
                        {
                            topicId = "topic_heian_kanmu",
                            title = "平安京遷都（794年・桓武天皇）と坂上田村麻呂",
                            dialogueLines = new string[]
                            {
                                "史堂 レイ：「794年、桓武天皇は奈良の平城京から京都の【平安京】へ都を移したんだね。」",
                                "古文 ミオ：「そう！『鳴くよ（794）ウグイス平安京』で覚えるよ。仏教寺院の強い政治的影響を断ち切って、律令政治を立て直すのが目的だったんだ。」",
                                "史堂 レイ：「さらに東北地方の蝦夷（えみし）に対しては、【坂上田村麻呂】を【征夷大将軍】に任命して派遣し、胆沢城などを築いたんだね！」"
                            }
                        },
                        new TalkTopic
                        {
                            topicId = "topic_heian_michizane",
                            title = "894年・菅原道真と遣唐使廃止の理由",
                            dialogueLines = new string[]
                            {
                                "古文 ミオ：「奈良時代まで続いていた【遣唐使】だけど、894年に【菅原道真】の建議によって停止（廃止）されたのよ。」",
                                "史堂 レイ：「どうしてやめたのかな？航海が危険だっただけじゃないよね？」",
                                "古文 ミオ：「うん！当時の中国・唐が内乱で衰退していて、命がけで渡っても学ぶものが少なくなったからなんだ。これをきっかけに日本独自の【国風文化】が発展したよ！」"
                            }
                        }
                    }
                },

                // ロケーション②：土御門殿・寝殿造（1008年頃）
                new LocationData
                {
                    locationId = "loc_heian_tsuchimikado",
                    title = "② 土御門殿・寝殿造（1008年頃）",
                    eraYear = "西暦1008年頃（藤原道長の全盛期と国風文化）",
                    imageResourceName = "loc_heian_palace",
                    bgTopColor = new Color(0.14f, 0.08f, 0.24f),
                    bgBottomColor = new Color(0.40f, 0.22f, 0.25f),
                    sceneryArt = "満月が池に映える豪華な寝殿造の邸宅！十二単の女房たちがかな文字の物語を綴る雅な世界",
                    introText = "【土御門殿（つちみかどどの）】：藤原道長の豪華な寝殿造の邸宅。清少納言や紫式部ら才女が彩る国風文化と、摂関政治の秘密が息づく場所！",
                    spots = new List<InvestigationSpot>
                    {
                        new InvestigationSpot
                        {
                            spotId = "spot_heian_kana",
                            label = "御簾の奥の美しいかな文字の写本",
                            icon = "📖",
                            normalizedPos = new Vector2(0.28f, 0.44f),
                            speakerName = "清少納言",
                            dialogueLines = new string[]
                            {
                                "清少納言：「あら、珍しい装いの旅人さんね。御簾の奥で熱心に見ているのは、わたしたち女房が【かな文字】で綴った写本かしら？」",
                                "古文 ミオ：「わぁっ！あなたは『枕草子』を書いた【清少納言】さんですね！？なめらかなかな文字の写本に感動していたんです！」",
                                "清少納言：「ふふっ、『春はあけぼの』から始まるわたしの随筆【枕草子】に、お隣の道長さまにお仕えする紫式部さんの長編物語【源氏物語】、そして【古今和歌集】――」",
                                "清少納言：「唐の漢字をなぞるだけでは表せない、日本の四季と宮中の機微を映し出す【かな文字】こそ、この時代が誇る宝物なのよ。」",
                                "史堂 レイ：「ありがとうございます清少納言さん！この写本があれば、道長さんの『唐の漢字だけ』というウソを完璧に論破できそうだ！」"
                            },
                            rewardEvidenceId = "ev_kokufu_kana"
                        },
                        new InvestigationSpot
                        {
                            spotId = "spot_heian_kakeizu",
                            label = "文箱に隠された藤原氏の極秘系図と荘園台帳",
                            icon = "👑",
                            normalizedPos = new Vector2(0.70f, 0.52f),
                            speakerName = "レイ",
                            dialogueLines = new string[]
                            {
                                "史堂 レイ：「これは藤原氏の家系図と、全国の土地台帳だ！娘たちを次々と天皇の后にしているぞ！」",
                                "古文 ミオ：「生まれた皇子が幼いうちは【摂政】、成人したあとは【関白】としてずっと政治を独占する【摂関政治】の仕組みだね！」",
                                "史堂 レイ：「しかも台帳には地方豪族から寄進された私有地【荘園】がびっしり！朝廷の給料どころじゃない莫大な富の正体はこれだったんだ！」"
                            },
                            rewardEvidenceId = "ev_sekkan_kakeizu"
                        }
                    },
                    talkTopics = new List<TalkTopic>
                    {
                        new TalkTopic
                        {
                            topicId = "topic_heian_kokufu",
                            title = "かな文字と女流文学（源氏物語・枕草子・古今和歌集）",
                            dialogueLines = new string[]
                            {
                                "古文 ミオ：「894年の遣唐使廃止のあと、漢字をもとにして日本独自の【かな文字（ひらがな・カタカナ）】が発達したんだよ。」",
                                "史堂 レイ：「おかげで貴族の女性たちが大活躍して、紫式部が【源氏物語】を、清少納言が【枕草子】を書いたんだね！」",
                                "古文 ミオ：「さらに天皇の命で紀貫之らが編さんした【古今和歌集】も国風文化の超重要作品だよ！」"
                            }
                        },
                        new TalkTopic
                        {
                            topicId = "topic_heian_sekkan",
                            title = "摂関政治の仕組みと寝殿造の暮らし",
                            dialogueLines = new string[]
                            {
                                "史堂 レイ：「池や庭を南側に配して、渡り廊下で建物を結ぶこの邸宅が【寝殿造（しんでんづくり）】だね。」",
                                "古文 ミオ：「こんな豪華な暮らしを支えたのが【摂関政治】と【荘園】だよ。天皇が幼い時は【摂政】、成人後は【関白】となって実権を握り続けたの。」",
                                "史堂 レイ：「地方の有力者たちが税を免れるために藤原氏へ土地（荘園）を寄進したから、富がどんどん集中したんだね！」"
                            }
                        },
                        new TalkTopic
                        {
                            topicId = "topic_heian_seishonagon",
                            title = "清少納言に聞く：『枕草子』と宮中の女房文学",
                            dialogueLines = new string[]
                            {
                                "清少納言：「道長さまの華やかな土御門殿も立派だけれど、わたしがお仕えした中宮・定子さまのサロンも、機知と和歌が飛び交う最高に『をかし』な空間だったのよ。」",
                                "史堂 レイ：「道長さんの娘・彰子に仕えた紫式部さんと、道長さんの兄・道隆の娘・定子に仕えた清少納言さんが、それぞれの後宮で文学を競い合ったんですね！」",
                                "清少納言：「ええ！権力を争う殿方たちも、才気あふれる女房を競って招いたからこそ、【枕草子】や【源氏物語】みたいな女房文学が一気に花開いたの。」",
                                "古文 ミオ：「藤原道長さんの全盛期は、摂関政治の駆け引きと同時に、日本独自の【国風文化】が最も輝いた時代でもあったんだね！」"
                            }
                        }
                    }
                },

                // ロケーション③：宇治・平等院鳳凰堂（1053年）
                new LocationData
                {
                    locationId = "loc_heian_byodoin",
                    title = "③ 宇治・平等院鳳凰堂（1053年）",
                    eraYear = "西暦1053年（藤原頼通と浄土信仰）",
                    imageResourceName = "loc_byodoin",
                    bgTopColor = new Color(0.22f, 0.12f, 0.18f),
                    bgBottomColor = new Color(0.48f, 0.28f, 0.14f),
                    sceneryArt = "夕陽に照らされ阿字池に左右対称に映る鳳凰堂！極楽浄土の宮殿をこの世に再現した国宝",
                    introText = "【宇治・平等院鳳凰堂】：1053年、藤原道長の子・藤原頼通が建立した阿弥陀堂。10円硬貨の表にも描かれる国風文化と浄土信仰の象徴！",
                    spots = new List<InvestigationSpot>
                    {
                        new InvestigationSpot
                        {
                            spotId = "spot_heian_byodoin",
                            label = "阿弥陀堂の建立記（1053年）",
                            icon = "🏛️",
                            normalizedPos = new Vector2(0.48f, 0.52f),
                            speakerName = "レイ",
                            dialogueLines = new string[]
                            {
                                "史堂 レイ：「見てミオ！10円玉の表に描かれているあの建物だ！建立記には【1053年】と記されているぞ！」",
                                "古文 ミオ：「建てたのは藤原道長じゃなくて、その子の【藤原頼通（よりみち）】だよ！ここ、テストで道長と引っかけてよく出るから要注意！」",
                                "史堂 レイ：「中には定朝が作った阿弥陀如来像が安置されている。死後に極楽浄土へ行くことを願う【浄土信仰】の結晶だね！」"
                            },
                            rewardEvidenceId = "ev_byodoin"
                        }
                    },
                    talkTopics = new List<TalkTopic>
                    {
                        new TalkTopic
                        {
                            topicId = "topic_heian_jodo",
                            title = "浄土信仰と阿弥陀如来・平等院鳳凰堂",
                            dialogueLines = new string[]
                            {
                                "古文 ミオ：「平安時代の中ごろから『世の中が乱れ仏の教えが衰える（末法）』という不安が広がって、【浄土信仰】が大流行したんだよ。」",
                                "史堂 レイ：「阿弥陀如来にすがって念仏を唱えれば、死後に極楽浄土へ生まれ変われるという教えだね。」",
                                "古文 ミオ：「その極楽浄土をこの世に再現しようと建てられたのが【平等院鳳凰堂（1053年）】なの！」"
                            }
                        },
                        new TalkTopic
                        {
                            topicId = "topic_heian_yorimichi",
                            title = "テスト頻出！藤原道長と子・藤原頼通の違い",
                            dialogueLines = new string[]
                            {
                                "史堂 レイ：「『この世をば 我が世とぞ思ふ…』の望月の歌を詠んだのが父の【藤原道長】で、宇治に【平等院鳳凰堂】を建てたのが子の【藤原頼通】だね！」",
                                "古文 ミオ：「その通り！道長と頼通の2代にわたって摂関政治は全盛期を迎えたんだ。でも頼通の時代には娘に皇子が生まれず、やがて摂関政治に陰りが見え始めるんだよ。」"
                            }
                        }
                    }
                },

                // ロケーション④：地方の荘園と武士の館（10世紀〜1159年）
                new LocationData
                {
                    locationId = "loc_heian_bushi",
                    title = "④ 地方の荘園と武士の館（10世紀〜1159年）",
                    eraYear = "10世紀〜1159年（武士の台頭・院政・保元・平治の乱）",
                    imageResourceName = "loc_itabuki",
                    bgTopColor = new Color(0.16f, 0.12f, 0.14f),
                    bgBottomColor = new Color(0.32f, 0.22f, 0.14f),
                    sceneryArt = "鎧兜と弓矢を携えた武士たちが集う地方の館！都の貴族政治を揺るがす新しい時代の息吹",
                    introText = "【地方の荘園と武士の館】：都から離れた地方では、自ら武装して土地を守る『武士』が力を蓄え、陰陽師・安倍晴明は星の巡りから摂関政治の終焉と武士の世の到来を見通していた！",
                    spots = new List<InvestigationSpot>
                    {
                        new InvestigationSpot
                        {
                            spotId = "spot_heian_bushi_ran",
                            label = "承平・天慶の乱の戦況報告書",
                            icon = "⚔️",
                            normalizedPos = new Vector2(0.24f, 0.44f),
                            speakerName = "レイ",
                            dialogueLines = new string[]
                            {
                                "史堂 レイ：「関東で【平将門】が『新皇』を名乗って反乱を起こし、瀬戸内海では【藤原純友】が海賊を率いて反乱を起こした記録だ！」",
                                "古文 ミオ：「10世紀の【承平・天慶の乱】だね！朝廷の貴族だけでは全く歯が立たず、地方の有力な【武士】の力を借りてやっと鎮圧できたんだよ！」",
                                "史堂 レイ：「ここから武士の存在感が一気に高まって、やがて源氏や平氏の武士団へと成長していくんだね！」"
                            },
                            rewardEvidenceId = "ev_bushi_ran"
                        },
                        new InvestigationSpot
                        {
                            spotId = "spot_heian_insei",
                            label = "1086年・白河上皇の院政開始の布告",
                            icon = "📜",
                            normalizedPos = new Vector2(0.54f, 0.52f),
                            speakerName = "ミオ",
                            dialogueLines = new string[]
                            {
                                "古文 ミオ：「レイくん、決定的な記録を見つけたわ！【1086年】、【白河上皇】が天皇の位を譲ったあとも政治を執り行う【院政】を始めた記録よ！」",
                                "史堂 レイ：「藤原氏と縁の薄い天皇が上皇として実権を握ることで、藤原氏の【摂関政治】は一気に衰えていったんだね！」",
                                "古文 ミオ：「道長の『望月の栄華は永遠だ』という主張を真っ向から打ち砕く切り札になるよ！」"
                            },
                            rewardEvidenceId = "ev_insei_record"
                        },
                        new InvestigationSpot
                        {
                            spotId = "spot_heian_hogen_heiji",
                            label = "陰陽師・安倍晴明の星読み巻物（保元・平治の乱）",
                            icon = "🗡️",
                            normalizedPos = new Vector2(0.80f, 0.36f),
                            speakerName = "安倍晴明",
                            dialogueLines = new string[]
                            {
                                "安倍晴明：「……星々の巡りに導かれ、時の狭間から来られたか。私は陰陽師・【安倍晴明】。道長殿の望月の先に待つ『真の転換点』をこの巻物に記しておいた。」",
                                "史堂 レイ：「あ、伝説の大陰陽師・安倍晴明！？巻物に書いてあるのは……【1156年・保元の乱】と【1159年・平治の乱】の記録だ！」",
                                "安倍晴明：「白河上皇の【院政】のあと、上皇・天皇・藤原氏の権力争いを決着づけたのは都の貴族ではなく、源氏と平氏の【武士】の力よ。」",
                                "古文 ミオ：「その戦乱を勝ち抜いた【平清盛】が1167年に武士として初めて【太政大臣】になり、【平氏政権】を樹立するんだね！摂関政治→院政→保元・平治の乱→武士の世へ――歴史の大きな流れが全部つながったよ！」",
                                "安倍晴明：「ふっ……その【保元・平治の乱の記録】を携えて法廷へ行くがよい。満ちた月はいずれ必ず欠けるものだとな。」"
                            },
                            rewardEvidenceId = "ev_hogen_heiji"
                        }
                    },
                    talkTopics = new List<TalkTopic>
                    {
                        new TalkTopic
                        {
                            topicId = "topic_heian_bushi",
                            title = "武士の誕生と承平・天慶の乱（平将門・藤原純友）",
                            dialogueLines = new string[]
                            {
                                "史堂 レイ：「どうして平安時代に『武士』が生まれたのかな？」",
                                "古文 ミオ：「地方の政治が乱れて治安が悪くなったから、有力な農民や豪族が自分の土地（荘園など）を守るために武装したのが【武士】の始まりだよ。」",
                                "史堂 レイ：「関東の【平将門の乱】や瀬戸内海の【藤原純友の乱】を鎮圧したことで、朝廷も武士の軍事力を頼るようになったんだね！」"
                            }
                        },
                        new TalkTopic
                        {
                            topicId = "topic_heian_insei",
                            title = "1086年・白河上皇の院政と摂関政治の終わり",
                            dialogueLines = new string[]
                            {
                                "古文 ミオ：「1086年、藤原氏と外戚関係のなかった【白河上皇】が、位を譲って上皇となったあとも政治の実権を握る【院政】を始めたんだよ。」",
                                "史堂 レイ：「これで藤原氏が摂政や関白になっても思い通りに政治ができなくなり、【摂関政治】は終わりを迎えたんだね！」",
                                "古文 ミオ：「しかも上皇は『北面の武士』として武士を都の警備に雇ったから、ますます武士の時代へ近づいていったんだよ！」"
                            }
                        },
                        new TalkTopic
                        {
                            topicId = "topic_heian_seimei",
                            title = "安倍晴明に聞く：星読みが告げる院政と武士の時代",
                            dialogueLines = new string[]
                            {
                                "安倍晴明：「陰陽道の理（ことわり）において、陰と陽は絶えず移り変わる。道長殿は『望月の欠けたることもなし』と誇るが、満月は満ちきった瞬間から欠け始めるものよ。」",
                                "史堂 レイ：「星読みで見ると、藤原氏の摂関政治の先はどうなっていくんですか？」",
                                "安倍晴明：「まず1086年、【白河上皇】の【院政】によって摂関政治の輝きは陰る。そして上皇と天皇・貴族の対立が極まった1156年の【保元の乱】、1159年の【平治の乱】で、都の星は完全に塗り替わるのだ。」",
                                "古文 ミオ：「二つの乱で軍事力を示した【平清盛】が武士初の【太政大臣】となって【平氏政権】を築き、やがて鎌倉幕府へと続く『武士の世』が開かれるんだね！」",
                                "安倍晴明：「うむ。摂関政治から院政へ、そして保元・平治の乱を経て武士の時代へ――その大いなる星の巡りを、道長殿にしかと突きつけてやるがよい。」"
                            }
                        }
                    }
                }
            };
        }

        private static List<CrossExaminationRound> GetHeianCourtRounds()
        {
            return new List<CrossExaminationRound>
            {
                // 第1尋問：平安京と国風文化・遣唐使
                new CrossExaminationRound
                {
                    roundNumber = 1,
                    themeTitle = "第1尋問：平安京と国風文化の真実について",
                    witnessName = "藤原 道長",
                    witnessTitle = "平安の最高権力者・摂政",
                    introDialogue = new string[]
                    {
                        "藤原 道長：「ふふふ……ようこそ雅なる平安の法廷へ。だが現代の小僧に、我が平安王朝の栄華と文化の真実が理解できるかな？」",
                        "史堂 レイ：「見事な余裕っぷりだな……！でも史実の中に巧妙なウソを混ぜてくるはず。法廷記録と突き合わせて矛盾を暴くぞ！」"
                    },
                    statements = new List<TestimonyStatement>
                    {
                        new TestimonyStatement
                        {
                            text = "① 794年、桓武天皇は仏教勢力の影響を避けて政治を立て直すため、京都に【平安京】を造営された。",
                            pressReactionLines = new string[]
                            {
                                "史堂 レイ：「待った！794年の平安京遷都は『鳴くよ（794）ウグイス平安京』、たしかに桓武天皇の功績ですね。」",
                                "藤原 道長：「そうだとも。ここまでは紛れもない史実だ。次の証言もしっかり聞くがいい。」"
                            },
                            validEvidenceIds = new List<string>()
                        },
                        new TestimonyStatement
                        {
                            text = "② 桓武天皇は東北地方の蝦夷に対し、【坂上田村麻呂】を【征夷大将軍】として派遣し朝廷の威光を示した。",
                            pressReactionLines = new string[]
                            {
                                "史堂 レイ：「待った！坂上田村麻呂が征夷大将軍に任じられたのも史料通りです。」",
                                "藤原 道長：「うむ、武勇に優れた見事な将軍であった。そしてその後に花開いたのが、我が平安貴族の文化よ！」"
                            },
                            validEvidenceIds = new List<string>()
                        },
                        new TestimonyStatement
                        {
                            text = "③ 10世紀の平安文化が栄えたのは、遣唐使を休まず送り続け、唐の漢字だけを真似たおかげなのだ！",
                            pressReactionLines = new string[]
                            {
                                "史堂 レイ：「待った！10世紀も遣唐使を休まず送り続け、唐の漢字だけで文化を作ったと言うのですか！？」",
                                "藤原 道長：「[laugh]当然だ！894年以降も遣唐使は廃止されず、宮廷の文学もすべて唐の漢字のみで書かれたのだ！」",
                                "古文 ミオ：「[smile]決定的なウソが出たよレイくん！『894年以降も廃止されず漢字のみ』という追加証言に史料をつきつけよう！」"
                            },
                            unlockedStatementAfterPress = new TestimonyStatement
                            {
                                text = "【追加証言】894年以降も遣唐使は廃止されず、平安の文学もすべて唐の漢字のみで書かれたのだ！",
                                isAddedStatement = true,
                                pressReactionLines = new string[]
                                {
                                    "史堂 レイ：「待った！894年といえば、あの有名な人物が朝廷へ建議書を出した年のはずですよ！」",
                                    "藤原 道長：「[sweat]ぬっ……！そ、そのような建議書など知らぬわ！」"
                                },
                                validEvidenceIds = new List<string> { "ev_kentoshi_stop", "ev_kokufu_kana" }
                            },
                            validEvidenceIds = new List<string> { "ev_kentoshi_stop", "ev_kokufu_kana" }
                        }
                    },
                    partnerHintSoft = "古文 ミオ：「レイくん！1番目と2番目は史実どおりだよ！3番目の『遣唐使を休まず送り続け、漢字だけを真似た』って本当かな？【ゆさぶる】するか法廷記録を確かめてみよう！」",
                    partnerHint = "古文 ミオ：「レイくん！894年に菅原道真の建議で【遣唐使】は廃止され、日本独自の【かな文字】が生まれたんだよ！3番目の証言（または追加証言）に『菅原道真の遣唐使停止建議書』か『『源氏物語』と『枕草子』の写本』を【つきつける】だ！」",
                    breakthroughDialogue = new string[]
                    {
                        "史堂 レイ：「異議あり！！藤原道長さん、10世紀の平安文化は遣唐使や唐の漢字だけの真似ではありません！」",
                        "藤原 道長：「な、なにィ！？そんな建議書と写本をどこから持ってきた！？」",
                        "史堂 レイ：「【894年】、【菅原道真】の建議により、衰退した唐への【遣唐使】は廃止されました！『白紙（894）に戻そう遣唐使』です！」",
                        "史堂 レイ：「そして唐の影響を離れたからこそ、日本独自の【かな文字】が発明され、紫式部の【源氏物語】や清少納言の【枕草子】、さらに【古今和歌集】や【寝殿造】といった雅な文化が花開いたのです！」",
                        "藤原 道長：「ぐぬぬぬ……！遣唐使の停止とかな文字の誕生まで見抜いてくるとは、ただの小僧ではないな……！」"
                    },
                    summaryPoint = "✅ 第1尋問クリア：894年に菅原道真の建議で『遣唐使』が停止され、『かな文字』による『源氏物語』『枕草子』『古今和歌集』など日本独自の文化が花開いた！"
                },

                // 第2尋問：摂関政治の仕掛け（ゆさぶり必須！）
                new CrossExaminationRound
                {
                    roundNumber = 2,
                    themeTitle = "第2尋問：摂関政治と莫大な富の仕掛け",
                    witnessName = "藤原 道長",
                    witnessTitle = "平安の最高権力者・摂政",
                    introDialogue = new string[]
                    {
                        "藤原 道長：「フン、文化の話はよかろう。だが我が藤原氏が朝廷で栄えているのは、ひとえに天皇をお支えする誠実な奉仕の賜物よ！」",
                        "古文 ミオ：「レイくん、今度の証言は一見どれももっともらしいよ…！怪しい証言を【待った！（ゆさぶる）】で問い詰めてボロを引き出そう！」"
                    },
                    statements = new List<TestimonyStatement>
                    {
                        new TestimonyStatement
                        {
                            text = "① 私は娘を天皇の后（きさき）に立て、生まれた御子が幼い間は【摂政】として政をお支えしただけだ。",
                            pressReactionLines = new string[]
                            {
                                "史堂 レイ：「待った！娘を次々と天皇の后にし、外祖父として実権を握ったことは認めるんですね？」",
                                "藤原 道長：「うむ、天皇が幼い間にお助けする『摂政』は正統な役職よ。何も後ろめたいことはない！」"
                            },
                            validEvidenceIds = new List<string>()
                        },
                        new TestimonyStatement
                        {
                            text = "② 宇治に建つ【平等院鳳凰堂】も、阿弥陀如来に極楽往生を願う【浄土信仰】の清らかな結晶に過ぎぬ。",
                            pressReactionLines = new string[]
                            {
                                "史堂 レイ：「待った！たしかに平等院鳳凰堂は浄土信仰の象徴ですね……ところで、あれを建てたのは本当にあなたですか？」",
                                "藤原 道長：「[sweat]むっ…あれは私ではなく子の【藤原頼通】が1053年に建立した堂だが、浄土信仰の結晶であることに変わりはなかろう！」"
                            },
                            validEvidenceIds = new List<string>()
                        },
                        new TestimonyStatement
                        {
                            text = "③ 我ら藤原氏は朝廷の正しい給料だけで暮らしており、権力や土地を独占する仕掛けなど何一つないのだ！",
                            pressReactionLines = new string[]
                            {
                                "史堂 レイ：「待った！天皇が成人されたあとの政治や、全国の土地からの莫大な収入はどうなっているんですか！？」",
                                "藤原 道長：「[laugh]ハッハッハ！天皇が成人したあとに政治を握る『関白』など存在せぬし、地方から寄進される私有地『荘園』なども一つも持っておらんわ！」",
                                "古文 ミオ：「[smile]出たよレイくん！『成人後の関白など存在せず荘園もない』って言った！新しく追加された証言に系図をつきつけよう！」"
                            },
                            unlockedStatementAfterPress = new TestimonyStatement
                            {
                                text = "【追加証言】天皇が成人したあとの『関白』など存在せず、寄進された私有地『荘園』も持っていないのだ！",
                                isAddedStatement = true,
                                pressReactionLines = new string[]
                                {
                                    "史堂 レイ：「待った！『関白』も『荘園』もないと言い切るのですね！？」",
                                    "藤原 道長：「[sweat]も、もちろんだ！証拠があるならこの場に出してみろ！」"
                                },
                                validEvidenceIds = new List<string> { "ev_sekkan_kakeizu" }
                            },
                            validEvidenceIds = new List<string>()
                        }
                    },
                    partnerHintSoft = "古文 ミオ：「レイくん、今はどの証言にも直接の矛盾が隠されているよ！『権力や土地を独占する仕掛けなどない！』と言い張る3番目の証言を【待った！（ゆさぶる）】で問い詰めてみよう！」",
                    partnerHint = "古文 ミオ：「レイくん！3番目をゆさぶって出てきた【追加証言（関白は存在せず荘園もない）】が真っ赤なウソだよ！追加証言に『藤原氏・摂関政治の系図』を【つきつける】んだ！」",
                    breakthroughDialogue = new string[]
                    {
                        "史堂 レイ：「異議あり！！藤原道長さん、朝廷の給料だけだなんて真っ赤なウソです！」",
                        "藤原 道長：「グワァァッ！？そ、それは我が家の極秘の系図と荘園台帳ではないかァァッ！？」",
                        "史堂 レイ：「この【藤原氏・摂関政治の系図】を見てください！天皇が幼い間は【摂政】、そして成人したあとも【関白】として政治を独占する――これこそが【摂関政治】の仕掛けです！」",
                        "史堂 レイ：「さらに全国の地方豪族から税を免れるために寄進された私有地【荘園】が藤原氏へ集中し、莫大な富を独占していたのです！ちなみに先ほど挙げた宇治の【平等院鳳凰堂（1053年）】を建てたのもあなたではなく、その栄華を受け継いだ子の【藤原頼通】の時代です！」",
                        "藤原 道長：「バ、バカなァァァッ！？摂政と関白の二段構えも、荘園の財源も、子の頼通の平等院まで見抜かれただとォォッ！？」"
                    },
                    summaryPoint = "✅ 第2尋問クリア：天皇が幼少時は『摂政』、成人後は『関白』として政治を独占する『摂関政治』と寄進された『荘園』が藤原氏の富を支えた！平等院鳳凰堂は子・藤原頼通が建立！"
                },

                // 第3尋問：望月の永遠を砕く・武士と院政 ＋ 最終推理3択！
                new CrossExaminationRound
                {
                    roundNumber = 3,
                    themeTitle = "第3尋問：望月の永遠を砕け！武士と院政（最終尋問）",
                    witnessName = "藤原 道長",
                    witnessTitle = "揺らぐ最高権力者",
                    introDialogue = new string[]
                    {
                        "藤原 道長：「くっ……だがな小僧！たとえ摂関政治の仕組みを暴こうとも、我が藤原一族の栄華と貴族の支配は満月のごとく永遠に揺るがぬのだ！」",
                        "古文 ミオ：「レイくん、いよいよ最後の尋問だよ！『永遠に揺るがない』と言い張る道長さんの証言に、歴史の転換点を示す切り札をつきつけよう！」"
                    },
                    statements = new List<TestimonyStatement>
                    {
                        new TestimonyStatement
                        {
                            text = "① 『この世をば 我が世とぞ思ふ 望月の 欠けたることも なしと思へば』――我が栄華は満月のごとく完璧よ！",
                            pressReactionLines = new string[]
                            {
                                "史堂 レイ：「待った！たしかにその『望月の歌』は、道長さんの全盛期を象徴する有名な和歌ですね。」",
                                "藤原 道長：「[laugh]ハッハッハ！三人の娘を后にした夜に詠んだ名歌よ！この満月は二度と欠けることはないのだ！」"
                            },
                            validEvidenceIds = new List<string>()
                        },
                        new TestimonyStatement
                        {
                            text = "② 地方も都の貴族だけで完璧に治めており、朝廷のほかに武力や実力を持つ者など決して現れぬ！",
                            pressReactionLines = new string[]
                            {
                                "史堂 レイ：「待った！本当に地方の反乱も貴族だけで完璧に鎮圧できたのですか！？」",
                                "藤原 道長：「[laugh]当然だ！関東の平将門の乱も瀬戸内海の藤原純友の乱も都の貴族だけで鎮圧した！武士など不要なのだ！」",
                                "古文 ミオ：「[smile]そこが大ウソだよレイくん！追加証言に『承平・天慶の乱の報告書』をつきつけて武士の台頭を証明しよう！」"
                            },
                            unlockedStatementAfterPress = new TestimonyStatement
                            {
                                text = "【追加証言】平将門の乱も藤原純友の乱も都の貴族だけで鎮圧しており、武士など不要なのだ！",
                                isAddedStatement = true,
                                pressReactionLines = new string[]
                                {
                                    "史堂 レイ：「待った！貴族だけで将門・純友の乱を鎮圧したと言い切るんですね！」",
                                    "藤原 道長：「[sweat]う、うむ！貴族の威光の前では反乱など一捻りよ！」"
                                },
                                validEvidenceIds = new List<string> { "ev_bushi_ran", "ev_hogen_heiji" }
                            },
                            validEvidenceIds = new List<string> { "ev_bushi_ran", "ev_hogen_heiji" }
                        },
                        new TestimonyStatement
                        {
                            text = "③ そして藤原氏の【摂関政治】はこれからも永遠に続き、その権力が衰えることなど決してないのだ！",
                            pressReactionLines = new string[]
                            {
                                "史堂 レイ：「待った！天皇が位を譲ったあとに、藤原氏を通さず自ら政治を執る仕組みが生まれるはずですよ！」",
                                "藤原 道長：「[laugh]フン、馬鹿なことを申すな！天皇を退いた上皇が政治を行う仕組みなど、この国には存在しないのだ！」",
                                "古文 ミオ：「[smile]ボロが出たよレイくん！『上皇が政治を行う仕組みなど存在しない』という追加証言に、1086年の記録をつきつけよう！」"
                            },
                            unlockedStatementAfterPress = new TestimonyStatement
                            {
                                text = "【追加証言】天皇を退いた上皇が政治を行う仕組みなど存在しないのだ！",
                                isAddedStatement = true,
                                pressReactionLines = new string[]
                                {
                                    "史堂 レイ：「待った！1086年に白河上皇が始めた新しい政治をご存じないのですか！？」",
                                    "藤原 道長：「[sweat]な、なにィ……！？上皇が政治を行うだと！？」"
                                },
                                validEvidenceIds = new List<string> { "ev_insei_record" }
                            },
                            validEvidenceIds = new List<string> { "ev_insei_record", "ev_hogen_heiji" }
                        }
                    },
                    partnerHintSoft = "古文 ミオ：「レイくん！2番目の『貴族だけで地方を治めた』か、3番目の『摂関政治は永遠に続く』のどちらかを【ゆさぶる】して、武士の台頭や院政・保元平治の乱の記録と照らし合わせてみよう！」",
                    partnerHint = "古文 ミオ：「レイくん！2番目（またはその追加証言）に『承平・天慶の乱の報告書』か『保元・平治の乱の記録』を【つきつける】か、3番目（またはその追加証言）に『白河上皇の院政の記録』を【つきつける】だ！」",
                    breakthroughDialogue = new string[]
                    {
                        "史堂 レイ：「異議あり！！藤原道長さん、満月は永遠ではありません――安倍晴明さんが見通した通り、新しい時代はもう動き出しています！」",
                        "藤原 道長：「グワァァァァッ！？そ、それは武士の戦乱の報告書と、1086年以降の未来の記録ではないかァァッ！？」",
                        "史堂 レイ：「関東の【平将門の乱】と瀬戸内海の【藤原純友の乱】（承平・天慶の乱）は、貴族だけでは鎮圧できず地方の【武士】の力で平定されたのです！これを機に武士が一気に台頭しました！」",
                        "史堂 レイ：「さらに【1086年】、【白河上皇】が【院政】を開始して藤原氏の摂関政治は衰退し、やがて【1156年の保元の乱】・【1159年の平治の乱】を経て【平清盛】が武士初の【太政大臣】となり、【平氏政権】――武士の世へと時代は移り変わっていくのです！」",
                        "裁判長：「見事なる論破だ！弁護人よ、最後にトドメとして答えよ！894年の遣唐使廃止後、かな文字・源氏物語・枕草子・寝殿造・平等院鳳凰堂など日本の風土に合わせて花開いた平安時代独自の文化を何と呼ぶ！？」"
                    },
                    finalChoice = new FinalChoiceQuestion
                    {
                        speakerName = "裁判長",
                        promptText = "【最終推理】894年の遣唐使廃止後、かな文字・源氏物語・枕草子・寝殿造・平等院鳳凰堂など日本の風土に合わせて花開いた平安時代独自の文化を何と呼ぶ？",
                        options = new string[]
                        {
                            "① 飛鳥文化（あすかぶんか）",
                            "② 天平文化（てんぴょうぶんか）",
                            "③ 国風文化（こくふうぶんか）"
                        },
                        correctIndex = 2,
                        wrongDialogue = new string[]
                        {
                            "藤原 道長：「[laugh]ふふふ、最後の一手で時代を取り違えるとは詰めが甘いな小僧！」",
                            "古文 ミオ：「[think]惜しいよレイくん！『飛鳥文化』は飛鳥時代、『天平文化』は奈良時代だよ！『日本の風土（国風）に合った文化』の名前を思い出して、もう一度選ぼう！」"
                        },
                        correctDialogue = new string[]
                        {
                            "史堂 レイ：「それは……【国風文化（こくふうぶんか）】です！！遣唐使の廃止をきっかけに生まれた日本独自の美意識こそ、平安時代が後世に残した最大の宝なのです！」",
                            "藤原 道長：「[damage]う、うわぁぁぁぁっ！！遣唐使の停止も、摂関政治の仕掛けも、武士と院政の未来まで……望月が真っ二つに砕け散るぅぅ〜〜っ！！（完全敗北）」",
                            "古文 ミオ：「やったねレイくん！飛鳥・奈良・平安、3つの時代の歴史の真実をすべて守り抜いたよ！」",
                            "裁判長：「静粛に！これにて判決を言い渡す！弁護人・史堂レイ、ならびに助手・古文ミオの完全勝訴とする！」"
                        }
                    },
                    summaryPoint = "✅ 第3尋問クリア：承平・天慶の乱で『武士』が台頭し、1086年の『白河上皇の院政』・1156年『保元の乱』・1159年『平治の乱』を経て『平清盛』の平氏政権へ！平安独自の文化は『国風文化』！"
                }
            };
        }
    }

    /// <summary>
    /// 既存コード互換用ラッパー
    /// </summary>
    public static class AsukaEpisodeDatabase
    {
        public static List<EvidenceItem> GetAllEvidences()
        {
            return new List<EvidenceItem>
            {
                new EvidenceItem
                {
                    id = "kan_i_12",
                    title = "冠位十二階の制",
                    subtitle = "603年制定・能力重視の役人登用",
                    iconSymbol = "👑",
                    imageResourceName = "loc_asuka_palace",
                    badgeColor = new Color(0.55f, 0.25f, 0.78f),
                    description = "聖徳太子（厩戸王）が603年に定めた制度。これまでの「生まれた家柄（氏姓制度）」にとらわれず、【個人の能力や功績】に応じて12段階の冠（最高位は紫）を授けた。冠位は【本人一代限り】であり、子孫へ自動で受け継ぐ（世襲する）ことは認められなかった。",
                    examPoint = "【冠位十二階（603年）】：家柄や世襲ではなく『個人の才能・功績（一代限り）』で登用。聖徳太子が推古天皇の摂政として制定。"
                },
                new EvidenceItem
                {
                    id = "kenpo_17",
                    title = "十七条の憲法",
                    subtitle = "604年制定・役人の道徳と心得",
                    iconSymbol = "📜",
                    imageResourceName = "loc_asuka_palace",
                    badgeColor = new Color(0.85f, 0.35f, 0.15f),
                    description = "聖徳太子が制定した、役人や貴族が守るべき政治の心得。第1条「和を以て貴しとなす」、第2条「篤く三宝（仏・法・僧）を敬え」、第3条「天皇の命には必ず従え」など、仏教を重んじ天皇中心の政治を目指した。",
                    examPoint = "【十七条の憲法（604年）】：第1条『和を以て貴しとなす』。役人の心得を定め、天皇を中心とする国づくりを目指した。"
                },
                new EvidenceItem
                {
                    id = "kenzuishi_letter",
                    title = "遣隋使の国書（小野妹子）",
                    subtitle = "607年・隋の皇帝への対等な親書",
                    iconSymbol = "✉️",
                    imageResourceName = "loc_naniwa_port",
                    badgeColor = new Color(0.20f, 0.55f, 0.85f),
                    description = "607年、聖徳太子が小野妹子に持たせて中国の【隋（ずい）】の煬帝へ送った親書。「日出づる処の天子、書を日没する処の天子に致す、恙無きや」と記し、中国の臣下にならず【対等な外交】を求めて先進文化を導入した。",
                    examPoint = "【遣隋使（607年・小野妹子）】：当時の中国は『隋』。『対等な立場』で国交を結び、進んだ制度・文化を学んだ。"
                },
                new EvidenceItem
                {
                    id = "horyuji_blueprint",
                    title = "法隆寺の建立図面",
                    subtitle = "世界最古の木造建築・飛鳥文化",
                    iconSymbol = "🏯",
                    imageResourceName = "loc_horyuji",
                    badgeColor = new Color(0.25f, 0.65f, 0.40f),
                    description = "聖徳太子が奈良の斑鳩（いかるが）に建立した寺院の図面。現存する【世界最古の木造建築群】であり、日本最初の仏教文化である【飛鳥文化】の最高傑作。釈迦三尊像など大陸やギリシャ・ペルシャの影響を残す。",
                    examPoint = "【法隆寺】：聖徳太子が建立した世界最古の木造建築。【飛鳥文化】は仏教中心の国際色豊かな文化。"
                },
                new EvidenceItem
                {
                    id = "issbi_incident",
                    title = "乙巳の変（いっしのへん）の記録",
                    subtitle = "645年・蘇我氏打倒のクーデター",
                    iconSymbol = "⚔️",
                    imageResourceName = "loc_itabuki",
                    badgeColor = new Color(0.85f, 0.18f, 0.22f),
                    description = "645年、飛鳥板蓋宮（あすかいたぶきのみや）で【中大兄皇子】と【中臣鎌足】が独裁を行っていた【蘇我入鹿】を倒し、父の蘇我蝦夷を自害に追い込んだ事件。これに続く政治改革を【大化の改新】と呼ぶ。",
                    examPoint = "【645年 乙巳の変（いっしのへん）】：中大兄皇子と中臣鎌足が蘇我氏を倒した事件。大化の改新の出発点。"
                },
                new EvidenceItem
                {
                    id = "taika_edit",
                    title = "改新の詔（かいしんのみことのり）",
                    subtitle = "646年発布・公地公民の原則",
                    iconSymbol = "📜",
                    imageResourceName = "loc_itabuki",
                    badgeColor = new Color(0.70f, 0.20f, 0.50f),
                    description = "大化の改新の方針を示した詔勅。豪族が私有していた土地（私地）と人民（私民）を廃止し、すべて国のものとする【公地公民（こうちこうみん）】を宣言。全国を国・郡に分け、戸籍と口分田（班田収授）の基礎を定めた。",
                    examPoint = "【公地公民（こうちこうみん）】：豪族の私有を禁じ、土地と人民をすべて天皇（国）のものとした大原則。"
                },
                new EvidenceItem
                {
                    id = "asuka_dynasty_chart",
                    title = "飛鳥・中国王朝の年表",
                    subtitle = "隋（581-618）と唐（618-907）の対比",
                    iconSymbol = "📊",
                    imageResourceName = "loc_asuka_palace",
                    badgeColor = new Color(0.40f, 0.40f, 0.45f),
                    description = "中国王朝の推移表。聖徳太子の時代（607年）の中国は【隋（ずい）】であり、【唐（とう）】が建国されたのは618年である。遣唐使が始まったのは630年（犬上御田鍬）から。",
                    examPoint = "小野妹子は『遣隋使（607年）』。中大兄皇子らの大化の改新（645年）の時代はすでに中国は『唐』。"
                }
            };
        }

        public static List<LocationData> GetAllLocations()
        {
            return new List<LocationData>
            {
                new LocationData
                {
                    locationId = "loc_palace",
                    title = "① 飛鳥の朝廷（小墾田宮）",
                    eraYear = "西暦604年頃（推古天皇の御代）",
                    imageResourceName = "loc_asuka_palace",
                    bgTopColor = new Color(0.10f, 0.12f, 0.22f),
                    bgBottomColor = new Color(0.38f, 0.18f, 0.14f),
                    sceneryArt = "朱色の大柱と玉座が並ぶ飛鳥の宮殿！冠を戴いた役人たちが行き交う政治の中心地",
                    introText = "【飛鳥の朝廷（あすかのちょうてい）】：推古天皇のもと、聖徳太子と蘇我馬子が政治を行った宮殿。新しい国づくりの法がここで発布された！",
                    spots = new List<InvestigationSpot>
                    {
                        new InvestigationSpot
                        {
                            spotId = "spot_palace_court_hat",
                            label = "十二色の冠（冠位の展示）",
                            icon = "👑",
                            normalizedPos = new Vector2(0.24f, 0.46f),
                            speakerName = "レイ",
                            dialogueLines = new string[]
                            {
                                "史堂 レイ：「見てミオ！紫や青、赤や黄色の色とりどりの冠が並んでいるよ！」",
                                "古文 ミオ：「これは聖徳太子が定めた【冠位十二階（603年）】の冠だよ！家柄じゃなくて能力で昇進できる画期的な制度なんだ！」",
                                "史堂 レイ：「テストにも超頻出だね！『家柄にとらわれず能力で登用』というキーワードを覚えておこう！」"
                            },
                            rewardEvidenceId = "kan_i_12"
                        },
                        new InvestigationSpot
                        {
                            spotId = "spot_palace_constitution_board",
                            label = "憲法第1条の扁額（木札）",
                            icon = "📜",
                            normalizedPos = new Vector2(0.68f, 0.58f),
                            speakerName = "ミオ",
                            dialogueLines = new string[]
                            {
                                "古文 ミオ：「壁に立派な墨文字で『和を以て貴しとなす』と掲げられているわ！」",
                                "史堂 レイ：「これは聖徳太子が604年に定めた【十七条の憲法】の第1条だね！」",
                                "古文 ミオ：「豪族たちの争いをやめさせ、天皇を中心とする国づくりの道徳を教えたんだよ！」"
                            },
                            rewardEvidenceId = "kenpo_17"
                        }
                    },
                    talkTopics = new List<TalkTopic>
                    {
                        new TalkTopic
                        {
                            topicId = "topic_asuka_shotoku",
                            title = "聖徳太子の政治改革（冠位十二階・十七条の憲法）",
                            dialogueLines = new string[]
                            {
                                "史堂 レイ：「聖徳太子は推古天皇の【摂政（せっしょう）】として、新しい国づくりを進めたんだね。」",
                                "古文 ミオ：「そうだよ！603年の【冠位十二階】では、家柄ではなく『個人の能力や功績』で役人を登用したの。」",
                                "古文 ミオ：「翌604年の【十七条の憲法】では『和を以て貴しとなす』と説いて、豪族の争いを抑え天皇中心の国を目指したんだよ！」"
                            }
                        },
                        new TalkTopic
                        {
                            topicId = "topic_asuka_soga",
                            title = "蘇我馬子と大豪族の権力について",
                            dialogueLines = new string[]
                            {
                                "史堂 レイ：「蘇我馬子はもともと仏教を受け入れるのに積極的で、聖徳太子と協力して政治をしていたはずだよね。」",
                                "古文 ミオ：「うん、でも蘇我氏の権力がどんどん強大になって、のちに馬子の子や孫（蝦夷・入鹿）の代に天皇をしのぐ勢いになったんだ。」",
                                "史堂 レイ：「法廷で馬子が『全部蘇我氏の手柄だ』とウソをついても、正しい史料があれば必ず論破できるよ！」"
                            }
                        }
                    }
                },
                new LocationData
                {
                    locationId = "loc_port",
                    title = "② 難波津の港（遣隋使の出航地）",
                    eraYear = "西暦607年（遣隋使出航の年）",
                    imageResourceName = "loc_naniwa_port",
                    bgTopColor = new Color(0.12f, 0.22f, 0.38f),
                    bgBottomColor = new Color(0.18f, 0.32f, 0.24f),
                    sceneryArt = "大阪湾から大陸を目指す大型帆船！風になびく日の丸と大勢の見送り人",
                    introText = "【難波津（なにわづ）の港】：瀬戸内海から中国大陸へ船出する外交の玄関口。小野妹子を乗せた遣隋使船がここに停泊している！",
                    spots = new List<InvestigationSpot>
                    {
                        new InvestigationSpot
                        {
                            spotId = "spot_port_ship_letter",
                            label = "外交使節の荷物箱",
                            icon = "✉️",
                            normalizedPos = new Vector2(0.35f, 0.38f),
                            speakerName = "レイ",
                            dialogueLines = new string[]
                            {
                                "史堂 レイ：「荷物箱の中に、中国の皇帝へ宛てた大切な手紙の控えがあるぞ！」",
                                "古文 ミオ：「『日出づる処の天子、書を日没する処の天子に致す』……これ、聖徳太子が小野妹子に託した国書よ！」",
                                "史堂 レイ：「607年の【遣隋使】だね！家来としてではなく【対等な立場】で隋の皇帝・煬帝と国交を結ぼうとしたんだ！」"
                            },
                            rewardEvidenceId = "kenzuishi_letter"
                        },
                        new InvestigationSpot
                        {
                            spotId = "spot_port_dynasty_scroll",
                            label = "航海士の中国王朝巻物",
                            icon = "📊",
                            normalizedPos = new Vector2(0.72f, 0.48f),
                            speakerName = "ミオ",
                            dialogueLines = new string[]
                            {
                                "古文 ミオ：「船員さんが持っている中国の年表巻物を見せてもらったわ！」",
                                "古文 ミオ：「聖徳太子の時代の中国は【隋（581-618）】で、次の【唐（618-907）】が建国されたのはもっと後なのね！」",
                                "史堂 レイ：「テストで『遣隋使』と『遣唐使』をごちゃ混ぜにする引っかけ問題によく出るから要注意だ！」"
                            },
                            rewardEvidenceId = "asuka_dynasty_chart"
                        }
                    },
                    talkTopics = new List<TalkTopic>
                    {
                        new TalkTopic
                        {
                            topicId = "topic_asuka_kenzuishi",
                            title = "遣隋使と対等な外交（607年・小野妹子）",
                            dialogueLines = new string[]
                            {
                                "史堂 レイ：「607年に聖徳太子が中国へ送った使節が【遣隋使（けんずいし）】で、代表が【小野妹子】だね！」",
                                "古文 ミオ：「『日出づる処の天子、書を日没する処の天子に致す』という国書で、中国の皇帝と【対等な立場】の外交を目指したんだよ。」",
                                "史堂 レイ：「命がけで海を渡って、中国の進んだ制度や文化を日本に持ち帰ったんだね！」"
                            }
                        },
                        new TalkTopic
                        {
                            topicId = "topic_asuka_suito",
                            title = "テスト頻出！『隋』と『唐』の区別に注意",
                            dialogueLines = new string[]
                            {
                                "古文 ミオ：「レイくん、ここテストの超ひっかけポイントだよ！小野妹子が渡った607年の中国は【隋（ずい）】！」",
                                "史堂 レイ：「『唐（とう）』が建国されたのは618年だから、聖徳太子の時代はまだ『唐』は存在しなかったんだね！」",
                                "古文 ミオ：「遣唐使が始まったのは630年から。法廷でも『遣唐使』とすり替えてくるかもしれないから気をつけて！」"
                            }
                        }
                    }
                },
                new LocationData
                {
                    locationId = "loc_temple",
                    title = "③ 斑鳩の法隆寺（飛鳥文化の中心）",
                    eraYear = "西暦607年創建（現存世界最古の木造建築）",
                    imageResourceName = "loc_horyuji",
                    bgTopColor = new Color(0.15f, 0.12f, 0.24f),
                    bgBottomColor = new Color(0.28f, 0.22f, 0.16f),
                    sceneryArt = "青空にそびえる五重塔と金堂の美！日本仏教の夜明けを告げる荘厳な伽藍",
                    introText = "【斑鳩（いかるが）の法隆寺】：聖徳太子が建立した寺院。世界最古の木造建築群であり、飛鳥文化を象徴する国宝の宝庫！",
                    spots = new List<InvestigationSpot>
                    {
                        new InvestigationSpot
                        {
                            spotId = "spot_temple_blueprint",
                            label = "金堂・五重塔の建築設計図",
                            icon = "🏯",
                            normalizedPos = new Vector2(0.48f, 0.52f),
                            speakerName = "レイ",
                            dialogueLines = new string[]
                            {
                                "史堂 レイ：「五重塔と金堂の組み木の図面が丁寧に描かれているよ！」",
                                "古文 ミオ：「法隆寺は【現存する世界最古の木造建築】なのよ！釈迦三尊像など大陸文化の影響を受けた【飛鳥文化】の最高傑作ね！」",
                                "史堂 レイ：「仏教を厚く敬った聖徳太子の情熱が今も生きているんだね！」"
                            },
                            rewardEvidenceId = "horyuji_blueprint"
                        }
                    },
                    talkTopics = new List<TalkTopic>
                    {
                        new TalkTopic
                        {
                            topicId = "topic_asuka_culture",
                            title = "法隆寺と飛鳥文化の特徴",
                            dialogueLines = new string[]
                            {
                                "史堂 レイ：「法隆寺は聖徳太子が斑鳩に建てたお寺で、【現存する世界最古の木造建築】なんだよね！」",
                                "古文 ミオ：「そう！この時期に栄えた日本最初の仏教文化を【飛鳥文化】というの。釈迦三尊像や百済観音像が有名だよ。」",
                                "史堂 レイ：「柱のふくらみ（エンタシス）など、シルクロードを通ってギリシャやペルシャの影響まで伝わっているなんてロマンがあるね！」"
                            }
                        },
                        new TalkTopic
                        {
                            topicId = "topic_asuka_buddhism",
                            title = "聖徳太子と仏教の保護",
                            dialogueLines = new string[]
                            {
                                "古文 ミオ：「十七条の憲法の第2条にも『篤く三宝（仏・法・僧）を敬え』とあるように、聖徳太子は仏教をとても大切にしたの。」",
                                "史堂 レイ：「仏教の教えを通して人々の心をまとめ、平和な国をつくろうとしたんだね。」"
                            }
                        }
                    }
                },
                new LocationData
                {
                    locationId = "loc_itabuki_scene",
                    title = "④ 飛鳥板蓋宮（大化の改新の舞台）",
                    eraYear = "西暦645年（大化の改新・乙巳の変）",
                    imageResourceName = "loc_itabuki",
                    bgTopColor = new Color(0.20f, 0.08f, 0.10f),
                    bgBottomColor = new Color(0.32f, 0.16f, 0.12f),
                    sceneryArt = "板葺きの屋根が連なる宮殿の大広間！歴史を揺るがす政変が起きた緊迫の現場",
                    introText = "【飛鳥板蓋宮（あすかいたぶきのみや）】：645年、中大兄皇子と中臣鎌足が蘇我氏を倒し、大化の改新をスタートさせた歴史の転換点！",
                    spots = new List<InvestigationSpot>
                    {
                        new InvestigationSpot
                        {
                            spotId = "spot_itabuki_sword_scroll",
                            label = "皇子の密書（政変の記録）",
                            icon = "⚔️",
                            normalizedPos = new Vector2(0.30f, 0.42f),
                            speakerName = "ミオ",
                            dialogueLines = new string[]
                            {
                                "古文 ミオ：「柱の陰から、中大兄皇子と中臣鎌足が交わした計画書が見つかったわ！」",
                                "古文 ミオ：「645年、専横を極めていた蘇我入鹿を板蓋宮で討ち、蘇我氏を滅ぼした【乙巳の変（いっしのへん）】の記録よ！」",
                                "史堂 レイ：「ここから日本の政治が豪族の支配から天皇中心の国づくりへと大きく舵を切ったんだ！」"
                            },
                            rewardEvidenceId = "issbi_incident"
                        },
                        new InvestigationSpot
                        {
                            spotId = "spot_itabuki_decree_roll",
                            label = "大化の改新・改新の詔の木簡",
                            icon = "📜",
                            normalizedPos = new Vector2(0.68f, 0.48f),
                            speakerName = "レイ",
                            dialogueLines = new string[]
                            {
                                "史堂 レイ：「『豪族の私有地・私民を廃止し、すべて公の土地・人民とする』……！」",
                                "古文 ミオ：「これこそ大化の改新の基本方針である【公地公民（こうちこうみん）】の詔（みことのり）よ！」",
                                "史堂 レイ：「豪族たちの勝手な土地支配を禁じ、国が直接人民を治めて口分田を与える仕組みの始まりだ！」"
                            },
                            rewardEvidenceId = "taika_edit"
                        }
                    },
                    talkTopics = new List<TalkTopic>
                    {
                        new TalkTopic
                        {
                            topicId = "topic_asuka_isshi",
                            title = "645年・乙巳の変（蘇我氏打倒）の真相",
                            dialogueLines = new string[]
                            {
                                "史堂 レイ：「645年、この飛鳥板蓋宮で【中大兄皇子（のちの天智天皇）】と【中臣鎌足（のちの藤原鎌足）】が蘇我入鹿を倒したんだね。」",
                                "古文 ミオ：「このクーデターを【乙巳の変（いっしのへん）】というよ！これをきっかけに【大化の改新】が始まったの。」"
                            }
                        },
                        new TalkTopic
                        {
                            topicId = "topic_asuka_taika",
                            title = "大化の改新と『公地公民』の意味",
                            dialogueLines = new string[]
                            {
                                "古文 ミオ：「大化の改新で最も重要なキーワードは【公地公民（こうちこうみん）】だよ！」",
                                "史堂 レイ：「豪族が自分のものにしていた土地（私地）と人民（私民）をやめさせて、すべて国（天皇）のものにしたんだね。」",
                                "古文 ミオ：「さらに全国を国・郡に分けて、戸籍をつくり口分田を与える律令国家への土台が築かれたんだよ！」"
                            }
                        }
                    }
                }
            };
        }

        public static List<CrossExaminationRound> GetCourtRounds()
        {
            return new List<CrossExaminationRound>
            {
                // 第1尋問：聖徳太子の政治改革（世襲のすり替えトリック・入門編）
                new CrossExaminationRound
                {
                    roundNumber = 1,
                    themeTitle = "第1尋問：聖徳太子の政治改革について",
                    witnessName = "蘇我 馬子",
                    witnessTitle = "飛鳥の大豪族・大臣",
                    introDialogue = new string[]
                    {
                        "蘇我 馬子：「フン！小僧ども、よくぞ飛鳥の法廷までやってきたな！だが聖徳太子の政治も、結局は我が蘇我一族の権力を永遠にするためのものよ！」",
                        "史堂 レイ：「本当のことの中に巧妙なウソを混ぜてくる気だな……！史料とよく見比べて矛盾を暴くぞ！」"
                    },
                    statements = new List<TestimonyStatement>
                    {
                        new TestimonyStatement
                        {
                            text = "① 593年、聖徳太子は推古天皇の【摂政】となり、大臣である私・蘇我馬子と共に政治を進めた。",
                            pressReactionLines = new string[]
                            {
                                "史堂 レイ：「待った！たしかに聖徳太子と蘇我馬子さんは協力して政治を行いましたね。」",
                                "蘇我 馬子：「そうだとも！ここまでは紛れもない史実よ。次の証言をしっかり聞くがいい！」"
                            },
                            validEvidenceIds = new List<string>()
                        },
                        new TestimonyStatement
                        {
                            text = "② 603年に定めた【冠位十二階】では、功績に応じて12段階の色分けされた冠を役人に授けた。",
                            pressReactionLines = new string[]
                            {
                                "史堂 レイ：「待った！最高位は紫色の冠でしたね。ここまでは史料通りです。」",
                                "蘇我 馬子：「うむ、優秀な者に冠を与えたのだ。……そして我が蘇我氏ほど優秀な一族は他におらん！」"
                            },
                            validEvidenceIds = new List<string>()
                        },
                        new TestimonyStatement
                        {
                            text = "③ ゆえに名門・蘇我一族が最高位の紫の冠を【代々子孫へ受け継ぐ（世襲する）】のは当然の決まりなのだ！",
                            pressReactionLines = new string[]
                            {
                                "史堂 レイ：「待った！冠位十二階の冠は『子孫へ受け継げる』のですか！？」",
                                "蘇我 馬子：「[laugh]当然だ！冠位十二階は一代限りなどではなく、親から子へ永遠に世襲できる家柄の特権よ！」",
                                "古文 ミオ：「[smile]そこがウソだよレイくん！冠位十二階の目的は家柄や世襲をなくすことだったよね！史料をつきつけよう！」"
                            },
                            unlockedStatementAfterPress = new TestimonyStatement
                            {
                                text = "【追加証言】冠位十二階は一代限りではなく、親から子へ代々世襲できる家柄の制度なのだ！",
                                isAddedStatement = true,
                                pressReactionLines = new string[]
                                {
                                    "史堂 レイ：「待った！一代限りではないと言い切るんですね！」",
                                    "蘇我 馬子：「[sweat]う、うむ！名門の地位は子孫へ引き継がれるべきだ！」"
                                },
                                validEvidenceIds = new List<string> { "kan_i_12" }
                            },
                            validEvidenceIds = new List<string> { "kan_i_12" }
                        }
                    },
                    partnerHintSoft = "古文 ミオ：「レイくん！1番目と2番目は史実どおりだよ！3番目の『子孫へ受け継ぐ（世襲）』って本当かな？まずは【待った！（ゆさぶる）】するか史料を読んでみよう！」",
                    partnerHint = "古文 ミオ：「レイくん！冠位十二階は家柄や世襲ではなく『個人の能力・一代限り』の制度だよ！3番目の証言（または追加証言）に『冠位十二階の制』を【つきつける】だ！」",
                    breakthroughDialogue = new string[]
                    {
                        "史堂 レイ：「異議あり！！蘇我馬子さん、冠位十二階は『世襲』できる制度ではありません！」",
                        "蘇我 馬子：「なにィィィッ！？世襲できぬだとォッ！？」",
                        "史堂 レイ：「この【冠位十二階の制】を見てください！これまでの家柄重視（氏姓制度）を改め、【個人の能力や功績】に応じて授ける【本人一代限り】の制度です！」",
                        "史堂 レイ：「さらに翌604年の【十七条の憲法】でも『和を以て貴しとなす』と説き、豪族の独裁を抑えて天皇中心の国づくりを目指したのです！」",
                        "蘇我 馬子：「ぬわぁぁぁぁっ！？1番目と2番目で油断させたはずが、世襲のすり替えを見抜くとはァァッ！」"
                    },
                    summaryPoint = "✅ 第1尋問クリア：『冠位十二階（603年）』は家柄や世襲を排し『個人の能力・一代限り』で登用する制度！『十七条の憲法（604年）』と合わせ天皇中心の国を目指した！"
                },

                // 第2尋問：外交と遣隋使（「607年 × 唐」の時系列トリック ＋ ゆさぶりによる対等外交ルート！）
                new CrossExaminationRound
                {
                    roundNumber = 2,
                    themeTitle = "第2尋問：外交と遣隋使について",
                    witnessName = "蘇我 馬子",
                    witnessTitle = "飛鳥の大豪族・大臣",
                    introDialogue = new string[]
                    {
                        "蘇我 馬子：「ぐぬぬ……ならば外交はどうだ！607年の使節派遣の真実を聞かせてやろう！今度こそスキはないぞ！」",
                        "史堂 レイ：「年号と国の名前、それに国書の内容……細かい点まで絶対に聞き逃さないぞ！」"
                    },
                    statements = new List<TestimonyStatement>
                    {
                        new TestimonyStatement
                        {
                            text = "① 607年、小野妹子は難波津の港から船出し、中国の皇帝のもとへ聖徳太子の国書を届けた。",
                            pressReactionLines = new string[]
                            {
                                "史堂 レイ：「待った！607年に難波津から出航したのは間違いありませんね？」",
                                "蘇我 馬子：「うむ、607年だ！日付に間違いなど微塵もないぞ！」"
                            },
                            validEvidenceIds = new List<string>()
                        },
                        new TestimonyStatement
                        {
                            text = "② 国書には『天子』という言葉を使い、大国である中国皇帝への深い敬意を示したのだ。",
                            pressReactionLines = new string[]
                            {
                                "史堂 レイ：「待った！たしかに『天子』と書いてありますが……日本側のことはどう名乗ったんですか！？」",
                                "蘇我 馬子：「[laugh]決まっておる！中国の皇帝を『天子』と敬い、日本側は『臣（家来）』と名乗って服従を誓ったのだ！」",
                                "古文 ミオ：「[smile]ボロが出たよレイくん！『日本側は家来と名乗った』って追加証言が出たよ！国書の文面をつきつけよう！」"
                            },
                            unlockedStatementAfterPress = new TestimonyStatement
                            {
                                text = "【追加証言】国書では中国の皇帝だけを『天子』と呼び、日本側は『家来』として服従を誓ったのだ！",
                                isAddedStatement = true,
                                pressReactionLines = new string[]
                                {
                                    "史堂 レイ：「待った！本当に日本側は『家来』と名乗ったんですか！？」",
                                    "蘇我 馬子：「[sweat]もちろんだ！大国に逆らう文面など書けるはずがなかろう！」"
                                },
                                validEvidenceIds = new List<string> { "kenzuishi_letter" }
                            },
                            validEvidenceIds = new List<string>()
                        },
                        new TestimonyStatement
                        {
                            text = "③ そして翌608年、小野妹子は中国の強大な王朝である【唐（とう）】の使者を日本へ連れ帰ったのだ！",
                            pressReactionLines = new string[]
                            {
                                "史堂 レイ：「待った！608年に連れ帰ったのは本当に『唐』の使者ですか！？」",
                                "蘇我 馬子：「当然だ！607〜608年の中国を治めていたのは『唐』に決まっておろう！」",
                                "古文 ミオ：「年号をよく計算してみて！607〜608年の中国の王朝を『年表』で確認しよう！」"
                            },
                            validEvidenceIds = new List<string> { "asuka_dynasty_chart", "kenzuishi_letter" }
                        }
                    },
                    partnerHintSoft = "古文 ミオ：「レイくん！3番目の『608年』と『唐』の組み合わせ、年表と照らし合わせると変だよ！2番目を【ゆさぶる】してもボロが出そう！」",
                    partnerHint = "古文 ミオ：「レイくん！唐が建国されたのは618年だから607〜608年は【隋】だよ！3番目の証言に『飛鳥・中国王朝の年表』（または『遣隋使の国書』）を【つきつける】か、2番目をゆさぶって出た追加証言に『遣隋使の国書』をつきつけよう！」",
                    breakthroughDialogue = new string[]
                    {
                        "史堂 レイ：「異議あり！！蘇我馬子さん、その証言には『歴史の年表』と『国書』の両方で決定的な矛盾があります！」",
                        "蘇我 馬子：「ぐわぁぁっ！？そ、その年表と国書の控えはどこで手に入れたァァッ！？」",
                        "史堂 レイ：「【飛鳥・中国王朝の年表】を見てください！『唐』が建国されたのは【618年】！607〜608年当時の中国は【隋（ずい）】であり、小野妹子は【遣隋使】として派遣されたのです！」",
                        "史堂 レイ：「さらに国書には『日出づる処の天子、書を日没する処の天子に致す』とあり、日本側も自ら『天子』と名乗って【対等な外交】を求めたのです！」",
                        "蘇我 馬子：「ぐぬぬぬ…！607年の王朝名まで年表で計算して見抜くとは…！」"
                    },
                    summaryPoint = "✅ 第2尋問クリア：607年当時の中国は『唐（618年建国）』ではなく『隋』！小野妹子は『遣隋使』として渡り、対等な立場で外交を行った！"
                },

                // 第3尋問：645年・大化の改新（ゆさぶり必須 ＋ クライマックス推理3択！）
                new CrossExaminationRound
                {
                    roundNumber = 3,
                    themeTitle = "第3尋問：645年・大化の改新について（最終尋問）",
                    witnessName = "蘇我 馬子",
                    witnessTitle = "絶体絶命の大豪族",
                    introDialogue = new string[]
                    {
                        "蘇我 馬子：「ま、まだだ！たとえ645年に我が孫・蘇我入鹿が討たれようと、豪族たちが土地と民を支配する世は変わっておらんのだ！」",
                        "古文 ミオ：「レイくん、いよいよ最後の尋問だよ！最初の証言はどれももっともらしいから、【待った！（ゆさぶる）】で決定的なボロを引き出そう！」"
                    },
                    statements = new List<TestimonyStatement>
                    {
                        new TestimonyStatement
                        {
                            text = "① 645年、飛鳥板蓋宮で朝鮮半島の使者を迎える儀式の最中、中大兄皇子らが我が孫・蘇我入鹿を討った。",
                            pressReactionLines = new string[]
                            {
                                "史堂 レイ：「待った！それが【乙巳の変（いっしのへん）】ですね。中大兄皇子と中臣鎌足が蘇我氏を倒した事件です！」",
                                "蘇我 馬子：「くっ…その事件自体は認めるしかあるまい。だが、その後の政治までは変わっておらん！」"
                            },
                            validEvidenceIds = new List<string>()
                        },
                        new TestimonyStatement
                        {
                            text = "② その後、中大兄皇子と中臣鎌足は『大化の改新』と呼ばれる新しい政治改革を始めた。",
                            pressReactionLines = new string[]
                            {
                                "史堂 レイ：「待った！大化の改新では、646年に大切な方針『改新の詔』が出されましたよね！」",
                                "蘇我 馬子：「フッ、もちろん知っているぞ。次の証言を聞け！」"
                            },
                            validEvidenceIds = new List<string>()
                        },
                        new TestimonyStatement
                        {
                            text = "③ だが豪族の力は強大だ！大化の改新のあとも、土地と民を豪族が支配する仕組みは変わらなかったのだ！",
                            pressReactionLines = new string[]
                            {
                                "史堂 レイ：「待った！本当に『改新の詔』でも豪族の土地支配はそのままだったんですか！？」",
                                "蘇我 馬子：「[laugh]そうだとも！646年の『改新の詔』は、全国の土地と人民をすべて豪族の私有物（私地私民）にすると認めた法令なのだ！」",
                                "古文 ミオ：「[smile]完全にウソを引き出したよレイくん！新しく追加された証言に『改新の詔』をつきつけて論破しよう！」"
                            },
                            unlockedStatementAfterPress = new TestimonyStatement
                            {
                                text = "【追加証言】646年の『改新の詔』は、豪族が土地と人民を私有する『私地私民』を認めた法令なのだ！",
                                isAddedStatement = true,
                                pressReactionLines = new string[]
                                {
                                    "史堂 レイ：「待った！『改新の詔』の内容は正反対のはずです！」",
                                    "蘇我 馬子：「[sweat]ぐぬぬ…証拠があるなら見せてみろ！」"
                                },
                                validEvidenceIds = new List<string> { "taika_edit" }
                            },
                            validEvidenceIds = new List<string>()
                        }
                    },
                    partnerHintSoft = "古文 ミオ：「レイくん、1番目と2番目は史実どおりだよ！3番目の『仕組みは変わらなかった』を【待った！（ゆさぶる）】で問い詰めて、具体的なウソを引き出してみよう！」",
                    partnerHint = "古文 ミオ：「レイくん！3番目をゆさぶって出た【追加証言（私地私民を認めた）】に、『改新の詔（かいしんのみことのり）』を【つきつける】よ！」",
                    breakthroughDialogue = new string[]
                    {
                        "史堂 レイ：「異議あり！！蘇我馬子さん、646年の『改新の詔』は真逆の内容です！！」",
                        "蘇我 馬子：「グワァァァァッ！！そ、その木簡は646年の『改新の詔』ではないかァァッ！！」",
                        "史堂 レイ：「645年の【乙巳の変】のあと、中大兄皇子（のちの天智天皇）と中臣鎌足（のちの藤原鎌足）が始めた【大化の改新】では、豪族の私地・私民をすべて廃止したのです！」",
                        "裁判長：「見事だ弁護人！では最後に宣言せよ！豪族の土地・人民の私有を廃止し、すべて国（天皇）のものとした大化の改新の大原則を何と呼ぶ！？」"
                    },
                    finalChoice = new FinalChoiceQuestion
                    {
                        speakerName = "裁判長",
                        promptText = "【最終推理】大化の改新で豪族の私地・私民を廃止し、すべて国のものとした大原則を何と呼ぶ？",
                        options = new string[]
                        {
                            "① 冠位十二階（かんいじゅうにかい）",
                            "② 公地公民（こうちこうみん）",
                            "③ 墾田永年私財法（こんでんえいねんしざいほう）"
                        },
                        correctIndex = 1,
                        wrongDialogue = new string[]
                        {
                            "蘇我 馬子：「[laugh]ハッハッハ！最後の一手で名前を間違えるとは惜しかったな小僧！」",
                            "古文 ミオ：「[think]惜しいよレイくん！『公（国）の土地、公（国）の民』という意味の四字熟語を思い出して、もう一度選ぼう！」"
                        },
                        correctDialogue = new string[]
                        {
                            "史堂 レイ：「それは……【公地公民（こうちこうみん）】です！！これにより豪族中心の世が終わり、天皇中心の国づくりへと大きく進んだのです！」",
                            "蘇我 馬子：「う、うわぁぁぁっ！完璧に論破されたァァ…！飛鳥時代の歴史が正しい姿へ戻っていくぅぅ〜！！（敗北）」",
                            "古文 ミオ：「やったねレイくん！すべての矛盾を論破して、飛鳥時代の歴史が完全に元通りになったよ！」",
                            "裁判長：「これにて閉廷！弁護人・史堂レイ、ならびに助手・古文ミオの完全勝訴とする！現代への帰還ゲートを開く！」"
                        }
                    },
                    summaryPoint = "✅ 第3尋問クリア：645年『乙巳の変』で蘇我氏を倒して『大化の改新』を始め、646年の『改新の詔』で『公地公民』の原則を打ち出した！"
                }
            };
        }
    }
}
