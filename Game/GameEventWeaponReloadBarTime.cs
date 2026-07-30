// Decompiled with JetBrains decompiler
// Type: GameEventWeaponReloadBarTime
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using TPSData;
using UnityEngine;

#nullable disable
public class GameEventWeaponReloadBarTime : GameEventWeaponReloadUIBase
{
  private float ammoRatio;
  private Tween reloadTween;

  public override void Init(BaseUnit baseUnit)
  {
    base.Init(baseUnit);
    this.StartUpdate();
  }

  public override void UnInit()
  {
    base.UnInit();
    if (this.reloadTween != null && TweenExtensions.IsActive(this.reloadTween))
      TweenExtensions.Kill(this.reloadTween);
    this.reloadTween = (Tween) null;
    if (!(bool) (Object) this.image)
      return;
    this.image.fillAmount = this.ammoRatio;
  }

  protected override void LateUpdate(float deltaTime)
  {
    if ((this._lastCurAmmo != this._curAmmo || this._lastMaxAmmo != this._maxAmmo) && this._maxAmmo != 0)
    {
      if ((bool) (Object) this.image && !this.isReload)
        this.image.fillAmount = (float) this._curAmmo / (float) this._maxAmmo * this.ammoRatio;
      this._lastCurAmmo = this._curAmmo;
      this._lastMaxAmmo = this._maxAmmo;
    }
    base.LateUpdate(deltaTime);
  }

  protected override void OnLoadReloadUI()
  {
    base.OnLoadReloadUI();
    if (!(bool) (Object) this.image)
      return;
    this.ammoRatio = this.image.fillAmount;
  }

  protected override void UIShowReload(bool isStart)
  {
    base.UIShowReload(isStart);
    if (this.reloadTween != null && TweenExtensions.IsActive(this.reloadTween))
      TweenExtensions.Kill(this.reloadTween);
    this.reloadTween = (Tween) null;
    if (!this.isReload)
      return;
    float duration = (float) ((double) this.characterUnit.GetAttrValue(AttributeType.ReloadTime, AttributeStateType.Final, false) * (double) this.characterUnit.weaponSht.RealReloadRatio / 1000.0);
    if ((double) duration > 0.0)
    {
      this.reloadTween = (Tween) TweenSettingsExtensions.SetAutoKill<Tweener>(TweenSettingsExtensions.OnComplete<Tweener>(DOTween.To((DOSetter<float>) (x => this.image.fillAmount = x), 0.0f, this.ammoRatio, duration), (TweenCallback) (() => this.isReload = false)), false);
      TweenExtensions.Play<Tween>(this.reloadTween);
    }
    else
      this.isReload = false;
  }
}
