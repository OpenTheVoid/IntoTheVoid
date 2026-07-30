// Decompiled with JetBrains decompiler
// Type: CharaCloakObjectComp
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class CharaCloakObjectComp : MonoBehaviour
{
  public int suitID { get; private set; }

  public int commonAccID { get; private set; }

  public Material linkMaterial { get; private set; }

  public bool Invalid => this.suitID <= 0 || this.commonAccID <= 0;

  public void SetData(int curSuit, int cruAccID)
  {
    this.suitID = curSuit;
    this.commonAccID = cruAccID;
  }
}
