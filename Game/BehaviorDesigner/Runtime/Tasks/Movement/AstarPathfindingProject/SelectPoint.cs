// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject.SelectPoint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DrawSystem;
using Opsive.UltimateCharacterController.Game;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject;

[TaskDescription("A* 选点组件")]
[TaskCategory("A* 选点组件")]
[TaskIcon("Assets/Behavior Designer Movement/Editor/Icons/{SkinColor}SeekIcon.png")]
public class SelectPoint : Action
{
  [Header("目标设置")]
  [BehaviorDesigner.Runtime.Tasks.Tooltip("寻点目标")]
  public SharedGameObject target;
  [Header("角度范围")]
  [BehaviorDesigner.Runtime.Tasks.Tooltip("最小角度")]
  public SharedFloat minAngel;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("最大角度")]
  public SharedFloat maxAngel;
  [Header("距离范围")]
  [BehaviorDesigner.Runtime.Tasks.Tooltip("最小距离")]
  public SharedFloat minDistance;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("最大距离")]
  public SharedFloat maxDistance;
  [Header("选点策略")]
  [BehaviorDesigner.Runtime.Tasks.Tooltip("中心点是否取传入目标")]
  public SharedBool DirReverse;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("是否倾向屏幕中心方向")]
  public SharedBool CloseToScreen;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("是否取网格点")]
  public SharedBool IsNavMeshPoint;
  [Header("射线检测")]
  [BehaviorDesigner.Runtime.Tasks.Tooltip("是否需要开启射线碰撞检测，默认为false")]
  public SharedBool checkRaycast = (SharedBool) false;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("射线最大检测次数，默认为10")]
  public SharedInt maxRaycastCheckNumber = (SharedInt) 10;
  [Header("输出结果")]
  [BehaviorDesigner.Runtime.Tasks.Tooltip("返回点")]
  public SharedVector3 R_TargetPoint;
  protected BeAIUnit m_BeUnit;
  private RaycastHit[] hitInfo;
  private static readonly LayerMask CheckLayer = (LayerMask) (1 << LayerManager.MovingPlatform | 1 << LayerManager.Wall);

  public override void OnAwake()
  {
    base.OnAwake();
    this.m_BeUnit = this.gameObject.GetComponent<BeAIObject>()?.beUnit;
  }

  public override void OnStart()
  {
    if (!this.ValidateTarget())
      return;
    this.SetResultPoint(this.FindValidPoint(this.PrepareSelectionData()));
  }

  public override void OnEnd()
  {
    base.OnEnd();
    this.hitInfo = (RaycastHit[]) null;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.m_BeUnit = (BeAIUnit) null;
    this.hitInfo = (RaycastHit[]) null;
  }

  private bool ValidateTarget()
  {
    if (this.target == null)
    {
      LogManager.LogError("[SelectPoint] target = null!");
      return false;
    }
    if ((Object) this.target.Value == (Object) null)
      this.target.Value = Singleton<CharacterManager>.GetInstance().CharacterObj.gameObject;
    return (Object) this.target.Value != (Object) null;
  }

  private SelectPoint.SelectionData PrepareSelectionData()
  {
    SelectPoint.SelectionData selectionData = new SelectPoint.SelectionData()
    {
      originPos = this.gameObject.transform.position
    };
    selectionData.direction = this.target.Value.transform.position - selectionData.originPos;
    SharedBool dirReverse = this.DirReverse;
    if ((dirReverse != null ? (dirReverse.Value ? 1 : 0) : 0) != 0)
    {
      selectionData.direction = selectionData.originPos - this.target.Value.transform.position;
      selectionData.originPos = this.target.Value.transform.position;
    }
    ref SelectPoint.SelectionData local = ref selectionData;
    SharedBool checkRaycast = this.checkRaycast;
    int num;
    if ((checkRaycast != null ? (checkRaycast.Value ? 1 : 0) : 0) == 0)
    {
      num = 1;
    }
    else
    {
      SharedInt raycastCheckNumber = this.maxRaycastCheckNumber;
      num = raycastCheckNumber != null ? raycastCheckNumber.Value : 10;
    }
    local.checkNumber = num;
    return selectionData;
  }

  private Vector3 FindValidPoint(SelectPoint.SelectionData data)
  {
    Vector3 validPoint1 = Vector3.zero;
    for (int index = 0; index < data.checkNumber; ++index)
    {
      Vector3 validPoint2 = this.CalculateCandidatePoint(data);
      validPoint1 = validPoint2;
      SharedBool isNavMeshPoint = this.IsNavMeshPoint;
      if ((isNavMeshPoint != null ? (isNavMeshPoint.Value ? 1 : 0) : 0) != 0)
        validPoint2 = validPoint2.AstarPosFixed(this.m_BeUnit.HasFlag(AIFlag.CanFly));
      SharedBool checkRaycast = this.checkRaycast;
      if ((checkRaycast != null ? (checkRaycast.Value ? 1 : 0) : 0) != 0 && this.HasRaycastCollision(data.originPos, validPoint2))
      {
        if (index >= data.checkNumber - 1)
          break;
      }
      else
      {
        this.DrawDebugPoint(validPoint2);
        return validPoint2;
      }
    }
    return validPoint1;
  }

  private Vector3 CalculateCandidatePoint(SelectPoint.SelectionData data)
  {
    Vector3 vector3 = Quaternion.AngleAxis(this.CalculateOffsetAngle(data.direction), Vector3.up) * data.direction;
    float num = Random.Range(this.minDistance.Value, this.maxDistance.Value);
    return data.originPos + vector3.normalized * num;
  }

  private float CalculateOffsetAngle(Vector3 direction)
  {
    float offsetAngle = Random.Range(this.minAngel.Value, this.maxAngel.Value);
    if (this.CloseToScreen.Value && this.IsTargetMainCharacter())
    {
      if ((double) Vector3.Cross(Utility.CrossDirection(), direction).y > 0.0)
        offsetAngle *= -1f;
    }
    else
      offsetAngle *= Random.Range(-1, 1) >= 0 ? 1f : -1f;
    return offsetAngle;
  }

  private bool IsTargetMainCharacter()
  {
    return (Object) this.target.Value == (Object) Singleton<CharacterManager>.GetInstance().CharacterObj.gameObject;
  }

  private bool HasRaycastCollision(Vector3 startPoint, Vector3 endPoint)
  {
    if (this.hitInfo == null)
      this.hitInfo = new RaycastHit[1];
    Vector3 vector3 = endPoint - startPoint;
    return Physics.RaycastNonAlloc(startPoint, vector3.normalized, this.hitInfo, vector3.magnitude, (int) SelectPoint.CheckLayer) > 0;
  }

  private void SetResultPoint(Vector3 point) => this.R_TargetPoint.Value = point;

  private void DrawDebugPoint(Vector3 point)
  {
    if (!GlobalConfig.instance.drawEnemyMove)
      return;
    DrawInGame.DrawSphereAndHideDelayed(3f, point, Quaternion.identity, Vector3.one, 0.1f, DrawType.Outline, Color.red, nameof (SelectPoint));
  }

  private struct SelectionData
  {
    public Vector3 originPos;
    public Vector3 direction;
    public int checkNumber;
  }
}
