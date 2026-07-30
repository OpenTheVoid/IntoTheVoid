// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Level.StalkerConfigValidator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System.Collections.Generic;
using TPSData;

#nullable disable
namespace TPS.RunTime.Level;

public static class StalkerConfigValidator
{
  public static bool ValidateConfig(out string errorMessage)
  {
    errorMessage = string.Empty;
    int[] stalkerParameter = GameConfigUtilities.StalkerParameter;
    if (stalkerParameter == null || stalkerParameter.Length < 4)
    {
      errorMessage = "StalkerParameter 配置有问题";
      return false;
    }
    float[] stalkerWeightSet = GameConfigUtilities.StalkerWeightSet;
    float[] stalkerSpawnRate = GameConfigUtilities.StalkerSpawnRate;
    if (!LinqExtensions.IsNullOrEmpty<float>((IList<float>) stalkerWeightSet) && !LinqExtensions.IsNullOrEmpty<float>((IList<float>) stalkerSpawnRate) && stalkerWeightSet.Length == stalkerSpawnRate.Length)
      return true;
    errorMessage = "StalkerWeightSet or StalkerSpawnRate 配置有问题";
    return false;
  }
}
