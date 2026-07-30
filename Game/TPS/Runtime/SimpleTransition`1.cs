// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SimpleTransition`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
namespace TPS.RunTime;

public class SimpleTransition<U> where U : struct, IPlayable
{
  private readonly int[] m_ports;
  private readonly U m_target;
  private readonly Dictionary<int, float> weightArray;

  public SimpleTransition(U target, params int[] ports)
  {
    this.m_target = target;
    this.m_ports = ports;
    this.weightArray = new Dictionary<int, float>();
    foreach (int port in ports)
      this.weightArray[port] = this.GetWeight(port);
  }

  public float GetAllWeight()
  {
    float allWeight = 0.0f;
    foreach (int port in this.m_ports)
      allWeight += this.weightArray[port];
    return allWeight;
  }

  public void SetTime(int activePort, float timer)
  {
    PlayableExtensions.SetTime<U>(this.m_target, (double) timer);
    PlayableExtensions.SetTime<Playable>(PlayableExtensions.GetInput<U>(this.m_target, activePort), (double) timer);
  }

  private float GetWeight(int port) => PlayableExtensions.GetInputWeight<U>(this.m_target, port);

  public void SetWeight(int port, float weight)
  {
    if ((double) Math.Abs(this.weightArray[port] - weight) <= 0.0)
      return;
    PlayableExtensions.SetInputWeight<U>(this.m_target, port, weight);
    this.weightArray[port] = weight;
  }

  public void Reset()
  {
    List<int> list = this.weightArray.Keys.ToList<int>();
    for (int index = 0; index < list.Count; ++index)
      this.SetWeight(list[index], 0.0f);
  }

  public void UpdateWhenZeroReset(int port, float clipFrame, float blendVelocity)
  {
    if ((double) clipFrame == 0.0 || (double) this.GetAllWeight() == 0.0)
    {
      this.Reset();
      this.SetWeight(port, 1f);
    }
    else
      this.Update(port, blendVelocity, Time.deltaTime);
  }

  public void Update(int activePort, float blendVelocity, float deltaTime)
  {
    float weight1 = this.GetWeight(activePort);
    if ((double) weight1 != 1.0)
    {
      weight1 = Mathf.Clamp(weight1 + blendVelocity * deltaTime, 0.0f, 1f);
      this.SetWeight(activePort, weight1);
    }
    float num1 = 0.0f;
    for (int index = 0; index < this.m_ports.Length; ++index)
    {
      int port = this.m_ports[index];
      if (port != activePort)
        num1 += this.GetWeight(port);
    }
    if ((double) num1 == 0.0)
      return;
    float num2 = (1f - weight1) / num1;
    for (int index = 0; index < this.m_ports.Length; ++index)
    {
      int port = this.m_ports[index];
      if (port != activePort)
      {
        float weight2 = this.GetWeight(port) * num2;
        this.SetWeight(port, weight2);
      }
    }
  }
}
