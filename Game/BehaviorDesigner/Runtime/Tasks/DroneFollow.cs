// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.DroneFollow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskCategory("RORCustom/Drone")]
[TaskDescription("Drone跟随组件")]
public class DroneFollow : Action
{
  [Tooltip("The speed of the agent")]
  public SharedFloat speed;
  [Tooltip("The agent has arrived when the magnitude is less than this value")]
  public SharedFloat arriveDistance = (SharedFloat) 0.1f;
  [Tooltip("Should the agent be looking at the target position?")]
  public SharedBool lookAtTarget = (SharedBool) true;
  [Tooltip("Max rotation delta if lookAtTarget is enabled")]
  public SharedFloat maxLookAtRotationDelta;
  [Tooltip("The GameObject that the agent is moving towards")]
  public SharedGameObject target;
  [Tooltip("If target is null then use the target position")]
  public SharedVector3 targetPosition;
  [Tooltip("PositionOffset")]
  public SharedVector3 targetPositionOffset;
  private AlliedUnit _droneUnit;
  private float _speed;

  public override void OnStart()
  {
    base.OnStart();
    this.target = (SharedGameObject) Singleton<CharacterManager>.GetInstance().CharacterObj.gameObject;
    this._droneUnit = this.gameObject.GetComponent<AlliedObject>().beUnit;
    this._speed = Singleton<CharacterManager>.GetInstance().Character.GetAttrValue(AttributeType.MoveSpd, AttributeStateType.Final, false) * this.speed.Value;
  }

  public override TaskStatus OnUpdate()
  {
    this._droneUnit.SetStateMachine("STATE_MOVE");
    Vector3 b = this.Target();
    if ((double) Vector3.Magnitude(this.transform.position - b) < (double) this.arriveDistance.Value)
    {
      this._droneUnit.SetStateMachine("STATE_IDLE");
      return TaskStatus.Success;
    }
    this.transform.position = Vector3.Lerp(this.transform.position, b, Time.deltaTime * this._speed * this._droneUnit.TimeScale);
    return TaskStatus.Success;
  }

  private Vector3 Target()
  {
    Camera mainCamera = Singleton<CameraManager>.instance.MainCamera;
    Vector3 vector3 = new Vector3(mainCamera.transform.position.x, this.target.Value.transform.position.y, mainCamera.transform.position.z) + mainCamera.transform.right * this.targetPositionOffset.Value.x + mainCamera.transform.up * this.targetPositionOffset.Value.y + mainCamera.transform.forward * this.targetPositionOffset.Value.z;
    vector3 = new Vector3(vector3.x, this.target.Value.transform.position.y + this.targetPositionOffset.Value.y, vector3.z);
    return vector3;
  }

  public override void OnReset()
  {
    base.OnReset();
    this._droneUnit = (AlliedUnit) null;
    this._speed = 0.0f;
  }
}
