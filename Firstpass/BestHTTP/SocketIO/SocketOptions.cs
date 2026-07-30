// Decompiled with JetBrains decompiler
// Type: BestHTTP.SocketIO.SocketOptions
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using BestHTTP.SocketIO.Transports;
using PlatformSupport.Collections.ObjectModel;
using PlatformSupport.Collections.Specialized;
using System;
using System.Collections.Generic;
using System.Text;

#nullable disable
namespace BestHTTP.SocketIO;

public sealed class SocketOptions
{
  private float randomizationFactor;
  private ObservableDictionary<string, string> additionalQueryParams;
  private string BuiltQueryParams;

  public TransportTypes ConnectWith { get; set; }

  public bool Reconnection { get; set; }

  public int ReconnectionAttempts { get; set; }

  public TimeSpan ReconnectionDelay { get; set; }

  public TimeSpan ReconnectionDelayMax { get; set; }

  public float RandomizationFactor
  {
    get => this.randomizationFactor;
    set => this.randomizationFactor = Math.Min(1f, Math.Max(0.0f, value));
  }

  public TimeSpan Timeout { get; set; }

  public bool AutoConnect { get; set; }

  public ObservableDictionary<string, string> AdditionalQueryParams
  {
    get => this.additionalQueryParams;
    set
    {
      if (this.additionalQueryParams != null)
        this.additionalQueryParams.CollectionChanged -= new NotifyCollectionChangedEventHandler(this.AdditionalQueryParams_CollectionChanged);
      this.additionalQueryParams = value;
      this.BuiltQueryParams = (string) null;
      if (value == null)
        return;
      value.CollectionChanged += new NotifyCollectionChangedEventHandler(this.AdditionalQueryParams_CollectionChanged);
    }
  }

  public bool QueryParamsOnlyForHandshake { get; set; }

  public SocketOptions()
  {
    this.ConnectWith = TransportTypes.Polling;
    this.Reconnection = true;
    this.ReconnectionAttempts = int.MaxValue;
    this.ReconnectionDelay = TimeSpan.FromMilliseconds(1000.0);
    this.ReconnectionDelayMax = TimeSpan.FromMilliseconds(5000.0);
    this.RandomizationFactor = 0.5f;
    this.Timeout = TimeSpan.FromMilliseconds(20000.0);
    this.AutoConnect = true;
    this.QueryParamsOnlyForHandshake = true;
  }

  internal string BuildQueryParams()
  {
    if (this.AdditionalQueryParams == null || this.AdditionalQueryParams.Count == 0)
      return string.Empty;
    if (!string.IsNullOrEmpty(this.BuiltQueryParams))
      return this.BuiltQueryParams;
    StringBuilder stringBuilder = new StringBuilder(this.AdditionalQueryParams.Count * 4);
    foreach (KeyValuePair<string, string> additionalQueryParam in this.AdditionalQueryParams)
    {
      stringBuilder.Append("&");
      stringBuilder.Append(additionalQueryParam.Key);
      if (!string.IsNullOrEmpty(additionalQueryParam.Value))
      {
        stringBuilder.Append("=");
        stringBuilder.Append(additionalQueryParam.Value);
      }
    }
    return this.BuiltQueryParams = stringBuilder.ToString();
  }

  private void AdditionalQueryParams_CollectionChanged(
    object sender,
    NotifyCollectionChangedEventArgs e)
  {
    this.BuiltQueryParams = (string) null;
  }
}
