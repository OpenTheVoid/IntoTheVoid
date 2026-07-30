// Decompiled with JetBrains decompiler
// Type: UIObject3DObjectBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Text.RegularExpressions;
using TPSData;
using TPSFramework;
using UI.ThreeDimensional;
using UnityEngine;

#nullable disable
public abstract class UIObject3DObjectBase : ShowModelObjectBase
{
  protected Animator Animator;
  protected RuntimeAnimatorController Controller;
  private DirtyFlags _instanceDirtyFlags;
  protected CharacterPlayable _characterPlayable;
  protected MixCharacterPlayable _mixCharacterPlayable;
  private AnimationMode _currentAnimationMode;

  private UIObject3DBase object3DScript { get; set; }

  protected internal override void OnInit(object userData)
  {
    base.OnInit(userData);
    this.Animator = this.gameObject.GetComponentInChildren<Animator>();
    this.object3DScript = ((UIObject3DDataBase) userData).object3DScript;
    if ((UnityEngine.Object) this.Animator != (UnityEngine.Object) null)
    {
      AnimationMode? animationMode1 = ((UIObject3DDataBase) userData).aniData?.AnimationMode;
      AnimationMode? nullable1 = animationMode1;
      AnimationMode animationMode2 = AnimationMode.PlayableAPI;
      if ((nullable1 ?? default) == animationMode2 & nullable1.HasValue)
      {
        this.InitialPlayableAPI((UIObject3DDataBase) userData);
      }
      else
      {
        AnimationMode? nullable2 = animationMode1;
        AnimationMode animationMode3 = AnimationMode.MixPlayableAPI;
        if ((nullable2 ?? default) == animationMode3 & nullable2.HasValue)
          this.InitialMixPlayableAPI();
      }
    }
    this.OnInitSpecific(userData);
  }

  private void InitialPlayableAPI(UIObject3DDataBase userData)
  {
    if (this._characterPlayable != null)
      return;
    this._characterPlayable = new CharacterPlayable(this.Animator, userData.ResID);
    this._characterPlayable.OnClipLoaded += new Action<AnimationClip>(this.OnPlayableClipLoaded);
    this._characterPlayable.OnClipLoadError += new Action(this.OnPlayableClipLoadError);
  }

  private void InitialMixPlayableAPI()
  {
    if (this._mixCharacterPlayable != null)
      return;
    this._mixCharacterPlayable = new MixCharacterPlayable(this.Animator);
    this._mixCharacterPlayable.OnStateChanged += new Action<string>(this.OnMixPlayableStateChanged);
    this._mixCharacterPlayable.OnTransitionStarted += new Action<string, string>(this.OnMixPlayableTransitionStarted);
    this._mixCharacterPlayable.OnAllClipsLoaded += new Action(this.OnMixPlayableAllClipsLoaded);
  }

  protected internal override void OnUpdate(float elapseSeconds, float realElapseSeconds)
  {
    if (this._mixCharacterPlayable != null && this._mixCharacterPlayable.IsInitialized)
      this._mixCharacterPlayable.Update();
    this.object3DScript?.UpdateCamera();
  }

  protected virtual void OnMixPlayableStateChanged(string stateName)
  {
  }

  protected virtual void OnMixPlayableTransitionStarted(string fromState, string toState)
  {
  }

  protected virtual void OnMixPlayableAllClipsLoaded() => this.OnAnimationLoadComplete();

  protected virtual void OnPlayableClipLoaded(AnimationClip clip) => this.OnAnimationLoadComplete();

  protected virtual void OnPlayableClipLoadError()
  {
    LogManager.LogError("Failed to load playable animation clip");
    this.OnAnimationLoadComplete();
  }

  protected virtual void OnInitSpecific(object userData)
  {
  }

  protected override void OnShowAfter(object userData)
  {
    if (!this.IsValidUserData(userData))
      return;
    UIObject3DDataBase loadData = this.GetLoadData(userData);
    if (this.entityData != null && this.entityData != loadData)
      this.CheckCommonDirtyFlags(loadData);
    else
      this.SetInstanceDirtyFlag(DirtyFlags.All);
    this.entityData = (CommonEntityData) loadData;
    this.object3DScript = ((UIObject3DDataBase) userData).object3DScript;
    loadData.BeObject = (CommonEntityObject) this;
    if (loadData != null)
    {
      CreateBeObjectSuccessCallback onShowEntity = loadData.OnShowEntity;
      if (onShowEntity != null)
        onShowEntity((CommonEntityObject) this);
    }
    this.OnLoadEntityEnd(loadData);
  }

  protected virtual void CheckCommonDirtyFlags(UIObject3DDataBase newData)
  {
    if (newData?.aniData == null || this._currentAnimationMode == newData.aniData.AnimationMode)
      return;
    this.SetInstanceDirtyFlag(DirtyFlags.AnimationMode);
    this.SetInstanceDirtyFlag(DirtyFlags.Animation);
  }

  protected bool IsAnimDataEqual(IUIObject3DAnimInter oldData, IUIObject3DAnimInter newData)
  {
    if (oldData == null && newData == null)
      return true;
    if (oldData == null || newData == null)
      return false;
    if (oldData is Object3DAniData object3DaniData1 && newData is Object3DAniData object3DaniData2)
      return object3DaniData1 == object3DaniData2;
    return oldData.animResID == newData.animResID && oldData.ParamterHashID == newData.ParamterHashID && oldData.aniType == newData.aniType;
  }

  protected bool HasInstanceDirtyFlag(DirtyFlags flag) => (this._instanceDirtyFlags & flag) != 0;

  protected void ClearInstanceDirtyFlag(DirtyFlags flag) => this._instanceDirtyFlags &= ~flag;

  protected void SetInstanceDirtyFlag(DirtyFlags flag) => this._instanceDirtyFlags |= flag;

  protected abstract bool IsValidUserData(object userData);

  protected abstract UIObject3DDataBase GetLoadData(object userData);

  protected abstract void OnLoadEntityEnd(UIObject3DDataBase data);

  public void SetAnimatorParam(int hashID, AnimatorControllerParameterType pType)
  {
    if (!((UnityEngine.Object) this.Animator != (UnityEngine.Object) null))
      return;
    this.Animator.SetParameter(hashID, pType);
  }

  public void SetMixPlayableParameter(string paramName, object value)
  {
    if (this._mixCharacterPlayable == null || !this._mixCharacterPlayable.IsInitialized)
      return;
    this._mixCharacterPlayable.SetParameter(paramName, value);
  }

  public void SetMixPlayableState(string stateName, bool immediate = false)
  {
    if (this._mixCharacterPlayable == null || !this._mixCharacterPlayable.IsInitialized)
      return;
    this._mixCharacterPlayable.SetState(stateName, immediate);
  }

  public bool IsUsingMixPlayable()
  {
    return this._currentAnimationMode == AnimationMode.MixPlayableAPI && this._mixCharacterPlayable != null && this._mixCharacterPlayable.IsInitialized;
  }

  public void SetAnimationParameter(string paramName, int value)
  {
    if (this.IsUsingMixPlayable())
    {
      this.SetMixPlayableParameter(paramName, (object) value);
    }
    else
    {
      if (!((UnityEngine.Object) this.Animator != (UnityEngine.Object) null))
        return;
      this.Animator.SetInteger(Animator.StringToHash(paramName), value);
    }
  }

  public void SetAnimationParameter(string paramName, float value)
  {
    if (this.IsUsingMixPlayable())
    {
      this.SetMixPlayableParameter(paramName, (object) value);
    }
    else
    {
      if (!((UnityEngine.Object) this.Animator != (UnityEngine.Object) null))
        return;
      this.Animator.SetFloat(Animator.StringToHash(paramName), value);
    }
  }

  public void SetAnimationParameter(string paramName, bool value)
  {
    if (this.IsUsingMixPlayable())
    {
      this.SetMixPlayableParameter(paramName, (object) value);
    }
    else
    {
      if (!((UnityEngine.Object) this.Animator != (UnityEngine.Object) null))
        return;
      this.Animator.SetBool(Animator.StringToHash(paramName), value);
    }
  }

  public void SetAnimationTrigger(string paramName)
  {
    if (this.IsUsingMixPlayable())
    {
      this.SetMixPlayableParameter(paramName, (object) true);
    }
    else
    {
      if (!((UnityEngine.Object) this.Animator != (UnityEngine.Object) null))
        return;
      this.Animator.SetTrigger(Animator.StringToHash(paramName));
    }
  }

  protected virtual void SetAnimatorParamBase(UIObject3DDataBase data)
  {
    if (data?.aniData == null)
    {
      this.LoadAniResEnd((RuntimeAnimatorController) null);
    }
    else
    {
      IUIObject3DAnimInter aniData = data.aniData;
      if (aniData != null && aniData.animResID > 0 && aniData is Object3DAniData object3DaniData)
      {
        if ((UnityEngine.Object) this.Animator != (UnityEngine.Object) null)
          this.Animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        AnimationMode animationMode = data.aniData.AnimationMode;
        if (this.HasInstanceDirtyFlag(DirtyFlags.AnimationMode))
        {
          this.ClearInstanceDirtyFlag(DirtyFlags.AnimationMode);
          this.HandleAnimationModeSwitch(this._currentAnimationMode, animationMode, data);
          this._currentAnimationMode = animationMode;
        }
        if (animationMode == AnimationMode.PlayableAPI)
        {
          this.InitialPlayableAPI(data);
          this.LoadPlayableAnimation(object3DaniData.animResID, object3DaniData.ClipName);
        }
        else if (animationMode == AnimationMode.MixPlayableAPI)
        {
          this.InitialMixPlayableAPI();
          this.LoadMixPlayableAnimation(object3DaniData.animResID);
        }
        else
        {
          string controllerFullPath = AssetPathUtility.GetAnimatorControllerFullPath(object3DaniData.animResID);
          if (this.HasInstanceDirtyFlag(DirtyFlags.Animation))
          {
            this.ClearInstanceDirtyFlag(DirtyFlags.Animation);
            ResourceManager.LoadAsset<RuntimeAnimatorController>(controllerFullPath, new CallBack<RuntimeAnimatorController>(this.LoadAniResEnd), new CallBack(this.LoadAniResError));
          }
          else
            this.OnAnimationLoadComplete();
        }
      }
      else
        this.LoadAniResEnd((RuntimeAnimatorController) null);
    }
  }

  protected virtual void LoadMixPlayableAnimation(int resID)
  {
    if (this._mixCharacterPlayable == null || !this._mixCharacterPlayable.IsInitialized)
    {
      LogManager.LogError("MixCharacterPlayable not initialized");
    }
    else
    {
      string configPath = AssetPathUtility.GetAnimatorJsonFullPath(resID);
      ResourceManager.LoadAsset<TextAsset>(configPath, (CallBack<TextAsset>) (textAsset =>
      {
        if ((UnityEngine.Object) textAsset != (UnityEngine.Object) null)
          this._mixCharacterPlayable.LoadConfiguration(resID, JsonUtility.FromJson<MixAnimationConfig>(textAsset.text));
        else
          LogManager.LogError("Failed to load animation config: " + configPath);
      }), (CallBack) (() => LogManager.LogError("Failed to load animation config: " + configPath)));
    }
  }

  private void HandleAnimationModeSwitch(
    AnimationMode oldMode,
    AnimationMode newMode,
    UIObject3DDataBase data)
  {
    if (oldMode == AnimationMode.MixPlayableAPI && newMode != AnimationMode.MixPlayableAPI)
    {
      if (this._mixCharacterPlayable == null)
        return;
      this._mixCharacterPlayable.OnDestroy();
      this._mixCharacterPlayable = (MixCharacterPlayable) null;
    }
    else if (oldMode == AnimationMode.PlayableAPI && newMode != AnimationMode.PlayableAPI)
    {
      if (this._characterPlayable == null)
        return;
      this._characterPlayable.OnDestroy();
      this._characterPlayable = (CharacterPlayable) null;
    }
    else
    {
      if (oldMode != AnimationMode.AnimatorController || newMode == AnimationMode.AnimatorController)
        return;
      if ((bool) (UnityEngine.Object) this.Controller)
      {
        ResourceManager.UnloadAsset((object) this.Controller);
        this.Controller = (RuntimeAnimatorController) null;
      }
      if ((UnityEngine.Object) this.Animator != (UnityEngine.Object) null)
        this.Animator.runtimeAnimatorController = (RuntimeAnimatorController) null;
      if (!((UnityEngine.Object) this.Animator != (UnityEngine.Object) null))
        return;
      this._characterPlayable = new CharacterPlayable(this.Animator, data.ResID);
      this._characterPlayable.OnClipLoaded += new Action<AnimationClip>(this.OnPlayableClipLoaded);
      this._characterPlayable.OnClipLoadError += new Action(this.OnPlayableClipLoadError);
    }
  }

  protected virtual void LoadPlayableAnimation(int animResID, string clipName)
  {
    if (this._characterPlayable == null || !this._characterPlayable.IsInitialized)
    {
      LogManager.LogError("CharacterPlayable not initialized");
      this.OnAnimationLoadComplete();
    }
    else if (this.HasInstanceDirtyFlag(DirtyFlags.Animation))
    {
      this.ClearInstanceDirtyFlag(DirtyFlags.Animation);
      Match match = Regex.Match(clipName, "^([^_]+)");
      if (!match.Success)
        return;
      this._characterPlayable.LoadAnimationClip(CharacterPlayable.GetPath(match.Value, clipName));
    }
    else
      this.OnAnimationLoadComplete();
  }

  public override void OnBeforeDestroy()
  {
    if (this._characterPlayable != null)
    {
      this._characterPlayable.OnDestroy();
      this._characterPlayable = (CharacterPlayable) null;
    }
    if (this._mixCharacterPlayable != null)
    {
      this._mixCharacterPlayable.OnDestroy();
      this._mixCharacterPlayable = (MixCharacterPlayable) null;
    }
    this.HideAllChildEntity();
  }

  protected override void OnDestroy() => base.OnDestroy();

  protected void LoadAniResError()
  {
    LogManager.LogError("没有加载到模型的AnimatorController");
    this.LoadAniResEnd((RuntimeAnimatorController) null);
  }

  protected void LoadAniResEnd(RuntimeAnimatorController aniController)
  {
    if ((UnityEngine.Object) this.Animator != (UnityEngine.Object) null)
    {
      if ((bool) (UnityEngine.Object) this.Controller)
      {
        ResourceManager.UnloadAsset((object) this.Controller);
        this.Controller = (RuntimeAnimatorController) null;
      }
      this.Controller = aniController;
      this.Animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
      this.Animator.runtimeAnimatorController = aniController;
    }
    this.OnAnimationLoadComplete();
  }

  protected abstract void OnAnimationLoadComplete();

  protected void SetResEntityComponent() => this.gameObject.CustomActive(false);
}
