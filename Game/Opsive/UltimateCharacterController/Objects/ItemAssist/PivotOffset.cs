// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Objects.ItemAssist.PivotOffset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Objects.ItemAssist;

public class PivotOffset : MonoBehaviour
{
  [Tooltip("The pivot offset.")]
  [SerializeField]
  protected Vector3 m_Offset;

  public Vector3 Offset
  {
    get => this.m_Offset;
    set => this.m_Offset = value;
  }
}
