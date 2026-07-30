// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventUIPrice
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TMPro;
using TPSFramework;
using UnityEngine;
using UnityGameFramework.Runtime;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventUIPrice : IGameEvent
{
  private readonly int _resID;
  private EntityUnit _entityUnit;
  private Entity _uiPrice;

  public GameEventUIPrice(int resID) => this._resID = resID;

  public override bool AllowMultiple => false;

  public override string GameEventTag => nameof (GameEventUIPrice);

  public override void Init(BaseUnit baseUnit)
  {
    this.target = baseUnit;
    this._entityUnit = this.target as EntityUnit;
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this._entityUnit, "UIDestroyPriceComponent", new Action(this.UIPriceComponentOnExit));
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool, Vector3, string, int>((object) this._entityUnit, "UIPriceComponentOnEnter", new Action<bool, Vector3, string, int>(this.UIPriceComponentOnEnter));
  }

  public override void UnInit()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this._entityUnit, "UIDestroyPriceComponent", new Action(this.UIPriceComponentOnExit));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool, Vector3, string, int>((object) this._entityUnit, "UIPriceComponentOnEnter", new Action<bool, Vector3, string, int>(this.UIPriceComponentOnEnter));
  }

  private async void UIPriceComponentOnEnter(
    bool bHiddenU,
    Vector3 pos,
    string des,
    int dynamicPrice)
  {
    GameObject entity = this._entityUnit.beObject.gameObject;
    int num = dynamicPrice;
    string priceDes = num >= 0 ? num.ToString() : "";
    if (bHiddenU)
    {
      entity = (GameObject) null;
      priceDes = (string) null;
    }
    else
    {
      if ((UnityEngine.Object) this._uiPrice == (UnityEngine.Object) null)
        this._uiPrice = await EntityExtension.ShowCommonEntityAsync(this._resID);
      if ((UnityEngine.Object) this._uiPrice == (UnityEngine.Object) null)
      {
        entity = (GameObject) null;
        priceDes = (string) null;
      }
      else
      {
        this._uiPrice.transform.SetParent(entity.transform);
        this._uiPrice.transform.localPosition = pos;
        TextMeshPro textMeshPro = this._uiPrice.gameObject.SafeAddComponent<TextMeshPro>();
        if (string.IsNullOrEmpty(des))
          textMeshPro.text = priceDes.ToString();
        else if (string.IsNullOrEmpty(priceDes))
          textMeshPro.text = des;
        else
          textMeshPro.text = string.Format(des, (object) priceDes);
        this._uiPrice.gameObject.SafeAddComponent<WorldUILookAtCamera>().SetCamera(Singleton<CameraManager>.instance.MainCamera.transform);
        entity = (GameObject) null;
        priceDes = (string) null;
      }
    }
  }

  private void UIPriceComponentOnExit()
  {
    if (!((UnityEngine.Object) this._uiPrice != (UnityEngine.Object) null))
      return;
    EntityExtension.HideEntityWithLoading(this._uiPrice.Id);
    this._uiPrice = (Entity) null;
  }
}
