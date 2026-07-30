// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.TextMeshData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPSFramework;
using UniRx.Async;
using UnityEngine;
using UnityGameFramework.Runtime;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class TextMeshData
{
  public Action UpdateFunc;

  public int Uid { private set; get; }

  private int ResID { set; get; }

  public Vector3 PosOffset { private set; get; }

  public Dictionary<string, string> PathDes { set; get; }

  private Entity ResObj { set; get; }

  public TextMeshData(int uid, int resID, Vector3 posOffset, Dictionary<string, string> pathDes)
  {
    this.Uid = uid;
    this.ResID = resID;
    this.PosOffset = posOffset;
    this.PathDes = pathDes;
  }

  public async UniTask<Entity> SpawnRes(Transform parent)
  {
    if ((bool) (UnityEngine.Object) this.ResObj)
      return this.ResObj;
    if (this.ResID <= 0)
      return (Entity) null;
    this.ResObj = await EntityExtension.ShowCommonEntityAsync(this.ResID);
    return this.ResObj;
  }

  public Entity GetRes() => this.ResObj;

  public void Dispose()
  {
    if (!(bool) (UnityEngine.Object) this.ResObj)
      return;
    EntityExtension.HideEntityWithLoading(this.ResObj.Id);
    this.ResObj = (Entity) null;
  }
}
