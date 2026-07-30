// Decompiled with JetBrains decompiler
// Type: Ink.Runtime.FloatValue
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Globalization;

#nullable disable
namespace Ink.Runtime;

public class FloatValue(float val) : Value<float>(val)
{
  public override ValueType valueType => ValueType.Float;

  public override bool isTruthy => (double) this.value != 0.0;

  public FloatValue()
    : this(0.0f)
  {
  }

  public override Value Cast(ValueType newType)
  {
    if (newType == this.valueType)
      return (Value) this;
    switch (newType)
    {
      case ValueType.Bool:
        return (Value) new BoolValue((double) this.value != 0.0);
      case ValueType.Int:
        return (Value) new IntValue((int) this.value);
      case ValueType.String:
        return (Value) new StringValue(this.value.ToString((IFormatProvider) CultureInfo.InvariantCulture) ?? "");
      default:
        throw this.BadCastException(newType);
    }
  }
}
