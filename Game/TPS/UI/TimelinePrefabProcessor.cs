// Decompiled with JetBrains decompiler
// Type: TPS.UI.TimelinePrefabProcessor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Frame.Render;
using MyTimeline;
using Opsive.Shared.Game;
using System;
using System.Collections.Generic;
using System.Threading;
using TPS.RunTime;
using UniRx.Async;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using UnityGameFramework.Runtime;

#nullable disable
namespace TPS.UI;

public class TimelinePrefabProcessor
{
  private readonly Dictionary<string, Transform> _nodeCache = new Dictionary<string, Transform>();
  private readonly Dictionary<string, GameObject> _instanceCache = new Dictionary<string, GameObject>();
  private bool _isPrefabProcessed;
  private bool _isTimelineProcessed;

  public void ProcessPrefabs(
    Dictionary<string, Entity> loadedEntities,
    List<TimelineBindingInfo.PrefabInfo> prefabInfos,
    Transform root)
  {
    if (this._isPrefabProcessed)
      return;
    this._isPrefabProcessed = true;
    try
    {
      this.CacheParentNodes(prefabInfos, root);
      this.ProcessPrefabInstances(loadedEntities, prefabInfos);
    }
    catch (Exception ex)
    {
      LogManager.LogError("TimelinePrefabProcessor: 预制体处理失败 - " + ex.Message);
      throw;
    }
    finally
    {
      this._isPrefabProcessed = false;
    }
  }

  public void ProcessWeaponPrefabs(
    Dictionary<string, Entity> loadedEntities,
    List<TimelineBindingInfo.WeaponPrefabInfo> weaponPrefabInfos,
    Transform root)
  {
    if (this._isPrefabProcessed)
      return;
    this._isPrefabProcessed = true;
    try
    {
      this.CacheParentNodes(weaponPrefabInfos, root);
      this.ProcessWeaponPrefabInstances(loadedEntities, weaponPrefabInfos);
    }
    catch (Exception ex)
    {
      LogManager.LogError("TimelinePrefabProcessor: 预制体处理失败 - " + ex.Message);
      throw;
    }
    finally
    {
      this._isPrefabProcessed = false;
    }
  }

  public async UniTask ProcessTimelineBindings(
    Dictionary<string, TimelineBindingInfo.TimelineInfo> timelineInfos,
    Transform root,
    CancellationToken cancellationToken = default (CancellationToken))
  {
    if (this._isTimelineProcessed)
      return;
    this._isTimelineProcessed = true;
    try
    {
      await this.RuntimeRestoreTimelineBindings(timelineInfos, root, cancellationToken);
    }
    catch (Exception ex)
    {
      LogManager.LogError("TimelinePrefabProcessor: Timeline绑定处理失败 - " + ex.Message);
      throw;
    }
  }

  public GameObject GetInstance(string nodeName)
  {
    return CollectionExtensions.GetValueOrDefault<string, GameObject>((IReadOnlyDictionary<string, GameObject>) this._instanceCache, nodeName);
  }

  public void Reset()
  {
    this._nodeCache.Clear();
    this._instanceCache.Clear();
    this._isPrefabProcessed = false;
    this._isTimelineProcessed = false;
  }

  private void CacheParentNodes(List<TimelineBindingInfo.PrefabInfo> prefabInfos, Transform root)
  {
    HashSet<string> stringSet = new HashSet<string>();
    foreach (TimelineBindingInfo.PrefabInfo prefabInfo in prefabInfos)
    {
      if (!string.IsNullOrEmpty(prefabInfo.parentNodeName))
        stringSet.Add(prefabInfo.parentNodeName);
    }
    foreach (string str in stringSet)
    {
      if (str == "main")
        this._nodeCache[str] = root;
      else if (!this._nodeCache.ContainsKey(str))
      {
        Transform childRecursive = TimelinePrefabProcessor.FindChildRecursive(root, str);
        if ((bool) (UnityEngine.Object) childRecursive)
          this._nodeCache[str] = childRecursive;
      }
    }
  }

  private void CacheParentNodes(
    List<TimelineBindingInfo.WeaponPrefabInfo> prefabInfos,
    Transform root)
  {
    HashSet<string> stringSet = new HashSet<string>();
    foreach (TimelineBindingInfo.WeaponPrefabInfo prefabInfo in prefabInfos)
    {
      if (!string.IsNullOrEmpty(prefabInfo.parentNodeName))
        stringSet.Add(prefabInfo.parentNodeName);
    }
    foreach (string str in stringSet)
    {
      if (str == "main")
        this._nodeCache[str] = root;
      else if (!this._nodeCache.ContainsKey(str))
      {
        Transform childRecursive = TimelinePrefabProcessor.FindChildRecursive(root, str);
        if ((bool) (UnityEngine.Object) childRecursive)
          this._nodeCache[str] = childRecursive;
      }
    }
  }

  private void ProcessPrefabInstances(
    Dictionary<string, Entity> loadedEntities,
    List<TimelineBindingInfo.PrefabInfo> prefabInfos)
  {
    foreach (TimelineBindingInfo.PrefabInfo prefabInfo in prefabInfos)
    {
      Entity entity;
      if (loadedEntities.TryGetValue(prefabInfo.nodeName, out entity) && !((UnityEngine.Object) entity == (UnityEngine.Object) null))
      {
        GameObject gameObject = entity.gameObject;
        this._instanceCache[prefabInfo.nodeName] = gameObject;
        this.SetupPrefabInstance(gameObject, prefabInfo);
      }
    }
  }

  private void ProcessWeaponPrefabInstances(
    Dictionary<string, Entity> loadedEntities,
    List<TimelineBindingInfo.WeaponPrefabInfo> prefabInfos)
  {
    foreach (TimelineBindingInfo.WeaponPrefabInfo prefabInfo in prefabInfos)
    {
      Entity entity;
      if (loadedEntities.TryGetValue(prefabInfo.nodeName, out entity) && !((UnityEngine.Object) entity == (UnityEngine.Object) null))
      {
        GameObject gameObject = entity.gameObject;
        this._instanceCache[prefabInfo.nodeName] = gameObject;
        this.SetupWeaponPrefabInstance(gameObject, prefabInfo);
      }
    }
  }

  private void SetupPrefabInstance(GameObject instance, TimelineBindingInfo.PrefabInfo prefabInfo)
  {
    Transform parent;
    if (!this._nodeCache.TryGetValue(prefabInfo.parentNodeName, out parent))
      return;
    Transform transform = instance.transform;
    instance.name = prefabInfo.nodeName;
    transform.SetParent(parent, false);
    transform.localPosition = prefabInfo.position;
    transform.localRotation = prefabInfo.rotation;
    transform.localScale = prefabInfo.scale;
    instance.SetActive(prefabInfo.isActive);
    if (prefabInfo.componentInfo != null && prefabInfo.componentInfo.Count > 0)
      TimelinePrefabProcessor.SetComponentEnabled(instance, prefabInfo.componentInfo);
    if (prefabInfo.childInfo != null && prefabInfo.childInfo.Count > 0)
      TimelinePrefabProcessor.SetChildActive(transform, prefabInfo.childInfo);
    TimelinePrefabProcessor.SetAnimatorCullingMode(instance);
    StateBase activeState = RenderMachineMgr.activeState;
    if ((activeState != null ? (activeState.renderStateType == RenderStateType.ShopDisplayState ? 1 : 0) : 0) == 0)
    {
      StateBase nextState = RenderMachineMgr.nextState;
      if ((nextState != null ? (nextState.renderStateType == RenderStateType.ShopDisplayState ? 1 : 0) : 0) == 0)
        return;
    }
    PrefabLightmapData component = instance.GetComponent<PrefabLightmapData>();
    if (!(bool) (UnityEngine.Object) component)
      return;
    component.ReActive();
  }

  private void SetupWeaponPrefabInstance(
    GameObject instance,
    TimelineBindingInfo.WeaponPrefabInfo prefabInfo)
  {
    Transform parent;
    if (!this._nodeCache.TryGetValue(prefabInfo.parentNodeName, out parent))
      return;
    Transform transform = instance.transform;
    instance.name = prefabInfo.nodeName;
    transform.SetParent(parent, false);
    transform.localPosition = prefabInfo.position;
    transform.localRotation = prefabInfo.rotation;
    transform.localScale = prefabInfo.scale;
    instance.SetActive(prefabInfo.isActive);
    if (prefabInfo.componentInfo != null && prefabInfo.componentInfo.Count > 0)
      TimelinePrefabProcessor.SetComponentEnabled(instance, prefabInfo.componentInfo);
    if (prefabInfo.childInfo != null && prefabInfo.childInfo.Count > 0)
      TimelinePrefabProcessor.SetChildActive(transform, prefabInfo.childInfo);
    TimelinePrefabProcessor.SetAnimatorCullingMode(instance);
  }

  private async UniTask RuntimeRestoreTimelineBindings(
    Dictionary<string, TimelineBindingInfo.TimelineInfo> timelineInfos,
    Transform root,
    CancellationToken cancellationToken = default (CancellationToken))
  {
    Dictionary<string, PlayableDirector> directorDict;
    Dictionary<string, Transform> nodeCache;
    Dictionary<GameObject, Animator> animatorCache;
    if (timelineInfos == null)
    {
      directorDict = (Dictionary<string, PlayableDirector>) null;
      nodeCache = (Dictionary<string, Transform>) null;
      animatorCache = (Dictionary<GameObject, Animator>) null;
    }
    else if (timelineInfos.Count == 0)
    {
      directorDict = (Dictionary<string, PlayableDirector>) null;
      nodeCache = (Dictionary<string, Transform>) null;
      animatorCache = (Dictionary<GameObject, Animator>) null;
    }
    else
    {
      PlayableDirector[] componentsInChildren = root.GetComponentsInChildren<PlayableDirector>(true);
      if (componentsInChildren == null)
      {
        directorDict = (Dictionary<string, PlayableDirector>) null;
        nodeCache = (Dictionary<string, Transform>) null;
        animatorCache = (Dictionary<GameObject, Animator>) null;
      }
      else if (componentsInChildren.Length == 0)
      {
        directorDict = (Dictionary<string, PlayableDirector>) null;
        nodeCache = (Dictionary<string, Transform>) null;
        animatorCache = (Dictionary<GameObject, Animator>) null;
      }
      else
      {
        directorDict = new Dictionary<string, PlayableDirector>(componentsInChildren.Length);
        foreach (PlayableDirector playableDirector in componentsInChildren)
        {
          if ((bool) (UnityEngine.Object) playableDirector && (bool) (UnityEngine.Object) ((Component) playableDirector).gameObject)
            directorDict[((Component) playableDirector).gameObject.name] = playableDirector;
        }
        HashSet<string> stringSet = new HashSet<string>();
        string str1;
        TimelineBindingInfo.TimelineInfo timelineInfo1;
        foreach (KeyValuePair<string, TimelineBindingInfo.TimelineInfo> timelineInfo2 in timelineInfos)
        {
          timelineInfo2.Deconstruct(out str1, out timelineInfo1);
          string str2 = str1;
          TimelineBindingInfo.TimelineInfo timelineInfo3 = timelineInfo1;
          stringSet.Add(str2);
          if (timelineInfo3?.bindingInfo != null)
          {
            foreach (string str3 in timelineInfo3.bindingInfo.Values)
            {
              if (!string.IsNullOrEmpty(str3))
                stringSet.Add(str3);
            }
          }
        }
        nodeCache = new Dictionary<string, Transform>(stringSet.Count);
        foreach (string str4 in stringSet)
        {
          if (!nodeCache.ContainsKey(str4))
          {
            Transform childRecursive;
            if (this._nodeCache.TryGetValue(str4, out childRecursive))
            {
              nodeCache[str4] = childRecursive;
            }
            else
            {
              GameObject gameObject;
              if (this._instanceCache.TryGetValue(str4, out gameObject))
              {
                nodeCache[str4] = gameObject.transform;
              }
              else
              {
                childRecursive = TimelinePrefabProcessor.FindChildRecursive(root, str4);
                if ((bool) (UnityEngine.Object) childRecursive)
                  nodeCache[str4] = childRecursive;
              }
            }
          }
        }
        animatorCache = new Dictionary<GameObject, Animator>();
        foreach (KeyValuePair<string, TimelineBindingInfo.TimelineInfo> timelineInfo4 in timelineInfos)
        {
          timelineInfo4.Deconstruct(out str1, out timelineInfo1);
          string key1 = str1;
          TimelineBindingInfo.TimelineInfo timelineInfo5 = timelineInfo1;
          Transform transform1;
          if (timelineInfo5?.bindingInfo != null && timelineInfo5.bindingInfo.Count != 0 && nodeCache.TryGetValue(key1, out transform1) && !((UnityEngine.Object) transform1 == (UnityEngine.Object) null))
          {
            PlayableDirector component1;
            if (!directorDict.TryGetValue(transform1.name, out component1))
            {
              component1 = transform1.GetComponent<PlayableDirector>();
              if ((bool) (UnityEngine.Object) component1)
                directorDict[transform1.name] = component1;
            }
            if ((bool) (UnityEngine.Object) component1)
            {
              TimelineAsset playableAsset = component1.playableAsset as TimelineAsset;
              if ((bool) (UnityEngine.Object) playableAsset)
              {
                Dictionary<string, TrackAsset> dictionary = new Dictionary<string, TrackAsset>();
                foreach (TrackAsset outputTrack in playableAsset.GetOutputTracks())
                {
                  if ((bool) (UnityEngine.Object) outputTrack && !string.IsNullOrEmpty(((UnityEngine.Object) outputTrack).name))
                  {
                    dictionary[((UnityEngine.Object) outputTrack).name] = outputTrack;
                    switch (outputTrack)
                    {
                      case DynamicBoneTrack dynamicBoneTrack:
                        Transform childByTrackPath1 = this.FindChildByTrackPath(dynamicBoneTrack.objectReferencePath);
                        if ((bool) (UnityEngine.Object) childByTrackPath1)
                        {
                          DynamicBone component2 = childByTrackPath1.GetComponent<DynamicBone>();
                          if (component1.GetGenericBinding((UnityEngine.Object) outputTrack) != (UnityEngine.Object) component2)
                          {
                            component1.SetGenericBinding((UnityEngine.Object) outputTrack, (UnityEngine.Object) component2);
                            continue;
                          }
                          continue;
                        }
                        continue;
                      case MeshExtractorTrack meshExtractorTrack:
                        Transform childByTrackPath2 = this.FindChildByTrackPath(meshExtractorTrack.objectReferencePath);
                        if ((bool) (UnityEngine.Object) childByTrackPath2)
                        {
                          MeshExtractor component3 = childByTrackPath2.GetComponent<MeshExtractor>();
                          if (component1.GetGenericBinding((UnityEngine.Object) outputTrack) != (UnityEngine.Object) component3)
                          {
                            component1.SetGenericBinding((UnityEngine.Object) outputTrack, (UnityEngine.Object) component3);
                            continue;
                          }
                          continue;
                        }
                        continue;
                      case ParentConstraintTrack parentConstraintTrack:
                        Transform childByTrackPath3 = this.FindChildByTrackPath(parentConstraintTrack.objectReferencePath);
                        if ((bool) (UnityEngine.Object) childByTrackPath3)
                        {
                          ParentConstraint component4 = childByTrackPath3.GetComponent<ParentConstraint>();
                          if (component1.GetGenericBinding((UnityEngine.Object) outputTrack) != (UnityEngine.Object) component4)
                          {
                            component1.SetGenericBinding((UnityEngine.Object) outputTrack, (UnityEngine.Object) component4);
                            continue;
                          }
                          continue;
                        }
                        continue;
                      case FaceTransFormTrack faceTransFormTrack:
                        Transform childByTrackPath4 = this.FindChildByTrackPath(faceTransFormTrack.objectReferencePath);
                        if ((bool) (UnityEngine.Object) childByTrackPath4)
                        {
                          FaceTransForm component5 = childByTrackPath4.GetComponent<FaceTransForm>();
                          if (component1.GetGenericBinding((UnityEngine.Object) outputTrack) != (UnityEngine.Object) component5)
                          {
                            component1.SetGenericBinding((UnityEngine.Object) outputTrack, (UnityEngine.Object) component5);
                            continue;
                          }
                          continue;
                        }
                        continue;
                      case SkinnedMeshRendererTrack meshRendererTrack:
                        Transform childByTrackPath5 = this.FindChildByTrackPath(meshRendererTrack.objectReferencePath);
                        if ((bool) (UnityEngine.Object) childByTrackPath5)
                        {
                          SkinnedMeshRenderer component6 = childByTrackPath5.GetComponent<SkinnedMeshRenderer>();
                          if (component1.GetGenericBinding((UnityEngine.Object) outputTrack) != (UnityEngine.Object) component6)
                          {
                            component1.SetGenericBinding((UnityEngine.Object) outputTrack, (UnityEngine.Object) component6);
                            continue;
                          }
                          continue;
                        }
                        continue;
                      default:
                        continue;
                    }
                  }
                }
                bool flag = false;
                foreach (KeyValuePair<string, string> keyValuePair in timelineInfo5.bindingInfo)
                {
                  string str5;
                  keyValuePair.Deconstruct(out str1, out str5);
                  string key2 = str1;
                  string key3 = str5;
                  TrackAsset trackAsset;
                  Transform transform2;
                  if (!string.IsNullOrEmpty(key2) && !string.IsNullOrEmpty(key3) && dictionary.TryGetValue(key2, out trackAsset) && nodeCache.TryGetValue(key3, out transform2) && (bool) (UnityEngine.Object) transform2)
                  {
                    GameObject gameObject = transform2.gameObject;
                    if (!(trackAsset is AnimationTrack))
                    {
                      if (trackAsset is ActivationTrack && component1.GetGenericBinding((UnityEngine.Object) trackAsset) != (UnityEngine.Object) gameObject)
                      {
                        component1.SetGenericBinding((UnityEngine.Object) trackAsset, (UnityEngine.Object) gameObject);
                        flag = true;
                      }
                    }
                    else
                    {
                      Animator animator;
                      if (!animatorCache.TryGetValue(gameObject, out animator))
                      {
                        animator = GameObjectExtensions.GetCachedComponent<Animator>(gameObject);
                        if (!(bool) (UnityEngine.Object) animator)
                        {
                          animator = gameObject.SafeAddComponent<Animator>();
                          animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                        }
                        animatorCache[gameObject] = animator;
                      }
                      if (component1.GetGenericBinding((UnityEngine.Object) trackAsset) != (UnityEngine.Object) animator)
                      {
                        component1.SetGenericBinding((UnityEngine.Object) trackAsset, (UnityEngine.Object) animator);
                        flag = true;
                      }
                    }
                  }
                }
                if (flag)
                {
                  component1.RebuildGraph();
                  int num = await UniTask.DelayFrame(1, cancellationToken: GameGlobalManager.Token.Token);
                }
              }
            }
          }
        }
        directorDict = (Dictionary<string, PlayableDirector>) null;
        nodeCache = (Dictionary<string, Transform>) null;
        animatorCache = (Dictionary<GameObject, Animator>) null;
      }
    }
  }

  private static Transform FindChildRecursive(Transform parent, string childName)
  {
    if (!(bool) (UnityEngine.Object) parent || string.IsNullOrEmpty(childName))
      return (Transform) null;
    if (parent.name == childName)
      return parent;
    Queue<Transform> transformQueue = new Queue<Transform>();
    transformQueue.Enqueue(parent);
    while (transformQueue.Count > 0)
    {
      Transform transform = transformQueue.Dequeue();
      for (int index = 0; index < transform.childCount; ++index)
      {
        Transform child = transform.GetChild(index);
        if (child.name == childName)
          return child;
        transformQueue.Enqueue(child);
      }
    }
    return (Transform) null;
  }

  private Transform FindChildByTrackPath(string trackPath)
  {
    if (string.IsNullOrEmpty(trackPath))
      return (Transform) null;
    int num = trackPath.LastIndexOf('/');
    if (num >= 0 && num < trackPath.Length - 1)
    {
      string key = trackPath.Substring(num + 1);
      Transform childByTrackPath;
      if (this._nodeCache.TryGetValue(key, out childByTrackPath))
        return childByTrackPath;
      GameObject gameObject;
      if (this._instanceCache.TryGetValue(key, out gameObject))
        return gameObject.transform;
    }
    return (Transform) null;
  }

  private static void SetComponentEnabled(
    GameObject gameObject,
    Dictionary<string, bool> componentInfos)
  {
    if (!(bool) (UnityEngine.Object) gameObject || componentInfos == null || componentInfos.Count == 0)
      return;
    foreach (Component component in gameObject.GetComponents<Component>())
    {
      if ((bool) (UnityEngine.Object) component)
      {
        Behaviour behaviour = component as Behaviour;
        if ((bool) (UnityEngine.Object) behaviour)
        {
          string name = component.GetType().Name;
          bool flag;
          if (componentInfos.TryGetValue(name, out flag))
            behaviour.enabled = flag;
        }
      }
    }
  }

  private static void SetChildActive(Transform transform, Dictionary<string, bool> childInfo)
  {
    if (!(bool) (UnityEngine.Object) transform || childInfo == null || childInfo.Count == 0)
      return;
    foreach (KeyValuePair<string, bool> keyValuePair in childInfo)
    {
      Transform transform1 = transform.Find(keyValuePair.Key);
      if ((bool) (UnityEngine.Object) transform1)
        transform1.gameObject.SetActive(keyValuePair.Value);
    }
  }

  private static void SetAnimatorCullingMode(GameObject gameObject)
  {
    if (!(bool) (UnityEngine.Object) gameObject)
      return;
    Animator cachedComponent = GameObjectExtensions.GetCachedComponent<Animator>(gameObject);
    if (!(bool) (UnityEngine.Object) cachedComponent)
      return;
    cachedComponent.cullingMode = AnimatorCullingMode.AlwaysAnimate;
  }
}
