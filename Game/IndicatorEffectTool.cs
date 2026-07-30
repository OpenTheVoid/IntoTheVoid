// Decompiled with JetBrains decompiler
// Type: IndicatorEffectTool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class IndicatorEffectTool : BaseUIObject
{
  private static readonly int MainTex = Shader.PropertyToID("_MainTex");
  private static readonly int Duration = Shader.PropertyToID("_Duration");
  private static readonly int Angle = Shader.PropertyToID("_Angle");
  private Material mainMat;
  private Vector2 mainTexOffset;
  private Tween _scaleTween;
  private Tween _transformScaleTween;
  private Tween _processTween;
  private Tween _sectorAngelaTween;
  public BeUnit OriginCreate;

  public override void OnObjectCreate()
  {
    JZSDecal componentInChildren = this.GetComponentInChildren<JZSDecal>();
    if ((Object) componentInChildren == (Object) null)
    {
      LogManager.LogError($"@策划 {this.gameObject.name}及其子物体里没有JZSDecal");
    }
    else
    {
      if ((Object) this.mainMat == (Object) null)
      {
        this.mainMat = Object.Instantiate<Material>(componentInChildren.Material);
        componentInChildren.Material = this.mainMat;
      }
      this.mainTexOffset = this.mainMat.GetTextureOffset(IndicatorEffectTool.MainTex);
    }
  }

  private void Update()
  {
    if (this._scaleTween != null)
      this._scaleTween.timeScale = this.OriginCreate.LocalTimeScale * GameGlobalManager.GlobalTimeScale;
    if (this._processTween != null)
      this._processTween.timeScale = this.OriginCreate.LocalTimeScale * GameGlobalManager.GlobalTimeScale;
    if (this._sectorAngelaTween != null)
      this._sectorAngelaTween.timeScale = this.OriginCreate.LocalTimeScale * GameGlobalManager.GlobalTimeScale;
    if (this._transformScaleTween == null)
      return;
    this._transformScaleTween.timeScale = this.OriginCreate.LocalTimeScale * GameGlobalManager.GlobalTimeScale;
  }

  public void ResetOffsetY()
  {
    this.mainMat.SetTextureOffset(IndicatorEffectTool.MainTex, this.mainTexOffset);
  }

  public void DoTransformScale(Vector3 realScale, float duration)
  {
    this._transformScaleTween = (Tween) ShortcutExtensions.DOScale(this.transform, realScale, duration);
  }

  public void DoScale()
  {
    this.mainMat.SetTextureOffset(IndicatorEffectTool.MainTex, new Vector2(this.mainTexOffset.x, 0.0f));
    this._scaleTween = (Tween) DOTween.To((DOGetter<float>) (() => 0.0f), (DOSetter<float>) (y => this.mainMat.SetTextureOffset(IndicatorEffectTool.MainTex, new Vector2(this.mainTexOffset.x, y))), -4f, 0.2f);
  }

  public void DoProcess(float duration)
  {
    this.mainMat.SetFloat(IndicatorEffectTool.Duration, 0.0f);
    this._processTween = (Tween) DOTween.To((DOGetter<float>) (() => 0.0f), (DOSetter<float>) (x => this.mainMat.SetFloat(IndicatorEffectTool.Duration, x)), 1f, duration);
  }

  public void SetAngela(int angle) => this.mainMat.SetInt(IndicatorEffectTool.Angle, angle);

  public void DoSectorAngela(int angle)
  {
    this.mainMat.SetInt(IndicatorEffectTool.Angle, 0);
    this._sectorAngelaTween = (Tween) DOTween.To((DOGetter<int>) (() => 0), (DOSetter<int>) (x => this.mainMat.SetFloat(IndicatorEffectTool.Angle, (float) x)), angle, 0.2f);
  }
}
