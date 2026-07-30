// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CutsceneCharacterBinder
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

#nullable disable
namespace TPS.RunTime;

public class CutsceneCharacterBinder : MonoBehaviour
{
  public PlayableDirector cutsceneDirector;
  public Transform charactersParent;
  public bool enableBinding = true;
  [SerializeField]
  private List<string> hideObjectPaths = new List<string>();
  [SerializeField]
  private List<CutsceneCharacterBinder.ControllerCharacterPair> controllerCharacterPairs = new List<CutsceneCharacterBinder.ControllerCharacterPair>();
  [SerializeField]
  private List<CutsceneCharacterBinder.ObjectPathPair> objectPathPairs = new List<CutsceneCharacterBinder.ObjectPathPair>();

  private void Start()
  {
    if (this.enableBinding)
      this.BindCutSceneCharactersToTimeline();
    if (this.hideObjectPaths != null && this.hideObjectPaths.Count > 0)
    {
      foreach (string hideObjectPath in this.hideObjectPaths)
        this.HideObjectAtPath(hideObjectPath);
    }
    if (this.controllerCharacterPairs != null && this.controllerCharacterPairs.Count > 0)
    {
      foreach (CutsceneCharacterBinder.ControllerCharacterPair controllerCharacterPair in this.controllerCharacterPairs)
        this.AssignAnimatorControllers(controllerCharacterPair.animatorController, controllerCharacterPair.charPrefabObjectPath);
    }
    if (this.objectPathPairs == null || this.objectPathPairs.Count <= 0)
      return;
    foreach (CutsceneCharacterBinder.ObjectPathPair objectPathPair in this.objectPathPairs)
      this.ProcessSingleTargetComponent(objectPathPair.weaponObjectPath, objectPathPair.rootBoneObjectPath);
  }

  private void BindCutSceneCharactersToTimeline()
  {
    if ((UnityEngine.Object) this.cutsceneDirector == (UnityEngine.Object) null || (UnityEngine.Object) this.cutsceneDirector.playableAsset == (UnityEngine.Object) null)
      return;
    TimelineAsset playableAsset = this.cutsceneDirector.playableAsset as TimelineAsset;
    if ((UnityEngine.Object) playableAsset == (UnityEngine.Object) null || (UnityEngine.Object) this.charactersParent == (UnityEngine.Object) null)
      return;
    List<TrackAsset> trackAssetList = new List<TrackAsset>(playableAsset.GetRootTracks());
    if (trackAssetList.Count == 0)
      return;
    foreach (TrackAsset childTrack in trackAssetList[0].GetChildTracks())
    {
      if ((UnityEngine.Object) childTrack != (UnityEngine.Object) null)
        this.BindObjectToTrack(childTrack, this.charactersParent);
    }
  }

  private void BindObjectToTrack(TrackAsset track, Transform parentTransform)
  {
    if ((UnityEngine.Object) this.cutsceneDirector == (UnityEngine.Object) null || (UnityEngine.Object) track == (UnityEngine.Object) null || (UnityEngine.Object) parentTransform == (UnityEngine.Object) null)
      return;
    string name = ((UnityEngine.Object) track).name;
    List<GameObject> gameObjectList = new List<GameObject>();
    foreach (Transform transform in parentTransform)
    {
      if (transform.name == name)
        gameObjectList.Add(transform.gameObject);
    }
    foreach (GameObject gameObject in gameObjectList)
      this.cutsceneDirector.SetGenericBinding((UnityEngine.Object) track, (UnityEngine.Object) gameObject);
  }

  private void HideObjectAtPath(string path)
  {
    if (!(bool) (UnityEngine.Object) this.charactersParent)
      return;
    Transform transformByPath = CutsceneCharacterBinder.GetTransformByPath(this.charactersParent, path);
    if (!(bool) (UnityEngine.Object) transformByPath)
      return;
    transformByPath.gameObject.SetActive(false);
  }

  private static Transform GetTransformByPath(Transform root, string path)
  {
    if (!(bool) (UnityEngine.Object) root)
      return (Transform) null;
    string[] strArray = path.Split('/', StringSplitOptions.None);
    Transform transformByPath = root;
    foreach (string n in strArray)
    {
      transformByPath = transformByPath.Find(n);
      if (!(bool) (UnityEngine.Object) transformByPath)
        return (Transform) null;
    }
    return transformByPath;
  }

  private void AssignAnimatorControllers(
    RuntimeAnimatorController animatorController,
    string charPrefabObjectPath)
  {
    if ((UnityEngine.Object) this.charactersParent == (UnityEngine.Object) null || string.IsNullOrEmpty(charPrefabObjectPath) || (UnityEngine.Object) animatorController == (UnityEngine.Object) null)
      return;
    Transform transformByPath = CutsceneCharacterBinder.GetTransformByPath(this.charactersParent, charPrefabObjectPath);
    if ((UnityEngine.Object) transformByPath == (UnityEngine.Object) null)
      return;
    Animator component = transformByPath.GetComponent<Animator>();
    if (!((UnityEngine.Object) component != (UnityEngine.Object) null))
      return;
    component.runtimeAnimatorController = animatorController;
  }

  private void ProcessSingleTargetComponent(string weaponObjectPath, string rootBoneObjectPath)
  {
    if (string.IsNullOrEmpty(weaponObjectPath) || string.IsNullOrEmpty(rootBoneObjectPath))
      return;
    Transform transformByPath1 = CutsceneCharacterBinder.GetTransformByPath(this.charactersParent, weaponObjectPath);
    if ((UnityEngine.Object) transformByPath1 == (UnityEngine.Object) null)
      return;
    MeshExtractor component = transformByPath1.GetComponent<MeshExtractor>();
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
      return;
    Transform transformByPath2 = CutsceneCharacterBinder.GetTransformByPath(this.charactersParent, rootBoneObjectPath);
    if ((UnityEngine.Object) transformByPath2 == (UnityEngine.Object) null)
      return;
    component.autoStart = true;
    component.bondRoot = transformByPath2;
    component.SetMeshBonds(transformByPath2);
  }

  [Serializable]
  public class ControllerCharacterPair
  {
    public RuntimeAnimatorController animatorController;
    public string charPrefabObjectPath;
  }

  [Serializable]
  public class ObjectPathPair
  {
    public string weaponObjectPath;
    public string rootBoneObjectPath;
  }
}
