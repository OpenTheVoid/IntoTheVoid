// Decompiled with JetBrains decompiler
// Type: StateChangeMeshComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CityInteractants;
using Opsive.Shared.Events;
using Protos;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;
using UniRx.Async;
using UnityEngine;

#nullable disable
public class StateChangeMeshComponent : InteractionComponentBase
{
  [SerializeField]
  private string mrPath;
  private MeshRenderer _meshRenderer;
  private InteractiveUnit _interactiveUnit;
  private List<Material> _materials;

  public override void Init(BeUnit beUnit)
  {
    if (beUnit == null)
      return;
    if (this.mrPath == string.Empty)
    {
      LogManager.LogError($"@策划 {beUnit.ExcelID} 得StateChangeMeshComponent：路径为空");
    }
    else
    {
      this._materials = new List<Material>();
      if (!(beUnit is InteractiveUnit interactiveUnit))
        return;
      this._interactiveUnit = interactiveUnit;
      Opsive.Shared.Events.EventHandler.RegisterEvent<InteractionState>("RefreshSingleInteraction", new Action<InteractionState>(this.ChangeMaterials));
      this._meshRenderer = beUnit.beObject.transform.Find(this.mrPath).GetComponent<MeshRenderer>();
      this.ChangeMaterials();
    }
  }

  private void ChangeMaterials() => this.OnChangeMaterials().Forget();

  private async UniTaskVoid OnChangeMaterials()
  {
    this.Release();
    NPCStateData npcState;
    if (!Singleton<NPCStateDataService>.instance.interactionAllMap.TryGetValue(this._interactiveUnit.LevelID, out npcState))
      return;
    int index = 0;
    foreach (int resID in npcState.LinkResID)
    {
      string empty = string.Empty;
      if (!ResourceSheetMananger.GetPath(resID, ref empty))
        LogManager.LogError($"[StateChangeMeshComponent] error: resID{resID} ,_interactiveUnit.LevelID{this._interactiveUnit.LevelID}");
      else
        ResourceManager.LoadAsset<Material>(AssetPathUtility.GetMaterialAsset(empty), (CallBack<Material>) (asset =>
        {
          this._materials.Add(asset);
          ++index;
        }));
    }
    await UniTask.WaitUntil((Func<bool>) (() => index == npcState.LinkResID.Length));
    this._meshRenderer.materials = this._materials.ToArray();
  }

  private void ChangeMaterials(InteractionState state)
  {
    if (state.InteractionID != this._interactiveUnit.LevelID)
      return;
    this.ChangeMaterials();
  }

  private void Release()
  {
    if (this._materials == null)
      return;
    foreach (object material in this._materials)
      ResourceManager.UnloadAsset(material);
    this._materials.Clear();
  }

  public override void UnInit(BeUnit beUnit)
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<InteractionState>("RefreshSingleInteraction", new Action<InteractionState>(this.ChangeMaterials));
    this.Release();
  }
}
