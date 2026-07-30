// Decompiled with JetBrains decompiler
// Type: TPSFramework.FalterBarEntityObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using EnergyBarToolkit;
using Opsive.Shared.Game;
using TPS.RunTime;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace TPSFramework;

public class FalterBarEntityObject : BarEntityObjectBase
{
  private EnergyBar _falterBar;
  private EnergyBarFollowObject _barFollow;
  private FilledRendererUGUI _rendererUGUI;
  private Image _falterUVEffect;
  private Image _falterRealCd;
  private Animator _falterAnimator;
  private Tweener _falterCdTween;
  private static readonly int FalterFull = Animator.StringToHash(nameof (FalterFull));
  private static readonly int FalterRealCd = Animator.StringToHash("FalterRealCD");
  private float oldPer = -1f;
  private float oldMax = -1f;
  private float oldAnimPer = -1f;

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
    Transform transform = this.transform.Find("Root");
    if ((Object) transform == (Object) null)
    {
      LogManager.LogError($"僵直条预制体{this.Id} 缺少Root");
    }
    else
    {
      this._rendererUGUI = transform.GetComponent<FilledRendererUGUI>();
      this._barFollow = this.transform.GetComponent<EnergyBarFollowObject>();
      this._falterBar = transform.gameObject.SafeAddComponent<EnergyBar>();
      this._falterAnimator = transform.GetComponent<Animator>();
      this._falterUVEffect = transform.Find("UVEffect")?.GetComponent<Image>();
      this._falterRealCd = transform.Find("FalterRealCD")?.GetComponent<Image>();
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
    if (!(bool) (Object) canvas)
      return;
    this._barFollow.canvas = GameObjectExtensions.GetCachedComponent<Canvas>(canvas.gameObject);
  }

  public override void OnObjectCreate()
  {
    base.OnObjectCreate();
    this.Visible = false;
    if ((Object) this._rendererUGUI != (Object) null)
      this._rendererUGUI.ShowBar();
    this.SetValueF(0.0f);
    this.transform.localScale = Vector3.zero;
  }

  public override void SetFadeAnimation()
  {
    if ((Object) this._rendererUGUI != (Object) null)
      this._rendererUGUI.HideBar();
    Singleton<BarDataManager>.instance.RemoveDelay(this.Entity.Id);
  }

  public void SetHpColor(Color hpColor) => this._rendererUGUI.spriteBarColor = hpColor;

  public void SetBarSprite(Sprite sprite)
  {
    if (!((Object) sprite != (Object) null))
      return;
    this._rendererUGUI.spriteBar = sprite;
  }

  public override void SetValueF(float percent)
  {
    if ((double) this.oldPer == (double) percent)
      return;
    this.oldPer = percent;
    this._falterBar.ValueF = percent;
  }

  public override void UpdateScale(Vector3 scale) => this.transform.localScale = scale;

  public override void SetValueMax(int maxNum)
  {
    if ((Object) this._falterBar == (Object) null || (double) this.oldMax == (double) maxNum)
      return;
    this.oldMax = (float) maxNum;
    this.oldPer = -1f;
    this._falterBar.SetValueMax(maxNum);
  }

  public void SetFalterAnim(float percent)
  {
    if ((double) this.oldAnimPer == (double) percent)
      return;
    this.oldAnimPer = percent;
    if ((bool) (Object) this._falterUVEffect)
      this._falterUVEffect.fillAmount = percent;
    if ((Object) this._falterAnimator == (Object) null || !this._falterAnimator.enabled || (double) percent < 1.0)
      return;
    this._falterAnimator.SetTrigger(FalterBarEntityObject.FalterFull);
  }

  public void SetFalterEndAnim(float duration)
  {
    if ((bool) (Object) this._falterAnimator && this._falterAnimator.enabled)
      this._falterAnimator.SetTrigger(FalterBarEntityObject.FalterRealCd);
    if (!(bool) (Object) this._falterRealCd)
      return;
    if (this._falterCdTween == null)
      this._falterCdTween = TweenSettingsExtensions.SetAutoKill<Tweener>(DOTween.To((DOSetter<float>) (x =>
      {
        if (!(bool) (Object) this._falterRealCd)
          return;
        this._falterRealCd.fillAmount = x;
      }), 1f, 0.0f, duration), false);
    TweenExtensions.Restart((Tween) this._falterCdTween);
  }

  public override void SetOffset(Vector3 offset) => this._barFollow.offset = offset;

  protected internal override void OnHide(bool isShutdown, object userData)
  {
    if ((bool) (Object) this._rendererUGUI)
      this._rendererUGUI.ResetFillValue();
    if ((Object) this._falterBar != (Object) null)
      this._falterBar.OnHide(isShutdown, userData);
    if ((bool) (Object) this._falterUVEffect)
      this._falterUVEffect.fillAmount = 0.0f;
    if ((bool) (Object) this._falterRealCd)
      this._falterRealCd.fillAmount = 0.0f;
    if ((bool) (Object) this._falterAnimator)
    {
      this._falterAnimator.ResetTrigger(FalterBarEntityObject.FalterFull);
      this._falterAnimator.ResetTrigger(FalterBarEntityObject.FalterRealCd);
    }
    if ((bool) (Object) this._falterRealCd)
    {
      this._falterRealCd.fillAmount = 0.0f;
      Tweener falterCdTween = this._falterCdTween;
      if (falterCdTween != null)
        TweenExtensions.Kill((Tween) falterCdTween);
      this._falterCdTween = (Tweener) null;
    }
    base.OnHide(isShutdown, userData);
  }

  protected internal override void OnRecycle()
  {
    if ((Object) this.gameObject != (Object) null)
      this.gameObject.SetActive(false);
    base.OnRecycle();
  }

  protected override void InternalSetVisible(bool visible)
  {
    if ((Object) this._falterBar != (Object) null)
      this._falterBar.enabled = visible;
    if ((Object) this._barFollow != (Object) null)
      this._barFollow.enabled = visible;
    if ((Object) this._rendererUGUI != (Object) null)
      this._rendererUGUI.enabled = visible;
    if ((Object) this._falterAnimator != (Object) null)
      this._falterAnimator.enabled = visible;
    this.gameObject.UICustomActive(visible);
  }

  protected override bool IsPossiblyVisible()
  {
    return (Object) this._barFollow == (Object) null || this._barFollow.IsPossiblyVisible();
  }
}
