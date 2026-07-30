// Decompiled with JetBrains decompiler
// Type: CommonCharaIKSet
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.UltimateCharacterController.Character;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonCharaIKSet : CommonComponentBase
{
  public AnimatorMonitor.IKTargetType m_TargetIKType;
  public SharedPBeUnit m_TargetUtil;
  public TPSData.PointType m_PointType;
  public AnimatorMonitor.IKPriority m_IkPriority = AnimatorMonitor.IKPriority.Important;
  private AnimStateController animStateCtrl;

  public override void EditorInit() => this.m_TargetUtil = SharedPBeUnit.Acquire();

  public override void OnAwake(int uid) => this.m_TargetUtil?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CommonCharaIKSet commonCharaIkSet = ReferencePool.Acquire<CommonCharaIKSet>();
    commonCharaIkSet.m_TargetUtil = this.m_TargetUtil?.Copy();
    commonCharaIkSet.m_PointType = this.m_PointType;
    commonCharaIkSet.m_IkPriority = AnimatorMonitor.IKPriority.Important;
    commonCharaIkSet.m_TargetIKType = this.m_TargetIKType;
    return (IComponent) commonCharaIkSet;
  }

  public override void Clear()
  {
    SharedPBeUnit targetUtil = this.m_TargetUtil;
    if (targetUtil == null)
      return;
    ((IReference) targetUtil).Release();
  }

  public override bool OnEnter()
  {
    this.animStateCtrl = this.Caster.beObject.GetComponent<AnimStateController>();
    if ((Object) this.animStateCtrl == (Object) null)
    {
      LogManager.LogError(this.Caster.beObject.name + "没有找到 AnimStateController");
      return false;
    }
    this.Caster.beObject.AnimatorMonitor.IKTarget = this.m_TargetIKType;
    if (this.m_TargetIKType == AnimatorMonitor.IKTargetType.LockTarget)
    {
      BeObject beObject = this.m_TargetUtil?.Value?.beObject;
      if (!(bool) (Object) beObject)
        return false;
      this.animStateCtrl.SetIKAimTarget(beObject.GetPointGameObject(this.m_PointType)?.transform, this.m_IkPriority);
    }
    return true;
  }

  public override bool OnExit()
  {
    if ((bool) (Object) this.animStateCtrl)
      this.animStateCtrl.RmvIKDataByPriority(this.m_IkPriority, 0);
    return true;
  }
}
