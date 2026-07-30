// Decompiled with JetBrains decompiler
// Type: ObjectLocalAxisMover
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;

#nullable disable
public class ObjectLocalAxisMover : MonoBehaviour
{
  [Header("移动设置")]
  [Tooltip("移动轴向")]
  public ObjectLocalAxisMover.MoveAxis moveAxis;
  [Tooltip("移动距离")]
  public float moveDistance = 5f;
  [Tooltip("移动速度")]
  public float moveSpeed = 2f;
  [Header("运动模式")]
  [Tooltip("运动模式：重置模式或往返模式")]
  public ObjectLocalAxisMover.MovementMode movementMode = ObjectLocalAxisMover.MovementMode.PingPong;
  [Header("控制设置")]
  [Tooltip("是否自动开始移动")]
  public bool autoStart;
  [Tooltip("到达目标位置后的等待时间（秒）")]
  public float waitTime;
  [Tooltip("偏移位置")]
  public Vector3 posOffset;
  private Vector3 relativeStartPosition;
  private Vector3 relativeOffset;
  private bool isMoving;
  private bool movingToTarget = true;
  private Coroutine moveCoroutine;

  private void OnEnable()
  {
    this.relativeStartPosition = this.transform.localPosition + this.posOffset;
    this.CalculateRelativeOffset();
    if (!this.autoStart)
      return;
    this.StartMovement();
  }

  private void OnDisable() => this.ResetToStartPosition();

  private void OnDestroy() => this.ResetToStartPosition();

  private void CalculateRelativeOffset()
  {
    Vector3 direction = Vector3.zero;
    switch (this.moveAxis)
    {
      case ObjectLocalAxisMover.MoveAxis.X:
        direction = Vector3.right;
        break;
      case ObjectLocalAxisMover.MoveAxis.NegativeX:
        direction = Vector3.left;
        break;
      case ObjectLocalAxisMover.MoveAxis.Y:
        direction = Vector3.up;
        break;
      case ObjectLocalAxisMover.MoveAxis.NegativeY:
        direction = Vector3.down;
        break;
      case ObjectLocalAxisMover.MoveAxis.Z:
        direction = Vector3.forward;
        break;
      case ObjectLocalAxisMover.MoveAxis.NegativeZ:
        direction = Vector3.back;
        break;
    }
    Vector3 vector = this.transform.TransformDirection(direction) * this.moveDistance;
    this.relativeOffset = (bool) (Object) this.transform.parent ? this.transform.parent.InverseTransformVector(vector) : vector;
  }

  public void StartMovement()
  {
    if (this.isMoving)
      return;
    this.moveCoroutine = this.StartCoroutine(this.MoveCoroutine());
  }

  public void StopMovement()
  {
    if (this.moveCoroutine != null)
    {
      this.StopCoroutine(this.moveCoroutine);
      this.moveCoroutine = (Coroutine) null;
    }
    this.isMoving = false;
  }

  public void ResetToStartPosition()
  {
    this.StopMovement();
    this.transform.localPosition = this.relativeStartPosition;
    this.movingToTarget = true;
  }

  private IEnumerator MoveCoroutine()
  {
    ObjectLocalAxisMover objectLocalAxisMover = this;
    objectLocalAxisMover.isMoving = true;
    while (objectLocalAxisMover.isMoving)
    {
      objectLocalAxisMover.CalculateRelativeOffset();
      Vector3 currentTargetLocal = objectLocalAxisMover.movingToTarget ? objectLocalAxisMover.relativeStartPosition + objectLocalAxisMover.relativeOffset : objectLocalAxisMover.relativeStartPosition;
      Vector3 startPosLocal = objectLocalAxisMover.transform.localPosition;
      float journey = 0.0f;
      float distance = Vector3.Distance(startPosLocal, currentTargetLocal);
      while ((double) journey <= (double) distance && objectLocalAxisMover.isMoving)
      {
        journey += objectLocalAxisMover.moveSpeed * Time.deltaTime;
        float t = journey / distance;
        objectLocalAxisMover.transform.localPosition = Vector3.Lerp(startPosLocal, currentTargetLocal, t);
        yield return (object) null;
      }
      if (objectLocalAxisMover.isMoving)
      {
        objectLocalAxisMover.transform.localPosition = currentTargetLocal;
        if ((double) objectLocalAxisMover.waitTime > 0.0)
          yield return (object) new WaitForSeconds(objectLocalAxisMover.waitTime);
        if (objectLocalAxisMover.movementMode == ObjectLocalAxisMover.MovementMode.Reset)
        {
          if (objectLocalAxisMover.movingToTarget)
          {
            objectLocalAxisMover.transform.localPosition = objectLocalAxisMover.relativeStartPosition;
            objectLocalAxisMover.movingToTarget = true;
          }
        }
        else
          objectLocalAxisMover.movingToTarget = !objectLocalAxisMover.movingToTarget;
      }
      currentTargetLocal = new Vector3();
      startPosLocal = new Vector3();
    }
  }

  public void UpdateMoveParameters(ObjectLocalAxisMover.MoveAxis axis, float distance, float speed)
  {
    int num = this.isMoving ? 1 : 0;
    if (num != 0)
      this.StopMovement();
    this.moveAxis = axis;
    this.moveDistance = distance;
    this.moveSpeed = speed;
    this.relativeStartPosition = this.transform.localPosition;
    this.CalculateRelativeOffset();
    this.movingToTarget = true;
    if (num == 0)
      return;
    this.StartMovement();
  }

  public void SetMovementMode(ObjectLocalAxisMover.MovementMode mode)
  {
    this.movementMode = mode;
    if (mode != ObjectLocalAxisMover.MovementMode.Reset || this.movingToTarget)
      return;
    this.movingToTarget = true;
  }

  private void OnDrawGizmosSelected()
  {
    Vector3 position1 = Application.isPlaying ? this.relativeStartPosition : this.transform.localPosition;
    Vector3 direction = Vector3.zero;
    switch (this.moveAxis)
    {
      case ObjectLocalAxisMover.MoveAxis.X:
        direction = Vector3.right;
        break;
      case ObjectLocalAxisMover.MoveAxis.NegativeX:
        direction = Vector3.left;
        break;
      case ObjectLocalAxisMover.MoveAxis.Y:
        direction = Vector3.up;
        break;
      case ObjectLocalAxisMover.MoveAxis.NegativeY:
        direction = Vector3.down;
        break;
      case ObjectLocalAxisMover.MoveAxis.Z:
        direction = Vector3.forward;
        break;
      case ObjectLocalAxisMover.MoveAxis.NegativeZ:
        direction = Vector3.back;
        break;
    }
    Vector3 vector = this.transform.TransformDirection(direction) * this.moveDistance;
    Vector3 vector3_1 = (bool) (Object) this.transform.parent ? this.transform.parent.InverseTransformVector(vector) : vector;
    Vector3 position2 = position1 + vector3_1;
    Vector3 vector3_2 = (bool) (Object) this.transform.parent ? this.transform.parent.TransformPoint(position1) : position1;
    Vector3 vector3_3 = (bool) (Object) this.transform.parent ? this.transform.parent.TransformPoint(position2) : position2;
    Gizmos.color = Color.green;
    Gizmos.DrawWireSphere(vector3_2, 0.2f);
    Gizmos.color = Color.red;
    Gizmos.DrawWireSphere(vector3_3, 0.2f);
    Gizmos.color = Color.yellow;
    Gizmos.DrawLine(vector3_2, vector3_3);
    Vector3 normalized = (vector3_3 - vector3_2).normalized;
    if (!(normalized != Vector3.zero))
      return;
    Vector3 vector3_4 = Vector3.Cross(normalized, Vector3.up);
    if (vector3_4 == Vector3.zero)
      vector3_4 = Vector3.Cross(normalized, Vector3.right);
    Vector3 to1 = vector3_3 - normalized * 0.3f + vector3_4 * 0.1f;
    Vector3 to2 = vector3_3 - normalized * 0.3f - vector3_4 * 0.1f;
    Gizmos.DrawLine(vector3_3, to1);
    Gizmos.DrawLine(vector3_3, to2);
  }

  public enum MoveAxis
  {
    X,
    NegativeX,
    Y,
    NegativeY,
    Z,
    NegativeZ,
  }

  public enum MovementMode
  {
    Reset,
    PingPong,
  }
}
