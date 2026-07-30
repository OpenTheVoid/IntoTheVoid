// Decompiled with JetBrains decompiler
// Type: CityInteractants.ChestAnimatorController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using System.Linq;

using Opsive.Shared.Game;

using TPS.Lua;
using TPS.RunTime;
using TPSData;
using TPSFramework;
using UniRx.Async;
using Unity.Mathematics;
using UnityEngine;



#nullable disable
namespace CityInteractants;

public class ChestAnimatorController : IInteractionStateAnimatorControllerBase
{
  private InteractiveUnit _unit;
  private readonly List<Material> _materials = new List<Material>();
  private SkinnedMeshRenderer meshRenderer;
  private CommonEntityData _entity;
  private Transform boxParent;

  private SkinnedMeshRenderer _meshRenderer
  {
    get
    {
      return !((UnityEngine.Object) this.meshRenderer != (UnityEngine.Object) null) ? (SkinnedMeshRenderer) null : this.meshRenderer;
    }
  }

  private Transform _boxParent
  {
    get
    {
      return (UnityEngine.Object) this.boxParent != (UnityEngine.Object) null ? this.boxParent : (this.boxParent = this._unit.beObject.GetPointObjByName("Box").transform);
    }
  }

  public void Register(InteractiveUnit unit)
  {
    this._unit = unit;
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int>("GetAnyItem", new Opsive.Shared.Events.Action<int, int, int, int, int>(this.GetAnyItem));
    this.set();
  }

  public void UnRegister(InteractiveUnit unit)
  {
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int>("GetAnyItem", new Opsive.Shared.Events.Action<int, int, int, int, int>(this.GetAnyItem));
    this._unit = (InteractiveUnit) null;
    this.Release();
  }

  public void StateChangeEvent(object[] pars)
  {
  }

  private void GetAnyItem(int typeIndex, int categoryIndex, int rareLv, int amount, int arg5)
  {
    if (typeIndex != ItemType.RewardChest.GetHashCode())
      return;
    this.set();
  }

  private void set() => this.Onset().Forget();

  private async UniTaskVoid Onset()
  {
    this.Release();
    ItemData itemData = GameEntry.Lua.GetItemsByItemType(ItemType.RewardChest).OrderBy<ItemData, int>((Func<ItemData, int>) (item => item.ItemID)).FirstOrDefault<ItemData>();
    if (itemData == null)
      ;
    else
    {
      ItemSht itemSht = Singleton<ExcelDataLoader>.GetInstance().Get<ItemSht>(itemData.ItemID);
      if (itemSht == null)
        ;
      else
      {
        VoidRelicSht voidRelicSht = Singleton<ExcelDataLoader>.GetInstance().Get<VoidRelicSht>(itemSht.LinkChestID);
        if (voidRelicSht == null)
          ;
        else if (voidRelicSht.RewardBoxTextures.Length == 0)
          ;
        else if (voidRelicSht.RewardBoxTextures[0] == 0)
          ;
        else
        {
          int index = 0;
          foreach (int rewardBoxTexture in voidRelicSht.RewardBoxTextures)
          {
            string empty = string.Empty;
            ref string local = ref empty;
            if (ResourceSheetMananger.GetPath(rewardBoxTexture, ref local))
              ResourceManager.LoadAsset<Material>(AssetPathUtility.GetVFXMaterialAsset(empty), (CallBack<Material>) (material =>
              {
                this._materials.Add(material);
                if (this._unit == null || (UnityEngine.Object) this._unit.beObject == (UnityEngine.Object) null)
                  this.Release();
                else
                  ++index;
              }));
          }
          await this.CreateModel(voidRelicSht);
          await UniTask.WaitUntil((Func<bool>) (() => index == voidRelicSht.RewardBoxTextures.Length));
          if ((bool) (UnityEngine.Object) this._meshRenderer)
          {
            this._meshRenderer.materials = this._materials.ToArray();
            this._meshRenderer.gameObject.CustomActive(true);
            InitialModelShowSht initialModelShowSht = Singleton<ExcelDataLoader>.GetInstance().Get<InitialModelShowSht>(itemSht.ShowModeInitialValue);
            this._meshRenderer.transform.localScale = new Vector3(initialModelShowSht.MainSceneInteractionScale, initialModelShowSht.MainSceneInteractionScale, initialModelShowSht.MainSceneInteractionScale);
            if (initialModelShowSht.MainSceneInteractionAxis.Length == 3)
              this._meshRenderer.transform.position += this._meshRenderer.transform.TransformDirection(initialModelShowSht.MainSceneInteractionAxis[0], initialModelShowSht.MainSceneInteractionAxis[1], initialModelShowSht.MainSceneInteractionAxis[2]);
            if (initialModelShowSht.MainSceneInteractionRotation.Length == 3)
              this._meshRenderer.transform.rotation *= (Quaternion) quaternion.Euler(initialModelShowSht.MainSceneInteractionRotation[0], initialModelShowSht.MainSceneInteractionRotation[1], initialModelShowSht.MainSceneInteractionRotation[2]);
          }
          itemSht = (ItemSht) null;
        }
      }
    }
  }

  private async UniTaskVoid CreateModel(VoidRelicSht sht)
  {
    ChestAnimatorController animatorController = this;
    if (sht == null || sht.MainsenceModel <= 0)
      return;
    // ISSUE: reference to a compiler-generated method
    animatorController._entity = EntityExtension.ShowCommonEntity(sht.MainsenceModel, new TPSFramework.CreateBeObjectSuccessCallback(entity =>
    {
      entity.transform.SetParent(this._boxParent);
      entity.transform.localPosition = Vector3.zero;
      entity.transform.localRotation = Quaternion.identity;
      entity.transform.localScale    = new Vector3(0.4f, 0.4f, 0.4f);
      Transform exists = entity.transform.Find("DrawingBox_Material");
      if (!((UnityEngine.Object)exists))
        return;
      this.meshRenderer = exists.gameObject.GetCachedComponent<SkinnedMeshRenderer>();
    }));
    // ISSUE: reference to a compiler-generated method
    await UniTask.WaitUntil(new Func<bool>(()=>((UnityEngine.Object) this._meshRenderer != (UnityEngine.Object) null)));
  }

  private void Release()
  {
    foreach (object material in this._materials)
      ResourceManager.UnloadAsset(material);
    this._materials.Clear();
    if ((bool) (UnityEngine.Object) this._meshRenderer)
      this._meshRenderer.gameObject.CustomActive(false);
    if (this._entity == null)
      return;
    if ((UnityEngine.Object) this._entity.BeObject != (UnityEngine.Object) null && (UnityEngine.Object) this._entity.BeObject.gameObject != (UnityEngine.Object) null)
      EntityExtension.HideEntityWithLoading(this._entity.Id);
    this._entity = (CommonEntityData) null;
  }
}
