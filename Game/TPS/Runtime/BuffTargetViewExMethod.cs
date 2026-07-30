// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BuffTargetViewExMethod
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Guirao.UltimateTextDamage;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public static class BuffTargetViewExMethod
{
  private static void SpawnBuffText(this IBuffTargetView self, string text)
  {
    if (self == null || (Object) self.BuffUISpawnerPos == (Object) null)
      return;
    UltimateTextDamageManager.Add(text, self.BuffUISpawnerPos.position);
  }

  public static void ShowImmune(this IBuffTargetView self, int buffID)
  {
    if ((GlobalConfig.instance.ShowBuffTrigger & BuffOperator.Immune) == (BuffOperator) 0)
      return;
    self.SpawnBuffText($"Immune {buffID}");
  }

  public static void ShowAddBuff(this IBuffTargetView self, int buffID)
  {
    if ((GlobalConfig.instance.ShowBuffTrigger & BuffOperator.Add) == (BuffOperator) 0)
      return;
    self.SpawnBuffText($"Add {buffID}");
  }

  public static void ShowRefreshBuff(this IBuffTargetView self, int buffID)
  {
    if ((GlobalConfig.instance.ShowBuffTrigger & BuffOperator.Refresh) == (BuffOperator) 0)
      return;
    self.SpawnBuffText($"Refresh {buffID}");
  }

  public static void ShowRemoveBuff(this IBuffTargetView self, int buffID)
  {
    if ((GlobalConfig.instance.ShowBuffTrigger & BuffOperator.Remove) == (BuffOperator) 0)
      return;
    self.SpawnBuffText($"Remove {buffID}");
  }
}
