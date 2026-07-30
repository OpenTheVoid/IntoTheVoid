// Decompiled with JetBrains decompiler
// Type: CinemaCameraPlayHandle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Cinemachine;
using DG.Tweening;
using TPS.RunTime;
using TPSFramework;
using UnityEngine;

#nullable disable
public abstract class CinemaCameraPlayHandle : IPlayCinema
{
  protected Tween _tween;
  protected CinemachineSmoothPath _cinemaChineSmoothPath;
  protected CinemachineVirtualCamera _cinemaChineVirtualCamera;
  protected Transform _lookAtTarget;
  protected BeObject _beObject;
  private CommonEntityData _entityData;

  public void Play(BeObject targetObject, string assetName)
  {
    this._beObject = targetObject;
    string resPath = $"Assets/ABResources/Data/Scriptables/CinemachineAsset/FollowInteraction/{assetName}.asset";
    if (this._entityData != null && (Object) this._entityData.BeObject != (Object) null && this._entityData.BeObject.Visible)
    {
      ResourceManager.LoadScriptObject<CinemachineAsset>(resPath, new CallBack<CinemachineAsset>(this.OnPlay));
    }
    else
    {
      if (this._entityData != null)
        EntityExtension.HideEntityWithLoading(this._entityData.Id);
      this._entityData = EntityExtension.ShowCommonEntity("Action/GenericAsset/CutscenePrefab/CinemaCut", (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
      {
        entity.CachedTransform.localPosition = new Vector3(0.0f, 0.0f, 0.0f);
        this._cinemaChineSmoothPath = entity.CachedTransform.Find("TrackPath").GetComponent<CinemachineSmoothPath>();
        this._cinemaChineVirtualCamera = entity.CachedTransform.Find("VirtualCamera").GetComponent<CinemachineVirtualCamera>();
        this._lookAtTarget = entity.CachedTransform.Find("LookAtTarget");
        ResourceManager.LoadScriptObject<CinemachineAsset>(resPath, new CallBack<CinemachineAsset>(this.OnPlay));
      }));
    }
  }

  protected abstract void OnPlay(CinemachineAsset asset);

  public virtual void Exit()
  {
    Tween tween = this._tween;
    if (tween != null)
      TweenExtensions.Kill(tween);
    this._tween = (Tween) null;
    if (this._entityData != null)
    {
      ((Behaviour) this._cinemaChineVirtualCamera).enabled = false;
      EntityExtension.HideEntityWithLoading(this._entityData.Id);
    }
    CinemaCameraPlayHandle.ResumeCharacter();
  }

  protected static void BlockCharacter()
  {
    CursorManager.SetCursor(true, CursorFlag.Cinema);
    Singleton<AudioManager>.instance.InteractableAudioPause();
    GameGlobalManager.Pause(PauseFlag.Cinema, PauseType.IgnoreCharacterScale);
    Singleton<CameraManager>.instance.ResetCameraPos();
  }

  protected static void ResumeCharacter()
  {
    IInputProxyBase.IsActive = true;
    CursorManager.SetCursor(false, CursorFlag.Cinema);
    Singleton<AudioManager>.instance.InteractableAudioResume();
    GameGlobalManager.Resume(PauseFlag.Cinema, PauseType.IgnoreCharacterScale);
  }
}
