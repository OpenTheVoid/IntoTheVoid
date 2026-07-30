// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BaseTrackBindingHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine.Playables;

#nullable disable
namespace TPS.RunTime;

public abstract class BaseTrackBindingHandler : ITrackBindingHandler
{
  public bool Handle(PlayableDirector playable, PlayableBinding bind)
  {
    if (!this.ValidateParameters(playable, bind))
      return false;
    try
    {
      return this.HandleInternal(playable, bind);
    }
    catch (Exception ex)
    {
      LogManager.LogError($"[BaseTrackBindingHandler]处理轨道绑定时发生错误: {ex.Message}\n{ex.StackTrace}");
      return false;
    }
  }

  protected virtual bool ValidateParameters(PlayableDirector playable, PlayableBinding bind)
  {
    return (UnityEngine.Object) playable != (UnityEngine.Object) null && bind.sourceObject != (UnityEngine.Object) null && !bind.streamName.StringIsNull();
  }

  protected abstract bool HandleInternal(PlayableDirector playable, PlayableBinding bind);

  public abstract bool CanHandle(string streamName);
}
