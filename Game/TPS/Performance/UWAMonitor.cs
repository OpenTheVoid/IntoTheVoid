// Decompiled with JetBrains decompiler
// Type: TPS.Performance.UWAMonitor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Diagnostics;

#nullable disable
namespace TPS.Performance;

public static class UWAMonitor
{
  [Conditional("UWA_ENABLE")]
  public static void PushSample(string sampleName)
  {
  }

  [Conditional("UWA_ENABLE")]
  public static void PopSample()
  {
  }

  public static void BeginPreload(string scopeName)
  {
  }

  public static void EndPreload()
  {
  }

  public static void BeginRelease()
  {
  }

  public static void EndRelease()
  {
  }
}
