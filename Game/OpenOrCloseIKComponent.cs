// Decompiled with JetBrains decompiler
// Type: OpenOrCloseIKComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using System;
using TPS.RunTime;

#nullable disable
public class OpenOrCloseIKComponent : SkillComponentBase
{
  public SharedPBool m_IsOpen;
  public SharedPFloat m_RuningTime;
  private bool bOpen = true;
  private CoroutineHandle handle;
  private AnimStateController animStateCtrl;

  public override void EditorInit()
  {
    this.m_IsOpen = SharedPBool.Acquire();
    this.m_RuningTime = SharedPFloat.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.m_IsOpen?.SafeSetReferenceID(uid);
    this.m_RuningTime?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    OpenOrCloseIKComponent closeIkComponent = ReferencePool.Acquire<OpenOrCloseIKComponent>();
    closeIkComponent.m_IsOpen = this.m_IsOpen?.Copy();
    closeIkComponent.m_RuningTime = this.m_RuningTime?.Copy();
    return (IComponent) closeIkComponent;
  }

  public override void Clear()
  {
    SharedPBool isOpen = this.m_IsOpen;
    if (isOpen != null)
      ((IReference) isOpen).Release();
    SharedPFloat runingTime = this.m_RuningTime;
    if (runingTime == null)
      return;
    ((IReference) runingTime).Release();
  }

  public override bool OnEnter()
  {
    this.animStateCtrl = this.m_CasterObj.GetComponent<AnimStateController>();
    if ((UnityEngine.Object) this.animStateCtrl == (UnityEngine.Object) null)
    {
      LogManager.SkillLogError((SkillComponentBase) this, $"技能创建者={this.m_CasterObj.name},没有找到 AnimStateController");
      return false;
    }
    if (this.m_IsOpen == null)
      return false;
    if (this.animStateCtrl.needIk == this.m_IsOpen.Value)
      return true;
    this.bOpen = this.animStateCtrl.needIk;
    this.animStateCtrl.needIk = this.m_IsOpen.Value;
    if (this.m_RuningTime != null && (double) this.m_RuningTime.Value > 0.0)
      this.handle = Timing.CallDelayed(this.m_RuningTime.Value, (Action) (() => this.animStateCtrl.needIk = this.bOpen));
    return true;
  }

  public override bool OnExit()
  {
    if (!this.handle.IsValid)
      return true;
    Timing.KillCoroutines(this.handle);
    if ((bool) (UnityEngine.Object) this.animStateCtrl)
      this.animStateCtrl.needIk = this.bOpen;
    return true;
  }
}
