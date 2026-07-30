// Decompiled with JetBrains decompiler
// Type: SoftMasking.MaterialReplacer
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using UnityEngine;

#nullable disable
namespace SoftMasking;

public static class MaterialReplacer
{
  private static List<IMaterialReplacer> _globalReplacers;

  public static IEnumerable<IMaterialReplacer> globalReplacers
  {
    get
    {
      if (MaterialReplacer._globalReplacers == null)
        MaterialReplacer._globalReplacers = MaterialReplacer.CollectGlobalReplacers().ToList<IMaterialReplacer>();
      return (IEnumerable<IMaterialReplacer>) MaterialReplacer._globalReplacers;
    }
  }

  private static IEnumerable<IMaterialReplacer> CollectGlobalReplacers()
  {
    return (IEnumerable<IMaterialReplacer>) new List<IMaterialReplacer>()
    {
      (IMaterialReplacer) new SoftMasking.TextMeshPro.MaterialReplacer()
    };
  }

  private static bool IsMaterialReplacerType(System.Type t)
  {
    return !(t is TypeBuilder) && !t.IsAbstract && t.IsDefined(typeof (GlobalMaterialReplacerAttribute), false) && typeof (IMaterialReplacer).IsAssignableFrom(t);
  }

  private static IMaterialReplacer TryCreateInstance(System.Type t)
  {
    try
    {
      return (IMaterialReplacer) Activator.CreateInstance(t);
    }
    catch (Exception ex)
    {
      Debug.LogErrorFormat("Could not create instance of {0}: {1}", new object[2]
      {
        (object) t.Name,
        (object) ex
      });
      return (IMaterialReplacer) null;
    }
  }

  private static IEnumerable<System.Type> GetTypesSafe(this Assembly asm)
  {
    try
    {
      return (IEnumerable<System.Type>) asm.GetTypes();
    }
    catch (ReflectionTypeLoadException ex)
    {
      return ((IEnumerable<System.Type>) ex.Types).Where<System.Type>((Func<System.Type, bool>) (t => t != (System.Type) null));
    }
  }
}
