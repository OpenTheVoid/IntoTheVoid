// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Editor.CycleSummary
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace UnityGameFramework.Editor;

[Serializable]
public class CycleSummary
{
  public int CycleId;
  public string ScopeKey;
  public DateTime Start;
  public DateTime End;
  public Dictionary<string, int> StartEntityGroups;
  public Dictionary<string, int> EndEntityGroups;
  public HashSet<string> StartPoolNames;
  public HashSet<string> EndPoolNames;
  public List<ResourceLoadInfo> LoadInfos;
  public Dictionary<string, HashSet<int>> RetainIds;
  public Dictionary<string, HashSet<int>> ReleaseIds;
  public List<PoolGroupStat> StartPoolDetail;
  public List<PoolGroupStat> EndPoolDetail;
}
