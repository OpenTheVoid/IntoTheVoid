// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.SetAttackTarget
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskCategory("RORCustom/AI")]
[TaskDescription("设置AI的攻击目标")]
public class SetAttackTarget : Action
{
  [Tooltip("目标对象")]
  public SharedGameObject targetObject;
  [Tooltip("是否清除当前目标")]
  public SharedBool clearTarget = (SharedBool) false;
  private BeAIObject m_BeObj;

  public override void OnStart() => this.m_BeObj = this.GetComponent<BeAIObject>();

  public override TaskStatus OnUpdate()
  {
    if ((Object) this.m_BeObj == (Object) null)
      return TaskStatus.Failure;
    if (this.clearTarget.Value)
    {
      this.m_BeObj.ClearDynamicAttackTarget();
      return TaskStatus.Success;
    }
    GameObject gameObject = this.targetObject.Value;
    if ((Object) gameObject == (Object) null)
      return TaskStatus.Failure;
    BeObject component = gameObject.GetComponent<BeObject>();
    if ((Object) component == (Object) null || component.beUnit == null || component.beUnit.Invalid())
      return TaskStatus.Failure;
    this.m_BeObj.SetDynamicAttackTarget(component.beUnit);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.m_BeObj = (BeAIObject) null;
  }
}
