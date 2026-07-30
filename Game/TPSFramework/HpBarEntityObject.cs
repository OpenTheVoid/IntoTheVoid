// Decompiled with JetBrains decompiler
// Type: TPSFramework.HpBarEntityObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EnergyBarToolkit;
using GameFramework;
using Opsive.Shared.Game;
using Sirenix.Utilities;
using System.Collections.Generic;
using TMPro;
using TPS.RunTime;
using TPSData;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace TPSFramework;

public class HpBarEntityObject : BarEntityObjectBase
{
  private EnergyBarFollowObject _barFollow;
  private SpawnerBar _hpBar;
  private SpawnerBar _shieldBar;
  private Transform _dotPanel;
  private Image _leftIcon;
  private Transform _buffPanel;
  private GameObject _frameObj;
  private Image _frameIcon;
  private TMP_Text _textLevel;
  private TMP_Text _textHp;
  private HpBarPlayableAnimator _animator;
  private Dictionary<ElementFlag, DotIconData> dotIcons;
  private Dictionary<int, BuffIconData> buffIcons;

  private Camera mainCamera => Singleton<CameraManager>.instance.MainCamera;

  protected internal override void OnInit(object userData)
  {
    base.OnInit(userData);
    this.FindComponent();
  }

  protected override void OnShowAfter(object userData)
  {
    if (!(userData is BarEntityData barEntityData))
      return;
    this.gameObject.SetActive(true);
    this.entityData = (CommonEntityData) barEntityData;
    barEntityData.BeObject = (CommonEntityObject) this;
    this.CachedTransform.SetLocalPositionAndRotation(this.entityData.Position, this.entityData.Rotation);
    this.OnObjectCreate();
    CreateBeObjectSuccessCallback onShowEntity = barEntityData.OnShowEntity;
    if (onShowEntity == null)
      return;
    onShowEntity((CommonEntityObject) this);
  }

  private void FindComponent()
  {
    Transform target = this.transform.Find("Root");
    if ((UnityEngine.Object) target == (UnityEngine.Object) null)
    {
      LogManager.LogError($"血条预制体{this.Id} 缺少Root");
    }
    else
    {
      Transform parent1 = target.Find("HpBar");
      if ((bool) (UnityEngine.Object) parent1)
      {
        this._hpBar = new SpawnerBar();
        this._hpBar.FindComponent(parent1);
      }
      Transform parent2 = target.Find("ShieldBar");
      if ((bool) (UnityEngine.Object) parent2)
      {
        this._shieldBar = new SpawnerBar();
        this._shieldBar.FindComponent(parent2);
      }
      if (this._animator == null)
        this._animator = target.gameObject.GetComponent<HpBarPlayableAnimator>();
      if ((bool) (UnityEngine.Object) this._animator)
        this._animator.Init(target);
      this._frameObj = target.Find("Frame")?.gameObject;
      if ((bool) (UnityEngine.Object) this._frameObj)
        this._frameIcon = this._frameObj.GetComponent<Image>();
      this._textLevel = target.Find("LevelTextDi/LevelText")?.GetComponent<TMP_Text>();
      this._textHp = target.Find("Text")?.GetComponent<TMP_Text>();
      this._dotPanel = target.Find("BUFFPanel");
      this._leftIcon = target.Find("Prefix")?.GetComponent<Image>();
      if ((bool) (UnityEngine.Object) this._leftIcon)
        this._leftIcon.gameObject.CustomActive(false);
      this._buffPanel = target.Find("AffixBUFFPanel");
      this.transform.localScale = Vector3.one;
    }
  }

  public override void InitFollowObject(GameObject followObject, Vector3 offset, Transform canvas)
  {
    this._barFollow = this.gameObject.SafeAddComponent<EnergyBarFollowObject>();
    this._barFollow.enabled = true;
    this._barFollow.SetCamera(this.mainCamera);
    this._barFollow.followObject = followObject;
    this._barFollow.offset = offset;
    this._barFollow.updateLookupReference = false;
    if (!(bool) (UnityEngine.Object) canvas)
      return;
    this._barFollow.canvas = GameObjectExtensions.GetCachedComponent<Canvas>(canvas.gameObject);
  }

  public override void OnObjectCreate()
  {
    base.OnObjectCreate();
    this.Visible = false;
    this._hpBar?.OnObjectCreate();
    this._shieldBar?.OnObjectCreate();
    this.transform.localScale = Vector3.zero;
    if ((bool) (UnityEngine.Object) this._textLevel)
      this._textLevel.transform.parent.gameObject.CustomActive(true);
    if ((bool) (UnityEngine.Object) this._textHp)
      this._textHp.gameObject.CustomActive(true);
    if ((bool) (UnityEngine.Object) this._frameObj)
      this._frameObj.CustomActive(true);
    this.dotIcons = IDictionaryPool<ElementFlag, DotIconData>.Get();
    this.buffIcons = IDictionaryPool<int, BuffIconData>.Get();
  }

  public override void OnObjectRecycle() => this.ClearData();

  public override void OnBeforeDestroy() => this.ClearData();

  private void ClearData()
  {
    if (this.dotIcons != null)
    {
      foreach (DotIconData reference in this.dotIcons.Values)
      {
        if (reference != null)
          ((IReference) reference).Release();
      }
      IDictionaryPool<ElementFlag, DotIconData>.Release(this.dotIcons);
      this.dotIcons = (Dictionary<ElementFlag, DotIconData>) null;
    }
    if (this.buffIcons == null)
      return;
    foreach (BuffIconData reference in this.buffIcons.Values)
    {
      if (reference != null)
        ((IReference) reference).Release();
    }
    IDictionaryPool<int, BuffIconData>.Release(this.buffIcons);
    this.buffIcons = (Dictionary<int, BuffIconData>) null;
  }

  public override void SetFadeAnimation()
  {
    this._hpBar?.HideBar();
    this._shieldBar?.HideBar();
    int id = this.Entity.Id;
    if (this.Visible && (bool) (UnityEngine.Object) this._animator)
      this._animator.PlayAnimation(AnimationType.Dead, (System.Action) (() => Singleton<BarDataManager>.instance.RemoveDelay(id)));
    else
      Singleton<BarDataManager>.instance.RemoveDelay(id);
  }

  public void SetHpColor(Color color) => this._hpBar?.SetColor(color);

  public void SetShieldColor(Color color) => this._shieldBar?.SetColor(color);

  public void ChangeValueLvText(int iLevel)
  {
    if (!((UnityEngine.Object) this._textLevel != (UnityEngine.Object) null))
      return;
    this._textLevel.text = iLevel.ToString() ?? "";
  }

  public override void SetValueF(float value) => this._hpBar?.SetValueF(value);

  public void SetShieldValueF(float value) => this._shieldBar?.SetValueF(value);

  public override void SetValueMax(int maxNum)
  {
    SpawnerBar hpBar = this._hpBar;
    if ((hpBar != null ? (hpBar.SetValueMax(maxNum) ? 1 : 0) : 0) == 0)
      return;
    this.ResetWidth();
  }

  public void SetShieldValueMax(int maxNum)
  {
    SpawnerBar shieldBar = this._shieldBar;
    if ((shieldBar != null ? (shieldBar.SetValueMax(maxNum) ? 1 : 0) : 0) == 0)
      return;
    this.ResetWidth();
  }

  private void ResetWidth()
  {
    SpawnerBar hpBar1 = this._hpBar;
    double num1 = hpBar1 != null ? (double) hpBar1.GetWidth() : 0.0;
    SpawnerBar shieldBar1 = this._shieldBar;
    double num2 = shieldBar1 != null ? (double) shieldBar1.GetWidth() : 0.0;
    float num3 = (float) (num1 + num2);
    SpawnerBar hpBar2 = this._hpBar;
    float num4 = hpBar2 != null ? (float) hpBar2.GetValueMax() : 0.0f;
    SpawnerBar shieldBar2 = this._shieldBar;
    float num5 = shieldBar2 != null ? (float) shieldBar2.GetValueMax() : 0.0f;
    float num6 = num4 + num5;
    if ((double) num6 != 0.0)
    {
      this._hpBar?.SetWidth(num4 / num6 * num3);
      this._shieldBar?.SetWidth(num5 / num6 * num3);
    }
    else
    {
      this._hpBar?.SetWidth(0.0f);
      this._shieldBar?.SetWidth(0.0f);
    }
  }

  public override void UpdateScale(Vector3 scale) => this.transform.localScale = scale;

  public void SetHpShinePoint(float percent)
  {
    if (this._hpBar == null || !this._hpBar.SetShinePoint(percent) || !(bool) (UnityEngine.Object) this._animator)
      return;
    this._animator.PlayAnimation(AnimationType.Hp, (System.Action) null);
  }

  public void SetShieldShinePoint(float percent)
  {
    if (this._shieldBar == null || !this._shieldBar.SetShinePoint(percent) || !(bool) (UnityEngine.Object) this._animator)
      return;
    this._animator.PlayAnimation(AnimationType.Shield, (System.Action) null);
  }

  public override void SetOffset(Vector3 offset) => this._barFollow.offset = offset;

  public void SetHpText(string text)
  {
    if (!(bool) (UnityEngine.Object) this._textHp)
      return;
    this._textHp.text = text;
  }

  public void UpdateDotIcon(ElementFlag elementFlag, int buffLayer)
  {
    if ((UnityEngine.Object) this._dotPanel == (UnityEngine.Object) null || this.dotIcons == null)
      return;
    DotIconData dotIconData;
    if (this.dotIcons.TryGetValue(elementFlag, out dotIconData))
    {
      dotIconData.Update(buffLayer);
    }
    else
    {
      DotIconData dotIcon = Singleton<BuffIconManager>.GetInstance().CreateDotIcon(this._dotPanel, elementFlag, buffLayer);
      this.dotIcons.Add(elementFlag, dotIcon);
    }
  }

  public void UpdateLeft(BuffUnit buffUnit)
  {
    if ((UnityEngine.Object) this._leftIcon == (UnityEngine.Object) null)
      return;
    this._leftIcon.gameObject.CustomActive(false);
    this._leftIcon.SetSprite(buffUnit.BuffSht.Icon, (System.Action) (() => this._leftIcon.gameObject.CustomActive(true)));
  }

  public void UpdateBuffIcon(BuffUnit buffUnit)
  {
    bool flag = buffUnit.BuffSht.BuffType == BuffType.Debuff;
    if (flag && (UnityEngine.Object) this._dotPanel == (UnityEngine.Object) null || !flag && (UnityEngine.Object) this._buffPanel == (UnityEngine.Object) null || this.buffIcons == null)
      return;
    BuffIconData buffIconData;
    if (this.buffIcons.TryGetValue(buffUnit.ExcelID, out buffIconData))
    {
      buffIconData.Update(buffUnit.buffLayer);
    }
    else
    {
      BuffIconData buffIcon = Singleton<BuffIconManager>.GetInstance().CreateBuffIcon(flag ? this._dotPanel : this._buffPanel, buffUnit.BuffSht.Icon, buffUnit.buffLayer);
      this.buffIcons.Add(buffUnit.ExcelID, buffIcon);
    }
  }

  public void ChangeFrameColor(BuffUnit buffUnit)
  {
    if (!(bool) (UnityEngine.Object) this._frameIcon)
      return;
    BuffTag[] buffTag = buffUnit.BuffTag;
    if (LinqExtensions.IsNullOrEmpty<BuffTag>((IList<BuffTag>) buffTag))
      return;
    for (int index = 0; index < buffTag.Length; ++index)
    {
      Color color;
      if (GameConfigUtilities.BuffHpBarColor.TryGetValue(buffTag[index], out color))
        this._frameIcon.color = color;
    }
  }

  protected internal override void OnHide(bool isShutdown, object userData)
  {
    this._hpBar?.OnHide(isShutdown, userData);
    this._shieldBar?.OnHide(isShutdown, userData);
    if ((bool) (UnityEngine.Object) this._animator)
      this._animator.StopAnimation(isShutdown);
    base.OnHide(isShutdown, userData);
  }

  protected internal override void OnRecycle()
  {
    if ((bool) (UnityEngine.Object) this.gameObject)
      this.gameObject.SetActive(false);
    base.OnRecycle();
  }

  protected override void InternalSetVisible(bool visible)
  {
    this._hpBar?.SetEnable(visible);
    this._shieldBar?.SetEnable(visible);
    if ((UnityEngine.Object) this._barFollow != (UnityEngine.Object) null)
      this._barFollow.enabled = visible;
    if ((UnityEngine.Object) this._animator != (UnityEngine.Object) null)
      this._animator.enabled = visible;
    this.gameObject.UICustomActive(visible);
  }

  protected override bool IsPossiblyVisible()
  {
    return (UnityEngine.Object) this._barFollow == (UnityEngine.Object) null || this._barFollow.IsPossiblyVisible();
  }
}
