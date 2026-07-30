// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.WheelPoseController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Abilities;
using System;
using System.Collections.Generic;
using System.Linq;
using TPSData;
using UniRx.Async;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

#nullable disable
namespace TPS.RunTime;

[RequireComponent(typeof (PlayableDirector))]
public class WheelPoseController : MonoBehaviour, INotificationReceiver
{
  private PlayableDirector playableDirector;
  private Animator animator;
  private Dictionary<int, UniTask<PlayableAsset>> _playableAssets;
  private WheelActionSht lastParam;
  private GameObject audioGameObject;
  private BeObject _beObject;
  private Vector3 originalAnchorOffset;
  private bool isAnchorOffsetModified;
  private const float WheelAnchorOffsetZOffset = -3f;
  private double rewindTime;
  private bool disable;

  private void Awake()
  {
    this.playableDirector = this.gameObject.SafeAddComponent<PlayableDirector>();
    this.playableDirector.playOnAwake = false;
    this.playableDirector.timeUpdateMode = DirectorUpdateMode.GameTime;
    this.playableDirector.extrapolationMode = DirectorWrapMode.None;
    this.playableDirector.stopped += new Action<PlayableDirector>(this.Stopped);
    this.animator = this.GetComponent<Animator>();
    this._playableAssets = new Dictionary<int, UniTask<PlayableAsset>>();
  }

  private void OnEnable() => this.disable = false;

  private void OnDisable()
  {
    this.disable = true;
    this.Stop();
  }

  public void OnNotify(Playable origin, INotification notification, object context)
  {
    if (!(notification is SignalEmitter signalEmitter) || !((UnityEngine.Object) signalEmitter.asset != (UnityEngine.Object) null) || !(((UnityEngine.Object) signalEmitter.asset).name == "Rewind"))
      return;
    this.playableDirector.extrapolationMode = DirectorWrapMode.None;
    this.rewindTime = PlayableExtensions.GetTime<Playable>(origin);
  }

  public void Play(int excelID, int frameID)
  {
    this.Play(Singleton<ExcelDataLoader>.GetInstance().Get<WheelActionSht>(excelID), frameID);
  }

  public async void Play(WheelActionSht sht, int frameID)
  {
    WheelPoseController wheelPoseController = this;
    UniTask<PlayableAsset> task;
    if (wheelPoseController.lastParam == sht)
    {
      task = new UniTask<PlayableAsset>();
    }
    else
    {
      int ActionName = 0;
      for (int index = 0; index < sht.LinkFrameID.Length; ++index)
      {
        if (sht.LinkFrameID[index] == frameID)
        {
          ActionName = sht.ActionName[index];
          break;
        }
      }
      if (ActionName == 0)
      {
        task = new UniTask<PlayableAsset>();
      }
      else
      {
        wheelPoseController.rewindTime = 0.0;
        wheelPoseController.lastParam = sht;
        try
        {
          if (!wheelPoseController._playableAssets.TryGetValue(ActionName, out task))
          {
            task = ResourceManager.LoadAssetsAsync<PlayableAsset>(AssetPathUtility.GetTimelineFullPath(ActionName));
            wheelPoseController._playableAssets.Add(ActionName, task);
            PlayableAsset asset = await task;
            if ((UnityEngine.Object) asset == (UnityEngine.Object) null)
            {
              wheelPoseController._playableAssets.Remove(ActionName);
              task = new UniTask<PlayableAsset>();
              return;
            }
            if (wheelPoseController.lastParam == null)
            {
              ResourceManager.UnloadAsset((object) asset);
              wheelPoseController._playableAssets.Remove(ActionName);
              task = new UniTask<PlayableAsset>();
              return;
            }
          }
          if (!task.IsCompleted)
          {
            task = new UniTask<PlayableAsset>();
            return;
          }
          wheelPoseController.playableDirector.playableAsset = task.Result;
        }
        catch (Exception ex)
        {
          LogManager.LogError("[轮盘Pos] 播放PlayableAsset失败: " + ex.Message);
          task = new UniTask<PlayableAsset>();
          return;
        }
        PlayableBinding playableBinding = task.Result.outputs.FirstOrDefault<PlayableBinding>((Func<PlayableBinding, bool>) (o => o.outputTargetType == typeof (Animator)));
        if (playableBinding.sourceObject != (UnityEngine.Object) null)
          wheelPoseController.playableDirector.SetGenericBinding(playableBinding.sourceObject, (UnityEngine.Object) wheelPoseController.animator);
        wheelPoseController.playableDirector.extrapolationMode = sht.IsLoop ? DirectorWrapMode.Loop : DirectorWrapMode.None;
        wheelPoseController.playableDirector.Stop();
        wheelPoseController.playableDirector.Play();
        FrameSht frameSht = Singleton<ExcelDataLoader>.GetInstance().Get<FrameSht>(frameID);
        int resID = sht.IsSpecial ? 61250459 : 61250457;
        wheelPoseController._beObject = wheelPoseController.gameObject.TryGetBeObject();
        wheelPoseController.audioGameObject = wheelPoseController._beObject?.gameObject ?? Singleton<CameraManager>.instance.MainCamera?.gameObject;
        wheelPoseController.StopSound();
        Singleton<AudioManager>.instance.PlayBeUnitVoice(resID, frameSht.Character, wheelPoseController.audioGameObject, sht.WheelPos - 1, dynamicsID: frameID);
        wheelPoseController.StopMovement();
        wheelPoseController.AdjustCameraForWheel(true);
        task = new UniTask<PlayableAsset>();
      }
    }
  }

  public void Stop()
  {
    if (this.lastParam == null)
      return;
    this.StopSound();
    this.rewindTime = 0.0;
    this.playableDirector?.Stop();
    this.lastParam = (WheelActionSht) null;
  }

  public void Recycle()
  {
    this.Stop();
    foreach (KeyValuePair<int, UniTask<PlayableAsset>> playableAsset in this._playableAssets)
    {
      UniTask<PlayableAsset> uniTask = playableAsset.Value;
      if (uniTask.IsCompleted)
      {
        uniTask = playableAsset.Value;
        ResourceManager.UnloadAsset((object) uniTask.Result);
      }
    }
    this._playableAssets.Clear();
  }

  private void Stopped(PlayableDirector director)
  {
    if (this.rewindTime != 0.0)
    {
      this.playableDirector.Pause();
      this.playableDirector.time = this.rewindTime;
      this.playableDirector.Play();
    }
    else
    {
      if (!this.disable)
        this.AdjustCameraForWheel(false);
      this.lastParam = (WheelActionSht) null;
    }
  }

  private void StopSound()
  {
    Singleton<AudioManager>.instance.PlayVoice(61250458, this.audioGameObject);
  }

  private void StopMovement()
  {
    CharacterObject component = this.GetComponent<CharacterObject>();
    if ((UnityEngine.Object) component == (UnityEngine.Object) null || (UnityEngine.Object) component.CharacterLocomotion == (UnityEngine.Object) null)
      return;
    UltimateCharacterLocomotion characterLocomotion = component.CharacterLocomotion;
    characterLocomotion.InputVector = Vector2.zero;
    characterLocomotion.RawInputVector = Vector2.zero;
    FreeRun ability = characterLocomotion.GetAbility<FreeRun>();
    if (ability == null || !ability.IsActive)
      return;
    characterLocomotion.TryStopAbility((Ability) ability, true);
  }

  private void AdjustCameraForWheel(bool enable)
  {
    if (!(bool) (UnityEngine.Object) this._beObject || (UnityEngine.Object) Singleton<CameraManager>.instance?.CameraController == (UnityEngine.Object) null)
      return;
    Opsive.UltimateCharacterController.Camera.CameraController cameraController = Singleton<CameraManager>.instance.CameraController;
    if (enable)
    {
      if (!this.isAnchorOffsetModified)
      {
        this.originalAnchorOffset = cameraController.AnchorOffset;
        this.isAnchorOffsetModified = true;
      }
      DOTween.To((DOGetter<Vector3>) (() => cameraController.AnchorOffset), (DOSetter<Vector3>) (x => cameraController.AnchorOffset = x), new Vector3(this.originalAnchorOffset.x, this.originalAnchorOffset.y, this.originalAnchorOffset.z - 3f), 0.5f);
    }
    else
    {
      if (!this.isAnchorOffsetModified)
        return;
      TweenSettingsExtensions.OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>(DOTween.To((DOGetter<Vector3>) (() => cameraController.AnchorOffset), (DOSetter<Vector3>) (x => cameraController.AnchorOffset = x), this.originalAnchorOffset, 0.5f), (TweenCallback) (() => this.isAnchorOffsetModified = false));
    }
  }
}
