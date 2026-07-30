// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.AnimatorAudioStates.SequenceRecoil
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Items.AnimatorAudioStates;

public class SequenceRecoil : RecoilAnimatorAudioStateSelector
{
  [Tooltip("Resets the index back to the start after the specified delay. Set to -1 to never reset.")]
  [SerializeField]
  protected float m_ResetDelay = -1f;
  private int m_CurrentIndex = -1;
  private float m_EndTime = -1f;

  public float ResetDelay
  {
    get => this.m_ResetDelay;
    set => this.m_ResetDelay = value;
  }

  public override void StartStopStateSelection(bool start)
  {
    base.StartStopStateSelection(start);
    if (start && (double) this.m_ResetDelay != -1.0 && (double) this.m_EndTime != -1.0 && (double) this.m_EndTime + (double) this.m_ResetDelay < (double) Time.time)
    {
      this.m_CurrentIndex = -1;
    }
    else
    {
      if (start)
        return;
      this.m_EndTime = Time.time;
    }
  }

  public override int GetStateIndex() => this.m_CurrentIndex;

  public override bool NextState()
  {
    int num = 0;
    int length = this.m_States.Length;
    if (length == 0)
      return false;
    do
    {
      this.m_CurrentIndex = (this.m_CurrentIndex + 1) % length;
      ++num;
    }
    while ((!this.IsStateValid(this.m_CurrentIndex) || !this.m_States[this.m_CurrentIndex].Enabled) && num <= length);
    return num <= length;
  }
}
