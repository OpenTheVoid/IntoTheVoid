// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Utility.TimeUtility
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Utility;

public class TimeUtility
{
  private const int c_TargetFramerate = 30;

  public static float FramerateDeltaTime => Time.deltaTime * 30f;

  public static float DeltaTimeScaled => Time.deltaTime * Time.timeScale;
}
