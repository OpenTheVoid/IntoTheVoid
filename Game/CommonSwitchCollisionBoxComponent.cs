// Decompiled with JetBrains decompiler
// Type: CommonSwitchCollisionBoxComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonSwitchCollisionBoxComponent : CommonComponentBase
{
  public SharedPBeUnit inputUnit;
  public SharedPBool Set;

  public override void EditorInit() => this.Set = SharedPBool.Acquire();

  public override void OnAwake(int uid)
  {
    this.inputUnit?.SafeSetReferenceID(uid);
    this.Set?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonSwitchCollisionBoxComponent collisionBoxComponent = ReferencePool.Acquire<CommonSwitchCollisionBoxComponent>();
    collisionBoxComponent.inputUnit = this.inputUnit?.Copy();
    collisionBoxComponent.Set = this.Set?.Copy();
    return (IComponent) collisionBoxComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit inputUnit = this.inputUnit;
    if (inputUnit != null)
      ((IReference) inputUnit).Release();
    SharedPBool set = this.Set;
    if (set == null)
      return;
    ((IReference) set).Release();
  }

  public override bool OnEnter()
  {
    SharedPBool set1 = this.Set;
    bool set2 = set1 != null && set1.Value;
    if (this.inputUnit != null)
    {
      if (this.inputUnit.Value == null)
      {
        LogManager.LogError($"@策划 {this.OwnerExcelID} 【通用切换角色伤害碰撞盒】传入的指定单位参数value为空,请检查配置!");
        return false;
      }
      if (this.inputUnit.Value is CharacterUnit _CharacterUnit)
      {
        this.Setbox(set2, _CharacterUnit);
      }
      else
      {
        LogManager.LogError($"@策划 {this.OwnerExcelID} 【通用切换角色伤害碰撞盒】传入的指定单位不是角色,请检查配置!");
        return false;
      }
    }
    else if (this.Caster is CharacterUnit caster)
    {
      this.Setbox(set2, caster);
    }
    else
    {
      LogManager.LogError($"@策划 {this.OwnerExcelID} 【通用切换角色伤害碰撞盒】创建者不是角色,请检查配置!");
      return false;
    }
    return true;
  }

  private bool Setbox(bool set, CharacterUnit _CharacterUnit)
  {
    HurtBox hurtBox = _CharacterUnit.beObject.HurtBox;
    if ((bool) (Object) hurtBox)
      hurtBox.EnableCollider(set);
    return true;
  }

  public override bool OnExit() => true;
}
