// Decompiled with JetBrains decompiler
// Type: CharacterPlayable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

#nullable disable
public class CharacterPlayable
{
  private Animator _animator;
  private PlayableGraph _playableGraph;
  private AnimationPlayableOutput _playableOutput;
  private AnimationClipPlayable _clipPlayable;
  private AnimationClip _currentClip;
  private bool _isInitialized;
  private string _currentLoadingAnimPath;
  private bool _autoPlayAfterLoad = true;
  private bool _pendingLoop = true;
  private float _pendingSpeed = 1f;

  public bool IsPlaying
  {
    get
    {
      return PlayableExtensions.IsValid<AnimationClipPlayable>(this._clipPlayable) && this._playableGraph.IsPlaying();
    }
  }

  public bool IsInitialized => this._isInitialized;

  public AnimationClip CurrentClip => this._currentClip;

  public event Action<AnimationClip> OnClipLoaded;

  public event Action OnClipLoadError;

  public CharacterPlayable(Animator animator, int resID)
  {
    this._animator = animator;
    this.Initialize(resID);
  }

  public static string GetPath(string playerNumber, string clipName)
  {
    string path;
    if (playerNumber.Contains("Enemy"))
      path = $"Assets/ABResources/MyModels/Enemies/{playerNumber}/Animation/{clipName}.anim";
    else if (playerNumber.Contains("PlayBoss"))
      path = $"Assets/ABResources/MyModels/Characters/{playerNumber}/Animation/{clipName}.anim";
    else if (playerNumber.Contains("Boss"))
      path = $"Assets/ABResources/MyModels/Enemies/{playerNumber}/Animation/{clipName}.anim";
    else if (playerNumber.Contains("NPC"))
      path = $"Assets/ABResources/MyModels/InteractiveUnit/{playerNumber}/Animation/{clipName}.anim";
    else
      path = $"Assets/ABResources/MyModels/Characters/{playerNumber}/Animation/{clipName}.anim";
    return path;
  }

  private void Initialize(int resID)
  {
    if ((UnityEngine.Object) this._animator == (UnityEngine.Object) null)
    {
      LogManager.LogError("TeamAnimationPlayer: Animator is null");
    }
    else
    {
      try
      {
        this._playableGraph = PlayableGraph.Create("TeamCharacterAnimation_" + this._animator.gameObject.name);
        this._playableOutput = AnimationPlayableOutput.Create(this._playableGraph, "Animation", this._animator);
        this._playableGraph.SetTimeUpdateMode(DirectorUpdateMode.GameTime);
        this._isInitialized = true;
      }
      catch (Exception ex)
      {
        LogManager.LogError("TeamAnimationPlayer initialization failed: " + ex.Message);
        this._isInitialized = false;
      }
    }
  }

  public void LoadAnimationClip(string animPath)
  {
    if (!this._isInitialized)
    {
      LogManager.LogError("TeamAnimationPlayer not initialized");
    }
    else
    {
      this._currentLoadingAnimPath = animPath;
      ResourceManager.LoadAsset<AnimationClip>(animPath, new CallBack<AnimationClip>(this.OnAnimationClipLoaded), new CallBack(this.OnAnimationClipLoadError));
    }
  }

  public void LoadAndPlayAnimationClip(string animPath, bool loop = true, float speed = 1f)
  {
    if (!this._isInitialized)
    {
      LogManager.LogError("TeamAnimationPlayer not initialized");
    }
    else
    {
      this._pendingLoop = loop;
      this._pendingSpeed = speed;
      this._autoPlayAfterLoad = true;
      this._currentLoadingAnimPath = animPath;
      this.LoadAnimationClip(animPath);
    }
  }

  private void OnAnimationClipLoaded(AnimationClip animClip)
  {
    if (this._isInitialized)
    {
      if (!((UnityEngine.Object) animClip == (UnityEngine.Object) null))
      {
        try
        {
          this.CleanupCurrentClip();
          this._currentClip = animClip;
          this._clipPlayable = AnimationClipPlayable.Create(this._playableGraph, this._currentClip);
          PlayableOutputExtensions.SetSourcePlayable<AnimationPlayableOutput, AnimationClipPlayable>(this._playableOutput, this._clipPlayable);
          this._animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
          Action<AnimationClip> onClipLoaded = this.OnClipLoaded;
          if (onClipLoaded != null)
            onClipLoaded(this._currentClip);
          if (!this._autoPlayAfterLoad)
            return;
          this.PlayAnimation(this._pendingLoop, this._pendingSpeed);
          this._autoPlayAfterLoad = false;
          return;
        }
        catch (Exception ex)
        {
          LogManager.LogError($"Failed to setup animation clip '{this._currentLoadingAnimPath}': {ex.Message}");
          Action onClipLoadError = this.OnClipLoadError;
          if (onClipLoadError != null)
            onClipLoadError();
          this._currentLoadingAnimPath = (string) null;
          return;
        }
      }
    }
    Action onClipLoadError1 = this.OnClipLoadError;
    if (onClipLoadError1 == null)
      return;
    onClipLoadError1();
  }

  private void OnAnimationClipLoadError()
  {
    LogManager.LogError($"Failed to load animation (Path: {this._currentLoadingAnimPath ?? "Unknown"})");
    Action onClipLoadError = this.OnClipLoadError;
    if (onClipLoadError != null)
      onClipLoadError();
    this._currentLoadingAnimPath = (string) null;
  }

  public void PlayAnimation(bool loop = true, float speed = 1f)
  {
    if (this._isInitialized)
    {
      if (PlayableExtensions.IsValid<AnimationClipPlayable>(this._clipPlayable))
      {
        try
        {
          PlayableExtensions.SetTime<AnimationClipPlayable>(this._clipPlayable, 0.0);
          PlayableExtensions.SetSpeed<AnimationClipPlayable>(this._clipPlayable, (double) speed);
          if (loop)
            PlayableExtensions.SetTime<AnimationClipPlayable>(this._clipPlayable, 0.0);
          PlayableExtensions.Play<AnimationClipPlayable>(this._clipPlayable);
          this._playableGraph.Play();
          return;
        }
        catch (Exception ex)
        {
          LogManager.LogError("Failed to play animation: " + ex.Message);
          return;
        }
      }
    }
    LogManager.LogError("Cannot play animation: not initialized or no clip loaded");
  }

  public void PlayAnimationClip(AnimationClip clip, bool loop = true, float speed = 1f)
  {
    if (this._isInitialized)
    {
      if (!((UnityEngine.Object) clip == (UnityEngine.Object) null))
      {
        try
        {
          this.StopAnimation();
          if (PlayableExtensions.IsValid<AnimationClipPlayable>(this._clipPlayable))
            PlayableExtensions.Destroy<AnimationClipPlayable>(this._clipPlayable);
          this._clipPlayable = AnimationClipPlayable.Create(this._playableGraph, clip);
          PlayableOutputExtensions.SetSourcePlayable<AnimationPlayableOutput, AnimationClipPlayable>(this._playableOutput, this._clipPlayable);
          this.PlayAnimation(loop, speed);
          return;
        }
        catch (Exception ex)
        {
          LogManager.LogError("Failed to play animation clip: " + ex.Message);
          return;
        }
      }
    }
    LogManager.LogError("Cannot play animation clip: not initialized or clip is null");
  }

  public void StopAnimation()
  {
    if (!this._isInitialized)
      return;
    try
    {
      if (!this._playableGraph.IsValid())
        return;
      this._playableGraph.Stop();
    }
    catch (Exception ex)
    {
      LogManager.LogError("Failed to stop animation: " + ex.Message);
    }
  }

  public void PauseAnimation()
  {
    if (!this._isInitialized)
      return;
    try
    {
      if (!PlayableExtensions.IsValid<AnimationClipPlayable>(this._clipPlayable))
        return;
      PlayableExtensions.Pause<AnimationClipPlayable>(this._clipPlayable);
    }
    catch (Exception ex)
    {
      LogManager.LogError("Failed to pause animation: " + ex.Message);
    }
  }

  public void ResumeAnimation()
  {
    if (!this._isInitialized)
      return;
    try
    {
      if (!PlayableExtensions.IsValid<AnimationClipPlayable>(this._clipPlayable))
        return;
      PlayableExtensions.Play<AnimationClipPlayable>(this._clipPlayable);
    }
    catch (Exception ex)
    {
      LogManager.LogError("Failed to resume animation: " + ex.Message);
    }
  }

  public void SetAnimationTime(float time)
  {
    if (!this._isInitialized)
      return;
    if (!PlayableExtensions.IsValid<AnimationClipPlayable>(this._clipPlayable))
      return;
    try
    {
      PlayableExtensions.SetTime<AnimationClipPlayable>(this._clipPlayable, (double) time);
    }
    catch (Exception ex)
    {
      LogManager.LogError("Failed to set animation time: " + ex.Message);
    }
  }

  public void SetAnimationSpeed(float speed)
  {
    if (!this._isInitialized)
      return;
    if (!PlayableExtensions.IsValid<AnimationClipPlayable>(this._clipPlayable))
      return;
    try
    {
      PlayableExtensions.SetSpeed<AnimationClipPlayable>(this._clipPlayable, (double) speed);
    }
    catch (Exception ex)
    {
      LogManager.LogError("Failed to set animation speed: " + ex.Message);
    }
  }

  public float GetAnimationTime()
  {
    if (this._isInitialized)
    {
      if (PlayableExtensions.IsValid<AnimationClipPlayable>(this._clipPlayable))
      {
        try
        {
          return (float) PlayableExtensions.GetTime<AnimationClipPlayable>(this._clipPlayable);
        }
        catch (Exception ex)
        {
          LogManager.LogError("Failed to get animation time: " + ex.Message);
          return 0.0f;
        }
      }
    }
    return 0.0f;
  }

  public float GetAnimationLength()
  {
    return (UnityEngine.Object) this._currentClip == (UnityEngine.Object) null ? 0.0f : this._currentClip.length;
  }

  private void CleanupCurrentClip()
  {
    try
    {
      if (PlayableExtensions.IsValid<AnimationClipPlayable>(this._clipPlayable))
        PlayableExtensions.Destroy<AnimationClipPlayable>(this._clipPlayable);
      if (!((UnityEngine.Object) this._currentClip != (UnityEngine.Object) null))
        return;
      ResourceManager.UnloadAsset((object) this._currentClip);
      this._currentClip = (AnimationClip) null;
    }
    catch (Exception ex)
    {
      LogManager.LogError("Failed to cleanup current clip: " + ex.Message);
    }
  }

  public void OnDestroy()
  {
    try
    {
      this.StopAnimation();
      this.CleanupCurrentClip();
      if (this._playableGraph.IsValid())
        this._playableGraph.Destroy();
      this._isInitialized = false;
    }
    catch (Exception ex)
    {
      LogManager.LogError("Failed to dispose TeamAnimationPlayer: " + ex.Message);
    }
  }
}
