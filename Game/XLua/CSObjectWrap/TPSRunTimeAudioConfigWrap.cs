// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSRunTimeAudioConfigWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.RunTime;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSRunTimeAudioConfigWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (AudioConfig);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSRunTimeAudioConfigWrap.__CreateInstance), 203, 1, 1);
    Utils.RegisterObject(L, translator, -4, "DefaultCharacterID", (object) 16100038);
    Utils.RegisterObject(L, translator, -4, "DefaultEnemyID", (object) 22100001);
    Utils.RegisterObject(L, translator, -4, "JumpAudio", (object) 61250006);
    Utils.RegisterObject(L, translator, -4, "Jump2Audio", (object) 61250107);
    Utils.RegisterObject(L, translator, -4, "FallAudio", (object) 61250120);
    Utils.RegisterObject(L, translator, -4, "SpecifyFallAudio", (object) 61250028);
    Utils.RegisterObject(L, translator, -4, "DeadAudio", (object) 61250297);
    Utils.RegisterObject(L, translator, -4, "CharacterBeHit", (object) 61250296);
    Utils.RegisterObject(L, translator, -4, "CharacterNormalHit", (object) 61250025);
    Utils.RegisterObject(L, translator, -4, "CharacterCritHit", (object) 61250030);
    Utils.RegisterObject(L, translator, -4, "CharacterSkillN2Hit", (object) 61250047);
    Utils.RegisterObject(L, translator, -4, "CharacterSkillN2CritHit", (object) 61250048);
    Utils.RegisterObject(L, translator, -4, "CharacterSkillAHit", (object) 61250303);
    Utils.RegisterObject(L, translator, -4, "CharacterSkillRHit", (object) 61250039);
    Utils.RegisterObject(L, translator, -4, "CharacterSkillA5Hit", (object) 61250441);
    Utils.RegisterObject(L, translator, -4, "DashAudio", (object) 61250007);
    Utils.RegisterObject(L, translator, -4, "Skill_A", (object) 61250008);
    Utils.RegisterObject(L, translator, -4, "FootStep", (object) 61250119);
    Utils.RegisterObject(L, translator, -4, "SpecifyFootStep", (object) 61250002);
    Utils.RegisterObject(L, translator, -4, "StartRun", (object) 61250292);
    Utils.RegisterObject(L, translator, -4, "City_JumpAudio", (object) 61250442);
    Utils.RegisterObject(L, translator, -4, "City_Jump2Audio", (object) 61250107);
    Utils.RegisterObject(L, translator, -4, "City_SpecifyFootStep", (object) 61250443);
    Utils.RegisterObject(L, translator, -4, "City_SpecifyFallAudio", (object) 61250444);
    Utils.RegisterObject(L, translator, -4, "EnemyHitWeakness", (object) 61250110);
    Utils.RegisterObject(L, translator, -4, "EnemyHitSuppress", (object) 61250238);
    Utils.RegisterObject(L, translator, -4, "EnemyStiff", (object) 61250126);
    Utils.RegisterObject(L, translator, -4, "EnemyOnDead", (object) 61250129);
    Utils.RegisterObject(L, translator, -4, "EnemyMediumOnDead", (object) 61255005);
    Utils.RegisterObject(L, translator, -4, "EnemyLargeOnDead", (object) 61255006);
    Utils.RegisterObject(L, translator, -4, "EnemyBeKill", (object) 61250470);
    Utils.RegisterObject(L, translator, -4, "ShootHitGround", (object) 61250112);
    Utils.RegisterObject(L, translator, -4, "ShootHitEnemy", (object) 61250113);
    Utils.RegisterObject(L, translator, -4, "ShootHitCharacter", (object) 61250460);
    Utils.RegisterObject(L, translator, -4, "ShootHitSubCharacter", (object) 61250461);
    Utils.RegisterObject(L, translator, -4, "ShootHitWeakEnemy", (object) 61250446);
    Utils.RegisterObject(L, translator, -4, "ChangeCharacter", (object) 61250128);
    Utils.RegisterObject(L, translator, -4, "CharaShootSkillAOE", (object) 61250029);
    Utils.RegisterObject(L, translator, -4, "CharaRSkillAOE", (object) 61250042);
    Utils.RegisterObject(L, translator, -4, "CharaASkillAOE", (object) 61250035);
    Utils.RegisterObject(L, translator, -4, "PlayerBeHit", (object) "Play_player_hit");
    Utils.RegisterObject(L, translator, -4, "MainRoomBGM", (object) 61250220);
    Utils.RegisterObject(L, translator, -4, "MainRoomAmbient", (object) 61255092);
    Utils.RegisterObject(L, translator, -4, "EnterRoleBGM", (object) 61250262);
    Utils.RegisterObject(L, translator, -4, "EnterMapBGM", (object) 61250298);
    Utils.RegisterObject(L, translator, -4, "EnterTeamBGM", (object) 61250451);
    Utils.RegisterObject(L, translator, -4, "StopEnemySkill", (object) 61250233);
    Utils.RegisterObject(L, translator, -4, "StopCharacterSkillR", (object) 61250234);
    Utils.RegisterObject(L, translator, -4, "StopCharacterShoot", (object) 61250235);
    Utils.RegisterObject(L, translator, -4, "StopCharacterAllAudio", (object) 61250455);
    Utils.RegisterObject(L, translator, -4, "StopInteraction", (object) 61250236);
    Utils.RegisterObject(L, translator, -4, "StopAllied", (object) 61250449);
    Utils.RegisterObject(L, translator, -4, "StopSound", (object) 61250281);
    Utils.RegisterObject(L, translator, -4, "FinalSound", (object) 61250230);
    Utils.RegisterObject(L, translator, -4, "CharacterFungus", (object) 61250239);
    Utils.RegisterObject(L, translator, -4, "SpecialEnemyOnDead", (object) 61250097);
    Utils.RegisterObject(L, translator, -4, "EnemyBeHit", (object) 61250004);
    Utils.RegisterObject(L, translator, -4, "EnemySpawn", (object) 61250096);
    Utils.RegisterObject(L, translator, -4, "EnemyMove", (object) 61250321);
    Utils.RegisterObject(L, translator, -4, "CharacterMainClick", (object) 61250240);
    Utils.RegisterObject(L, translator, -4, "CharacterMainland", (object) 61250243);
    Utils.RegisterObject(L, translator, -4, "CharacterMainCommission", (object) 61250244);
    Utils.RegisterObject(L, translator, -4, "CharacterGet", (object) 61250245);
    Utils.RegisterObject(L, translator, -4, "CharacterDevelopmentpage", (object) 61250246);
    Utils.RegisterObject(L, translator, -4, "CharacterChangeSkin", (object) 61250247);
    Utils.RegisterObject(L, translator, -4, "CharacterSetFirst", (object) 61250248);
    Utils.RegisterObject(L, translator, -4, "CharacterReserve", (object) 61250249);
    Utils.RegisterObject(L, translator, -4, "CharacterEnterLevel", (object) 61250250);
    Utils.RegisterObject(L, translator, -4, "CharacterShopWindow", (object) 61250490);
    Utils.RegisterObject(L, translator, -4, "CharacterEnterMain", (object) 61250492);
    Utils.RegisterObject(L, translator, -4, "CharacterHitWeakness", (object) 61250251);
    Utils.RegisterObject(L, translator, -4, "CharacterHitFreeze", (object) 61250252);
    Utils.RegisterObject(L, translator, -4, "CharacterReleaseR", (object) 61250253);
    Utils.RegisterObject(L, translator, -4, "CharacterReleaseA", (object) 61250373);
    Utils.RegisterObject(L, translator, -4, "CharacterReleaseA5", (object) 61250445);
    Utils.RegisterObject(L, translator, -4, "CharacterReload", (object) 61250254);
    Utils.RegisterObject(L, translator, -4, "CharacterMoribund", (object) 61250255);
    Utils.RegisterObject(L, translator, -4, "CharacterExchange", (object) 61250256);
    Utils.RegisterObject(L, translator, -4, "CharacterEnemyShow", (object) 61250257);
    Utils.RegisterObject(L, translator, -4, "CharacterBossShow", (object) 61250258);
    Utils.RegisterObject(L, translator, -4, "UILevelVictory", (object) 61250264);
    Utils.RegisterObject(L, translator, -4, "UILevelFailed", (object) 61250265);
    Utils.RegisterObject(L, translator, -4, "CharacterLevelVictory", (object) 61250259);
    Utils.RegisterObject(L, translator, -4, "CharacterLevelFailed", (object) 61250260);
    Utils.RegisterObject(L, translator, -4, "CharacterInteraction", (object) 61250285);
    Utils.RegisterObject(L, translator, -4, "CharacterMechaHenshin", (object) 61250302);
    Utils.RegisterObject(L, translator, -4, "CharacterFalterBroken", (object) 61255011);
    Utils.RegisterObject(L, translator, -4, "RoleChangeCharacter", (object) 61255058);
    Utils.RegisterObject(L, translator, -4, "RoleCheckYiZhiQi", (object) 61255054);
    Utils.RegisterObject(L, translator, -4, "RoleCheckYiZhiQiSkill", (object) 61255055);
    Utils.RegisterObject(L, translator, -4, "RoleChangeYiZhiQi", (object) 61255056);
    Utils.RegisterObject(L, translator, -4, "RoleChangeYiZhiQiSkill", (object) 61255057);
    Utils.RegisterObject(L, translator, -4, "RoleInstallYiZhiQi", (object) 61255060);
    Utils.RegisterObject(L, translator, -4, "RoleCheckWeapon", (object) 61255050);
    Utils.RegisterObject(L, translator, -4, "RoleCheckWeaponSkill", (object) 61255051);
    Utils.RegisterObject(L, translator, -4, "RoleChangeWeapon", (object) 61255052);
    Utils.RegisterObject(L, translator, -4, "RoleChangeWeaponSkill", (object) 61255053);
    Utils.RegisterObject(L, translator, -4, "RoleInstallWeapon", (object) 61255059);
    Utils.RegisterObject(L, translator, -4, "RoleInstallMod", (object) 61255061);
    Utils.RegisterObject(L, translator, -4, "RoleWeaponBackRole", (object) 61255063);
    Utils.RegisterObject(L, translator, -4, "RoleSuppressorBackRole", (object) 61255064);
    Utils.RegisterObject(L, translator, -4, "RoleWeaponToSuppressor", (object) 61255158);
    Utils.RegisterObject(L, translator, -4, "RoleSuppressorToWeapon", (object) 61255159);
    Utils.RegisterObject(L, translator, -4, "RewardBoxChange", (object) 61255067);
    Utils.RegisterObject(L, translator, -4, "RewardBoxOpenLock", (object) 61255068);
    Utils.RegisterObject(L, translator, -4, "RewardBoxOpenCover", (object) 61255069);
    Utils.RegisterObject(L, translator, -4, "RewardBoxOpenEffect", (object) 61255070);
    Utils.RegisterObject(L, translator, -4, "RewardBoxOpeningBGM", (object) 61255071);
    Utils.RegisterObject(L, translator, -4, "RarityBonus", (object) 61256047);
    Utils.RegisterObject(L, translator, -4, "CraftAccelerate", (object) 61255149);
    Utils.RegisterObject(L, translator, -4, "GetWeapon", (object) 61256038);
    Utils.RegisterObject(L, translator, -4, "AchievementItem", (object) 61256005);
    Utils.RegisterObject(L, translator, -4, "LootRes_Common", (object) 61250287);
    Utils.RegisterObject(L, translator, -4, "LootRes_Rare", (object) 61250288);
    Utils.RegisterObject(L, translator, -4, "LootRes_Epic", (object) 61250289);
    Utils.RegisterObject(L, translator, -4, "LootRes_Legendary", (object) 61250290);
    Utils.RegisterObject(L, translator, -4, "LowTip", (object) 61255010);
    Utils.RegisterObject(L, translator, -4, "UISound_ButtonClick", (object) "Play_UI_Common_Click3");
    Utils.RegisterObject(L, translator, -4, "UISound_ButtonHover", (object) "Play_UI_Common_ButtonHover");
    Utils.RegisterObject(L, translator, -4, "ErrorCode", (object) 61255101);
    Utils.RegisterObject(L, translator, -4, "EquipUpgrade", (object) 61255102);
    Utils.RegisterObject(L, translator, -4, "BattlePassAnim", (object) 61256056);
    Utils.RegisterObject(L, translator, -4, "StopBattlePassAnim", (object) 61256057);
    Utils.RegisterObject(L, translator, -4, "EquipUpgradeMax", (object) 61255103);
    Utils.RegisterObject(L, translator, -4, "QuestFinish", (object) 61255104);
    Utils.RegisterObject(L, translator, -4, "CraftFinish", (object) 61255105);
    Utils.RegisterObject(L, translator, -4, "AchieveFinish", (object) 61255106);
    Utils.RegisterObject(L, translator, -4, "StartFightCountDown", (object) 61255095);
    Utils.RegisterObject(L, translator, -4, "StopFightCountDown", (object) 61255096);
    Utils.RegisterObject(L, translator, -4, "LevelMapScale", (object) 61255107);
    Utils.RegisterObject(L, translator, -4, "StopLevelMapScale", (object) 61255114);
    Utils.RegisterObject(L, translator, -4, "LevelMapMoving", (object) 61255108);
    Utils.RegisterObject(L, translator, -4, "LevelMapOpen", (object) 61255112);
    Utils.RegisterObject(L, translator, -4, "LevelMapClose", (object) 61255113);
    Utils.RegisterObject(L, translator, -4, "LevelMapClickNode", (object) 61255109);
    Utils.RegisterObject(L, translator, -4, "EarthRot", (object) 61255110);
    Utils.RegisterObject(L, translator, -4, "LevelMapSelectCity", (object) 61255111);
    Utils.RegisterObject(L, translator, -4, "LevelMapDeSelectCity", (object) 61255115);
    Utils.RegisterObject(L, translator, -4, "LevelMapDrag", (object) "Play_UI_Common_MapDrag_Start");
    Utils.RegisterObject(L, translator, -4, "LevelMapDragEnd", (object) "Play_UI_Common_MapDrag_End");
    Utils.RegisterObject(L, translator, -4, "PopTip", (object) 61255116);
    Utils.RegisterObject(L, translator, -4, "ReactorUpgrade", (object) 61255103);
    Utils.RegisterObject(L, translator, -4, "OneTouchDraw_StartPoint_Activate", (object) 61255123);
    Utils.RegisterObject(L, translator, -4, "OneTouchDraw_StartPoint_Victory", (object) 61255124);
    Utils.RegisterObject(L, translator, -4, "OneTouchDraw_Keypoint_Activate", (object) 61255125);
    Utils.RegisterObject(L, translator, -4, "OneTouchDraw_Keypoint_Defeat", (object) 61255126);
    Utils.RegisterObject(L, translator, -4, "OneTouchDraw_Keypoint_Victory", (object) 61255127);
    Utils.RegisterObject(L, translator, -4, "OneTouchDraw_Line_Defeat", (object) 61255128);
    Utils.RegisterObject(L, translator, -4, "OneTouchDraw_ClickTutorial", (object) 61255002);
    Utils.RegisterObject(L, translator, -4, "OneTouchDraw_CloseTutorial", (object) 61255003);
    Utils.RegisterObject(L, translator, -4, "ModLoad", (object) 61255137);
    Utils.RegisterObject(L, translator, -4, "ModUnLoad", (object) 61255138);
    Utils.RegisterObject(L, translator, -4, "Mod_Reroll", (object) 61256045);
    Utils.RegisterObject(L, translator, -4, "PlayNormalInteraction", (object) 61250132);
    Utils.RegisterObject(L, translator, -4, "StopNormalInteraction", (object) 61250213);
    Utils.RegisterObject(L, translator, -4, "UseButton_OnShow", (object) 61250447);
    Utils.RegisterObject(L, translator, -4, "UseButton_OnMouseEnter", (object) 61250448);
    Utils.RegisterObject(L, translator, -4, "Play_UI_Level_MissionStart", (object) 61256011);
    Utils.RegisterObject(L, translator, -4, "Play_UI_Level_TargetUpdate", (object) 61256012);
    Utils.RegisterObject(L, translator, -4, "Play_UI_Level_TargetFinish", (object) 61256013);
    Utils.RegisterObject(L, translator, -4, "Play_UI_Common_ShowQuest", (object) 61256014);
    Utils.RegisterObject(L, translator, -4, "Play_UI_Common_ShowStep", (object) 61256015);
    Utils.RegisterObject(L, translator, -4, "Play_UI_Common_FinishStep", (object) 61256016);
    Utils.RegisterObject(L, translator, -4, "LowPass_Filter_Set_sfx", (object) "LowPass_Filter_Set_sfx");
    Utils.RegisterObject(L, translator, -4, "LowPass_Filter_Reset_sfx", (object) "LowPass_Filter_Reset_sfx");
    Utils.RegisterObject(L, translator, -4, "Wheel_Open", (object) 61250452);
    Utils.RegisterObject(L, translator, -4, "Wheel_Close", (object) 61250453);
    Utils.RegisterObject(L, translator, -4, "Wheel_ClickInvalid", (object) 61250454);
    Utils.RegisterObject(L, translator, -4, "Wheel_RouletteAction", (object) 61250457);
    Utils.RegisterObject(L, translator, -4, "Wheel_RouletteSpecialAction", (object) 61250459);
    Utils.RegisterObject(L, translator, -4, "Wheel_StopRouletteAction", (object) 61250458);
    Utils.RegisterObject(L, translator, -4, "Calculate_ExpAdd", (object) 61256039);
    Utils.RegisterObject(L, translator, -4, "Calculate_LevelUp", (object) 61256040);
    Utils.RegisterObject(L, translator, -4, "QTE_Appear", (object) 61256050);
    Utils.RegisterObject(L, translator, -4, "QTE_Click", (object) 61256051);
    Utils.RegisterObject(L, translator, -4, "UI_MRWindowHold", (object) 61256046);
    Utils.RegisterObject(L, translator, -4, "UI_MRWindowBGM", (object) 61258221);
    Utils.RegisterObject(L, translator, -4, "UI_ShopWindowBGM", (object) 61258220);
    Utils.RegisterObject(L, translator, -4, "UI_VoiceShutdown", (object) 61256049);
    Utils.RegisterObject(L, translator, -4, "UI_BGMShtDown", (object) 61250229);
    Utils.RegisterObject(L, translator, -4, "UI_RoadSRankUp", (object) 61256048);
    Utils.RegisterObject(L, translator, -4, "TeamGroup_MessageShow", (object) 61256012);
    Utils.RegisterObject(L, translator, -4, "TeamGroup_LevelCheckSuccess", (object) 61256013);
    Utils.RegisterObject(L, translator, -4, "TeamGroup_LevelCheckFail", (object) 61255158);
    Utils.RegisterObject(L, translator, -4, "TeamGroup_TeamDisband", (object) 61256005);
    Utils.RegisterObject(L, translator, -4, "TeamGroup_MatchmakingCountdown", (object) 61256055);
    Utils.RegisterObject(L, translator, -4, "Play_UI_Common_HandbookWindow_HightLight", (object) 61256066);
    Utils.RegisterObject(L, translator, -4, "Play_UI_Common_HandbookWindow_ReachPoint", (object) 61256065);
    Utils.RegisterObject(L, translator, -4, "Play_UI_Common_ProductOn", (object) 61258506);
    Utils.RegisterObject(L, translator, -4, "Play_UI_Common_FurnitureOn", (object) 61258507);
    Utils.RegisterObject(L, translator, -4, "Play_UI_Common_FurnitureOff", (object) 61258508);
    Utils.RegisterObject(L, translator, -4, "Play_UI_Common_FurnitureSelect", (object) 61258509);
    Utils.RegisterObject(L, translator, -4, "Play_UI_Common_FurnitureRotate_Start", (object) 61258510);
    Utils.RegisterObject(L, translator, -4, "Play_UI_Common_FurnitureRotate_Loop", (object) 61258511);
    Utils.RegisterObject(L, translator, -4, "Play_UI_Common_FurnitureRotate_End", (object) 61258512);
    Utils.RegisterObject(L, translator, -4, "Play_ProductDevice01", (object) 61258513);
    Utils.RegisterObject(L, translator, -4, "Play_ProductDevice02", (object) 61258514);
    Utils.RegisterObject(L, translator, -4, "Play_ProductDevice03", (object) 61258515);
    Utils.RegisterObject(L, translator, -4, "Play_ProductDevice04", (object) 61258516);
    Utils.RegisterObject(L, translator, -4, "Play_ProductDevice05", (object) 61258517);
    Utils.RegisterObject(L, translator, -4, "Play_UI_Common_rewardrare", (object) 61255141);
    Utils.RegisterObject(L, translator, -4, "Play_UI_Common_Click3", (object) 61255152);
    Utils.RegisterFunc(L, -2, "EnemyDeadAudioDic", new lua_CSFunction(TPSRunTimeAudioConfigWrap._g_get_EnemyDeadAudioDic));
    Utils.RegisterFunc(L, -1, "EnemyDeadAudioDic", new lua_CSFunction(TPSRunTimeAudioConfigWrap._s_set_EnemyDeadAudioDic));
    Utils.EndClassRegister(type, L, translator);
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "TPS.RunTime.AudioConfig does not have a constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EnemyDeadAudioDic(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) AudioConfig.EnemyDeadAudioDic);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_EnemyDeadAudioDic(IntPtr L)
  {
    try
    {
      AudioConfig.EnemyDeadAudioDic = (Dictionary<DeadAudioEnum, int>) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (Dictionary<DeadAudioEnum, int>));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
