// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.UIStringKey
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class UIStringKey : MonoBehaviour
{
  [SerializeField]
  private string m_Key;

  public string Key
  {
    get => this.m_Key ?? string.Empty;
    set => this.m_Key = value;
  }
}
