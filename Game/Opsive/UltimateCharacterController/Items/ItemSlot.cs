// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.ItemSlot
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Items;

public class ItemSlot : MonoBehaviour
{
  [Tooltip("An identifier for the ItemSlot component.")]
  [SerializeField]
  protected int m_ID;

  public int ID
  {
    get => this.m_ID;
    set => this.m_ID = value;
  }
}
