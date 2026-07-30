// Decompiled with JetBrains decompiler
// Type: PixelCrushers.RuntimeTypeUtility
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

#nullable disable
namespace PixelCrushers;

public static class RuntimeTypeUtility
{
  public static Type GetTypeFromName(string typeName)
  {
    foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
    {
      try
      {
        Type type = assembly.GetType(typeName);
        if (type != (Type) null)
          return type;
      }
      catch (Exception ex)
      {
      }
    }
    return (Type) null;
  }

  public static Assembly[] GetAssemblies() => AppDomain.CurrentDomain.GetAssemblies();

  public static Type GetWrapperType(Type type)
  {
    if (!(type == (Type) null))
    {
      if (type.Namespace.StartsWith("PixelCrushers"))
      {
        try
        {
          string wrapperName = $"{type.Namespace}.Wrappers.{type.Name}";
          foreach (Assembly assembly in RuntimeTypeUtility.GetAssemblies())
          {
            try
            {
              Type[] array = ((IEnumerable<Type>) assembly.GetExportedTypes()).Where<Type>((Func<Type, bool>) (assemblyType => string.Equals(assemblyType.FullName, wrapperName))).ToArray<Type>();
              if (array.Length != 0)
                return array[0];
            }
            catch (Exception ex)
            {
            }
          }
        }
        catch (Exception ex)
        {
        }
        return (Type) null;
      }
    }
    return type;
  }
}
