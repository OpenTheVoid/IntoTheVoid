// Decompiled with JetBrains decompiler
// Type: UIMagazine
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPS.RunTime;
using UnityEngine.UI;

#nullable disable
public class UIMagazine : BaseUIObject
{
  private Image _uiAmmo;

  public override void OnObjectCreate()
  {
    this._uiAmmo = this.transform.Find("Ammo")?.GetComponent<Image>();
    this._uiAmmo.fillAmount = 1f;
    Opsive.Shared.Events.EventHandler.RegisterEvent<CharacterUnit, int, int>("UIReloadMagazine", new Action<CharacterUnit, int, int>(this.OnReloadMagazine));
    base.OnObjectCreate();
  }

  public override void OnObjectRecycle()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<CharacterUnit, int, int>("UIReloadMagazine", new Action<CharacterUnit, int, int>(this.OnReloadMagazine));
    base.OnObjectRecycle();
  }

  private void OnReloadMagazine(CharacterUnit character, int curCount, int maxCount)
  {
    this._uiAmmo.fillAmount = (float) curCount / (float) maxCount;
  }
}
