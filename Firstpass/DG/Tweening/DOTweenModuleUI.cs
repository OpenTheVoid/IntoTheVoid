// Decompiled with JetBrains decompiler
// Type: DG.Tweening.DOTweenModuleUI
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using DG.Tweening.Core;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace DG.Tweening;

public static class DOTweenModuleUI
{
  public static TweenerCore<float, float, FloatOptions> DOFade(
    this CanvasGroup target,
    float endValue,
    float duration)
  {
    TweenerCore<float, float, FloatOptions> t = DOTween.To((DOGetter<float>) (() => target.alpha), (DOSetter<float>) (x => target.alpha = x), endValue, duration);
    TweenSettingsExtensions.SetTarget<TweenerCore<float, float, FloatOptions>>(t, (object) target);
    return t;
  }

  public static TweenerCore<Color, Color, ColorOptions> DOColor(
    this Graphic target,
    Color endValue,
    float duration)
  {
    TweenerCore<Color, Color, ColorOptions> t = DOTween.To((DOGetter<Color>) (() => target.color), (DOSetter<Color>) (x => target.color = x), endValue, duration);
    TweenSettingsExtensions.SetTarget<TweenerCore<Color, Color, ColorOptions>>(t, (object) target);
    return t;
  }

  public static TweenerCore<Color, Color, ColorOptions> DOFade(
    this Graphic target,
    float endValue,
    float duration)
  {
    TweenerCore<Color, Color, ColorOptions> alpha = DOTween.ToAlpha((DOGetter<Color>) (() => target.color), (DOSetter<Color>) (x => target.color = x), endValue, duration);
    TweenSettingsExtensions.SetTarget<TweenerCore<Color, Color, ColorOptions>>(alpha, (object) target);
    return alpha;
  }

  public static TweenerCore<Color, Color, ColorOptions> DOColor(
    this Image target,
    Color endValue,
    float duration)
  {
    TweenerCore<Color, Color, ColorOptions> t = DOTween.To((DOGetter<Color>) (() => target.color), (DOSetter<Color>) (x => target.color = x), endValue, duration);
    TweenSettingsExtensions.SetTarget<TweenerCore<Color, Color, ColorOptions>>(t, (object) target);
    return t;
  }

  public static TweenerCore<Color, Color, ColorOptions> DOFade(
    this Image target,
    float endValue,
    float duration)
  {
    TweenerCore<Color, Color, ColorOptions> alpha = DOTween.ToAlpha((DOGetter<Color>) (() => target.color), (DOSetter<Color>) (x => target.color = x), endValue, duration);
    TweenSettingsExtensions.SetTarget<TweenerCore<Color, Color, ColorOptions>>(alpha, (object) target);
    return alpha;
  }

  public static TweenerCore<float, float, FloatOptions> DOFillAmount(
    this Image target,
    float endValue,
    float duration)
  {
    if ((double) endValue > 1.0)
      endValue = 1f;
    else if ((double) endValue < 0.0)
      endValue = 0.0f;
    TweenerCore<float, float, FloatOptions> t = DOTween.To((DOGetter<float>) (() => target.fillAmount), (DOSetter<float>) (x => target.fillAmount = x), endValue, duration);
    TweenSettingsExtensions.SetTarget<TweenerCore<float, float, FloatOptions>>(t, (object) target);
    return t;
  }

  public static Sequence DOGradientColor(this Image target, Gradient gradient, float duration)
  {
    Sequence sequence = DOTween.Sequence();
    GradientColorKey[] colorKeys = gradient.colorKeys;
    int length = colorKeys.Length;
    for (int index = 0; index < length; ++index)
    {
      GradientColorKey gradientColorKey = colorKeys[index];
      if (index == 0 && (double) gradientColorKey.time <= 0.0)
      {
        target.color = gradientColorKey.color;
      }
      else
      {
        float duration1 = index == length - 1 ? duration - TweenExtensions.Duration((Tween) sequence, false) : duration * (index == 0 ? gradientColorKey.time : gradientColorKey.time - colorKeys[index - 1].time);
        TweenSettingsExtensions.Append(sequence, (Tween) TweenSettingsExtensions.SetEase<TweenerCore<Color, Color, ColorOptions>>(DOTweenModuleUI.DOColor(target, gradientColorKey.color, duration1), Ease.Linear));
      }
    }
    TweenSettingsExtensions.SetTarget<Sequence>(sequence, (object) target);
    return sequence;
  }

  public static TweenerCore<Vector2, Vector2, VectorOptions> DOFlexibleSize(
    this LayoutElement target,
    Vector2 endValue,
    float duration,
    bool snapping = false)
  {
    TweenerCore<Vector2, Vector2, VectorOptions> t = DOTween.To((DOGetter<Vector2>) (() => new Vector2(target.flexibleWidth, target.flexibleHeight)), (DOSetter<Vector2>) (x =>
    {
      target.flexibleWidth = x.x;
      target.flexibleHeight = x.y;
    }), endValue, duration);
    TweenSettingsExtensions.SetTarget<Tweener>(TweenSettingsExtensions.SetOptions(t, snapping), (object) target);
    return t;
  }

  public static TweenerCore<Vector2, Vector2, VectorOptions> DOMinSize(
    this LayoutElement target,
    Vector2 endValue,
    float duration,
    bool snapping = false)
  {
    TweenerCore<Vector2, Vector2, VectorOptions> t = DOTween.To((DOGetter<Vector2>) (() => new Vector2(target.minWidth, target.minHeight)), (DOSetter<Vector2>) (x =>
    {
      target.minWidth = x.x;
      target.minHeight = x.y;
    }), endValue, duration);
    TweenSettingsExtensions.SetTarget<Tweener>(TweenSettingsExtensions.SetOptions(t, snapping), (object) target);
    return t;
  }

  public static TweenerCore<Vector2, Vector2, VectorOptions> DOPreferredSize(
    this LayoutElement target,
    Vector2 endValue,
    float duration,
    bool snapping = false)
  {
    TweenerCore<Vector2, Vector2, VectorOptions> t = DOTween.To((DOGetter<Vector2>) (() => new Vector2(target.preferredWidth, target.preferredHeight)), (DOSetter<Vector2>) (x =>
    {
      target.preferredWidth = x.x;
      target.preferredHeight = x.y;
    }), endValue, duration);
    TweenSettingsExtensions.SetTarget<Tweener>(TweenSettingsExtensions.SetOptions(t, snapping), (object) target);
    return t;
  }

  public static TweenerCore<Color, Color, ColorOptions> DOColor(
    this Outline target,
    Color endValue,
    float duration)
  {
    TweenerCore<Color, Color, ColorOptions> t = DOTween.To((DOGetter<Color>) (() => target.effectColor), (DOSetter<Color>) (x => target.effectColor = x), endValue, duration);
    TweenSettingsExtensions.SetTarget<TweenerCore<Color, Color, ColorOptions>>(t, (object) target);
    return t;
  }

  public static TweenerCore<Color, Color, ColorOptions> DOFade(
    this Outline target,
    float endValue,
    float duration)
  {
    TweenerCore<Color, Color, ColorOptions> alpha = DOTween.ToAlpha((DOGetter<Color>) (() => target.effectColor), (DOSetter<Color>) (x => target.effectColor = x), endValue, duration);
    TweenSettingsExtensions.SetTarget<TweenerCore<Color, Color, ColorOptions>>(alpha, (object) target);
    return alpha;
  }

  public static TweenerCore<Vector2, Vector2, VectorOptions> DOScale(
    this Outline target,
    Vector2 endValue,
    float duration)
  {
    TweenerCore<Vector2, Vector2, VectorOptions> t = DOTween.To((DOGetter<Vector2>) (() => target.effectDistance), (DOSetter<Vector2>) (x => target.effectDistance = x), endValue, duration);
    TweenSettingsExtensions.SetTarget<TweenerCore<Vector2, Vector2, VectorOptions>>(t, (object) target);
    return t;
  }

  public static TweenerCore<Vector2, Vector2, VectorOptions> DOAnchorPos(
    this RectTransform target,
    Vector2 endValue,
    float duration,
    bool snapping = false)
  {
    TweenerCore<Vector2, Vector2, VectorOptions> t = DOTween.To((DOGetter<Vector2>) (() => target.anchoredPosition), (DOSetter<Vector2>) (x => target.anchoredPosition = x), endValue, duration);
    TweenSettingsExtensions.SetTarget<Tweener>(TweenSettingsExtensions.SetOptions(t, snapping), (object) target);
    return t;
  }

  public static TweenerCore<Vector2, Vector2, VectorOptions> DOAnchorPosX(
    this RectTransform target,
    float endValue,
    float duration,
    bool snapping = false)
  {
    TweenerCore<Vector2, Vector2, VectorOptions> t = DOTween.To((DOGetter<Vector2>) (() => target.anchoredPosition), (DOSetter<Vector2>) (x => target.anchoredPosition = x), new Vector2(endValue, 0.0f), duration);
    TweenSettingsExtensions.SetTarget<Tweener>(TweenSettingsExtensions.SetOptions(t, AxisConstraint.X, snapping), (object) target);
    return t;
  }

  public static TweenerCore<Vector2, Vector2, VectorOptions> DOAnchorPosY(
    this RectTransform target,
    float endValue,
    float duration,
    bool snapping = false)
  {
    TweenerCore<Vector2, Vector2, VectorOptions> t = DOTween.To((DOGetter<Vector2>) (() => target.anchoredPosition), (DOSetter<Vector2>) (x => target.anchoredPosition = x), new Vector2(0.0f, endValue), duration);
    TweenSettingsExtensions.SetTarget<Tweener>(TweenSettingsExtensions.SetOptions(t, AxisConstraint.Y, snapping), (object) target);
    return t;
  }

  public static TweenerCore<Vector3, Vector3, VectorOptions> DOAnchorPos3D(
    this RectTransform target,
    Vector3 endValue,
    float duration,
    bool snapping = false)
  {
    TweenerCore<Vector3, Vector3, VectorOptions> t = DOTween.To((DOGetter<Vector3>) (() => target.anchoredPosition3D), (DOSetter<Vector3>) (x => target.anchoredPosition3D = x), endValue, duration);
    TweenSettingsExtensions.SetTarget<Tweener>(TweenSettingsExtensions.SetOptions(t, snapping), (object) target);
    return t;
  }

  public static TweenerCore<Vector3, Vector3, VectorOptions> DOAnchorPos3DX(
    this RectTransform target,
    float endValue,
    float duration,
    bool snapping = false)
  {
    TweenerCore<Vector3, Vector3, VectorOptions> t = DOTween.To((DOGetter<Vector3>) (() => target.anchoredPosition3D), (DOSetter<Vector3>) (x => target.anchoredPosition3D = x), new Vector3(endValue, 0.0f, 0.0f), duration);
    TweenSettingsExtensions.SetTarget<Tweener>(TweenSettingsExtensions.SetOptions(t, AxisConstraint.X, snapping), (object) target);
    return t;
  }

  public static TweenerCore<Vector3, Vector3, VectorOptions> DOAnchorPos3DY(
    this RectTransform target,
    float endValue,
    float duration,
    bool snapping = false)
  {
    TweenerCore<Vector3, Vector3, VectorOptions> t = DOTween.To((DOGetter<Vector3>) (() => target.anchoredPosition3D), (DOSetter<Vector3>) (x => target.anchoredPosition3D = x), new Vector3(0.0f, endValue, 0.0f), duration);
    TweenSettingsExtensions.SetTarget<Tweener>(TweenSettingsExtensions.SetOptions(t, AxisConstraint.Y, snapping), (object) target);
    return t;
  }

  public static TweenerCore<Vector3, Vector3, VectorOptions> DOAnchorPos3DZ(
    this RectTransform target,
    float endValue,
    float duration,
    bool snapping = false)
  {
    TweenerCore<Vector3, Vector3, VectorOptions> t = DOTween.To((DOGetter<Vector3>) (() => target.anchoredPosition3D), (DOSetter<Vector3>) (x => target.anchoredPosition3D = x), new Vector3(0.0f, 0.0f, endValue), duration);
    TweenSettingsExtensions.SetTarget<Tweener>(TweenSettingsExtensions.SetOptions(t, AxisConstraint.Z, snapping), (object) target);
    return t;
  }

  public static TweenerCore<Vector2, Vector2, VectorOptions> DOAnchorMax(
    this RectTransform target,
    Vector2 endValue,
    float duration,
    bool snapping = false)
  {
    TweenerCore<Vector2, Vector2, VectorOptions> t = DOTween.To((DOGetter<Vector2>) (() => target.anchorMax), (DOSetter<Vector2>) (x => target.anchorMax = x), endValue, duration);
    TweenSettingsExtensions.SetTarget<Tweener>(TweenSettingsExtensions.SetOptions(t, snapping), (object) target);
    return t;
  }

  public static TweenerCore<Vector2, Vector2, VectorOptions> DOAnchorMin(
    this RectTransform target,
    Vector2 endValue,
    float duration,
    bool snapping = false)
  {
    TweenerCore<Vector2, Vector2, VectorOptions> t = DOTween.To((DOGetter<Vector2>) (() => target.anchorMin), (DOSetter<Vector2>) (x => target.anchorMin = x), endValue, duration);
    TweenSettingsExtensions.SetTarget<Tweener>(TweenSettingsExtensions.SetOptions(t, snapping), (object) target);
    return t;
  }

  public static TweenerCore<Vector2, Vector2, VectorOptions> DOPivot(
    this RectTransform target,
    Vector2 endValue,
    float duration)
  {
    TweenerCore<Vector2, Vector2, VectorOptions> t = DOTween.To((DOGetter<Vector2>) (() => target.pivot), (DOSetter<Vector2>) (x => target.pivot = x), endValue, duration);
    TweenSettingsExtensions.SetTarget<TweenerCore<Vector2, Vector2, VectorOptions>>(t, (object) target);
    return t;
  }

  public static TweenerCore<Vector2, Vector2, VectorOptions> DOPivotX(
    this RectTransform target,
    float endValue,
    float duration)
  {
    TweenerCore<Vector2, Vector2, VectorOptions> t = DOTween.To((DOGetter<Vector2>) (() => target.pivot), (DOSetter<Vector2>) (x => target.pivot = x), new Vector2(endValue, 0.0f), duration);
    TweenSettingsExtensions.SetTarget<Tweener>(TweenSettingsExtensions.SetOptions(t, AxisConstraint.X), (object) target);
    return t;
  }

  public static TweenerCore<Vector2, Vector2, VectorOptions> DOPivotY(
    this RectTransform target,
    float endValue,
    float duration)
  {
    TweenerCore<Vector2, Vector2, VectorOptions> t = DOTween.To((DOGetter<Vector2>) (() => target.pivot), (DOSetter<Vector2>) (x => target.pivot = x), new Vector2(0.0f, endValue), duration);
    TweenSettingsExtensions.SetTarget<Tweener>(TweenSettingsExtensions.SetOptions(t, AxisConstraint.Y), (object) target);
    return t;
  }

  public static TweenerCore<Vector2, Vector2, VectorOptions> DOSizeDelta(
    this RectTransform target,
    Vector2 endValue,
    float duration,
    bool snapping = false)
  {
    TweenerCore<Vector2, Vector2, VectorOptions> t = DOTween.To((DOGetter<Vector2>) (() => target.sizeDelta), (DOSetter<Vector2>) (x => target.sizeDelta = x), endValue, duration);
    TweenSettingsExtensions.SetTarget<Tweener>(TweenSettingsExtensions.SetOptions(t, snapping), (object) target);
    return t;
  }

  public static Tweener DOPunchAnchorPos(
    this RectTransform target,
    Vector2 punch,
    float duration,
    int vibrato = 10,
    float elasticity = 1f,
    bool snapping = false)
  {
    return TweenSettingsExtensions.SetOptions(TweenSettingsExtensions.SetTarget<TweenerCore<Vector3, Vector3[], Vector3ArrayOptions>>(DOTween.Punch((DOGetter<Vector3>) (() => (Vector3) target.anchoredPosition), (DOSetter<Vector3>) (x => target.anchoredPosition = (Vector2) x), (Vector3) punch, duration, vibrato, elasticity), (object) target), snapping);
  }

  public static Tweener DOShakeAnchorPos(
    this RectTransform target,
    float duration,
    float strength = 100f,
    int vibrato = 10,
    float randomness = 90f,
    bool snapping = false,
    bool fadeOut = true)
  {
    return TweenSettingsExtensions.SetOptions(Extensions.SetSpecialStartupMode<TweenerCore<Vector3, Vector3[], Vector3ArrayOptions>>(TweenSettingsExtensions.SetTarget<TweenerCore<Vector3, Vector3[], Vector3ArrayOptions>>(DOTween.Shake((DOGetter<Vector3>) (() => (Vector3) target.anchoredPosition), (DOSetter<Vector3>) (x => target.anchoredPosition = (Vector2) x), duration, strength, vibrato, randomness, fadeOut: fadeOut), (object) target), SpecialStartupMode.SetShake), snapping);
  }

  public static Tweener DOShakeAnchorPos(
    this RectTransform target,
    float duration,
    Vector2 strength,
    int vibrato = 10,
    float randomness = 90f,
    bool snapping = false,
    bool fadeOut = true)
  {
    return TweenSettingsExtensions.SetOptions(Extensions.SetSpecialStartupMode<TweenerCore<Vector3, Vector3[], Vector3ArrayOptions>>(TweenSettingsExtensions.SetTarget<TweenerCore<Vector3, Vector3[], Vector3ArrayOptions>>(DOTween.Shake((DOGetter<Vector3>) (() => (Vector3) target.anchoredPosition), (DOSetter<Vector3>) (x => target.anchoredPosition = (Vector2) x), duration, (Vector3) strength, vibrato, randomness, fadeOut), (object) target), SpecialStartupMode.SetShake), snapping);
  }

  public static Sequence DOJumpAnchorPos(
    this RectTransform target,
    Vector2 endValue,
    float jumpPower,
    int numJumps,
    float duration,
    bool snapping = false)
  {
    if (numJumps < 1)
      numJumps = 1;
    float startPosY = 0.0f;
    float offsetY = -1f;
    bool offsetYSet = false;
    Sequence s = DOTween.Sequence();
    Tween t = (Tween) TweenSettingsExtensions.OnStart<Tweener>(TweenSettingsExtensions.SetLoops<Tweener>(TweenSettingsExtensions.SetRelative<Tweener>(TweenSettingsExtensions.SetEase<Tweener>(TweenSettingsExtensions.SetOptions(DOTween.To((DOGetter<Vector2>) (() => target.anchoredPosition), (DOSetter<Vector2>) (x => target.anchoredPosition = x), new Vector2(0.0f, jumpPower), duration / (float) (numJumps * 2)), AxisConstraint.Y, snapping), Ease.OutQuad)), numJumps * 2, LoopType.Yoyo), (TweenCallback) (() => startPosY = target.anchoredPosition.y));
    TweenSettingsExtensions.SetEase<Sequence>(TweenSettingsExtensions.SetTarget<Sequence>(TweenSettingsExtensions.Join(TweenSettingsExtensions.Append(s, (Tween) TweenSettingsExtensions.SetEase<Tweener>(TweenSettingsExtensions.SetOptions(DOTween.To((DOGetter<Vector2>) (() => target.anchoredPosition), (DOSetter<Vector2>) (x => target.anchoredPosition = x), new Vector2(endValue.x, 0.0f), duration), AxisConstraint.X, snapping), Ease.Linear)), t), (object) target), DOTween.defaultEaseType);
    TweenSettingsExtensions.OnUpdate<Sequence>(s, (TweenCallback) (() =>
    {
      if (!offsetYSet)
      {
        offsetYSet = true;
        offsetY = s.isRelative ? endValue.y : endValue.y - startPosY;
      }
      Vector2 anchoredPosition = target.anchoredPosition;
      anchoredPosition.y += DOVirtual.EasedValue(0.0f, offsetY, TweenExtensions.ElapsedDirectionalPercentage((Tween) s), Ease.OutQuad);
      target.anchoredPosition = anchoredPosition;
    }));
    return s;
  }

  public static Tweener DONormalizedPos(
    this ScrollRect target,
    Vector2 endValue,
    float duration,
    bool snapping = false)
  {
    return TweenSettingsExtensions.SetTarget<Tweener>(TweenSettingsExtensions.SetOptions(DOTween.To((DOGetter<Vector2>) (() => new Vector2(target.horizontalNormalizedPosition, target.verticalNormalizedPosition)), (DOSetter<Vector2>) (x =>
    {
      target.horizontalNormalizedPosition = x.x;
      target.verticalNormalizedPosition = x.y;
    }), endValue, duration), snapping), (object) target);
  }

  public static Tweener DOHorizontalNormalizedPos(
    this ScrollRect target,
    float endValue,
    float duration,
    bool snapping = false)
  {
    return TweenSettingsExtensions.SetTarget<Tweener>(TweenSettingsExtensions.SetOptions(DOTween.To((DOGetter<float>) (() => target.horizontalNormalizedPosition), (DOSetter<float>) (x => target.horizontalNormalizedPosition = x), endValue, duration), snapping), (object) target);
  }

  public static Tweener DOVerticalNormalizedPos(
    this ScrollRect target,
    float endValue,
    float duration,
    bool snapping = false)
  {
    return TweenSettingsExtensions.SetTarget<Tweener>(TweenSettingsExtensions.SetOptions(DOTween.To((DOGetter<float>) (() => target.verticalNormalizedPosition), (DOSetter<float>) (x => target.verticalNormalizedPosition = x), endValue, duration), snapping), (object) target);
  }

  public static TweenerCore<float, float, FloatOptions> DOValue(
    this Slider target,
    float endValue,
    float duration,
    bool snapping = false)
  {
    TweenerCore<float, float, FloatOptions> t = DOTween.To((DOGetter<float>) (() => target.value), (DOSetter<float>) (x => target.value = x), endValue, duration);
    TweenSettingsExtensions.SetTarget<Tweener>(TweenSettingsExtensions.SetOptions(t, snapping), (object) target);
    return t;
  }

  public static TweenerCore<Color, Color, ColorOptions> DOColor(
    this Text target,
    Color endValue,
    float duration)
  {
    TweenerCore<Color, Color, ColorOptions> t = DOTween.To((DOGetter<Color>) (() => target.color), (DOSetter<Color>) (x => target.color = x), endValue, duration);
    TweenSettingsExtensions.SetTarget<TweenerCore<Color, Color, ColorOptions>>(t, (object) target);
    return t;
  }

  public static TweenerCore<Color, Color, ColorOptions> DOFade(
    this Text target,
    float endValue,
    float duration)
  {
    TweenerCore<Color, Color, ColorOptions> alpha = DOTween.ToAlpha((DOGetter<Color>) (() => target.color), (DOSetter<Color>) (x => target.color = x), endValue, duration);
    TweenSettingsExtensions.SetTarget<TweenerCore<Color, Color, ColorOptions>>(alpha, (object) target);
    return alpha;
  }

  public static TweenerCore<string, string, StringOptions> DOText(
    this Text target,
    string endValue,
    float duration,
    bool richTextEnabled = true,
    ScrambleMode scrambleMode = ScrambleMode.None,
    string scrambleChars = null)
  {
    if (endValue == null)
    {
      if (Debugger.logPriority > 0)
        Debugger.LogWarning((object) "You can't pass a NULL string to DOText: an empty string will be used instead to avoid errors");
      endValue = "";
    }
    TweenerCore<string, string, StringOptions> t = DOTween.To((DOGetter<string>) (() => target.text), (DOSetter<string>) (x => target.text = x), endValue, duration);
    TweenSettingsExtensions.SetTarget<Tweener>(TweenSettingsExtensions.SetOptions(t, richTextEnabled, scrambleMode, scrambleChars), (object) target);
    return t;
  }

  public static Tweener DOBlendableColor(this Graphic target, Color endValue, float duration)
  {
    endValue -= target.color;
    Color to = new Color(0.0f, 0.0f, 0.0f, 0.0f);
    return (Tweener) TweenSettingsExtensions.SetTarget<TweenerCore<Color, Color, ColorOptions>>(Extensions.Blendable<Color, Color, ColorOptions>(DOTween.To((DOGetter<Color>) (() => to), (DOSetter<Color>) (x =>
    {
      Color color = x - to;
      to = x;
      target.color += color;
    }), endValue, duration)), (object) target);
  }

  public static Tweener DOBlendableColor(this Image target, Color endValue, float duration)
  {
    endValue -= target.color;
    Color to = new Color(0.0f, 0.0f, 0.0f, 0.0f);
    return (Tweener) TweenSettingsExtensions.SetTarget<TweenerCore<Color, Color, ColorOptions>>(Extensions.Blendable<Color, Color, ColorOptions>(DOTween.To((DOGetter<Color>) (() => to), (DOSetter<Color>) (x =>
    {
      Color color = x - to;
      to = x;
      Image image = target;
      image.color = image.color + color;
    }), endValue, duration)), (object) target);
  }

  public static Tweener DOBlendableColor(this Text target, Color endValue, float duration)
  {
    endValue -= target.color;
    Color to = new Color(0.0f, 0.0f, 0.0f, 0.0f);
    return (Tweener) TweenSettingsExtensions.SetTarget<TweenerCore<Color, Color, ColorOptions>>(Extensions.Blendable<Color, Color, ColorOptions>(DOTween.To((DOGetter<Color>) (() => to), (DOSetter<Color>) (x =>
    {
      Color color = x - to;
      to = x;
      Text text = target;
      text.color = text.color + color;
    }), endValue, duration)), (object) target);
  }

  public static class Utils
  {
    public static Vector2 SwitchToRectTransform(RectTransform from, RectTransform to)
    {
      Vector2 vector2_1 = default;
      ref Vector2 local1 = ref vector2_1;
      Rect rect1 = from.rect;
      double num1 = (double) rect1.width * 0.5;
      rect1 = from.rect;
      double xMin1 = (double) rect1.xMin;
      double x1 = num1 + xMin1;
      rect1 = from.rect;
      double num2 = (double) rect1.height * 0.5;
      rect1 = from.rect;
      double yMin1 = (double) rect1.yMin;
      double y1 = num2 + yMin1;
      local1 = new Vector2((float) x1, (float) y1);
      Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint((Camera) null, from.position) + vector2_1;
      Vector2 localPoint;
      RectTransformUtility.ScreenPointToLocalPointInRectangle(to, screenPoint, (Camera) null, out localPoint);
      Vector2 vector2_2 = default;
      ref Vector2 local2 = ref vector2_2;
      Rect rect2 = to.rect;
      double num3 = (double) rect2.width * 0.5;
      rect2 = to.rect;
      double xMin2 = (double) rect2.xMin;
      double x2 = num3 + xMin2;
      rect2 = to.rect;
      double num4 = (double) rect2.height * 0.5;
      rect2 = to.rect;
      double yMin2 = (double) rect2.yMin;
      double y2 = num4 + yMin2;
      local2 = new Vector2((float) x2, (float) y2);
      return to.anchoredPosition + localPoint - vector2_2;
    }
  }
}
