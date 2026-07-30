// Decompiled with JetBrains decompiler
// Type: CharacterEventBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
public class CharacterEventBehaviour : PlayableBehaviour
{
  public bool activeAI;
  public BeObject beObject;
  public CharacterObject characterObject;
  public Vector3 finalPosition;
  public Quaternion finalRotation;
  public bool isCharacter;
  public bool isVisible;
  public bool setPosAndRot;
  public bool setVisible;

  public override void OnBehaviourPlay(Playable playable, FrameData info)
  {
    if (this.isCharacter)
    {
      SelfObject characterObj = Singleton<CharacterManager>.instance.CharacterObj;
      if (this.setVisible)
        TimelineManager.SetCharacterVisible(this.isVisible);
      if (!this.setPosAndRot)
        return;
      characterObj.CharacterLocomotion.SetPositionAndRotation(this.finalPosition, this.finalRotation, true, false);
    }
    else
    {
      if (!((Object) this.beObject != (Object) null))
        return;
      if (this.setVisible)
      {
        this.beObject.Visible = this.isVisible;
        if (this.isVisible && this.activeAI && this.beObject is BeAIObject beObject)
          beObject.ExitAppearState();
      }
      if (!this.setPosAndRot)
        return;
      this.beObject.transform.SetPositionAndRotation(this.finalPosition, this.finalRotation);
    }
  }
}
