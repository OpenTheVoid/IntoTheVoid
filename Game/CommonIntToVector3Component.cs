// Decompiled with JetBrains decompiler
// Type: CommonIntToVector3Component
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonIntToVector3Component : CommonComponentBase
{
  public SharedPInt int_Input_X;
  public SharedPInt int_Input_Y;
  public SharedPInt int_Input_Z;
  public SharedPVector3 R_Vector3_Out;

  public override void OnAwake(int uid)
  {
    this.int_Input_X?.SafeSetReferenceID(uid);
    this.int_Input_Y?.SafeSetReferenceID(uid);
    this.int_Input_Z?.SafeSetReferenceID(uid);
    this.R_Vector3_Out?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonIntToVector3Component vector3Component = ReferencePool.Acquire<CommonIntToVector3Component>();
    vector3Component.int_Input_X = this.int_Input_X?.Copy();
    vector3Component.int_Input_Y = this.int_Input_Y?.Copy();
    vector3Component.int_Input_Z = this.int_Input_Z?.Copy();
    vector3Component.R_Vector3_Out = this.R_Vector3_Out?.Copy();
    return (IComponent) vector3Component;
  }

  public override void Clear()
  {
    SharedPInt intInputX = this.int_Input_X;
    if (intInputX != null)
      ((IReference) intInputX).Release();
    SharedPInt intInputY = this.int_Input_Y;
    if (intInputY != null)
      ((IReference) intInputY).Release();
    SharedPInt intInputZ = this.int_Input_Z;
    if (intInputZ != null)
      ((IReference) intInputZ).Release();
    SharedPVector3 rVector3Out = this.R_Vector3_Out;
    if (rVector3Out == null)
      return;
    ((IReference) rVector3Out).Release();
  }

  public override bool OnEnter()
  {
    SharedPInt intInputX = this.int_Input_X;
    int x = intInputX != null ? intInputX.Value : 0;
    SharedPInt intInputY = this.int_Input_Y;
    int y = intInputY != null ? intInputY.Value : 0;
    SharedPInt intInputZ = this.int_Input_Z;
    int z = intInputZ != null ? intInputZ.Value : 0;
    this.R_Vector3_Out?.SetValue(new Vector3((float) x, (float) y, (float) z));
    return true;
  }

  public override bool OnExit() => true;
}
