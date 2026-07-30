// Decompiled with JetBrains decompiler
// Type: CommonFloatToVector3Component
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonFloatToVector3Component : CommonComponentBase
{
  public SharedPFloat float_Input_X;
  public SharedPFloat float_Input_Y;
  public SharedPFloat float_Input_Z;
  public SharedPVector3 R_Vector3_Out;

  public override void EditorInit()
  {
    this.float_Input_X = SharedPFloat.Acquire();
    this.float_Input_Y = SharedPFloat.Acquire();
    this.float_Input_Z = SharedPFloat.Acquire();
    this.R_Vector3_Out = SharedPVector3.Acquire();
  }

  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy() => (IComponent) this;

  public override void Clear()
  {
  }

  public override bool IsStateless => true;

  public override void OnEnter(BaseUnit context)
  {
    if (context == null)
      return;
    int uid = context.UID;
    SharedPFloat floatInputX = this.float_Input_X;
    float x = floatInputX != null ? floatInputX.GetValue(uid) : 0.0f;
    SharedPFloat floatInputY = this.float_Input_Y;
    float y = floatInputY != null ? floatInputY.GetValue(uid) : 0.0f;
    SharedPFloat floatInputZ = this.float_Input_Z;
    float z = floatInputZ != null ? floatInputZ.GetValue(uid) : 0.0f;
    this.R_Vector3_Out?.SetValue(uid, new Vector3(x, y, z));
  }

  public override bool OnEnter() => true;

  public override bool OnExit() => true;
}
