// Decompiled with JetBrains decompiler
// Type: CommonSetSharedPBool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using Unity.Profiling;

#nullable disable
public class CommonSetSharedPBool : CommonComponentBase
{
  public SharedPBool targetValue;
  public SharedPBool targetVariable;
  public SharedPBool invert;
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker(nameof (CommonSetSharedPBool));

  public override void EditorInit()
  {
    this.targetValue = SharedPBool.Acquire();
    this.targetVariable = SharedPBool.Acquire();
    this.invert = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.targetValue?.SafeSetReferenceID(uid);
    this.targetVariable?.SafeSetReferenceID(uid);
    this.invert?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonSetSharedPBool commonSetSharedPbool = ReferencePool.Acquire<CommonSetSharedPBool>();
    commonSetSharedPbool.targetValue = this.targetValue?.Copy();
    commonSetSharedPbool.targetVariable = this.targetVariable?.Copy();
    commonSetSharedPbool.invert = this.invert?.Copy();
    return (IComponent) commonSetSharedPbool;
  }

  public override void Clear()
  {
    SharedPBool targetValue = this.targetValue;
    if (targetValue != null)
      ((IReference) targetValue).Release();
    SharedPBool targetVariable = this.targetVariable;
    if (targetVariable != null)
      ((IReference) targetVariable).Release();
    SharedPBool invert = this.invert;
    if (invert == null)
      return;
    ((IReference) invert).Release();
  }

  public override bool IsStateless => true;

  public override void OnEnter(BaseUnit context)
  {
    if (context == null)
      return;
    int uid = context.UID;
    using (CommonSetSharedPBool.s_PreparePerfMarker.Auto())
    {
      if (this.targetValue == null)
      {
        LogManager.LogError("要被设置的变量为空");
      }
      else
      {
        SharedPBool invert = this.invert;
        if ((invert != null ? (invert.GetValue(uid) ? 1 : 0) : 0) != 0)
          this.targetValue.SetValue(uid, !this.targetValue.GetValue(uid));
        else if (this.targetVariable == null)
          LogManager.LogError("设置值为空");
        else
          this.targetValue.SetValue(uid, this.targetVariable.GetValue(uid));
      }
    }
  }
}
