// Decompiled with JetBrains decompiler
// Type: Ink.Runtime.StringValue
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Globalization;

#nullable disable
namespace Ink.Runtime;

public class StringValue : Value<string>
{
  public override ValueType valueType => ValueType.String;

  public override bool isTruthy => this.value.Length > 0;

  public bool isNewline { get; private set; }

  public bool isInlineWhitespace { get; private set; }

  public bool isNonWhitespace => !this.isNewline && !this.isInlineWhitespace;

  public StringValue(string str)
    : base(str)
  {
    this.isNewline = this.value == "\n";
    this.isInlineWhitespace = true;
    foreach (char ch in this.value)
    {
      switch (ch)
      {
        case '\t':
        case ' ':
          continue;
        default:
          this.isInlineWhitespace = false;
          return;
      }
    }
  }

  public StringValue()
    : this("")
  {
  }

  public override Value Cast(ValueType newType)
  {
    if (newType == this.valueType)
      return (Value) this;
    if (newType == ValueType.Int)
    {
      int result;
      return int.TryParse(this.value, out result) ? (Value) new IntValue(result) : (Value) null;
    }
    if (newType != ValueType.Float)
      throw this.BadCastException(newType);
    float result1;
    return float.TryParse(this.value, NumberStyles.Float, (IFormatProvider) CultureInfo.InvariantCulture, out result1) ? (Value) new FloatValue(result1) : (Value) null;
  }
}
