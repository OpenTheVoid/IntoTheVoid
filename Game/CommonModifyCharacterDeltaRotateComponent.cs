// Decompiled with JetBrains decompiler
// Type: CommonModifyCharacterDeltaRotateComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonModifyCharacterDeltaRotateComponent : CommonComponentBase
{
  public SharedPVector3 Forward;
  public SharedPVector3 Up;

  public override void OnAwake(int uid)
  {
    this.Forward?.SafeSetReferenceID(uid);
    this.Up?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonModifyCharacterDeltaRotateComponent deltaRotateComponent = ReferencePool.Acquire<CommonModifyCharacterDeltaRotateComponent>();
    deltaRotateComponent.Forward = this.Forward?.Copy();
    deltaRotateComponent.Up = this.Up?.Copy();
    return (IComponent) deltaRotateComponent;
  }

  public override void Clear()
  {
    SharedPVector3 forward = this.Forward;
    if (forward != null)
      ((IReference) forward).Release();
    SharedPVector3 up = this.Up;
    if (up == null)
      return;
    ((IReference) up).Release();
  }

  public override bool OnEnter()
  {
    if (this.Forward == null || this.Up == null)
      return false;
    Singleton<CharacterManager>.instance.CharacterObj.CharacterLocomotion.SetRotation(Quaternion.LookRotation(this.Forward.GetValue(), this.Up.GetValue()), false);
    return true;
  }

  public override bool OnExit() => true;
}
