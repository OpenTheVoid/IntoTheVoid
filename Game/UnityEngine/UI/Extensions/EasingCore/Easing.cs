// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.EasingCore.Easing
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace UnityEngine.UI.Extensions.EasingCore;

public static class Easing
{
  public static EasingFunction Get(Ease type)
  {
    switch (type)
    {
      case Ease.Linear:
        return new EasingFunction(linear);
      case Ease.InBack:
        return new EasingFunction(inBack);
      case Ease.InBounce:
        return new EasingFunction(inBounce);
      case Ease.InCirc:
        return new EasingFunction(inCirc);
      case Ease.InCubic:
        return new EasingFunction(inCubic);
      case Ease.InElastic:
        return new EasingFunction(inElastic);
      case Ease.InExpo:
        return new EasingFunction(inExpo);
      case Ease.InQuad:
        return new EasingFunction(inQuad);
      case Ease.InQuart:
        return new EasingFunction(inQuart);
      case Ease.InQuint:
        return new EasingFunction(inQuint);
      case Ease.InSine:
        return new EasingFunction(inSine);
      case Ease.OutBack:
        return new EasingFunction(outBack);
      case Ease.OutBounce:
        return new EasingFunction(outBounce);
      case Ease.OutCirc:
        return new EasingFunction(outCirc);
      case Ease.OutCubic:
        return new EasingFunction(outCubic);
      case Ease.OutElastic:
        return new EasingFunction(outElastic);
      case Ease.OutExpo:
        return new EasingFunction(outExpo);
      case Ease.OutQuad:
        return new EasingFunction(outQuad);
      case Ease.OutQuart:
        return new EasingFunction(outQuart);
      case Ease.OutQuint:
        return new EasingFunction(outQuint);
      case Ease.OutSine:
        return new EasingFunction(outSine);
      case Ease.InOutBack:
        return new EasingFunction(inOutBack);
      case Ease.InOutBounce:
        return new EasingFunction(inOutBounce);
      case Ease.InOutCirc:
        return new EasingFunction(inOutCirc);
      case Ease.InOutCubic:
        return new EasingFunction(inOutCubic);
      case Ease.InOutElastic:
        return new EasingFunction(inOutElastic);
      case Ease.InOutExpo:
        return new EasingFunction(inOutExpo);
      case Ease.InOutQuad:
        return new EasingFunction(inOutQuad);
      case Ease.InOutQuart:
        return new EasingFunction(inOutQuart);
      case Ease.InOutQuint:
        return new EasingFunction(inOutQuint);
      case Ease.InOutSine:
        return new EasingFunction(inOutSine);
      default:
        return new EasingFunction(linear);
    }

    static float linear(float t) => t;

    static float inBack(float t)
    {
      return (float) ((double) t * (double) t * (double) t - (double) t * (double) Mathf.Sin(t * 3.14159274f));
    }

    static float outBack(float t) => 1f - inBack(1f - t);

    static float inOutBack(float t)
    {
      return (double) t >= 0.5 ? (float) (0.5 * (double) outBack((float) (2.0 * (double) t - 1.0)) + 0.5) : 0.5f * inBack(2f * t);
    }

    static float inBounce(float t) => 1f - outBounce(1f - t);

    static float outBounce(float t)
    {
      if ((double) t < 0.36363637447357178)
        return (float) (121.0 * (double) t * (double) t / 16.0);
      if ((double) t < 0.72727274894714355)
        return (float) (9.0749998092651367 * (double) t * (double) t - 9.8999996185302734 * (double) t + 3.4000000953674316);
      return (double) t >= 0.89999997615814209 ? (float) (10.800000190734863 * (double) t * (double) t - 20.520000457763672 * (double) t + 10.720000267028809) : (float) (12.066481590270996 * (double) t * (double) t - 19.635457992553711 * (double) t + 8.89806079864502);
    }

    static float inOutBounce(float t)
    {
      return (double) t >= 0.5 ? (float) (0.5 * (double) outBounce((float) (2.0 * (double) t - 1.0)) + 0.5) : 0.5f * inBounce(2f * t);
    }

    static float inCirc(float t) => 1f - Mathf.Sqrt((float) (1.0 - (double) t * (double) t));

    static float outCirc(float t) => Mathf.Sqrt((2f - t) * t);

    static float inOutCirc(float t)
    {
      return (double) t >= 0.5 ? (float) (0.5 * ((double) Mathf.Sqrt((float) (-(2.0 * (double) t - 3.0) * (2.0 * (double) t - 1.0))) + 1.0)) : (float) (0.5 * (1.0 - (double) Mathf.Sqrt((float) (1.0 - 4.0 * ((double) t * (double) t)))));
    }

    static float inCubic(float t) => t * t * t;

    static float outCubic(float t) => inCubic(t - 1f) + 1f;

    static float inOutCubic(float t)
    {
      return (double) t >= 0.5 ? (float) (0.5 * (double) inCubic((float) (2.0 * (double) t - 2.0)) + 1.0) : 4f * t * t * t;
    }

    static float inElastic(float t)
    {
      return Mathf.Sin(20.4203529f * t) * Mathf.Pow(2f, (float) (10.0 * ((double) t - 1.0)));
    }

    static float outElastic(float t)
    {
      return (float) ((double) Mathf.Sin((float) (-20.420352935791016 * ((double) t + 1.0))) * (double) Mathf.Pow(2f, -10f * t) + 1.0);
    }

    static float inOutElastic(float t)
    {
      return (double) t >= 0.5 ? (float) (0.5 * ((double) Mathf.Sin((float) (-20.420352935791016 * (2.0 * (double) t - 1.0 + 1.0))) * (double) Mathf.Pow(2f, (float) (-10.0 * (2.0 * (double) t - 1.0))) + 2.0)) : 0.5f * Mathf.Sin((float) (20.420352935791016 * (2.0 * (double) t))) * Mathf.Pow(2f, (float) (10.0 * (2.0 * (double) t - 1.0)));
    }

    static float inExpo(float t)
    {
      return !Mathf.Approximately(0.0f, t) ? Mathf.Pow(2f, (float) (10.0 * ((double) t - 1.0))) : t;
    }

    static float outExpo(float t) => !Mathf.Approximately(1f, t) ? 1f - Mathf.Pow(2f, -10f * t) : t;

    static float inOutExpo(float v)
    {
      if (Mathf.Approximately(0.0f, v) || Mathf.Approximately(1f, v))
        return v;
      return (double) v >= 0.5 ? (float) (-0.5 * (double) Mathf.Pow(2f, (float) (-20.0 * (double) v + 10.0)) + 1.0) : 0.5f * Mathf.Pow(2f, (float) (20.0 * (double) v - 10.0));
    }

    static float inQuad(float t) => t * t;

    static float outQuad(float t) => (float) (-(double) t * ((double) t - 2.0));

    static float inOutQuad(float t)
    {
      return (double) t >= 0.5 ? (float) (-2.0 * (double) t * (double) t + 4.0 * (double) t - 1.0) : 2f * t * t;
    }

    static float inQuart(float t) => t * t * t * t;

    static float outQuart(float t)
    {
      float num = t - 1f;
      return (float) ((double) num * (double) num * (double) num * (1.0 - (double) t) + 1.0);
    }

    static float inOutQuart(float t)
    {
      return (double) t >= 0.5 ? (float) (-8.0 * (double) inQuart(t - 1f) + 1.0) : 8f * inQuart(t);
    }

    static float inQuint(float t) => t * t * t * t * t;

    static float outQuint(float t) => inQuint(t - 1f) + 1f;

    static float inOutQuint(float t)
    {
      return (double) t >= 0.5 ? (float) (0.5 * (double) inQuint((float) (2.0 * (double) t - 2.0)) + 1.0) : 16f * inQuint(t);
    }

    static float inSine(float t)
    {
      return Mathf.Sin((float) (((double) t - 1.0) * 1.5707963705062866)) + 1f;
    }

    static float outSine(float t) => Mathf.Sin(t * 1.57079637f);

    static float inOutSine(float t) => (float) (0.5 * (1.0 - (double) Mathf.Cos(t * 3.14159274f)));
  }
}
