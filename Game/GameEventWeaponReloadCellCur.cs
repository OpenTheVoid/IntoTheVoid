// Decompiled with JetBrains decompiler
// Type: GameEventWeaponReloadCellCur
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.GameEvent;
using UnityEngine;

#nullable disable
public class GameEventWeaponReloadCellCur : GameEventWeaponReloadUIBase
{
  private float ammoRatio;

  public override void Init(BaseUnit baseUnit)
  {
    base.Init(baseUnit);
    this.StartUpdate();
  }

  public override void UnInit()
  {
    base.UnInit();
    if (!(bool) (Object) this.image)
      return;
    this.image.fillAmount = this.ammoRatio;
  }

  protected override void LateUpdate(float deltaTime)
  {
    if ((this._lastCurAmmo != this._curAmmo || this._lastMaxAmmo != this._maxAmmo) && this._maxAmmo != 0)
    {
      if ((bool) (Object) this.image)
        this.image.fillAmount = (float) this._curAmmo / (float) this._maxAmmo * this.ammoRatio;
      this._lastCurAmmo = this._curAmmo;
      this._lastMaxAmmo = this._maxAmmo;
    }
    if (this.isReload && this._curAmmo == this._maxAmmo)
      this.isReload = false;
    base.LateUpdate(deltaTime);
  }

  protected override void OnLoadReloadUI()
  {
    base.OnLoadReloadUI();
    if (!(bool) (Object) this.image)
      return;
    this.ammoRatio = this.image.fillAmount;
  }
}
