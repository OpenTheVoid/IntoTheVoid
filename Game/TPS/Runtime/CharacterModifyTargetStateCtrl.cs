// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CharacterModifyTargetStateCtrl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime;

public class CharacterModifyTargetStateCtrl : ModifyTargetStateBaseCtrl
{
  private CharacterUnit charaUnit;

  public override void Init(BeUnit beUnit)
  {
    base.Init(beUnit);
    this.charaUnit = beUnit as CharacterUnit;
    Modify_InterruptSkills modifyInterruptSkills = ReferencePool.Acquire<Modify_InterruptSkills>();
    modifyInterruptSkills.Init(this.charaUnit);
    this.modifyList.Add((IModifyState) modifyInterruptSkills);
    Modify_CharaInvisible modifyCharaInvisible = ReferencePool.Acquire<Modify_CharaInvisible>();
    modifyCharaInvisible.Init(this.charaUnit);
    this.modifyList.Add((IModifyState) modifyCharaInvisible);
    Modify_CharaFalterFall modifyCharaFalterFall = ReferencePool.Acquire<Modify_CharaFalterFall>();
    modifyCharaFalterFall.Init(beUnit);
    this.modifyList.Add((IModifyState) modifyCharaFalterFall);
    Modify_BlockInputRotate blockInputRotate = ReferencePool.Acquire<Modify_BlockInputRotate>();
    blockInputRotate.Init(this.charaUnit);
    this.modifyList.Add((IModifyState) blockInputRotate);
    Modify_BlockInputCamera blockInputCamera = ReferencePool.Acquire<Modify_BlockInputCamera>();
    blockInputCamera.Init(this.charaUnit);
    this.modifyList.Add((IModifyState) blockInputCamera);
    Modify_SynchronousMoveOrRotate synchronousMoveOrRotate = ReferencePool.Acquire<Modify_SynchronousMoveOrRotate>();
    synchronousMoveOrRotate.Init(this.charaUnit);
    this.modifyList.Add((IModifyState) synchronousMoveOrRotate);
  }

  public override void ModifyState()
  {
    if (this.charaUnit == null || this.charaUnit.Invalid())
      return;
    this.charaUnit.beObject.CharacterLocomotion.AllowPositionalInput = this.charaUnit.beObject.CharacterLocomotion.AllowRotationalInput = !this.charaUnit.HasState(StateFlag.BlockInputMove);
    base.ModifyState();
  }

  public override void Clear()
  {
    base.Clear();
    this.charaUnit = (CharacterUnit) null;
  }
}
