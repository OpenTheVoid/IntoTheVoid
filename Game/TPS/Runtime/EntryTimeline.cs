// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntryTimeline
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Cinemachine;
using Opsive.UltimateCharacterController.Game;
using System;
using System.Text.RegularExpressions;
using TPS.RunTime.Attributes;
using TPSData;
using TPSFramework;
using UniRx;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;

#nullable disable
namespace TPS.RunTime;

public class EntryTimeline(
  TimelineSht timelineSht,
  Action onLoadTimelineCb = null,
  Action onStopTimelineCb = null) : CommonTimeline(timelineSht, onLoadTimelineCb, onStopTimelineCb)
{
  private Image _areaName;
  private Image _mapName;
  private Vector3 _originalPos;
  private Quaternion _originalRot;

  public override void EnterTimeline()
  {
    this.RegisterEvent();
    this.IsPlaying = true;
    this._lens = LensSettings.FromCamera(Singleton<CameraManager>.instance.MainCamera);
    if ((bool) (UnityEngine.Object) Singleton<CharacterManager>.instance.CharacterObj)
    {
      this._originalPos = Singleton<CharacterManager>.instance.CharacterObj.transform.position;
      this._originalRot = Singleton<CharacterManager>.instance.CharacterObj.transform.rotation;
    }
    TimelineManager.LandLock = true;
    TimelineManager.TimelineBlock();
    TimelineManager.SetCharacterVisible(false);
    TimelineManager.SetCinemachineBrainEnabled(false);
    Singleton<CutSceneManager>.instance.DisableAllGrassComputeScript();
    if (!this.TryGetPrefabID(this.TimelineSht, out this.ResID))
    {
      Action timelineCallBack = this.OnLoadTimelineCallBack;
      if (timelineCallBack != null)
        timelineCallBack();
      this.OnLoadFailed($"[OnLoadFailed]=>加载TimelineAsset失败，TimelineShtID={this.TimelineSht.ID}");
    }
    else
      TimelineManager.LoadTimelinePrefab(this.ResID, new Action<CommonEntityObject>((this).CheckTimelinePrefab));
  }

  protected override void CheckTimelinePrefab(CommonEntityObject entity)
  {
    base.CheckTimelinePrefab(entity);
    this.SetCanvasData(entity);
  }

  protected override void CheckTimelineAsset()
  {
    if ((UnityEngine.Object) this.PlayableDirector.playableAsset == (UnityEngine.Object) null)
    {
      this.OnLoadFailed($"[OnLoadFailed]=>PlayableAsset为空，ResID={this.ResID}");
    }
    else
    {
      bool clipLoaded = false;
      string clipResPath;
      if (!this.TryGetClipResPath(out clipResPath))
        clipLoaded = true;
      else
        TimelineManager.LoadAnimationClip(clipResPath, (Action<AnimationClip>) (clip =>
        {
          this._animationClip = clip;
          clipLoaded = true;
        }), (Action) (() => this.OnLoadFailed("[OnLoadFailed]=>加载AnimationClip失败，Path=" + clipResPath)));
      ObservableExtensions.Subscribe<long>(Observable.First<long>(Observable.Where<long>(Observable.EveryUpdate(), (Func<long, bool>) (_ => clipLoaded))), (Action<long>) (_ =>
      {
        Singleton<TimelineManager>.GetInstance().CreateTimelineWindow();
        this.UpdateTimelineAsset();
      }));
    }
  }

  protected override void OnPlayBefore()
  {
    this.SetAreaName();
    base.OnPlayBefore();
  }

  protected override void ExitTimeline()
  {
    this.UnregisterEvent();
    TimelineManager.SetCharacterVisible(true);
    TimelineManager.SetCinemachineBrainEnabled(false);
    Singleton<TimelineManager>.GetInstance().ReleaseTimelineWindow();
    Singleton<CutSceneManager>.instance.EnableAllGrassComputeScript();
    Singleton<CharacterManager>.instance.CharacterObj.CharacterLocomotion.SetPositionAndRotation(this._originalPos, this._originalRot, true, false);
    base.ExitTimeline();
  }

  protected override void UnloadAssets()
  {
    if ((bool) (UnityEngine.Object) this._mapName)
      this._mapName.ReleaseImgSprite();
    if ((bool) (UnityEngine.Object) this._areaName)
      this._areaName.ReleaseImgSprite();
    base.UnloadAssets();
  }

  private bool TryGetPrefabID(TimelineSht timelineSht, out int resID)
  {
    resID = 0;
    if (timelineSht == null)
      return false;
    if (this.TimelineSht.IsTemplate == 0)
    {
      resID = this.TimelineSht.LinkPrefab;
      return true;
    }
    FrameSuitSht frameSuitSht = !(Singleton<CharacterManager>.instance.Character is TempCharacterUnit character) ? Singleton<FriendlyUnitAttributeService>.instance.GetUnitSkinPrefab(Singleton<LevelManager>.instance.GetCharaItemDataByCharacter((BeUnit) Singleton<CharacterManager>.instance.Character)) : Singleton<ExcelDataLoader>.instance.Get<FrameSuitSht>(character.GetCharacterFrameSuitID());
    if (frameSuitSht == null)
    {
      LogManager.LogError($"[OnLoadFailed]=>获取角色对应的frameSuitSht失败，CharacterID={Singleton<CharacterManager>.instance.characterID}");
      return false;
    }
    if (frameSuitSht.StartTimeline.Length == 0 || frameSuitSht.StartTimeline[0] == 0)
    {
      LogManager.LogError($"[OnLoadFailed]=>加载角色TimelineAsset失败，SkinID={frameSuitSht.ID}, ResID={frameSuitSht.StartTimeline[0]}");
      return false;
    }
    bool flag1 = this.TimelineSht.IsStoy == 1;
    bool flag2 = this.TimelineSht.IsInside == 1;
    foreach (int resID1 in frameSuitSht.StartTimeline)
    {
      string timelineFullPath = AssetPathUtility.GetTimelineFullPath(resID1);
      bool flag3 = Regex.IsMatch(timelineFullPath, "Story");
      bool flag4 = Regex.IsMatch(timelineFullPath, "Interior");
      if (flag1 == flag3 && flag2 == flag4)
      {
        resID = resID1;
        return true;
      }
    }
    return false;
  }

  private void SetAreaName()
  {
    if (this.TimelineSht.ShowRoomName > 0)
    {
      Transform transform = this.CommonEntityObject.transform.Find("Canvas/PanelMapName/MapName_Mask/MapName");
      this._mapName = (bool) (UnityEngine.Object) transform ? transform.GetComponent<Image>() : (Image) null;
      if ((bool) (UnityEngine.Object) this._mapName)
        this._mapName.SetSprite(this.TimelineSht.ShowRoomName);
    }
    if (this.TimelineSht.ShowAreaName <= 0)
      return;
    Transform transform1 = this.CommonEntityObject.transform.Find("Canvas/PanelMapName/AreaName_Mask/AreaName");
    this._areaName = (bool) (UnityEngine.Object) transform1 ? transform1.GetComponent<Image>() : (Image) null;
    if (!(bool) (UnityEngine.Object) this._areaName)
      return;
    this._areaName.SetSprite(this.TimelineSht.ShowAreaName);
  }

  private void RegisterEvent()
  {
    Singleton<TimelineManager>.GetInstance().RegisterTimelineSkipFadeInFun(new TimelineManager.TimelineDelegateEvent(this.SkipTimelineFadeIn));
    Singleton<TimelineManager>.GetInstance().RegisterTimelineSkipFadeOutFun(new TimelineManager.TimelineDelegateEvent(this.SkipTimelineFadeOut));
    Singleton<TimelineManager>.GetInstance().RegisterTimelineSkipFun(new TimelineManager.TimelineDelegateEvent(this.SkipTimeline));
  }

  private void UnregisterEvent()
  {
    Singleton<TimelineManager>.GetInstance().UnregisterTimelineSkipFadeInFun(new TimelineManager.TimelineDelegateEvent(this.SkipTimelineFadeIn));
    Singleton<TimelineManager>.GetInstance().UnregisterTimelineSkipFadeOutFun(new TimelineManager.TimelineDelegateEvent(this.SkipTimelineFadeOut));
    Singleton<TimelineManager>.GetInstance().UnregisterTimelineSkipFun(new TimelineManager.TimelineDelegateEvent(this.SkipTimeline));
  }

  private void SkipTimelineFadeIn()
  {
    if ((UnityEngine.Object) this.PlayableDirector == (UnityEngine.Object) null)
      return;
    this.PlayableDirector.stopped -= new Action<PlayableDirector>((this).OnStop);
    PlayableExtensions.SetSpeed<Playable>(this.PlayableDirector.playableGraph.GetRootPlayable(0), 0.2);
  }

  private void SkipTimelineFadeOut()
  {
    if ((UnityEngine.Object) this.PlayableDirector == (UnityEngine.Object) null)
      return;
    PlayableGraph playableGraph = this.PlayableDirector.playableGraph;
    if (playableGraph.IsValid())
    {
      playableGraph = this.PlayableDirector.playableGraph;
      PlayableExtensions.SetSpeed<Playable>(playableGraph.GetRootPlayable(0), 1.0);
    }
    this.PlayableDirector.time = this.PlayableDirector.duration;
    this.PlayableDirector.Evaluate();
    this.PlayableDirector.Pause();
    TimelineManager.SetCharacterVisible(true);
  }

  private void SkipTimeline()
  {
    if ((UnityEngine.Object) this.PlayableDirector == (UnityEngine.Object) null)
      return;
    this.PlayableDirector.stopped += new Action<PlayableDirector>((this).OnStop);
    this.PlayableDirector.Stop();
  }

  private void SetCanvasData(CommonEntityObject entity)
  {
    if (!(bool) (UnityEngine.Object) entity || !(bool) (UnityEngine.Object) entity.transform)
      return;
    Canvas componentInChildren = entity.GetComponentInChildren<Canvas>();
    if (!(bool) (UnityEngine.Object) componentInChildren)
      return;
    componentInChildren.renderMode = RenderMode.ScreenSpaceCamera;
    componentInChildren.pixelPerfect = true;
    componentInChildren.worldCamera = Singleton<UICameraManager>.instance.uiCamera;
    componentInChildren.sortingOrder = 550;
    componentInChildren.gameObject.SetLayer(LayerManager.UI);
    CanvasScaler component = componentInChildren.gameObject.GetComponent<CanvasScaler>();
    if ((bool) (UnityEngine.Object) component)
    {
      component.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
      component.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
      component.matchWidthOrHeight = 1f;
    }
    componentInChildren.gameObject.SafeAddComponent<GraphicRaycaster>();
    GameObject gameObject = GameEntry.Lua.Get2DUICanvas().gameObject;
    if (gameObject == null)
      return;
    gameObject.UICustomActive(true);
  }
}
