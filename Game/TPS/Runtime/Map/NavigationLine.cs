// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.NavigationLine
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Pathfinding;
using Pathfinding.Util;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Map;

public class NavigationLine : MonoBehaviour
{
  public bool unwrap = true;
  private LineRenderer line;
  public float offset = 0.3f;
  public float lineRefreshTime = 3f;
  private Vector3 _targetPos;
  private CoroutineHandle timingAction;
  public bool addPoints;
  public StartEndModifier.Exactness exactStartPoint = (StartEndModifier.Exactness) 3;
  public StartEndModifier.Exactness exactEndPoint = (StartEndModifier.Exactness) 3;
  public bool useRaycasting;
  public LayerMask mask = -1;
  public bool useGraphRaycasting;
  private List<GraphNode> connectionBuffer;
  public Func<Vector3> adjustStartPoint;
  private Action<GraphNode> connectionBufferAddDelegate;

  private void Awake()
  {
    this.line = this.gameObject.SafeAddComponent<LineRenderer>();
    this.line.startWidth = 0.3f;
    this.line.endWidth = 0.3f;
  }

  private void OnDestroy() => Timing.KillCoroutines(this.timingAction);

  public void StartDrawLine(Vector3 targetPos)
  {
    this._targetPos = (Vector3)(AstarPath.active.GetNearest(targetPos, NNConstraint.None).node.position);
    Timing.KillCoroutines(this.timingAction);
    this.timingAction = Timing.CallPeriodicallyUpdate(this.lineRefreshTime, new Action(this.OnStartDrawLine), true);
  }

  public void ExitDrawLine()
  {
    Timing.KillCoroutines(this.timingAction);
    this.line.enabled = false;
  }

  private void OnStartDrawLine() => this.CalculationPath(this._targetPos);

  private void CalculationPath(Vector3 targetPos)
  {
    ABPath abPath = ABPath.Construct(Singleton<CharacterManager>.instance.Character.beObject.transform.position, targetPos, (OnPathDelegate) null);
    AstarPath.StartPath((Path) abPath, true, false);
    ((Path) abPath).BlockUntilCalculated();
    if (((Path) abPath).error)
    {
      LogManager.LogError(((Path) abPath).errorLog);
    }
    else
    {
      if (((Path) abPath).path == null || ((Path) abPath).path.Count == 0 || ((Path) abPath).vectorPath == null || ((Path) abPath).vectorPath.Count == 0)
        return;
      this.SmoothStart((Path) abPath);
      this.SmoothPath((Path) abPath);
      this.StartDraw((Path) abPath);
    }
  }

  private void StartDraw(Path path)
  {
    this.line.enabled = true;
    this.line.positionCount = path.vectorPath.Count;
    for (int index = 0; index < path.vectorPath.Count; ++index)
    {
      path.vectorPath[index] += new Vector3(0.0f, this.offset, 0.0f);
      this.line.SetPosition(index, path.vectorPath[index]);
    }
  }

  private void SmoothPath(Path p)
  {
    List<Vector3> vector3List = ListPool<Vector3>.Claim();
    List<Funnel.PathPart> pathPartList = Funnel.SplitIntoParts(p);
    if (pathPartList.Count == 0)
      return;
    for (int index = 0; index < pathPartList.Count; ++index)
    {
      Funnel.PathPart pathPart = pathPartList[index];
      if (!AStarCustomExtensions.IsLink(pathPart))
      {
        Funnel.FunnelPortals funnelPortals = Funnel.ConstructFunnelPortals(p.path, pathPart);
        List<Vector3> collection = Funnel.Calculate(funnelPortals, true);
        vector3List.AddRange((IEnumerable<Vector3>) collection);
        ListPool<Vector3>.Release(ref funnelPortals.left);
        ListPool<Vector3>.Release(ref funnelPortals.right);
        ListPool<Vector3>.Release(ref collection);
      }
      else
      {
        if (index == 0 || AStarCustomExtensions.IsLink(pathPartList[index - 1]))
          vector3List.Add(pathPart.startPoint);
        if (index == pathPartList.Count - 1 || AStarCustomExtensions.IsLink(pathPartList[index + 1]))
          vector3List.Add(pathPart.endPoint);
      }
    }
    ListPool<Funnel.PathPart>.Release(ref pathPartList);
    ListPool<Vector3>.Release(ref p.vectorPath);
    p.vectorPath = vector3List;
  }

  public void SmoothStart(Path _p)
  {
    if (!(_p is ABPath path) || ((Path) path).vectorPath.Count == 0)
      return;
    bool flag = false;
    if (((Path) path).vectorPath.Count == 1 && !this.addPoints)
    {
      ((Path) path).vectorPath.Add(((Path) path).vectorPath[0]);
      flag = true;
    }
    bool forceAddPoint1;
    int closestConnectionIndex1;
    Vector3 vector3_1 = this.Snap(path, this.exactStartPoint, true, out forceAddPoint1, out closestConnectionIndex1);
    bool forceAddPoint2;
    int closestConnectionIndex2;
    Vector3 vector3_2 = this.Snap(path, this.exactEndPoint, false, out forceAddPoint2, out closestConnectionIndex2);
    if (flag)
    {
      if (closestConnectionIndex1 == closestConnectionIndex2)
      {
        forceAddPoint1 = false;
        forceAddPoint2 = false;
      }
      else
        forceAddPoint1 = false;
    }
    if ((forceAddPoint1 || this.addPoints) && this.exactStartPoint != null)
      ((Path) path).vectorPath.Insert(0, vector3_1);
    else
      ((Path) path).vectorPath[0] = vector3_1;
    if ((forceAddPoint2 || this.addPoints) && this.exactEndPoint != null)
      ((Path) path).vectorPath.Add(vector3_2);
    else
      ((Path) path).vectorPath[((Path) path).vectorPath.Count - 1] = vector3_2;
  }

  private Vector3 Snap(
    ABPath path,
    StartEndModifier.Exactness mode,
    bool start,
    out bool forceAddPoint,
    out int closestConnectionIndex)
  {
    int index1 = start ? 0 : ((Path) path).path.Count - 1;
    GraphNode hint = ((Path) path).path[index1];
    Vector3 from = (Vector3)(hint.position);
    closestConnectionIndex = 0;
    forceAddPoint = false;
    switch ((int) mode)
    {
      case 0:
        return from;
      case 1:
      case 2:
      case 4:
        Vector3 to = !start ? path.originalEndPoint : (this.adjustStartPoint != null ? this.adjustStartPoint() : path.originalStartPoint);
        switch (mode - 1)
        {
          case 0:
            return this.GetClampedPoint(from, to, hint);
          case (Pathfinding.StartEndModifier.Exactness) 1:
            GraphNode graphNode1 = ((Path) path).path[Mathf.Clamp(index1 + (start ? 1 : -1), 0, ((Path) path).path.Count - 1)];
            return VectorMath.ClosestPointOnSegment(from, (Vector3)(graphNode1.position), to);
          case (Pathfinding.StartEndModifier.Exactness) 3:
            this.connectionBuffer = this.connectionBuffer ?? new List<GraphNode>();
            this.connectionBufferAddDelegate = this.connectionBufferAddDelegate ?? new Action<GraphNode>(this.connectionBuffer.Add);
            GraphNode graphNode2 = ((Path) path).path[Mathf.Clamp(index1 + (start ? 1 : -1), 0, ((Path) path).path.Count - 1)];
            hint.GetConnections(this.connectionBufferAddDelegate, 32 /*0x20*/);
            Vector3 vector3_1 = from;
            float num = float.PositiveInfinity;
            for (int index2 = this.connectionBuffer.Count - 1; index2 >= 0; --index2)
            {
              GraphNode graphNode3 = this.connectionBuffer[index2];
              Vector3 vector3_2 = VectorMath.ClosestPointOnSegment(from, (Vector3)(graphNode3.position), to);
              float sqrMagnitude = (vector3_2 - to).sqrMagnitude;
              if ((double) sqrMagnitude < (double) num)
              {
                vector3_1 = vector3_2;
                num = sqrMagnitude;
                closestConnectionIndex = index2;
                forceAddPoint = graphNode3 != graphNode2;
              }
            }
            this.connectionBuffer.Clear();
            return vector3_1;
          default:
            throw new ArgumentException("Cannot reach this point, but the compiler is not smart enough to realize that.");
        }
      case 3:
        return !start ? path.endPoint : path.startPoint;
      default:
        throw new ArgumentException("Invalid mode");
    }
  }

  private Vector3 GetClampedPoint(Vector3 from, Vector3 to, GraphNode hint)
  {
    Vector3 clampedPoint = to;
    RaycastHit hitInfo;
    if (this.useRaycasting && Physics.Linecast(from, to, out hitInfo, (int) this.mask))
      clampedPoint = hitInfo.point;
    GraphHitInfo graphHitInfo;
    if (this.useGraphRaycasting && hint != null && AstarData.GetGraph(hint) is IRaycastableGraph graph && graph.Linecast(from, clampedPoint, hint, out graphHitInfo))
      clampedPoint = graphHitInfo.point;
    return clampedPoint;
  }
}
