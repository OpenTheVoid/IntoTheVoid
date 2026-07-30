// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.TrackTargetInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class TrackTargetInfo
{
  public TrackType TrackType { get; set; }

  public BeUnit Target { get; set; }

  public bool ShowArrow { get; set; }

  public ArrowConfig ArrowConfig { get; set; }

  public NavigationVisualParams NavigationParams { get; set; }

  public INavigationExitStrategy ExitStrategy { get; set; }

  public static TrackTargetInfo CreateQuestTrack(
    InteractiveUnit target,
    int arrowResID,
    float arrowOffset = 0.0f)
  {
    return new TrackTargetInfo()
    {
      TrackType = TrackType.Quest,
      Target = (BeUnit) target,
      ShowArrow = true,
      ArrowConfig = new ArrowConfig()
      {
        ResourceID = arrowResID,
        Offset = new Vector3(0.0f, arrowOffset, 0.0f)
      },
      NavigationParams = NavigationVisualParams.QuestDefault,
      ExitStrategy = (INavigationExitStrategy) new NoAutoExitStrategy()
    };
  }

  public static TrackTargetInfo CreateManualTrack(BeUnit target, float exitDistance = 4f)
  {
    return new TrackTargetInfo()
    {
      TrackType = TrackType.Temporary,
      Target = target,
      ShowArrow = false,
      ArrowConfig = (ArrowConfig) null,
      NavigationParams = NavigationVisualParams.TemporaryDefault,
      ExitStrategy = (INavigationExitStrategy) new DistanceExitStrategy(exitDistance)
    };
  }
}
