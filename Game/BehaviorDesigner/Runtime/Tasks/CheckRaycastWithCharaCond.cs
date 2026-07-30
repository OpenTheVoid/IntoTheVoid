// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.CheckRaycastWithCharaCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime.Util;
using Opsive.UltimateCharacterController.Game;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("检测怪物与目标之间是否存在碰撞物体,如果存在返回Success 否则返回 Failure")]
[TaskCategory("RORCustom/RayCast")]
public class CheckRaycastWithCharaCond : Conditional
{
  [Tooltip("角色检测点偏移量")]
  public SharedVector3 charaPosOffset;
  [Tooltip("自身检测点偏移量")]
  public SharedVector3 selfPosOffset;
  [Tooltip("检测目标")]
  public SharedGameObject target;
  private BeAIUnit m_unit;
  private BeObject targetObject;

  public override void OnStart()
  {
    this.m_unit = this.gameObject.GetComponent<BeAIObject>()?.beUnit;
    if (this.target == null || !(bool) (Object) this.target.Value)
      return;
    this.targetObject = this.target.Value.GetComponent<BeObject>();
  }

  public override TaskStatus OnUpdate()
  {
    BeAIUnit unit = this.m_unit;
    if ((unit != null ? (unit.Invalid() ? 1 : 0) : 1) != 0)
      return TaskStatus.Success;
    SelfUnit character = Singleton<CharacterManager>.instance.Character;
    if ((character != null ? (character.Invalid() ? 1 : 0) : 1) != 0)
      return TaskStatus.Success;
    BeObject targetObj = (bool) (Object) this.targetObject ? this.targetObject : (BeObject) character.beObject;
    GameObject pointGameObject = targetObj.GetPointGameObject(PointType.fixedChest);
    GameObject gameObject = (bool) (Object) pointGameObject ? pointGameObject : targetObj.gameObject;
    Vector3 targetWorldPos = this.charaPosOffset != null ? gameObject.transform.TransformPoint(this.charaPosOffset.Value) : gameObject.transform.position;
    Transform transform = this.m_unit.beObject.transform;
    return !BehaviorUtility.LineCastObstacle(this.selfPosOffset != null ? transform.transform.TransformPoint(this.selfPosOffset.Value) : transform.position, targetWorldPos, (int) this.GetCheckLayer(targetObj)) ? TaskStatus.Failure : TaskStatus.Success;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.m_unit = (BeAIUnit) null;
    this.targetObject = (BeObject) null;
  }

  private LayerMask GetCheckLayer(BeObject targetObj)
  {
    LayerMask checkLayer = (LayerMask) (1 << LayerManager.MovingPlatform | 1 << LayerManager.Wall);
    if (!(targetObj is InteractiveObject))
      checkLayer = (LayerMask) ((int) checkLayer | 1 << LayerManager.InteractiveObject);
    return checkLayer;
  }
}
