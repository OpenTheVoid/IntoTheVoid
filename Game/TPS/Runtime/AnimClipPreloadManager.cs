// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AnimClipPreloadManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class AnimClipPreloadManager : MonoBehaviour
{
  private static AnimClipPreloadManager _instance;
  private readonly Dictionary<string, AnimClipPreloadManager.ClipInfo> _clipCache = new Dictionary<string, AnimClipPreloadManager.ClipInfo>();
  private readonly HashSet<string> _pendingReleaseKeys = new HashSet<string>();
  private readonly List<string> _tempRemoveList = new List<string>();
  private const float ReleaseDelay = 10f;
  private const float CheckInterval = 1f;
  private float _lastCheckTime;

  public static AnimClipPreloadManager Instance
  {
    get
    {
      if ((Object) AnimClipPreloadManager._instance == (Object) null)
      {
        GameObject target = new GameObject(nameof (AnimClipPreloadManager));
        AnimClipPreloadManager._instance = target.AddComponent<AnimClipPreloadManager>();
        Object.DontDestroyOnLoad((Object) target);
      }
      return AnimClipPreloadManager._instance;
    }
  }

  public AnimationClip GetClipSync(string path)
  {
    if (string.IsNullOrEmpty(path))
      return (AnimationClip) null;
    AnimClipPreloadManager.ClipInfo clipInfo;
    if (this._clipCache.TryGetValue(path, out clipInfo))
    {
      ++clipInfo.RefCount;
      clipInfo.ReleaseTime = 0.0f;
      if (this._pendingReleaseKeys.Contains(path))
        this._pendingReleaseKeys.Remove(path);
      return clipInfo.Clip;
    }
    AnimationClip clipSync = ResourceManager.LoadAssetSync<AnimationClip>(path);
    if ((Object) clipSync != (Object) null)
      this._clipCache[path] = new AnimClipPreloadManager.ClipInfo()
      {
        Clip = clipSync,
        RefCount = 1
      };
    else
      LogManager.LogError("[AnimClipPreloadManager] Load Failed: " + path);
    return clipSync;
  }

  public async Task<AnimationClip[]> GetClipsAsync(string[] paths)
  {
    if (paths == null || paths.Length == 0)
      return (AnimationClip[]) null;
    AnimationClip[] results = new AnimationClip[paths.Length];
    List<string> pathsToLoad = new List<string>();
    List<int> indicesToLoad = new List<int>();
    for (int index = 0; index < paths.Length; ++index)
    {
      string path = paths[index];
      if (!string.IsNullOrEmpty(path))
      {
        AnimClipPreloadManager.ClipInfo clipInfo;
        if (this._clipCache.TryGetValue(path, out clipInfo))
        {
          ++clipInfo.RefCount;
          clipInfo.ReleaseTime = 0.0f;
          if (this._pendingReleaseKeys.Contains(path))
            this._pendingReleaseKeys.Remove(path);
          results[index] = clipInfo.Clip;
        }
        else
        {
          pathsToLoad.Add(path);
          indicesToLoad.Add(index);
        }
      }
    }
    if (pathsToLoad.Count > 0)
    {
      AnimationClip[] animationClipArray = await ResourceManager.LoadAssetsAsync<AnimationClip>(pathsToLoad.ToArray());
      if (animationClipArray != null)
      {
        for (int index = 0; index < animationClipArray.Length && index < pathsToLoad.Count; ++index)
        {
          AnimationClip animationClip = animationClipArray[index];
          string key = pathsToLoad[index];
          if ((Object) animationClip != (Object) null)
          {
            if (!this._clipCache.ContainsKey(key))
            {
              this._clipCache[key] = new AnimClipPreloadManager.ClipInfo()
              {
                Clip = animationClip,
                RefCount = 1
              };
            }
            else
            {
              ++this._clipCache[key].RefCount;
              if (this._pendingReleaseKeys.Contains(key))
                this._pendingReleaseKeys.Remove(key);
            }
            results[indicesToLoad[index]] = this._clipCache[key].Clip;
          }
          else
            LogManager.LogError("[AnimClipPreloadManager] Async Load Failed: " + key);
        }
      }
    }
    return results;
  }

  public void ReleaseClip(string path)
  {
    AnimClipPreloadManager.ClipInfo clipInfo;
    if (string.IsNullOrEmpty(path) || !this._clipCache.TryGetValue(path, out clipInfo))
      return;
    --clipInfo.RefCount;
    if (clipInfo.RefCount > 0)
      return;
    clipInfo.RefCount = 0;
    clipInfo.ReleaseTime = Time.time + 10f;
    if (this._pendingReleaseKeys.Contains(path))
      return;
    this._pendingReleaseKeys.Add(path);
  }

  private void Update()
  {
    if (this._pendingReleaseKeys.Count == 0)
      return;
    float time = Time.time;
    if ((double) time - (double) this._lastCheckTime < 1.0)
      return;
    this._lastCheckTime = time;
    this._tempRemoveList.Clear();
    foreach (string pendingReleaseKey in this._pendingReleaseKeys)
    {
      AnimClipPreloadManager.ClipInfo clipInfo;
      if (this._clipCache.TryGetValue(pendingReleaseKey, out clipInfo))
      {
        if (clipInfo.RefCount <= 0 && (double) time >= (double) clipInfo.ReleaseTime)
          this._tempRemoveList.Add(pendingReleaseKey);
      }
      else
        this._tempRemoveList.Add(pendingReleaseKey);
    }
    if (this._tempRemoveList.Count <= 0)
      return;
    foreach (string tempRemove in this._tempRemoveList)
    {
      this._pendingReleaseKeys.Remove(tempRemove);
      AnimClipPreloadManager.ClipInfo clipInfo;
      if (this._clipCache.TryGetValue(tempRemove, out clipInfo))
      {
        if ((Object) clipInfo.Clip != (Object) null)
          ResourceManager.UnloadAsset((object) clipInfo.Clip);
        this._clipCache.Remove(tempRemove);
      }
    }
    this._tempRemoveList.Clear();
  }

  private class ClipInfo
  {
    public AnimationClip Clip;
    public int RefCount;
    public float ReleaseTime;
  }
}
