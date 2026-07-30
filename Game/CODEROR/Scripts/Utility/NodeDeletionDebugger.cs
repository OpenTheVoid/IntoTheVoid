// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Utility.NodeDeletionDebugger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Pathfinding;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Utility;

[ExecuteAlways]
public class NodeDeletionDebugger : MonoBehaviour
{
  [Header("Rendering")]
  public bool drawGizmos = true;
  public bool drawLabels = true;
  public Color gizmoColor = new Color(0.95f, 0.25f, 0.2f, 0.9f);
  public float markerSize = 0.2f;
  public float ttlSeconds = 8f;
  public int maxRecords = 200;
  private readonly List<NodeDeletionDebugger.Record> _records = new List<NodeDeletionDebugger.Record>(128 /*0x80*/);
  private bool _subscribed;

  public static NodeDeletionDebugger Instance { get; private set; }

  private void OnEnable()
  {
    NodeDeletionDebugger.Instance = this;
    this.SubscribeAstarEvents();
  }

  private void OnDisable()
  {
    if ((UnityEngine.Object) NodeDeletionDebugger.Instance == (UnityEngine.Object) this)
      NodeDeletionDebugger.Instance = (NodeDeletionDebugger) null;
    this.UnsubscribeAstarEvents();
  }

  private void SubscribeAstarEvents()
  {
    if (this._subscribed)
      return;
    this._subscribed = true;
    // ISSUE: method pointer
    AstarPath.OnPreScan = (OnScanDelegate) Delegate.Combine((Delegate) AstarPath.OnPreScan, (Delegate) new OnScanDelegate((this.OnPreScan)));
    // ISSUE: method pointer
    AstarPath.OnPostScan = (OnScanDelegate) Delegate.Combine((Delegate) AstarPath.OnPostScan, (Delegate) new OnScanDelegate((this.OnPostScan)));
    // ISSUE: method pointer
    AstarPath.OnGraphsUpdated = (OnScanDelegate) Delegate.Combine((Delegate) AstarPath.OnGraphsUpdated, (Delegate) new OnScanDelegate((this.OnGraphsUpdated)));
  }

  private void UnsubscribeAstarEvents()
  {
    if (!this._subscribed)
      return;
    this._subscribed = false;
    // ISSUE: method pointer
    AstarPath.OnPreScan = (OnScanDelegate) Delegate.Remove((Delegate) AstarPath.OnPreScan, (Delegate) new OnScanDelegate((this.OnPreScan)));
    // ISSUE: method pointer
    AstarPath.OnPostScan = (OnScanDelegate) Delegate.Remove((Delegate) AstarPath.OnPostScan, (Delegate) new OnScanDelegate((this.OnPostScan)));
    // ISSUE: method pointer
    AstarPath.OnGraphsUpdated = (OnScanDelegate) Delegate.Remove((Delegate) AstarPath.OnGraphsUpdated, (Delegate) new OnScanDelegate((this.OnGraphsUpdated)));
  }

  private void OnPreScan(AstarPath path)
  {
  }

  private void OnPostScan(AstarPath path)
  {
    try
    {
      AStarExtension.ClearNodeCache();
    }
    catch
    {
    }
  }

  private void OnGraphsUpdated(AstarPath path)
  {
    try
    {
      AStarExtension.ClearNodeCache();
    }
    catch
    {
    }
  }

  public static void RecordDestroyedNode(GraphNode node, string context = null)
  {
    if (node == null)
      return;
    NodeDeletionDebugger instance = NodeDeletionDebugger.Instance;
    if ((UnityEngine.Object) instance == (UnityEngine.Object) null)
    {
      Debug.LogWarning((object) $"[NodeDeletionDebugger] Node destroyed at {(node.position)} (#{node.NodeIndex}). Context={context}");
    }
    else
    {
      AstarPath active = AstarPath.active;
      NodeDestroyedReason nodeDestroyedReason = NodeDestroyedReason.Unknown;
      if ((UnityEngine.Object) active != (UnityEngine.Object) null)
      {
        if (active.isScanning)
          nodeDestroyedReason = NodeDestroyedReason.GraphRescan;
        else if (active.IsAnyGraphUpdateInProgress)
          nodeDestroyedReason = NodeDestroyedReason.GraphUpdate;
        else if (active.IsAnyWorkItemInProgress)
          nodeDestroyedReason = NodeDestroyedReason.WorkItem;
      }
      NodeDeletionDebugger.Record record = new NodeDeletionDebugger.Record()
      {
        position = (Vector3) (node.position),
        nodeIndex = node.NodeIndex,
        area = node.Area,
        graphIndex = node.GraphIndex,
        timestamp = Application.isPlaying ? Time.time : Time.realtimeSinceStartup,
        reason = nodeDestroyedReason,
        context = context
      };
      instance._records.Add(record);
      if (instance._records.Count <= instance.maxRecords)
        return;
      int count = instance._records.Count - instance.maxRecords;
      instance._records.RemoveRange(0, count);
    }
  }

  private void OnDrawGizmos()
  {
    if (!this.drawGizmos)
      return;
    float num = Application.isPlaying ? Time.time : Time.realtimeSinceStartup;
    for (int index = this._records.Count - 1; index >= 0; --index)
    {
      if ((double) num - (double) this._records[index].timestamp > (double) this.ttlSeconds)
        this._records.RemoveAt(index);
    }
    Gizmos.color = this.gizmoColor;
    foreach (NodeDeletionDebugger.Record record in this._records)
    {
      Gizmos.DrawSphere(record.position, this.markerSize * 0.5f);
      Gizmos.DrawLine(record.position + Vector3.right * this.markerSize, record.position - Vector3.right * this.markerSize);
      Gizmos.DrawLine(record.position + Vector3.forward * this.markerSize, record.position - Vector3.forward * this.markerSize);
      Gizmos.DrawLine(record.position + Vector3.up * this.markerSize, record.position - Vector3.up * this.markerSize);
    }
  }

  [Serializable]
  public struct Record
  {
    public Vector3 position;
    public uint nodeIndex;
    public uint area;
    public uint graphIndex;
    public float timestamp;
    public NodeDestroyedReason reason;
    public string context;
  }
}
