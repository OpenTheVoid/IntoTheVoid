// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.RuneEffect
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class RuneEffect
{
  public readonly RunePuzzleBoxComponent.RuneEffectData effectData;
  private EffectData defaultEffectData;
  private EffectData failEffectData;
  private EffectData successEffectData;
  private InteractiveUnit interUnit;
  private Vector3 pos;

  public RuneEffect(
    InteractiveUnit beUnit,
    RunePuzzleBoxComponent.RuneEffectData effect,
    Vector3 localPos)
  {
    this.interUnit = beUnit;
    this.effectData = effect;
    this.pos = localPos;
  }

  public void ShowDefaultEffect()
  {
    if (this.defaultEffectData == null && this.effectData.defaultEffect > 0)
    {
      float num = (double) this.effectData.defaultScale <= 0.0 ? 1f : this.effectData.defaultScale;
      Vector3 vector3 = this.interUnit.beObject.transform.TransformPoint(this.pos);
      this.defaultEffectData = Singleton<EffectManager>.instance.CreateEffectByIDAsync(new EffectCompose()
      {
        ExcelID = this.effectData.defaultEffect,
        Position = vector3,
        Rotation = this.interUnit.beObject.CachedTransform.rotation,
        Scale = Vector3.one * num,
        Independent = true,
        ForceFollow = false,
        Parent = (GameObject) null,
        ForceFollowObject = (GameObject) null,
        PosOffset = Vector3.zero,
        DurationTime = -1f,
        OriginalCreator = (BeUnit) this.interUnit
      });
    }
    if (!(bool) (Object) this.defaultEffectData?.BeObject)
      return;
    this.defaultEffectData.BeObject.Visible = true;
  }

  public void ShowSuccessEffect()
  {
    if (this.successEffectData == null && this.effectData.successEffect > 0)
    {
      Vector3 vector3 = this.interUnit.beObject.transform.TransformPoint(this.pos);
      float num = (double) this.effectData.successScale <= 0.0 ? 1f : this.effectData.successScale;
      this.successEffectData = Singleton<EffectManager>.instance.CreateEffectByIDAsync(new EffectCompose()
      {
        ExcelID = this.effectData.successEffect,
        Position = vector3,
        Rotation = this.interUnit.beObject.CachedTransform.rotation,
        Scale = Vector3.one * num,
        Independent = true,
        ForceFollow = false,
        Parent = (GameObject) null,
        ForceFollowObject = (GameObject) null,
        PosOffset = Vector3.zero,
        DurationTime = -1f,
        OriginalCreator = (BeUnit) this.interUnit
      }, (LoadSuccessesNextFrameCallBack) (entity => this.HideDefaultEffect()));
    }
    if (!(bool) (Object) this.successEffectData?.BeObject)
      return;
    this.successEffectData.BeObject.Visible = true;
    this.HideDefaultEffect();
  }

  public void ShowFailEffect()
  {
    if (this.failEffectData == null && this.effectData.failEffect > 0)
    {
      float num = (double) this.effectData.failScale <= 0.0 ? 1f : this.effectData.failScale;
      Vector3 vector3 = this.interUnit.beObject.transform.TransformPoint(this.pos);
      this.failEffectData = Singleton<EffectManager>.instance.CreateEffectByIDAsync(new EffectCompose()
      {
        ExcelID = this.effectData.failEffect,
        Position = vector3,
        Rotation = this.interUnit.beObject.CachedTransform.rotation,
        Scale = Vector3.one * num,
        Independent = true,
        ForceFollow = false,
        Parent = (GameObject) null,
        ForceFollowObject = (GameObject) null,
        PosOffset = Vector3.zero,
        DurationTime = -1f,
        OriginalCreator = (BeUnit) this.interUnit
      }, (LoadSuccessesNextFrameCallBack) (entityObj => this.HideDefaultEffect()));
    }
    if (!(bool) (Object) this.failEffectData?.BeObject)
      return;
    this.failEffectData.BeObject.Visible = true;
    this.HideDefaultEffect();
  }

  private void HideDefaultEffect()
  {
    if (this.defaultEffectData == null || !(bool) (Object) this.defaultEffectData.BeObject)
      return;
    this.defaultEffectData.BeObject.Visible = false;
  }

  public void HideSuccessEffect()
  {
    if (this.successEffectData == null || !(bool) (Object) this.successEffectData.BeObject)
      return;
    this.successEffectData.BeObject.Visible = false;
  }

  public void HideFailEffect()
  {
    if (this.failEffectData == null || !(bool) (Object) this.failEffectData.BeObject)
      return;
    this.failEffectData.BeObject.Visible = false;
  }

  public void Dispose()
  {
    this.interUnit = (InteractiveUnit) null;
    if (this.defaultEffectData != null)
      Singleton<EffectManager>.instance.RecycleEffect(this.defaultEffectData);
    if (this.failEffectData != null)
      Singleton<EffectManager>.instance.RecycleEffect(this.failEffectData);
    if (this.successEffectData == null)
      return;
    Singleton<EffectManager>.instance.RecycleEffect(this.successEffectData);
  }
}
