// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.TDSeekNodeGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Map;

public class TDSeekNodeGroup : MonoBehaviour
{
  [SerializeField]
  public int uid;
  [SerializeField]
  private List<NodePoint> nodeList;
  [SerializeField]
  private List<Vector3> allNodePos;
  public Color configColor = new Color(1f, 0.0f, 0.5f, 1f);

  public IReadOnlyList<Vector3> nodePosList => (IReadOnlyList<Vector3>) this.allNodePos;

  public int NodeCount
  {
    get
    {
      List<NodePoint> nodeList = this.nodeList;
      return nodeList == null ? 0 : (nodeList.Count);
    }
  }

  public void SyncPositions()
  {
    this.allNodePos.Clear();
    if (this.nodeList == null || this.nodeList.Count == 0)
      return;
    foreach (NodePoint node in this.nodeList)
    {
      if (node.isValid)
        this.allNodePos.Add(node.Position);
    }
  }
}
