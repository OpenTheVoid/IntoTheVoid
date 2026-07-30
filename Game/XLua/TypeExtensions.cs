// Decompiled with JetBrains decompiler
// Type: XLua.TypeExtensions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace XLua;

internal static class TypeExtensions
{
  public static bool IsValueType(this Type type) => type.IsValueType;

  public static bool IsEnum(this Type type) => type.IsEnum;

  public static bool IsPrimitive(this Type type) => type.IsPrimitive;

  public static bool IsAbstract(this Type type) => type.IsAbstract;

  public static bool IsSealed(this Type type) => type.IsSealed;

  public static bool IsInterface(this Type type) => type.IsInterface;

  public static bool IsClass(this Type type) => type.IsClass;

  public static Type BaseType(this Type type) => type.BaseType;

  public static bool IsGenericType(this Type type) => type.IsGenericType;

  public static bool IsGenericTypeDefinition(this Type type) => type.IsGenericTypeDefinition;

  public static bool IsNestedPublic(this Type type) => type.IsNestedPublic;

  public static bool IsPublic(this Type type) => type.IsPublic;

  public static string GetFriendlyName(this Type type)
  {
    if (type == typeof (int))
      return "int";
    if (type == typeof (short))
      return "short";
    if (type == typeof (byte))
      return "byte";
    if (type == typeof (bool))
      return "bool";
    if (type == typeof (long))
      return "long";
    if (type == typeof (float))
      return "float";
    if (type == typeof (double))
      return "double";
    if (type == typeof (Decimal))
      return "decimal";
    if (type == typeof (string))
      return "string";
    return type.IsGenericType() ? $"{type.FullName.Split('`', StringSplitOptions.None)[0]}<{string.Join(", ", ((IEnumerable<Type>) type.GetGenericArguments()).Select<Type, string>((Func<Type, string>) (x => x.GetFriendlyName())).ToArray<string>())}>" : type.FullName;
  }
}
