// Decompiled with JetBrains decompiler
// Type: CommonGetBeFloatArrayCount
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CommonGetBeFloatArrayCount : CommonComponentBase
{
  public SharedPFloatArray2 InputBeFloatArray;
  public SharedPFloat OutCount;

  public override void EditorInit()
  {
    this.InputBeFloatArray = SharedPFloatArray2.Acquire();
    this.OutCount = SharedPFloat.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.InputBeFloatArray?.SafeSetReferenceID(uid);
    this.OutCount?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetBeFloatArrayCount beFloatArrayCount = ReferencePool.Acquire<CommonGetBeFloatArrayCount>();
    beFloatArrayCount.InputBeFloatArray = this.InputBeFloatArray?.Copy();
    beFloatArrayCount.OutCount = this.OutCount?.Copy();
    return (IComponent) beFloatArrayCount;
  }

  public override void Clear()
  {
    SharedPFloatArray2 inputBeFloatArray = this.InputBeFloatArray;
    if (inputBeFloatArray != null)
      ((IReference) inputBeFloatArray).Release();
    SharedPFloat outCount = this.OutCount;
    if (outCount == null)
      return;
    ((IReference) outCount).Release();
  }

  public override bool OnEnter()
  {
    this.OutCount?.SetValue(0.0f);
    if (this.InputBeFloatArray?.Value == null)
      return false;
    this.OutCount?.SetValue((float) this.InputBeFloatArray.Value.Length);
    return true;
  }

  public override bool OnExit() => true;
}
