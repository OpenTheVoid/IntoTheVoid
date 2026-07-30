// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SightComponentCache
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Component;
using DG.Tweening;
using DG.Tweening.Core;
using Sirenix.Utilities;
using System.Collections.Generic;
using TPSData;
using TPSFramework;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace TPS.RunTime;

public class SightComponentCache
{
  private RectTransform _crossHairRect;
  private Image[] _pictures = new Image[9];
  private WeaponAsset _weaponAsset;
  private SightType _sightType;
  private CharacterUnit _characterUnit;
  private SightPlayableAnimator _sightPlayable;
  private Animator _sightAnimator;
  private HashSet<int> _animatorHash;
  private IEditorControlChildBase[] _weaponStateUIControlArray;
  private Vector2[] _pictureDir = new Vector2[9];
  private Vector3 _crossHairsOriginScale;
  private Vector3 _picture0LastScale;
  private Vector2[] _picturesLastPos = new Vector2[9];
  private float _imageRadius;
  private float _maxDistance;
  private float _minDistance;
  private float _maxScale;
  private float _minScale;
  private float _aimOrinRadius;
  private float _focusScale = 1f;
  private float _curCrossHairsScale = 1f;
  private float _curCrossHairsDis;
  private float _finalCrossHairsScale;
  private float _finalCrossHairsDis;
  private Sequence _crossHairsScaleSeq;
  private Sequence _crossHairsDisSeq;
  private Sequence _crossHairsRotateSeq;
  private bool _oldActive;
  private bool _oldAnimActive;
  private float _crossHairsScale;
  private float _firstScale;
  private float _secondScale;
  private float _firstDis;
  private float _secondDis;
  private float _crossHairsDis;

  public SightComponentCache() => this.InitializePictureDirections();

  private void InitializePictureDirections()
  {
    this._pictureDir[0] = new Vector2(0.0f, 1f);
    this._pictureDir[1] = new Vector2(-1f, 1f);
    this._pictureDir[2] = new Vector2(0.0f, 1f);
    this._pictureDir[3] = new Vector2(1f, 1f);
    this._pictureDir[4] = new Vector2(-1f, 0.0f);
    this._pictureDir[5] = new Vector2(1f, 0.0f);
    this._pictureDir[6] = new Vector2(-1f, -1f);
    this._pictureDir[7] = new Vector2(0.0f, -1f);
    this._pictureDir[8] = new Vector2(1f, -1f);
  }

  public void CacheComponents(CommonEntityObject entityGameObject, Transform parent)
  {
    if ((Object) entityGameObject == (Object) null || (Object) parent == (Object) null)
      return;
    this._crossHairRect = entityGameObject.GetComponent<RectTransform>();
    if ((Object) this._crossHairRect != (Object) null)
    {
      this._crossHairRect.SetParent(parent);
      this._crossHairRect.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
      this._crossHairRect.localScale = Vector3.one;
      this._crossHairRect.gameObject.UICustomActive(this._oldActive);
    }
    if (entityGameObject.transform.childCount <= 0)
      return;
    Transform child = entityGameObject.transform.GetChild(0);
    if (!((Object) child != (Object) null))
      return;
    this.CacheAnimator(child);
    this.CachePictures(child);
  }

  private void CacheAnimator(Transform parent)
  {
    this._sightPlayable = parent.GetComponent<SightPlayableAnimator>();
    if ((bool) (Object) this._sightPlayable)
    {
      this._sightPlayable.Init(parent);
    }
    else
    {
      this._sightAnimator = parent.GetComponent<Animator>();
      if ((Object) this._sightAnimator == (Object) null)
        return;
      if (this._animatorHash == null)
        this._animatorHash = new HashSet<int>();
      this._animatorHash.Clear();
      if ((Object) this._sightAnimator.runtimeAnimatorController != (Object) null)
      {
        AnimationClip[] animationClips = this._sightAnimator.runtimeAnimatorController.animationClips;
        if (!LinqExtensions.IsNullOrEmpty<AnimationClip>((IList<AnimationClip>) animationClips))
        {
          for (int index = 0; index < animationClips.Length; ++index)
            this._animatorHash.Add(Animator.StringToHash(animationClips[index].name));
        }
      }
      AnimatorControllerParameter[] parameters = this._sightAnimator.parameters;
      if (LinqExtensions.IsNullOrEmpty<AnimatorControllerParameter>((IList<AnimatorControllerParameter>) parameters))
        return;
      foreach (AnimatorControllerParameter controllerParameter in parameters)
        this._animatorHash.Add(controllerParameter.nameHash);
    }
  }

  private void CachePictures(Transform parent)
  {
    for (int index = 0; index < this._pictures.Length; ++index)
      this._pictures[index] = parent.Find(index.ToString())?.GetComponent<Image>();
    if (!((Object) this._pictures[0] != (Object) null))
      return;
    this._crossHairsOriginScale = this._pictures[0].rectTransform.localScale;
    if (!((Object) this._weaponAsset != (Object) null))
      return;
    float num = this._sightType == SightType.Focus ? this._weaponAsset.crossHairOrinRadius2 : this._weaponAsset.crossHairOrinRadius;
    this._pictures[0].GetComponent<RectTransform>().sizeDelta = new Vector2(num, num);
  }

  public void UpdateConfiguration(
    WeaponAsset weaponAsset,
    SightType sightType,
    CharacterUnit characterUnit)
  {
    this._weaponAsset = weaponAsset;
    this._sightType = sightType;
    this._characterUnit = characterUnit;
    if ((Object) weaponAsset == (Object) null)
      return;
    if (sightType == SightType.Focus)
    {
      this._imageRadius = weaponAsset.crossHairOrinRadius2;
      this._maxDistance = weaponAsset.crossHairMaxRadius2;
      this._minDistance = weaponAsset.crossHairMinRadius2;
      this._aimOrinRadius = weaponAsset.aimOrinRadius2;
    }
    else
    {
      this._imageRadius = weaponAsset.crossHairOrinRadius;
      this._maxDistance = weaponAsset.crossHairMaxRadius;
      this._minDistance = weaponAsset.crossHairMinRadius;
      this._aimOrinRadius = weaponAsset.aimOrinRadius;
    }
    this._maxScale = (double) this._imageRadius > 0.0 ? this._maxDistance / this._imageRadius : 1f;
    this._minScale = (double) this._imageRadius > 0.0 ? this._minDistance / this._imageRadius : 1f;
    this._curCrossHairsScale = 1f;
    this._curCrossHairsDis = this._imageRadius;
    if (!((Object) this._pictures[0] != (Object) null))
      return;
    this._pictures[0].GetComponent<RectTransform>().sizeDelta = new Vector2(this._imageRadius, this._imageRadius);
  }

  public void SetFocusScale(float focusScale) => this._focusScale = focusScale;

  public void ResetTransformState()
  {
    if ((Object) this._crossHairRect != (Object) null)
    {
      this._crossHairRect.rotation = Quaternion.identity;
      this._crossHairRect.localRotation = Quaternion.identity;
      this._crossHairRect.localScale = Vector3.one;
    }
    this._oldAnimActive = false;
    this.KillTween();
  }

  public void InitializeWeaponStateUI(
    IEditorControlChildBase[] weaponStateUIControlArray)
  {
    this._weaponStateUIControlArray = weaponStateUIControlArray.CreateDeepCopy<IEditorControlChildBase[]>();
    if (this._weaponStateUIControlArray == null || !((Object) this._crossHairRect != (Object) null))
      return;
    foreach (IEditorControlChildBase weaponStateUiControl in this._weaponStateUIControlArray)
      weaponStateUiControl?.Init(this._crossHairRect.transform, this._characterUnit);
  }

  public void SetActive(bool active)
  {
    this._oldActive = active;
    if (!((Object) this._crossHairRect != (Object) null))
      return;
    this._crossHairRect.gameObject.UICustomActive(active);
  }

  public void UpdateCrossHairScale()
  {
    if (this._characterUnit == null || (Object) this._crossHairRect == (Object) null)
      return;
    CharacterUnit characterUnit1 = this._characterUnit;
    if (characterUnit1 == null)
    {
      CharacterManager instance = Singleton<CharacterManager>.instance;
      characterUnit1 = instance != null ? (CharacterUnit) instance.Character : (CharacterUnit) null;
    }
    CharacterUnit characterUnit2 = characterUnit1;
    if (characterUnit2 == null)
      return;
    float attrValue = characterUnit2.GetAttrValue(AttributeType.CrosshairRange, AttributeStateType.Final, false);
    if (this._sightType == SightType.Focus)
    {
      this._finalCrossHairsScale = this._curCrossHairsScale * this._focusScale;
      this._finalCrossHairsDis = this._curCrossHairsDis * this._focusScale;
    }
    else
    {
      this._finalCrossHairsScale = this._curCrossHairsScale * this._focusScale * attrValue;
      this._finalCrossHairsDis = this._curCrossHairsDis * this._focusScale * attrValue;
    }
    this._finalCrossHairsScale = Mathf.Clamp(this._finalCrossHairsScale, this._minScale, this._maxScale);
    this._finalCrossHairsDis = Mathf.Clamp(this._finalCrossHairsDis, this._minDistance, this._maxDistance);
    if ((Object) this._pictures[0] != (Object) null)
    {
      Vector3 vector3 = this._finalCrossHairsScale * this._crossHairsOriginScale;
      if (this._picture0LastScale != vector3)
      {
        this._picture0LastScale = vector3;
        this._pictures[0].transform.localScale = vector3;
      }
    }
    for (int index = 1; index < this._pictures.Length; ++index)
    {
      if ((Object) this._pictures[index] != (Object) null)
      {
        Vector2 vector2 = this._finalCrossHairsDis * this._pictureDir[index];
        if (this._picturesLastPos[index] != vector2)
        {
          this._picturesLastPos[index] = vector2;
          this._pictures[index].rectTransform.anchoredPosition = vector2;
        }
      }
    }
  }

  public float GetCrossHairAimRadius()
  {
    CharacterUnit characterUnit1 = this._characterUnit;
    if (characterUnit1 == null)
    {
      CharacterManager instance = Singleton<CharacterManager>.instance;
      characterUnit1 = instance != null ? (CharacterUnit) instance.Character : (CharacterUnit) null;
    }
    CharacterUnit characterUnit2 = characterUnit1;
    return characterUnit2 == null ? 0.0f : Mathf.Max(0.01f, (float) ((double) this._aimOrinRadius - (double) this._imageRadius + (double) this._curCrossHairsDis * (double) this._curCrossHairsScale) * characterUnit2.GetAttrValue(AttributeType.CrosshairRange, AttributeStateType.Final, false) * this._focusScale);
  }

  public void PlayFocusAnimation(bool isFocus)
  {
    if ((bool) (Object) this._sightPlayable)
    {
      this._sightPlayable.PlayAnimation(isFocus ? SightAnimationType.Red : SightAnimationType.White);
    }
    else
    {
      if (!this.ValidHash(WeaponAnimConfig.AimFocusStateAnimBool) || this._sightAnimator.GetBool(WeaponAnimConfig.AimFocusStateAnimBool) == isFocus)
        return;
      this._sightAnimator.SetBool(WeaponAnimConfig.AimFocusStateAnimBool, isFocus);
    }
  }

  public void PlayFadeAnimation(bool active)
  {
    if ((bool) (Object) this._sightPlayable)
      return;
    int num = active ? WeaponAnimConfig.EnterHash : WeaponAnimConfig.ExitHash;
    if (!this.ValidHash(num) || this._oldAnimActive == active)
      return;
    this._oldAnimActive = active;
    this._sightAnimator.CrossFade(num, 0.0f, -1, 0.0f);
  }

  public void PlayExitAnimation()
  {
    if ((bool) (Object) this._sightPlayable || !this.ValidHash(WeaponAnimConfig.ExitHash))
      return;
    this._sightAnimator.CrossFade(WeaponAnimConfig.ExitHash, 0.0f, -1, 1f);
    this._oldAnimActive = false;
  }

  public void PlayFireAnimation()
  {
    if ((bool) (Object) this._sightPlayable || !this.ValidHash(WeaponAnimConfig.FireHash))
      return;
    this._sightAnimator.CrossFade(WeaponAnimConfig.FireHash, 0.0f, -1, 0.0f);
  }

  public void SetCrossHairsScale(CrossHairScale_VFX vfx)
  {
    if (vfx == null)
      return;
    if (vfx.aimType == CrossHairScale_VFX.AimType.Circle)
    {
      this.SetCircleScale(vfx);
    }
    else
    {
      if (vfx.aimType != CrossHairScale_VFX.AimType.Cross)
        return;
      this.SetCrossScale(vfx);
    }
  }

  private void SetCircleScale(CrossHairScale_VFX vfx)
  {
    float scale = vfx.scale;
    float timer = vfx.timer;
    float firstTime = vfx.firstTime;
    float secondTime = vfx.secondTime;
    float duration = secondTime;
    if (this._crossHairsScaleSeq == null || !this._crossHairsScaleSeq.active)
    {
      this._crossHairsScale = 1f + scale;
      this._firstScale = this._crossHairsScale + vfx.firstScale;
      this._secondScale = 1f;
    }
    else
    {
      this._crossHairsScale = this._curCrossHairsScale + scale;
      this._firstScale = this._crossHairsScale + vfx.firstScale;
      this._secondScale = 1f;
      duration = (float) ((double) secondTime * (double) this._crossHairsScale / (1.0 + (double) scale));
    }
    this._crossHairsScale = Mathf.Clamp(this._crossHairsScale, this._minScale, this._maxScale);
    this._firstScale = Mathf.Clamp(this._firstScale, this._minScale, this._maxScale);
    if (this._crossHairsScaleSeq != null && TweenExtensions.IsActive((Tween) this._crossHairsScaleSeq))
      TweenExtensions.Kill((Tween) this._crossHairsScaleSeq);
    this._crossHairsScaleSeq = TweenSettingsExtensions.SetAutoKill<Sequence>(DOTween.Sequence(), false);
    TweenExtensions.Pause<Sequence>(this._crossHairsScaleSeq);
    if (!Mathf.Approximately(this._curCrossHairsScale, this._crossHairsScale))
      TweenSettingsExtensions.Append(this._crossHairsScaleSeq, (Tween) DOTween.To(new DOGetter<float>(this.GetCurCrossHairsScale), new DOSetter<float>(this.SetCurCrossHairsScale), this._crossHairsScale, timer));
    if (!Mathf.Approximately(this._curCrossHairsScale, this._firstScale))
      TweenSettingsExtensions.Append(this._crossHairsScaleSeq, (Tween) DOTween.To(new DOGetter<float>(this.GetCurCrossHairsScale), new DOSetter<float>(this.SetCurCrossHairsScale), this._firstScale, firstTime));
    if (!Mathf.Approximately(this._curCrossHairsScale, this._secondScale))
      TweenSettingsExtensions.Append(this._crossHairsScaleSeq, (Tween) DOTween.To(new DOGetter<float>(this.GetCurCrossHairsScale), new DOSetter<float>(this.SetCurCrossHairsScale), this._secondScale, duration));
    TweenExtensions.Play<Sequence>(this._crossHairsScaleSeq);
  }

  private float GetCurCrossHairsScale() => this._curCrossHairsScale;

  private void SetCurCrossHairsScale(float value) => this._curCrossHairsScale = value;

  private void SetCrossScale(CrossHairScale_VFX vfx)
  {
    float distance = vfx.distance;
    float timer = vfx.timer;
    float firstTime = vfx.firstTime;
    float secondTime = vfx.secondTime;
    float duration = secondTime;
    if (this._crossHairsDisSeq == null || !this._crossHairsDisSeq.active)
    {
      this._crossHairsDis = this._imageRadius + distance;
      this._firstDis = this._crossHairsDis + vfx.firstDis;
      this._secondDis = this._imageRadius;
    }
    else
    {
      this._crossHairsDis = this._curCrossHairsDis + distance;
      this._firstDis = this._crossHairsDis + vfx.firstDis;
      this._secondDis = this._imageRadius;
      duration = (float) ((double) secondTime * (double) this._crossHairsDis / ((double) this._imageRadius + (double) distance));
    }
    this._crossHairsDis = Mathf.Clamp(this._crossHairsDis, this._minDistance, this._maxDistance);
    this._firstDis = Mathf.Clamp(this._firstDis, this._minDistance, this._maxDistance);
    if (this._crossHairsDisSeq != null && TweenExtensions.IsActive((Tween) this._crossHairsDisSeq))
      TweenExtensions.Kill((Tween) this._crossHairsDisSeq);
    this._crossHairsDisSeq = TweenSettingsExtensions.SetAutoKill<Sequence>(DOTween.Sequence(), false);
    TweenExtensions.Pause<Sequence>(this._crossHairsDisSeq);
    if (!Mathf.Approximately(this._curCrossHairsDis, this._crossHairsDis))
      TweenSettingsExtensions.Append(this._crossHairsDisSeq, (Tween) DOTween.To(new DOGetter<float>(this.GetCurCrossHairsDis), new DOSetter<float>(this.SetCurCrossHairsDis), this._crossHairsDis, timer));
    if (!Mathf.Approximately(this._curCrossHairsDis, this._crossHairsDis))
      TweenSettingsExtensions.Append(this._crossHairsDisSeq, (Tween) DOTween.To(new DOGetter<float>(this.GetCurCrossHairsDis), new DOSetter<float>(this.SetCurCrossHairsDis), this._firstDis, firstTime));
    if (!Mathf.Approximately(this._curCrossHairsDis, this._crossHairsDis))
      TweenSettingsExtensions.Append(this._crossHairsDisSeq, (Tween) DOTween.To(new DOGetter<float>(this.GetCurCrossHairsDis), new DOSetter<float>(this.SetCurCrossHairsDis), this._secondDis, duration));
    TweenExtensions.Play<Sequence>(this._crossHairsDisSeq);
  }

  private float GetCurCrossHairsDis() => this._curCrossHairsDis;

  private void SetCurCrossHairsDis(float value) => this._curCrossHairsDis = value;

  public void SetCrossHairsRotate(CrossHairRotate_VFX vfx)
  {
    if (vfx == null || (Object) this._crossHairRect == (Object) null)
      return;
    Quaternion endValue = this._crossHairRect.localRotation * Quaternion.Euler(0.0f, 0.0f, vfx.angle);
    float time = vfx.time;
    int num = vfx.isReturn ? 1 : 0;
    float returnTime = vfx.returnTime;
    if (this._crossHairsRotateSeq != null && TweenExtensions.IsActive((Tween) this._crossHairsRotateSeq))
      TweenExtensions.Kill((Tween) this._crossHairsRotateSeq);
    this._crossHairsRotateSeq = TweenSettingsExtensions.SetAutoKill<Sequence>(DOTween.Sequence(), false);
    TweenSettingsExtensions.Append(this._crossHairsRotateSeq, (Tween) ShortcutExtensions.DOLocalRotateQuaternion((Transform) this._crossHairRect, endValue, time));
    if (num != 0)
      TweenSettingsExtensions.Append(this._crossHairsRotateSeq, (Tween) ShortcutExtensions.DOLocalRotateQuaternion((Transform) this._crossHairRect, Quaternion.identity, returnTime));
    TweenExtensions.Play<Sequence>(this._crossHairsRotateSeq);
  }

  public void UpdateWeaponStateUI()
  {
    if (this._weaponStateUIControlArray == null)
      return;
    foreach (IEditorControlChildBase weaponStateUiControl in this._weaponStateUIControlArray)
    {
      if (weaponStateUiControl.UpdateActive())
        weaponStateUiControl.Invoke();
    }
  }

  public void Clean()
  {
    this.KillTween();
    for (int index = 0; index < this._pictures.Length; ++index)
      this._pictures[index] = (Image) null;
    this._crossHairRect = (RectTransform) null;
    this._sightAnimator = (Animator) null;
    this._weaponStateUIControlArray = (IEditorControlChildBase[]) null;
    this._animatorHash?.Clear();
    this._animatorHash = (HashSet<int>) null;
    if ((bool) (Object) this._sightPlayable)
    {
      this._sightPlayable.UnInit();
      this._sightPlayable = (SightPlayableAnimator) null;
    }
    this._oldActive = false;
    this._oldAnimActive = false;
  }

  public void Dispose()
  {
    this.Clean();
    this._pictureDir = (Vector2[]) null;
    this._picturesLastPos = (Vector2[]) null;
  }

  private void KillTween()
  {
    Sequence crossHairsScaleSeq = this._crossHairsScaleSeq;
    if (crossHairsScaleSeq != null)
      TweenExtensions.Kill((Tween) crossHairsScaleSeq);
    Sequence crossHairsDisSeq = this._crossHairsDisSeq;
    if (crossHairsDisSeq != null)
      TweenExtensions.Kill((Tween) crossHairsDisSeq);
    Sequence crossHairsRotateSeq = this._crossHairsRotateSeq;
    if (crossHairsRotateSeq != null)
      TweenExtensions.Kill((Tween) crossHairsRotateSeq);
    this._crossHairsScaleSeq = (Sequence) null;
    this._crossHairsDisSeq = (Sequence) null;
    this._crossHairsRotateSeq = (Sequence) null;
  }

  private bool ValidHash(int hash)
  {
    return (Object) this._sightAnimator != (Object) null && this._animatorHash != null && this._animatorHash.Contains(hash);
  }
}
