// Decompiled with JetBrains decompiler
// Type: AudioEventBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UniRx.Async;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
public class AudioEventBehaviour : PlayableBehaviour
{
  public GameObject musicEmitter;
  public int voiceResID;
  private bool _shouldStop;
  private GameObject _targetGameObject;

  public override void OnBehaviourPlay(Playable playable, FrameData info)
  {
    this._shouldStop = false;
    if (this.voiceResID == 0)
      return;
    int characterId = Singleton<CharacterManager>.instance.characterID;
    if ((Object) this.musicEmitter != (Object) null)
    {
      this._targetGameObject = this.musicEmitter;
      UniRx.Async.UniTaskExtensions.Forget(this.PlayVoiceWithStopCheck(this.voiceResID, characterId, this.musicEmitter));
    }
    else
    {
      SelfObject beObject = Singleton<CharacterManager>.instance.Character?.beObject;
      if (!(bool) (Object) beObject)
        return;
      this._targetGameObject = beObject.gameObject;
      UniRx.Async.UniTaskExtensions.Forget(this.PlayVoiceWithStopCheck(this.voiceResID, characterId, beObject.gameObject));
    }
  }

  private async UniTask PlayVoiceWithStopCheck(int voiceResID, int castID, GameObject emitter)
  {
    await Singleton<AudioManager>.instance.PlayBeUnitVoice(voiceResID, castID, emitter);
    if (!this._shouldStop || !((Object) this._targetGameObject != (Object) null))
      return;
    Singleton<AudioManager>.instance.StopTimelineBGM(this._targetGameObject);
  }

  public override void OnGraphStop(Playable playable)
  {
    this._shouldStop = true;
    GameObject gameObject = (GameObject) null;
    if ((Object) this.musicEmitter != (Object) null)
    {
      gameObject = this.musicEmitter;
    }
    else
    {
      SelfObject beObject = Singleton<CharacterManager>.instance.Character?.beObject;
      if ((bool) (Object) beObject)
        gameObject = beObject.gameObject;
    }
    if (!((Object) gameObject != (Object) null))
      return;
    Singleton<AudioManager>.instance.StopTimelineBGM(gameObject);
  }
}
