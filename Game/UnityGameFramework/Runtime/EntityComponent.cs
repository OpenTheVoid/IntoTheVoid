// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.EntityComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Entity;
using GameFramework.Event;
using GameFramework.ObjectPool;
using GameFramework.Resource;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

[DisallowMultipleComponent]
[AddComponentMenu("Game Framework/Entity")]
public sealed class EntityComponent : GameFrameworkComponent
{
  private const int DefaultPriority = 0;
  private IEntityManager m_EntityManager;
  private EventComponent m_EventComponent;
  private readonly List<IEntity> m_InternalEntityResults = new List<IEntity>();
  [SerializeField]
  private bool m_EnableShowEntityUpdateEvent;
  [SerializeField]
  private bool m_EnableShowEntityDependencyAssetEvent;
  [SerializeField]
  private Transform m_InstanceRoot;
  [SerializeField]
  private string m_EntityHelperTypeName = "UnityGameFramework.Runtime.DefaultEntityHelper";
  [SerializeField]
  private EntityHelperBase m_CustomEntityHelper;
  [SerializeField]
  private string m_EntityGroupHelperTypeName = "UnityGameFramework.Runtime.DefaultEntityGroupHelper";
  [SerializeField]
  private EntityGroupHelperBase m_CustomEntityGroupHelper;
  [SerializeField]
  private EntityComponent.EntityGroup[] m_EntityGroups;

  public int EntityCount => this.m_EntityManager.EntityCount;

  public int EntityGroupCount => this.m_EntityManager.EntityGroupCount;

  protected override void Awake()
  {
    base.Awake();
    this.m_EntityManager = GameFrameworkEntry.GetModule<IEntityManager>();
    if (this.m_EntityManager == null)
    {
      Log.Fatal("Entity manager is invalid.");
    }
    else
    {
      this.m_EntityManager.ShowEntitySuccess += new EventHandler<GameFramework.Entity.ShowEntitySuccessEventArgs>(this.OnShowEntitySuccess);
      this.m_EntityManager.ShowEntityFailure += new EventHandler<GameFramework.Entity.ShowEntityFailureEventArgs>(this.OnShowEntityFailure);
      if (this.m_EnableShowEntityUpdateEvent)
        this.m_EntityManager.ShowEntityUpdate += new EventHandler<GameFramework.Entity.ShowEntityUpdateEventArgs>(this.OnShowEntityUpdate);
      if (this.m_EnableShowEntityDependencyAssetEvent)
        this.m_EntityManager.ShowEntityDependencyAsset += new EventHandler<GameFramework.Entity.ShowEntityDependencyAssetEventArgs>(this.OnShowEntityDependencyAsset);
      this.m_EntityManager.HideEntityComplete += new EventHandler<GameFramework.Entity.HideEntityCompleteEventArgs>(this.OnHideEntityComplete);
    }
  }

  private void Start()
  {
    BaseComponent component = GameEntry.GetComponent<BaseComponent>();
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
    {
      Log.Fatal("Base component is invalid.");
    }
    else
    {
      this.m_EventComponent = GameEntry.GetComponent<EventComponent>();
      if ((UnityEngine.Object) this.m_EventComponent == (UnityEngine.Object) null)
      {
        Log.Fatal("Event component is invalid.");
      }
      else
      {
        if (component.EditorResourceMode)
          this.m_EntityManager.SetResourceManager(component.EditorResourceHelper);
        else
          this.m_EntityManager.SetResourceManager(GameFrameworkEntry.GetModule<IResourceManager>());
        this.m_EntityManager.SetObjectPoolManager(GameFrameworkEntry.GetModule<IObjectPoolManager>());
        EntityHelperBase helper = Helper.CreateHelper<EntityHelperBase>(this.m_EntityHelperTypeName, this.m_CustomEntityHelper);
        if ((UnityEngine.Object) helper == (UnityEngine.Object) null)
        {
          Log.Error("Can not create entity helper.");
        }
        else
        {
          helper.name = "Entity Helper";
          Transform transform = helper.transform;
          transform.SetParent(this.transform);
          transform.localScale = Vector3.one;
          this.m_EntityManager.SetEntityHelper((IEntityHelper) helper);
          if ((UnityEngine.Object) this.m_InstanceRoot == (UnityEngine.Object) null)
          {
            this.m_InstanceRoot = new GameObject("Entity Instances").transform;
            this.m_InstanceRoot.SetParent(this.gameObject.transform);
            this.m_InstanceRoot.localScale = Vector3.one;
          }
          for (int index = 0; index < this.m_EntityGroups.Length; ++index)
            this.AddEntityGroup(this.m_EntityGroups[index].Name, this.m_EntityGroups[index].InstanceAutoReleaseInterval, this.m_EntityGroups[index].InstanceCapacity, this.m_EntityGroups[index].InstanceExpireTime, this.m_EntityGroups[index].InstancePriority);
        }
      }
    }
  }

  public bool HasEntityGroup(string entityGroupName)
  {
    return this.m_EntityManager.HasEntityGroup(entityGroupName);
  }

  public IEntityGroup GetEntityGroup(string entityGroupName)
  {
    return this.m_EntityManager.GetEntityGroup(entityGroupName);
  }

  public IEntityGroup[] GetAllEntityGroups() => this.m_EntityManager.GetAllEntityGroups();

  public void GetAllEntityGroups(List<IEntityGroup> results)
  {
    this.m_EntityManager.GetAllEntityGroups(results);
  }

  public int RemoveAllEmptyEntityGroups() => this.m_EntityManager.RemoveAllEmptyEntityGroups();

  public bool AddEntityGroup(
    string entityGroupName,
    float instanceAutoReleaseInterval,
    int instanceCapacity,
    float instanceExpireTime,
    int instancePriority)
  {
    if (this.m_EntityManager.HasEntityGroup(entityGroupName))
      return false;
    EntityGroupHelperBase helper = Helper.CreateHelper<EntityGroupHelperBase>(this.m_EntityGroupHelperTypeName, this.m_CustomEntityGroupHelper, this.EntityGroupCount);
    if ((UnityEngine.Object) helper == (UnityEngine.Object) null)
    {
      Log.Error("Can not create entity group helper.");
      return false;
    }
    helper.name = GameFramework.Utility.Text.Format<string>("Entity Group - {0}", entityGroupName);
    Transform transform = helper.transform;
    transform.SetParent(this.m_InstanceRoot);
    transform.localScale = Vector3.one;
    return this.m_EntityManager.AddEntityGroup(entityGroupName, instanceAutoReleaseInterval, instanceCapacity, instanceExpireTime, instancePriority, (IEntityGroupHelper) helper);
  }

  public bool HasEntity(int entityId) => this.m_EntityManager.HasEntity(entityId);

  public bool HasEntity(string entityAssetName) => this.m_EntityManager.HasEntity(entityAssetName);

  public UnityGameFramework.Runtime.Entity GetEntity(int entityId)
  {
    return (UnityGameFramework.Runtime.Entity) this.m_EntityManager.GetEntity(entityId);
  }

  public UnityGameFramework.Runtime.Entity GetEntity(string entityAssetName)
  {
    return (UnityGameFramework.Runtime.Entity) this.m_EntityManager.GetEntity(entityAssetName);
  }

  public UnityGameFramework.Runtime.Entity[] GetEntities(string entityAssetName)
  {
    IEntity[] entities1 = this.m_EntityManager.GetEntities(entityAssetName);
    UnityGameFramework.Runtime.Entity[] entities2 = new UnityGameFramework.Runtime.Entity[entities1.Length];
    for (int index = 0; index < entities1.Length; ++index)
      entities2[index] = (UnityGameFramework.Runtime.Entity) entities1[index];
    return entities2;
  }

  public void GetEntities(string entityAssetName, List<UnityGameFramework.Runtime.Entity> results)
  {
    if (results == null)
    {
      Log.Error("Results is invalid.");
    }
    else
    {
      results.Clear();
      this.m_EntityManager.GetEntities(entityAssetName, this.m_InternalEntityResults);
      foreach (IEntity internalEntityResult in this.m_InternalEntityResults)
        results.Add((UnityGameFramework.Runtime.Entity) internalEntityResult);
    }
  }

  public UnityGameFramework.Runtime.Entity[] GetAllLoadedEntities()
  {
    IEntity[] allLoadedEntities1 = this.m_EntityManager.GetAllLoadedEntities();
    UnityGameFramework.Runtime.Entity[] allLoadedEntities2 = new UnityGameFramework.Runtime.Entity[allLoadedEntities1.Length];
    for (int index = 0; index < allLoadedEntities1.Length; ++index)
      allLoadedEntities2[index] = (UnityGameFramework.Runtime.Entity) allLoadedEntities1[index];
    return allLoadedEntities2;
  }

  public void GetAllLoadedEntities(List<UnityGameFramework.Runtime.Entity> results)
  {
    if (results == null)
    {
      Log.Error("Results is invalid.");
    }
    else
    {
      results.Clear();
      this.m_EntityManager.GetAllLoadedEntities(this.m_InternalEntityResults);
      foreach (IEntity internalEntityResult in this.m_InternalEntityResults)
        results.Add((UnityGameFramework.Runtime.Entity) internalEntityResult);
    }
  }

  public int[] GetAllLoadingEntityIds() => this.m_EntityManager.GetAllLoadingEntityIds();

  public void GetAllLoadingEntityIds(List<int> results)
  {
    this.m_EntityManager.GetAllLoadingEntityIds(results);
  }

  public bool IsLoadingEntity(int entityId) => this.m_EntityManager.IsLoadingEntity(entityId);

  public bool IsValidEntity(UnityGameFramework.Runtime.Entity entity)
  {
    return this.m_EntityManager.IsValidEntity((IEntity) entity);
  }

  public void ShowEntity<T>(int entityId, string entityAssetName, string entityGroupName) where T : EntityLogic
  {
    this.ShowEntity(entityId, typeof (T), entityAssetName, entityGroupName, 0, (object) null);
  }

  public void ShowEntity(
    int entityId,
    System.Type entityLogicType,
    string entityAssetName,
    string entityGroupName)
  {
    this.ShowEntity(entityId, entityLogicType, entityAssetName, entityGroupName, 0, (object) null);
  }

  public void ShowEntity<T>(
    int entityId,
    string entityAssetName,
    string entityGroupName,
    int priority)
    where T : EntityLogic
  {
    this.ShowEntity(entityId, typeof (T), entityAssetName, entityGroupName, priority, (object) null);
  }

  public void ShowEntity(
    int entityId,
    System.Type entityLogicType,
    string entityAssetName,
    string entityGroupName,
    int priority)
  {
    this.ShowEntity(entityId, entityLogicType, entityAssetName, entityGroupName, priority, (object) null);
  }

  public void ShowEntity<T>(
    int entityId,
    string entityAssetName,
    string entityGroupName,
    object userData)
    where T : EntityLogic
  {
    this.ShowEntity(entityId, typeof (T), entityAssetName, entityGroupName, 0, userData);
  }

  public void ShowEntity(
    int entityId,
    System.Type entityLogicType,
    string entityAssetName,
    string entityGroupName,
    object userData)
  {
    this.ShowEntity(entityId, entityLogicType, entityAssetName, entityGroupName, 0, userData);
  }

  public void PreLoadEntity(
    int entityId,
    System.Type entityLogicType,
    string entityAssetName,
    string entityGroupName,
    object userData)
  {
    this.m_EntityManager.PreLoadEntity(entityId, entityAssetName, entityGroupName, 0, (object) ShowEntityInfo.Create(entityLogicType, userData));
  }

  public void ShowEntity<T>(
    int entityId,
    string entityAssetName,
    string entityGroupName,
    int priority,
    object userData)
    where T : EntityLogic
  {
    this.ShowEntity(entityId, typeof (T), entityAssetName, entityGroupName, priority, userData);
  }

  public void ShowEntity(
    int entityId,
    System.Type entityLogicType,
    string entityAssetName,
    string entityGroupName,
    int priority,
    object userData)
  {
    if (entityLogicType == (System.Type) null)
      Log.Error("Entity type is invalid.");
    else
      this.m_EntityManager.ShowEntity(entityId, entityAssetName, entityGroupName, priority, (object) ShowEntityInfo.Create(entityLogicType, userData));
  }

  public void HideEntity(int entityId) => this.m_EntityManager.HideEntity(entityId);

  public void HideEntity(int entityId, object userData)
  {
    this.m_EntityManager.HideEntity(entityId, userData);
  }

  public void HideEntity(UnityGameFramework.Runtime.Entity entity)
  {
    this.m_EntityManager.HideEntity((IEntity) entity);
  }

  public void HideEntity(UnityGameFramework.Runtime.Entity entity, object userData)
  {
    this.m_EntityManager.HideEntity((IEntity) entity, userData);
  }

  public void HideAllLoadedEntities() => this.m_EntityManager.HideAllLoadedEntities();

  public void HideAllLoadedEntities(object userData)
  {
    this.m_EntityManager.HideAllLoadedEntities(userData);
  }

  public void HideAllLoadingEntities() => this.m_EntityManager.HideAllLoadingEntities();

  public UnityGameFramework.Runtime.Entity GetParentEntity(int childEntityId)
  {
    return (UnityGameFramework.Runtime.Entity) this.m_EntityManager.GetParentEntity(childEntityId);
  }

  public UnityGameFramework.Runtime.Entity GetParentEntity(UnityGameFramework.Runtime.Entity childEntity)
  {
    return (UnityGameFramework.Runtime.Entity) this.m_EntityManager.GetParentEntity((IEntity) childEntity);
  }

  public int GetChildEntityCount(int parentEntityId)
  {
    return this.m_EntityManager.GetChildEntityCount(parentEntityId);
  }

  public UnityGameFramework.Runtime.Entity GetChildEntity(int parentEntityId)
  {
    return (UnityGameFramework.Runtime.Entity) this.m_EntityManager.GetChildEntity(parentEntityId);
  }

  public UnityGameFramework.Runtime.Entity GetChildEntity(IEntity parentEntity)
  {
    return (UnityGameFramework.Runtime.Entity) this.m_EntityManager.GetChildEntity(parentEntity);
  }

  public UnityGameFramework.Runtime.Entity[] GetChildEntities(int parentEntityId)
  {
    IEntity[] childEntities1 = this.m_EntityManager.GetChildEntities(parentEntityId);
    UnityGameFramework.Runtime.Entity[] childEntities2 = new UnityGameFramework.Runtime.Entity[childEntities1.Length];
    for (int index = 0; index < childEntities1.Length; ++index)
      childEntities2[index] = (UnityGameFramework.Runtime.Entity) childEntities1[index];
    return childEntities2;
  }

  public void GetChildEntities(int parentEntityId, List<IEntity> results)
  {
    if (results == null)
    {
      Log.Error("Results is invalid.");
    }
    else
    {
      results.Clear();
      this.m_EntityManager.GetChildEntities(parentEntityId, this.m_InternalEntityResults);
      foreach (IEntity internalEntityResult in this.m_InternalEntityResults)
        results.Add(internalEntityResult);
    }
  }

  public UnityGameFramework.Runtime.Entity[] GetChildEntities(UnityGameFramework.Runtime.Entity parentEntity)
  {
    IEntity[] childEntities1 = this.m_EntityManager.GetChildEntities((IEntity) parentEntity);
    UnityGameFramework.Runtime.Entity[] childEntities2 = new UnityGameFramework.Runtime.Entity[childEntities1.Length];
    for (int index = 0; index < childEntities1.Length; ++index)
      childEntities2[index] = (UnityGameFramework.Runtime.Entity) childEntities1[index];
    return childEntities2;
  }

  public void GetChildEntities(IEntity parentEntity, List<IEntity> results)
  {
    if (results == null)
    {
      Log.Error("Results is invalid.");
    }
    else
    {
      results.Clear();
      this.m_EntityManager.GetChildEntities(parentEntity, this.m_InternalEntityResults);
      foreach (IEntity internalEntityResult in this.m_InternalEntityResults)
        results.Add(internalEntityResult);
    }
  }

  public void AttachEntity(int childEntityId, int parentEntityId)
  {
    this.AttachEntity(this.GetEntity(childEntityId), this.GetEntity(parentEntityId), string.Empty, (object) null);
  }

  public void AttachEntity(int childEntityId, UnityGameFramework.Runtime.Entity parentEntity)
  {
    this.AttachEntity(this.GetEntity(childEntityId), parentEntity, string.Empty, (object) null);
  }

  public void AttachEntity(UnityGameFramework.Runtime.Entity childEntity, int parentEntityId)
  {
    this.AttachEntity(childEntity, this.GetEntity(parentEntityId), string.Empty, (object) null);
  }

  public void AttachEntity(UnityGameFramework.Runtime.Entity childEntity, UnityGameFramework.Runtime.Entity parentEntity)
  {
    this.AttachEntity(childEntity, parentEntity, string.Empty, (object) null);
  }

  public void AttachEntity(int childEntityId, int parentEntityId, string parentTransformPath)
  {
    this.AttachEntity(this.GetEntity(childEntityId), this.GetEntity(parentEntityId), parentTransformPath, (object) null);
  }

  public void AttachEntity(int childEntityId, UnityGameFramework.Runtime.Entity parentEntity, string parentTransformPath)
  {
    this.AttachEntity(this.GetEntity(childEntityId), parentEntity, parentTransformPath, (object) null);
  }

  public void AttachEntity(UnityGameFramework.Runtime.Entity childEntity, int parentEntityId, string parentTransformPath)
  {
    this.AttachEntity(childEntity, this.GetEntity(parentEntityId), parentTransformPath, (object) null);
  }

  public void AttachEntity(UnityGameFramework.Runtime.Entity childEntity, UnityGameFramework.Runtime.Entity parentEntity, string parentTransformPath)
  {
    this.AttachEntity(childEntity, parentEntity, parentTransformPath, (object) null);
  }

  public void AttachEntity(int childEntityId, int parentEntityId, Transform parentTransform)
  {
    this.AttachEntity(this.GetEntity(childEntityId), this.GetEntity(parentEntityId), parentTransform, (object) null);
  }

  public void AttachEntity(int childEntityId, UnityGameFramework.Runtime.Entity parentEntity, Transform parentTransform)
  {
    this.AttachEntity(this.GetEntity(childEntityId), parentEntity, parentTransform, (object) null);
  }

  public void AttachEntity(UnityGameFramework.Runtime.Entity childEntity, int parentEntityId, Transform parentTransform)
  {
    this.AttachEntity(childEntity, this.GetEntity(parentEntityId), parentTransform, (object) null);
  }

  public void AttachEntity(UnityGameFramework.Runtime.Entity childEntity, UnityGameFramework.Runtime.Entity parentEntity, Transform parentTransform)
  {
    this.AttachEntity(childEntity, parentEntity, parentTransform, (object) null);
  }

  public void AttachEntity(int childEntityId, int parentEntityId, object userData)
  {
    this.AttachEntity(this.GetEntity(childEntityId), this.GetEntity(parentEntityId), string.Empty, userData);
  }

  public void AttachEntity(int childEntityId, UnityGameFramework.Runtime.Entity parentEntity, object userData)
  {
    this.AttachEntity(this.GetEntity(childEntityId), parentEntity, string.Empty, userData);
  }

  public void AttachEntity(UnityGameFramework.Runtime.Entity childEntity, int parentEntityId, object userData)
  {
    this.AttachEntity(childEntity, this.GetEntity(parentEntityId), string.Empty, userData);
  }

  public void AttachEntity(UnityGameFramework.Runtime.Entity childEntity, UnityGameFramework.Runtime.Entity parentEntity, object userData)
  {
    this.AttachEntity(childEntity, parentEntity, string.Empty, userData);
  }

  public void AttachEntity(
    int childEntityId,
    int parentEntityId,
    string parentTransformPath,
    object userData)
  {
    this.AttachEntity(this.GetEntity(childEntityId), this.GetEntity(parentEntityId), parentTransformPath, userData);
  }

  public void AttachEntity(
    int childEntityId,
    UnityGameFramework.Runtime.Entity parentEntity,
    string parentTransformPath,
    object userData)
  {
    this.AttachEntity(this.GetEntity(childEntityId), parentEntity, parentTransformPath, userData);
  }

  public void AttachEntity(
    UnityGameFramework.Runtime.Entity childEntity,
    int parentEntityId,
    string parentTransformPath,
    object userData)
  {
    this.AttachEntity(childEntity, this.GetEntity(parentEntityId), parentTransformPath, userData);
  }

  public void AttachEntity(
    UnityGameFramework.Runtime.Entity childEntity,
    UnityGameFramework.Runtime.Entity parentEntity,
    string parentTransformPath,
    object userData)
  {
    if ((UnityEngine.Object) childEntity == (UnityEngine.Object) null || (UnityEngine.Object) parentEntity == (UnityEngine.Object) null)
      return;
    Transform cachedTransform;
    if (string.IsNullOrEmpty(parentTransformPath))
    {
      cachedTransform = parentEntity.Logic.CachedTransform;
    }
    else
    {
      cachedTransform = parentEntity.Logic.CachedTransform.Find(parentTransformPath);
      if ((UnityEngine.Object) cachedTransform == (UnityEngine.Object) null)
        cachedTransform = parentEntity.Logic.CachedTransform;
    }
    this.AttachEntity(childEntity, parentEntity, cachedTransform, userData);
  }

  public void AttachEntity(
    int childEntityId,
    int parentEntityId,
    Transform parentTransform,
    object userData)
  {
    this.AttachEntity(this.GetEntity(childEntityId), this.GetEntity(parentEntityId), parentTransform, userData);
  }

  public void AttachEntity(
    int childEntityId,
    UnityGameFramework.Runtime.Entity parentEntity,
    Transform parentTransform,
    object userData)
  {
    this.AttachEntity(this.GetEntity(childEntityId), parentEntity, parentTransform, userData);
  }

  public void AttachEntity(
    UnityGameFramework.Runtime.Entity childEntity,
    int parentEntityId,
    Transform parentTransform,
    object userData)
  {
    this.AttachEntity(childEntity, this.GetEntity(parentEntityId), parentTransform, userData);
  }

  public void AttachEntity(
    UnityGameFramework.Runtime.Entity childEntity,
    UnityGameFramework.Runtime.Entity parentEntity,
    Transform parentTransform,
    object userData)
  {
    if ((UnityEngine.Object) childEntity == (UnityEngine.Object) null || (UnityEngine.Object) parentEntity == (UnityEngine.Object) null)
      return;
    if ((UnityEngine.Object) parentTransform == (UnityEngine.Object) null)
      parentTransform = parentEntity.Logic.CachedTransform;
    this.m_EntityManager.AttachEntity((IEntity) childEntity, (IEntity) parentEntity, (object) AttachEntityInfo.Create(parentTransform, userData));
  }

  public void DetachEntity(int childEntityId) => this.m_EntityManager.DetachEntity(childEntityId);

  public void DetachEntity(int childEntityId, object userData)
  {
    this.m_EntityManager.DetachEntity(childEntityId, userData);
  }

  public void DetachEntity(UnityGameFramework.Runtime.Entity childEntity)
  {
    this.m_EntityManager.DetachEntity((IEntity) childEntity);
  }

  public void DetachEntity(UnityGameFramework.Runtime.Entity childEntity, object userData)
  {
    this.m_EntityManager.DetachEntity((IEntity) childEntity, userData);
  }

  public void DetachChildEntities(int parentEntityId)
  {
    this.m_EntityManager.DetachChildEntities(parentEntityId);
  }

  public void DetachChildEntities(int parentEntityId, object userData)
  {
    this.m_EntityManager.DetachChildEntities(parentEntityId, userData);
  }

  public void DetachChildEntities(UnityGameFramework.Runtime.Entity parentEntity)
  {
    this.m_EntityManager.DetachChildEntities((IEntity) parentEntity);
  }

  public void DetachChildEntities(UnityGameFramework.Runtime.Entity parentEntity, object userData)
  {
    this.m_EntityManager.DetachChildEntities((IEntity) parentEntity, userData);
  }

  public void SetEntityInstanceLocked(UnityGameFramework.Runtime.Entity entity, bool locked)
  {
    if ((UnityEngine.Object) entity == (UnityEngine.Object) null)
      return;
    entity.EntityGroup?.SetEntityInstanceLocked((object) entity.gameObject, locked);
  }

  public void SetInstancePriority(UnityGameFramework.Runtime.Entity entity, int priority)
  {
    if ((UnityEngine.Object) entity == (UnityEngine.Object) null)
      return;
    entity.EntityGroup?.SetEntityInstancePriority((object) entity.gameObject, priority);
  }

  private void OnShowEntitySuccess(object sender, GameFramework.Entity.ShowEntitySuccessEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) ShowEntitySuccessEventArgs.Create(e));
  }

  private void OnShowEntityFailure(object sender, GameFramework.Entity.ShowEntityFailureEventArgs e)
  {
    Log.Error<int, string, string, string>("Show entity failure, entity id '{0}', asset name '{1}', entity group name '{2}', \nerror message '{3}'.", e.EntityId, e.EntityAssetName, e.EntityGroupName, e.ErrorMessage);
    this.m_EventComponent.Fire((object) this, (GameEventArgs) ShowEntityFailureEventArgs.Create(e));
  }

  private void OnShowEntityUpdate(object sender, GameFramework.Entity.ShowEntityUpdateEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) ShowEntityUpdateEventArgs.Create(e));
  }

  private void OnShowEntityDependencyAsset(object sender, GameFramework.Entity.ShowEntityDependencyAssetEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) ShowEntityDependencyAssetEventArgs.Create(e));
  }

  private void OnHideEntityComplete(object sender, GameFramework.Entity.HideEntityCompleteEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) HideEntityCompleteEventArgs.Create(e));
  }

  [Serializable]
  private sealed class EntityGroup
  {
    [SerializeField]
    private string m_Name;
    [SerializeField]
    private float m_InstanceAutoReleaseInterval = 60f;
    [SerializeField]
    private int m_InstanceCapacity = 16 /*0x10*/;
    [SerializeField]
    private float m_InstanceExpireTime = 60f;
    [SerializeField]
    private int m_InstancePriority;

    public string Name => this.m_Name;

    public float InstanceAutoReleaseInterval => this.m_InstanceAutoReleaseInterval;

    public int InstanceCapacity => this.m_InstanceCapacity;

    public float InstanceExpireTime => this.m_InstanceExpireTime;

    public int InstancePriority => this.m_InstancePriority;
  }
}
