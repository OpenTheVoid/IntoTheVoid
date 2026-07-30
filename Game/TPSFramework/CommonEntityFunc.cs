// Decompiled with JetBrains decompiler
// Type: TPSFramework.CommonEntityFunc
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Diagnostics;
using TPS.RunTime;

#nullable disable
namespace TPSFramework;

public static class CommonEntityFunc
{
  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public static void SetName(this BaseObject baseObject, string effectName)
  {
    baseObject.name = effectName;
  }
}
