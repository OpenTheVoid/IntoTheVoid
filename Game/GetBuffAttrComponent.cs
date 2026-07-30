// Decompiled with JetBrains decompiler
// Type: GetBuffAttrComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class GetBuffAttrComponent : BuffComponentBase
{
  public SharedPFloat R_Interval;
  public SharedPFloat R_Duration;
  public SharedPFloat R_MaxStack;

  public override void EditorInit()
  {
    this.R_Interval = SharedPFloat.Acquire();
    this.R_Duration = SharedPFloat.Acquire();
    this.R_MaxStack = SharedPFloat.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.R_Interval?.SafeSetReferenceID(uid);
    this.R_Duration?.SafeSetReferenceID(uid);
    this.R_MaxStack?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    GetBuffAttrComponent buffAttrComponent = ReferencePool.Acquire<GetBuffAttrComponent>();
    buffAttrComponent.R_Interval = this.R_Interval?.Copy();
    buffAttrComponent.R_Duration = this.R_Duration?.Copy();
    buffAttrComponent.R_MaxStack = this.R_MaxStack?.Copy();
    return (IComponent) buffAttrComponent;
  }

  public override void Clear()
  {
    SharedPFloat rInterval = this.R_Interval;
    if (rInterval != null)
      ((IReference) rInterval).Release();
    SharedPFloat rDuration = this.R_Duration;
    if (rDuration != null)
      ((IReference) rDuration).Release();
    SharedPFloat rMaxStack = this.R_MaxStack;
    if (rMaxStack == null)
      return;
    ((IReference) rMaxStack).Release();
  }

  public override bool OnEnter()
  {
    int intervalTimer = this.m_Buff.IntervalTimer;
    int totalDurationTime = this.m_Buff.TotalDurationTime;
    int maxStack = this.m_Buff.MaxStack;
    this.R_Interval?.SetValue((float) intervalTimer);
    this.R_Duration?.SetValue((float) totalDurationTime);
    this.R_MaxStack?.SetValue((float) maxStack);
    return true;
  }

  public override bool OnExit() => true;
}
