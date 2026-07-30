// Decompiled with JetBrains decompiler
// Type: SetAnimStateComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.UltimateCharacterController.Character;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class SetAnimStateComponent : BuffComponentBase
{
  public AnimatorMonitor.AnimatorState state;
  public SharedPBool Remove;
  public SharedPBool ForceUpdate;
  public SharedPBool StopRevert;
  public BlockModify BlockModify;
  public AnimatorMonitor.MonitorRotationType monitorRotationType;
  public SharedPVector3 forward;

  public override void OnAwake(int uid)
  {
    this.Remove?.SafeSetReferenceID(uid);
    this.ForceUpdate?.SafeSetReferenceID(uid);
    this.StopRevert?.SafeSetReferenceID(uid);
    this.forward?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    SetAnimStateComponent animStateComponent = ReferencePool.Acquire<SetAnimStateComponent>();
    animStateComponent.state = this.state;
    animStateComponent.monitorRotationType = this.monitorRotationType;
    animStateComponent.Remove = this.Remove?.Copy();
    animStateComponent.ForceUpdate = this.ForceUpdate?.Copy();
    animStateComponent.StopRevert = this.StopRevert?.Copy();
    animStateComponent.forward = this.forward?.Copy();
    animStateComponent.BlockModify = this.BlockModify;
    return (IComponent) animStateComponent;
  }

  public override void Clear()
  {
    SharedPBool remove = this.Remove;
    if (remove != null)
      ((IReference) remove).Release();
    SharedPBool forceUpdate = this.ForceUpdate;
    if (forceUpdate != null)
      ((IReference) forceUpdate).Release();
    SharedPBool stopRevert = this.StopRevert;
    if (stopRevert != null)
      ((IReference) stopRevert).Release();
    SharedPVector3 forward = this.forward;
    if (forward == null)
      return;
    ((IReference) forward).Release();
  }

  public override bool OnEnter()
  {
    if (this.m_BuffTarget == null || (Object) this.m_BuffTarget.beObject == (Object) null || (Object) this.m_BuffTarget.beObject.AnimatorMonitor == (Object) null)
      return false;
    this.m_BuffTarget.beObject.AnimatorMonitor.AddStatus(this.BlockModify);
    SharedPBool remove = this.Remove;
    if ((remove != null ? (remove.Value ? 1 : 0) : 0) != 0)
      this.m_BuffTarget.beObject.AnimatorMonitor.RemoveAnimatorState(this.state);
    else
      this.m_BuffTarget.beObject.AnimatorMonitor.AddAnimatorState(this.state);
    AnimatorMonitor animatorMonitor = this.m_BuffTarget.beObject.AnimatorMonitor;
    int monitorRotationType = (int) this.monitorRotationType;
    SharedPVector3 forward1 = this.forward;
    Vector3 forward2 = forward1 != null ? forward1.Value : Vector3.zero;
    animatorMonitor.SetRotationType((AnimatorMonitor.MonitorRotationType) monitorRotationType, forward2);
    SharedPBool forceUpdate = this.ForceUpdate;
    if ((forceUpdate != null ? (forceUpdate.Value ? 1 : 0) : 0) != 0)
      this.m_BuffTarget.beObject.AnimatorMonitor.ForceUpdate();
    return true;
  }

  public override bool OnExit()
  {
    if (this.m_BuffTarget == null || (Object) this.m_BuffTarget.beObject == (Object) null || (Object) this.m_BuffTarget.beObject.AnimatorMonitor == (Object) null)
      return false;
    this.m_BuffTarget.beObject.AnimatorMonitor.RemoveStatus(this.BlockModify);
    SharedPBool stopRevert = this.StopRevert;
    if ((stopRevert != null ? (stopRevert.Value ? 1 : 0) : 0) != 0)
    {
      SharedPBool remove = this.Remove;
      if ((remove != null ? (remove.Value ? 1 : 0) : 0) != 0)
        this.m_BuffTarget.beObject.AnimatorMonitor.AddAnimatorState(this.state);
      else
        this.m_BuffTarget.beObject.AnimatorMonitor.RemoveAnimatorState(this.state);
    }
    return true;
  }
}
