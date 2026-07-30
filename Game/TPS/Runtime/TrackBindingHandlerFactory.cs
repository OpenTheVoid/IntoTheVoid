// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.TrackBindingHandlerFactory
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime;

public static class TrackBindingHandlerFactory
{
  private static readonly Dictionary<string, ITrackBindingHandler> _handlers = new Dictionary<string, ITrackBindingHandler>();
  private static readonly List<ITrackBindingHandler> _regexHandlers = new List<ITrackBindingHandler>();
  private static bool _initialized = false;

  private static void Initialize()
  {
    if (TrackBindingHandlerFactory._initialized)
      return;
    TrackBindingHandlerFactory.RegisterHandler((ITrackBindingHandler) new CinemachineTrackHandler());
    TrackBindingHandlerFactory.RegisterHandler((ITrackBindingHandler) new VolumeTrackHandler());
    TrackBindingHandlerFactory.RegisterHandler((ITrackBindingHandler) new CharacterAnimationTrackHandler());
    TrackBindingHandlerFactory.RegisterHandler((ITrackBindingHandler) new PlayableTrackHandler());
    TrackBindingHandlerFactory.RegisterHandler((ITrackBindingHandler) new EffectEventTrackHandler());
    TrackBindingHandlerFactory.RegisterHandler((ITrackBindingHandler) new CharacterObjectEventTrackHandler());
    TrackBindingHandlerFactory.RegisterHandler((ITrackBindingHandler) new RoomVolumeTrackHandler());
    TrackBindingHandlerFactory.RegisterHandler((ITrackBindingHandler) new CameraControlTrackHandler());
    TrackBindingHandlerFactory.RegisterRegexHandler((ITrackBindingHandler) new InteractionNPCTrackHandler());
    TrackBindingHandlerFactory.RegisterRegexHandler((ITrackBindingHandler) new SceneLevelTrackHandler());
    TrackBindingHandlerFactory._initialized = true;
  }

  private static void RegisterHandler(ITrackBindingHandler handler)
  {
    switch (handler)
    {
      case CinemachineTrackHandler _:
        TrackBindingHandlerFactory._handlers["Cinemachine Track"] = handler;
        break;
      case VolumeTrackHandler _:
        TrackBindingHandlerFactory._handlers["Half Tone Event Track"] = handler;
        TrackBindingHandlerFactory._handlers["Radial Blur Event Track"] = handler;
        TrackBindingHandlerFactory._handlers["Post Out Line Event Track"] = handler;
        break;
      case CharacterAnimationTrackHandler _:
        TrackBindingHandlerFactory._handlers["Character Animation Track"] = handler;
        break;
      case PlayableTrackHandler _:
        TrackBindingHandlerFactory._handlers["Playable Track"] = handler;
        break;
      case EffectEventTrackHandler _:
        TrackBindingHandlerFactory._handlers["Effect Event Track"] = handler;
        break;
      case CharacterObjectEventTrackHandler _:
        TrackBindingHandlerFactory._handlers["Character Object Event Track"] = handler;
        break;
      case RoomVolumeTrackHandler _:
        TrackBindingHandlerFactory._handlers["RoomVolumeTrack"] = handler;
        break;
      case CameraControlTrackHandler _:
        TrackBindingHandlerFactory._handlers["Camera Control Track"] = handler;
        break;
    }
  }

  private static void RegisterRegexHandler(ITrackBindingHandler handler)
  {
    TrackBindingHandlerFactory._regexHandlers.Add(handler);
  }

  public static ITrackBindingHandler GetHandler(string streamName)
  {
    TrackBindingHandlerFactory.Initialize();
    ITrackBindingHandler handler;
    if (TrackBindingHandlerFactory._handlers.TryGetValue(streamName, out handler))
      return handler;
    foreach (ITrackBindingHandler regexHandler in TrackBindingHandlerFactory._regexHandlers)
    {
      if (regexHandler.CanHandle(streamName))
        return regexHandler;
    }
    return (ITrackBindingHandler) null;
  }
}
