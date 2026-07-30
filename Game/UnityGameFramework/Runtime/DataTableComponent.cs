// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.DataTableComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.DataTable;
using GameFramework.Event;
using GameFramework.Resource;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

[DisallowMultipleComponent]
[AddComponentMenu("Game Framework/Data Table")]
public sealed class DataTableComponent : GameFrameworkComponent
{
  private const int DefaultPriority = 0;
  private IDataTableManager m_DataTableManager;
  private EventComponent m_EventComponent;
  [SerializeField]
  private bool m_EnableLoadDataTableUpdateEvent;
  [SerializeField]
  private bool m_EnableLoadDataTableDependencyAssetEvent;
  [SerializeField]
  private string m_DataTableHelperTypeName = "UnityGameFramework.Runtime.DefaultDataTableHelper";
  [SerializeField]
  private DataTableHelperBase m_CustomDataTableHelper;
  [SerializeField]
  private int m_CachedBytesSize;

  public int Count => this.m_DataTableManager.Count;

  public int CachedBytesSize => this.m_DataTableManager.CachedBytesSize;

  protected override void Awake()
  {
    base.Awake();
    this.m_DataTableManager = GameFrameworkEntry.GetModule<IDataTableManager>();
    if (this.m_DataTableManager != null)
      return;
    Log.Fatal("Data table manager is invalid.");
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
          this.m_DataTableManager.SetResourceManager(component.EditorResourceHelper);
        else
          this.m_DataTableManager.SetResourceManager(GameFrameworkEntry.GetModule<IResourceManager>());
        DataTableHelperBase helper = Helper.CreateHelper<DataTableHelperBase>(this.m_DataTableHelperTypeName, this.m_CustomDataTableHelper);
        if ((UnityEngine.Object) helper == (UnityEngine.Object) null)
        {
          Log.Error("Can not create data table helper.");
        }
        else
        {
          helper.name = "Data Table Helper";
          Transform transform = helper.transform;
          transform.SetParent(this.transform);
          transform.localScale = Vector3.one;
          this.m_DataTableManager.SetDataProviderHelper((IDataProviderHelper<DataTableBase>) helper);
          this.m_DataTableManager.SetDataTableHelper((IDataTableHelper) helper);
          if (this.m_CachedBytesSize <= 0)
            return;
          this.EnsureCachedBytesSize(this.m_CachedBytesSize);
        }
      }
    }
  }

  public void EnsureCachedBytesSize(int ensureSize)
  {
    this.m_DataTableManager.EnsureCachedBytesSize(ensureSize);
  }

  public void FreeCachedBytes() => this.m_DataTableManager.FreeCachedBytes();

  public bool HasDataTable<T>() where T : IDataRow => this.m_DataTableManager.HasDataTable<T>();

  public bool HasDataTable(System.Type dataRowType)
  {
    return this.m_DataTableManager.HasDataTable(dataRowType);
  }

  public bool HasDataTable<T>(string name) where T : IDataRow
  {
    return this.m_DataTableManager.HasDataTable<T>(name);
  }

  public bool HasDataTable(System.Type dataRowType, string name)
  {
    return this.m_DataTableManager.HasDataTable(dataRowType, name);
  }

  public IDataTable<T> GetDataTable<T>() where T : IDataRow
  {
    return this.m_DataTableManager.GetDataTable<T>();
  }

  public DataTableBase GetDataTable(System.Type dataRowType)
  {
    return this.m_DataTableManager.GetDataTable(dataRowType);
  }

  public IDataTable<T> GetDataTable<T>(string name) where T : IDataRow
  {
    return this.m_DataTableManager.GetDataTable<T>(name);
  }

  public DataTableBase GetDataTable(System.Type dataRowType, string name)
  {
    return this.m_DataTableManager.GetDataTable(dataRowType, name);
  }

  public DataTableBase[] GetAllDataTables() => this.m_DataTableManager.GetAllDataTables();

  public void GetAllDataTables(List<DataTableBase> results)
  {
    this.m_DataTableManager.GetAllDataTables(results);
  }

  public IDataTable<T> CreateDataTable<T>() where T : class, IDataRow, new()
  {
    return this.CreateDataTable<T>((string) null);
  }

  public DataTableBase CreateDataTable(System.Type dataRowType)
  {
    return this.CreateDataTable(dataRowType, (string) null);
  }

  public IDataTable<T> CreateDataTable<T>(string name) where T : class, IDataRow, new()
  {
    IDataTable<T> dataTable;
    DataTableBase dataTableBase = (DataTableBase) (dataTable = this.m_DataTableManager.CreateDataTable<T>(name));
    dataTableBase.ReadDataSuccess += new EventHandler<ReadDataSuccessEventArgs>(this.OnReadDataSuccess);
    dataTableBase.ReadDataFailure += new EventHandler<ReadDataFailureEventArgs>(this.OnReadDataFailure);
    if (this.m_EnableLoadDataTableUpdateEvent)
      dataTableBase.ReadDataUpdate += new EventHandler<ReadDataUpdateEventArgs>(this.OnReadDataUpdate);
    if (!this.m_EnableLoadDataTableDependencyAssetEvent)
      return dataTable;
    dataTableBase.ReadDataDependencyAsset += new EventHandler<ReadDataDependencyAssetEventArgs>(this.OnReadDataDependencyAsset);
    return dataTable;
  }

  public DataTableBase CreateDataTable(System.Type dataRowType, string name)
  {
    DataTableBase dataTable = this.m_DataTableManager.CreateDataTable(dataRowType, name);
    dataTable.ReadDataSuccess += new EventHandler<ReadDataSuccessEventArgs>(this.OnReadDataSuccess);
    dataTable.ReadDataFailure += new EventHandler<ReadDataFailureEventArgs>(this.OnReadDataFailure);
    if (this.m_EnableLoadDataTableUpdateEvent)
      dataTable.ReadDataUpdate += new EventHandler<ReadDataUpdateEventArgs>(this.OnReadDataUpdate);
    if (this.m_EnableLoadDataTableDependencyAssetEvent)
      dataTable.ReadDataDependencyAsset += new EventHandler<ReadDataDependencyAssetEventArgs>(this.OnReadDataDependencyAsset);
    return dataTable;
  }

  public bool DestroyDataTable<T>() where T : IDataRow, new()
  {
    return this.m_DataTableManager.DestroyDataTable<T>();
  }

  public bool DestroyDataTable(System.Type dataRowType)
  {
    return this.m_DataTableManager.DestroyDataTable(dataRowType);
  }

  public bool DestroyDataTable<T>(string name) where T : IDataRow
  {
    return this.m_DataTableManager.DestroyDataTable<T>(name);
  }

  public bool DestroyDataTable(System.Type dataRowType, string name)
  {
    return this.m_DataTableManager.DestroyDataTable(dataRowType, name);
  }

  public bool DestroyDataTable<T>(IDataTable<T> dataTable) where T : IDataRow
  {
    return this.m_DataTableManager.DestroyDataTable<T>(dataTable);
  }

  public bool DestroyDataTable(DataTableBase dataTable)
  {
    return this.m_DataTableManager.DestroyDataTable(dataTable);
  }

  private void OnReadDataSuccess(object sender, ReadDataSuccessEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) LoadDataTableSuccessEventArgs.Create(e));
  }

  private void OnReadDataFailure(object sender, ReadDataFailureEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) LoadDataTableFailureEventArgs.Create(e));
  }

  private void OnReadDataUpdate(object sender, ReadDataUpdateEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) LoadDataTableUpdateEventArgs.Create(e));
  }

  private void OnReadDataDependencyAsset(object sender, ReadDataDependencyAssetEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) LoadDataTableDependencyAssetEventArgs.Create(e));
  }
}
