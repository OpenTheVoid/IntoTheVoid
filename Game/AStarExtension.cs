// Decompiled with JetBrains decompiler
// Type: AStarExtension
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Pathfinding;
using Pathfinding.Util;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using TPS.RunTime.Map;
using UnityEngine;

using PathUtilities = Pathfinding.PathUtilities;
using Utility = TPS.RunTime.Utility;

#nullable disable
public static class AStarExtension
{
  private static PathNNConstraint defaultPathConstaraint;
  private static GraphNode _startNode;
  private static GraphNode _endNode;
  private static NavGraph _targetGraph;
  private static NavGraph _flyGraph;
  private static Vector3 _lastStartPos;
  private static Vector3 _lastEndPos;
  private static readonly Dictionary<int, GraphNode> _nodeCache = new Dictionary<int, GraphNode>(100);
  private static readonly float _nodeCacheGridSize = 1f;
  private static readonly int _maxNodeCacheSize = 500;
  private static readonly Dictionary<Vector3Int, Vector3> _positionCache = new Dictionary<Vector3Int, Vector3>(100);
  private static readonly float _cacheGridSize = 0.5f;
  private static readonly int _maxCacheSize = 1000;
  private static readonly NNConstraint defaultConstaraint = (NNConstraint) new PathNNConstraint();

  public static (Vector3, Vector3) ClampLinkNodeToNavGraph(this RichSpecial richSpecial, bool isFly = false)
  {
    Vector3 vector3_1 = richSpecial.first.position;
    Vector3 vector3_2 = richSpecial.second.position;
    NavGraph skyNavGraph = Singleton<MapManager>.instance.activeRoom?.skyNavGraph;
    NavGraph floorNavGraph = Singleton<MapManager>.instance.activeRoom?.floorNavGraph;
    NNInfo nnInfo1 = !isFly || skyNavGraph == null ? floorNavGraph.GetNearest(vector3_1, (NNConstraint) null) : skyNavGraph.GetNearest(vector3_1, (NNConstraint) null);
    NNInfo nnInfo2 = !isFly || skyNavGraph == null ? floorNavGraph.GetNearest(vector3_2, (NNConstraint) null) : skyNavGraph.GetNearest(vector3_2, (NNConstraint) null);
    if (nnInfo1.node != null && nnInfo1.node.Walkable)
      vector3_1 = (nnInfo1).clampedPosition;
    if (nnInfo2.node != null && nnInfo2.node.Walkable)
      vector3_2 = (nnInfo2).clampedPosition;
    return (vector3_1, vector3_2);
  }

  public static void Reset()
  {
    AStarExtension._startNode = (GraphNode) null;
    AStarExtension._endNode = (GraphNode) null;
  }

  public static bool GetAstarReachablePos(
    this IAstarAI aiObject,
    Vector3 targetPos,
    Vector3 startPos,
    bool isFly,
    bool selfY,
    out Vector3 finalPos,
    out bool beInterrupt,
    bool randomLinecastPos = false,
    bool hasNavMeshCut = false)
  {
    finalPos = targetPos;
    beInterrupt = false;
    if ((UnityEngine.Object) AstarPath.active == (UnityEngine.Object) null)
      return false;
    NavGraph nav = AStarExtension.GetNav(isFly);
    if (nav == null)
      return false;
    if (AStarExtension.defaultPathConstaraint == null)
    {
      AStarExtension.defaultPathConstaraint = new PathNNConstraint();
      ((NNConstraint) AStarExtension.defaultPathConstaraint).walkable = true;
      ((NNConstraint) AStarExtension.defaultPathConstaraint).constrainArea = true;
      ((NNConstraint) AStarExtension.defaultPathConstaraint).constrainDistance = false;
    }
    int positionHashKey1 = AStarExtension.GetPositionHashKey(startPos, isFly);
    int positionHashKey2 = AStarExtension.GetPositionHashKey(targetPos, isFly);
    GraphNode graphNode = AStarExtension.GetCachedNode(positionHashKey1, startPos, isFly, nav);
    if (graphNode == null)
    {
      NNConstraint walkable = NNConstraint.Walkable;
      walkable.constrainDistance = false;
      graphNode = nav.GetNearest(startPos, walkable).node;
      if (graphNode == null)
        return false;
      AStarExtension.CacheNode(positionHashKey1, graphNode);
      if (!isFly && aiObject != null)
        aiObject.Teleport((Vector3)(graphNode.position), true);
    }
    if (graphNode != null && graphNode.Walkable)
    {
      if (!graphNode.Destroyed)
      {
        try
        {
          AStarExtension.defaultPathConstaraint.SetStart(graphNode);
          goto label_16;
        }
        catch (IndexOutOfRangeException ex)
        {
          ((NNConstraint) AStarExtension.defaultPathConstaraint).constrainArea = false;
          goto label_16;
        }
      }
    }
    ((NNConstraint) AStarExtension.defaultPathConstaraint).constrainArea = false;
label_16:
    if (selfY)
      targetPos = targetPos.WithY((graphNode.position).y);
    Vector3 pos = targetPos;
    if (!isFly)
    {
      GraphNode cachedNode = AStarExtension.GetCachedNode(positionHashKey2, targetPos, isFly, nav, AStarExtension.defaultPathConstaraint);
      if (cachedNode == null)
      {
        NNInfo nearest = nav.GetNearest(new Vector3(targetPos.x, 0.0f, targetPos.z), (NNConstraint) null);
        if (nearest.node != null)
        {
          pos = new Vector3(targetPos.x, (nearest.node.position).y, targetPos.z);
          if (Utility.IsInNavMesh(pos))
          {
            finalPos = pos;
            return true;
          }
        }
        return false;
      }
      if (PathUtilities.IsPathPossible(graphNode, cachedNode))
        return true;
      beInterrupt = true;
      finalPos = (Vector3)(cachedNode.position);
      return nav is NavmeshBase navmesh && AStarExtension.TryFindAlternativePath(startPos, targetPos, navmesh, graphNode, ref finalPos, nav, randomLinecastPos);
    }
    GraphNode cachedNode1 = AStarExtension.GetCachedNode(positionHashKey2, targetPos, isFly, nav, AStarExtension.defaultPathConstaraint);
    if (cachedNode1 == null)
      return false;
    if (!AStarExtension.IsPathPossibleSafe(graphNode, cachedNode1))
    {
      beInterrupt = true;
      return nav is NavmeshBase navmesh && AStarExtension.TryFindAlternativePath(startPos, targetPos, navmesh, graphNode, ref finalPos, nav, randomLinecastPos);
    }
    finalPos = (Vector3)(cachedNode1.position);
    return true;
  }

  public static bool IsPathPossibleSafe(GraphNode node1, GraphNode node2)
  {
    try
    {
      uint area1;
      uint area2;
      return node1 != null && node2 != null && node1.Walkable && node2.Walkable && !((UnityEngine.Object) AstarPath.active == (UnityEngine.Object) null) && AStarExtension.TryGetNodeArea(node1, out area1) && AStarExtension.TryGetNodeArea(node2, out area2) && (int) area1 == (int) area2;
    }
    catch (Exception ex)
    {
      Debug.LogWarning((object) ("IsPathPossibleSafe failed: " + ex.Message));
      return false;
    }
  }

  private static bool TryGetNodeArea(GraphNode node, out uint area)
  {
    area = 0U;
    try
    {
      if (node.Destroyed)
      {
        Debug.LogWarning((object) "Node is destroyed");
        return false;
      }
      if ((UnityEngine.Object) AstarPath.active == (UnityEngine.Object) null)
      {
        Debug.LogWarning((object) "AstarPath is not active");
        return false;
      }
      area = node.Area;
      return true;
    }
    catch (IndexOutOfRangeException ex)
    {
      Debug.LogWarning((object) "Node hierarchical index is out of range");
      return false;
    }
    catch (Exception ex)
    {
      Debug.LogWarning((object) ("Failed to get node area: " + ex.Message));
      return false;
    }
  }

  private static int GetPositionHashKey(Vector3 position, bool isFly)
  {
    return Mathf.FloorToInt(position.x / AStarExtension._nodeCacheGridSize) * 73856093 ^ Mathf.FloorToInt(position.y / AStarExtension._nodeCacheGridSize) * 19349663 ^ Mathf.FloorToInt(position.z / AStarExtension._nodeCacheGridSize) * 83492791 ^ (isFly ? 1 : 0);
  }

  private static GraphNode GetCachedNode(
    int key,
    Vector3 position,
    bool isFly,
    NavGraph graph,
    PathNNConstraint constraint = null)
  {
    GraphNode cachedNode;
    if (AStarExtension._nodeCache.TryGetValue(key, out cachedNode))
    {
      if (cachedNode == null || !cachedNode.Destroyed)
        return cachedNode;
      AStarExtension._nodeCache.Remove(key);
    }
    NNInfo nnInfo = constraint == null ? graph.GetNearest(position, (NNConstraint) null) : graph.GetNearest(position, (NNConstraint) constraint);
    if (nnInfo.node == null)
      return (GraphNode) null;
    AStarExtension.CacheNode(key, nnInfo.node);
    return nnInfo.node;
  }

  private static void CacheNode(int key, GraphNode node)
  {
    if (AStarExtension._nodeCache.Count > AStarExtension._maxNodeCacheSize)
    {
      int num1 = AStarExtension._maxNodeCacheSize / 2;
      int num2 = 0;
      foreach (int key1 in AStarExtension._nodeCache.Keys.ToList<int>())
      {
        AStarExtension._nodeCache.Remove(key1);
        ++num2;
        if (num2 >= num1)
          break;
      }
    }
    if (node == null || node.Destroyed)
      return;
    AStarExtension._nodeCache[key] = node;
  }

  public static void ClearNodeCache()
  {
    AStarExtension._nodeCache.Clear();
    AStarExtension._startNode = (GraphNode) null;
    AStarExtension._endNode = (GraphNode) null;
  }

  private static bool TryFindAlternativePath(
    Vector3 startPos,
    Vector3 targetPos,
    NavmeshBase navmesh,
    GraphNode startNode,
    ref Vector3 finalPos,
    NavGraph targetNav,
    bool randomLinecastPos)
  {
    if (navmesh != null && startNode != null)
    {
      if (targetNav != null)
      {
        try
        {
          if (!AStarCustomExtensions.GetNotLinecastPos(startPos, targetPos, navmesh, startNode, ref finalPos))
            return false;
          if (!randomLinecastPos)
            return true;
          GraphNode node1 = targetNav.GetNearest(finalPos, (NNConstraint) AStarExtension.defaultPathConstaraint).node;
          if (node1 == null)
            return true;
          List<GraphNode> graphNodeList = PathUtilities.BFS(node1, 3, -1, (Func<GraphNode, bool>) (node => node != null && node.Walkable && PathUtilities.IsPathPossible(startNode, node)));
          if (graphNodeList != null && graphNodeList.Count > 0)
          {
            int random = GameFramework.Utility.Random.GetRandom(0, graphNodeList.Count);
            finalPos = (Vector3)(graphNodeList[random].position);
          }
          ListPool<GraphNode>.Release(graphNodeList);
          return true;
        }
        catch (IndexOutOfRangeException ex)
        {
          return false;
        }
        catch (Exception ex)
        {
          return false;
        }
      }
    }
    return false;
  }

  private static GraphNode TryGetEndNode(Vector3 endPos, bool isFly, NavGraph targetNav)
  {
    NavGraph navGraph = isFly ? AStarExtension._flyGraph : AStarExtension._targetGraph;
    GraphNode endNode = (GraphNode) null;
    if (navGraph != null && navGraph == targetNav && AStarExtension._lastEndPos == endPos)
      endNode = AStarExtension._endNode;
    if (endNode == null)
    {
      endNode = AStarExtension.GetNearestNode(targetNav, endPos, AStarExtension.defaultPathConstaraint);
      AStarExtension._lastEndPos = endPos;
      AStarExtension._endNode = endNode;
      if (isFly)
        AStarExtension._flyGraph = targetNav;
      else
        AStarExtension._targetGraph = targetNav;
    }
    return endNode;
  }

  private static GraphNode TryGetStartNode(Vector3 startPos, bool isFly, NavGraph targetNav)
  {
    NavGraph navGraph = isFly ? AStarExtension._flyGraph : AStarExtension._targetGraph;
    GraphNode startNode = (GraphNode) null;
    if (navGraph != null && navGraph == targetNav && AStarExtension._lastStartPos == startPos)
      startNode = AStarExtension._startNode;
    if (startNode == null)
    {
      startNode = AStarExtension.GetNearestNode(targetNav, startPos);
      AStarExtension._lastStartPos = startPos;
      AStarExtension._startNode = startNode;
      if (isFly)
        AStarExtension._flyGraph = targetNav;
      else
        AStarExtension._targetGraph = targetNav;
    }
    return startNode;
  }

  private static GraphNode GetNearestNode(
    NavGraph graph,
    Vector3 position,
    PathNNConstraint pathNNConstraint = null)
  {
    return (pathNNConstraint == null ? graph.GetNearest(position, (NNConstraint) null) : graph.GetNearest(position, (NNConstraint) pathNNConstraint)).node;
  }

  public static bool FindAlternativePath(
    Vector3 startPos,
    Vector3 targetPos,
    NavmeshBase navmesh,
    GraphNode startNode,
    ref Vector3 finalPos,
    NavGraph targetNav,
    bool randomLinecastPos)
  {
    if (!AStarCustomExtensions.GetNotLinecastPos(startPos, targetPos, navmesh, startNode, ref finalPos))
      return false;
    if (randomLinecastPos)
    {
      GraphNode node1 = targetNav.GetNearest(finalPos, (NNConstraint) AStarExtension.defaultPathConstaraint).node;
      if (node1 == null)
        return false;
      List<GraphNode> graphNodeList = PathUtilities.BFS(node1, 3, -1, (Func<GraphNode, bool>) (node => node != null && node.Walkable && PathUtilities.IsPathPossible(startNode, node)));
      if (!LinqExtensions.IsNullOrEmpty<GraphNode>((IList<GraphNode>) graphNodeList))
      {
        int random = GameFramework.Utility.Random.GetRandom(0, graphNodeList.Count);
        finalPos = (Vector3)(graphNodeList[random].position);
        finalPos = finalPos.WithY(finalPos.y);
      }
      ListPool<GraphNode>.Release(graphNodeList);
    }
    return true;
  }

  public static bool GetAstarReachablePos2(
    this IAstarAI aiObject,
    Vector3 targetPos,
    Vector3 startPos,
    bool isFly,
    out Vector3 finalPos,
    out bool beInterrupt,
    bool randomLinecastPos = false)
  {
    finalPos = targetPos;
    beInterrupt = false;
    NavGraph nav = AStarExtension.GetNav(isFly);
    if (nav == null)
      return false;
    ((NNConstraint) AStarExtension.defaultPathConstaraint).walkable = true;
    NNInfo startNode = nav.GetNearest(startPos, (NNConstraint) null);
    if (startNode.node == null)
    {
      NNConstraint walkable = NNConstraint.Walkable;
      walkable.constrainDistance = false;
      startNode = nav.GetNearest(startPos, walkable);
      if (startNode.node == null)
      {
        LogManager.LogError($"没有发现开始点可行走的node pos={startPos}");
        return false;
      }
      if (!isFly)
        aiObject.Teleport(startNode.position, true);
    }
    AStarExtension.defaultPathConstaraint.SetStart(startNode.node);
    ((NNConstraint) AStarExtension.defaultPathConstaraint).constrainArea = true;
    ((NNConstraint) AStarExtension.defaultPathConstaraint).constrainDistance = false;
    if (isFly)
      targetPos = targetPos.WithY(startNode.position.y);
    NNInfo nearest1 = nav.GetNearest(targetPos, (NNConstraint) AStarExtension.defaultPathConstaraint);
    if (nearest1.node == null)
      return false;
    bool flag = PathUtilities.IsPathPossible(startNode.node, nearest1.node);
    beInterrupt = !flag;
    if (!flag && nav is NavmeshBase navmeshBase)
    {
      int num = AStarCustomExtensions.GetNotLinecastPos(startPos, targetPos, navmeshBase, startNode.node, ref finalPos) ? 1 : 0;
      if ((num & (randomLinecastPos ? 1 : 0)) == 0)
        return num != 0;
      NNInfo nearest2 = nav.GetNearest(finalPos, (NNConstraint) AStarExtension.defaultPathConstaraint);
      if (nearest2.node == null)
        return num != 0;
      List<GraphNode> graphNodeList = PathUtilities.BFS(nearest2.node, 3, -1, (Func<GraphNode, bool>) (node => node != null && node.Walkable && PathUtilities.IsPathPossible(startNode.node, node)));
      if (!LinqExtensions.IsNullOrEmpty<GraphNode>((IList<GraphNode>) graphNodeList))
      {
        int random = GameFramework.Utility.Random.GetRandom(0, graphNodeList.Count);
        finalPos = (Vector3)(graphNodeList[random].position);
        finalPos = finalPos.WithY(finalPos.y);
      }
      ListPool<GraphNode>.Release(graphNodeList);
      return num != 0;
    }
    finalPos = (nearest1).clampedPosition;
    return true;
  }

  public static bool IsPathPossible(this Vector3 startPos, Vector3 targetPos, bool isFly)
  {
    NavGraph floorNav = (NavGraph) null;
    NavGraph flyNav = (NavGraph) null;
    AStarExtension.GetNav(out flyNav, out floorNav);
    NavGraph navGraph = !isFly || flyNav == null ? floorNav : flyNav;
    if (navGraph == null)
      return false;
    NNInfo nearest1 = navGraph.GetNearest(startPos, (NNConstraint) null);
    if (nearest1.node == null)
    {
      NNConstraint walkable = NNConstraint.Walkable;
      walkable.constrainDistance = false;
      nearest1 = navGraph.GetNearest(startPos, walkable);
      if (nearest1.node == null)
      {
        LogManager.LogError($"没有发现开始点可行走的node pos={startPos}");
        return false;
      }
    }
    AStarExtension.defaultPathConstaraint.SetStart(nearest1.node);
    ((NNConstraint) AStarExtension.defaultPathConstaraint).constrainArea = true;
    ((NNConstraint) AStarExtension.defaultPathConstaraint).constrainDistance = false;
    if (isFly)
      targetPos = targetPos.WithY(nearest1.position.y);
    NNInfo nearest2 = navGraph.GetNearest(targetPos, (NNConstraint) AStarExtension.defaultPathConstaraint);
    return nearest2.node != null && PathUtilities.IsPathPossible(nearest1.node, nearest2.node);
  }

  public static Vector3 AstarPosFixed(this Vector3 vec, bool isFly)
  {
    if (!(bool) (UnityEngine.Object) AstarPath.active)
      return vec;
    Vector3Int vector3Int = new Vector3Int(Mathf.FloorToInt(vec.x / AStarExtension._cacheGridSize), Mathf.FloorToInt(vec.y / AStarExtension._cacheGridSize), Mathf.FloorToInt(vec.z / AStarExtension._cacheGridSize));
    int num = isFly ? 1 : 0;
    Vector3Int key1 = new Vector3Int(vector3Int.x, vector3Int.y, vector3Int.z + num * 10000000);
    Vector3 vector3_1;
    if (AStarExtension._positionCache.TryGetValue(key1, out vector3_1))
      return vector3_1;
    if (AStarExtension._positionCache.Count > AStarExtension._maxCacheSize)
    {
      int count = AStarExtension._maxCacheSize / 2;
      foreach (Vector3Int key2 in AStarExtension._positionCache.Keys.Take<Vector3Int>(count).ToList<Vector3Int>())
        AStarExtension._positionCache.Remove(key2);
    }
    NavGraph floorNav = (NavGraph) null;
    NavGraph flyNav = (NavGraph) null;
    AStarExtension.GetNav(out flyNav, out floorNav);
    NavGraph navGraph = !isFly || flyNav == null ? floorNav : flyNav;
    if (navGraph == null)
      return vec;
    AStarExtension.defaultConstaraint.walkable = true;
    AStarExtension.defaultConstaraint.constrainDistance = false;
    NNInfo nearest = navGraph.GetNearest(vec, AStarExtension.defaultConstaraint);
    Vector3 vector3_2 = vec;
    if (nearest.node != null && nearest.node.Walkable)
      vector3_2 = (nearest).clampedPosition;
    AStarExtension._positionCache[key1] = vector3_2;
    return vector3_2;
  }

  public static Vector3 AstarPosFixedOld(this Vector3 vec, bool isFly)
  {
    Vector3 vector3 = vec;
    if (!(bool) (UnityEngine.Object) AstarPath.active)
      return vector3;
    NavGraph floorNav = (NavGraph) null;
    NavGraph flyNav = (NavGraph) null;
    AStarExtension.GetNav(out flyNav, out floorNav);
    NavGraph navGraph = !isFly || flyNav == null ? floorNav : flyNav;
    if (navGraph == null)
      return vec;
    AStarExtension.defaultConstaraint.walkable = true;
    AStarExtension.defaultConstaraint.constrainDistance = false;
    NNInfo nearest = navGraph.GetNearest(vec, AStarExtension.defaultConstaraint);
    if (nearest.node != null && nearest.node.Walkable)
      vector3 = (nearest).clampedPosition;
    return vector3;
  }

  public static NavGraph GetNav(bool isFly)
  {
    NavGraph flyNav;
    NavGraph floorNav;
    AStarExtension.GetNav(out flyNav, out floorNav);
    return !isFly || flyNav == null ? floorNav : flyNav;
  }

  private static void GetNav(out NavGraph flyNav, out NavGraph floorNav)
  {
    floorNav = (NavGraph) null;
    flyNav = (NavGraph) null;
    if (Singleton<LevelManager>.instance.battleModeType != BattleModeType.InFullyBattle)
    {
      NavGraph[] graphs = AstarPath.active.graphs;
      if (LinqExtensions.IsNullOrEmpty<NavGraph>((IList<NavGraph>) graphs))
        return;
      foreach (NavGraph navGraph in graphs)
      {
        if (navGraph is NavMeshGraph)
        {
          if (floorNav == null)
          {
            floorNav = navGraph;
          }
          else
          {
            flyNav = navGraph;
            break;
          }
        }
      }
    }
    else
    {
      flyNav = Singleton<MapManager>.instance.activeRoom?.skyNavGraph;
      floorNav = Singleton<MapManager>.instance.activeRoom?.floorNavGraph;
    }
  }
}
