// Decompiled with JetBrains decompiler
// Type: XLua.SysGenConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace XLua;

public static class SysGenConfig
{
  [XLua.GCOptimize(OptimizeFlag.Default)]
  private static List<System.Type> GCOptimize
  {
    get
    {
      return new List<System.Type>()
      {
        typeof (Vector2),
        typeof (Vector3),
        typeof (Vector4),
        typeof (Color),
        typeof (Quaternion),
        typeof (Ray),
        typeof (Bounds),
        typeof (Ray2D)
      };
    }
  }

  [XLua.AdditionalProperties]
  private static Dictionary<System.Type, List<string>> AdditionalProperties
  {
    get
    {
      return new Dictionary<System.Type, List<string>>()
      {
        {
          typeof (Ray),
          new List<string>() { "origin", "direction" }
        },
        {
          typeof (Ray2D),
          new List<string>() { "origin", "direction" }
        },
        {
          typeof (Bounds),
          new List<string>() { "center", "extents" }
        }
      };
    }
  }
}
