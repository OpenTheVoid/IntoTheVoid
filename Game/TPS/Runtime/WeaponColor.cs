// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.WeaponColor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class WeaponColor : ColorLerpEffectComponent
{
  public string name;
  private GameObject m_ownerObj;
  private CharacterObject m_charaObject;
  private float realBlendOut;
  [ColorUsage(true, true)]
  public Color maxColor;
  public float bulletRatio = 0.5f;
  private Color step;
  private Sequence seq;

  public override void Enter(GameObject ownerObj) => this.m_ownerObj = ownerObj;

  public override void Exit(GameObject ownerObj)
  {
  }

  private void TryGetCharaObject()
  {
    if ((Object) this.m_charaObject != (Object) null || !(this.m_ownerObj.TryGetBeUnit() is CharacterUnit beUnit))
      return;
    this.m_charaObject = beUnit.beObject;
    if ((double) this.bulletRatio == 0.0)
      this.bulletRatio = 1f;
    this.step = this.maxColor / beUnit.GetAttrValue(AttributeType.MaxAmmo, AttributeStateType.Final, false) / this.bulletRatio;
  }

  public override Color Getter()
  {
    this.TryGetCharaObject();
    if ((Object) this.m_charaObject == (Object) null || this.m_charaObject.beUnit == null || this.m_charaObject.beUnit.Invalid() || this.m_charaObject.skinRenderGroup == null)
      return Color.black;
    Color color;
    if (!this.m_charaObject.skinRenderGroup.TryGetWeaponMatPropertyColor(this.name, out color))
      LogManager.LogError(this.m_ownerObj.name + " 武器材质属性颜色组件：属性名错误，找不到");
    return color;
  }

  public override void Setter(Color val)
  {
    this.TryGetCharaObject();
    if (!((Object) this.m_charaObject != (Object) null))
      return;
    this.m_charaObject.skinRenderGroup.ChangeWeaponMatProperty(this.name, val);
  }

  public override void TakeEffect(GameObject ownerObj, float speed = 1f)
  {
    Color endValue1 = this.IsAdditive ? this.Getter() + this.step : this.step;
    if ((double) endValue1.r >= (double) this.maxColor.r)
      return;
    Color endValue2 = this.EndValue;
    this.realBlendOut = this.IsAdditive ? this.realBlendOut + this.BlendOut : this.BlendOut;
    float atPosition = Mathf.Max(this.BlendIn + this.realBlendOut, this.Duration) - this.realBlendOut;
    Sequence seq = this.seq;
    if (seq != null)
      TweenExtensions.Pause<Sequence>(seq);
    this.seq = TweenSettingsExtensions.SetAutoKill<Sequence>(DOTween.Sequence(), false);
    TweenSettingsExtensions.Append(this.seq, (Tween) TweenSettingsExtensions.SetEase<TweenerCore<Color, Color, ColorOptions>>(DOTween.To(new DOGetter<Color>(((LerpEffectComponent<Color>) this).Getter), new DOSetter<Color>(((LerpEffectComponent<Color>) this).Setter), endValue1, this.BlendIn), this.BlendInEase));
    TweenSettingsExtensions.Insert(this.seq, atPosition, (Tween) TweenSettingsExtensions.SetEase<TweenerCore<Color, Color, ColorOptions>>(DOTween.To(new DOGetter<Color>(((LerpEffectComponent<Color>) this).Getter), new DOSetter<Color>(((LerpEffectComponent<Color>) this).Setter), endValue2, this.realBlendOut), this.BlendOutEase));
    TweenSettingsExtensions.OnComplete<Sequence>(this.seq, (TweenCallback) (() =>
    {
      this.realBlendOut = 0.0f;
      this.OnComplete(ownerObj);
    }));
    TweenSettingsExtensions.OnKill<Sequence>(this.mSequence, (TweenCallback) (() => this.OnKill(ownerObj)));
    TweenExtensions.Restart((Tween) this.seq);
  }
}
