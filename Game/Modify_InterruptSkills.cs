// Decompiled with JetBrains decompiler
// Type: Modify_InterruptSkills
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Guirao.UltimateTextDamage;
using Opsive.UltimateCharacterController.Character.Abilities;
using TPS.RunTime;

#nullable disable
public class Modify_InterruptSkills : IModifyState, IReference
{
  private CharacterUnit charaUnit;

  public void Init(CharacterUnit beUnit) => this.charaUnit = beUnit;

  public void ModifyState()
  {
    if (!this.charaUnit.HasState(StateFlag.InterruptSkills))
      return;
    UltimateTextDamageManager.Add("StopSKill", this.charaUnit.beObject.transform.position);
    this.charaUnit.beObject.CharacterLocomotion.TryStopAbility((Ability) this.charaUnit.beObject.CharacterLocomotion.GetAbility<SkillAbility>());
  }

  public void Dispose() => ReferencePool.Release((IReference) this);

  public void Clear() => this.charaUnit = (CharacterUnit) null;
}
