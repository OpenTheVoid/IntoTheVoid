// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.TownChangeCharacter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.Skill;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class TownChangeCharacter : OnlyChangeCharacter
{
  public override void OnLoadCharacterSuccessCallBack(CharacterUnit characterUnit)
  {
    characterUnit.beObject.SetVfx(SkinRender.ShaderVfxType.ChangeCharacter);
    this.ChangeCharacterVFX(characterUnit);
    base.OnLoadCharacterSuccessCallBack(characterUnit);
  }

  public override void ShowPrefab(int charaID, SkillIndex skillIndex, CharacterUnit charaUnit)
  {
    switch (charaUnit)
    {
      case SelfUnit beUnit1:
        EntityExtension.ShowCityCharacter(charaID, beUnit1);
        break;
      case PlayerUnit beUnit2:
        EntityExtension.ShowCityPlayer(charaID, beUnit2);
        break;
    }
  }

  public override void OnBeforeChangeCharacterEvent(
    CacheCharacterData Context,
    CharacterUnit curCharacter)
  {
    Context.StorePosAndRot(curCharacter);
    Context.StoreAnimatorState(curCharacter);
    Context.StoreState(curCharacter);
    Context.StoreAirState(curCharacter);
    Context.RemoveBuff(curCharacter);
    Context.StoreLocomotionState(curCharacter);
    Context.StoreFocus(curCharacter);
    Singleton<SkillManager>.GetInstance().StopSkillByOriginCreate((BeUnit) curCharacter);
    curCharacter.beObject.OnObjectRecycle();
  }

  public override void OnAfterChangeCharacterEvent(
    CacheCharacterData Context,
    CharacterUnit nextCharacter)
  {
    Context.SetPoseAnimator(nextCharacter);
    Context.SetPosAndRotByCache(nextCharacter);
    Context.AddBuff(nextCharacter);
    Context.SetExternalForce(nextCharacter);
  }

  private void ChangeCharacterVFX(CharacterUnit curCharacter)
  {
    if (curCharacter.ExcelID == Singleton<TeamManager>.GetInstance().MechaID)
      return;
    int num1 = 61231705;
    float num2 = 1000f;
    PointType pointType = PointType.origin;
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
