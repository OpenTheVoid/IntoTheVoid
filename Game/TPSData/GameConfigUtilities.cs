// Decompiled with JetBrains decompiler
// Type: TPSData.GameConfigUtilities
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPSData;

public class GameConfigUtilities
{
  public const float DFFVal1 = 0.3f;
  public const float DFFVal2 = 1.15f;
  public const int DFFVal3 = 0;
  public const float CreditVal = 0.1f;
  public const float EnmLevelVal1 = 1.3f;
  public const float EnemyLevelGrowthAtk = 0.1f;
  public const float EnemyLevelGrowthHp = 0.2f;
  public const float MapPriceVal1 = 1.1f;
  public const int LevelDifficult = 1;
  public static readonly int[] CPoolWMMP = new int[4]
  {
    1,
    3,
    1,
    1
  };
  public static readonly int[] TPoolWMMP = new int[4]
  {
    1,
    2,
    0,
    1
  };
  public const int EliteEnemyHp = 61270050;
  public const int EnemyHp = 61270051;
  public const int EnemyPointHp = 61270052;
  public const int HitBuff = 13149999;
  public const float HitBackDist = 0.3f;
  public const int AimWeight = 1;
  public const float EnemySizeSworm = 0.25f;
  public const float EnemySizePuppet = 0.5f;
  public const int EnemySizeDwarf = 1;
  public const int EnemySizeHumanoid = 2;
  public const int EnemySizeBully = 3;
  public const int EnemySizeGiant = 4;
  public const int EnemySizeGodzilla = 5;
  public const int ShdRegDelay = 5000;
  public const int PlayPointRecovery = 8;
  public const int PlayPointMax = 120;
  public const int FrameCategoryBox = 20;
  public const int WeaponCategoryBox = 20;
  public const int SingleCategoryBox = 2000;
  public const int FallDmgHeight = 300;
  public const int FallReturnHeight = 300;
  public const int SquadMax = 4;
  public static readonly int[] UnlockChar = new int[1]
  {
    34149966
  };
  public const int WeaponExpGrowth = 1;
  public static readonly int[] DroneSkillElmtNumber = new int[3]
  {
    0,
    2,
    3
  };
  public static readonly int[] DroneEntryNumberRare = new int[5]
  {
    3,
    3,
    4,
    5,
    6
  };
  public const int DroneSkillMax = 3;
  public const int DroneEntryMax = 6;
  public const float CDmin = 0.2f;
  public const int MailItemMax = 5;
  public const int LoginExpires = 30;
  public const int MaxCreepAmount = 100;
  public const int MaxBossAmount = 5;
  public const int MaxAnimationSpeed = 3;
  public const float MinAnimationSpeed = 0.2f;
  public static readonly int[] ProgressByDFF = new int[10]
  {
    2,
    4,
    6,
    8,
    10,
    12,
    14,
    16 /*0x10*/,
    18,
    1000
  };
  public static readonly int[] ProgressName = new int[5]
  {
    43190113,
    43190114,
    43190115,
    43190116,
    43190117
  };
  public const int SwitchAtkCD = 1000;
  public const int GlobalHRFix = 1;
  public const int EnemySpawnAngle = 60;
  public const int QteEnergyExpireTime = 4000;
  public const int AIQueueListNumber = 4;
  public const int AIQueueRefreshTime = 1000;
  public const int AIQueueAttackNumber = 3;
  public const int AIQueueOverTime = 4000;
  public const int EnvironmentEnemy = 22499999;
  public const int EnemyAttackOmenTime = 3000;
  public static readonly int[] MaxMapScale = new int[3]
  {
    2,
    3,
    4
  };
  public const int FocusTime = 5000;
  public const int GoldDrop1 = 5;
  public const int GoldDrop2 = 50;
  public const int GoldDrop3 = 200;
  public const int MaxGoldDrops = 7;
  public static readonly int[] CardPickNum = new int[3]
  {
    2,
    2,
    3
  };
  public static readonly float[] AttachDmgFix = new float[4]
  {
    1f,
    0.5f,
    0.25f,
    0.1f
  };
  public static readonly float[] DuelPistolTarget = new float[6]
  {
    0.08f,
    0.06f,
    0.06f,
    0.04f,
    0.04f,
    0.03f
  };
  public static readonly float[] ShotgunTarget = new float[6]
  {
    0.08f,
    0.06f,
    0.06f,
    0.04f,
    0.04f,
    0.03f
  };
  public static readonly float[] RocketTarget = new float[6]
  {
    0.08f,
    0.06f,
    0.06f,
    0.04f,
    0.04f,
    0.03f
  };
  public static readonly float[] ArtifactTarget = new float[6]
  {
    0.08f,
    0.06f,
    0.06f,
    0.04f,
    0.04f,
    0.03f
  };
  public static readonly float[] BowTarget = new float[6]
  {
    0.08f,
    0.06f,
    0.06f,
    0.04f,
    0.04f,
    0.03f
  };
  public const int SkillTier = 3;
  public const int PlayerHitProtectItem = 1000;
  public static readonly float[] HpBarDistanceZoom3D = new float[4]
  {
    1f,
    50f,
    0.8f,
    1.2f
  };
  public static readonly float[] HpBarDistanceZoom2D = new float[4]
  {
    1f,
    50f,
    1.5f,
    0.5f
  };
  public static readonly float[] PlayerNameDistanceZoom2D = new float[4]
  {
    1f,
    50f,
    1f,
    0.75f
  };
  public static readonly float[] CityPlayerNameDistanceFade = new float[2]
  {
    5f,
    15f
  };
  public const float CityPlayerInteractDistance = 8f;
  public static readonly float[] CityPlayerNameDistanceZoom = new float[4]
  {
    5f,
    15f,
    1f,
    1f
  };
  public static readonly int[] PlayerSequenceBG = new int[4]
  {
    61273030,
    61273031,
    61273032,
    61273033
  };
  public static readonly int[] RelicPrice = new int[3]
  {
    125,
    250,
    350
  };
  public const int CardChestPrice = 300;
  public const int CardUpgradePrice = 300;
  public static readonly int[] AltarPrice = new int[3]
  {
    1,
    10,
    20
  };
  public static readonly int[] AltarCardPrice = new int[5]
  {
    0,
    50,
    100,
    200,
    300
  };
  public const string RareElementIcon = "1_1_61270101,2_1_61270102,3_1_61270103,1_2_61270104,2_2_61270105,3_2_61270106,1_3_61270107,2_3_61270108,3_3_61270109,1_4_61270110,2_4_61270111,3_4_61270112,1_5_61270113,2_5_61270114,3_5_61270115";
  public static readonly int[] DroneCardLevel = new int[4]
  {
    100,
    200,
    300,
    300
  };
  public const int RunDroneExperience = 100;
  public const float EnmRelicMaxRate = 0.2f;
  public const float BossRelicMaxRate = 0.5f;
  public const int DroneCardLootCount = 2;
  public static readonly int[] RelicSellPrice = new int[3]
  {
    50,
    75,
    125
  };
  public const int InitialAngle = 60;
  public const int IncreaseAngle = 60;
  public const int JudgeRadius = 10;
  public const int JudgeTimes = 5;
  public const int MaxHp_minimum = 1;
  public const int MaxShd_minimum = 0;
  public const int Attack_minimum = 1;
  public const float MoveSpd_minimum = 0.1f;
  public const float AtkSpdFix_minimum = 0.1f;
  public const int Crit_minimum = 0;
  public const float CritMult_minimum = 0.1f;
  public const int CritRateFix_minimum = 0;
  public const int Gold_minimum = 0;
  public const int MaxEnergy_minimum = 0;
  public const float SkillRCost_minimum = 0.25f;
  public const float CDReduce_minimum = 0.1f;
  public const float TimeStretch_minimum = 0.0f;
  public static readonly int[] EnemyHpElement = new int[5]
  {
    61270119,
    61270120,
    61270121,
    61270122,
    61270123
  };
  public static readonly int[] SayDialoguePrefab = new int[2]
  {
    61279010,
    61279012
  };
  public static readonly int[] MenuDialoguePrefab = new int[2]
  {
    61279011,
    61279013
  };
  public static readonly int[] MiniShopLootCount = new int[2]
  {
    2,
    2
  };
  public const int ModExpDiscount = 1;
  public const int WeaponExpDiscount = 1;
  public const int PerElec = 1;
  public const int RefreshRate = 100;
  public const int SkipMoveChapter = 4;
  public static readonly int[] DefaultStoryLevel = new int[1]
  {
    43400002
  };
  public const float MapZoom = 1.5f;
  public const int GoldItem = 34180012;
  public const int DiamondItem = 34100165;
  public const int BoundDiamondItem = 34100164;
  public const int CrystalCreditItem = 34100163;
  public const int ExchangeDiamondShopItem = 44409909;
  public const float SettleTime = 2f;
  public static readonly int[] DefaultAdventureQuest = new int[1]
  {
    34853901
  };
  public const int StandardGacha = 16400001;
  public static readonly int[] EquipmentExpDiscount = new int[5]
  {
    100,
    200,
    300,
    400,
    500
  };
  public static readonly int[] EquipmentUpCost = new int[5]
  {
    1000,
    1200,
    1500,
    1800,
    2100
  };
  public static readonly float[] RareGrowthArray = new float[5]
  {
    1.4f,
    1.3f,
    1.2f,
    1.1f,
    1f
  };
  public const int CharLowestRare = 4;
  public static readonly int[] RareIcon = new int[17]
  {
    61270126,
    61270127,
    61270128,
    61270129,
    61270130,
    61270131,
    61270132,
    61270133,
    61270134,
    61270135,
    61270136,
    61270137,
    61270138,
    61270139,
    61270140,
    61270141,
    61270142
  };
  public const string RareName = "43190142,43190143,43190144,43190145,43190146,43190147,43190148,43190149,43190150,43190151,43190152,43190153,43190154,43190155,43190156,43190157,43190158";
  public const float EquipmentMaxRare = 5f;
  public const float CharMaxRare = 8f;
  public static readonly float[] KillComboLevelValue = new float[5]
  {
    10f,
    20f,
    30f,
    50f,
    50f
  };
  public static readonly float[] KillComboLevelDecline = new float[5]
  {
    0.2f,
    0.5f,
    0.8f,
    1.1f,
    1.5f
  };
  public static readonly int[] KillComboLevelKeepTime = new int[5]
  {
    10000,
    5000,
    5000,
    5000,
    5000
  };
  public const int DefaultPlayTestChapter = 16600024;
  public const int AimSwitchMoveTime = 200;
  public const int HitShaderTime = 300;
  public const float ExaminationCD = 0.66f;
  public const int CharacterHitTargetUI = 61231019;
  public const int CharacterHitTargetUITime = 2000;
  public const int CharacterHitUI = 61231020;
  public const int CharacterHitUITime = 250;
  public const int CharacterMortalDangerUI = 61231021;
  public const float CharacterMortalDangerUIScale = 0.25f;
  public static readonly float[] VoidDmgRate = new float[11]
  {
    1f,
    1f,
    1f,
    1f,
    1.5f,
    1f,
    0.75f,
    1.75f,
    0.75f,
    1.25f,
    1.25f
  };
  public static readonly float[] MechDmgRate = new float[11]
  {
    1f,
    1f,
    1.5f,
    1f,
    1f,
    1f,
    1.25f,
    1f,
    1f,
    1.75f,
    0.75f
  };
  public static readonly float[] FleshDmgRate = new float[11]
  {
    1f,
    1f,
    1f,
    1.5f,
    1f,
    1.25f,
    1f,
    1f,
    1.25f,
    1.25f,
    1f
  };
  public static readonly float[] EnergyDmgRate = new float[11]
  {
    1f,
    1.5f,
    1f,
    1f,
    1f,
    1.25f,
    1.25f,
    0.75f,
    1.25f,
    1f,
    1.25f
  };
  public static readonly int[] CharacterGroup = new int[15]
  {
    34149962,
    34149960,
    34149961,
    34149966,
    34149965,
    34149956,
    34149945,
    34149985,
    34149969,
    34149957,
    34149977,
    34149970,
    34120333,
    34121104,
    34121202
  };
  public static readonly int[] MechaGroup = new int[6]
  {
    34145004,
    34145006,
    34145005,
    34145000,
    34145001,
    34145015
  };
  public static readonly int[] ServantGroup = new int[9]
  {
    34147002,
    34147003,
    34147013,
    34147014,
    34147015,
    34147016,
    34147011,
    34147012,
    34147001
  };
  public static readonly int[] TowerGroup = new int[8]
  {
    34147006,
    34147005,
    34147007,
    34147008,
    34147019,
    34147020,
    34147021,
    34147022
  };
  public static readonly int[] AFKTowerGroup = new int[10]
  {
    34147033,
    34147034,
    34147035,
    34147036,
    34147037,
    34147038,
    34147039,
    34147040,
    34147041,
    34147042
  };
  public const int AFKTowerDefaultPlacementTimes = 1;
  public const float StepSwitchTime = 1f;
  public static readonly int[] EnemyAtkWarningUI = new int[2]
  {
    61270166,
    61270175
  };
  public static readonly float[] EnemyAtkWarningUIScale = new float[2]
  {
    0.8f,
    0.8f
  };
  public const int MaxTrackQuest = 1;
  public const int MaxTrackNum = 10000000;
  public const float CollisionRadius = 0.0f;
  public static readonly float[] CollisionAnchorOffset = new float[3]
  {
    0.12f,
    2.01f,
    -0.17f
  };
  public const float AutoFireLifeTime = 0.35f;
  public const float MiniMapScale = 5.78125f;
  public const float MiniMapiconScale = 1.4f;
  public const float SkillCameraDelayedHomingTime = 250f;
  public const float SkillCameraDelayedTransitionTime = 500f;
  public static readonly int[] LoadingText = new int[14]
  {
    43193014,
    43193015,
    43193016,
    43193017,
    43193018,
    43193019,
    43193020,
    43193021,
    43193022,
    43193023,
    43193024,
    43193025,
    43193026,
    43193027
  };
  public static readonly int[] WeaponModAttributes = new int[9]
  {
    43190036,
    43192900,
    43190030,
    43190168,
    43190169,
    43190220,
    43190221,
    43190008,
    43190009
  };
  public static readonly int[] FrameModAttributes = new int[9]
  {
    43190001,
    43190020,
    43190031,
    43190006,
    43193008,
    43193013,
    43192901,
    43190012,
    43192905
  };
  public const int TeamNameCharacterLimit = 12;
  public const int ReviewDialog = 61279018;
  public const int DefaultDialogStageBG = 61278001;
  public static readonly int[] WeaponElementUIResource = new int[11]
  {
    61265000,
    61265003,
    61265002,
    61265004,
    61265001,
    61265035,
    61265006,
    61265034,
    61265033,
    61265005,
    61265032
  };
  public static readonly int[] WeaknessHitEffect = new int[7]
  {
    61232104,
    61232105,
    61232106,
    61232107,
    61232108,
    61232109,
    61232110
  };
  public const float PortalChromaticAberrationTime = 250f;
  public static readonly int[] PortalChromaticAberrationEntities = new int[5]
  {
    22230268,
    22230214,
    22230215,
    22230313,
    22230314
  };
  public const int NotForResaleCD = 5;
  public const int ModAscendCurrencyType = 34160001;
  public const int DealTime = 22600003;
  public static readonly int[] PriceRange = new int[2]
  {
    1,
    1000000
  };
  public const int MarketRefreshCD = 22600020;
  public const int AuctionRandomListTime = 30;
  public const int AuctionPublicityTime = 22600019;
  public const int AuctionDuration = 22600009;
  public const int OrderSaleCount = 1;
  public const int OrderPayCount = 1;
  public const int AuctionSaleCount = 1;
  public const int AuctionPassedCount = 1;
  public const int AuctionBidCount = 1;
  public const int MinMarkup = 5;
  public const int BidExtension = 22600021;
  public const int DealTaxCurrencyItem = 34180012;
  public const int DealPledgeCurrencyItem = 34180012;
  public static readonly float[] DealPriceLimit = new float[2]
  {
    0.8f,
    1.2f
  };
  public const int DealTransactionDate = 22600025;
  public const float PointHpLifeTime = 1000f;
  public static readonly float[] EnemyPointHpBarDistanceZoom = new float[4]
  {
    1f,
    50f,
    0.25f,
    0.1f
  };
  public const int FriendLimit = 100;
  public const int BlacklistLimit = 100;
  public const int RecentlyFriendlistLimit = 50;
  public static readonly int[] ActivityList = new int[2]
  {
    69700001,
    69700002
  };
  public static readonly int[] PassMission = new int[7]
  {
    34871010,
    34871011,
    34871012,
    34871013,
    34871014,
    34871015,
    34871016
  };
  public const int RMBItem = 34100182;
  public static readonly float[] WorldMapScale = new float[4]
  {
    0.8f,
    0.8f,
    0.8f,
    1.3f
  };
  public const float DefaultWorldMapScale = 0.8f;
  public static readonly float[] CityMapScale = new float[2]
  {
    0.47f,
    1.3f
  };
  public const float DefaultCityMapScale = 0.7f;
  public const int DefaultCityMapView = 75;
  public static readonly int[] CityMapView = new int[2]
  {
    45,
    75
  };
  public const float CityMapViewSpeed = 7f;
  public const float CityMapMoveSpeed = 2f;
  public static readonly float[] CityMapCarmeraX = new float[2]
  {
    -350f,
    150f
  };
  public static readonly float[] CityMapCarmeraZ = new float[2]
  {
    -150f,
    350f
  };
  public const int DefaultEarthYRotation = 90;
  public static readonly int[] EarthYRotation = new int[2]
  {
    30,
    120
  };
  public const float EarthYRotationSpeed = 2f;
  public const float CityMapCarmeraRotationSpeed = 1f;
  public static readonly int[] CityMapCarmeraRotationX = new int[2]
  {
    45,
    75
  };
  public static readonly float[] CityMapCarmeraY = new float[2]
  {
    220f,
    550f
  };
  public static readonly float[] CityMapMovementType = new float[2]
  {
    1f,
    0.0f
  };
  public static readonly float[] CityMapInertia = new float[1]
  {
    0.1f
  };
  public const int EarthDefaultScale = 140;
  public const int EarthUIByScale = 120;
  public const float EarthRotationSpeed = 0.1f;
  public const float EarthScaleSpeed = 3f;
  public const float EarthInertiaRotationSpeed = 0.5f;
  public static readonly int[] EarthScale = new int[2]
  {
    60,
    160 /*0xA0*/
  };
  public static readonly int[] EarthOpenAnimStartRot = new int[3]
  {
    0,
    90,
    2
  };
  public static readonly int[] EarthOpenAnimEndRot = new int[3]
  {
    0,
    90,
    2
  };
  public const int EarthOpenAnimTime = 2;
  public static readonly int[] RebateRate = new int[5]
  {
    3,
    5,
    8,
    10,
    12
  };
  public const int RebateAmount = 200;
  public const int SoundEffectTrigger = 61230951;
  public const float EnergyGainConstant = 1f;
  public const int FirstShowCityOnMap = 16700001;
  public const int RecentChatLimit = 10;
  public static readonly int[] MuteJudgement = new int[2]
  {
    10,
    6
  };
  public static readonly int[] TimeOfMutePunishment = new int[8]
  {
    60,
    60,
    60,
    120,
    300,
    900,
    1800,
    3600
  };
  public const int TimeOfRevertMutePunishment = 86400;
  public const string LabelColorGroup = "#682a2b,#847c00,#396e8e";
  public const int IntegralRatio = 10;
  public static readonly int[] BrandLogoUIResource = new int[9]
  {
    61265017,
    61265018,
    61265019,
    61265020,
    61265021,
    61265090,
    61265091,
    61265092,
    61265041
  };
  public static readonly int[] WeaponTypeLogoUIResource = new int[12]
  {
    61265100,
    61265101,
    61265102,
    61265103,
    61265104,
    61265105,
    61265106,
    61265107,
    61265108,
    61265109,
    61265110,
    61265111
  };
  public const int CharacterHitShieldUI = 61231030;
  public const string ModValColor = "#c6fff2";
  public const int EnergyDropEntity = 22230206;
  public const string ModAttriColor = "#FFD25A";
  public static readonly int[] BattleOverEffectID = new int[2]
  {
    61230447,
    61230448
  };
  public static readonly Color[] AttachPointGlossColor = new Color[4]
  {
    new Color(1f, 1f, 1f),
    new Color(0.749f, 0.176f, 0.055f),
    new Color(1f, 0.176f, 0.176f),
    new Color(1f, 0.431f, 0.0f)
  };
  public static readonly float[] AttachPointGlossIntensity = new float[4]
  {
    0.4f,
    3f,
    3f,
    3.5f
  };
  public const int PushTipTime = 4;
  public const int QuestTipTime = 4;
  public static readonly float[] UIRestrictedAreaScale = new float[2]
  {
    0.7f,
    0.7f
  };
  public const int AutoEvacuateCD = 90;
  public const int WaitNextWaveCD = 20;
  public static readonly Dictionary<RuneType, int> RuneTypeToEffectID = new Dictionary<RuneType, int>()
  {
    {
      RuneType.RuneA,
      61232011
    },
    {
      RuneType.RuneB,
      61232012
    },
    {
      RuneType.RuneC,
      61232013
    },
    {
      RuneType.RuneD,
      61232014
    },
    {
      RuneType.RuneE,
      61232015
    }
  };
  public static readonly Dictionary<RuneType, int> RuneTypeToCompleteEffectID = new Dictionary<RuneType, int>()
  {
    {
      RuneType.RuneA,
      61232149
    },
    {
      RuneType.RuneB,
      61232150
    },
    {
      RuneType.RuneC,
      61232151
    },
    {
      RuneType.RuneD,
      61232152
    },
    {
      RuneType.RuneE,
      61232153
    }
  };
  public static readonly Dictionary<RuneType, int> RuneTypeToFailEffectID = new Dictionary<RuneType, int>()
  {
    {
      RuneType.RuneA,
      61232159
    },
    {
      RuneType.RuneB,
      61232160
    },
    {
      RuneType.RuneC,
      61232161
    },
    {
      RuneType.RuneD,
      61232162
    },
    {
      RuneType.RuneE,
      61232163
    }
  };
  public const int InitialNode = 43600001;
  public const int ChangeNameItem = 34180100;
  public const int ChangeNameShopItem = 44490157;
  public static readonly int[] NameCharacterLimit = new int[2]
  {
    1,
    8
  };
  public const int NumberReports = 5;
  public const int FirstLevelID = 43400001;
  public const int CharacterFallingCameraCutTime = 350;
  public static readonly int[] UiEnergyFx = new int[1]
  {
    13180033
  };
  public static readonly int[] UiShootFx = new int[1]
  {
    13180035
  };
  public static readonly int[] UiDashFx = new int[1]
  {
    13180032
  };
  public static readonly float[] CityIconScale = new float[2]
  {
    1f,
    1f
  };
  public const float CityIconScaleChange = 1f;
  public static readonly int[] ReleaseStuck = new int[2]
  {
    43141056,
    4000
  };
  public static readonly int[] BoundaryRespawn = new int[2]
  {
    43141057,
    2500
  };
  public const int SwitchRoomEffect = 61232091;
  public const int AddWeaponStorageContent = 44490146;
  public const int AddFrameStorageContent = 44490147;
  public const int AddRivenModStorageContent = 44490148;
  public const int AddMechaStorageContent = 44490149;
  public const int AddServantStorageContent = 44490150;
  public const int AddTowerStorageContent = 44490152;
  public const int AddPetStorageContent = 44490178;
  public const int BasicsSchemeAmount = 3;
  public const int LevelCameraMoveSpeed = 1;
  public const int EndlessAutoContinueTime = 20;
  public const float LootItemNextDelayTime = 850f;
  public const float LootItemCoolDownTime = 850f;
  public const float CountdownNotifyTurnRedTime = 15000f;
  public const int RandomItemNumber = 3;
  public static readonly Color CharacterHitMaterialRimColor = new Color(1f, 1f, 1f);
  public static readonly float[] DamageScale = new float[4]
  {
    1f,
    50f,
    1f,
    0.5f
  };
  public const int VoidFissureCD = 43190251;
  public const int MultiAttributeIcon = 61266026;
  public const int CRIV = 15;
  public const int CRGR = 10;
  public const float CRIR = 1f;
  public const int RogueShopRefreshPrice = 15;
  public static readonly float[] PuzzleOneTouchDrawInputConfig = new float[4]
  {
    0.0f,
    0.0f,
    0.5f,
    35f
  };
  public const float RunMinAngleCross = 0.52f;
  public const int RunLFAngle = 30;
  public const int RunRFAngle = 30;
  public const float RunTranslateTime = 0.2f;
  public const float SeismicScreenDamage = 15f;
  public const float ModHighLvRange = 0.75f;
  public const int ModHighRare = 3;
  public const string PositionInTeam = "Char,Char,Mecha,Servant";
  public static readonly int[] SquadCharacterNum = new int[2]
  {
    1,
    2
  };
  public static readonly int[] SquadMechaNum = new int[2]
  {
    0,
    1
  };
  public static readonly int[] SquadServantNum = new int[2]
  {
    0,
    4
  };
  public const int SquadTowerNum = 0;
  public static readonly int[] CombinedProbability = new int[4]
  {
    50,
    25,
    10,
    15
  };
  public static readonly int[] FrameCombinedProbability = new int[4]
  {
    50,
    25,
    10,
    15
  };
  public static readonly float[] FluctuateFix = new float[2]
  {
    0.9f,
    1.1f
  };
  public static readonly float[] FrameFluctuateFix = new float[2]
  {
    0.9f,
    1.1f
  };
  public static readonly float[] CombinedFix = new float[8]
  {
    0.99f,
    0.0f,
    1.2375f,
    -0.495f,
    0.75f,
    0.0f,
    15f / 16f,
    -0.75f
  };
  public static readonly float[] FrameCombinedFix = new float[8]
  {
    0.99f,
    0.0f,
    1.2375f,
    -0.495f,
    0.75f,
    0.0f,
    15f / 16f,
    -0.75f
  };
  public static readonly int[] ValidCityGroup = new int[5]
  {
    16700001,
    16700002,
    16700004,
    16700006,
    16700003
  };
  public static readonly int[] DevCityGroup = new int[7]
  {
    16700007,
    16700008,
    16700009,
    16700010,
    16700011,
    16700012,
    16700013
  };
  public const int MainBaseLevelID = 43400330;
  public const int RivenModRerollStuffID = 34101002;
  public static readonly int[] RivenModTransToolID = new int[2]
  {
    34101003,
    1
  };
  public static readonly int[] RivenModUnveilToolID = new int[2]
  {
    34101000,
    1
  };
  public const int ExchangeRivenItemID = 34101120;
  public const int RivenModTransNeedNum = 1;
  public static readonly int[] RivenModMRLimit = new int[2]
  {
    7,
    12
  };
  public static readonly float[] RoadMinAlpha = new float[2]
  {
    0.2f,
    1f
  };
  public const int MaxStamina_minimum = 0;
  public const int FalterBar = 61266027;
  public const int EliteFalterBar = 61266028;
  public const int RivenPointItem = 34100179;
  public const int DiscountDuration = 172800;
  public const int DefaultMainSceneCharacerID = 19200004;
  public const float LowStamina = 0.3f;
  public static readonly float[] DefaultMainSceneNpcConfig = new float[3]
  {
    2f,
    10f,
    2f
  };
  public const float MaxShakeDMG = 0.07f;
  public const int AimHitShake = 61240057;
  public static readonly int[] VastLandRogueSpawnRange = new int[3]
  {
    25,
    10,
    90
  };
  public const int VastLandRogueSpawnerWaitTime = 5000;
  public const float StepZoomSensitivity = 3f;
  public const float MinStepZoom = -1f;
  public const float MaxStepZoom = 1.5f;
  public static readonly int[] DefaultStateAdd = new int[24]
  {
    36110002,
    36100001,
    36100020,
    36100040,
    36100060,
    36100120,
    36100140,
    36100161,
    36120001,
    36120003,
    36100222,
    36100240,
    36130001,
    36100262,
    36100264,
    36100280,
    36100301,
    36100311,
    36100321,
    36100332,
    36116151,
    36130005,
    36115001,
    36100080
  };
  public const int ShowTeamScene = 61273000;
  public const int EnemylevelShtType = 0;
  public const int MainQuestIcon = 61271730;
  public const int DailyQuestIcon = 61271731;
  public const int WeeklyQuestIcon = 61271734;
  public const int SideQuestIcon = 61271735;
  public const int SpecialSideQuestIcon = 61271736;
  public const int NormalLevelIcon = 61271737;
  public const int AngelStrikeIcon = 61271738;
  public const int AngelStrikeText = 43149930;
  public const int AngelStrikeUnlockQuest = 34850214;
  public const int ParadoxZoneIcon = 61271739;
  public const int ParadoxZoneUnlockQuest = 34850214;
  public const int OverrideNodeIcon = 61271757;
  public const int OverrideNodeText = 43149931;
  public const int RewardLevelIcon = 61271759;
  public const int RewardLevelText = 43149932;
  public const int DailyParadoxIcon = 61271760;
  public const int DailyParadoxText = 43149933;
  public const int ExtremeTestIcon = 61271761;
  public const int ExtremeTestText = 43149934;
  public const int NightmarishInvasionIcon = 61271762;
  public const int NightmarishInvasionText = 43149935;
  public static readonly int[] Dungeon_Gold = new int[1]
  {
    34100001
  };
  public static readonly int[] Dungeon_ModStack = new int[1]
  {
    34160001
  };
  public static readonly int[] Dungeon_Override = new int[1]
  {
    34101002
  };
  public const int Dungeon_Exp = 61211226;
  public static readonly int[] EventDungeon_VoidTraces = new int[1]
  {
    34100010
  };
  public static readonly int[] EventDungeon_Override = new int[1]
  {
    34101002
  };
  public static readonly int[] EventDungeon_ExtremeTest = new int[1]
  {
    34102006
  };
  public const int OnlineLevelIcon = 61271756;
  public static readonly float[] ChestlingConfig = new float[2]
  {
    0.33f,
    99f
  };
  public static readonly int[] CheckNormalRareRate = new int[2]
  {
    30,
    1
  };
  public static readonly int[] CheckDays = new int[37]
  {
    1,
    2,
    3,
    6,
    7,
    13,
    14,
    29,
    30,
    49,
    50,
    99,
    100,
    149,
    150,
    199,
    200,
    249,
    250,
    299,
    300,
    349,
    350,
    364,
    365,
    399,
    400,
    449,
    450,
    499,
    500,
    549,
    550,
    599,
    600,
    649,
    650
  };
  public static readonly int[] CheckRandomText = new int[2]
  {
    43290014,
    0
  };
  public const int EndingPoseCameraResID = 61332000;
  public const float EndingSlowMotionTimeRate = 0.2f;
  public const int CountdownToStartText = 43198003;
  public const int CountdownToStart = 5;
  public static readonly int[] WeaponPolarity = new int[6]
  {
    27,
    1,
    2,
    3,
    4,
    5
  };
  public static readonly int[] FramePolarity = new int[6]
  {
    28,
    6,
    7,
    8,
    9,
    10
  };
  public static readonly int[] MechaPolarity = new int[5]
  {
    29,
    11,
    12,
    13,
    14
  };
  public static readonly int[] ServantPolarity = new int[5]
  {
    30,
    15,
    16 /*0x10*/,
    17,
    18
  };
  public static readonly int[] TowerPolarity = new int[5]
  {
    31 /*0x1F*/,
    19,
    20,
    21,
    22
  };
  public static readonly int[] AFKTowerPolarity = new int[4]
  {
    23,
    24,
    25,
    26
  };
  public static readonly int[] PetPolarity = new int[5]
  {
    32 /*0x20*/,
    33,
    34,
    35,
    36
  };
  public static readonly int[] WeaponModPolarity = new int[5]
  {
    1,
    2,
    3,
    4,
    5
  };
  public static readonly int[] FrameModPolarity = new int[5]
  {
    6,
    7,
    8,
    9,
    10
  };
  public static readonly int[] MechaModPolarity = new int[4]
  {
    11,
    12,
    13,
    14
  };
  public static readonly int[] ServantModPolarity = new int[4]
  {
    15,
    16 /*0x10*/,
    17,
    18
  };
  public static readonly int[] TowerModPolarity = new int[4]
  {
    19,
    20,
    21,
    22
  };
  public static readonly int[] AFKTowerModPolarity = new int[4]
  {
    23,
    24,
    25,
    26
  };
  public static readonly int[] PetModPolarity = new int[4]
  {
    33,
    34,
    35,
    36
  };
  public static readonly int[] AtkPolarity = new int[6]
  {
    1,
    6,
    11,
    15,
    19,
    33
  };
  public static readonly int[] DefPolarity = new int[5]
  {
    7,
    12,
    16 /*0x10*/,
    20,
    34
  };
  public static readonly int[] DoublePolarity = new int[6]
  {
    2,
    8,
    13,
    17,
    21,
    35
  };
  public static readonly int[] ElementPolarity = new int[1]
  {
    3
  };
  public static readonly int[] TriggerPolarity = new int[2]
  {
    4,
    9
  };
  public static readonly int[] ExclusivePolarity = new int[6]
  {
    5,
    10,
    14,
    18,
    22,
    36
  };
  public const int AtkPolarityIcon = 61265121;
  public const int DefPolarityIcon = 61265122;
  public const int DoublePolarityIcon = 61265123;
  public const int ElementPolarityIcon = 61265124;
  public const int TriggerPolarityIcon = 61265125;
  public const int ExclusivePolarityIcon = 61265126;
  public static readonly float[] PolarityEffect = new float[2]
  {
    -0.5f,
    0.25f
  };
  public static readonly int[] PolarityTool = new int[2]
  {
    34101105,
    1
  };
  public static readonly int[] PolarityIcon = new int[36]
  {
    61265121,
    61265123,
    61265124,
    61265125,
    61265126,
    61265121,
    61265122,
    61265123,
    61265125,
    61265126,
    61265121,
    61265122,
    61265123,
    61265126,
    61265121,
    61265122,
    61265123,
    61265126,
    61265121,
    61265122,
    61265123,
    61265126,
    61265127,
    61265127,
    61265127,
    61265127,
    61265128,
    61265128,
    61265128,
    61265128,
    61265128,
    61265128,
    61265121,
    61265122,
    61265123,
    61265126
  };
  public static readonly int[] OmniPolarityTool = new int[2]
  {
    34101113,
    1
  };
  public static readonly int[] FullPowerPolarityTool = new int[2]
  {
    34101116,
    1
  };
  public static readonly int[] OmniFullPowerPolarityTool = new int[2]
  {
    34101118,
    1
  };
  public const int CommonPolarityItemID = 34101105;
  public const int OmniPolarityItemID = 34101113;
  public const int FullPowerPolarityItemID = 34101116;
  public const int OmniFullPowerPolarityItemID = 34101118;
  public const int ValidColorNum = 7;
  public const int ColorantSlot = 5;
  public const int WeaponSlot = 34180029;
  public const int FrameSlot = 34180030;
  public const int MechaSlot = 34180074;
  public const int ServantSlot = 34180075;
  public const int TowerSlot = 34180084;
  public const int RivenModSlot = 34180159;
  public const int GoldBoost = 34180155;
  public const int XpBoost = 34180156;
  public const int MaterialBoost = 34180157;
  public const int ModBoost = 34180158;
  public const int ModStackBoost = 34180010;
  public const int ColorantItem = 34180206;
  public const int ColorantShopItem = 44490151;
  public const int InteractiveUseButtonResID = 61289000;
  public static readonly float[] LevelItemUIScale = new float[2]
  {
    0.7f,
    1.2f
  };
  public const float EnemyBreakFusionTime = 200f;
  public const int PlayerName = 43193049;
  public static readonly int[] TrainngGroundEnemyLevelRange = new int[2]
  {
    1,
    240 /*0xF0*/
  };
  public static readonly int[] TrainngGroundEnemyNumberRange = new int[2]
  {
    1,
    21
  };
  public static readonly int[] TrainngGroundLevel = new int[1]
  {
    43420000
  };
  public const float CameraCollisionHeightLimit = 0.3f;
  public const int InitialUID = 60000000;
  public static readonly int[] AntiAddictionAgeRange = new int[3]
  {
    43181033,
    43181034,
    43181035
  };
  public static readonly int[] WellingQuest = new int[2]
  {
    34855700,
    34855701
  };
  public static readonly int[] WellingLevel = new int[2]
  {
    43420001,
    43420002
  };
  public const int WellingMedal = 34100181;
  public const int WellingPoint = 34100180;
  public const int WinToHomeText = 43190391;
  public const int WinToWaveText = 43190392;
  public const int CountPoint = 61271316;
  public const float MainSceneNpcRotateTime = 1000f;
  public const int LoadingMediaUI = 61279104;
  public static readonly int[] LoginMedia = new int[2]
  {
    61332003,
    61332004
  };
  public static readonly int[] ELMTBUFF = new int[11]
  {
    13155143,
    13155102,
    13155103,
    13155104,
    13155105,
    13155142,
    13155097,
    13155098,
    13155099,
    13155100,
    13155101
  };
  public static readonly int[] AfkTowerELMTBUFF = new int[11]
  {
    13182022,
    13182012,
    13182013,
    13182014,
    13182015,
    13182016,
    13182017,
    13182018,
    13182019,
    13182020,
    13182021
  };
  public static readonly int[] ElementFlag5 = new int[2]
  {
    1,
    3
  };
  public static readonly int[] ElementFlag6 = new int[2]
  {
    2,
    4
  };
  public static readonly int[] ElementFlag7 = new int[2]
  {
    3,
    4
  };
  public static readonly int[] ElementFlag8 = new int[2]
  {
    1,
    2
  };
  public static readonly int[] ElementFlag9 = new int[2]
  {
    3,
    2
  };
  public static readonly int[] ElementFlag10 = new int[2]
  {
    1,
    4
  };
  public const int BattlePassWeeklyQuestLimit = 2;
  public const int BattlePassRankSale = 44400009;
  public const int BattlePassAdvancedSale = 44400006;
  public const int BattlePassUltraSale = 44400007;
  public const int BattlePasssSupplementSale = 44400008;
  public const int BattlePassNormalQuestEXPLimit = 4000;
  public const int BPDescribe = 43170163;
  public const int BPDescribeL = 43170162;
  public const int BPDescribeU = 43170041;
  public const int BPBuyRankText = 43192930;
  public const int BPCurrency = 34100183;
  public const int BPLoopDescribeText = 43198266;
  public const int AdvancedBattlePassNormalQuestEXPExtra = 0;
  public const int BattlePassAnimResID = 61801001;
  public static readonly int[] BattlePassVideoResID = new int[2]
  {
    61801002,
    61801003
  };
  public static readonly float[] ElementDotFormulaDotFix = new float[11]
  {
    0.35f,
    0.5f,
    0.5f,
    0.5f,
    0.5f,
    0.35f,
    0.5f,
    0.5f,
    0.5f,
    0.5f,
    0.5f
  };
  public static readonly float[] EnemyElementDotFormulaDotFix = new float[11]
  {
    0.35f,
    0.5f,
    0.5f,
    0.5f,
    0.5f,
    0.35f,
    0.5f,
    0.5f,
    0.5f,
    0.5f,
    0.5f
  };
  public static readonly float[] AfkTowerElementDotFormulaDotFix = new float[11]
  {
    0.0f,
    1f,
    0.2f,
    0.5f,
    0.5f,
    0.65f,
    1f,
    0.25f,
    1f,
    1f,
    1f
  };
  public const int BuffTips = 61266029;
  public const int AffixBuffTips = 61266031;
  public const int RewardBoxScene = 61274270;
  public const int QuickEquipClickTime = 22600010;
  public static readonly int[] RenameQuest = new int[2]
  {
    34900001,
    34850057
  };
  public const int AutomaticAimingBox = 61270186;
  public const int WildOfferCD = 22600003;
  public const int WildOfferFailedCD = 22600002;
  public static readonly int[] WildOfferWeight = new int[2]
  {
    53,
    11
  };
  public const int WildOfferFailedFixed = 29;
  public const int OnceSlotCostValue = 1;
  public const int OnceCountMaxSlot = 10;
  public const int SlotVoucherItem = 34100007;
  public const int SlotGuarantee = 300;
  public const int SlotOptionalChoiceItem = 34100186;
  public const int SlotVoucherCloseExpiration = 604800;
  public const int FakeSlotVoucherItem = 34100008;
  public static readonly int[] CurrencyProtect = new int[36]
  {
    10000,
    100,
    1,
    1,
    1,
    1,
    1,
    1,
    100,
    100,
    100,
    100,
    100,
    100,
    10,
    10,
    10,
    10,
    100,
    10,
    10,
    10,
    10,
    10,
    100,
    10,
    10,
    10,
    10,
    10,
    10,
    10,
    10,
    10,
    10,
    10
  };
  public const int FakeSlotItemPool = 88810099;
  public const int FakeSlotBaseNumber = 60;
  public const string PetBoxUpgradeCurrencyType = "Gold";
  public const int PetBoxMaximumResourceGainTime = 22600003;
  public static readonly BuffTag[] ElementTags = new BuffTag[11]
  {
    BuffTag.CutElem,
    BuffTag.IceElem,
    BuffTag.ElcElem,
    BuffTag.FireElem,
    BuffTag.ToxinElem,
    BuffTag.GasElem,
    BuffTag.RadiElem,
    BuffTag.PoisonElem,
    BuffTag.MagneticElem,
    BuffTag.EtherElem,
    BuffTag.VirusElem
  };
  public static readonly BuffTag[] DamageTags = new BuffTag[7]
  {
    BuffTag.Burn,
    BuffTag.CutElem,
    BuffTag.ElcElem,
    BuffTag.FireElem,
    BuffTag.ToxinElem,
    BuffTag.PoisonElem,
    BuffTag.VirusElem
  };
  public static readonly InfinityFlags<BuffFlag> StrongControlFlags = InfinityFlags<BuffFlag>.Or(BuffFlag.Stun, BuffFlag.Root, BuffFlag.Frozen);
  public static readonly BuffTag[] WeakControlTags = new BuffTag[2]
  {
    BuffTag.IceElem,
    BuffTag.EtherElem
  };
  public static readonly InfinityFlags<BuffFlag> StealthFlags = InfinityFlags<BuffFlag>.Or(BuffFlag.Invisible);
  public static readonly float[] LinkUnitUIShifting = new float[3]
  {
    0.0f,
    1.8f,
    0.0f
  };
  public const int UIMaterialIcon = 61271560;
  public const int UIBluePrintIcon = 61271561;
  public const int UIWeaponIcon = 61271562;
  public const int UIModIcon = 61271563;
  public const int UISpecialIcon = 61271564;
  public const float PetMaxMood = 100f;
  public static readonly float[] PetMoodCosAndRes = new float[2]
  {
    4f,
    8f
  };
  public const int ReputationRefreshCount = 5;
  public const int EnemyFallDeadHeight = 200;
  public const int WellingRound = 30;
  public static readonly Dictionary<MaterialType, Color> EnemyHPUIColor = new Dictionary<MaterialType, Color>()
  {
    {
      MaterialType.Flesh,
      new Color(0.749f, 0.247f, 0.243f)
    },
    {
      MaterialType.Mech,
      new Color(0.871f, 0.541f, 0.322f)
    },
    {
      MaterialType.Energy,
      new Color(0.0f, 0.659f, 0.757f)
    },
    {
      MaterialType.Void,
      new Color(0.635f, 0.094f, 0.651f)
    }
  };
  public const int HunterMedal = 34171001;
  public static readonly Color[] EmoColor = new Color[3]
  {
    new Color(0.498f, 0.686f, 0.388f),
    new Color(0.906f, 0.843f, 0.486f),
    new Color(0.906f, 0.486f, 0.486f)
  };
  public static readonly float[] ColorFloat = new float[2]
  {
    0.2f,
    0.5f
  };
  public static readonly int[] ReputationUnlockQuest = new int[3]
  {
    34850096,
    34850097,
    34850098
  };
  public static readonly int[] ReputationCurrency = new int[3]
  {
    34100159,
    34100160,
    34100161
  };
  public static readonly float[] ScoreTextScreenOffset = new float[2]
  {
    0.0f,
    200f
  };
  public static readonly int[] FarEnemySpawnRange = new int[2]
  {
    50,
    500
  };
  public static readonly int[] MapDroneLow_Mini = new int[1]
  {
    61272550
  };
  public static readonly int[] MapDroneLow_Mini_Position = new int[3]
  {
    -20,
    90,
    50
  };
  public const int MapDroneLow_Mini_Scale = 240 /*0xF0*/;
  public static readonly float[] LockpickingPuzzleConfig = new float[1]
  {
    0.1f
  };
  public const int ReactorNumber = 5;
  public static readonly int[] ReactorStone = new int[3]
  {
    34171002,
    34171003,
    34171004
  };
  public const int SynthesisNumber = 3;
  public static readonly int[] RoguePreinstallSet = new int[3]
  {
    2,
    1,
    0
  };
  public static readonly int[] RandomName = new int[3]
  {
    43198713,
    43198714,
    43198715
  };
  public const float RoleLerpTime = 0.5f;
  public const int DefaultEventNoobBook = 60601000;
  public const int UnlockHardNodeRoadSRank = 30;
  public const int MRPrefab = 61211001;
  public const int UnlockHardNode = 43600001;
  public const int WheelNum = 36;
  public const int RewardBoxCameraEffect = 61274094;
  public static readonly int[] CrosshairRangeRangeShow = new int[4]
  {
    1,
    2,
    5,
    10
  };
  public static readonly int[] CrosshairRangeRangeName = new int[5]
  {
    43190539,
    43190540,
    43190541,
    43190542,
    43190543
  };
  public const int RewardBoxInteraction = 20000105;
  public static readonly Dictionary<MaterialType, Color> EnemySHDUIColor = new Dictionary<MaterialType, Color>()
  {
    {
      MaterialType.Flesh,
      new Color(0.749f, 0.247f, 0.243f)
    },
    {
      MaterialType.Mech,
      new Color(1f, 0.961f, 0.0f)
    },
    {
      MaterialType.Energy,
      new Color(0.0f, 0.659f, 0.757f)
    },
    {
      MaterialType.Void,
      new Color(0.635f, 0.094f, 0.651f)
    }
  };
  public static readonly int[] TowerPowerEntity = new int[5]
  {
    22230193,
    22230194,
    22230195,
    22230196,
    22231181
  };
  public const int RoadsRankExp = 34180086;
  public const int GeneExtractLimit = 2;
  public const float ShineRate = 0.07f;
  public const int CureTime = 22600001;
  public const float NormalInheritanceRate = 0.33f;
  public const float RareInheritanceRate = 0.1f;
  public const int MapIcon = 61266111;
  public const int ExitMech = 61210333;
  public const int MaxModBaseSlot = 8;
  public const int MaxModPetSlot = 10;
  public const int AuraSlotIndex = 9;
  public const int ExilusSlotIndex = 10;
  public const int ArcaneSlotIndex = 11;
  public const float AuraSamePolarityRate = 2f;
  public const float AuraEmptyPolarityRate = 1f;
  public const float AuraDifferentPolarityRate = 0.8f;
  public static readonly int[] DefaultUnlockHardNode = new int[6]
  {
    43600200,
    43600017,
    43600600,
    43600601,
    43600602,
    43600603
  };
  public const int DieLimitTime = 480;
  public const float DieLimitVal = 140f;
  public static readonly int[] GuildHeadRes = new int[6]
  {
    61800000,
    61800001,
    61800002,
    61800003,
    61800004,
    61800005
  };
  public static readonly int[] GuildHeadName = new int[6]
  {
    43850128,
    43850129,
    43850130,
    43850131,
    43850132,
    43850133
  };
  public static readonly int[] GuildHeadDes = new int[6]
  {
    43850086,
    43850087,
    43850088,
    43850089,
    43850090,
    43850091
  };
  public const int TaskReputationRewardRate = 500;
  public const int TaskReputationLimitBase = 3000;
  public const int MRReputationLimitBase = 6000;
  public const int MRReputationLimitRate = 500;
  public static readonly int[] ColorRandom = new int[10]
  {
    10,
    10,
    10,
    10,
    10,
    10,
    20,
    20,
    20,
    50
  };
  public const int HightestRarity = 4;
  public const int GuildStartEnergy = 20;
  public const int CubeUpgradeMeterial = 34100010;
  public static readonly int[] CubeUpgradeMeterialNumber = new int[2]
  {
    50,
    50
  };
  public const int CraftGetItemVideo_Weapon = 61271160;
  public const int CraftGetItemVideo_Frame = 61271160;
  public const int UncompensationExcessItems = 34100010;
  public const int CurrentChestAirDate = 1;
  public const int VoidTracesItem = 34100010;
  public const int RivenGoldItem = 34100011;
  public const int ModCoreItem = 34100012;
  public const int ProfileMaxDesText = 60;
  public const int EliteDieLimitTime = 480;
  public const float EliteDieLimitVal = 190f;
  public const int UnlockOnlineTeamSystem = 35900024;
  public const float FriendRequestPopDuration = 8f;
  public const int MaxPartySize = 3;
  public const int MatchmakingTimeLimit = 20;
  public static readonly int[] MatchmakingTimeWeight = new int[2]
  {
    5,
    70
  };
  public static readonly int[] MatchmakingFrameWeight = new int[3]
  {
    20,
    -6,
    10
  };
  public static readonly int[] MatchmakingWeaponWeight = new int[3]
  {
    20,
    -6,
    10
  };
  public static readonly int[] MatchmakingMRWeight = new int[3]
  {
    8,
    -3,
    5
  };
  public const int MatchmakingDefaultWeight = 1000;
  public const int MatchmakingFinishWaitIngTime = 4;
  public const int CityRoomSize = 32 /*0x20*/;
  public static readonly int[] PlayerHeadRes = new int[3]
  {
    61800500,
    61800501,
    61800502
  };
  public const int ModRateBoost = 34180573;
  public static readonly int[] ModBGRareImage = new int[6]
  {
    61273034,
    61273035,
    61273036,
    61273037,
    61273038,
    61273039
  };
  public static readonly int[] ItemBGRareImage = new int[6]
  {
    61273007,
    61273008,
    61273009,
    61273010,
    61273011,
    61273012
  };
  public static readonly int[] ShopItemBGRareImage = new int[6]
  {
    61273013,
    61273014,
    61273015,
    61273016,
    61273017,
    61273018
  };
  public static readonly int[] ModDetailBGRareImage = new int[6]
  {
    61273019,
    61273020,
    61273021,
    61273022,
    61273023,
    61273024
  };
  public static readonly int[] SmallModFrame2_0 = new int[6]
  {
    61273046,
    61273047,
    61273048,
    61273049,
    61273050,
    61273051
  };
  public static readonly int[] MiddleModFrame2_0 = new int[6]
  {
    61273052,
    61273053,
    61273054,
    61273055,
    61273056,
    61273057
  };
  public static readonly int[] SmallRivenModBack2_0 = new int[5]
  {
    61273088,
    61273089,
    61273090,
    61273091,
    61273092
  };
  public static readonly int[] MiddleRivenModFrame2_0 = new int[5]
  {
    61273078,
    61273079,
    61273080,
    61273081,
    61273082
  };
  public static readonly int[] MiddleRivenModWeaponIcon2_0 = new int[5]
  {
    61273083,
    61273084,
    61273085,
    61273086,
    61273087
  };
  public const string MiddleRivenModWeaponColor2_0 = "#FF7649,#FFFF9F,#6DFFFF,#A1FFB9,#C099FF";
  public static readonly int[] MiddleRivenModFrame2_2_0 = new int[5]
  {
    61273093,
    61273094,
    61273095,
    61273096,
    61273097
  };
  public static readonly int[] MiddleRivenModRole2_0 = new int[1]
  {
    61273098
  };
  public static readonly int[] MiddleRivenModRoleIcon2_0 = new int[1]
  {
    61273101
  };
  public const string MiddleRivenModRoleColor2_0 = "#FFD165";
  public static readonly int[] MiddleRivenModRole2_2_0 = new int[1]
  {
    61273099
  };
  public static readonly int[] WeaponBaseModBg = new int[5]
  {
    61273058,
    61273062,
    61273066,
    61273070,
    61273074
  };
  public static readonly int[] RoleBaseModBg = new int[5]
  {
    61273059,
    61273063,
    61273067,
    61273071,
    61273075
  };
  public static readonly int[] MechaBaseModBg = new int[5]
  {
    61273060,
    61273064,
    61273068,
    61273072,
    61273076
  };
  public static readonly int[] TowerBaseModBg = new int[5]
  {
    61273060,
    61273064,
    61273068,
    61273072,
    61273076
  };
  public static readonly int[] PetBaseModBg = new int[5]
  {
    61273102,
    61273103,
    61273104,
    61273105,
    61273077
  };
  public static readonly int[] SmallRivenFrameModBack2_0 = new int[1]
  {
    61273100
  };
  public static readonly int[] BattlePassItemBGRareImage = new int[6]
  {
    61800901,
    61800902,
    61800903,
    61800904,
    61800905,
    61800906
  };
  public static readonly int[] BP6ItemDetailRareBg = new int[6]
  {
    61800913,
    61800914,
    61800915,
    61800916,
    61800917,
    61800918
  };
  public static readonly int[] BP6ShopItemRareBg = new int[6]
  {
    61800907,
    61800908,
    61800909,
    61800910,
    61800911,
    61800912
  };
  public static readonly int[] ShoppingTipsWindowRareBg = new int[6]
  {
    61273040,
    61273041,
    61273042,
    61273043,
    61273044,
    61273045
  };
  public const int ModWeaponIconImage = 61273026;
  public const int ModCharIconImage = 61273025;
  public const int ModMechaIconImage = 61273027;
  public const int ModTowerIconImage = 61273028;
  public const int ModReactorIconImage = 61273028;
  public const int MRWindowHoldTime = 3000;
  public const int SnakeYearGold = 34100187;
  public static readonly int[] GoldActivityRewardsGrowth = new int[2]
  {
    25000,
    2500
  };
  public static readonly int[] ModStackActivityRewardsGrowth = new int[2]
  {
    500,
    50
  };
  public static readonly int[] RoadsRankExpActivityRewardsGrowth = new int[2]
  {
    2700,
    100
  };
  public static readonly int[] ActivityRewardsItems = new int[6]
  {
    34180012,
    34160001,
    34180086,
    34280002,
    34103001,
    34102010
  };
  public static readonly int[] BasePointRewardsGrowth = new int[2]
  {
    50,
    5
  };
  public static readonly int[] TecPointRewardsGrowth = new int[2]
  {
    5000,
    500
  };
  public static readonly int[] AccessoryGoldRewardsGrowth = new int[2]
  {
    10,
    2
  };
  public static readonly int[] NewYearEventBtnText = new int[5]
  {
    43871004,
    43871005,
    43871006,
    43871007,
    43871008
  };
  public const int MRWindowTutorialShtID = 35500009;
  public const int ClubCreatorQuest = 34910015;
  public const int ClubParticipantQuest = 34910016;
  public const int DailyUnlockQuest = 34860140;
  public const int WeeklyUnlockQuest = 34860140;
  public const int EnergyButton = 61210960;
  public const int CDButton = 61210959;
  public const int FuelButton = 61210961;
  public static readonly int[] MRWindowAlertText = new int[2]
  {
    43144072,
    43144073
  };
  public static readonly float[] OnlineEnemyHPFix = new float[3]
  {
    1f,
    1.9f,
    2.7f
  };
  public const int SpawnerMaxWave = 30;
  public const int SlotMachineScreen = 61289089;
  public const int ItemPriceMaxShowNumber = 6;
  public static readonly int[] OfflineLevelEntityList = new int[1]
  {
    22230055
  };
  public static readonly int[] OnlineMainPlayerEntityList = new int[1]
  {
    22231252
  };
  public const int ElementGold = 34100196;
  public const int PassExamTimelinePrefab = 61700043;
  public const int NoobBookMaxStageID = 60608000;
  public const int ResurrectionTimes = 1;
  public const int ResurrectionTiming = 20;
  public const int MonsterMaxLevel = 999;
  public const float MaxTempMaxShe = 1200f;
  public const int ExpressionShowTime = 3;
  public static readonly float[] ExpressionShowSettings = new float[3]
  {
    15f,
    3f,
    0.6f
  };
  public static readonly int[] BasicWheelExpression = new int[6]
  {
    34251000,
    34251001,
    34251002,
    34251003,
    34251004,
    34251005
  };
  public const float MinReloadTime = 0.0f;
  public const float MaxInteractiveObjectOnlineQuantity = 30f;
  public const int BountyOneLimit = 11;
  public const int BountyExtraLimit = 5;
  public const int BountySumLimit = 30;
  public static readonly int[] TheDeadLandMarkAutoPara = new int[3]
  {
    7,
    14,
    24
  };
  public static readonly float[] PetFigureRange = new float[2]
  {
    0.5f,
    1.5f
  };
  public static readonly float[] PetScaleRange = new float[2]
  {
    0.7f,
    1.3f
  };
  public const int ShootingRangeTimeScore = 50;
  public const string ShootingRangeTimeTag = "countDown";
  public const string ShootingRangeTargetNumTag = "targetHit";
  public const string ShootingRangeTargetHitTag = "targetNum";
  public const string ShootingRangeBullsEyeNumTag = "bullsEyeNum";
  public const string ShootingRangeBullsEyeHitTag = "bullsEyeHit";
  public const float PetEggRate = 0.1f;
  public const int HatchCore = 34171008;
  public const string PetRenameCurrencyType = "Diamond";
  public const string PetReleaseCurrencyType = "Gold";
  public const int PetRenameCurrencyNum = 15;
  public const int PetReleaseCurrencyNum = 2500;
  public const int PetHatchAccelerateCost = 50;
  public const int PetHatchUpgradeAccelerateCost = 25;
  public const int TranscriptionAccelerateCost = 15;
  public static readonly int[] StalkerParameter = new int[4]
  {
    5,
    10,
    30,
    5
  };
  public static readonly float[] StalkerWeightCompensation = new float[1]
  {
    0.5f
  };
  public static readonly float[] StalkerWeightSet = new float[3]
  {
    8f,
    9f,
    10f
  };
  public static readonly float[] StalkerSpawnRate = new float[3]
  {
    0.8f,
    0.9f,
    1f
  };
  public static readonly int[] StalkerPool = new int[2]
  {
    22400101,
    22400102
  };
  public static readonly int[] StalkerDrop = new int[2]
  {
    34380313,
    34380314
  };
  public static readonly int[] HardLevelUnlockQuestPool = new int[1]
  {
    34970022
  };
  public static readonly int[] TradeAttendTimeMax = new int[2]
  {
    30,
    30
  };
  public const int AfkRewardsEfficiency = 900;
  public const int AfkRandomPoolEfficiency = 900;
  public const int CloakPosition = 9;
  public const int WingPosition = 15;
  public static readonly Dictionary<BuffTag, Color> BuffHpBarColor = new Dictionary<BuffTag, Color>()
  {
    {
      BuffTag.AmberYellow,
      new Color(1f, 0.741f, 0.0f)
    },
    {
      BuffTag.OliveGreen,
      new Color(0.467f, 0.643f, 0.188f)
    },
    {
      BuffTag.BrightRed,
      new Color(0.839f, 0.145f, 0.145f)
    },
    {
      BuffTag.White,
      new Color(1f, 1f, 1f)
    },
    {
      BuffTag.NeonGreen,
      new Color(0.0f, 1f, 0.271f)
    },
    {
      BuffTag.SkyBlue,
      new Color(0.345f, 0.682f, 1f)
    },
    {
      BuffTag.CoralOrange,
      new Color(0.992f, 0.486f, 0.349f)
    },
    {
      BuffTag.MediumGray,
      new Color(0.569f, 0.569f, 0.569f)
    },
    {
      BuffTag.VioletPurple,
      new Color(0.596f, 0.329f, 1f)
    },
    {
      BuffTag.MintGreen,
      new Color(0.655f, 1f, 0.937f)
    }
  };
  public const int SpeEnemyHp = 61270075;
  public const int CheckUnlockQuest = 34850101;
  public static readonly Dictionary<FactionType, float[]> FactionHp = new Dictionary<FactionType, float[]>()
  {
    {
      FactionType.Mech,
      new float[4]{ 0.015f, 10.73f, 2.12f, 0.72f }
    },
    {
      FactionType.Flesh,
      new float[4]{ 0.015f, 13.42f, 2.12f, 0.55f }
    },
    {
      FactionType.Void,
      new float[4]{ 0.0225f, 16.1f, 2.12f, 0.72f }
    },
    {
      FactionType.Tiangong,
      new float[4]{ 0.015f, 10.73f, 2.1f, 0.69f }
    },
    {
      FactionType.Epic,
      new float[4]{ 0.015f, 10.73f, 2f, 0.5f }
    }
  };
  public static readonly Dictionary<FactionType, float[]> FactionShield = new Dictionary<FactionType, float[]>()
  {
    {
      FactionType.Mech,
      new float[4]{ 0.02f, 1.6f, 1.75f, 0.75f }
    },
    {
      FactionType.Flesh,
      new float[4]{ 0.02f, 2f, 1.76f, 0.76f }
    },
    {
      FactionType.Void,
      new float[4]
    },
    {
      FactionType.Tiangong,
      new float[4]{ 0.02f, 2f, 1.75f, 0.75f }
    },
    {
      FactionType.Epic,
      new float[4]{ 0.02f, 2f, 1.75f, 0.75f }
    }
  };
  public static readonly int[] RoleSkillLevelDownConsume = new int[2]
  {
    34180618,
    1
  };
  public const int HealthDropEntity = 22230874;
  public static readonly int[] PhoneNumberCheckFirstReward = new int[2]
  {
    34100164,
    50
  };
  public static readonly int[] PhoneNumberCheckMonthlyReward = new int[2]
  {
    34100007,
    10
  };
  public static readonly Dictionary<int, int> MiniMapUnderA = new Dictionary<int, int>()
  {
    {
      61289031,
      20
    },
    {
      61289032,
      20
    },
    {
      61289035,
      20
    },
    {
      61289036,
      20
    },
    {
      61289039,
      20
    },
    {
      61289040,
      20
    },
    {
      61289043,
      20
    },
    {
      61289044,
      20
    },
    {
      61289047,
      20
    },
    {
      61289048,
      20
    }
  };
  public const string FurTagRankA = "Device,Decoration,Table";
  public const string FurTagRankB = "ProductDevice,GroundDecoration,StandDecoration,WallDecoration,CeilingDecoration,SmallTable,MiddleTable,LargeTable";
  public const int ChatUnlockQuest = 34850101;
  public const int HelmetPosition = 10;
  public const int ReputationDescribe = 43193512;
  public static readonly int[] JumpVXActivityReward = new int[2]
  {
    34100164,
    50
  };
  public const int JumptoTecTree = 25870002;
  public const int FarEnemyGroupRetryTime = 5000;
  public const int AsynchronousEvacuationWaitingTime = 60000;
  public static readonly int[] QuestionList = new int[2]
  {
    77700001,
    77700003
  };
  public const int PetBreedTime = 22600028;
  public const int PetHatchTime = 22600028;
  public const int PetExtractTime = 22600029;
  public const int PetChangeName = 34171020;
  public const int CircletPosition = 11;
  public const int AfterimagePosition = 12;
  public static readonly float[] ResurrectionState = new float[2]
  {
    0.5f,
    0.5f
  };
  public const string Circlet_BONE_NAME = "Bip001 Head";
  public const string HELMET_BONE_NAME = "Bip001 Head";
  public const string Tail_BONE_NAME = "Bip001 Pelvis";
  public const string Afterimage_BONE_NAME = "Bip001 Pelvis";
  public const string Phantom_BONE_NAME = "Bip001";
  public const string Wing_BONE_NAME = "Bip001 Spine2";
  public const int BasePointLimit = 10000;
  public const int AccessoryGoldLimit = 1000;
  public const int PetNumLimit = 200;
  public static readonly int[] ActionLineType = new int[6]
  {
    61932901,
    61932902,
    61932903,
    61932904,
    61932905,
    61932906
  };
  public static readonly int[] RivenModExchangeConsumeItem = new int[2]
  {
    34101120,
    1
  };
  public static readonly int[] CommonModExchangeConsumeItem = new int[2]
  {
    34160001,
    1000
  };
  public static readonly int[] PolarityBaseInputWeight = new int[2]
  {
    1000,
    3000
  };
  public static readonly float[] PolarityPercent = new float[2]
  {
    0.15f,
    2.16f
  };
  public static readonly int[] CategoryBaseInputWeight = new int[2]
  {
    1000,
    3000
  };
  public static readonly float[] CategoryPercent = new float[2]
  {
    0.15f,
    2.16f
  };
  public static readonly int[] RareBaseInputWeight = new int[2]
  {
    1000,
    3000
  };
  public static readonly float[] RarePercent = new float[2]
  {
    0.15f,
    2.16f
  };
  public const int FactoryCraftWindowAni = 61932100;
  public const int SumRechargeRuleLangID = 43934003;
  public static readonly float[] FactoryGoPosition = new float[6]
  {
    -0.4f,
    0.5f,
    28.3f,
    0.0f,
    359.6f,
    0.0f
  };
  public static readonly int[] DiffClientLoginPCReward = new int[1]
  {
    88850278
  };
  public static readonly int[] DiffClientLoginMobileReward = new int[1]
  {
    88850278
  };
  public static readonly int[] DiffClientLoginIOSReward = new int[1]
  {
    88850278
  };
  public static readonly int[] RivenModIDToufang = new int[6]
  {
    34101100,
    34101101,
    34101102,
    34101103,
    34101104,
    34101115
  };
  public const int PetShineResId = 61233708;
  public const int InvitePlayerBindReward = 88850277;
  public const int ArAlloyDecayTime = 22600003;
  public const int ArAlloyHalfTime = 22600003;
  public static readonly int[] ArAlloyChange = new int[2]
  {
    34171009,
    34171011
  };
  public static readonly float[] ArAlloyHalfCount = new float[2]
  {
    3.417101E+07f,
    0.5f
  };
  public static readonly int[] PetOperationMoney = new int[2]
  {
    34180062,
    1
  };
  public const int PetEggIcon = 62600001;
  public const int PetSliceIcon = 62600005;
  public static readonly int[] InvitePlayerTimeValue = new int[2]
  {
    14,
    90
  };
  public static readonly float[] DropMailMaxTips = new float[2]
  {
    100f,
    0.95f
  };
  public const int SuspensionPosition = 13;
  public const int PhantomPosition = 14;
  public static readonly int[] ActivityEnemyParameter = new int[4]
  {
    5,
    10,
    30,
    5
  };
  public static readonly float[] ActivityEnemyWeightCompensation1 = new float[1]
  {
    0.3f
  };
  public static readonly float[] ActivityEnemyWeightCompensation2 = new float[1]
  {
    0.6f
  };
  public static readonly float[] ActivityEnemyWeightSet1 = new float[3]
  {
    8f,
    9f,
    10f
  };
  public static readonly float[] ActivityEnemyWeightSet2 = new float[3]
  {
    8f,
    9f,
    10f
  };
  public static readonly float[] ActivityEnemySpawnRate1 = new float[3]
  {
    0.8f,
    0.9f,
    1f
  };
  public static readonly float[] ActivityEnemySpawnRate2 = new float[3]
  {
    0.8f,
    0.9f,
    1f
  };
  public static readonly int[] ActivityEnemyPool = new int[1]
  {
    22400101
  };
  public static readonly int[] ActivityEnemyDrop = new int[1]
  {
    34380313
  };
  public const string WeaponBraneType = "EC,SI,BF,VV,LZ,SP";
  public static readonly float[] DecorateSwitchCamPos = new float[3]
  {
    0.0f,
    4f,
    -30.31f
  };
  public static readonly float[] DecorateSwitchCamRot = new float[3]
  {
    355f,
    0.0f,
    0.0f
  };
  public static readonly int[] DecorateSwitchDefault = new int[1]
  {
    72000001
  };
  public static readonly float[] DecorateSwitchSetPos = new float[3]
  {
    -0.41f,
    -0.34f,
    -10.69f
  };
  public static readonly float[] DecorateSwitchSetRot = new float[3]
  {
    0.0f,
    180f,
    0.0f
  };
  public static readonly int[] EnemyTypeWeight = new int[5]
  {
    1,
    8,
    40,
    1,
    40
  };
  public static readonly int[] EnemyTypeWeight1 = new int[5]
  {
    40,
    8,
    1,
    1,
    40
  };
  public const int DefaultTeamSupportNum = 1;
  public static readonly int[] HunXiaoNPCState = new int[3]
  {
    20122210,
    36116161,
    36116160
  };
  public static readonly int[] LapasikaFactionInteractor = new int[2]
  {
    20102178,
    36116172
  };
  public static readonly int[] JinshaFactionInteractor = new int[2]
  {
    20101178,
    36116171
  };
  public static readonly int[] OliverFactionInteractor = new int[2]
  {
    20103178,
    36116173
  };
  public static readonly float[] WorldPoolDropRate = new float[5]
  {
    0.15f,
    0.15f,
    0.15f,
    0.15f,
    0.0f
  };
  public static readonly int[] WorldPoolID = new int[1]
  {
    64190036
  };
  public const int RivenModOrderTitle01 = 44650001;
  public const int RivenModOrderDesc01 = 44650002;
  public const int RivenModOrderTitle02 = 44650003;
  public const int RivenModOrderDesc02 = 44650004;
  public const int RivenModOrderTitle03 = 44650005;
  public const int RivenModOrderDesc03 = 44650006;
  public static readonly int[] OrderSubmissionShopBG = new int[6]
  {
    62581000,
    62581001,
    62581002,
    62581003,
    62581004,
    62581005
  };
  public const int TownPlayerRetentionDays = 7;
  public const int RandomOfflinePlayersInTown = 30;
  public const int BattlePassExtraRewardLevel = 80 /*0x50*/;
  public const int AccessoryShopperRes = 61262243;
  public const int AccessoryShopperAnimRes = 1687001;
  public const int OrderSubmissionNodeID = 43600017;
  public const int SupportMechaLimit = 1;
  public const int SupportTowerLimit = 4;
  public const int SupportServantLimit = 4;
}
