// Decompiled with JetBrains decompiler
// Type: Guirao.UltimateTextDamage.DamageTextData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace Guirao.UltimateTextDamage;

public struct DamageTextData
{
  public string DamageValue;
  public float RawValue;
  public Vector3 Position;
  public float Size;
  public string Key;
  public bool DontMergeText;
  public bool IsDot;

  public UIText ToUIText()
  {
    return new UIText()
    {
      Text = this.DamageValue,
      RawValue = this.RawValue,
      TargetPos = this.Position,
      Key = this.Key,
      Size = this.Size,
      IsDot = this.IsDot,
      DontMergeText = this.DontMergeText
    };
  }
}
