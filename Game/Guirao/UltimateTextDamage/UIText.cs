// Decompiled with JetBrains decompiler
// Type: Guirao.UltimateTextDamage.UIText
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using UnityEngine;

#nullable disable
namespace Guirao.UltimateTextDamage;

public struct UIText
{
  public string Text;
  public float RawValue;
  public Vector3 TargetPos;
  public string Key;
  public int KeyHashCode;
  public float Size;
  public float Intensity;
  public bool IsDot;
  public bool DontMergeText;

  public static UIText Default(
    string text,
    Vector3 targetPos,
    string key = "default",
    float size = 1f,
    float intensity = 0.0f)
  {
    return new UIText()
    {
      Text = text,
      TargetPos = targetPos,
      Key = key,
      Size = size,
      Intensity = intensity,
      IsDot = false
    };
  }

  public bool CanMergeWith(UIText other)
  {
    return !this.DontMergeText && this.IsDot == other.IsDot && this.KeyHashCode == other.KeyHashCode && !(this.Key != other.Key) && (double) Vector3.SqrMagnitude(this.TargetPos - other.TargetPos) < 1.0;
  }

  public UIText MergeWith(UIText other)
  {
    return new UIText()
    {
      Text = this.FormatMergedText(this.RawValue + other.RawValue),
      RawValue = this.RawValue + other.RawValue,
      TargetPos = this.TargetPos,
      Key = this.Key,
      Size = this.Size,
      Intensity = this.Intensity,
      IsDot = this.IsDot
    };
  }

  private string FormatMergedText(float value)
  {
    if (this.Text.Contains("<color="))
    {
      string[] strArray = this.Text.Split(new string[2]
      {
        "<color=",
        ">"
      }, StringSplitOptions.None);
      if (strArray.Length >= 2)
        return GameFramework.Utility.Text.Format<string, float>("<color={0}>{1:F0}</color>", strArray[1], value);
    }
    return value.ToString("F0");
  }
}
