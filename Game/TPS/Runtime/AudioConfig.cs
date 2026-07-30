// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AudioConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using XLua;

#nullable disable
namespace TPS.RunTime;

[LuaCallCSharp(GenFlag.No)]
public static class AudioConfig
{
  public static Dictionary<DeadAudioEnum, int> EnemyDeadAudioDic = new Dictionary<DeadAudioEnum, int>()
  {
    {
      DeadAudioEnum.Default,
      61250129
    },
    {
      DeadAudioEnum.Medium,
      61255005
    },
    {
      DeadAudioEnum.Large,
      61255006
    },
    {
      DeadAudioEnum.Special,
      61250097
    }
  };
  public const int DefaultCharacterID = 16100038;
  public const int DefaultEnemyID = 22100001;
  public const int JumpAudio = 61250006;
  public const int Jump2Audio = 61250107;
  public const int FallAudio = 61250120;
  public const int SpecifyFallAudio = 61250028;
  public const int DeadAudio = 61250297;
  public const int CharacterBeHit = 61250296;
  public const int CharacterNormalHit = 61250025;
  public const int CharacterCritHit = 61250030;
  public const int CharacterSkillN2Hit = 61250047;
  public const int CharacterSkillN2CritHit = 61250048;
  public const int CharacterSkillAHit = 61250303;
  public const int CharacterSkillRHit = 61250039;
  public const int CharacterSkillA5Hit = 61250441;
  public const int DashAudio = 61250007;
  public const int Skill_A = 61250008;
  public const int FootStep = 61250119;
  public const int SpecifyFootStep = 61250002;
  public const int StartRun = 61250292;
  public const int City_JumpAudio = 61250442;
  public const int City_Jump2Audio = 61250107;
  public const int City_SpecifyFootStep = 61250443;
  public const int City_SpecifyFallAudio = 61250444;
  public const int EnemyHitWeakness = 61250110;
  public const int EnemyHitSuppress = 61250238;
  public const int EnemyStiff = 61250126;
  public const int EnemyOnDead = 61250129;
  public const int EnemyMediumOnDead = 61255005;
  public const int EnemyLargeOnDead = 61255006;
  public const int EnemyBeKill = 61250470;
  public const int ShootHitGround = 61250112;
  public const int ShootHitEnemy = 61250113;
  public const int ShootHitCharacter = 61250460;
  public const int ShootHitSubCharacter = 61250461;
  public const int ShootHitWeakEnemy = 61250446;
  public const int ChangeCharacter = 61250128;
  public const int CharaShootSkillAOE = 61250029;
  public const int CharaRSkillAOE = 61250042;
  public const int CharaASkillAOE = 61250035;
  public const string PlayerBeHit = "Play_player_hit";
  public const int MainRoomBGM = 61250220;
  public const int MainRoomAmbient = 61255092;
  public const int EnterRoleBGM = 61250262;
  public const int EnterMapBGM = 61250298;
  public const int EnterTeamBGM = 61250451;
  public const int StopEnemySkill = 61250233;
  public const int StopCharacterSkillR = 61250234;
  public const int StopCharacterShoot = 61250235;
  public const int StopCharacterAllAudio = 61250455;
  public const int StopInteraction = 61250236;
  public const int StopAllied = 61250449;
  public const int StopSound = 61250281;
  public const int FinalSound = 61250230;
  public const int CharacterFungus = 61250239;
  public const int SpecialEnemyOnDead = 61250097;
  public const int EnemyBeHit = 61250004;
  public const int EnemySpawn = 61250096;
  public const int EnemyMove = 61250321;
  public const int CharacterMainClick = 61250240;
  public const int CharacterMainland = 61250243;
  public const int CharacterMainCommission = 61250244;
  public const int CharacterGet = 61250245;
  public const int CharacterDevelopmentpage = 61250246;
  public const int CharacterChangeSkin = 61250247;
  public const int CharacterSetFirst = 61250248;
  public const int CharacterReserve = 61250249;
  public const int CharacterEnterLevel = 61250250;
  public const int CharacterShopWindow = 61250490;
  public const int CharacterEnterMain = 61250492;
  public const int CharacterHitWeakness = 61250251;
  public const int CharacterHitFreeze = 61250252;
  public const int CharacterReleaseR = 61250253;
  public const int CharacterReleaseA = 61250373;
  public const int CharacterReleaseA5 = 61250445;
  public const int CharacterReload = 61250254;
  public const int CharacterMoribund = 61250255;
  public const int CharacterExchange = 61250256;
  public const int CharacterEnemyShow = 61250257;
  public const int CharacterBossShow = 61250258;
  public const int UILevelVictory = 61250264;
  public const int UILevelFailed = 61250265;
  public const int CharacterLevelVictory = 61250259;
  public const int CharacterLevelFailed = 61250260;
  public const int CharacterInteraction = 61250285;
  public const int CharacterMechaHenshin = 61250302;
  public const int CharacterFalterBroken = 61255011;
  public const int RoleChangeCharacter = 61255058;
  public const int RoleCheckYiZhiQi = 61255054;
  public const int RoleCheckYiZhiQiSkill = 61255055;
  public const int RoleChangeYiZhiQi = 61255056;
  public const int RoleChangeYiZhiQiSkill = 61255057;
  public const int RoleInstallYiZhiQi = 61255060;
  public const int RoleCheckWeapon = 61255050;
  public const int RoleCheckWeaponSkill = 61255051;
  public const int RoleChangeWeapon = 61255052;
  public const int RoleChangeWeaponSkill = 61255053;
  public const int RoleInstallWeapon = 61255059;
  public const int RoleInstallMod = 61255061;
  public const int RoleWeaponBackRole = 61255063;
  public const int RoleSuppressorBackRole = 61255064;
  public const int RoleWeaponToSuppressor = 61255158;
  public const int RoleSuppressorToWeapon = 61255159;
  public const int RewardBoxChange = 61255067;
  public const int RewardBoxOpenLock = 61255068;
  public const int RewardBoxOpenCover = 61255069;
  public const int RewardBoxOpenEffect = 61255070;
  public const int RewardBoxOpeningBGM = 61255071;
  public const int RarityBonus = 61256047;
  public const int CraftAccelerate = 61255149;
  public const int GetWeapon = 61256038;
  public const int AchievementItem = 61256005;
  public const int LootRes_Common = 61250287;
  public const int LootRes_Rare = 61250288;
  public const int LootRes_Epic = 61250289;
  public const int LootRes_Legendary = 61250290;
  public const int LowTip = 61255010;
  public const string UISound_ButtonClick = "Play_UI_Common_Click3";
  public const string UISound_ButtonHover = "Play_UI_Common_ButtonHover";
  public const int ErrorCode = 61255101;
  public const int EquipUpgrade = 61255102;
  public const int BattlePassAnim = 61256056;
  public const int StopBattlePassAnim = 61256057;
  public const int EquipUpgradeMax = 61255103;
  public const int QuestFinish = 61255104;
  public const int CraftFinish = 61255105;
  public const int AchieveFinish = 61255106;
  public const int StartFightCountDown = 61255095;
  public const int StopFightCountDown = 61255096;
  public const int LevelMapScale = 61255107;
  public const int StopLevelMapScale = 61255114;
  public const int LevelMapMoving = 61255108;
  public const int LevelMapOpen = 61255112;
  public const int LevelMapClose = 61255113;
  public const int LevelMapClickNode = 61255109;
  public const int EarthRot = 61255110;
  public const int LevelMapSelectCity = 61255111;
  public const int LevelMapDeSelectCity = 61255115;
  public const string LevelMapDrag = "Play_UI_Common_MapDrag_Start";
  public const string LevelMapDragEnd = "Play_UI_Common_MapDrag_End";
  public const int PopTip = 61255116;
  public const int ReactorUpgrade = 61255103;
  public const int OneTouchDraw_StartPoint_Activate = 61255123;
  public const int OneTouchDraw_StartPoint_Victory = 61255124;
  public const int OneTouchDraw_Keypoint_Activate = 61255125;
  public const int OneTouchDraw_Keypoint_Defeat = 61255126;
  public const int OneTouchDraw_Keypoint_Victory = 61255127;
  public const int OneTouchDraw_Line_Defeat = 61255128;
  public const int OneTouchDraw_ClickTutorial = 61255002;
  public const int OneTouchDraw_CloseTutorial = 61255003;
  public const int ModLoad = 61255137;
  public const int ModUnLoad = 61255138;
  public const int Mod_Reroll = 61256045;
  public const int PlayNormalInteraction = 61250132;
  public const int StopNormalInteraction = 61250213;
  public const int UseButton_OnShow = 61250447;
  public const int UseButton_OnMouseEnter = 61250448;
  public const int Play_UI_Level_MissionStart = 61256011;
  public const int Play_UI_Level_TargetUpdate = 61256012;
  public const int Play_UI_Level_TargetFinish = 61256013;
  public const int Play_UI_Common_ShowQuest = 61256014;
  public const int Play_UI_Common_ShowStep = 61256015;
  public const int Play_UI_Common_FinishStep = 61256016;
  public const string LowPass_Filter_Set_sfx = "LowPass_Filter_Set_sfx";
  public const string LowPass_Filter_Reset_sfx = "LowPass_Filter_Reset_sfx";
  public const int Wheel_Open = 61250452;
  public const int Wheel_Close = 61250453;
  public const int Wheel_ClickInvalid = 61250454;
  public const int Wheel_RouletteAction = 61250457;
  public const int Wheel_RouletteSpecialAction = 61250459;
  public const int Wheel_StopRouletteAction = 61250458;
  public const int Calculate_ExpAdd = 61256039;
  public const int Calculate_LevelUp = 61256040;
  public const int QTE_Appear = 61256050;
  public const int QTE_Click = 61256051;
  public const int UI_MRWindowHold = 61256046;
  public const int UI_MRWindowBGM = 61258221;
  public const int UI_ShopWindowBGM = 61258220;
  public const int UI_VoiceShutdown = 61256049;
  public const int UI_BGMShtDown = 61250229;
  public const int UI_RoadSRankUp = 61256048;
  public const int TeamGroup_MessageShow = 61256012;
  public const int TeamGroup_LevelCheckSuccess = 61256013;
  public const int TeamGroup_LevelCheckFail = 61255158;
  public const int TeamGroup_TeamDisband = 61256005;
  public const int TeamGroup_MatchmakingCountdown = 61256055;
  public const int Play_UI_Common_HandbookWindow_HightLight = 61256066;
  public const int Play_UI_Common_HandbookWindow_ReachPoint = 61256065;
  public const int Play_UI_Common_ProductOn = 61258506;
  public const int Play_UI_Common_FurnitureOn = 61258507;
  public const int Play_UI_Common_FurnitureOff = 61258508;
  public const int Play_UI_Common_FurnitureSelect = 61258509;
  public const int Play_UI_Common_FurnitureRotate_Start = 61258510;
  public const int Play_UI_Common_FurnitureRotate_Loop = 61258511;
  public const int Play_UI_Common_FurnitureRotate_End = 61258512;
  public const int Play_ProductDevice01 = 61258513;
  public const int Play_ProductDevice02 = 61258514;
  public const int Play_ProductDevice03 = 61258515;
  public const int Play_ProductDevice04 = 61258516;
  public const int Play_ProductDevice05 = 61258517;
  public const int Play_UI_Common_rewardrare = 61255141;
  public const int Play_UI_Common_Click3 = 61255152;
}
