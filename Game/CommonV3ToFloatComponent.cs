// Decompiled with JetBrains decompiler
// Type: CommonV3ToFloatComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonV3ToFloatComponent : CommonComponentBase
{
  public SharedPFloat R_Float_X_Out;
  public SharedPFloat R_Float_Y_Out;
  public SharedPFloat R_Float_Z_Out;
  public SharedPVector3 Vector3_Input;

  public override void EditorInit()
  {
    this.R_Float_X_Out = SharedPFloat.Acquire();
    this.R_Float_Y_Out = SharedPFloat.Acquire();
    this.R_Float_Z_Out = SharedPFloat.Acquire();
    this.Vector3_Input = SharedPVector3.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.R_Float_X_Out?.SafeSetReferenceID(uid);
    this.R_Float_Y_Out?.SafeSetReferenceID(uid);
    this.R_Float_Z_Out?.SafeSetReferenceID(uid);
    this.Vector3_Input?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonV3ToFloatComponent toFloatComponent = ReferencePool.Acquire<CommonV3ToFloatComponent>();
    toFloatComponent.R_Float_X_Out = this.R_Float_X_Out?.Copy();
    toFloatComponent.R_Float_Y_Out = this.R_Float_Y_Out?.Copy();
    toFloatComponent.R_Float_Z_Out = this.R_Float_Z_Out?.Copy();
    toFloatComponent.Vector3_Input = this.Vector3_Input?.Copy();
    return (IComponent) toFloatComponent;
  }

  public override void Clear()
  {
    SharedPFloat rFloatXOut = this.R_Float_X_Out;
    if (rFloatXOut != null)
      ((IReference) rFloatXOut).Release();
    SharedPFloat rFloatYOut = this.R_Float_Y_Out;
    if (rFloatYOut != null)
      ((IReference) rFloatYOut).Release();
    SharedPFloat rFloatZOut = this.R_Float_Z_Out;
    if (rFloatZOut != null)
      ((IReference) rFloatZOut).Release();
    SharedPVector3 vector3Input = this.Vector3_Input;
    if (vector3Input == null)
      return;
    ((IReference) vector3Input).Release();
  }

  public override bool OnEnter()
  {
    SharedPVector3 vector3Input = this.Vector3_Input;
    Vector3 vector3 = vector3Input != null ? vector3Input.Value : Vector3.zero;
    this.R_Float_X_Out?.SetValue(vector3.x);
    this.R_Float_Y_Out?.SetValue(vector3.y);
    this.R_Float_Z_Out?.SetValue(vector3.z);
    return true;
  }

  public override bool OnExit() => true;
}
