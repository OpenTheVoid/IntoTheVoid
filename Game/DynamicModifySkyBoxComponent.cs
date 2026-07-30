// Decompiled with JetBrains decompiler
// Type: DynamicModifySkyBoxComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class DynamicModifySkyBoxComponent : BuffComponentBase
{
  public SharedPBool RevertOnExit;
  public SharedPFloat BlendIn;
  public Color BlendInColor;
  public SharedPFloat BlendOut;
  private Sequence scaleSeq;
  private Color normalColor;
  private bool revert;
  private float blendOut;
  private static readonly int TineColor = Shader.PropertyToID("_Tint");

  public override void OnAwake(int uid)
  {
    this.BlendIn?.SafeSetReferenceID(uid);
    this.BlendOut?.SafeSetReferenceID(uid);
    this.RevertOnExit?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    DynamicModifySkyBoxComponent modifySkyBoxComponent = ReferencePool.Acquire<DynamicModifySkyBoxComponent>();
    modifySkyBoxComponent.BlendIn = this.BlendIn?.Copy();
    modifySkyBoxComponent.BlendOut = this.BlendOut?.Copy();
    modifySkyBoxComponent.BlendInColor = this.BlendInColor;
    modifySkyBoxComponent.RevertOnExit = this.RevertOnExit?.Copy();
    return (IComponent) modifySkyBoxComponent;
  }

  public override void Clear()
  {
    SharedPFloat blendIn = this.BlendIn;
    if (blendIn != null)
      ((IReference) blendIn).Release();
    SharedPFloat blendOut = this.BlendOut;
    if (blendOut != null)
      ((IReference) blendOut).Release();
    SharedPBool revertOnExit = this.RevertOnExit;
    if (revertOnExit == null)
      return;
    ((IReference) revertOnExit).Release();
  }

  public override bool OnEnter()
  {
    Material skybox = RenderSettings.skybox;
    SharedPFloat blendIn = this.BlendIn;
    float lerpTimer = blendIn != null ? blendIn.GetValue() / 1000f : 0.0f;
    SharedPFloat blendOut = this.BlendOut;
    this.blendOut = blendOut != null ? blendOut.GetValue() / 1000f : 0.0f;
    Color blendInColor = this.BlendInColor;
    this.normalColor = skybox.GetColor(DynamicModifySkyBoxComponent.TineColor);
    SharedPBool revertOnExit = this.RevertOnExit;
    this.revert = revertOnExit != null && revertOnExit.Value;
    this.LerpColor(skybox, lerpTimer, blendInColor);
    return true;
  }

  public override bool OnExit()
  {
    if (this.revert)
      this.LerpColor(RenderSettings.skybox, this.blendOut, this.normalColor);
    return true;
  }

  private void LerpColor(Material material, float lerpTimer, Color blendInColor)
  {
    float duration = lerpTimer;
    Color endValue = blendInColor;
    Sequence scaleSeq = this.scaleSeq;
    if (scaleSeq != null)
      TweenExtensions.Rewind((Tween) scaleSeq);
    this.scaleSeq = TweenSettingsExtensions.SetAutoKill<Sequence>(DOTween.Sequence(), false);
    TweenSettingsExtensions.Append(this.scaleSeq, (Tween) DOTween.To(new DOGetter<Color>(_GetColor), new DOSetter<Color>(SetScale), endValue, duration));
    TweenExtensions.Play<Sequence>(this.scaleSeq);

    Color _GetColor() => material.GetColor(DynamicModifySkyBoxComponent.TineColor);

    void SetScale(Color color) => material.SetColor(DynamicModifySkyBoxComponent.TineColor, color);
  }
}
