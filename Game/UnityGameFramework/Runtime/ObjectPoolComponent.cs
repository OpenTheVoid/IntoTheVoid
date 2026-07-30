// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.ObjectPoolComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.ObjectPool;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

[DisallowMultipleComponent]
[AddComponentMenu("Game Framework/Object Pool")]
public sealed class ObjectPoolComponent : GameFrameworkComponent
{
  private IObjectPoolManager m_ObjectPoolManager;

  public int Count => this.m_ObjectPoolManager.Count;

  protected override void Awake()
  {
    base.Awake();
    this.m_ObjectPoolManager = GameFrameworkEntry.GetModule<IObjectPoolManager>();
    if (this.m_ObjectPoolManager != null)
      return;
    Log.Fatal("Object pool manager is invalid.");
  }

  private void Start()
  {
  }

  public bool HasObjectPool<T>() where T : ObjectBase
  {
    return this.m_ObjectPoolManager.HasObjectPool<T>();
  }

  public bool HasObjectPool(System.Type objectType)
  {
    return this.m_ObjectPoolManager.HasObjectPool(objectType);
  }

  public bool HasObjectPool<T>(string name) where T : ObjectBase
  {
    return this.m_ObjectPoolManager.HasObjectPool<T>(name);
  }

  public bool HasObjectPool(System.Type objectType, string name)
  {
    return this.m_ObjectPoolManager.HasObjectPool(objectType, name);
  }

  public bool HasObjectPool(Predicate<ObjectPoolBase> condition)
  {
    return this.m_ObjectPoolManager.HasObjectPool(condition);
  }

  public IObjectPool<T> GetObjectPool<T>() where T : ObjectBase
  {
    return this.m_ObjectPoolManager.GetObjectPool<T>();
  }

  public ObjectPoolBase GetObjectPool(System.Type objectType)
  {
    return this.m_ObjectPoolManager.GetObjectPool(objectType);
  }

  public IObjectPool<T> GetObjectPool<T>(string name) where T : ObjectBase
  {
    return this.m_ObjectPoolManager.GetObjectPool<T>(name);
  }

  public ObjectPoolBase GetObjectPool(System.Type objectType, string name)
  {
    return this.m_ObjectPoolManager.GetObjectPool(objectType, name);
  }

  public ObjectPoolBase GetObjectPool(Predicate<ObjectPoolBase> condition)
  {
    return this.m_ObjectPoolManager.GetObjectPool(condition);
  }

  public ObjectPoolBase[] GetObjectPools(Predicate<ObjectPoolBase> condition)
  {
    return this.m_ObjectPoolManager.GetObjectPools(condition);
  }

  public void GetObjectPools(Predicate<ObjectPoolBase> condition, List<ObjectPoolBase> results)
  {
    this.m_ObjectPoolManager.GetObjectPools(condition, results);
  }

  public ObjectPoolBase[] GetAllObjectPools() => this.m_ObjectPoolManager.GetAllObjectPools();

  public void GetAllObjectPools(List<ObjectPoolBase> results)
  {
    this.m_ObjectPoolManager.GetAllObjectPools(results);
  }

  public ObjectPoolBase[] GetAllObjectPools(bool sort)
  {
    return this.m_ObjectPoolManager.GetAllObjectPools(sort);
  }

  public void GetAllObjectPools(bool sort, List<ObjectPoolBase> results)
  {
    this.m_ObjectPoolManager.GetAllObjectPools(sort, results);
  }

  public IObjectPool<T> CreateSingleSpawnObjectPool<T>() where T : ObjectBase
  {
    return this.m_ObjectPoolManager.CreateSingleSpawnObjectPool<T>();
  }

  public ObjectPoolBase CreateSingleSpawnObjectPool(System.Type objectType)
  {
    return this.m_ObjectPoolManager.CreateSingleSpawnObjectPool(objectType);
  }

  public IObjectPool<T> CreateSingleSpawnObjectPool<T>(string name) where T : ObjectBase
  {
    return this.m_ObjectPoolManager.CreateSingleSpawnObjectPool<T>(name);
  }

  public ObjectPoolBase CreateSingleSpawnObjectPool(System.Type objectType, string name)
  {
    return this.m_ObjectPoolManager.CreateSingleSpawnObjectPool(objectType, name);
  }

  public IObjectPool<T> CreateSingleSpawnObjectPool<T>(int capacity) where T : ObjectBase
  {
    return this.m_ObjectPoolManager.CreateSingleSpawnObjectPool<T>(capacity);
  }

  public ObjectPoolBase CreateSingleSpawnObjectPool(System.Type objectType, int capacity)
  {
    return this.m_ObjectPoolManager.CreateSingleSpawnObjectPool(objectType, capacity);
  }

  public IObjectPool<T> CreateSingleSpawnObjectPool<T>(float expireTime) where T : ObjectBase
  {
    return this.m_ObjectPoolManager.CreateSingleSpawnObjectPool<T>(expireTime);
  }

  public ObjectPoolBase CreateSingleSpawnObjectPool(System.Type objectType, float expireTime)
  {
    return this.m_ObjectPoolManager.CreateSingleSpawnObjectPool(objectType, expireTime);
  }

  public IObjectPool<T> CreateSingleSpawnObjectPool<T>(string name, int capacity) where T : ObjectBase
  {
    return this.m_ObjectPoolManager.CreateSingleSpawnObjectPool<T>(name, capacity);
  }

  public ObjectPoolBase CreateSingleSpawnObjectPool(System.Type objectType, string name, int capacity)
  {
    return this.m_ObjectPoolManager.CreateSingleSpawnObjectPool(objectType, name, capacity);
  }

  public IObjectPool<T> CreateSingleSpawnObjectPool<T>(string name, float expireTime) where T : ObjectBase
  {
    return this.m_ObjectPoolManager.CreateSingleSpawnObjectPool<T>(name, expireTime);
  }

  public ObjectPoolBase CreateSingleSpawnObjectPool(System.Type objectType, string name, float expireTime)
  {
    return this.m_ObjectPoolManager.CreateSingleSpawnObjectPool(objectType, name, expireTime);
  }

  public IObjectPool<T> CreateSingleSpawnObjectPool<T>(int capacity, float expireTime) where T : ObjectBase
  {
    return this.m_ObjectPoolManager.CreateSingleSpawnObjectPool<T>(capacity, expireTime);
  }

  public ObjectPoolBase CreateSingleSpawnObjectPool(
    System.Type objectType,
    int capacity,
    float expireTime)
  {
    return this.m_ObjectPoolManager.CreateSingleSpawnObjectPool(objectType, capacity, expireTime);
  }

  public IObjectPool<T> CreateSingleSpawnObjectPool<T>(int capacity, int priority) where T : ObjectBase
  {
    return this.m_ObjectPoolManager.CreateSingleSpawnObjectPool<T>(capacity, priority);
  }

  public ObjectPoolBase CreateSingleSpawnObjectPool(System.Type objectType, int capacity, int priority)
  {
    return this.m_ObjectPoolManager.CreateSingleSpawnObjectPool(objectType, capacity, priority);
  }

  public IObjectPool<T> CreateSingleSpawnObjectPool<T>(float expireTime, int priority) where T : ObjectBase
  {
    return this.m_ObjectPoolManager.CreateSingleSpawnObjectPool<T>(expireTime, priority);
  }

  public ObjectPoolBase CreateSingleSpawnObjectPool(
    System.Type objectType,
    float expireTime,
    int priority)
  {
    return this.m_ObjectPoolManager.CreateSingleSpawnObjectPool(objectType, expireTime, priority);
  }

  public IObjectPool<T> CreateSingleSpawnObjectPool<T>(string name, int capacity, float expireTime) where T : ObjectBase
  {
    return this.m_ObjectPoolManager.CreateSingleSpawnObjectPool<T>(name, capacity, expireTime);
  }

  public ObjectPoolBase CreateSingleSpawnObjectPool(
    System.Type objectType,
    string name,
    int capacity,
    float expireTime)
  {
    return this.m_ObjectPoolManager.CreateSingleSpawnObjectPool(objectType, name, capacity, expireTime);
  }

  public IObjectPool<T> CreateSingleSpawnObjectPool<T>(string name, int capacity, int priority) where T : ObjectBase
  {
    return this.m_ObjectPoolManager.CreateSingleSpawnObjectPool<T>(name, capacity, priority);
  }

  public ObjectPoolBase CreateSingleSpawnObjectPool(
    System.Type objectType,
    string name,
    int capacity,
    int priority)
  {
    return this.m_ObjectPoolManager.CreateSingleSpawnObjectPool(objectType, name, capacity, priority);
  }

  public IObjectPool<T> CreateSingleSpawnObjectPool<T>(string name, float expireTime, int priority) where T : ObjectBase
  {
    return this.m_ObjectPoolManager.CreateSingleSpawnObjectPool<T>(name, expireTime, priority);
  }

  public ObjectPoolBase CreateSingleSpawnObjectPool(
    System.Type objectType,
    string name,
    float expireTime,
    int priority)
  {
    return this.m_ObjectPoolManager.CreateSingleSpawnObjectPool(objectType, name, expireTime, priority);
  }

  public IObjectPool<T> CreateSingleSpawnObjectPool<T>(
    int capacity,
    float expireTime,
    int priority)
    where T : ObjectBase
  {
    return this.m_ObjectPoolManager.CreateSingleSpawnObjectPool<T>(capacity, expireTime, priority);
  }

  public ObjectPoolBase CreateSingleSpawnObjectPool(
    System.Type objectType,
    int capacity,
    float expireTime,
    int priority)
  {
    return this.m_ObjectPoolManager.CreateSingleSpawnObjectPool(objectType, capacity, expireTime, priority);
  }

  public IObjectPool<T> CreateSingleSpawnObjectPool<T>(
    string name,
    int capacity,
    float expireTime,
    int priority)
    where T : ObjectBase
  {
    return this.m_ObjectPoolManager.CreateSingleSpawnObjectPool<T>(name, capacity, expireTime, priority);
  }

  public ObjectPoolBase CreateSingleSpawnObjectPool(
    System.Type objectType,
    string name,
    int capacity,
    float expireTime,
    int priority)
  {
    return this.m_ObjectPoolManager.CreateSingleSpawnObjectPool(objectType, name, capacity, expireTime, priority);
  }

  public IObjectPool<T> CreateSingleSpawnObjectPool<T>(
    string name,
    float autoReleaseInterval,
    int capacity,
    float expireTime,
    int priority)
    where T : ObjectBase
  {
    return this.m_ObjectPoolManager.CreateSingleSpawnObjectPool<T>(name, autoReleaseInterval, capacity, expireTime, priority);
  }

  public ObjectPoolBase CreateSingleSpawnObjectPool(
    System.Type objectType,
    string name,
    float autoReleaseInterval,
    int capacity,
    float expireTime,
    int priority)
  {
    return this.m_ObjectPoolManager.CreateSingleSpawnObjectPool(objectType, name, autoReleaseInterval, capacity, expireTime, priority);
  }

  public IObjectPool<T> CreateMultiSpawnObjectPool<T>() where T : ObjectBase
  {
    return this.m_ObjectPoolManager.CreateMultiSpawnObjectPool<T>();
  }

  public ObjectPoolBase CreateMultiSpawnObjectPool(System.Type objectType)
  {
    return this.m_ObjectPoolManager.CreateMultiSpawnObjectPool(objectType);
  }

  public IObjectPool<T> CreateMultiSpawnObjectPool<T>(string name) where T : ObjectBase
  {
    return this.m_ObjectPoolManager.CreateMultiSpawnObjectPool<T>(name);
  }

  public ObjectPoolBase CreateMultiSpawnObjectPool(System.Type objectType, string name)
  {
    return this.m_ObjectPoolManager.CreateMultiSpawnObjectPool(objectType, name);
  }

  public IObjectPool<T> CreateMultiSpawnObjectPool<T>(int capacity) where T : ObjectBase
  {
    return this.m_ObjectPoolManager.CreateMultiSpawnObjectPool<T>(capacity);
  }

  public ObjectPoolBase CreateMultiSpawnObjectPool(System.Type objectType, int capacity)
  {
    return this.m_ObjectPoolManager.CreateMultiSpawnObjectPool(objectType, capacity);
  }

  public IObjectPool<T> CreateMultiSpawnObjectPool<T>(float expireTime) where T : ObjectBase
  {
    return this.m_ObjectPoolManager.CreateMultiSpawnObjectPool<T>(expireTime);
  }

  public ObjectPoolBase CreateMultiSpawnObjectPool(System.Type objectType, float expireTime)
  {
    return this.m_ObjectPoolManager.CreateMultiSpawnObjectPool(objectType, expireTime);
  }

  public IObjectPool<T> CreateMultiSpawnObjectPool<T>(string name, int capacity) where T : ObjectBase
  {
    return this.m_ObjectPoolManager.CreateMultiSpawnObjectPool<T>(name, capacity);
  }

  public ObjectPoolBase CreateMultiSpawnObjectPool(System.Type objectType, string name, int capacity)
  {
    return this.m_ObjectPoolManager.CreateMultiSpawnObjectPool(objectType, name, capacity);
  }

  public IObjectPool<T> CreateMultiSpawnObjectPool<T>(string name, float expireTime) where T : ObjectBase
  {
    return this.m_ObjectPoolManager.CreateMultiSpawnObjectPool<T>(name, expireTime);
  }

  public ObjectPoolBase CreateMultiSpawnObjectPool(System.Type objectType, string name, float expireTime)
  {
    return this.m_ObjectPoolManager.CreateMultiSpawnObjectPool(objectType, name, expireTime);
  }

  public IObjectPool<T> CreateMultiSpawnObjectPool<T>(int capacity, float expireTime) where T : ObjectBase
  {
    return this.m_ObjectPoolManager.CreateMultiSpawnObjectPool<T>(capacity, expireTime);
  }

  public ObjectPoolBase CreateMultiSpawnObjectPool(System.Type objectType, int capacity, float expireTime)
  {
    return this.m_ObjectPoolManager.CreateMultiSpawnObjectPool(objectType, capacity, expireTime);
  }

  public IObjectPool<T> CreateMultiSpawnObjectPool<T>(int capacity, int priority) where T : ObjectBase
  {
    return this.m_ObjectPoolManager.CreateMultiSpawnObjectPool<T>(capacity, priority);
  }

  public ObjectPoolBase CreateMultiSpawnObjectPool(System.Type objectType, int capacity, int priority)
  {
    return this.m_ObjectPoolManager.CreateMultiSpawnObjectPool(objectType, capacity, priority);
  }

  public IObjectPool<T> CreateMultiSpawnObjectPool<T>(float expireTime, int priority) where T : ObjectBase
  {
    return this.m_ObjectPoolManager.CreateMultiSpawnObjectPool<T>(expireTime, priority);
  }

  public ObjectPoolBase CreateMultiSpawnObjectPool(System.Type objectType, float expireTime, int priority)
  {
    return this.m_ObjectPoolManager.CreateMultiSpawnObjectPool(objectType, expireTime, priority);
  }

  public IObjectPool<T> CreateMultiSpawnObjectPool<T>(string name, int capacity, float expireTime) where T : ObjectBase
  {
    return this.m_ObjectPoolManager.CreateMultiSpawnObjectPool<T>(name, capacity, expireTime);
  }

  public ObjectPoolBase CreateMultiSpawnObjectPool(
    System.Type objectType,
    string name,
    int capacity,
    float expireTime)
  {
    return this.m_ObjectPoolManager.CreateMultiSpawnObjectPool(objectType, name, capacity, expireTime);
  }

  public IObjectPool<T> CreateMultiSpawnObjectPool<T>(string name, int capacity, int priority) where T : ObjectBase
  {
    return this.m_ObjectPoolManager.CreateMultiSpawnObjectPool<T>(name, capacity, priority);
  }

  public ObjectPoolBase CreateMultiSpawnObjectPool(
    System.Type objectType,
    string name,
    int capacity,
    int priority)
  {
    return this.m_ObjectPoolManager.CreateMultiSpawnObjectPool(objectType, name, capacity, priority);
  }

  public IObjectPool<T> CreateMultiSpawnObjectPool<T>(string name, float expireTime, int priority) where T : ObjectBase
  {
    return this.m_ObjectPoolManager.CreateMultiSpawnObjectPool<T>(name, expireTime, priority);
  }

  public ObjectPoolBase CreateMultiSpawnObjectPool(
    System.Type objectType,
    string name,
    float expireTime,
    int priority)
  {
    return this.m_ObjectPoolManager.CreateMultiSpawnObjectPool(objectType, name, expireTime, priority);
  }

  public IObjectPool<T> CreateMultiSpawnObjectPool<T>(int capacity, float expireTime, int priority) where T : ObjectBase
  {
    return this.m_ObjectPoolManager.CreateMultiSpawnObjectPool<T>(capacity, expireTime, priority);
  }

  public ObjectPoolBase CreateMultiSpawnObjectPool(
    System.Type objectType,
    int capacity,
    float expireTime,
    int priority)
  {
    return this.m_ObjectPoolManager.CreateMultiSpawnObjectPool(objectType, capacity, expireTime, priority);
  }

  public IObjectPool<T> CreateMultiSpawnObjectPool<T>(
    string name,
    int capacity,
    float expireTime,
    int priority)
    where T : ObjectBase
  {
    return this.m_ObjectPoolManager.CreateMultiSpawnObjectPool<T>(name, capacity, expireTime, priority);
  }

  public ObjectPoolBase CreateMultiSpawnObjectPool(
    System.Type objectType,
    string name,
    int capacity,
    float expireTime,
    int priority)
  {
    return this.m_ObjectPoolManager.CreateMultiSpawnObjectPool(objectType, name, capacity, expireTime, priority);
  }

  public IObjectPool<T> CreateMultiSpawnObjectPool<T>(
    string name,
    float autoReleaseInterval,
    int capacity,
    float expireTime,
    int priority)
    where T : ObjectBase
  {
    return this.m_ObjectPoolManager.CreateMultiSpawnObjectPool<T>(name, autoReleaseInterval, capacity, expireTime, priority);
  }

  public ObjectPoolBase CreateMultiSpawnObjectPool(
    System.Type objectType,
    string name,
    float autoReleaseInterval,
    int capacity,
    float expireTime,
    int priority)
  {
    return this.m_ObjectPoolManager.CreateMultiSpawnObjectPool(objectType, name, autoReleaseInterval, capacity, expireTime, priority);
  }

  public bool DestroyObjectPool<T>() where T : ObjectBase
  {
    return this.m_ObjectPoolManager.DestroyObjectPool<T>();
  }

  public bool DestroyObjectPool(System.Type objectType)
  {
    return this.m_ObjectPoolManager.DestroyObjectPool(objectType);
  }

  public bool DestroyObjectPool<T>(string name) where T : ObjectBase
  {
    return this.m_ObjectPoolManager.DestroyObjectPool<T>(name);
  }

  public bool DestroyObjectPool(System.Type objectType, string name)
  {
    return this.m_ObjectPoolManager.DestroyObjectPool(objectType, name);
  }

  public bool DestroyObjectPool<T>(IObjectPool<T> objectPool) where T : ObjectBase
  {
    return this.m_ObjectPoolManager.DestroyObjectPool<T>(objectPool);
  }

  public bool DestroyObjectPool(ObjectPoolBase objectPool)
  {
    return this.m_ObjectPoolManager.DestroyObjectPool(objectPool);
  }

  public void Release() => this.m_ObjectPoolManager.Release();

  public void ReleaseAllUnused() => this.m_ObjectPoolManager.ReleaseAllUnused();
}
