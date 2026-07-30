// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.Manager.HatredTgData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle.Manager;

public class HatredTgData : IReference
{
  private HatredTgData.DmgRecord[] _buffer = new HatredTgData.DmgRecord[64 /*0x40*/];
  private int _head;
  private int _count;

  public void AddTimeDmg(float timer, float dmg)
  {
    for (float num = timer - 10f; this._count > 0 && (double) this._buffer[this._head].time < (double) num; --this._count)
      this._head = (this._head + 1) % this._buffer.Length;
    if (this._count == this._buffer.Length)
    {
      HatredTgData.DmgRecord[] destinationArray = new HatredTgData.DmgRecord[this._buffer.Length * 2];
      if (this._head + this._count <= this._buffer.Length)
      {
        Array.Copy((Array) this._buffer, this._head, (Array) destinationArray, 0, this._count);
      }
      else
      {
        int num = this._buffer.Length - this._head;
        Array.Copy((Array) this._buffer, this._head, (Array) destinationArray, 0, num);
        Array.Copy((Array) this._buffer, 0, (Array) destinationArray, num, this._count - num);
      }
      this._buffer = destinationArray;
      this._head = 0;
    }
    int index = (this._head + this._count) % this._buffer.Length;
    this._buffer[index].time = timer;
    this._buffer[index].dmg = dmg;
    ++this._count;
  }

  public float GetDmgBeforeTime(float bTime)
  {
    float time = Time.time;
    float dmgBeforeTime = 0.0f;
    for (int index1 = 0; index1 < this._count; ++index1)
    {
      int index2 = (this._head + this._count - 1 - index1) % this._buffer.Length;
      if ((double) time - (double) this._buffer[index2].time <= (double) bTime)
        dmgBeforeTime += this._buffer[index2].dmg;
      else
        break;
    }
    return dmgBeforeTime;
  }

  public void Clear()
  {
    this._head = 0;
    this._count = 0;
  }

  public void OnDispose() => ReferencePool.Release((IReference) this);

  private struct DmgRecord
  {
    public float time;
    public float dmg;
  }
}
