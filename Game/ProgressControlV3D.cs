// Decompiled with JetBrains decompiler
// Type: ProgressControlV3D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class ProgressControlV3D : MonoBehaviour
{
  public bool changeAllMaxLength = true;
  public float maxLength = 32f;
  public float globalProgressSpeed = 1f;
  public float globalImpactProgressSpeed = 1f;
  public bool colorizeAll = true;
  public Color finalColor;
  [Range(0.2f, 1f)]
  public float gammaLinear = 1f;
  public Renderer meshRend;
  public float meshRendPower = 3f;
  public LaserLineV3D getEndPointPositionFrom;
  public SmartWaveParticlesControllerV3D smartWaveParticles;
  private int _layerMask;
  private float globalProgress;
  private float globalImpactProgress;
  private LaserLineV3D[] lls;
  private LightLineV3D[] lils;
  private Renderer[] renderers;
  private StartPointEffectControllerV3D _startPointEffect;
  private EndPointEffectControllerV3D _endPointEffect;
  private Action endAct;
  [SerializeField]
  private LaserState laserState;
  private bool impact = true;
  private bool isInit;

  public void ChangeColor(Color color) => this.finalColor = color;

  private void Start()
  {
    if (this.isInit)
      return;
    this.InitEffect();
  }

  private void InitEffect()
  {
    this.isInit = true;
    this.impact = true;
    this.globalProgress = 1f;
    this.globalImpactProgress = 1f;
    this.lls = this.GetComponentsInChildren<LaserLineV3D>(true);
    this.lils = this.GetComponentsInChildren<LightLineV3D>(true);
    this.renderers = this.GetComponentsInChildren<Renderer>(true);
    if (!((UnityEngine.Object) this.getEndPointPositionFrom == (UnityEngine.Object) null))
      return;
    this.getEndPointPositionFrom = this.lls[0];
  }

  public void StartEffect(
    int layerMask,
    StartPointEffectControllerV3D startPointEffect,
    EndPointEffectControllerV3D endPointEffect,
    float length)
  {
    if (!this.isInit)
      this.InitEffect();
    if ((bool) (UnityEngine.Object) startPointEffect)
    {
      this._startPointEffect = startPointEffect;
      this._startPointEffect.StartEffect();
    }
    if ((bool) (UnityEngine.Object) endPointEffect)
    {
      this._endPointEffect = endPointEffect;
      this._endPointEffect.StartEffect(this.getEndPointPositionFrom);
    }
    this.laserState = LaserState.Normal;
    this.impact = true;
    this._layerMask = layerMask;
    this.globalProgress = 0.0f;
    this.globalImpactProgress = 0.0f;
    foreach (LaserLineV3D ll in this.lls)
    {
      ll.LayerMask = (LayerMask) this._layerMask;
      ll.maxLength = length;
      ll.StartLaser();
    }
  }

  private void OnDisable()
  {
    if (this.laserState != LaserState.Discappear || (double) this.globalProgress >= 1.0)
      return;
    this.LaserPlayEnd();
  }

  private void OnDestroy()
  {
    if (this.laserState != LaserState.Discappear || (double) this.globalProgress >= 1.0)
      return;
    this.LaserPlayEnd();
  }

  public void ResetMaxLenght(float maxLength)
  {
    this.maxLength = maxLength;
    this.changeAllMaxLength = true;
  }

  public void StopEffect(bool isImpact = true, Action endFun = null)
  {
    this.impact = isImpact;
    this.endAct = endFun;
    if (!this.impact)
    {
      this.laserState = LaserState.Stoped;
      Action endAct = this.endAct;
      if (endAct == null)
        return;
      endAct();
    }
    else
      this.laserState = LaserState.Discappear;
  }

  public void SetEndEffectActive(bool isShow)
  {
    if (!(bool) (UnityEngine.Object) this._endPointEffect)
      return;
    this._endPointEffect.CustomActive(isShow);
  }

  public void SetFinalPosType(bool hitPointAsFinalPos)
  {
    if (LinqExtensions.IsNullOrEmpty<LaserLineV3D>((IList<LaserLineV3D>) this.lls))
      return;
    LinqExtensions.ForEach<LaserLineV3D>((IEnumerable<LaserLineV3D>) this.lls, (Action<LaserLineV3D>) (laser => laser.hitAsFinalPos = hitPointAsFinalPos));
  }

  public void OnUpdate()
  {
    this.Update();
    foreach (LightLineV3D lil in this.lils)
      lil.OnUpdate();
    foreach (LaserLineV3D ll in this.lls)
      ll.OnUpdate();
    if ((bool) (UnityEngine.Object) this._startPointEffect)
      this._startPointEffect.OnUpdate();
    if (!(bool) (UnityEngine.Object) this._endPointEffect)
      return;
    this._endPointEffect.OnUpdate();
  }

  private void Update()
  {
    if (this.laserState == LaserState.Stoped || LinqExtensions.IsNullOrEmpty<Renderer>((IList<Renderer>) this.renderers))
      return;
    foreach (Renderer renderer in this.renderers)
      renderer.material.SetFloat("_GammaLinear", this.gammaLinear);
    if ((bool) (UnityEngine.Object) this._startPointEffect)
    {
      this._startPointEffect.SetGlobalProgress(this.globalProgress);
      this._startPointEffect.SetGlobalImpactProgress(this.globalImpactProgress);
    }
    if ((bool) (UnityEngine.Object) this._endPointEffect)
    {
      this._endPointEffect.SetGlobalProgress(this.globalProgress);
      this._endPointEffect.SetGlobalImpactProgress(this.globalImpactProgress);
    }
    if ((bool) (UnityEngine.Object) this.smartWaveParticles)
      this.smartWaveParticles.SetGlobalProgress(this.globalProgress);
    if (this.colorizeAll)
    {
      foreach (LightLineV3D lil in this.lils)
        lil.SetFinalColor(this.finalColor);
      if ((bool) (UnityEngine.Object) this._startPointEffect)
        this._startPointEffect.SetFinalColor(this.finalColor);
      if ((bool) (UnityEngine.Object) this._endPointEffect)
        this._endPointEffect.SetFinalColor(this.finalColor);
      foreach (Renderer renderer in this.renderers)
        renderer.material.SetColor("_FinalColor", this.finalColor);
    }
    if ((bool) (UnityEngine.Object) this.meshRend)
      this.meshRend.material.SetColor("_EmissionColor", this.finalColor * this.meshRendPower);
    if ((double) this.globalProgress < 1.0)
      this.globalProgress += Time.deltaTime * this.globalProgressSpeed;
    if ((double) this.globalImpactProgress < 1.0)
      this.globalImpactProgress += Time.deltaTime * this.globalImpactProgressSpeed;
    if (this.laserState != LaserState.Discappear)
    {
      this.globalProgress = 0.0f;
      if ((bool) (UnityEngine.Object) this._endPointEffect)
        this._endPointEffect.emit = true;
    }
    else if ((bool) (UnityEngine.Object) this._endPointEffect)
      this._endPointEffect.emit = false;
    foreach (LaserLineV3D ll in this.lls)
    {
      ll.SetGlobalProgress(this.globalProgress);
      ll.SetGlobalImpactProgress(this.globalImpactProgress);
      if (this.changeAllMaxLength)
      {
        ll.maxLength = this.maxLength;
        ll.LayerMask = (LayerMask) this._layerMask;
      }
    }
    foreach (LightLineV3D lil in this.lils)
    {
      lil.SetGlobalProgress(this.globalProgress);
      lil.SetGlobalImpactProgress(this.globalImpactProgress);
      if (this.changeAllMaxLength)
        lil.maxLength = this.maxLength;
    }
    if ((double) this.globalProgress >= 1.0)
      this.LaserPlayEnd();
    if (!this.changeAllMaxLength)
      return;
    this.changeAllMaxLength = false;
  }

  private void LaserPlayEnd()
  {
    this.laserState = LaserState.Stoped;
    if ((bool) (UnityEngine.Object) this._startPointEffect)
      this._startPointEffect.StopEffect();
    if ((bool) (UnityEngine.Object) this._endPointEffect)
      this._endPointEffect.StopEffect();
    foreach (LaserLineV3D ll in this.lls)
      ll.StopLaser();
    if (this.endAct == null)
    {
      LogManager.LogError("[EffectV3D] 激光缺少回调机制");
      this.gameObject.SetActive(false);
    }
    else
    {
      Action endAct = this.endAct;
      if (endAct == null)
        return;
      endAct();
    }
  }
}
