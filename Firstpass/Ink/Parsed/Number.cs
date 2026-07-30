// Decompiled with JetBrains decompiler
// Type: Ink.Parsed.Number
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Ink.Runtime;
using System;
using System.Globalization;

#nullable disable
namespace Ink.Parsed;

public class Number : Expression
{
  public object value;

  public Number(object value)
  {
    switch (value)
    {
      case int _:
      case float _:
      case bool _:
        this.value = value;
        break;
      default:
        throw new Exception("Unexpected object type in Number");
    }
  }

  public override void GenerateIntoContainer(Container container)
  {
    if (this.value is int)
      container.AddContent((Ink.Runtime.Object) new IntValue((int) this.value));
    else if (this.value is float)
    {
      container.AddContent((Ink.Runtime.Object) new FloatValue((float) this.value));
    }
    else
    {
      if (!(this.value is bool))
        return;
      container.AddContent((Ink.Runtime.Object) new BoolValue((bool) this.value));
    }
  }

  public override string ToString()
  {
    return this.value is float ? ((float) this.value).ToString((IFormatProvider) CultureInfo.InvariantCulture) : this.value.ToString();
  }

  public override bool Equals(object obj)
  {
    Number number = obj as Number;
    return !((Object) number == (Object) null) && this.value.Equals(number.value);
  }

  public override int GetHashCode() => this.value.GetHashCode();
}
