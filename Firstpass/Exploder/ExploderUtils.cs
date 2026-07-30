// Decompiled with JetBrains decompiler
// Type: Exploder.ExploderUtils
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Diagnostics;
using UnityEngine;

#nullable disable
namespace Exploder;

public static class ExploderUtils
{
  [Conditional("UNITY_EDITOR_NO_DEBUG")]
  public static void Assert(bool condition, string message)
  {
    if (condition)
      return;
    UnityEngine.Debug.LogError((object) ("Assert! " + message));
    UnityEngine.Debug.Break();
  }

  [Conditional("UNITY_EDITOR_NO_DEBUG")]
  public static void Warning(bool condition, string message)
  {
    if (condition)
      return;
    UnityEngine.Debug.LogWarning((object) ("Warning! " + message));
  }

  [Conditional("UNITY_EDITOR_NO_DEBUG")]
  public static void Log(string message) => UnityEngine.Debug.Log((object) message);

  public static Vector3 GetCentroid(GameObject obj)
  {
    MeshRenderer[] componentsInChildren = obj.GetComponentsInChildren<MeshRenderer>();
    Vector3 zero = Vector3.zero;
    if (componentsInChildren == null || componentsInChildren.Length == 0)
    {
      SkinnedMeshRenderer componentInChildren = obj.GetComponentInChildren<SkinnedMeshRenderer>();
      return (bool) (Object) componentInChildren ? componentInChildren.bounds.center : obj.transform.position;
    }
    foreach (MeshRenderer meshRenderer in componentsInChildren)
      zero += meshRenderer.bounds.center;
    return zero / (float) componentsInChildren.Length;
  }

  public static void SetVisible(GameObject obj, bool status)
  {
    if (!(bool) (Object) obj)
      return;
    foreach (Renderer componentsInChild in obj.GetComponentsInChildren<MeshRenderer>())
      componentsInChild.enabled = status;
  }

  public static void ClearLog()
  {
  }

  public static bool IsActive(GameObject obj) => (bool) (Object) obj && obj.activeSelf;

  public static void SetActive(GameObject obj, bool status)
  {
    if (!(bool) (Object) obj)
      return;
    obj.SetActive(status);
  }

  public static void SetActiveRecursively(GameObject obj, bool status)
  {
    if (!(bool) (Object) obj)
      return;
    int childCount = obj.transform.childCount;
    for (int index = 0; index < childCount; ++index)
      ExploderUtils.SetActiveRecursively(obj.transform.GetChild(index).gameObject, status);
    obj.SetActive(status);
  }

  public static void EnableCollider(GameObject obj, bool status)
  {
    if (!(bool) (Object) obj)
      return;
    foreach (Collider componentsInChild in obj.GetComponentsInChildren<Collider>())
      componentsInChild.enabled = status;
  }

  public static bool IsExplodable(GameObject obj)
  {
    bool flag = (Object) obj.GetComponent<Explodable>() != (Object) null;
    if (!flag)
      flag = obj.CompareTag(ExploderObject.Tag);
    return flag;
  }

  public static void CopyAudioSource(AudioSource src, AudioSource dst)
  {
    dst.bypassEffects = src.bypassEffects;
    dst.bypassListenerEffects = src.bypassListenerEffects;
    dst.bypassReverbZones = src.bypassReverbZones;
    dst.clip = src.clip;
    dst.dopplerLevel = src.dopplerLevel;
    dst.enabled = src.enabled;
    dst.ignoreListenerPause = src.ignoreListenerPause;
    dst.ignoreListenerVolume = src.ignoreListenerVolume;
    dst.loop = src.loop;
    dst.maxDistance = src.maxDistance;
    dst.minDistance = src.minDistance;
    dst.mute = src.mute;
    dst.outputAudioMixerGroup = src.outputAudioMixerGroup;
    dst.panStereo = src.panStereo;
    dst.pitch = src.pitch;
    dst.playOnAwake = src.playOnAwake;
    dst.priority = src.priority;
    dst.reverbZoneMix = src.reverbZoneMix;
    dst.rolloffMode = src.rolloffMode;
    dst.spatialBlend = src.spatialBlend;
    dst.spatialize = src.spatialize;
    dst.spread = src.spread;
    dst.time = src.time;
    dst.timeSamples = src.timeSamples;
    dst.velocityUpdateMode = src.velocityUpdateMode;
    dst.volume = src.volume;
  }
}
