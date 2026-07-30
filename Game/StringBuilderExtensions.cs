// Decompiled with JetBrains decompiler
// Type: StringBuilderExtensions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Globalization;
using System.Reflection;
using System.Text;

#nullable disable
public static class StringBuilderExtensions
{
  private static readonly char[] ms_digits = new char[16 /*0x10*/]
  {
    '0',
    '1',
    '2',
    '3',
    '4',
    '5',
    '6',
    '7',
    '8',
    '9',
    'A',
    'B',
    'C',
    'D',
    'E',
    'F'
  };
  private static readonly uint ms_default_decimal_places = 5;
  private static readonly char ms_default_pad_char = '0';

  public static StringBuilder Concat(
    this StringBuilder string_builder,
    uint uint_val,
    uint pad_amount,
    char pad_char,
    uint base_val)
  {
    uint val2 = 0;
    uint num = uint_val;
    do
    {
      num /= base_val;
      ++val2;
    }
    while (num > 0U);
    string_builder.Append(pad_char, (int) Math.Max(pad_amount, val2));
    int length = string_builder.Length;
    for (; val2 > 0U; --val2)
    {
      --length;
      string_builder[length] = StringBuilderExtensions.ms_digits[(int) (uint_val % base_val)];
      uint_val /= base_val;
    }
    return string_builder;
  }

  public static StringBuilder Concat(this StringBuilder string_builder, uint uint_val)
  {
    string_builder.Concat(uint_val, 0U, StringBuilderExtensions.ms_default_pad_char, 10U);
    return string_builder;
  }

  public static StringBuilder Concat(
    this StringBuilder string_builder,
    uint uint_val,
    uint pad_amount)
  {
    string_builder.Concat(uint_val, pad_amount, StringBuilderExtensions.ms_default_pad_char, 10U);
    return string_builder;
  }

  public static StringBuilder Concat(
    this StringBuilder string_builder,
    uint uint_val,
    uint pad_amount,
    char pad_char)
  {
    string_builder.Concat(uint_val, pad_amount, pad_char, 10U);
    return string_builder;
  }

  public static StringBuilder Concat(
    this StringBuilder string_builder,
    int int_val,
    uint pad_amount,
    char pad_char,
    uint base_val)
  {
    if (int_val < 0)
    {
      string_builder.Append('-');
      uint uint_val = (uint) (-1 - int_val + 1);
      string_builder.Concat(uint_val, pad_amount, pad_char, base_val);
    }
    else
      string_builder.Concat((uint) int_val, pad_amount, pad_char, base_val);
    return string_builder;
  }

  public static StringBuilder Concat(this StringBuilder string_builder, int int_val)
  {
    string_builder.Concat(int_val, 0U, StringBuilderExtensions.ms_default_pad_char, 10U);
    return string_builder;
  }

  public static StringBuilder Concat(
    this StringBuilder string_builder,
    int int_val,
    uint pad_amount)
  {
    string_builder.Concat(int_val, pad_amount, StringBuilderExtensions.ms_default_pad_char, 10U);
    return string_builder;
  }

  public static StringBuilder Concat(
    this StringBuilder string_builder,
    int int_val,
    uint pad_amount,
    char pad_char)
  {
    string_builder.Concat(int_val, pad_amount, pad_char, 10U);
    return string_builder;
  }

  public static StringBuilder Concat(
    this StringBuilder string_builder,
    float float_val,
    uint decimal_places,
    uint pad_amount,
    char pad_char)
  {
    if (decimal_places == 0U)
    {
      int int_val = (double) float_val < 0.0 ? (int) ((double) float_val - 0.5) : (int) ((double) float_val + 0.5);
      string_builder.Concat(int_val, pad_amount, pad_char, 10U);
    }
    else
    {
      int int_val = (int) float_val;
      string_builder.Concat(int_val, pad_amount, pad_char, 10U);
      string_builder.Append('.');
      float num = Math.Abs(float_val - (float) int_val);
      do
      {
        num *= 10f;
        --decimal_places;
      }
      while (decimal_places > 0U);
      float uint_val = num + 0.5f;
      string_builder.Concat((uint) uint_val, 0U, '0', 10U);
    }
    return string_builder;
  }

  public static StringBuilder Concat(this StringBuilder string_builder, float float_val)
  {
    string_builder.Concat(float_val, StringBuilderExtensions.ms_default_decimal_places, 0U, StringBuilderExtensions.ms_default_pad_char);
    return string_builder;
  }

  public static StringBuilder Concat(
    this StringBuilder string_builder,
    float float_val,
    uint decimal_places)
  {
    string_builder.Concat(float_val, decimal_places, 0U, StringBuilderExtensions.ms_default_pad_char);
    return string_builder;
  }

  public static StringBuilder Concat(
    this StringBuilder string_builder,
    float float_val,
    uint decimal_places,
    uint pad_amount)
  {
    string_builder.Concat(float_val, decimal_places, pad_amount, StringBuilderExtensions.ms_default_pad_char);
    return string_builder;
  }

  public static StringBuilder ConcatFormat<A>(
    this StringBuilder string_builder,
    string format_string,
    A arg1)
    where A : IConvertible
  {
    return string_builder.ConcatFormat<A, int, int, int>(format_string, arg1, 0, 0, 0);
  }

  public static StringBuilder ConcatFormat<A, B>(
    this StringBuilder string_builder,
    string format_string,
    A arg1,
    B arg2)
    where A : IConvertible
    where B : IConvertible
  {
    return string_builder.ConcatFormat<A, B, int, int>(format_string, arg1, arg2, 0, 0);
  }

  public static StringBuilder ConcatFormat<A, B, C>(
    this StringBuilder string_builder,
    string format_string,
    A arg1,
    B arg2,
    C arg3)
    where A : IConvertible
    where B : IConvertible
    where C : IConvertible
  {
    return string_builder.ConcatFormat<A, B, C, int>(format_string, arg1, arg2, arg3, 0);
  }

  public static StringBuilder ConcatFormat<A, B, C, D>(
    this StringBuilder string_builder,
    string format_string,
    A arg1,
    B arg2,
    C arg3,
    D arg4)
    where A : IConvertible
    where B : IConvertible
    where C : IConvertible
    where D : IConvertible
  {
    int startIndex = 0;
    for (int index1 = 0; index1 < format_string.Length; ++index1)
    {
      if (format_string[index1] == '{')
      {
        if (startIndex < index1)
          string_builder.Append(format_string, startIndex, index1 - startIndex);
        uint base_value = 10;
        uint padding = 0;
        uint decimal_places = 5;
        int index2 = index1 + 1;
        char ch = format_string[index2];
        if (ch == '{')
        {
          string_builder.Append('{');
          index1 = index2 + 1;
        }
        else
        {
          index1 = index2 + 1;
          if (format_string[index1] == ':')
          {
            ++index1;
            while (format_string[index1] == '0')
            {
              ++index1;
              ++padding;
            }
            if (format_string[index1] == 'X')
            {
              ++index1;
              base_value = 16U /*0x10*/;
              if (format_string[index1] >= '0' && format_string[index1] <= '9')
              {
                padding = (uint) format_string[index1] - 48U /*0x30*/;
                ++index1;
              }
            }
            else if (format_string[index1] == '.')
            {
              ++index1;
              decimal_places = 0U;
              while (format_string[index1] == '0')
              {
                ++index1;
                ++decimal_places;
              }
            }
          }
          while (format_string[index1] != '}')
            ++index1;
          switch (ch)
          {
            case '0':
              string_builder.ConcatFormatValue<A>(arg1, padding, base_value, decimal_places);
              break;
            case '1':
              string_builder.ConcatFormatValue<B>(arg2, padding, base_value, decimal_places);
              break;
            case '2':
              string_builder.ConcatFormatValue<C>(arg3, padding, base_value, decimal_places);
              break;
            case '3':
              string_builder.ConcatFormatValue<D>(arg4, padding, base_value, decimal_places);
              break;
          }
        }
        startIndex = index1 + 1;
      }
    }
    if (startIndex < format_string.Length)
      string_builder.Append(format_string, startIndex, format_string.Length - startIndex);
    return string_builder;
  }

  private static void ConcatFormatValue<T>(
    this StringBuilder string_builder,
    T arg,
    uint padding,
    uint base_value,
    uint decimal_places)
    where T : IConvertible
  {
    switch (arg.GetTypeCode())
    {
      case TypeCode.Int32:
        string_builder.Concat(arg.ToInt32((IFormatProvider) NumberFormatInfo.CurrentInfo), padding, '0', base_value);
        break;
      case TypeCode.UInt32:
        string_builder.Concat(arg.ToUInt32((IFormatProvider) NumberFormatInfo.CurrentInfo), padding, '0', base_value);
        break;
      case TypeCode.Single:
        string_builder.Concat(arg.ToSingle((IFormatProvider) NumberFormatInfo.CurrentInfo), decimal_places, padding, '0');
        break;
      case TypeCode.String:
        string_builder.Append(Convert.ToString((object) arg));
        break;
    }
  }

  public static void Empty(this StringBuilder string_builder)
  {
    string_builder.Remove(0, string_builder.Length);
  }

  public static string GetGarbageFreeString(this StringBuilder string_builder)
  {
    return (string) string_builder.GetType().GetField("_str", BindingFlags.Instance | BindingFlags.NonPublic).GetValue((object) string_builder);
  }

  public static void GarbageFreeClear(this StringBuilder string_builder)
  {
    string_builder.Length = 0;
    string_builder.Append(' ', string_builder.Capacity);
    string_builder.Length = 0;
  }
}
