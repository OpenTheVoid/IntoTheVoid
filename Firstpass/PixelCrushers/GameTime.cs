// Decompiled with JetBrains decompiler
// Type: PixelCrushers.GameTime
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace PixelCrushers;

public static class GameTime
{
  private static GameTimeMode s_mode;
  private static float s_manualTime;
  private static float s_manualDeltaTime;
  private static bool s_manualPaused;

  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
  private static void InitStaticVariables()
  {
    GameTime.s_mode = GameTimeMode.UnityStandard;
    GameTime.s_manualTime = 0.0f;
    GameTime.s_manualDeltaTime = 0.0f;
    GameTime.s_manualPaused = false;
  }

  public static GameTimeMode mode
  {
    get => GameTime.s_mode;
    set => GameTime.s_mode = value;
  }

  public static float time
  {
    get
    {
      switch (GameTime.mode)
      {
        case GameTimeMode.Realtime:
          return Time.realtimeSinceStartup;
        case GameTimeMode.Manual:
          return GameTime.s_manualTime;
        default:
          return Time.time;
      }
    }
    set => GameTime.s_manualTime = value;
  }

  public static float deltaTime
  {
    get
    {
      switch (GameTime.mode)
      {
        case GameTimeMode.Manual:
          return GameTime.s_manualDeltaTime;
        default:
          return Time.deltaTime;
      }
    }
    set => GameTime.s_manualDeltaTime = value;
  }

  public static float timeScale => Time.timeScale;

  public static bool isPaused
  {
    get
    {
      switch (GameTime.mode)
      {
        case GameTimeMode.Realtime:
          return false;
        case GameTimeMode.Manual:
          return GameTime.s_manualPaused;
        default:
          return Mathf.Approximately(0.0f, Time.timeScale);
      }
    }
    set
    {
      switch (GameTime.mode)
      {
        case GameTimeMode.Realtime:
          break;
        case GameTimeMode.Manual:
          GameTime.s_manualPaused = value;
          break;
        default:
          Time.timeScale = value ? 1f : 0.0f;
          break;
      }
    }
  }
}
