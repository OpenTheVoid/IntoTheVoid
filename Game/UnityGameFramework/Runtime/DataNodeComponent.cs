// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.DataNodeComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.DataNode;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

[DisallowMultipleComponent]
[AddComponentMenu("Game Framework/Data Node")]
public sealed class DataNodeComponent : GameFrameworkComponent
{
  private IDataNodeManager m_DataNodeManager;

  public IDataNode Root => this.m_DataNodeManager.Root;

  protected override void Awake()
  {
    base.Awake();
    this.m_DataNodeManager = GameFrameworkEntry.GetModule<IDataNodeManager>();
    if (this.m_DataNodeManager != null)
      return;
    Log.Fatal("Data node manager is invalid.");
  }

  private void Start()
  {
  }

  public T GetData<T>(string path) where T : Variable => this.m_DataNodeManager.GetData<T>(path);

  public Variable GetData(string path) => this.m_DataNodeManager.GetData(path);

  public T GetData<T>(string path, IDataNode node) where T : Variable
  {
    return this.m_DataNodeManager.GetData<T>(path, node);
  }

  public Variable GetData(string path, IDataNode node)
  {
    return this.m_DataNodeManager.GetData(path, node);
  }

  public void SetData<T>(string path, T data) where T : Variable
  {
    this.m_DataNodeManager.SetData<T>(path, data);
  }

  public void SetData(string path, Variable data) => this.m_DataNodeManager.SetData(path, data);

  public void SetData<T>(string path, T data, IDataNode node) where T : Variable
  {
    this.m_DataNodeManager.SetData<T>(path, data, node);
  }

  public void SetData(string path, Variable data, IDataNode node)
  {
    this.m_DataNodeManager.SetData(path, data, node);
  }

  public IDataNode GetNode(string path) => this.m_DataNodeManager.GetNode(path);

  public IDataNode GetNode(string path, IDataNode node)
  {
    return this.m_DataNodeManager.GetNode(path, node);
  }

  public IDataNode GetOrAddNode(string path) => this.m_DataNodeManager.GetOrAddNode(path);

  public IDataNode GetOrAddNode(string path, IDataNode node)
  {
    return this.m_DataNodeManager.GetOrAddNode(path, node);
  }

  public void RemoveNode(string path) => this.m_DataNodeManager.RemoveNode(path);

  public void RemoveNode(string path, IDataNode node)
  {
    this.m_DataNodeManager.RemoveNode(path, node);
  }

  public void Clear() => this.m_DataNodeManager.Clear();
}
