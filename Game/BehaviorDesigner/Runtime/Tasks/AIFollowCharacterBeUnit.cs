// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.AIFollowCharacterBeUnit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("跟随指定ID单位")]
[TaskCategory("RORCustom/非寻路跟随组件")]
public class AIFollowCharacterBeUnit : Action
{
  [Header("是否缓冲移动")]
  public SharedBool m_AccelerateMove;
  [Header("偏移空间类型")]
  public UnityEngine.Space m_SpaceType;
  [Header("偏移向量")]
  public SharedVector3 m_OffsetDir;
  [Header("每秒跟随速度")]
  public SharedFloat m_MoveSpd;
  [Header("每秒加速度")]
  public SharedFloat m_SpdAccelerate;
  [Header("距离阈值(大于加速小于减速)")]
  public SharedFloat m_DisThreshold;
  [Header("跟随的挂点类型")]
  public SharedPointType pointType;
  [Header("跟随的指定ID")]
  public SharedInt m_TargetExcelID;
  private BeUnit target;
  private BeAIObject aiObject;
  private float acceleVal;
  private Transform followObj;
  private BeUnit lastTarget;
  private TPSData.PointType lastpointType;
  private GameObject followSph;

  public override void OnStart()
  {
    this.lastTarget = (BeUnit) null;
    this.aiObject = this.Owner.GetComponent<BeAIObject>();
    this.acceleVal = 0.0f;
  }

  public override TaskStatus OnUpdate()
  {
    this.target = Utility.GetUnitByExcelIDInAllUnit(this.m_TargetExcelID.Value);
    if (this.target == null || this.target.Invalid() || !(bool) (Object) this.aiObject || this.aiObject.beUnit.Invalid())
      return TaskStatus.Failure;
    if (!this.target.Equals((object) this.lastTarget))
    {
      this.lastTarget = this.target;
      this.followObj = this.target.beObject.GetPointGameObject(this.pointType.Value).transform;
    }
    if (this.lastpointType != this.pointType.Value)
      this.followObj = this.target.beObject.GetPointGameObject(this.pointType.Value).transform;
    this.RefreshIKAfter(this.target);
    return (bool) (Object) this.followObj ? TaskStatus.Running : TaskStatus.Failure;
  }

  private void RefreshIKAfter(BeUnit chara)
  {
    if (!chara.Equals((object) this.target) || !(bool) (Object) this.followObj)
      return;
    if (!(bool) (Object) this.Owner)
    {
      LogManager.LogError("Owner为空");
    }
    else
    {
      float num1 = this.aiObject.beUnit.BeUnitTimeScale();
      SharedVector3 offsetDir = this.m_OffsetDir;
      Vector3 direction = offsetDir != null ? offsetDir.Value : Vector3.zero;
      if (this.m_SpaceType == UnityEngine.Space.Self)
        direction = this.followObj.TransformDirection(direction);
      Vector3 b = this.followObj.position + direction;
      Transform transform = this.Owner.transform;
      Vector3 position = transform.position;
      float num2 = Vector3.Distance(position, b);
      SharedBool accelerateMove = this.m_AccelerateMove;
      int num3 = accelerateMove != null ? (accelerateMove.Value ? 1 : 0) : 0;
      SharedFloat spdAccelerate = this.m_SpdAccelerate;
      float num4 = spdAccelerate != null ? spdAccelerate.Value : 0.0f;
      SharedFloat disThreshold = this.m_DisThreshold;
      float num5 = disThreshold != null ? disThreshold.Value : 0.0f;
      SharedFloat moveSpd = this.m_MoveSpd;
      float num6 = moveSpd != null ? moveSpd.Value : 0.0f;
      if (num3 == 0)
        this.acceleVal = 0.0f;
      else if ((double) num2 > (double) num5)
      {
        this.acceleVal += num4 * num1;
      }
      else
      {
        this.acceleVal -= num4 * num1;
        this.acceleVal = Mathf.Max(0.0f, this.acceleVal);
      }
      float num7 = (num6 + this.acceleVal) * num1 * Time.deltaTime;
      Vector3 vector3 = Vector3.Lerp(position, b, num7 / num2);
      this.lastpointType = this.pointType.Value;
      Vector3 self = vector3;
      if (self.IsNaN())
        return;
      transform.position = self;
    }
  }

  public override void OnEnd()
  {
    this.acceleVal = 0.0f;
    this.followObj = (Transform) null;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.target = (BeUnit) null;
    this.aiObject = (BeAIObject) null;
    this.acceleVal = 0.0f;
    this.followObj = (Transform) null;
    this.lastTarget = (BeUnit) null;
    this.lastpointType = TPSData.PointType.Null;
    this.followSph = (GameObject) null;
  }
}
