// Decompiled with JetBrains decompiler
// Type: PixelCrushers.SpawnedObjectManager
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace PixelCrushers;

[AddComponentMenu("")]
public class SpawnedObjectManager : Saver
{
  [Tooltip("Prefabs for all spawnable objects. If your spawnable object isn't in this list, Spawned Object Manager won't be able to respawn it when restoring a scene.")]
  [SerializeField]
  private List<SpawnedObject> m_spawnedObjectPrefabs = new List<SpawnedObject>();
  [SerializeField]
  private List<SpawnedObject> m_spawnedObjects = new List<SpawnedObject>();
  [Tooltip("When restoring this Spawned Object Manager, tell respawned objects to restore their saved data also.")]
  private bool m_applySaveDataToSpawnedObjectsOnRestore;
  private static SpawnedObjectManager m_instance;

  public List<SpawnedObject> spawnedObjectPrefabs
  {
    get => this.m_spawnedObjectPrefabs;
    set => this.m_spawnedObjectPrefabs = value;
  }

  public List<SpawnedObject> spawnedObjects
  {
    get => this.m_spawnedObjects;
    set => this.m_spawnedObjects = value;
  }

  public bool applySaveDataToSpawnedObjectsOnRestore
  {
    get => this.m_applySaveDataToSpawnedObjectsOnRestore;
    set => this.m_applySaveDataToSpawnedObjectsOnRestore = value;
  }

  public override string key
  {
    get
    {
      string key = base.key;
      return !string.Equals(key, this.name) ? key : $"{this.name} Scene {SaveSystem.currentSceneIndex.ToString()}";
    }
    set => base.key = value;
  }

  public override void Reset()
  {
    base.Reset();
    this.saveAcrossSceneChanges = true;
  }

  public override void Awake()
  {
    base.Awake();
    SpawnedObjectManager.m_instance = this;
  }

  public override string RecordData()
  {
    SpawnedObjectManager.SpawnedObjectDataList data = new SpawnedObjectManager.SpawnedObjectDataList();
    for (int index = 0; index < this.m_spawnedObjects.Count; ++index)
    {
      SpawnedObject spawnedObject = this.m_spawnedObjects[index];
      if (!((UnityEngine.Object) spawnedObject == (UnityEngine.Object) null))
        data.list.Add(new SpawnedObjectManager.SpawnedObjectData(spawnedObject.name.Replace("(Clone)", string.Empty), spawnedObject.transform.position, spawnedObject.transform.rotation));
    }
    return SaveSystem.Serialize((object) data);
  }

  public override void ApplyData(string data)
  {
    if (string.IsNullOrEmpty(data))
      return;
    SpawnedObjectManager.SpawnedObjectDataList spawnedObjectDataList = SaveSystem.Deserialize<SpawnedObjectManager.SpawnedObjectDataList>(data);
    if (spawnedObjectDataList == null || spawnedObjectDataList.list == null)
      return;
    this.m_spawnedObjects.Clear();
    for (int index = 0; index < spawnedObjectDataList.list.Count; ++index)
    {
      SpawnedObjectManager.SpawnedObjectData spawnedObjectData = spawnedObjectDataList.list[index];
      if (spawnedObjectData != null)
      {
        SpawnedObject spawnedObjectPrefab = this.GetSpawnedObjectPrefab(spawnedObjectData.prefabName);
        if (!((UnityEngine.Object) spawnedObjectPrefab == (UnityEngine.Object) null))
          UnityEngine.Object.Instantiate<SpawnedObject>(spawnedObjectPrefab, spawnedObjectData.position, spawnedObjectData.rotation);
      }
    }
    if (!this.m_applySaveDataToSpawnedObjectsOnRestore)
      return;
    if (SaveSystem.framesToWaitBeforeApplyData == 0)
      this.ApplyDataToRespawnedObjects();
    else
      this.StartCoroutine(this.ApplyDataToRespawnedObjectsAfterFrames(SaveSystem.framesToWaitBeforeApplyData));
  }

  protected void ApplyDataToRespawnedObjects()
  {
    for (int index = 0; index < this.m_spawnedObjects.Count; ++index)
    {
      foreach (Saver componentsInChild in this.m_spawnedObjects[index].GetComponentsInChildren<Saver>())
        componentsInChild.ApplyData(SaveSystem.currentSavedGameData.GetData(componentsInChild.key));
    }
  }

  protected IEnumerator ApplyDataToRespawnedObjectsAfterFrames(int numFrames)
  {
    for (int i = 0; i < numFrames; ++i)
      yield return (object) null;
    this.ApplyDataToRespawnedObjects();
  }

  protected SpawnedObject GetSpawnedObjectPrefab(string prefabName)
  {
    return this.m_spawnedObjectPrefabs.Find((Predicate<SpawnedObject>) (x => (UnityEngine.Object) x != (UnityEngine.Object) null && string.Equals(x.name, prefabName)));
  }

  public static void AddSpawnedObjectData(SpawnedObject spawnedObject)
  {
    if ((UnityEngine.Object) SpawnedObjectManager.m_instance == (UnityEngine.Object) null || (UnityEngine.Object) spawnedObject == (UnityEngine.Object) null)
      return;
    SpawnedObjectManager.m_instance.m_spawnedObjects.Add(spawnedObject);
  }

  public static void RemoveSpawnedObjectData(SpawnedObject spawnedObject)
  {
    if ((UnityEngine.Object) SpawnedObjectManager.m_instance == (UnityEngine.Object) null || (UnityEngine.Object) spawnedObject == (UnityEngine.Object) null)
      return;
    SpawnedObjectManager.m_instance.m_spawnedObjects.Remove(spawnedObject);
  }

  [Serializable]
  public class SpawnedObjectData
  {
    public string prefabName;
    public Vector3 position;
    public Quaternion rotation;

    public SpawnedObjectData()
    {
    }

    public SpawnedObjectData(string prefabName, Vector3 position, Quaternion rotation)
    {
      this.prefabName = prefabName;
      this.position = position;
      this.rotation = rotation;
    }
  }

  [Serializable]
  public class SpawnedObjectDataList
  {
    public List<SpawnedObjectManager.SpawnedObjectData> list = new List<SpawnedObjectManager.SpawnedObjectData>();
  }
}
