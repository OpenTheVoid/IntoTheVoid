// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Multiplayer.NetworkedAIAgent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using Pathfinding;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Battle.Multiplayer;

public class NetworkedAIAgent
{
  public BeUnit unit;
  public int NetworkedId;
  public IAstarAI astarAI;
  private AnimatorMonitor animatorMonitor;
  private Vector3 lastValidPosition = Vector3.zero;
  private bool hasLastValidPosition;
  private static Vector3 InvalidPos = new Vector3(-10000f, -10000f, -10000f);
  private Vector3 dest = NetworkedAIAgent.InvalidPos;
  private float maxSpeed = 1f;
  private float maxSpeedFactor = 1f;
  private Vector3 netRotation = Vector3.zero;
  private Vector3 netPosition = Vector3.zero;
  private Vector3 lastRealPos = Vector3.zero;
  private bool destDirty;
  private bool destRotationDirty;
  private bool positionDirty;
  private float lastSetTime;
  private const float TeleportDistance = 5f;
  private const float MinMoveDistance = 0.1f;
  private const float InterpolationSpeed = 10f;
  private const float PositionErrorThreshold = 0.2f;
  private int willStopFrame = int.MaxValue;
  private Camera _mainCamera;
  private const float _checkCameraInterval = 0.5f;
  private float _lastCameraCheckTime;

  public NetworkedAIAgent(int NetworkedId, BeUnit unit, AnimatorMonitor animatorMonitor)
  {
    this.NetworkedId = NetworkedId;
    this.unit = unit;
    if (unit != null && (Object) unit.beObject != (Object) null)
      this.astarAI = unit.beObject.GetComponent<IAstarAI>();
    this.animatorMonitor = animatorMonitor;
  }

  private static bool IsInvalidVector(Vector3 value)
  {
    return value.IsNaN() || float.IsInfinity(value.x) || float.IsInfinity(value.y) || float.IsInfinity(value.z);
  }

  private bool TryEnsureValidPosition(out Vector3 position)
  {
    position = Vector3.zero;
    if (this.unit == null || (Object) this.unit.beObject == (Object) null)
      return false;
    position = this.unit.beObject.transform.position;
    if (NetworkedAIAgent.IsInvalidVector(position))
    {
      Vector3 vector3 = this.hasLastValidPosition ? this.lastValidPosition : this.netPosition;
      if (NetworkedAIAgent.IsInvalidVector(vector3))
        return false;
      this.unit.beObject.transform.position = vector3;
      if (this.astarAI != null)
        this.astarAI.Teleport(vector3, true);
      position = vector3;
    }
    this.lastValidPosition = position;
    this.hasLastValidPosition = true;
    return true;
  }

  private bool IsInPlayerView()
  {
    if (this.unit == null || (Object) this.unit.beObject == (Object) null || (Object) this.unit.beObject.transform == (Object) null)
      return false;
    if ((Object) this._mainCamera == (Object) null || (double) Time.time - (double) this._lastCameraCheckTime > 0.5)
    {
      this._mainCamera = Camera.main;
      this._lastCameraCheckTime = Time.time;
      if ((Object) this._mainCamera == (Object) null)
        return false;
    }
    Vector3 viewportPoint = this._mainCamera.WorldToViewportPoint(this.unit.beObject.transform.position);
    return (double) viewportPoint.x >= 0.0 && (double) viewportPoint.x <= 1.0 && (double) viewportPoint.y >= 0.0 && (double) viewportPoint.y <= 1.0 && (double) viewportPoint.z > 0.0;
  }

  public void UpdateRotation()
  {
    if (RoomManagerDemo.IsAiOnThisMachine(this.NetworkedId))
    {
      this.netRotation = Vector3.zero;
    }
    else
    {
      if (this.netRotation == Vector3.zero)
        return;
      if (NetworkedAIAgent.IsInvalidVector(this.netRotation))
      {
        this.netRotation = Vector3.zero;
        this.destRotationDirty = false;
      }
      else
      {
        if (this.unit == null || this.unit.Invalid())
          return;
        this.destRotationDirty = false;
        if (this.astarAI is AIPath astarAi2)
          ((AIBase) astarAi2).enableRotation = false;
        else if (this.astarAI is RichAI astarAi1)
          astarAi1.enableRotation = false;
        Transform transform = this.unit.beObject.transform;
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0.0f, this.netRotation.y, 0.0f), Time.deltaTime * 10f);
      }
    }
  }

  public void OnReceiveCurNetPos(Vector3 pos)
  {
    if (NetworkedAIAgent.IsInvalidVector(pos))
      return;
    this.netPosition = pos;
    this.positionDirty = true;
  }

  public void UpdatePosition()
  {
    Vector3 position;
    if (!this.positionDirty || this.unit == null || this.unit.Invalid() || (Object) this.unit.beObject == (Object) null || NetworkedAIAgent.IsInvalidVector(this.netPosition) || !this.TryEnsureValidPosition(out position))
      return;
    if (this.astarAI is AIPath astarAi2)
      ((AIBase) astarAi2).canMove = false;
    else if (this.astarAI is RichAI astarAi1)
      astarAi1.canMove = false;
    float num = Vector3.Distance(position, this.netPosition);
    if ((double) num > 5.0)
    {
      this.unit.beObject.transform.position = this.netPosition;
      this.lastValidPosition = this.netPosition;
      this.hasLastValidPosition = true;
      if (this.astarAI == null)
        return;
      this.astarAI.Teleport(this.netPosition, true);
    }
    else if ((double) num > 0.20000000298023224)
    {
      if (!this.IsInPlayerView())
      {
        this.unit.beObject.transform.position = this.netPosition;
        if (this.astarAI == null)
          return;
        this.astarAI.Teleport(this.netPosition, true);
      }
      else
      {
        Vector3 vector3 = Vector3.Lerp(position, this.netPosition, Time.deltaTime * 10f);
        this.unit.beObject.transform.position = vector3;
        this.lastValidPosition = vector3;
        this.hasLastValidPosition = true;
        this.maxSpeedFactor = Mathf.Lerp(1f, 1.5f, num / 5f);
      }
    }
    else
      this.maxSpeedFactor = 1f;
  }

  public void UpdateDest()
  {
    if (RoomManagerDemo.IsAiOnThisMachine(this.NetworkedId))
    {
      this.dest = NetworkedAIAgent.InvalidPos;
    }
    else
    {
      Vector3 position;
      if (this.dest == NetworkedAIAgent.InvalidPos || NetworkedAIAgent.IsInvalidVector(this.dest) || this.astarAI == null || this.unit == null || this.unit.Invalid() || (Object) this.unit.beObject == (Object) null || !this.TryEnsureValidPosition(out position))
        return;
      Vector3 a = this.astarAI.position;
      if (NetworkedAIAgent.IsInvalidVector(a))
      {
        a = position;
        this.astarAI.Teleport(a, true);
      }
      if ((double) Vector3.Distance(a, this.dest) < 0.10000000149011612)
        return;
      if (!this.destDirty)
      {
        this.UpdateMovementSpeed();
      }
      else
      {
        this.destDirty = false;
        this.UpdateMovementSpeed();
        this.lastSetTime = Time.time;
      }
    }
  }

  private void HandleStopMovement()
  {
    if (this.willStopFrame != int.MaxValue)
      return;
    this.willStopFrame = 5;
    --this.willStopFrame;
    if (this.willStopFrame > 0)
      return;
    this.willStopFrame = int.MaxValue;
    if (!((Object) this.animatorMonitor != (Object) null))
      return;
    this.animatorMonitor.SetMovingParameter(false);
    this.animatorMonitor.SetInRunning(false);
    this.animatorMonitor.SetForwardMovementParameter(0.0f);
    this.animatorMonitor.SetHorizontalMovementParameter(0.0f);
  }

  private void UpdateMovementSpeed()
  {
    Vector3 position;
    if (this.astarAI == null || this.unit == null || (Object) this.unit.beObject == (Object) null || NetworkedAIAgent.IsInvalidVector(this.dest) || !this.TryEnsureValidPosition(out position))
      return;
    Transform transform = this.unit.beObject.transform;
    float num = this.maxSpeedFactor * Mathf.Lerp(1f, 0.7f, Mathf.Clamp(Vector3.Angle((this.dest - position) with
    {
      y = 0.0f
    }, transform.forward), 0.0f, 90f) / 90f);
    this.astarAI.maxSpeed = this.maxSpeed * num;
    this.unit.SetAttrValue(AttributeType.RunScale, Mathf.Lerp(0.8f, 1f, Mathf.Clamp01(num - 1f)));
  }

  public void UpdateAnimation()
  {
    if ((Object) this.animatorMonitor == (Object) null || this.unit == null || (Object) this.unit.beObject == (Object) null)
      return;
    Vector3 position = this.unit.beObject.transform.position;
    if (this.lastRealPos == Vector3.zero)
      this.lastRealPos = position;
    Vector3 vector3_1 = position - this.lastRealPos;
    float deltaTime = Time.deltaTime;
    this.lastRealPos = position;
    if ((double) deltaTime <= 9.9999997473787516E-05)
      return;
    Vector3 vector3_2 = vector3_1 / deltaTime;
    if ((double) vector3_2.magnitude < 0.10000000149011612)
    {
      this.animatorMonitor.SetMovingParameter(false);
      this.animatorMonitor.SetInRunning(false);
      this.animatorMonitor.SetForwardMovementParameter(0.0f);
      this.animatorMonitor.SetHorizontalMovementParameter(0.0f);
    }
    else
    {
      Vector3 normalized = this.unit.beObject.transform.InverseTransformDirection(vector3_2.normalized).WithY(0.0f).normalized;
      this.animatorMonitor.SetHorizontalMovementParameter(normalized.x, 1f, 0.2f);
      this.animatorMonitor.SetForwardMovementParameter(normalized.z, 1f, 0.2f);
      this.animatorMonitor.SetMovingParameter(true);
      this.animatorMonitor.SetInRunning(false);
    }
  }

  public void SetDestination(Vector3 dest, float maxSpeed)
  {
    if (NetworkedAIAgent.IsInvalidVector(dest))
      return;
    this.dest = dest;
    this.destDirty = true;
    if ((double) maxSpeed <= 0.0 || float.IsNaN(maxSpeed))
      return;
    this.maxSpeed = maxSpeed;
  }

  public void SetDestRotation(Vector3 rotation)
  {
    if (NetworkedAIAgent.IsInvalidVector(rotation))
      return;
    this.netRotation = rotation;
    this.destRotationDirty = true;
  }
}
