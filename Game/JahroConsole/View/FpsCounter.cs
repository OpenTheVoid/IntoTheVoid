// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.FpsCounter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine.UI;

#nullable disable
namespace JahroConsole.View;

internal class FpsCounter
{
  private float m_UpdateInterval;
  private float m_CurrentFps;
  private int m_Frames;
  private float m_Accumulator;
  private float m_TimeLeft;

  public FpsCounter(float updateInterval)
  {
    if ((double) updateInterval <= 0.0)
      return;
    this.m_UpdateInterval = updateInterval;
    this.Reset();
  }

  public float UpdateInterval
  {
    get => this.m_UpdateInterval;
    set
    {
      if ((double) value <= 0.0)
        return;
      this.m_UpdateInterval = value;
      this.Reset();
    }
  }

  public float CurrentFps => this.m_CurrentFps;

  public void Update(float elapseSeconds, float realElapseSeconds, Text showText)
  {
    ++this.m_Frames;
    this.m_Accumulator += realElapseSeconds;
    this.m_TimeLeft -= realElapseSeconds;
    if ((double) this.m_TimeLeft > 0.0)
      return;
    this.m_CurrentFps = (double) this.m_Accumulator > 0.0 ? (float) this.m_Frames / this.m_Accumulator : 0.0f;
    this.m_Frames = 0;
    this.m_Accumulator = 0.0f;
    this.m_TimeLeft += this.m_UpdateInterval;
    showText.text = ((int) this.m_CurrentFps).ToString();
  }

  private void Reset()
  {
    this.m_CurrentFps = 0.0f;
    this.m_Frames = 0;
    this.m_Accumulator = 0.0f;
    this.m_TimeLeft = 0.0f;
  }
}
