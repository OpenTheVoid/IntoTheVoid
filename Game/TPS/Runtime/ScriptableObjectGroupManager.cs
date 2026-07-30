// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ScriptableObjectGroupManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class ScriptableObjectGroupManager : Singleton<ScriptableObjectGroupManager>
{
  private readonly Dictionary<string, object> _groups = new Dictionary<string, object>();

  private void Update()
  {
    foreach (object obj in this._groups.Values)
    {
      if (obj is IUpdatable updatable)
        updatable.Update();
    }
  }

  public ScriptableObjectGroup<TKey, TValue> RegisterGroup<TKey, TValue>(
    string groupName,
    ScriptableObjectGroup<TKey, TValue>.LoadDataSync loadDataSyncDelegate)
    where TValue : ScriptableObject
  {
    if (this._groups.ContainsKey(groupName))
    {
      Debug.LogWarning((object) $"Group '{groupName}' already exists, returning existing instance.");
      return this._groups[groupName] as ScriptableObjectGroup<TKey, TValue>;
    }
    ScriptableObjectGroup<TKey, TValue> scriptableObjectGroup = new ScriptableObjectGroup<TKey, TValue>();
    scriptableObjectGroup.Init(loadDataSyncDelegate);
    this._groups[groupName] = (object) scriptableObjectGroup;
    return scriptableObjectGroup;
  }

  public ScriptableObjectGroup<TKey, TValue> GetGroup<TKey, TValue>(string groupName) where TValue : ScriptableObject
  {
    object obj;
    if (this._groups.TryGetValue(groupName, out obj))
    {
      if (obj is ScriptableObjectGroup<TKey, TValue> group)
        return group;
      Debug.LogError((object) $"Group '{groupName}' exists but is of wrong type. Expected {typeof (ScriptableObjectGroup<TKey, TValue>)}, got {obj.GetType()}");
    }
    return (ScriptableObjectGroup<TKey, TValue>) null;
  }

  public bool UnloadGroup(string groupName)
  {
    object obj;
    if (!this._groups.TryGetValue(groupName, out obj))
      return false;
    if (obj is IUnloadable unloadable)
      unloadable.Unload();
    this._groups.Remove(groupName);
    return true;
  }

  public void UnloadAllGroups()
  {
    foreach (object obj in this._groups.Values)
    {
      if (obj is IUnloadable unloadable)
        unloadable.Unload();
    }
    this._groups.Clear();
  }

  private void OnDestroy() => this.UnloadAllGroups();
}
