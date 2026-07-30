// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Objects.CharacterAssist.PortalInteractable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Objects.CharacterAssist;

public class PortalInteractable : AnimatedInteractable
{
  protected override void InteractionLogic(GameObject character, int selectIndex)
  {
    base.InteractionLogic(character, selectIndex);
  }

  private void OnCollisionEnter(Collision other)
  {
    Object.Destroy((Object) this.gameObject.GetComponent<Rigidbody>());
  }
}
