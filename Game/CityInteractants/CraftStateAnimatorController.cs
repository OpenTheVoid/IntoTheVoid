// Decompiled with JetBrains decompiler
// Type: CityInteractants.CraftStateAnimatorController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using TPSData;
using TPSFramework;
using UnityEngine;



#nullable disable
namespace CityInteractants;

public class CraftStateAnimatorController : IInteractionStateAnimatorControllerBase
{
  private InteractiveUnit _unit;
  private readonly Dictionary<int, CraftStateAnimatorController.Effect> craftDataList = new Dictionary<int, CraftStateAnimatorController.Effect>();
  private bool isCanF;
  private int state;
  private bool _hasFinish;
  private readonly int effectPrimeIfID = 61274123;
  private readonly Dictionary<int, int> effectList = new Dictionary<int, int>()
  {
    {
      0,
      61274096
    },
    {
      1,
      61274097
    },
    {
      2,
      61274098
    },
    {
      3,
      61274099
    },
    {
      4,
      61274100
    }
  };
  private static readonly string WeaponStr = "Weapon";
  private System.Collections.Generic.List<EffectData> List = new System.Collections.Generic.List<EffectData>();

  public void Register(InteractiveUnit unit)
  {
    this._unit = unit;
    GlobalEvent.AddEvent("InteractiveCraftStateChange", new EventHandle(this.StateChangeEvent));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this._unit, "OnCharacterEnter", new Action(this.OnCharacterEnter));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this._unit, "OnCharacterExit", new Action(this.OnCharacterExit));
    this._hasFinish = false;
    this.Set();
  }

  public void UnRegister(InteractiveUnit unit)
  {
    GlobalEvent.RemoveEvent("InteractiveCraftStateChange", new EventHandle(this.StateChangeEvent));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this._unit, "OnCharacterEnter", new Action(this.OnCharacterEnter));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this._unit, "OnCharacterExit", new Action(this.OnCharacterExit));
    this.ClearModel();
    this._unit = (InteractiveUnit) null;
  }

  private void Set()
  {
    this.isCanF = false;
    this.state = GameEntry.Lua.GetInteractionWorkState(35900001);
    this.SetPose();
    this.SetCraftModel();
  }

  private void OnCharacterEnter()
  {
    this.isCanF = true;
    this.SetPose();
  }

  private void OnCharacterExit()
  {
    this.isCanF = false;
    this.SetPose();
  }

  public void StateChangeEvent(params object[] pars)
  {
    this.state = (int) (long) pars[0];
    this.SetPose();
    this.SetCraftModel();
  }

  private void SetPose()
  {
    if (this._unit == null || (UnityEngine.Object) this._unit.beObject == (UnityEngine.Object) null)
      return;
    foreach (EffectData effectData in this.List)
      Singleton<EffectManager>.GetInstance().RecycleEffect(effectData);
    this.List.Clear();
    switch (this.state)
    {
      case 0:
        this._hasFinish = false;
        if (this.isCanF)
        {
          this._unit.beObject.SetPDAPose(true, 2);
          this.PlaySFX(0);
          this.ShowVFX(61233260, this._unit.beObject.transform.position, this._unit.beObject.gameObject, 750f);
          this.ShowVFX(61233261, this._unit.beObject.transform.position, this._unit.beObject.gameObject, -1f);
          break;
        }
        this._unit.beObject.SetPDAPose(true, 1);
        this.PlaySFX(1);
        this.ShowVFX(61233262, this._unit.beObject.transform.position, this._unit.beObject.gameObject, 750f);
        this.ShowVFX(61233259, this._unit.beObject.transform.position, this._unit.beObject.gameObject, -1f);
        break;
      case 1:
        this._hasFinish = false;
        if (this.isCanF)
        {
          this._unit.beObject.SetPDAPose(true, 4);
          this.PlaySFX(2);
          this.ShowVFX(61233260, this._unit.beObject.transform.position, this._unit.beObject.gameObject, 750f);
          this.ShowVFX(61233261, this._unit.beObject.transform.position, this._unit.beObject.gameObject, -1f);
          this.ShowVFX(61233257, this._unit.beObject.GetPointPos(TPSData.PointType.point1), this._unit.beObject.GetPointGameObject(TPSData.PointType.point1), -1f);
          this.ShowVFX(61233257, this._unit.beObject.GetPointPos(TPSData.PointType.point2), this._unit.beObject.GetPointGameObject(TPSData.PointType.point2), -1f);
          break;
        }
        this._unit.beObject.SetPDAPose(true, 3);
        this.StopSFX(2);
        this.ShowVFX(61233262, this._unit.beObject.transform.position, this._unit.beObject.gameObject, 750f);
        this.ShowVFX(61233259, this._unit.beObject.transform.position, this._unit.beObject.gameObject, -1f);
        break;
      case 2:
        if (this._hasFinish)
        {
          if (this.isCanF)
          {
            this.ShowVFX(61233260, this._unit.beObject.transform.position, this._unit.beObject.gameObject, 750f);
            this.ShowVFX(61233261, this._unit.beObject.transform.position, this._unit.beObject.gameObject, -1f);
            break;
          }
          this.ShowVFX(61233262, this._unit.beObject.transform.position, this._unit.beObject.gameObject, 750f);
          this.ShowVFX(61233259, this._unit.beObject.transform.position, this._unit.beObject.gameObject, -1f);
          break;
        }
        this._hasFinish = true;
        this._unit.beObject.SetPDAPose(true, 6);
        this.StopSFX(2);
        this.PlaySFX(3);
        this.ShowVFX(61233260, this._unit.beObject.transform.position, this._unit.beObject.gameObject, 750f);
        this.ShowVFX(61233261, this._unit.beObject.transform.position, this._unit.beObject.gameObject, -1f);
        this.ShowVFX(61233264, this._unit.beObject.GetPointPos(TPSData.PointType.point1), this._unit.beObject.GetPointGameObject(TPSData.PointType.point1), -1f);
        this.ShowVFX(61233264, this._unit.beObject.GetPointPos(TPSData.PointType.point2), this._unit.beObject.GetPointGameObject(TPSData.PointType.point2), -1f);
        this.ShowVFX(61233258, this._unit.beObject.GetPointPos(TPSData.PointType.point3), this._unit.beObject.GetPointGameObject(TPSData.PointType.point3), -1f);
        break;
    }
  }

  private void PlaySFX(int index)
  {
    Singleton<AudioManager>.instance.PlayBeUnitVoice(61250132, this._unit.ExcelID, this._unit.beObject.GetPointGameObject(TPSData.PointType.Null), index);
  }

  private void StopSFX(int index)
  {
    Singleton<AudioManager>.instance.PlayBeUnitVoice(61250213, this._unit.ExcelID, this._unit.beObject.GetPointGameObject(TPSData.PointType.Null), index);
  }

  private void ShowVFX(int effectID, Vector3 pos, GameObject followObject, float effectTimer)
  {
    if (effectID == 0)
      return;
    EffectCompose compose = new EffectCompose()
    {
      ExcelID = effectID,
      Position = pos,
      Rotation = Quaternion.identity,
      Independent = true,
      ForceFollow = true,
      FollowRotation = true,
      Parent = (GameObject) null,
      ForceFollowObject = followObject,
      DurationTime = effectTimer / 1000f,
      Scale = Vector3.one * 0.7f
    };
    this.List.Add(Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose));
  }

  private void SetCraftModel()
  {
    if (this._unit == null || (UnityEngine.Object) this._unit.beObject == (UnityEngine.Object) null)
      return;
    Dictionary<int, long> craftWorkList = GameEntry.Lua.GetCraftWorkList();
    System.Collections.Generic.List<(ItemSht, long)> source = new System.Collections.Generic.List<(ItemSht, long)>();
    foreach (KeyValuePair<int, long> keyValuePair in craftWorkList)
    {
      ItemSht itemSht = Singleton<ExcelDataLoader>.instance.Get<ItemSht>(keyValuePair.Key);
      if (itemSht != null)
        source.Add((itemSht, keyValuePair.Value));
    }
    System.Collections.Generic.List<(ItemSht, long)> list = source.OrderByDescending<(ItemSht, long), int>((Func<(ItemSht, long), int>) (tuple => tuple.Item1.Rare)).ToList<(ItemSht, long)>();
    (ItemSht, long) valueTuple1 = default;
    (ItemSht, long) valueTuple2 = default;
    long timeMilliseconds = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    foreach ((ItemSht, long) tuple in list)
    {
      if (tuple.Item2 <= timeMilliseconds)
      {
        CraftSht craftSht = Singleton<ExcelDataLoader>.GetInstance().Get<CraftSht>(tuple.Item1.LinkID);
        if (craftSht != null)
        {
          ItemSht itemSht1 = Singleton<ExcelDataLoader>.GetInstance().Get<ItemSht>(craftSht.CraftItem);
          if (itemSht1 != null)
          {
            if (itemSht1.ItemType == ItemType.Weapon)
            {
              valueTuple1 = tuple;
              break;
            }
            (ItemSht itemSht2, long num) = valueTuple2;
            if (itemSht2 == null && num == 0L)
              valueTuple2 = tuple;
          }
        }
      }
    }
    (ItemSht, long) valueTuple3 = default;
    (ItemSht itemSht3, long num1) = valueTuple1;
    if (itemSht3 != null || num1 != 0L)
    {
      valueTuple3 = valueTuple1;
    }
    else
    {
      (ItemSht itemSht4, long num2) = valueTuple2;
      if (itemSht4 != null || num2 != 0L)
        valueTuple3 = valueTuple2;
    }
    (ItemSht itemSht5, long num3) = valueTuple3;
    if (itemSht5 == null && num3 == 0L)
    {
      this.ClearModel();
    }
    else
    {
      if (valueTuple3.Item1.ItemType != ItemType.Blueprint)
        return;
      CraftSht craftSht = Singleton<ExcelDataLoader>.GetInstance().Get<CraftSht>(valueTuple3.Item1.LinkID);
      ItemSht sht = Singleton<ExcelDataLoader>.GetInstance().Get<ItemSht>(craftSht.CraftItem);
      if (craftSht.BlueprintCategory == BlueprintCategory.WeaponBlueprint)
        this.CreateModel(Singleton<ExcelDataLoader>.GetInstance().Get<WeaponSht>(sht.LinkID).ShowModel, sht);
      else
        this.CreateModel(61233263, sht);
    }
  }

  private void CreateModel(int resID, ItemSht sht)
  {
    if (this.craftDataList.ContainsKey(resID))
      return;
    this.ClearModel();
    GameObject pointObjByName = this._unit.beObject.GetPointObjByName(CraftStateAnimatorController.WeaponStr);
    Vector3 position = pointObjByName.transform.position;
    Vector3 eulerAngles = pointObjByName.transform.transform.eulerAngles;
    CommonEntityData _modelEffect = EntityExtension.ShowCommonEntity(resID, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
    {
      entity.transform.position = position;
      if (sht.ShowModeInitialValue <= 0)
        return;
      InitialModelShowSht initialModelShowSht = Singleton<ExcelDataLoader>.GetInstance().Get<InitialModelShowSht>(sht.ShowModeInitialValue);
      float interactionScale = initialModelShowSht.MainSceneInteractionScale;
      entity.transform.localScale = new Vector3(interactionScale, interactionScale, interactionScale);
      if (initialModelShowSht.MainSceneInteractionAxis.Length == 3)
      {
        Vector3 direction = new Vector3(initialModelShowSht.MainSceneInteractionAxis[0], initialModelShowSht.MainSceneInteractionAxis[1], initialModelShowSht.MainSceneInteractionAxis[2]);
        entity.transform.position += entity.transform.TransformDirection(direction);
      }
      if (initialModelShowSht.MainSceneInteractionRotation.Length != 3)
        return;
      entity.transform.eulerAngles = eulerAngles;
      entity.transform.eulerAngles += new Vector3(initialModelShowSht.MainSceneInteractionRotation[0], initialModelShowSht.MainSceneInteractionRotation[1], initialModelShowSht.MainSceneInteractionRotation[2]);
    }));
    resID = sht.PrimeIf == 1 ? this.effectPrimeIfID : this.effectList[sht.Rare];
    CommonEntityData _lightEffect = EntityExtension.ShowCommonEntity(resID, (TPSFramework.CreateBeObjectSuccessCallback) (entity => entity.transform.position = position));
    CraftStateAnimatorController.Effect effect = new CraftStateAnimatorController.Effect(_modelEffect, _lightEffect);
    this.craftDataList.Add(resID, effect);
  }

  private void ClearModel()
  {
    foreach (KeyValuePair<int, CraftStateAnimatorController.Effect> craftData in this.craftDataList)
    {
      if ((UnityEngine.Object) craftData.Value.lightEffect.BeObject != (UnityEngine.Object) null && (UnityEngine.Object) craftData.Value.lightEffect.BeObject.gameObject != (UnityEngine.Object) null)
        EntityExtension.HideEntityWithLoading(craftData.Value.lightEffect.Id);
      if ((UnityEngine.Object) craftData.Value.modelEffect.BeObject != (UnityEngine.Object) null && (UnityEngine.Object) craftData.Value.modelEffect.BeObject.gameObject != (UnityEngine.Object) null)
        EntityExtension.HideEntityWithLoading(craftData.Value.modelEffect.Id);
    }
    this.craftDataList.Clear();
  }

  private struct Effect(CommonEntityData _modelEffect, CommonEntityData _lightEffect)
  {
    public CommonEntityData modelEffect = _modelEffect;
    public CommonEntityData lightEffect = _lightEffect;
  }

  public enum MakeState
  {
    UnMake = 1,
    UnMakeCanF = 2,
    Make = 3,
    MakeCanF = 4,
    MakeFinish = 5,
    MakeFinishCanF = 6,
  }
}
