// Decompiled with JetBrains decompiler
// Type: DissolveConfigBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
[Serializable]
public class DissolveConfigBase : IDissolveConfig
{
  public bool dissolveDef;
  public float dissolveHeight = 2f;
  public Texture2D noiseTex;
  public float dissolveTexScrollY = 1f;
  public float dissolveTexScrollX = 1f;
  [Range(0.0f, 5f)]
  public float dissolveTexScale = 1f;
  [ColorUsage(true, true)]
  public Color dissolveColor = Color.white;
  [Range(0.001f, 0.24f)]
  public float dissolveSmooth = 0.1f;
  [Range(0.0f, 0.1f)]
  public float dissolveEdgeWidth = 0.05f;
  public float dissolveTime = 1f;
  public bool dissolveAllChild = true;
  public bool dissolveWithMove;
  public bool completeClose;
  public Dictionary<SkinnedMeshRenderer, DissolveChildRootConfig> childRootConfigs;
  public bool FindDisableChild;
  private Dictionary<MeshMateriaCacheData, DissolveChildRootConfig> validDict;
  protected SkinRendererGroup skinRendererGroup;
  private DissolveState _currentDissolveState;
  private Sequence _currentDissolveSequence;
  private Action _defaultCompleteAction;

  public GameObject rootObj { get; set; }

  public float EndValue { get; set; }

  public float Duration { get; set; }

  public DissolveInteractionType DissolveType { get; set; }

  public int DissolveInv { get; set; }

  public virtual void Initial(GameObject root)
  {
    this.rootObj = root;
    BeObject beObject = root.TryGetBeObject();
    if ((UnityEngine.Object) beObject != (UnityEngine.Object) null)
      this.skinRendererGroup = beObject.skinRenderGroup;
    this._defaultCompleteAction = new Action(this.Complete);
  }

  public virtual void StartDissolve(
    DissolveInteractionType disType,
    int dissolveInv = 0,
    Action endAct = null,
    float timeScale = 1f,
    float changeTime = -1f)
  {
    this.DissolveInv = dissolveInv;
    this.ExecuteDissolve(disType, this.completeClose ? endAct ?? this._defaultCompleteAction : endAct ?? (Action) null, timeScale, changeTime);
  }

  private void Complete() => this.skinRendererGroup?.DissolveComplete();

  private void ExecuteDissolve(
    DissolveInteractionType disType,
    Action endAct = null,
    float timeScale = 1f,
    float changeTime = -1f)
  {
    if (this.dissolveDef)
      disType |= DissolveInteractionType.Noise;
    if (this.skinRendererGroup == null || this.skinRendererGroup.SkinRenderDic.Count == 0)
      return;
    bool flag = (disType & DissolveInteractionType.Inverse) != 0;
    if (flag)
    {
      this.EndValue = 0.0f;
      if (this._currentDissolveState == DissolveState.InverseDissolve)
        this.skinRendererGroup?.StopDissolve();
    }
    else
    {
      this.EndValue = 1f;
      if (this._currentDissolveState == DissolveState.InDissolve)
        this.skinRendererGroup?.StopDissolve();
    }
    float num = (double) changeTime > 0.0 ? changeTime : this.dissolveTime;
    this.Duration = flag ? num + 0.1f : num;
    this.DissolveType = disType;
    if (flag)
    {
      this._currentDissolveState = DissolveState.InverseDissolve;
      this._currentDissolveSequence = this.skinRendererGroup.StartInverseDissolve(this);
    }
    else
    {
      this._currentDissolveState = DissolveState.InDissolve;
      this._currentDissolveSequence = this.skinRendererGroup.StartDissolve(this);
    }
    if (this._currentDissolveSequence == null)
      return;
    TweenSettingsExtensions.OnComplete<Sequence>(this._currentDissolveSequence, (TweenCallback) (() =>
    {
      this._currentDissolveState = DissolveState.DissolveEnd;
      Action action = endAct;
      if (action != null)
        action();
      this._currentDissolveState = DissolveState.NotStart;
    }));
  }

  public virtual void ResetDissolve()
  {
    if (this._currentDissolveSequence != null && TweenExtensions.IsActive((Tween) this._currentDissolveSequence))
    {
      TweenExtensions.Kill((Tween) this._currentDissolveSequence);
      this._currentDissolveSequence = (Sequence) null;
    }
    this._currentDissolveState = DissolveState.NotStart;
    this.skinRendererGroup?.ResetDissolve();
  }
}
