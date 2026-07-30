// Decompiled with JetBrains decompiler
// Type: DemoController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class DemoController : MonoBehaviour
{
  [SerializeField]
  private GameObject[] m_Demos;
  private int _currentDemo;

  public void Move(int count)
  {
    this.m_Demos[this._currentDemo].gameObject.SetActive(false);
    this._currentDemo += count;
    if (this._currentDemo < 0)
      this._currentDemo = this.m_Demos.Length - 1;
    if (this._currentDemo >= this.m_Demos.Length)
      this._currentDemo = 0;
    this.m_Demos[this._currentDemo].gameObject.SetActive(true);
  }
}
