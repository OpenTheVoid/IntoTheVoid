// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3.AIRotateWhitAnim
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using Pathfinding;
using TPS.RunTime;
using TPS.Utility;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3;

[TaskCategory("Movement")]
[TaskDescription("Rotate the current rotation to the target rotation ")]
public class AIRotateWhitAnim : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("转向类型")]
  public RotateType rotType;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("旋转朝向的目标")]
  public SharedGameObject target;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("旋转朝向的目标角度")]
  public SharedVector3 targetRotation;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("是否targetRotation作为优先选择")]
  public SharedBool priorityTargetRotation = (SharedBool) false;
  [Header("角速度")]
  public SharedFloat angularSpeed = (SharedFloat) 1f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("是否仅Y轴旋转")]
  public SharedBool onlyY;
  [Header("旋转误差范围")]
  public SharedFloat rotationEpsilon = (SharedFloat) 0.5f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("旋转时间(毫秒),只有RotateByAngle模式才有效")]
  public SharedFloat rotateTime;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("是否仅Y轴,只支持RotateByTime")]
  public SharedBool LimitY;
  private AIAnimatorMonitor animMonitor;
  private float turningDirection;
  private float endTime;
  private float CurTime;
  private Quaternion targetRot;
  private RichAI _richAI;
  private GameObject _targetObj;
  private float rotationSpeed;
  private float currentRotation;

  public override void OnStart()
  {
    this._targetObj = this.target.Value;
    if (!(bool) (Object) this._targetObj)
      this._targetObj = Singleton<CharacterManager>.instance.CharacterObj?.gameObject;
    this.animMonitor = this.gameObject.GetComponent<AIAnimatorMonitor>();
    this._richAI = this.gameObject.GetComponent<RichAI>();
    if ((Object) this.animMonitor == (Object) null)
    {
      LogManager.LogError($"怪物={this.Owner.gameObject.name} 缺少组件 AIAnimatorMonitor");
    }
    else
    {
      if ((Object) this._richAI != (Object) null)
        this._richAI.enableRotation = false;
      this.CurTime = 0.0f;
      this.endTime = this.CalculateTimeToTargetRot();
      this.targetRot = this.DealWithRotation();
      if (this.rotType == RotateType.RotateByTime)
      {
        this.currentRotation = 0.0f;
        Vector3 vector3 = this.TargetDir();
        this.rotationSpeed = Vector3.Angle(this.transform.forward, vector3) * Mathf.Sign(Vector3.Cross(this.transform.forward, vector3).y) / this.endTime;
      }
      if (!((Object) this.animMonitor != (Object) null))
        return;
      this.animMonitor.SetRotationTime(this.endTime);
    }
  }

  public float Deltatime
  {
    get
    {
      float deltaTime = Time.deltaTime;
      float? timeScale = this.AIBeObject?.beUnit?.TimeScale;
      return (timeScale.HasValue ? new float?(deltaTime * timeScale ?? default) : new float?()) ?? 1f;
    }
  }

  public override TaskStatus OnUpdate()
  {
    this.CurTime += this.Deltatime;
    if ((double) this.CurTime >= (double) this.endTime)
      return TaskStatus.Success;
    if (this.rotType == RotateType.RotateByTime)
    {
      this.currentRotation = this.rotationSpeed * this.Deltatime * this.AIBeObject.beUnit.TimeScale;
      this.transform.rotation *= Quaternion.Euler(0.0f, this.currentRotation, 0.0f);
    }
    else
    {
      float maxDegreesDelta = this.angularSpeed.Value * this.Deltatime;
      Quaternion quaternion1 = Quaternion.RotateTowards(this.transform.rotation, this.targetRot, maxDegreesDelta);
      if (this.rotType == RotateType.RotateByAngle)
      {
        float angle = (double) this.turningDirection > 0.0 ? maxDegreesDelta : -maxDegreesDelta;
        Quaternion quaternion2 = Quaternion.Euler(quaternion1.eulerAngles.x, this.transform.eulerAngles.y, quaternion1.eulerAngles.z);
        this.transform.rotation = Quaternion.AngleAxis(angle, this.transform.up) * quaternion2;
      }
      else if (this.rotType == RotateType.RotateByFinalPos)
        this.transform.rotation = quaternion1;
    }
    return TaskStatus.Running;
  }

  public override void OnEnd()
  {
    if (!(bool) (Object) this.animMonitor)
      return;
    if ((double) this.turningDirection > 0.0)
      this.animMonitor.SetRightTurn(false);
    else
      this.animMonitor.SetLeftTurn(false);
  }

  public override void OnReset()
  {
    base.OnReset();
    this.animMonitor = (AIAnimatorMonitor) null;
    this.turningDirection = 0.0f;
    this.endTime = 0.0f;
    this.CurTime = 0.0f;
    this.targetRot = Quaternion.identity;
    this._richAI = (RichAI) null;
    this._targetObj = (GameObject) null;
    this.rotationSpeed = 0.0f;
    this.currentRotation = 0.0f;
  }

  private Quaternion DealWithRotation()
  {
    Quaternion quaternion = this.Target();
    this.turningDirection = MathUtility.LeftRightDir(this.transform.forward, quaternion * Vector3.forward, Vector3.up);
    if (!(bool) (Object) this.animMonitor)
      return quaternion;
    bool rightTurn = (double) this.turningDirection > 0.0;
    this.animMonitor.SetRightTurn(rightTurn);
    this.animMonitor.SetLeftTurn(!rightTurn);
    return quaternion;
  }

  private float CalculateTimeToTargetRot()
  {
    return this.rotType == RotateType.RotateByAngle || this.rotType == RotateType.RotateByTime ? this.rotateTime.Value / 1000f : (Quaternion.Angle(this.transform.rotation, this.Target()) - this.rotationEpsilon.Value) / this.angularSpeed.Value;
  }

  private Vector3 TargetDir()
  {
    if (this.priorityTargetRotation.Value && this.targetRotation != null)
      return Quaternion.Euler(this.targetRotation.Value) * Vector3.forward;
    if ((Object) this._targetObj == (Object) null)
      return this.transform.forward;
    Vector3 vector3 = this._targetObj.transform.position - this.transform.position;
    if (this.onlyY.Value)
      vector3.y = 0.0f;
    return vector3;
  }

  private Quaternion Target()
  {
    if (this.priorityTargetRotation.Value && this.targetRotation != null)
      return Quaternion.Euler(this.targetRotation.Value);
    if ((Object) this._targetObj == (Object) null)
      return this.transform.rotation;
    Vector3 forward = this._targetObj.transform.position - this.transform.position;
    if (this.onlyY.Value)
      forward.y = 0.0f;
    return Quaternion.LookRotation(forward);
  }
}
