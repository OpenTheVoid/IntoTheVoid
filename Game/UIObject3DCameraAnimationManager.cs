// Decompiled with JetBrains decompiler
// Type: UIObject3DCameraAnimationManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPSData;
using UI.ThreeDimensional;
using UnityEngine;

#nullable disable
public class UIObject3DCameraAnimationManager
{
  private Dictionary<int, UIObject3DCameraAnimationManager.CameraAnimationData> _loadedAnimations = new Dictionary<int, UIObject3DCameraAnimationManager.CameraAnimationData>();
  private int _currentAnimationID = -1;
  private Camera _sharedCamera;
  private Animator _sharedCameraAnimator;
  private MixCharacterPlayable _sharedCameraMixCharacterPlayable;
  private RuntimeAnimatorController _currentController;

  public MixCharacterPlayable GetSharedCameraMixCharacterPlayable()
  {
    return this._sharedCameraMixCharacterPlayable;
  }

  public bool IsUsingMixPlayableMode()
  {
    return this._currentAnimationID != -1 && this._loadedAnimations.ContainsKey(this._currentAnimationID) && this._loadedAnimations[this._currentAnimationID].mode == AnimationMode.MixPlayableAPI;
  }

  public void RegisterCameraAnimation(
    int resID,
    AnimationMode mode,
    Camera targetCamera,
    Action onLoadComplete = null)
  {
    if ((UnityEngine.Object) this._sharedCamera == (UnityEngine.Object) null || (UnityEngine.Object) this._sharedCamera != (UnityEngine.Object) targetCamera)
    {
      this._sharedCamera = targetCamera;
      this._sharedCameraAnimator = targetCamera.GetComponent<Animator>();
      if ((UnityEngine.Object) this._sharedCameraAnimator == (UnityEngine.Object) null)
        this._sharedCameraAnimator = targetCamera.gameObject.AddComponent<Animator>();
    }
    UIObject3DCameraAnimationManager.CameraAnimationData cacheData;
    if (this._loadedAnimations.TryGetValue(resID, out cacheData))
    {
      if (cacheData.mode == mode)
      {
        ++this._loadedAnimations[resID].referenceCount;
        if (onLoadComplete == null)
          return;
        onLoadComplete();
      }
      else
      {
        this.CleanUpOldAnimation(cacheData);
        this.LoadCameraAnimation(resID, mode, onLoadComplete);
      }
    }
    else
      this.LoadCameraAnimation(resID, mode, onLoadComplete);
  }

  private void LoadCameraAnimation(int resID, AnimationMode mode, Action onLoadComplete = null)
  {
    UIObject3DCameraAnimationManager.CameraAnimationData animData = new UIObject3DCameraAnimationManager.CameraAnimationData()
    {
      resID = resID,
      mode = mode,
      referenceCount = 1
    };
    if (mode == AnimationMode.MixPlayableAPI)
      ResourceManager.LoadAsset<TextAsset>(AssetPathUtility.GetCameraAnimatorJsonFullPath(resID), (CallBack<TextAsset>) (textAsset =>
      {
        if (!((UnityEngine.Object) textAsset != (UnityEngine.Object) null))
          return;
        animData.mixConfig = JsonUtility.FromJson<MixAnimationConfig>(textAsset.text);
        this._loadedAnimations[resID] = animData;
        Action action = onLoadComplete;
        if (action == null)
          return;
        action();
      }));
    else
      ResourceManager.LoadAsset<RuntimeAnimatorController>(AssetPathUtility.GetAnimatorControllerFullPath(resID), (CallBack<RuntimeAnimatorController>) (controller =>
      {
        animData.controller = controller;
        this._loadedAnimations[resID] = animData;
        Action action = onLoadComplete;
        if (action == null)
          return;
        action();
      }));
  }

  private void CleanUpOldAnimation(
    UIObject3DCameraAnimationManager.CameraAnimationData cacheData)
  {
    if (cacheData.mode == AnimationMode.MixPlayableAPI)
    {
      this._sharedCameraMixCharacterPlayable?.Stop();
    }
    else
    {
      if (!((UnityEngine.Object) this._sharedCameraAnimator != (UnityEngine.Object) null))
        return;
      this._sharedCameraAnimator.runtimeAnimatorController = (RuntimeAnimatorController) null;
    }
  }

  public void SwitchCameraAnimation(int resID, Action switchEndCallback = null)
  {
    UIObject3DCameraAnimationManager.CameraAnimationData cameraAnimationData;
    if (!this._loadedAnimations.TryGetValue(resID, out cameraAnimationData))
      return;
    if (cameraAnimationData.mode == AnimationMode.MixPlayableAPI)
    {
      if (this._sharedCameraMixCharacterPlayable == null)
      {
        this._sharedCameraMixCharacterPlayable = new MixCharacterPlayable(this._sharedCameraAnimator, "SharedCamera");
        this._sharedCameraMixCharacterPlayable.LoadConfiguration(resID, cameraAnimationData.mixConfig, switchEndCallback: switchEndCallback);
      }
      else
        this._sharedCameraMixCharacterPlayable.LoadConfiguration(resID, cameraAnimationData.mixConfig, true, switchEndCallback);
    }
    else
    {
      this._sharedCameraAnimator.runtimeAnimatorController = cameraAnimationData.controller;
      if (switchEndCallback != null)
        switchEndCallback();
    }
    this._currentAnimationID = resID;
  }

  private void HandleModeSwitch(
    UIObject3DCameraAnimationManager.CameraAnimationData oldData,
    UIObject3DCameraAnimationManager.CameraAnimationData newData)
  {
    if (oldData.mode == AnimationMode.MixPlayableAPI)
      this._sharedCameraMixCharacterPlayable?.Stop();
    else if ((UnityEngine.Object) this._sharedCameraAnimator != (UnityEngine.Object) null)
      this._sharedCameraAnimator.runtimeAnimatorController = (RuntimeAnimatorController) null;
    if (newData.mode == AnimationMode.MixPlayableAPI)
    {
      if (this._sharedCameraMixCharacterPlayable == null)
        this._sharedCameraMixCharacterPlayable = new MixCharacterPlayable(this._sharedCameraAnimator, "SharedCamera");
      this._sharedCameraMixCharacterPlayable.LoadConfiguration(newData.resID, newData.mixConfig);
    }
    else
    {
      if (this._sharedCameraMixCharacterPlayable != null)
        this._sharedCameraMixCharacterPlayable.Stop();
      this._sharedCameraAnimator.runtimeAnimatorController = newData.controller;
    }
  }

  public void SetCameraParameter(string paramName, object value)
  {
    if (this._currentAnimationID == -1)
      return;
    if (this._loadedAnimations[this._currentAnimationID].mode == AnimationMode.MixPlayableAPI)
      this._sharedCameraMixCharacterPlayable?.SetParameter(paramName, value);
    else
      this.SetAnimatorParameter(this._sharedCameraAnimator, paramName, value);
  }

  public void SetCameraState(string stateName, bool immediate = false)
  {
    if (this._currentAnimationID == -1)
      return;
    if (this._loadedAnimations[this._currentAnimationID].mode == AnimationMode.MixPlayableAPI)
      this._sharedCameraMixCharacterPlayable?.SetState(stateName, immediate);
    else if (immediate)
      this._sharedCameraAnimator.Play(stateName, 0, 0.0f);
    else
      this._sharedCameraAnimator.CrossFade(stateName, 0.2f);
  }

  private void SetAnimatorParameter(Animator animator, string paramName, object value)
  {
    if ((UnityEngine.Object) animator == (UnityEngine.Object) null)
      return;
    int hash = Animator.StringToHash(paramName);
    switch (value)
    {
      case int num1:
        animator.SetInteger(hash, num1);
        break;
      case float num2:
        animator.SetFloat(hash, num2);
        break;
      case bool flag:
        animator.SetBool(hash, flag);
        break;
      case string _:
        if (!paramName.Contains("Trigger"))
          break;
        animator.SetTrigger(hash);
        break;
    }
  }

  public void UnregisterCameraAnimation(int resID)
  {
    if (!this._loadedAnimations.ContainsKey(resID))
      return;
    UIObject3DCameraAnimationManager.CameraAnimationData loadedAnimation = this._loadedAnimations[resID];
    --loadedAnimation.referenceCount;
    if (loadedAnimation.referenceCount > 0)
      return;
    if ((UnityEngine.Object) loadedAnimation.controller != (UnityEngine.Object) null)
      ResourceManager.UnloadAsset((object) loadedAnimation.controller);
    this._loadedAnimations.Remove(resID);
  }

  public void Update() => this._sharedCameraMixCharacterPlayable?.Update();

  public void OnDestroy()
  {
    this._sharedCameraMixCharacterPlayable?.OnDestroy();
    foreach (UIObject3DCameraAnimationManager.CameraAnimationData cameraAnimationData in this._loadedAnimations.Values)
    {
      if ((UnityEngine.Object) cameraAnimationData.controller != (UnityEngine.Object) null)
        ResourceManager.UnloadAsset((object) cameraAnimationData.controller);
    }
    this._loadedAnimations.Clear();
  }

  public void OnReset() => this._sharedCameraMixCharacterPlayable?.ResetDefaultState();

  public class CameraAnimationData
  {
    public int resID;
    public RuntimeAnimatorController controller;
    public MixAnimationConfig mixConfig;
    public AnimationMode mode;
    public int referenceCount;
  }
}
