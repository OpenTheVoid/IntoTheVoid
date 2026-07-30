// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.DefaultResourceHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework.Resource;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

#nullable disable
namespace UnityGameFramework.Runtime;

public class DefaultResourceHelper : ResourceHelperBase
{
  public override void LoadBytes(
    string fileUri,
    LoadBytesCallbacks loadBytesCallbacks,
    object userData)
  {
    this.StartCoroutine(this.LoadBytesCo(fileUri, loadBytesCallbacks, userData));
  }

  public override void UnloadScene(
    string sceneAssetName,
    UnloadSceneCallbacks unloadSceneCallbacks,
    object userData)
  {
    if (this.gameObject.activeInHierarchy)
      this.StartCoroutine(this.UnloadSceneCo(sceneAssetName, unloadSceneCallbacks, userData));
    else
      SceneManager.UnloadSceneAsync(SceneComponent.GetSceneName(sceneAssetName));
  }

  public override void Release(object objectToRelease)
  {
    AssetBundle assetBundle = objectToRelease as AssetBundle;
    if (!((UnityEngine.Object) assetBundle != (UnityEngine.Object) null))
      return;
    assetBundle.Unload(true);
  }

  private void Start()
  {
  }

  private IEnumerator LoadBytesCo(
    string fileUri,
    LoadBytesCallbacks loadBytesCallbacks,
    object userData)
  {
    DateTime startTime = DateTime.UtcNow;
    UnityWebRequest unityWebRequest = UnityWebRequest.Get(fileUri);
    yield return (object) unityWebRequest.SendWebRequest();
    int num = unityWebRequest.result != UnityWebRequest.Result.Success ? 1 : 0;
    byte[] data = unityWebRequest.downloadHandler.data;
    string error = num != 0 ? unityWebRequest.error : (string) null;
    unityWebRequest.Dispose();
    if (num == 0)
    {
      float totalSeconds = (float) (DateTime.UtcNow - startTime).TotalSeconds;
      loadBytesCallbacks.LoadBytesSuccessCallback(fileUri, data, totalSeconds, userData);
    }
    else if (loadBytesCallbacks.LoadBytesFailureCallback != null)
      loadBytesCallbacks.LoadBytesFailureCallback(fileUri, error, userData);
  }

  private IEnumerator UnloadSceneCo(
    string sceneAssetName,
    UnloadSceneCallbacks unloadSceneCallbacks,
    object userData)
  {
    AsyncOperation asyncOperation = SceneManager.UnloadSceneAsync(SceneComponent.GetSceneName(sceneAssetName));
    if (asyncOperation != null)
    {
      yield return (object) asyncOperation;
      if (asyncOperation.allowSceneActivation)
      {
        if (unloadSceneCallbacks.UnloadSceneSuccessCallback != null)
          unloadSceneCallbacks.UnloadSceneSuccessCallback(sceneAssetName, userData);
      }
      else if (unloadSceneCallbacks.UnloadSceneFailureCallback != null)
        unloadSceneCallbacks.UnloadSceneFailureCallback(sceneAssetName, userData);
    }
  }
}
