// Decompiled with JetBrains decompiler
// Type: CommonIntToFloat
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CommonIntToFloat : CommonComponentBase
{
  public SharedPInt Int;
  public SharedPFloat R_Float;

  public override void EditorInit()
  {
    this.Int = SharedPInt.Acquire();
    this.R_Float = SharedPFloat.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.Int?.SafeSetReferenceID(uid);
    this.R_Float?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonIntToFloat commonIntToFloat = ReferencePool.Acquire<CommonIntToFloat>();
    commonIntToFloat.Int = this.Int?.Copy();
    commonIntToFloat.R_Float = this.R_Float?.Copy();
    return (IComponent) commonIntToFloat;
  }

  public override void Clear()
  {
    SharedPInt reference = this.Int;
    if (reference != null)
      ((IReference) reference).Release();
    SharedPFloat rFloat = this.R_Float;
    if (rFloat == null)
      return;
    ((IReference) rFloat).Release();
  }

  public override bool OnEnter()
  {
    this.R_Float?.SetValue((float) this.Int.Value);
    return true;
  }

  public override bool OnExit() => true;
}
