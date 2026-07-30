// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.LoadCtrl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class LoadCtrl
{
  private Dictionary<Transform, LoadData> currentLoadingDict;
  private Dictionary<Transform, LoadData> readyLoadingDict;
  private static readonly object LockObj = new object();

  public void LoadEnd(Transform linkTarget)
  {
    lock (LoadCtrl.LockObj)
    {
      if (!(bool) (UnityEngine.Object) linkTarget)
        return;
      if (this.currentLoadingDict.ContainsKey(linkTarget))
        this.currentLoadingDict.Remove(linkTarget);
      else
        LogManager.LogError("dont find linkTarget name=" + linkTarget.name);
      LoadData loadData;
      if (!this.readyLoadingDict.TryGetValue(linkTarget, out loadData) || loadData == null)
        return;
      this.currentLoadingDict[linkTarget] = loadData;
      this.readyLoadingDict.Remove(linkTarget);
      loadData.StartLoad();
    }
  }

  public void AddLoadData(
    Transform target,
    int shtID,
    LoadEntityType loadEntityType,
    Action<Transform> successCbFun,
    int index = 0,
    int suitID = 0)
  {
    lock (LoadCtrl.LockObj)
    {
      if (this.currentLoadingDict == null)
        this.currentLoadingDict = new Dictionary<Transform, LoadData>();
      if (this.readyLoadingDict == null)
        this.readyLoadingDict = new Dictionary<Transform, LoadData>();
      if (!(bool) (UnityEngine.Object) target || shtID <= 0)
        return;
      LoadData loadData1;
      bool flag = this.currentLoadingDict.TryGetValue(target, out loadData1);
      if (flag && loadData1 != null && loadData1.shtID == shtID)
        return;
      LoadData loadData2 = new LoadData(shtID, target, loadEntityType, successCbFun, new Action<Transform>(this.LoadEnd), index, suitID);
      if (!flag || loadData1 == null)
      {
        this.currentLoadingDict[target] = loadData2;
        loadData2.StartLoad();
      }
      else
        this.readyLoadingDict[target] = loadData2;
    }
  }

  public void Dispose()
  {
    lock (LoadCtrl.LockObj)
    {
      this.currentLoadingDict?.Clear();
      this.readyLoadingDict?.Clear();
    }
  }
}
