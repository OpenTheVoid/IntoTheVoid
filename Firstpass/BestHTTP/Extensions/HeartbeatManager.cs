// Decompiled with JetBrains decompiler
// Type: BestHTTP.Extensions.HeartbeatManager
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace BestHTTP.Extensions;

public sealed class HeartbeatManager
{
  private List<IHeartbeat> Heartbeats = new List<IHeartbeat>();
  private IHeartbeat[] UpdateArray;
  private DateTime LastUpdate = DateTime.MinValue;

  public void Subscribe(IHeartbeat heartbeat)
  {
    lock (this.Heartbeats)
    {
      if (this.Heartbeats.Contains(heartbeat))
        return;
      this.Heartbeats.Add(heartbeat);
    }
  }

  public void Unsubscribe(IHeartbeat heartbeat)
  {
    lock (this.Heartbeats)
      this.Heartbeats.Remove(heartbeat);
  }

  public void Update()
  {
    if (this.LastUpdate == DateTime.MinValue)
    {
      this.LastUpdate = DateTime.UtcNow;
    }
    else
    {
      TimeSpan dif = DateTime.UtcNow - this.LastUpdate;
      this.LastUpdate = DateTime.UtcNow;
      int num = 0;
      lock (this.Heartbeats)
      {
        if (this.UpdateArray == null || this.UpdateArray.Length < this.Heartbeats.Count)
          Array.Resize<IHeartbeat>(ref this.UpdateArray, this.Heartbeats.Count);
        this.Heartbeats.CopyTo(0, this.UpdateArray, 0, this.Heartbeats.Count);
        num = this.Heartbeats.Count;
      }
      for (int index = 0; index < num; ++index)
      {
        try
        {
          this.UpdateArray[index].OnHeartbeatUpdate(dif);
        }
        catch
        {
        }
      }
    }
  }
}
