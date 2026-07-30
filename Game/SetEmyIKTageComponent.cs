// Decompiled with JetBrains decompiler
// Type: SetEmyIKTageComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.UltimateCharacterController.Character;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class SetEmyIKTageComponent : SkillComponentBase
{
  public SharedPVector3 m_TargetPos;
  public SharedPBeUnit m_TargetUtil;
  public TPSData.PointType m_PointType;
  public SharedPInt m_Index;

  public override void EditorInit()
  {
    this.m_TargetPos = SharedPVector3.Acquire();
    this.m_TargetUtil = SharedPBeUnit.Acquire();
    this.m_Index = SharedPInt.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.m_TargetPos?.SafeSetReferenceID(uid);
    this.m_TargetUtil?.SafeSetReferenceID(uid);
    this.m_Index?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    SetEmyIKTageComponent emyIkTageComponent = ReferencePool.Acquire<SetEmyIKTageComponent>();
    emyIkTageComponent.m_TargetPos = this.m_TargetPos?.Copy();
    emyIkTageComponent.m_TargetUtil = this.m_TargetUtil?.Copy();
    emyIkTageComponent.m_Index = this.m_Index?.Copy();
    emyIkTageComponent.m_PointType = this.m_PointType;
    return (IComponent) emyIkTageComponent;
  }

  public override void Clear()
  {
    SharedPVector3 targetPos = this.m_TargetPos;
    if (targetPos != null)
      ((IReference) targetPos).Release();
    SharedPBeUnit targetUtil = this.m_TargetUtil;
    if (targetUtil != null)
      ((IReference) targetUtil).Release();
    SharedPInt index = this.m_Index;
    if (index == null)
      return;
    ((IReference) index).Release();
  }

  public override bool OnEnter()
  {
    if (this.m_Index == null)
      return false;
    AnimStateController component = this.m_CasterObj.GetComponent<AnimStateController>();
    if ((Object) component == (Object) null)
    {
      LogManager.SkillLogError((SkillComponentBase) this, $"技能创建者={this.m_CasterObj.name},没有找到 AnimStateController");
      return false;
    }
    if (this.m_TargetUtil?.Value != null)
    {
      BeObject beObject = this.m_TargetUtil?.Value?.beObject;
      if ((Object) beObject == (Object) null)
      {
        LogManager.SkillLogError((SkillComponentBase) this, "TargetUnit ==null");
        return false;
      }
      Transform transform = beObject.GetPointGameObject(this.m_PointType)?.transform;
      component.SkillSetIKAimTarget(this.OwnerExcelID, transform, AnimatorMonitor.IKPriority.Skill, this.m_Index.Value);
    }
    else
    {
      SharedPVector3 targetPos = this.m_TargetPos;
      int num;
      if (targetPos == null)
      {
        num = 0;
      }
      else
      {
        Vector3 vector3 = targetPos.Value;
        num = 1;
      }
      if (num != 0)
        component.SkillSetIKAimPos(this.OwnerExcelID, this.m_TargetPos.Value, AnimatorMonitor.IKPriority.Skill, this.m_Index.Value);
    }
    return true;
  }
}
