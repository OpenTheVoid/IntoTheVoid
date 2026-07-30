// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Utilities.Enums
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities.Date;
using System;

#nullable disable
namespace Org.BouncyCastle.Utilities;

internal abstract class Enums
{
  internal static Enum GetEnumValue(Type enumType, string s)
  {
    s = s.Length > 0 && char.IsLetter(s[0]) && s.IndexOf(',') < 0 ? s.Replace('-', '_') : throw new ArgumentException();
    s = s.Replace('/', '_');
    return (Enum) Enum.Parse(enumType, s, false);
  }

  internal static Array GetEnumValues(Type enumType) => Enum.GetValues(enumType);

  internal static Enum GetArbitraryValue(Type enumType)
  {
    Array enumValues = Enums.GetEnumValues(enumType);
    int index = (int) (DateTimeUtilities.CurrentUnixMs() & (long) int.MaxValue) % enumValues.Length;
    return (Enum) enumValues.GetValue(index);
  }

  internal static bool IsEnumType(Type t) => t.IsEnum;
}
