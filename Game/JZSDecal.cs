// Decompiled with JetBrains decompiler
// Type: JZSDecal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using UnityEngine;

#nullable disable
public class JZSDecal : MonoBehaviour
{
  [HideInInspector]
  public float Lifetime;
  [HideInInspector]
  public bool FadeOut;
  [HideInInspector]
  public float FadeoutTime;
  private Material _material;
  private float _orinAlpha;

  public Material Material
  {
    get => this._material;
    set => this._material = value;
  }

  private void Start()
  {
    MeshRenderer component = this.transform.GetComponent<MeshRenderer>();
    if (!(bool) (Object) component || (Object) component.material == (Object) null)
      return;
    this._material = component.material;
    this._orinAlpha = this.Getter();
  }

  public void RefreshDecal(bool fadeOut, float lifeTime, float fadeOutTime)
  {
    this.FadeOut = fadeOut;
    this.Lifetime = lifeTime;
    this.FadeoutTime = fadeOutTime;
    this.Setter(this._orinAlpha);
    this.StartFade();
  }

  public void Reset()
  {
    this.Setter(this._orinAlpha);
    this.StartFade();
  }

  private void StartFade()
  {
    if (!this.FadeOut)
      return;
    Sequence sequence = DOTween.Sequence();
    TweenSettingsExtensions.Insert(sequence, this.Lifetime, (Tween) DOTween.To(new DOGetter<float>(this.Getter), new DOSetter<float>(this.Setter), 0.0f, this.FadeoutTime));
    TweenExtensions.Play<Sequence>(sequence);
  }

  private float Getter() => !(bool) (Object) this._material ? 0.0f : this._material.color.a;

  private void Setter(float alpha)
  {
    if (!(bool) (Object) this._material)
      return;
    this._material.color = this._material.color with
    {
      a = alpha
    };
  }
}
