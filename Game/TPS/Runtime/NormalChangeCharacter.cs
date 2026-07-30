// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.NormalChangeCharacter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using TPS.Lua;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class NormalChangeCharacter : ChangeBase
{
  public override void ExecuteEventCharacterExit(CharacterUnit currentChara)
  {
    base.ExecuteEventCharacterExit(currentChara);
    if (!currentChara.isDestroyed && !currentChara.IsDead)
      Opsive.Shared.Events.EventHandler.ExecuteEvent((object) currentChara, "OnCharacterExitBattle");
    Opsive.Shared.Events.EventHandler.ExecuteEvent<CharacterUnit>("OnCharacterLoginBattleImmediately", currentChara);
  }

  public override void OnBeforeChangeCharacterEvent(
    CacheCharacterData Context,
    CharacterUnit curCharacter)
  {
    Context.StorePosAndRot(curCharacter);
    Context.StoreState(curCharacter);
    Context.StoreAirState(curCharacter);
    Context.DealCharacterVisible(curCharacter);
    Context.RemoveBuff(curCharacter);
    Context.StoreLocomotionState(curCharacter);
    Context.StoreFocus(curCharacter);
    Context.StopFire(curCharacter);
  }

  public override void PlayerChangeCharacterSkill(
    CharacterUnit characterUnit,
    SkillIndex skillIndex,
    bool forceUpdateAnim)
  {
    characterUnit.PlayerChangeCharacterSkill(skillIndex, true);
  }

  public override void OnLoadCharacterSuccessCallBack(CharacterUnit characterUnit)
  {
    characterUnit.beObject.SetVfx(SkinRender.ShaderVfxType.ChangeCharacter);
    this.ChangeCharacterVFX(characterUnit);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<CharacterUnit>("OnCharacterLoginBattleImmediately", characterUnit);
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) characterUnit, "OnCharacterLoginBattle");
    characterUnit.DispatchInitialLuaEvent(LuaCSharpBridgeUtil.ResetBattleUtilData((BeUnit) characterUnit, Singleton<BuffManager>.instance.GetAllUIShowBuff((IBuffTarget) characterUnit)));
    base.OnLoadCharacterSuccessCallBack(characterUnit);
  }

  private void ChangeCharacterVFX(CharacterUnit curCharacter)
  {
    if (curCharacter.ExcelID == Singleton<TeamManager>.GetInstance().MechaID)
      return;
    int num1 = 61231705;
    float num2 = 1000f;
    TPSData.PointType pointType = TPSData.PointType.origin;
    Vector3 pointPos = curCharacter.beObject.GetPointPos(pointType);
    GameObject pointObj = curCharacter.beObject.GetPointObj(pointType);
    EffectCompose compose = new EffectCompose()
    {
      ExcelID = num1,
      Position = pointPos,
      Rotation = Quaternion.identity,
      Independent = true,
      ForceFollow = true,
      Parent = pointObj,
      ForceFollowObject = pointObj,
      DurationTime = num2 / 1000f,
      OriginalCreator = (BeUnit) curCharacter,
      Scale = Vector3.one
    };
    Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose);
  }
}
