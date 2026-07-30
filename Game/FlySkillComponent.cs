// Decompiled with JetBrains decompiler
// Type: FlySkillComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class FlySkillComponent : SkillComponentBase
{
  public SharedPBool StopFly;
  public SharedPBool StopOnExit;
  private CharacterUnit _characterUnit;

  public override void OnAwake(int uid)
  {
    this.StopFly?.SafeSetReferenceID(uid);
    this.StopOnExit?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    FlySkillComponent flySkillComponent = ReferencePool.Acquire<FlySkillComponent>();
    flySkillComponent.StopFly = this.StopFly?.Copy();
    flySkillComponent.StopOnExit = this.StopOnExit?.Copy();
    return (IComponent) flySkillComponent;
  }

  public override void Clear()
  {
    SharedPBool stopFly = this.StopFly;
    if (stopFly != null)
      ((IReference) stopFly).Release();
    SharedPBool stopOnExit = this.StopOnExit;
    if (stopOnExit == null)
      return;
    ((IReference) stopOnExit).Release();
  }

  public override bool OnEnter()
  {
    if (!(this.m_SkillUnit.OriginalCreator is CharacterUnit originalCreator))
    {
      LogManager.LogError("角色飞行技能组件只支持角色使用");
      return false;
    }
    this._characterUnit = originalCreator;
    if ((Object) this._characterUnit.beObject == (Object) null)
      return false;
    SharedPBool stopFly = this.StopFly;
    if ((stopFly != null ? (stopFly.Value ? 1 : 0) : 0) != 0)
      this._characterUnit.beObject.RemoveFly();
    else
      this._characterUnit.beObject.StartFly();
    return true;
  }

  public override bool OnExit()
  {
    SharedPBool stopOnExit = this.StopOnExit;
    if ((stopOnExit != null ? (stopOnExit.Value ? 1 : 0) : 0) != 0 && this._characterUnit != null)
    {
      if ((Object) this._characterUnit.beObject == (Object) null)
        return false;
      this._characterUnit.beObject.RemoveFly();
    }
    return true;
  }
}
