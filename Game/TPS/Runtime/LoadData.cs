// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.LoadData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPSFramework;
using UniRx.Async;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class LoadData
{
  private static float MaxLoadTime = 4f;
  private Transform linkTarget;
  private Action<Transform> successCbFun;
  private Action<Transform> loadEndCbFun;
  private LoadState loadState;
  private CoroutineHandle handle;
  private LoadEntityType loadEntityType;
  private int loadIndex;
  private int suitID;

  public int shtID { get; private set; }

  public LoadData(
    int res,
    Transform target,
    LoadEntityType loadType,
    Action<Transform> cb,
    Action<Transform> endCbFun,
    int index = 0,
    int suitShtID = 0)
  {
    this.shtID = res;
    this.successCbFun = cb;
    this.loadEndCbFun = endCbFun;
    this.linkTarget = target;
    this.loadState = LoadState.Await;
    this.loadEntityType = loadType;
    this.loadIndex = index;
    this.suitID = suitShtID;
  }

  public void StartLoad()
  {
    if (this.loadState != LoadState.Await || !(bool) (UnityEngine.Object) this.linkTarget)
      return;
    this.loadState = LoadState.Loading;
    this.StartLoadEntity();
    this.handle = Timing.CallDelayed(LoadData.MaxLoadTime, new Action(this.LoadFail));
  }

  private void StartLoadEntity()
  {
    if (this.loadEntityType == LoadEntityType.Weapon)
      Singleton<CharacterManager>.instance.ChangeCharacterWeapon(this.linkTarget, this.shtID, new Action<List<Transform>>(this.LoadMultiEnd));
    else if (this.loadEntityType == LoadEntityType.CommonAccessory)
      UniRx.Async.UniTaskExtensions.Forget<CommonEntityData>(Singleton<CharacterManager>.instance.ChangeCharacterCommonAccessory(this.linkTarget, this.shtID, this.suitID, this.loadIndex, AccessoryLoadGroupFlag.Show, new Action<Transform>(this.LoadSingleEnd)));
    else
      UniRx.Async.UniTaskExtensions.Forget<CommonEntityData>(Singleton<CharacterManager>.instance.ChangeCharacterAccessory(this.linkTarget, this.shtID, this.suitID, this.loadIndex, AccessoryLoadGroupFlag.Show, new Action<Transform>(this.LoadSingleEnd)));
  }

  private void LoadFail()
  {
    this.loadState = LoadState.LoadFail;
    this.KillTiming();
    this.InvokeCBFun((Transform) null);
  }

  private void LoadMultiEnd(List<Transform> entityList)
  {
    if (LinqExtensions.IsNullOrEmpty<Transform>((IList<Transform>) entityList))
    {
      this.LoadFail();
    }
    else
    {
      this.KillTiming();
      switch (this.loadState)
      {
        case LoadState.LoadSuccess:
        case LoadState.LoadFail:
          for (int index = 0; index < entityList.Count; ++index)
          {
            BaseObject component = entityList[index].GetComponent<BaseObject>();
            if ((bool) (UnityEngine.Object) component)
              EntityExtension.HideCommonEntity(component);
          }
          break;
        default:
          this.loadState = LoadState.LoadSuccess;
          this.InvokeCBFun(entityList[0]);
          break;
      }
    }
  }

  private void LoadSingleEnd(Transform entity)
  {
    if ((UnityEngine.Object) entity == (UnityEngine.Object) null)
    {
      this.LoadFail();
    }
    else
    {
      this.KillTiming();
      switch (this.loadState)
      {
        case LoadState.LoadSuccess:
        case LoadState.LoadFail:
          BaseObject component = entity.GetComponent<BaseObject>();
          if (!(bool) (UnityEngine.Object) component)
            break;
          EntityExtension.HideCommonEntity(component);
          break;
        default:
          this.loadState = LoadState.LoadSuccess;
          this.InvokeCBFun(entity);
          break;
      }
    }
  }

  private void InvokeCBFun(Transform entity)
  {
    Action<Transform> successCbFun = this.successCbFun;
    if (successCbFun != null)
      successCbFun(entity);
    Action<Transform> loadEndCbFun = this.loadEndCbFun;
    if (loadEndCbFun != null)
      loadEndCbFun(this.linkTarget);
    this.successCbFun = (Action<Transform>) null;
    this.loadEndCbFun = (Action<Transform>) null;
  }

  private void KillTiming() => Timing.KillCoroutines(this.handle);
}
