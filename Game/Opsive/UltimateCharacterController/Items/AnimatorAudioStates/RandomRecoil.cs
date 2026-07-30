// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.AnimatorAudioStates.RandomRecoil
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Items.AnimatorAudioStates;

public class RandomRecoil : RecoilAnimatorAudioStateSelector
{
  private int m_CurrentIndex;

  public override void Initialize(
    GameObject gameObject,
    UltimateCharacterLocomotion characterLocomotion,
    Item item,
    AnimatorAudioStateSet.AnimatorAudioState[] states)
  {
    base.Initialize(gameObject, characterLocomotion, item, states);
    this.NextState();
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
      this.m_CurrentIndex = UnityEngine.Random.Range(0, length);
      ++num;
    }
    while ((!this.IsStateValid(this.m_CurrentIndex) || !this.m_States[this.m_CurrentIndex].Enabled) && num <= length);
    return num <= length;
  }
}
