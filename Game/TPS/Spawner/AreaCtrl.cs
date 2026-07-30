// Decompiled with JetBrains decompiler
// Type: TPS.Spawner.AreaCtrl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using System.Threading;
using TPS.RunTime.Map;
using UniRx.Async;
using UnityEngine;

#nullable disable
namespace TPS.Spawner;

public class AreaCtrl : MonoBehaviour, AreaCtrlInter
{
  private CancellationTokenSource source;
  private bool isInitial;

  public Dictionary<string, SpawnerAreaInter> spawnerAreaDic { get; private set; }

  public EnemySeekPointGroup pointGroup { get; private set; }

  public TDSeekRootGroup seekRootGroup { get; private set; }

  private void Awake() => this.Initial();

  private void OnEnable()
  {
    int num = (bool) (Object) this.pointGroup ? 1 : 0;
  }

  private void Initial()
  {
    if (this.isInitial)
      return;
    this.isInitial = true;
    this.spawnerAreaDic = new Dictionary<string, SpawnerAreaInter>();
    foreach (Component component1 in this.transform)
    {
      SpawnerAreaInter component2 = component1.GetComponent<SpawnerAreaInter>();
      if (component2 != null)
        this.spawnerAreaDic[component2.areaName] = component2;
      if (component2 is EnemySeekPointGroup enemySeekPointGroup && enemySeekPointGroup.gameObject.activeInHierarchy)
      {
        int num = (Object) this.pointGroup != (Object) null ? 1 : 0;
        this.pointGroup = enemySeekPointGroup;
      }
    }
    this.seekRootGroup = this.transform.GetComponentInChildren<TDSeekRootGroup>();
  }

  private async UniTaskVoid RefreshCover()
  {
    while ((bool) (Object) this.pointGroup)
    {
      await UniTask.Delay(100, cancellationToken: this.source.Token);
      this.pointGroup.RefreshTPData();
    }
  }

  public SpawnerAreaInter GetSpawnerGroupByName(string spawnerName)
  {
    if (this.spawnerAreaDic == null)
    {
      LogManager.SpawnerLogError("AreaCtrl 还没初始化");
      return (SpawnerAreaInter) null;
    }
    if (this.spawnerAreaDic.ContainsKey(spawnerName))
      return this.spawnerAreaDic[spawnerName];
    foreach (Transform transform in this.transform)
    {
      if (transform.name == spawnerName)
      {
        SpawnerAreaInter component = transform.GetComponent<SpawnerAreaInter>();
        if (component != null)
        {
          this.spawnerAreaDic[transform.name] = component;
          return component;
        }
      }
    }
    return (SpawnerAreaInter) null;
  }

  public bool IsRepeatSelectName(string seleName)
  {
    foreach (Transform transform in this.transform)
    {
      if (transform.name == seleName && transform.name != "Null")
        return true;
    }
    return false;
  }

  public void ResetSpawnerWeightData()
  {
    foreach (KeyValuePair<string, SpawnerAreaInter> keyValuePair in this.spawnerAreaDic)
      keyValuePair.Value?.ResetSpawnerWeightData();
  }

  public IReadOnlyList<Vector3> GetTDSeekPos(int uid)
  {
    return (Object) this.seekRootGroup == (Object) null ? (IReadOnlyList<Vector3>) null : this.seekRootGroup.GetPointsByUID(uid);
  }

  private void OnDisable() => this.source?.Cancel();

  private void OnDestroy()
  {
    this.source?.Cancel();
    this.spawnerAreaDic?.Clear();
    this.spawnerAreaDic = (Dictionary<string, SpawnerAreaInter>) null;
    if ((bool) (Object) this.pointGroup)
    {
      this.pointGroup.Dispose();
      this.pointGroup = (EnemySeekPointGroup) null;
    }
    this.isInitial = false;
  }
}
