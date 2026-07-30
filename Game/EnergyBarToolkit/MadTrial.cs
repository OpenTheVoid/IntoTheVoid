// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.MadTrial
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

public class MadTrial
{
  public const string TRIAL_DURATION = "_TRIAL_DURATION_";

  public static bool isTrialVersion => !"_TRIAL_DURATION_".StartsWith("_");

  public static void InfoLabel(string text)
  {
    GUIContent content = new GUIContent(text);
    Vector2 vector2 = GUI.skin.label.CalcSize(content);
    GUI.color = Color.black;
    GUI.Label(new Rect((float) ((double) Screen.width - (double) vector2.x - 5.0 + 1.0), (float) ((double) Screen.height - (double) vector2.y - 5.0 + 1.0), vector2.x, vector2.y), content);
    GUI.color = Color.white;
    GUI.Label(new Rect((float) ((double) Screen.width - (double) vector2.x - 5.0), (float) ((double) Screen.height - (double) vector2.y - 5.0), vector2.x, vector2.y), content);
  }
}
