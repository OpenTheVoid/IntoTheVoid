// Decompiled with JetBrains decompiler
// Type: Ink.Stats
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Ink.Parsed;
using System.Collections.Generic;

#nullable disable
namespace Ink;

public struct Stats
{
  public int words;
  public int knots;
  public int stitches;
  public int functions;
  public int choices;
  public int gathers;
  public int diverts;

  public static Stats Generate(Story story)
  {
    Stats stats = new Stats();
    List<Text> all1 = story.FindAll<Text>();
    stats.words = 0;
    foreach (Text text in all1)
    {
      int num = 0;
      bool flag = true;
      foreach (char ch in text.text)
      {
        switch (ch)
        {
          case '\t':
          case '\n':
          case '\r':
          case ' ':
            flag = true;
            break;
          default:
            if (flag)
            {
              ++num;
              flag = false;
              break;
            }
            break;
        }
      }
      stats.words += num;
    }
    List<Knot> all2 = story.FindAll<Knot>();
    stats.knots = all2.Count;
    stats.functions = 0;
    foreach (FlowBase flowBase in all2)
    {
      if (flowBase.isFunction)
        ++stats.functions;
    }
    List<Stitch> all3 = story.FindAll<Stitch>();
    stats.stitches = all3.Count;
    List<Choice> all4 = story.FindAll<Choice>();
    stats.choices = all4.Count;
    List<Gather> all5 = story.FindAll<Gather>((Object.FindQueryFunc<Gather>) (g => g.debugMetadata != null));
    stats.gathers = all5.Count;
    List<Divert> all6 = story.FindAll<Divert>();
    stats.diverts = all6.Count - 1;
    return stats;
  }
}
