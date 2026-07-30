// Decompiled with JetBrains decompiler
// Type: Modify_CharaFalterFall
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character.Abilities;
using TPS.RunTime;

#nullable disable
public class Modify_CharaFalterFall : Modify_FalterFall
{
  private CharacterUnit chara;

  public override void Init(BeUnit beUnit)
  {
    base.Init(beUnit);
    this.chara = beUnit as CharacterUnit;
  }

  public override void ModifyState()
  {
    base.ModifyState();
    if (!this.beUnit.HasState(StateFlag.FalterFall))
      return;
    Fall ability = this.chara.beObject.CharacterLocomotion.GetAbility<Fall>();
    if (ability == null || !ability.CanStartAbility())
      return;
    ability.StartAbility();
  }

  public override void Clear()
  {
    base.Clear();
    this.chara = (CharacterUnit) null;
  }
}
