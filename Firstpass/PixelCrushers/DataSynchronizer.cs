// Decompiled with JetBrains decompiler
// Type: PixelCrushers.DataSynchronizer
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace PixelCrushers;

[AddComponentMenu("")]
public class DataSynchronizer : MonoBehaviour, IMessageHandler
{
  public const string DataSourceValueChangedMessage = "Data Source Value Changed";
  public const string RequestDataSourceChangeValueMessage = "Request Data Source Change Value";
  [Tooltip("A name to associate with the data source. Data change messages that reference this name will invoke the value update events.")]
  [SerializeField]
  private string m_dataSourceName;
  [SerializeField]
  private ObjectUnityEvent m_onRequestDataSourceChangeValue = new ObjectUnityEvent();

  public string dataSourceName
  {
    get => this.m_dataSourceName;
    set => this.m_dataSourceName = value;
  }

  public ObjectUnityEvent onRequestDataSourceChangeValue
  {
    get => this.m_onRequestDataSourceChangeValue;
    set => this.m_onRequestDataSourceChangeValue = value;
  }

  protected virtual void OnEnable()
  {
    MessageSystem.AddListener((IMessageHandler) this, "Request Data Source Change Value", this.dataSourceName);
  }

  protected virtual void OnDisable()
  {
    MessageSystem.RemoveListener((IMessageHandler) this, "Request Data Source Change Value", this.dataSourceName);
  }

  public void OnMessage(MessageArgs messageArgs)
  {
    this.onRequestDataSourceChangeValue.Invoke(messageArgs.firstValue);
  }

  public void DataSourceValueChanged(object newValue)
  {
    MessageSystem.SendMessage((object) this, "Data Source Value Changed", this.dataSourceName, newValue);
  }
}
