// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventShowTextMesh
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityGameFramework.Runtime;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventShowTextMesh : IGameEvent
{
  private EntityUnit _entityUnit;
  private GameObject _uiPrice;
  private Dictionary<int, TextMeshData> _resDict;
  private CoroutineHandle handle;

  public override bool AllowMultiple => false;

  public override string GameEventTag => "GameEventTextMeshShow";

  public override void Init(BaseUnit baseUnit)
  {
    this.target = baseUnit;
    this._entityUnit = this.target as EntityUnit;
    this._resDict = new Dictionary<int, TextMeshData>();
    Opsive.Shared.Events.EventHandler.RegisterEvent<TextMeshData>((object) this._entityUnit, "TextMeshComponentOnEnter", new Action<TextMeshData>(this.TextMeshComponentOnEnter));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>((object) this._entityUnit, "TextMeshDestroyComponent", new Action<int>(this.TextMeshCompontOnDestroy));
    this.handle = Timing.CallContinuously((float) int.MaxValue, new Action(this.LateUpdate), MEC.Segment.LateUpdate);
  }

  public override void UnInit()
  {
    Timing.KillCoroutines(this.handle);
    Opsive.Shared.Events.EventHandler.UnregisterEvent<TextMeshData>((object) this._entityUnit, "TextMeshComponentOnEnter", new Action<TextMeshData>(this.TextMeshComponentOnEnter));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>((object) this._entityUnit, "TextMeshDestroyComponent", new Action<int>(this.TextMeshCompontOnDestroy));
    this.Dispose();
  }

  private void LateUpdate()
  {
    if (this._resDict == null)
      return;
    foreach (KeyValuePair<int, TextMeshData> keyValuePair in this._resDict)
    {
      int num;
      TextMeshData textMeshData;
      keyValuePair.Deconstruct(out num, out textMeshData);
      Action updateFunc = textMeshData.UpdateFunc;
      if (updateFunc != null)
        updateFunc();
    }
  }

  private async void TextMeshComponentOnEnter(TextMeshData meshData)
  {
    GameObject entity = this._entityUnit.beObject.gameObject;
    if (this._resDict.TryGetValue(meshData.Uid, out TextMeshData _))
    {
      entity = (GameObject) null;
    }
    else
    {
      Entity entity1 = await meshData.SpawnRes(entity.transform);
      if (!(bool) (UnityEngine.Object) entity1)
      {
        entity = (GameObject) null;
      }
      else
      {
        entity1.transform.SetParent(entity.transform);
        entity1.transform.localPosition = meshData.PosOffset;
        this.SetTextMeshDes(meshData.PathDes, entity1);
        entity1.gameObject.SafeAddComponent<WorldUILookAtCamera>().SetCamera(Singleton<CameraManager>.instance.MainCamera.transform);
        this._resDict[meshData.Uid] = meshData;
        entity1.CustomActive(true);
        entity = (GameObject) null;
      }
    }
  }

  private void SetTextMeshDes(Dictionary<string, string> dict, Entity textObj)
  {
    if (dict == null || dict.Count <= 0 || !(bool) (UnityEngine.Object) textObj)
      return;
    TextMeshPro component = textObj.GetComponent<TextMeshPro>();
    foreach (KeyValuePair<string, string> keyValuePair in dict)
    {
      if (!string.IsNullOrEmpty(keyValuePair.Key))
        component = textObj.transform.Find(keyValuePair.Key)?.GetComponent<TextMeshPro>();
      if ((bool) (UnityEngine.Object) component)
        component.text = keyValuePair.Value;
    }
  }

  private void TextMeshCompontOnDestroy(int uid)
  {
    TextMeshData textMeshData;
    if (!this._resDict.TryGetValue(uid, out textMeshData))
      return;
    textMeshData.Dispose();
    this._resDict.Remove(uid);
  }

  private void Dispose()
  {
    if (this._resDict == null)
      return;
    foreach (KeyValuePair<int, TextMeshData> keyValuePair in this._resDict)
      keyValuePair.Value.Dispose();
    this._resDict.Clear();
    this._resDict = (Dictionary<int, TextMeshData>) null;
  }
}
