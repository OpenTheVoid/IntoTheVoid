// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Objects.CharacterAssist.ChestInteractable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Objects.CharacterAssist;

public class ChestInteractable : AnimatedInteractable
{
  protected override void InteractionLogic(GameObject character, int selectIndex)
  {
    base.InteractionLogic(character, selectIndex);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>((object) this.gameObject, "OnEntityInteractEvent", selectIndex);
  }
}
