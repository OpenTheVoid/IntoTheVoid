// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.UIIntKey
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class UIIntKey : MonoBehaviour
{
  [SerializeField]
  private int m_Key;

  public int Key
  {
    get => this.m_Key;
    set => this.m_Key = value;
  }
}
