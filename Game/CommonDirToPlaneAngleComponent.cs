// Decompiled with JetBrains decompiler
// Type: CommonDirToPlaneAngleComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonDirToPlaneAngleComponent : CommonComponentBase
{
  public SharedPVector3 Dir;
  public SharedPFloat R_Angle;

  public override void OnAwake(int uid)
  {
    this.Dir?.SafeSetReferenceID(uid);
    this.R_Angle?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonDirToPlaneAngleComponent planeAngleComponent = ReferencePool.Acquire<CommonDirToPlaneAngleComponent>();
    planeAngleComponent.Dir = this.Dir?.Copy();
    planeAngleComponent.R_Angle = this.R_Angle?.Copy();
    return (IComponent) planeAngleComponent;
  }

  public override void Clear()
  {
    SharedPVector3 dir = this.Dir;
    if (dir != null)
      ((IReference) dir).Release();
    SharedPFloat rAngle = this.R_Angle;
    if (rAngle == null)
      return;
    ((IReference) rAngle).Release();
  }

  public override bool OnEnter()
  {
    this.R_Angle?.SetValue(0.0f);
    if (this.Dir == null)
      return false;
    Vector3 vector3 = this.Dir.GetValue();
    this.R_Angle?.SetValue(90f - Vector3.SignedAngle(vector3, Vector3.up, Vector3.Cross(vector3, Vector3.up)));
    return true;
  }

  public override bool OnExit() => true;
}
