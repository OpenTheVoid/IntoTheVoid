// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.GetDistance
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime.Data;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskCategory("RORCustom/Transform")]
[TaskDescription("获取与目标(area)之间的距离.根据获取距离结果返回组件状态")]
public class GetDistance : Action
{
  [Tooltip("是否使用当前上阵角色作为目标对象")]
  public SharedBool characterAsTarget;
  [Tooltip("获取距离目标配置类型")]
  public TargetType targetType;
  [Tooltip("获取距离目标")]
  public SharedGameObject target;
  [Tooltip("获取距离目标位置(当Target为空时)")]
  public SharedVector3 targetPosition;
  [Tooltip("获取指定Area点距离")]
  public SharedString areaName;
  [Tooltip("和目标之间的距离")]
  public SharedFloat returnDistance;
  private Vector3 m_TargetPos;

  public override void OnStart()
  {
  }

  public override TaskStatus OnUpdate()
  {
    GameObject gameObject = this.target.Value;
    if (this.characterAsTarget.Value)
    {
      SelfObject characterObj = Singleton<CharacterManager>.instance.CharacterObj;
      if ((bool) (Object) characterObj)
        gameObject = characterObj.gameObject;
    }
    BehaviorData.SetTarget(this.targetType, ref this.m_TargetPos, gameObject, this.areaName.Value, this.targetPosition.Value);
    this.returnDistance.Value = (this.m_TargetPos - this.Owner.transform.position).magnitude;
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.m_TargetPos = Vector3.zero;
  }
}
