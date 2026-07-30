// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.TDSeekRootGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Map;

public class TDSeekRootGroup : MonoBehaviour
{
  [SerializeField]
  private List<TDSeekNodeGroup> tdSeekRootGroup;
  public Color ConfigColor = new Color(1f, 0.0f, 0.5f, 1f);
  private Dictionary<int, TDSeekNodeGroup> nodeGroupCache;

  private void Awake() => this.InitializeCache();

  private void InitializeCache()
  {
    this.nodeGroupCache = new Dictionary<int, TDSeekNodeGroup>();
    if (LinqExtensions.IsNullOrEmpty<TDSeekNodeGroup>((IList<TDSeekNodeGroup>) this.tdSeekRootGroup))
      return;
    foreach (TDSeekNodeGroup tdSeekNodeGroup in this.tdSeekRootGroup)
    {
      if ((Object) tdSeekNodeGroup != (Object) null)
        this.nodeGroupCache[tdSeekNodeGroup.uid] = tdSeekNodeGroup;
    }
  }

  public IReadOnlyList<Vector3> GetPointsByUID(int uid)
  {
    if (this.nodeGroupCache == null)
      this.InitializeCache();
    TDSeekNodeGroup tdSeekNodeGroup;
    if (this.nodeGroupCache.TryGetValue(uid, out tdSeekNodeGroup))
    {
      IReadOnlyList<Vector3> nodePosList = tdSeekNodeGroup.nodePosList;
      if ((nodePosList != null ? (((IReadOnlyCollection<Vector3>) nodePosList).Count > 0 ? 1 : 0) : 0) != 0)
        return tdSeekNodeGroup.nodePosList;
    }
    LogManager.LogError($"找不到 uid={uid} 的 TDSeekNodeGroup 配置数据");
    return (IReadOnlyList<Vector3>) null;
  }
}
