// Decompiled with JetBrains decompiler
// Type: UI.ThreeDimensional.UIObject3DLight
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace UI.ThreeDimensional;

[RequireComponent(typeof (UIObject3D))]
[ExecuteInEditMode]
[AddComponentMenu("UI/UIObject3D/UIObject3D Light")]
public class UIObject3DLight : MonoBehaviour
{
  private static Light _directionalLight;
  [SerializeField]
  private Vector3 _LightPosition = new Vector3(0.0f, 0.0f, -2.5f);
  [SerializeField]
  private Color _LightColor = Color.white;
  [SerializeField]
  [Range(0.0f, 8f)]
  private float _LightIntensity = 1f;
  [NonSerialized]
  private UIObject3D UIObject3D;
  [NonSerialized]
  private Light _lightObject;

  public static UIObject3DBase link3dObj { get; private set; }

  public static Light directionalLight
  {
    get
    {
      if ((UnityEngine.Object) UIObject3DLight._directionalLight == (UnityEngine.Object) null)
      {
        Transform sceneManager = UIObject3DSceneManager.sceneManager;
        if ((UnityEngine.Object) sceneManager == (UnityEngine.Object) null)
          return (Light) null;
        LinqExtensions.ForEach<Light>((IEnumerable<Light>) sceneManager.GetComponentsInChildren<Light>(), (Action<Light>) (x =>
        {
          if (!(bool) (UnityEngine.Object) x)
            return;
          if (Application.isPlaying)
            UnityEngine.Object.Destroy((UnityEngine.Object) x);
          else
            UnityEngine.Object.DestroyImmediate((UnityEngine.Object) x);
        }));
        GameObject gameObject = new GameObject("Lighting");
        UIObject3DLight._directionalLight = gameObject.gameObject.AddComponent<Light>();
        Transform transform = gameObject.transform;
        transform.SetParent(UIObject3DSceneManager.sceneManager);
        transform.localPosition = Vector3.zero;
        gameObject.gameObject.layer = UIObject3DBase.objectLayer;
        UIObject3DLight._directionalLight.cullingMask = UIObject3DBase.cullingMaskLayer;
        UIObject3DLight._directionalLight.type = LightType.Directional;
        UIObject3DLight._directionalLight.intensity = 0.0f;
        UIObject3DLight._directionalLight.range = 200f;
        UIObject3DLight._directionalLight.color = Color.white;
        UIObject3DLight._directionalLight.bounceIntensity = 0.0f;
      }
      return UIObject3DLight._directionalLight;
    }
  }

  public Vector3 LightPosition
  {
    get => this._LightPosition;
    set
    {
      this._LightPosition = value;
      this.SetLightPosition();
    }
  }

  public Color LightColor
  {
    get => this._LightColor;
    set
    {
      this._LightColor = value;
      this.SetLightProperties();
    }
  }

  public float LightIntensity
  {
    get => this._LightIntensity;
    set
    {
      this._LightIntensity = value;
      this.SetLightProperties();
    }
  }

  private Light lightObject
  {
    get
    {
      if ((UnityEngine.Object) this._lightObject == (UnityEngine.Object) null)
        this.SpawnLight();
      return this._lightObject;
    }
    set => this._lightObject = value;
  }

  private void OnEnable()
  {
    if ((UnityEngine.Object) this.UIObject3D == (UnityEngine.Object) null)
      this.UIObject3D = this.GetComponent<UIObject3D>();
    this.UIObject3D.onUpdateTarget.AddListener(new UnityAction(this.UpdateLightEvent));
    this.lightObject.enabled = true;
    this.UpdateLight(true);
  }

  private void OnDisable()
  {
    this.UIObject3D.onUpdateTarget.RemoveListener(new UnityAction(this.UpdateLightEvent));
    if (!((UnityEngine.Object) this._lightObject != (UnityEngine.Object) null))
      return;
    this.lightObject.enabled = false;
    this.ScheduleRender();
  }

  private void UpdateLightEvent() => this.UpdateLight(true);

  public void UpdateLight(bool scheduleRender = false)
  {
    if (!this.enabled)
      return;
    if ((UnityEngine.Object) this.lightObject == (UnityEngine.Object) null)
      this.SpawnLight();
    this.SetLightPosition(false);
    this.SetLightProperties(false);
    if (!scheduleRender)
      return;
    this.ScheduleRender();
  }

  private void SpawnLight()
  {
    this._lightObject = new GameObject(nameof (UIObject3DLight), new System.Type[1]
    {
      typeof (Light)
    }).GetComponent<Light>();
    this._lightObject.transform.localScale = Vector3.one;
    this._lightObject.transform.SetParent(this.UIObject3D.container.gameObject.transform);
    this._lightObject.range = 200f;
    this._lightObject.cullingMask = UIObject3DBase.cullingMaskLayer;
    this._lightObject.type = LightType.Point;
    this._lightObject.bounceIntensity = 0.0f;
  }

  private void SetLightPosition(bool scheduleRender = true)
  {
    this.lightObject.transform.localPosition = this.LightPosition;
    if (!scheduleRender)
      return;
    this.ScheduleRender();
  }

  private void SetLightProperties(bool scheduleRender = true)
  {
    this.lightObject.intensity = this.LightIntensity;
    this.lightObject.color = this.LightColor;
    if (!scheduleRender)
      return;
    this.ScheduleRender();
  }

  private void ScheduleRender()
  {
    if ((UnityEngine.Object) this.UIObject3D == (UnityEngine.Object) null || !this.enabled)
      return;
    if (!Application.isPlaying)
      UIObject3DTimer.AtEndOfFrame((Action) (() =>
      {
        this.UIObject3D.onUpdateTarget.RemoveListener(new UnityAction(this.UpdateLightEvent));
        this.UIObject3D.UpdateDisplay(false);
        this.UIObject3D.onUpdateTarget.AddListener(new UnityAction(this.UpdateLightEvent));
      }), (MonoBehaviour) this);
    else
      this.UIObject3D.Render(false);
  }

  public static void SetLink3DObj(UIObject3DBase uiObject3DBase)
  {
    UIObject3DLight.link3dObj = uiObject3DBase;
  }

  public static void SetDirectionalLight(
    UIObject3DBase uiObj,
    Vector3 pos,
    Vector3 eulerAngle,
    Color lightColor,
    float lightIntensity)
  {
    if ((UnityEngine.Object) UIObject3DLight.directionalLight == (UnityEngine.Object) null || (bool) (UnityEngine.Object) UIObject3DLight.link3dObj && (UnityEngine.Object) UIObject3DLight.link3dObj != (UnityEngine.Object) uiObj)
      return;
    UIObject3DLight.directionalLight.transform.position = pos;
    UIObject3DLight.directionalLight.transform.eulerAngles = eulerAngle;
    UIObject3DLight.directionalLight.color = lightColor;
    UIObject3DLight.directionalLight.intensity = lightIntensity;
    UIObject3DLight.directionalLight.enabled = true;
    UIObject3DLight.directionalLight.shadows = LightShadows.Soft;
  }

  public static void SetLightRot(UIObject3DBase closeObj, Vector3 euler, float lerpTime = -1f)
  {
    if ((UnityEngine.Object) UIObject3DLight.directionalLight == (UnityEngine.Object) null || (bool) (UnityEngine.Object) UIObject3DLight.link3dObj && (UnityEngine.Object) UIObject3DLight.link3dObj != (UnityEngine.Object) closeObj)
      return;
    if ((double) lerpTime <= 0.0)
      UIObject3DLight.directionalLight.transform.eulerAngles = euler;
    else
      TweenSettingsExtensions.SetEase<TweenerCore<Quaternion, Vector3, QuaternionOptions>>(ShortcutExtensions.DORotate(UIObject3DLight.directionalLight.transform, euler, lerpTime), Ease.Linear);
  }

  public static void CloseDirectionalLight(UIObject3DBase closeObj)
  {
    if ((UnityEngine.Object) UIObject3DLight._directionalLight == (UnityEngine.Object) null || (bool) (UnityEngine.Object) UIObject3DLight.link3dObj && (bool) (UnityEngine.Object) closeObj && (UnityEngine.Object) UIObject3DLight.link3dObj != (UnityEngine.Object) closeObj)
      return;
    UIObject3DLight.directionalLight.enabled = false;
  }

  public static void ReactiveDirectionLight(UIObject3DBase closeObj, Vector3 angle)
  {
    if ((UnityEngine.Object) UIObject3DLight._directionalLight == (UnityEngine.Object) null || (bool) (UnityEngine.Object) UIObject3DLight.link3dObj && (bool) (UnityEngine.Object) closeObj && (UnityEngine.Object) UIObject3DLight.link3dObj != (UnityEngine.Object) closeObj)
      return;
    UIObject3DLight.directionalLight.enabled = true;
    UIObject3DLight.directionalLight.transform.eulerAngles = angle;
  }
}
