// Decompiled with JetBrains decompiler
// Type: Pathfinding.RichAI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Pathfinding.Drawing;
using Pathfinding.RVO;
using Pathfinding.Util;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Pathfinding;

[AddComponentMenu("Pathfinding/AI/RichAI (3D, for navmesh)")]
[UniqueComponent(tag = "ai")]
public class RichAI : AIBase, IAstarAI
{
  public Action onDisableEvent;
  public bool lockMeshY;
  private static readonly Dictionary<int, List<RichAI>> s_UpdateGroups = new Dictionary<int, List<RichAI>>();
  private static int s_CurrentFrame = 0;
  private int _updateGroup;
  private float _lastPathUpdateTime;
  private float _cachedDistanceToTarget = float.MaxValue;
  private float _lastDistanceUpdateTime;
  private const float LOD_CLOSE = 15f;
  private const float LOD_MEDIUM = 30f;
  private const float LOD_FAR = 50f;
  private const float LOD_VERY_FAR = 100f;
  private RichAI.CachedCalculations _cache;
  private float reachSpecialNodeDis = 2f;
  private float NearlinkRotSped = 1000f;
  public float acceleration = 5f;
  public float rotationSpeed = 360f;
  public float slowdownTime = 0.5f;
  public float wallForce = 3f;
  public float wallDist = 1f;
  public bool funnelSimplification;
  public bool slowWhenNotFacingTarget = true;
  public bool preventMovingBackwards;
  private int _assignedUpdateFrame;
  public Func<RichSpecial, IEnumerator> onTraverseOffMeshLink;
  protected readonly RichPath richPath = new RichPath();
  protected bool delayUpdatePath;
  protected bool lastCorner;
  private Vector2 rotationFilterState;
  private Vector2 rotationFilterState2;
  protected float distanceToSteeringTarget = float.PositiveInfinity;
  protected readonly List<Vector3> nextCorners = new List<Vector3>();
  protected readonly List<Vector3> wallBuffer = new List<Vector3>();
  private static int s_UpdateOffset = 0;
  private int _updateIndex;
  private float _pathUpdateTimer;
  private float _pathUpdateInterval = 0.5f;
  private float _distanceToPlayer = float.MaxValue;
  private const float DISTANCE_UPDATE_INTERVAL = 0.5f;
  private float _lastDistanceCheck;
  private const float CLOSE_DISTANCE = 10f;
  private const float MEDIUM_DISTANCE = 20f;
  private const float FAR_DISTANCE = 40f;
  protected static readonly Color GizmoColorPath = new Color(0.03137255f, 0.305882365f, 0.7607843f);
  private bool _hasInitialized;
  private Quaternion _lastTargetRotation = Quaternion.identity;
  private float _rotationChangeThreshold = 5f;
  private static Vector3 FORWRAD_ROT = new Vector3(0.0f, 0.0f, 1f / 1000f);

  public void ForceClearPath() => ClearPath();

  private bool ProcessPrepareLinkSpecial(Vector3 curPos)
  {
    if (!this.richPath.CompletedAllParts)
    {
      RichPathPart nextPart = this.richPath.GetNextPart();
      if (nextPart is RichSpecial)
      {
        this.ProcessLinkSpecialDistance();
        if ((double) ((nextPart as RichSpecial).first.position - curPos).magnitude <= (double) this.reachSpecialNodeDis)
          return true;
      }
    }
    return false;
  }

  private bool ProcessLinkSpecialDistance()
  {
    if (!this.richPath.CompletedAllParts && !this.inLinkSpecial)
    {
      this.inLinkSpecial = true;
      this.linkBeforeDistance = this.endReachedDistance;
      this.endReachedDistance = 2f;
    }
    return false;
  }

  public int PerFrame { get; set; } = 3;

  protected virtual void Start()
  {
    base.Start();
    this._assignedUpdateFrame = LoadBalancer.AssignUpdateFrame(((UnityEngine.Object) this).GetInstanceID());
  }

  private void OnDestroy()
  {
    LoadBalancer.UnregisterInstance(((UnityEngine.Object) this).GetInstanceID(), this._assignedUpdateFrame);
  }

  protected virtual void OnEnable()
  {
    base.OnEnable();
    this._updateGroup = UnityEngine.Random.Range(0, 4);
    if (!RichAI.s_UpdateGroups.ContainsKey(this._updateGroup))
      RichAI.s_UpdateGroups[this._updateGroup] = new List<RichAI>();
    RichAI.s_UpdateGroups[this._updateGroup].Add(this);
  }

  public bool traversingOffMeshLink { get; protected set; }

  public float remainingDistance
  {
    get
    {
      return this.distanceToSteeringTarget + Vector3.Distance(this.steeringTarget, this.richPath.Endpoint);
    }
  }

  public bool reachedEndOfPath
  {
    get
    {
      return this.approachingPathEndpoint && (double) this.distanceToSteeringTarget < (double) this.endReachedDistance;
    }
  }

  public override bool reachedDestination
  {
    get
    {
      if (!this.reachedEndOfPath || (double) this.distanceToSteeringTarget + (double) (this.movementPlane).ToPlane(this.steeringTarget - this.richPath.Endpoint).magnitude + (double) (this.movementPlane).ToPlane(this.destination - this.richPath.Endpoint).magnitude > (double) this.endReachedDistance)
        return false;
      if (this.orientation != (OrientationMode)1)
      {
        float num1;
        (this.movementPlane).ToPlane(this.destination - this.position, out num1);
        float num2 = this.tr.localScale.y * this.height;
        if ((double) num1 > (double) num2 || (double) num1 < -(double) num2 * 0.5)
          return false;
      }
      return true;
    }
  }

  public bool hasPath => this.richPath.GetCurrentPart() != null;

  public bool pathPending => this.waitingForPathCalculation || this.delayUpdatePath;

  public Vector3 steeringTarget { get; protected set; }

  float IAstarAI.radius
  {
    get => this.radius;
    set => this.radius = value;
  }

  float IAstarAI.height
  {
    get => this.height;
    set => this.height = value;
  }

  float IAstarAI.maxSpeed
  {
    get => this.maxSpeed;
    set => this.maxSpeed = value;
  }

  bool IAstarAI.canSearch
  {
    get => this.canSearch;
    set => this.canSearch = value;
  }

  bool IAstarAI.canMove
  {
    get => this.canMove;
    set => this.canMove = value;
  }

  NativeMovementPlane IAstarAI.movementPlane => new NativeMovementPlane(this.movementPlane);

  public bool approachingPartEndpoint => this.lastCorner && this.nextCorners.Count == 1;

  public bool approachingPathEndpoint => this.approachingPartEndpoint && this.richPath.IsLastPart;

  public override Vector3 endOfPath
  {
    get
    {
      if (this.hasPath)
        return this.richPath.Endpoint;
      // return float.IsFinite(this.destination.x) ? this.destination : this.position;
      return (!float.IsInfinity(this.destination.x)) ? this.destination : this.position;
    }
  }

  public virtual Quaternion rotation
  {
    get => base.rotation;
    set
    {
      base.rotation = value;
      this.rotationFilterState = Vector2.zero;
      this.rotationFilterState2 = Vector2.zero;
    }
  }

  public virtual void Teleport(Vector3 newPosition, bool clearPath = true)
  {
    base.Teleport(this.ClampPositionToGraph(newPosition), clearPath);
  }

  protected virtual Vector3 ClampPositionToGraph(Vector3 newPosition)
  {
    NNInfo nnInfo = (UnityEngine.Object) AstarPath.active != (UnityEngine.Object) null ? AstarPath.active.GetNearest(newPosition) : new NNInfo();
    float num;
    (this.movementPlane).ToPlane(newPosition, out num);
    return (this.movementPlane).ToWorld((this.movementPlane).ToPlane(nnInfo.node != null ? nnInfo.position : newPosition), num);
  }

  protected virtual void OnDisable()
  {
    base.OnDisable();
    this.traversingOffMeshLink = false;
    ((MonoBehaviour) this).StopAllCoroutines();
    Action onDisableEvent = this.onDisableEvent;
    if (onDisableEvent != null)
      onDisableEvent();
    this.rotationFilterState = Vector2.zero;
    this.rotationFilterState2 = Vector2.zero;
    this._hasInitialized = false;
    if (!RichAI.s_UpdateGroups.ContainsKey(this._updateGroup))
      return;
    RichAI.s_UpdateGroups[this._updateGroup].Remove(this);
  }

  protected virtual bool shouldRecalculatePath
  {
    get => base.shouldRecalculatePath && !this.traversingOffMeshLink;
  }

  private float GetCachedDistanceToTarget()
  {
    float time = Time.time;
    float lodCacheTime = this.GetLODCacheTime();
    if (this._cache.isValid && (double) time - (double) this._cache.cacheTime < (double) lodCacheTime && (double) Vector3.SqrMagnitude(this.position - this._cache.lastPosition) < 0.25)
      return this._cache.lastDistance;
    this._cache.lastPosition = this.position;
    this._cache.lastTarget = this.destination;
    this._cache.lastDistance = Vector3.Distance(this.position, this.destination);
    this._cache.cacheTime = time;
    this._cache.isValid = true;
    return this._cache.lastDistance;
  }

  private float GetLODCacheTime()
  {
    float distanceToTarget = this._cachedDistanceToTarget;
    if ((double) distanceToTarget < 15.0)
      return 0.1f;
    if ((double) distanceToTarget < 30.0)
      return 0.2f;
    return (double) distanceToTarget < 50.0 ? 0.5f : 1f;
  }

  public virtual void SearchPath()
  {
    if (this.traversingOffMeshLink)
    {
      this.delayUpdatePath = true;
    }
    else
    {
      float time = Time.time;
      float distanceToTarget = this.GetCachedDistanceToTarget();
      float num = (double) distanceToTarget >= 15.0 ? ((double) distanceToTarget >= 30.0 ? ((double) distanceToTarget >= 50.0 ? 2f : 1f) : 0.5f) : 0.2f;
      if ((double) time - (double) this._lastPathUpdateTime < (double) num)
        return;
      this._lastPathUpdateTime = time;
      base.SearchPath();
    }
  }

  public void SearchPathIgnoreInterval()
  {
    if (this.traversingOffMeshLink)
      this.delayUpdatePath = true;
    else
      base.SearchPath();
  }

  protected override void OnPathComplete(Path p)
  {
    this.waitingForPathCalculation = false;
    p.Claim((object) this);
    if (p.error)
    {
      p.Release((object) this, false);
    }
    else
    {
      if (this.traversingOffMeshLink)
      {
        this.delayUpdatePath = true;
      }
      else
      {
        if (p is ABPath abPath && !abPath.endPointKnownBeforeCalculation)
          this.destination = abPath.originalEndPoint;
        this.richPath.Initialize(this.seeker, p, true, this.funnelSimplification);
        if (this.richPath.GetCurrentPart() is RichFunnel currentPart)
        {
          if (this.updatePosition)
            this.simulatedPosition = this.tr.position;
          Vector2 plane = (this.movementPlane).ToPlane(this.UpdateTarget(currentPart));
          this.steeringTarget = this.nextCorners[0];
          this.distanceToSteeringTarget = ((this.movementPlane).ToPlane(this.steeringTarget) - plane).magnitude;
          if (this.lastCorner && this.nextCorners.Count == 1 && (double) this.distanceToSteeringTarget <= (double) this.endReachedDistance)
            this.NextPart();
        }
      }
      p.Release((object) this, false);
    }
  }

  protected override void ClearPath()
  {
    this.CancelCurrentPathRequest();
    this.richPath.Clear();
    this.lastCorner = false;
    this.delayUpdatePath = false;
    this.distanceToSteeringTarget = float.PositiveInfinity;
  }

  protected void NextPart()
  {
    if (this.richPath.CompletedAllParts)
      return;
    if (!this.richPath.IsLastPart)
      this.lastCorner = false;
    this.richPath.NextPart();
    if (!this.richPath.CompletedAllParts)
      return;
    this.OnTargetReached();
  }

  public void GetRemainingPath(List<Vector3> buffer, out bool stale)
  {
    this.richPath.GetRemainingPath(buffer, (List<PathPartWithLinkInfo>) null, this.simulatedPosition, out stale);
  }

  public void GetRemainingPath(
    List<Vector3> buffer,
    List<PathPartWithLinkInfo> partsBuffer,
    out bool stale)
  {
    this.richPath.GetRemainingPath(buffer, partsBuffer, this.simulatedPosition, out stale);
  }

  protected virtual void OnTargetReached()
  {
  }

  protected virtual Vector3 UpdateTarget(RichFunnel fn)
  {
    this.nextCorners.Clear();
    bool flag;
    Vector3 vector3 = fn.Update(this.simulatedPosition, this.nextCorners, 2, out this.lastCorner, out flag);
    if (!flag || this.waitingForPathCalculation || !this.canSearch)
      return vector3;
    base.SearchPath();
    return vector3;
  }

  protected override void MovementUpdateInternal(
    float deltaTime,
    out Vector3 nextPosition,
    out Quaternion nextRotation)
  {
    if (this.updatePosition)
      this.simulatedPosition = this.tr.position;
    if (this.updateRotation)
      this.simulatedRotation = this.tr.rotation;
    else if ((double) Quaternion.Angle(this.simulatedRotation, this.tr.rotation) > 0.10000000149011612)
    {
      this.simulatedRotation = this.tr.rotation;
      this.rotationFilterState = Vector2.zero;
      this.rotationFilterState2 = Vector2.zero;
    }
    RichPathPart currentPart = this.richPath.GetCurrentPart();
    if (currentPart is RichSpecial)
    {
      if (!this.traversingOffMeshLink && !this.richPath.CompletedAllParts)
        ((MonoBehaviour) this).StartCoroutine(this.TraverseSpecial(currentPart as RichSpecial));
      nextPosition = this.steeringTarget = this.simulatedPosition;
      nextRotation = base.rotation;
    }
    else
    {
      RichFunnel fn = currentPart as RichFunnel;
      bool flag = this.isStopped || reachedDestination && this.whenCloseToDestination == 0;
      if ((UnityEngine.Object) this.rvoController != (UnityEngine.Object) null)
        (this.rvoDensityBehavior).Update(((Behaviour) this.rvoController).enabled, reachedDestination, ref flag, ref this.rvoController.priorityMultiplier, ref this.rvoController.flowFollowingStrength, this.simulatedPosition);
      if (fn != null && !flag)
      {
        this.TraverseFunnel(fn, deltaTime, out nextPosition, out nextRotation);
      }
      else
      {
        this.velocity2D = this.velocity2D - Vector2.ClampMagnitude(this.velocity2D, this.acceleration * deltaTime);
        this.FinalMovement(this.simulatedPosition, deltaTime, float.PositiveInfinity, 1f, out nextPosition, out nextRotation);
        if (fn != null && !this.isStopped)
          return;
        this.steeringTarget = this.simulatedPosition;
      }
    }
  }

  private void TraverseFunnel(
    RichFunnel fn,
    float deltaTime,
    out Vector3 nextPosition,
    out Quaternion nextRotation)
  {
    Vector3 position3D = this.UpdateTarget(fn);
    float elevation;
    Vector2 plane1 = (this.movementPlane).ToPlane(position3D, out elevation);
    if ((Time.frameCount + this._assignedUpdateFrame) % 5 == 0 && (double) this.wallForce > 0.0 && (double) this.wallDist > 0.0)
    {
      this.wallBuffer.Clear();
      fn.FindWalls(this.wallBuffer, this.wallDist);
    }
    this.steeringTarget = this.nextCorners[0];
    Vector2 plane2 = (this.movementPlane).ToPlane(this.steeringTarget);
    Vector2 vector2_1 = plane2 - plane1;
    Vector2 directionToTarget = VectorMath.Normalize(vector2_1, out this.distanceToSteeringTarget);
    Vector2 wallForce = this.CalculateWallForce(plane1, elevation, directionToTarget);
    Vector2 vector2_2;
    if (this.approachingPartEndpoint)
    {
      vector2_2 = (double) this.slowdownTime > 0.0 ? Vector2.zero : directionToTarget * this.maxSpeed;
      wallForce *= Math.Min(this.distanceToSteeringTarget / 0.5f, 1f);
      if ((double) this.distanceToSteeringTarget <= (double) this.endReachedDistance)
        this.NextPart();
    }
    else
      vector2_2 = ((this.nextCorners.Count > 1 ? (this.movementPlane).ToPlane(this.nextCorners[1]) : plane1 + 2f * vector2_1) - plane2).normalized * this.maxSpeed;
    Vector2 plane3 = (this.movementPlane).ToPlane((this.updateRotation ? this.simulatedRotation : this.tr.rotation) * (this.orientation == (OrientationMode)1 ? Vector3.up : Vector3.forward));
    this.velocity2D = this.velocity2D + (MovementUtilities.CalculateAccelerationToReachPoint(plane2 - plane1, vector2_2, this.velocity2D, this.acceleration, this.rotationSpeed, this.maxSpeed, plane3) + wallForce * this.wallForce) * deltaTime;
    float distanceToEndOfPath = this.distanceToSteeringTarget + Vector3.Distance(this.steeringTarget, fn.exactEnd);
    float speedLimitFactor = (double) distanceToEndOfPath < (double) this.maxSpeed * (double) this.slowdownTime ? Mathf.Sqrt(distanceToEndOfPath / (this.maxSpeed * this.slowdownTime)) : 1f;
    this.FinalMovement(position3D, deltaTime, distanceToEndOfPath, speedLimitFactor, out nextPosition, out nextRotation);
  }

  private void FinalMovement(
    Vector3 position3D,
    float deltaTime,
    float distanceToEndOfPath,
    float speedLimitFactor,
    out Vector3 nextPosition,
    out Quaternion nextRotation)
  {
    Vector2 plane = (this.movementPlane).ToPlane((this.updateRotation ? this.simulatedRotation : this.tr.rotation) * (this.orientation == (OrientationMode)1 ? Vector3.up : Vector3.forward));
    this.ApplyGravity(deltaTime);
    this.velocity2D = MovementUtilities.ClampVelocity(this.velocity2D, this.maxSpeed, speedLimitFactor, this.slowWhenNotFacingTarget && this.enableRotation, this.preventMovingBackwards, plane);
    bool flag1 = false;
    Vector2 vector2 = this.lastDeltaPosition = this.CalculateDeltaToMoveThisFrame(position3D, distanceToEndOfPath, deltaTime);
    Vector3 vector3 = position3D + (this.movementPlane).ToWorld(vector2, this.verticalVelocity * deltaTime);
    bool flag2;
    Vector3 navmesh = base.ClampToNavmesh(vector3, out flag2);
    if (flag2)
    {
      this.lastDeltaPosition = (this.movementPlane).ToPlane(navmesh - position3D);
      vector2 = this.lastDeltaPosition;
    }
    if ((UnityEngine.Object) this.rvoController != (UnityEngine.Object) null && ((Behaviour) this.rvoController).enabled)
    {
      this.rvoController.SetTarget(position3D + (this.movementPlane).ToWorld(Vector2.ClampMagnitude(this.velocity2D, distanceToEndOfPath), 0.0f), this.velocity2D.magnitude, this.maxSpeed, endOfPath);
      flag1 = this.rvoController.AvoidingAnyAgents;
    }
    if (this.enableRotation)
    {
      float num1 = (float) ((double) this.radius * (double) this.tr.localScale.x * 0.20000000298023224);
      float num2 = MovementUtilities.FilterRotationDirection(ref this.rotationFilterState, ref this.rotationFilterState2, vector2, num1, deltaTime, flag1);
      float num3 = this.ProcessPrepareLinkSpecial(position3D) ? this.NearlinkRotSped : this.rotationSpeed;
      nextRotation = this.SimulateRotationTowards(this.rotationFilterState, num3 * deltaTime * num2, num3 * deltaTime);
    }
    else
      nextRotation = this.simulatedRotation;
    nextPosition = flag2 ? navmesh : vector3;
  }

  protected virtual Vector3 ClampToNavmesh(Vector3 position, out bool positionChanged)
  {
    positionChanged = false;
    if (this.richPath != null && this.richPath.GetCurrentPart() is RichFunnel currentPart)
    {
      if (this.IsFunnelValid(currentPart))
      {
        Vector3 navmesh = currentPart.ClampToNavmesh(position);
        if (this.lockMeshY && currentPart.CurrentNode != null)
        {
          position = ((GraphNode) currentPart.CurrentNode).ClosestPointOnNode(position);
          positionChanged = true;
          return position;
        }
        if ((UnityEngine.Object) this.rvoController != (UnityEngine.Object) null && ((Behaviour) this.rvoController).enabled)
          this.rvoController.SetObstacleQuery((GraphNode) currentPart.CurrentNode);
        Vector2 plane = (this.movementPlane).ToPlane(navmesh - position);
        float sqrMagnitude = plane.sqrMagnitude;
        if ((double) sqrMagnitude > 1.0000001111620804E-06)
        {
          this.velocity2D = this.velocity2D - plane * Vector2.Dot(plane, this.velocity2D) / sqrMagnitude;
          positionChanged = true;
          return position + (this.movementPlane).ToWorld(plane, 0.0f);
        }
      }
      else
      {
        Debug.LogWarning((object) "Funnel is invalid, using original position");
        return position;
      }
    }
    positionChanged = false;
    return position;
  }

  private bool IsFunnelValid(RichFunnel funnel)
  {
    if (funnel == null)
      return false;
    try
    {
      TriangleMeshNode currentNode = funnel.CurrentNode;
      return true;
    }
    catch (IndexOutOfRangeException ex)
    {
      Debug.LogWarning((object) "Funnel CurrentNode access failed: Index out of range");
      return false;
    }
    catch (NullReferenceException ex)
    {
      Debug.LogWarning((object) "Funnel CurrentNode access failed: Null reference");
      return false;
    }
    catch (Exception ex)
    {
      Debug.LogWarning((object) ("Funnel CurrentNode access failed: " + ex.Message));
      return false;
    }
  }

  private Vector2 CalculateWallForce(Vector2 position, float elevation, Vector2 directionToTarget)
  {
    if ((double) this.wallForce <= 0.0 || (double) this.wallDist <= 0.0)
      return Vector2.zero;
    float val1_1 = 0.0f;
    float val1_2 = 0.0f;
    if ((double) this._distanceToPlayer > 20.0 || (Time.frameCount + this._assignedUpdateFrame) % 3 != 0)
      return Vector2.zero;
    Vector3 world = (this.movementPlane).ToWorld(position, elevation);
    for (int index = 0; index < this.wallBuffer.Count; index += 2)
    {
      float sqrMagnitude = (VectorMath.ClosestPointOnSegment(this.wallBuffer[index], this.wallBuffer[index + 1], world) - world).sqrMagnitude;
      if ((double) sqrMagnitude <= (double) this.wallDist * (double) this.wallDist)
      {
        Vector2 normalized = (this.movementPlane).ToPlane(this.wallBuffer[index + 1] - this.wallBuffer[index]).normalized;
        float num1 = Vector2.Dot(directionToTarget, normalized);
        float num2 = 1f - Math.Max(0.0f, (float) (2.0 * ((double) sqrMagnitude / ((double) this.wallDist * (double) this.wallDist)) - 1.0));
        if ((double) num1 > 0.0)
          val1_2 = Math.Max(val1_2, num1 * num2);
        else
          val1_1 = Math.Max(val1_1, -num1 * num2);
      }
    }
    return new Vector2(directionToTarget.y, -directionToTarget.x) * (val1_2 - val1_1);
  }

  protected virtual IEnumerator TraverseSpecial(RichSpecial link)
  {
    RichAI richAi = this;
    richAi.traversingOffMeshLink = true;
    richAi.velocity2D = (Vector2) Vector3.zero;
    IEnumerator routine = richAi.onTraverseOffMeshLink != null ? richAi.onTraverseOffMeshLink(link) : richAi.TraverseOffMeshLinkFallback(link);
    yield return (object) ((MonoBehaviour) richAi).StartCoroutine(routine);
    richAi.traversingOffMeshLink = false;
    richAi.NextPart();
    if (richAi.delayUpdatePath)
    {
      richAi.delayUpdatePath = false;
      if (richAi.canSearch)
        ((AIBase) richAi).SearchPath();
    }
  }

  protected IEnumerator TraverseOffMeshLinkFallback(RichSpecial link)
  {
    RichAI richAi = this;
    float duration = (double) richAi.maxSpeed > 0.0 ? Vector3.Distance(link.second.position, link.first.position) / richAi.maxSpeed : 1f;
    float startTime = Time.time;
    while (true)
    {
      Vector3 vector3 = Vector3.Lerp(link.first.position, link.second.position, Mathf.InverseLerp(startTime, startTime + duration, Time.time));
      if (richAi.updatePosition)
        richAi.tr.position = vector3;
      else
        richAi.simulatedPosition = vector3;
      if ((double) Time.time < (double) startTime + (double) duration)
        yield return (object) null;
      else
        break;
    }
  }

  public virtual void DrawGizmos()
  {
    base.DrawGizmos();
    if (!((UnityEngine.Object) this.tr != (UnityEngine.Object) null))
      return;
    Vector3 vector3 = this.position;
    for (int index = 0; index < this.nextCorners.Count; ++index)
    {
      Draw.Line(vector3, this.nextCorners[index], RichAI.GizmoColorPath);
      vector3 = this.nextCorners[index];
    }
  }

  protected void MovementUpdateSimple(
    float deltaTime,
    out Vector3 nextPosition,
    out Quaternion nextRotation)
  {
    if (this.richPath == null || this.richPath.GetCurrentPart() == null)
    {
      nextPosition = this.simulatedPosition;
      nextRotation = this.simulatedRotation;
    }
    else
    {
      Vector3 vector3 = this.simulatedPosition + (this.movementPlane).ToWorld(this.velocity2D * deltaTime, 0.0f);
      bool flag;
      nextPosition = base.ClampToNavmesh(vector3, out flag);
      if (!flag && (double) this.verticalVelocity < 0.0)
      {
        float maxDistance = 2f * this.height;
        RaycastHit hitInfo;
        if (Physics.Raycast(nextPosition + Vector3.up * this.height * 0.5f, Vector3.down, out hitInfo, maxDistance, (int) this.groundMask))
          nextPosition.y = hitInfo.point.y;
      }
      else
        nextPosition.y += this.verticalVelocity * deltaTime;
      if (this.enableRotation && (double) this.velocity2D.sqrMagnitude > 1.0 / 1000.0)
      {
        Vector3 world = (this.movementPlane).ToWorld(this.velocity2D.normalized, 0.0f);
        if ((double) world.sqrMagnitude > 1.0 / 1000.0)
        {
          Quaternion b = this.orientation != (OrientationMode)1 ? Quaternion.LookRotation(world) : Quaternion.LookRotation(new Vector3(0.0f, 1f, 0.0f), world);
          float rotationSpeed = this.rotationSpeed;
          nextRotation = Quaternion.Slerp(this.simulatedRotation, b, rotationSpeed * deltaTime);
        }
        else
          nextRotation = this.simulatedRotation;
      }
      else
        nextRotation = this.simulatedRotation;
      if ((double) nextRotation.w == 0.0 && (double) nextRotation.x == 0.0 && (double) nextRotation.y == 0.0 && (double) nextRotation.z == 0.0)
        nextRotation = Quaternion.identity;
      else
        nextRotation.Normalize();
    }
  }

  protected virtual void OnUpdate(float dt)
  {
    if ((double) this.localTimeScale == 0.0)
      return;
    if (this.specialMove)
      base.OnUpdate(dt);
    else if (this.rootMotionMove)
    {
      if (this.canMove)
        return;
      Vector3 vector3;
      Quaternion quaternion;
      this.MovementUpdate(dt * this.localTimeScale, out vector3, out quaternion);
      this.FinalizeMovement(vector3, quaternion);
    }
    else if (this.flyMove)
    {
      Vector3 vector3_1 = new Vector3(this._targetPos.x, this._targetPos.y + this._offsetY, this._targetPos.z);
      Vector3 position = this.position;
      Vector3 forward = vector3_1 - position;
      float magnitude = forward.magnitude;
      if ((double) magnitude > 0.05000000074505806)
      {
        forward.Normalize();
        float a = this.maxSpeed * this.localTimeScale * Time.deltaTime;
        if ((double) magnitude < 2.0)
          a *= magnitude / 2f;
        float num = Mathf.Min(a, magnitude);
        Vector3 vector3_2 = position + forward * num;
        if (this.enableRotation && (double) num > 0.0099999997764825821)
          base.rotation = Quaternion.Slerp(base.rotation, Quaternion.LookRotation(forward), (float) ((double) this.rotationSpeed * (double) Time.deltaTime * 0.0099999997764825821));
        this.FinalizeMovement(vector3_2, base.rotation);
      }
      else
        this.FinalizeMovement(vector3_1, base.rotation);
      if (!this.enableRotation)
        return;
      if (forward == Vector3.zero)
        forward = RichAI.FORWRAD_ROT;
      Quaternion b = Quaternion.LookRotation(forward);
      if ((double) Quaternion.Angle(this._lastTargetRotation, b) > (double) this._rotationChangeThreshold)
      {
        float t = Mathf.Clamp((float) ((double) this.rotationSpeed * (double) Time.deltaTime * 0.019999999552965164), 0.005f, 0.1f);
        base.rotation = Quaternion.Slerp(base.rotation, b, t);
      }
      else
      {
        float t = Mathf.Clamp((float) ((double) this.rotationSpeed * (double) Time.deltaTime * 0.10000000149011612), 0.01f, 1f);
        base.rotation = Quaternion.Slerp(base.rotation, b, t);
      }
      this._lastTargetRotation = b;
    }
    else if (!this._hasInitialized)
    {
      this._updateIndex = RichAI.s_UpdateOffset++ % (this.PerFrame > 0 ? this.PerFrame : 1);
      if (!this.canMove)
        return;
      base.OnUpdate(dt);
      this._hasInitialized = true;
    }
    else if (!this.forceMove && this.PerFrame != 0 && !this.traversingOffMeshLink && Time.frameCount % this.PerFrame != this._updateIndex % this.PerFrame)
    {
      if (!this.canMove)
        return;
      Vector3 nextPosition;
      Quaternion nextRotation;
      this.MovementUpdateSimple(dt * this.localTimeScale, out nextPosition, out nextRotation);
      this.FinalizeMovement(nextPosition, nextRotation);
    }
    else
      base.OnUpdate(dt);
  }

  private struct CachedCalculations
  {
    public Vector3 lastPosition;
    public Vector3 lastTarget;
    public float lastDistance;
    public float cacheTime;
    public bool isValid;
  }
}
