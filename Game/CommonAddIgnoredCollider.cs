// Decompiled with JetBrains decompiler
// Type: CommonAddIgnoredCollider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonAddIgnoredCollider : CommonComponentBase
{
  public SharedPBool Remove;
  public SharedPBeUnit TargetBeUnit;

  public override void OnAwake(int uid)
  {
    this.Remove?.SafeSetReferenceID(uid);
    this.TargetBeUnit?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonAddIgnoredCollider addIgnoredCollider = ReferencePool.Acquire<CommonAddIgnoredCollider>();
    addIgnoredCollider.Remove = this.Remove?.Copy();
    addIgnoredCollider.TargetBeUnit = this.TargetBeUnit?.Copy();
    return (IComponent) addIgnoredCollider;
  }

  public override void Clear()
  {
    SharedPBool remove = this.Remove;
    if (remove != null)
      ((IReference) remove).Release();
    SharedPBeUnit targetBeUnit = this.TargetBeUnit;
    if (targetBeUnit == null)
      return;
    ((IReference) targetBeUnit).Release();
  }

  private void Foo(CharacterUnit character, BeObject beObject)
  {
    if ((Object) character.beObject == (Object) null)
      return;
    if (beObject is EntityObject entityObject)
    {
      Collider physicalCollider = entityObject.PhysicalCollider;
      SharedPBool remove = this.Remove;
      if ((remove != null ? (remove.Value ? 1 : 0) : 0) != 0)
        character.beObject.CharacterLocomotion.RemoveIgnoredCollider(physicalCollider);
      else
        character.beObject.CharacterLocomotion.AddIgnoredCollider(physicalCollider);
    }
    else
    {
      Collider hurtCollider = beObject.HurtBox.hurtCollider;
      SharedPBool remove = this.Remove;
      if ((remove != null ? (remove.Value ? 1 : 0) : 0) != 0)
        character.beObject.CharacterLocomotion.RemoveIgnoredCollider(hurtCollider);
      else
        character.beObject.CharacterLocomotion.AddIgnoredCollider(hurtCollider);
    }
  }

  public override bool OnEnter()
  {
    if (this.TargetBeUnit == null || this.TargetBeUnit.Value == null)
      return false;
    BeObject beObject = this.TargetBeUnit.Value.beObject;
    if (RoomManagerDemo.IsInMultiplayerGameOrWaiting())
    {
      if (this.Caster is CharacterUnit caster)
        this.Foo(caster, beObject);
    }
    else
    {
      foreach (CharacterUnit character in (IEnumerable<CharacterUnit>) Singleton<CharacterManager>.GetInstance().GetAllUnit())
        this.Foo(character, beObject);
    }
    return true;
  }

  public override bool OnExit() => true;
}
