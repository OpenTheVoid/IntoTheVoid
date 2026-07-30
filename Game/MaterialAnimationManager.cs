// Decompiled with JetBrains decompiler
// Type: MaterialAnimationManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

#nullable disable
public static class MaterialAnimationManager
{
  private static readonly List<Material> _materials = new List<Material>(100);
  private static readonly List<string> _propertyNames = new List<string>(100);
  private static readonly List<MatAnimationType> _animationTypes = new List<MatAnimationType>(100);
  private static readonly List<Vector4> _startValues = new List<Vector4>(100);
  private static readonly List<Vector4> _endValues = new List<Vector4>(100);
  private static readonly List<float> _durations = new List<float>(100);
  private static readonly List<float> _elapsedTimes = new List<float>(100);
  private static readonly List<Action> _onCompleteCallbacks = new List<Action>(100);
  private static readonly List<int> _activeIndices = new List<int>(100);
  private static readonly Stack<int> _freeIndices = new Stack<int>(50);
  private static readonly Dictionary<Material, List<int>> _materialToIndices = new Dictionary<Material, List<int>>();
  private static readonly Dictionary<string, int> _propertyNameToId = new Dictionary<string, int>();
  private static readonly List<string> _propertyIdToName = new List<string>();
  private static readonly Queue<List<int>> _listPool = new Queue<List<int>>();
  private static int _sequenceAnimationCounter = 0;

  public static void CreateColorAnimationBatch(
    IList<Material> materials,
    string propertyName,
    IList<Color> startColors,
    IList<Color> targetColors,
    float duration,
    Action onComplete = null)
  {
    int count = materials.Count;
    for (int index = 0; index < count; ++index)
    {
      Action onComplete1 = index == count - 1 ? onComplete : (Action) null;
      MaterialAnimationManager.CreateColorAnimation(materials[index], propertyName, startColors[index], targetColors[index], duration, onComplete1);
    }
  }

  public static void CreateFloatAnimationBatch(
    IList<Material> materials,
    string propertyName,
    float startValues,
    float targetValues,
    float duration,
    Action onComplete = null)
  {
    int count = materials.Count;
    for (int index = 0; index < count; ++index)
    {
      Action onComplete1 = index == count - 1 ? onComplete : (Action) null;
      MaterialAnimationManager.CreateFloatAnimation(materials[index], propertyName, startValues, targetValues, duration, onComplete1);
    }
  }

  public static void CreateFloatAnimationBatch(
    IList<Material> materials,
    string propertyName,
    IList<float> startValues,
    IList<float> targetValues,
    float duration,
    Action onComplete = null)
  {
    int count = materials.Count;
    for (int index = 0; index < count; ++index)
    {
      Action onComplete1 = index == count - 1 ? onComplete : (Action) null;
      MaterialAnimationManager.CreateFloatAnimation(materials[index], propertyName, startValues[index], targetValues[index], duration, onComplete1);
    }
  }

  public static void CreateFloatAnimationBatchWithCustomKey(
    IList<Material> materials,
    string actualPropertyName,
    string keyPropertyName,
    float startValues,
    float targetValues,
    float duration,
    Action onComplete = null)
  {
    int count = materials.Count;
    for (int index = 0; index < count; ++index)
    {
      Action onComplete1 = index == count - 1 ? onComplete : (Action) null;
      MaterialAnimationManager.CreateFloatAnimationWithCustomKey(materials[index], actualPropertyName, keyPropertyName, startValues, targetValues, duration, onComplete1);
    }
  }

  public static void CreateFloatAnimationBatchWithCustomKey(
    IList<Material> materials,
    string actualPropertyName,
    string keyPropertyName,
    IList<float> startValues,
    IList<float> targetValues,
    float duration,
    Action onComplete = null)
  {
    int count = materials.Count;
    for (int index = 0; index < count; ++index)
    {
      Action onComplete1 = index == count - 1 ? onComplete : (Action) null;
      MaterialAnimationManager.CreateFloatAnimationWithCustomKey(materials[index], actualPropertyName, keyPropertyName, startValues[index], targetValues[index], duration, onComplete1);
    }
  }

  public static void CreateFloatSequenceAnimation(
    IList<Material> materials,
    string propertyName,
    float fadeInDuration,
    float fadeOutDuration,
    Action onComplete = null)
  {
    if (materials == null || materials.Count == 0)
      return;
    int num = ++MaterialAnimationManager._sequenceAnimationCounter;
    string uniquePropertyName = $"{propertyName}_seq_{num}";
    List<Material> validMaterials = new List<Material>(materials.Count);
    for (int index = 0; index < materials.Count; ++index)
    {
      Material material = materials[index];
      if ((UnityEngine.Object) material != (UnityEngine.Object) null && material.HasProperty(propertyName))
        validMaterials.Add(material);
    }
    if (validMaterials.Count == 0)
      return;
    MaterialAnimationManager.CreateFloatAnimationBatchWithCustomKey((IList<Material>) validMaterials, propertyName, uniquePropertyName, 0.0f, 1f, fadeInDuration, (Action) (() => MaterialAnimationManager.CreateFloatAnimationBatchWithCustomKey((IList<Material>) validMaterials, propertyName, uniquePropertyName, 1f, 0.0f, fadeOutDuration, onComplete)));
  }

  public static void CreateFloatSequenceAnimation(
    IList<Material> materials,
    string propertyName,
    float startValue,
    float targetValue,
    float fadeInDuration,
    float fadeOutDuration,
    Action onComplete = null)
  {
    if (materials == null || materials.Count == 0)
      return;
    int num = ++MaterialAnimationManager._sequenceAnimationCounter;
    string uniquePropertyName = $"{propertyName}_seq_{num}";
    List<Material> validMaterials = new List<Material>(materials.Count);
    for (int index = 0; index < materials.Count; ++index)
    {
      Material material = materials[index];
      if ((UnityEngine.Object) material != (UnityEngine.Object) null && material.HasProperty(propertyName))
        validMaterials.Add(material);
    }
    if (validMaterials.Count == 0)
      return;
    MaterialAnimationManager.CreateFloatAnimationBatchWithCustomKey((IList<Material>) validMaterials, propertyName, uniquePropertyName, startValue, targetValue, fadeInDuration, (Action) (() => MaterialAnimationManager.CreateFloatAnimationBatchWithCustomKey((IList<Material>) validMaterials, propertyName, uniquePropertyName, targetValue, startValue, fadeOutDuration, onComplete)));
  }

  public static int CreateColorAnimation(
    Material material,
    string propertyName,
    Color startColor,
    Color targetColor,
    float duration,
    Action onComplete = null)
  {
    MaterialAnimationManager.StopAnimation(material, propertyName);
    int freeIndex = MaterialAnimationManager.GetFreeIndex();
    MaterialAnimationManager._materials[freeIndex] = material;
    MaterialAnimationManager._propertyNames[freeIndex] = propertyName;
    MaterialAnimationManager._animationTypes[freeIndex] = MatAnimationType.Color;
    MaterialAnimationManager._startValues[freeIndex] = new Vector4(startColor.r, startColor.g, startColor.b, startColor.a);
    MaterialAnimationManager._endValues[freeIndex] = new Vector4(targetColor.r, targetColor.g, targetColor.b, targetColor.a);
    MaterialAnimationManager._durations[freeIndex] = duration;
    MaterialAnimationManager._elapsedTimes[freeIndex] = 0.0f;
    MaterialAnimationManager._onCompleteCallbacks[freeIndex] = onComplete;
    MaterialAnimationManager._activeIndices.Add(freeIndex);
    List<int> intList;
    if (!MaterialAnimationManager._materialToIndices.TryGetValue(material, out intList))
    {
      intList = CollectionPool<List<int>, int>.Get();
      MaterialAnimationManager._materialToIndices[material] = intList;
    }
    intList.Add(freeIndex);
    return freeIndex;
  }

  public static int CreateFloatAnimation(
    Material material,
    string propertyName,
    float startValue,
    float targetValue,
    float duration,
    Action onComplete = null)
  {
    MaterialAnimationManager.StopAnimation(material, propertyName);
    int freeIndex = MaterialAnimationManager.GetFreeIndex();
    MaterialAnimationManager._materials[freeIndex] = material;
    MaterialAnimationManager._propertyNames[freeIndex] = propertyName;
    MaterialAnimationManager._animationTypes[freeIndex] = MatAnimationType.Float;
    MaterialAnimationManager._startValues[freeIndex] = new Vector4(startValue, 0.0f, 0.0f, 0.0f);
    MaterialAnimationManager._endValues[freeIndex] = new Vector4(targetValue, 0.0f, 0.0f, 0.0f);
    MaterialAnimationManager._durations[freeIndex] = duration;
    MaterialAnimationManager._elapsedTimes[freeIndex] = 0.0f;
    MaterialAnimationManager._onCompleteCallbacks[freeIndex] = onComplete;
    MaterialAnimationManager._activeIndices.Add(freeIndex);
    List<int> intList;
    if (!MaterialAnimationManager._materialToIndices.TryGetValue(material, out intList))
    {
      intList = CollectionPool<List<int>, int>.Get();
      MaterialAnimationManager._materialToIndices[material] = intList;
    }
    intList.Add(freeIndex);
    return freeIndex;
  }

  public static int CreateFloatAnimationWithCustomKey(
    Material material,
    string actualPropertyName,
    string keyPropertyName,
    float startValue,
    float targetValue,
    float duration,
    Action onComplete = null)
  {
    int freeIndex = MaterialAnimationManager.GetFreeIndex();
    MaterialAnimationManager._materials[freeIndex] = material;
    MaterialAnimationManager._propertyNames[freeIndex] = keyPropertyName;
    MaterialAnimationManager._animationTypes[freeIndex] = MatAnimationType.Float;
    MaterialAnimationManager._startValues[freeIndex] = new Vector4(startValue, 0.0f, 0.0f, 0.0f);
    MaterialAnimationManager._endValues[freeIndex] = new Vector4(targetValue, 0.0f, 0.0f, 0.0f);
    MaterialAnimationManager._durations[freeIndex] = duration;
    MaterialAnimationManager._elapsedTimes[freeIndex] = 0.0f;
    MaterialAnimationManager._onCompleteCallbacks[freeIndex] = onComplete;
    MaterialAnimationManager._endValues[freeIndex] = new Vector4(targetValue, (float) Shader.PropertyToID(actualPropertyName), 0.0f, 0.0f);
    MaterialAnimationManager._activeIndices.Add(freeIndex);
    List<int> intList;
    if (!MaterialAnimationManager._materialToIndices.TryGetValue(material, out intList))
    {
      intList = CollectionPool<List<int>, int>.Get();
      MaterialAnimationManager._materialToIndices[material] = intList;
    }
    intList.Add(freeIndex);
    return freeIndex;
  }

  public static void StopAnimation(Material material, string propertyName)
  {
    for (int index = MaterialAnimationManager._activeIndices.Count - 1; index >= 0; --index)
    {
      int activeIndex = MaterialAnimationManager._activeIndices[index];
      if ((UnityEngine.Object) MaterialAnimationManager._materials[activeIndex] == (UnityEngine.Object) material && MaterialAnimationManager._propertyNames[activeIndex] == propertyName)
        MaterialAnimationManager.RemoveAnimationAt(index, activeIndex);
    }
  }

  public static void StopAnimations(Material material)
  {
    List<int> intList;
    if (!MaterialAnimationManager._materialToIndices.TryGetValue(material, out intList))
      return;
    for (int index = intList.Count - 1; index >= 0; --index)
    {
      int dataIndex = intList[index];
      int activeIndex = MaterialAnimationManager._activeIndices.IndexOf(dataIndex);
      if (activeIndex >= 0)
        MaterialAnimationManager.RemoveAnimationAt(activeIndex, dataIndex);
    }
    List<int> toRelease;
    if (!MaterialAnimationManager._materialToIndices.TryGetValue(material, out toRelease))
      return;
    toRelease.Clear();
    CollectionPool<List<int>, int>.Release(toRelease);
    MaterialAnimationManager._materialToIndices.Remove(material);
  }

  public static void StopAnimationsBatch(IList<Material> materials)
  {
    List<int> pooledList = MaterialAnimationManager.GetPooledList();
    foreach (Material material in (IEnumerable<Material>) materials)
    {
      List<int> collection;
      if (MaterialAnimationManager._materialToIndices.TryGetValue(material, out collection))
        pooledList.AddRange((IEnumerable<int>) collection);
    }
    pooledList.Sort((Comparison<int>) ((a, b) => b.CompareTo(a)));
    foreach (int dataIndex in pooledList)
    {
      int activeIndex = MaterialAnimationManager._activeIndices.IndexOf(dataIndex);
      if (activeIndex >= 0)
        MaterialAnimationManager.RemoveAnimationAt(activeIndex, dataIndex);
    }
    MaterialAnimationManager.ReturnToPool(pooledList);
  }

  public static void UpdateAnimations(float deltaTime)
  {
    for (int index = MaterialAnimationManager._activeIndices.Count - 1; index >= 0; --index)
    {
      int activeIndex = MaterialAnimationManager._activeIndices[index];
      if ((UnityEngine.Object) MaterialAnimationManager._materials[activeIndex] == (UnityEngine.Object) null)
      {
        MaterialAnimationManager.RemoveAnimationAt(index, activeIndex);
      }
      else
      {
        MaterialAnimationManager._elapsedTimes[activeIndex] += deltaTime;
        float t = Mathf.Clamp01(MaterialAnimationManager._elapsedTimes[activeIndex] / MaterialAnimationManager._durations[activeIndex]);
        bool flag = (double) t >= 1.0;
        switch (MaterialAnimationManager._animationTypes[activeIndex])
        {
          case MatAnimationType.Color:
            Color color;
            if (flag)
            {
              Vector4 endValue = MaterialAnimationManager._endValues[activeIndex];
              color = new Color(endValue.x, endValue.y, endValue.z, endValue.w);
            }
            else
            {
              Vector4 vector4 = Vector4.Lerp(MaterialAnimationManager._startValues[activeIndex], MaterialAnimationManager._endValues[activeIndex], t);
              color = new Color(vector4.x, vector4.y, vector4.z, vector4.w);
            }
            MaterialAnimationManager._materials[activeIndex].SetColor(MaterialAnimationManager._propertyNames[activeIndex], color);
            break;
          case MatAnimationType.Float:
            float num = !flag ? Mathf.Lerp(MaterialAnimationManager._startValues[activeIndex].x, MaterialAnimationManager._endValues[activeIndex].x, t) : MaterialAnimationManager._endValues[activeIndex].x;
            int y = (int) MaterialAnimationManager._endValues[activeIndex].y;
            if (y != 0)
            {
              MaterialAnimationManager._materials[activeIndex].SetFloat(y, num);
              break;
            }
            MaterialAnimationManager._materials[activeIndex].SetFloat(MaterialAnimationManager._propertyNames[activeIndex], num);
            break;
        }
        if (flag)
        {
          Action completeCallback = MaterialAnimationManager._onCompleteCallbacks[activeIndex];
          if (completeCallback != null)
            completeCallback();
          MaterialAnimationManager.RemoveAnimationAt(index, activeIndex);
        }
      }
    }
  }

  public static void ClearAllAnimations()
  {
    MaterialAnimationManager._activeIndices.Clear();
    MaterialAnimationManager._freeIndices.Clear();
    foreach (KeyValuePair<Material, List<int>> materialToIndex in MaterialAnimationManager._materialToIndices)
      CollectionPool<List<int>, int>.Release(materialToIndex.Value);
    MaterialAnimationManager._materialToIndices.Clear();
    for (int index = 0; index < MaterialAnimationManager._materials.Count; ++index)
    {
      MaterialAnimationManager._materials[index] = (Material) null;
      MaterialAnimationManager._onCompleteCallbacks[index] = (Action) null;
      MaterialAnimationManager._freeIndices.Push(index);
    }
  }

  private static int GetPropertyId(string propertyName)
  {
    int count;
    if (!MaterialAnimationManager._propertyNameToId.TryGetValue(propertyName, out count))
    {
      count = MaterialAnimationManager._propertyIdToName.Count;
      MaterialAnimationManager._propertyNameToId[propertyName] = count;
      MaterialAnimationManager._propertyIdToName.Add(propertyName);
    }
    return count;
  }

  private static int GetFreeIndex()
  {
    if (MaterialAnimationManager._freeIndices.Count > 0)
      return MaterialAnimationManager._freeIndices.Pop();
    int count = MaterialAnimationManager._materials.Count;
    MaterialAnimationManager._materials.Add((Material) null);
    MaterialAnimationManager._propertyNames.Add((string) null);
    MaterialAnimationManager._animationTypes.Add(MatAnimationType.Color);
    MaterialAnimationManager._startValues.Add(Vector4.zero);
    MaterialAnimationManager._endValues.Add(Vector4.zero);
    MaterialAnimationManager._durations.Add(0.0f);
    MaterialAnimationManager._elapsedTimes.Add(0.0f);
    MaterialAnimationManager._onCompleteCallbacks.Add((Action) null);
    return count;
  }

  private static void RemoveAnimationAt(int activeIndex, int dataIndex)
  {
    MaterialAnimationManager._activeIndices.RemoveAt(activeIndex);
    Material material = MaterialAnimationManager._materials[dataIndex];
    List<int> toRelease;
    if ((UnityEngine.Object) material != (UnityEngine.Object) null && MaterialAnimationManager._materialToIndices.TryGetValue(material, out toRelease))
    {
      toRelease.Remove(dataIndex);
      if (toRelease.Count == 0)
      {
        MaterialAnimationManager._materialToIndices.Remove(material);
        CollectionPool<List<int>, int>.Release(toRelease);
      }
    }
    MaterialAnimationManager._materials[dataIndex] = (Material) null;
    MaterialAnimationManager._propertyNames[dataIndex] = string.Empty;
    MaterialAnimationManager._onCompleteCallbacks[dataIndex] = (Action) null;
    MaterialAnimationManager._freeIndices.Push(dataIndex);
  }

  private static List<int> GetPooledList()
  {
    if (MaterialAnimationManager._listPool.Count <= 0)
      return new List<int>();
    List<int> pooledList = MaterialAnimationManager._listPool.Dequeue();
    pooledList.Clear();
    return pooledList;
  }

  private static void ReturnToPool(List<int> list)
  {
    if (list.Count >= 100)
      return;
    MaterialAnimationManager._listPool.Enqueue(list);
  }
}
