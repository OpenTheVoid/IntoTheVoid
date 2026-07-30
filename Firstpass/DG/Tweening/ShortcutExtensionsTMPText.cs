// Decompiled with JetBrains decompiler
// Type: DG.Tweening.ShortcutExtensionsTMPText
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using TMPro;
using UnityEngine;

#nullable disable
namespace DG.Tweening;

public static class ShortcutExtensionsTMPText
{
  public static TweenerCore<Color, Color, ColorOptions> DOColor(
    this TMP_Text target,
    Color endValue,
    float duration)
  {
    TweenerCore<Color, Color, ColorOptions> t = DOTween.To((DOGetter<Color>) (() => target.color), (DOSetter<Color>) (x => target.color = x), endValue, duration);
    TweenSettingsExtensions.SetTarget<TweenerCore<Color, Color, ColorOptions>>(t, (object) target);
    return t;
  }

  public static TweenerCore<Color, Color, ColorOptions> DOFaceColor(
    this TMP_Text target,
    Color32 endValue,
    float duration)
  {
    TweenerCore<Color, Color, ColorOptions> t = DOTween.To((DOGetter<Color>) (() => (Color) target.faceColor), (DOSetter<Color>) (x => target.faceColor = (Color32) x), (Color) endValue, duration);
    TweenSettingsExtensions.SetTarget<TweenerCore<Color, Color, ColorOptions>>(t, (object) target);
    return t;
  }

  public static TweenerCore<Color, Color, ColorOptions> DOOutlineColor(
    this TMP_Text target,
    Color32 endValue,
    float duration)
  {
    TweenerCore<Color, Color, ColorOptions> t = DOTween.To((DOGetter<Color>) (() => (Color) target.outlineColor), (DOSetter<Color>) (x => target.outlineColor = (Color32) x), (Color) endValue, duration);
    TweenSettingsExtensions.SetTarget<TweenerCore<Color, Color, ColorOptions>>(t, (object) target);
    return t;
  }

  public static TweenerCore<Color, Color, ColorOptions> DOGlowColor(
    this TMP_Text target,
    Color endValue,
    float duration,
    bool useSharedMaterial = false)
  {
    TweenerCore<Color, Color, ColorOptions> t = useSharedMaterial ? ShortcutExtensions.DOColor(target.fontSharedMaterial, endValue, "_GlowColor", duration) : ShortcutExtensions.DOColor(target.fontMaterial, endValue, "_GlowColor", duration);
    TweenSettingsExtensions.SetTarget<TweenerCore<Color, Color, ColorOptions>>(t, (object) target);
    return t;
  }

  public static TweenerCore<Color, Color, ColorOptions> DOFade(
    this TMP_Text target,
    float endValue,
    float duration)
  {
    TweenerCore<Color, Color, ColorOptions> alpha = DOTween.ToAlpha((DOGetter<Color>) (() => target.color), (DOSetter<Color>) (x => target.color = x), endValue, duration);
    TweenSettingsExtensions.SetTarget<TweenerCore<Color, Color, ColorOptions>>(alpha, (object) target);
    return alpha;
  }

  public static TweenerCore<Color, Color, ColorOptions> DOFaceFade(
    this TMP_Text target,
    float endValue,
    float duration)
  {
    TweenerCore<Color, Color, ColorOptions> alpha = DOTween.ToAlpha((DOGetter<Color>) (() => (Color) target.faceColor), (DOSetter<Color>) (x => target.faceColor = (Color32) x), endValue, duration);
    TweenSettingsExtensions.SetTarget<TweenerCore<Color, Color, ColorOptions>>(alpha, (object) target);
    return alpha;
  }

  public static TweenerCore<Vector3, Vector3, VectorOptions> DOScale(
    this TMP_Text target,
    float endValue,
    float duration)
  {
    Transform trans = target.transform;
    TweenerCore<Vector3, Vector3, VectorOptions> t = DOTween.To((DOGetter<Vector3>) (() => trans.localScale), (DOSetter<Vector3>) (x => trans.localScale = x), new Vector3(endValue, endValue, endValue), duration);
    TweenSettingsExtensions.SetTarget<TweenerCore<Vector3, Vector3, VectorOptions>>(t, (object) target);
    return t;
  }

  public static TweenerCore<float, float, FloatOptions> DOFontSize(
    this TMP_Text target,
    float endValue,
    float duration)
  {
    TweenerCore<float, float, FloatOptions> t = DOTween.To((DOGetter<float>) (() => target.fontSize), (DOSetter<float>) (x => target.fontSize = x), endValue, duration);
    TweenSettingsExtensions.SetTarget<TweenerCore<float, float, FloatOptions>>(t, (object) target);
    return t;
  }

  public static TweenerCore<int, int, NoOptions> DOMaxVisibleCharacters(
    this TMP_Text target,
    int endValue,
    float duration)
  {
    TweenerCore<int, int, NoOptions> t = DOTween.To((DOGetter<int>) (() => target.maxVisibleCharacters), (DOSetter<int>) (x => target.maxVisibleCharacters = x), endValue, duration);
    TweenSettingsExtensions.SetTarget<TweenerCore<int, int, NoOptions>>(t, (object) target);
    return t;
  }

  public static TweenerCore<string, string, StringOptions> DOText(
    this TMP_Text target,
    string endValue,
    float duration,
    bool richTextEnabled = true,
    ScrambleMode scrambleMode = ScrambleMode.None,
    string scrambleChars = null)
  {
    TweenerCore<string, string, StringOptions> t = DOTween.To((DOGetter<string>) (() => target.text), (DOSetter<string>) (x => target.text = x), endValue, duration);
    TweenSettingsExtensions.SetTarget<Tweener>(TweenSettingsExtensions.SetOptions(t, richTextEnabled, scrambleMode, scrambleChars), (object) target);
    return t;
  }
}
