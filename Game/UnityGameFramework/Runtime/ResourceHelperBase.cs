// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.ResourceHelperBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework.Resource;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

public abstract class ResourceHelperBase : MonoBehaviour, IResourceHelper
{
  public abstract void LoadBytes(
    string fileUri,
    LoadBytesCallbacks loadBytesCallbacks,
    object userData);

  public abstract void UnloadScene(
    string sceneAssetName,
    UnloadSceneCallbacks unloadSceneCallbacks,
    object userData);

  public abstract void Release(object objectToRelease);
}
