// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.EnergyBarCommons
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

public class EnergyBarCommons
{
  public static void SmoothDisplayValue(ref float displayValue, float target, float speed)
  {
    if (!Application.isPlaying)
    {
      displayValue = target;
    }
    else
    {
      float f1 = target - displayValue;
      if ((double) f1 == 0.0)
        return;
      float f2 = ((double) f1 >= 0.0 ? speed : -speed) * Time.deltaTime;
      if ((double) Mathf.Abs(f2) > (double) Mathf.Abs(f1))
        displayValue = target;
      else
        displayValue += f2;
    }
  }

  public static bool Blink(float val, float blinkVal, float rate, ref float accum)
  {
    return (double) val <= (double) blinkVal && EnergyBarCommons.Blink(rate, ref accum);
  }

  public static bool Blink(float rate, ref float accum)
  {
    float num1 = rate * 2f;
    if ((double) rate > 0.0)
    {
      accum += Time.deltaTime;
      int num2 = (int) ((double) accum / (1.0 / (double) rate));
      accum -= 1f / rate * (float) num2;
    }
    return (double) accum > 1.0 / (double) num1;
  }
}
