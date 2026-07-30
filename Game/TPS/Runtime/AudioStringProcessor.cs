// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AudioStringProcessor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace TPS.RunTime;

public static class AudioStringProcessor
{
  private static readonly Dictionary<CacheKey, string> _cache = new Dictionary<CacheKey, string>();
  private static readonly Dictionary<string, AudioConstants.PlaceholderFlags> _templateCache = new Dictionary<string, AudioConstants.PlaceholderFlags>();
  private const int MaxCacheSize = 2000;

  public static void ClearCache()
  {
    AudioStringProcessor._cache.Clear();
    AudioStringProcessor._templateCache.Clear();
  }

  public static void ClearCacheForTemplate(string template)
  {
    if (string.IsNullOrEmpty(template))
      return;
    AudioStringProcessor._templateCache.Remove(template);
    List<CacheKey> cacheKeyList = new List<CacheKey>();
    foreach (KeyValuePair<CacheKey, string> keyValuePair in AudioStringProcessor._cache)
    {
      if (keyValuePair.Key.GetHashCode() == new CacheKey(template, new AudioContext()).GetHashCode())
        cacheKeyList.Add(keyValuePair.Key);
    }
    foreach (CacheKey key in cacheKeyList)
      AudioStringProcessor._cache.Remove(key);
  }

  public static (int resultCacheCount, int templateCacheCount) GetCacheStats()
  {
    return (AudioStringProcessor._cache.Count, AudioStringProcessor._templateCache.Count);
  }

  public static string ProcessString(string template, AudioContext context)
  {
    if (string.IsNullOrEmpty(template))
      return template;
    CacheKey key = new CacheKey(template, context);
    string str1;
    if (AudioStringProcessor._cache.TryGetValue(key, out str1))
      return str1;
    AudioConstants.PlaceholderFlags flags;
    if (!AudioStringProcessor._templateCache.TryGetValue(template, out flags))
    {
      flags = AudioConstants.AnalyzeTemplate(template);
      if (AudioStringProcessor._templateCache.Count >= 1000)
      {
        foreach (KeyValuePair<string, AudioConstants.PlaceholderFlags> keyValuePair in AudioStringProcessor._templateCache.Take<KeyValuePair<string, AudioConstants.PlaceholderFlags>>(AudioStringProcessor._templateCache.Count / 2).ToList<KeyValuePair<string, AudioConstants.PlaceholderFlags>>())
          AudioStringProcessor._templateCache.Remove(keyValuePair.Key);
      }
      AudioStringProcessor._templateCache[template] = flags;
    }
    string str2 = AudioConstants.ProcessWithFlags(template, flags, context);
    if (AudioStringProcessor._cache.Count >= 2000)
    {
      foreach (KeyValuePair<CacheKey, string> keyValuePair in AudioStringProcessor._cache.Take<KeyValuePair<CacheKey, string>>(AudioStringProcessor._cache.Count / 2).ToList<KeyValuePair<CacheKey, string>>())
        AudioStringProcessor._cache.Remove(keyValuePair.Key);
    }
    AudioStringProcessor._cache[key] = str2;
    return str2;
  }
}
