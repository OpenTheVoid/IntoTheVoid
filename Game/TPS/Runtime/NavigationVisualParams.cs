// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.NavigationVisualParams
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public struct NavigationVisualParams
{
  public Color Color;

  public static NavigationVisualParams Default
  {
    get
    {
      return new NavigationVisualParams()
      {
        Color = Color.white
      };
    }
  }

  public static NavigationVisualParams QuestDefault
  {
    get
    {
      return new NavigationVisualParams()
      {
        Color = new Color(1f, 0.8f, 0.0f, 1f)
      };
    }
  }

  public static NavigationVisualParams TemporaryDefault
  {
    get
    {
      return new NavigationVisualParams()
      {
        Color = new Color(0.0f, 0.8f, 1f, 1f)
      };
    }
  }
}
