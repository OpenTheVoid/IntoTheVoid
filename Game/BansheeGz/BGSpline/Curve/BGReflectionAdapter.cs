// Decompiled with JetBrains decompiler
// Type: BansheeGz.BGSpline.Curve.BGReflectionAdapter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace BansheeGz.BGSpline.Curve;

public static class BGReflectionAdapter
{
  public static object[] GetCustomAttributes(Type type, Type attributeType, bool inherit)
  {
    return type.GetCustomAttributes(attributeType, inherit);
  }

  public static bool IsAbstract(Type type) => type.IsAbstract;

  public static bool IsClass(Type type) => type.IsClass;

  public static bool IsSubclassOf(Type type, Type typeToCheck) => type.IsSubclassOf(typeToCheck);

  public static bool IsValueType(Type type) => type.IsValueType;
}
