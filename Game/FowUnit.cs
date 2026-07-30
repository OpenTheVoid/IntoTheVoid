// Decompiled with JetBrains decompiler
// Type: FowUnit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class FowUnit : MonoBehaviour
{
  public float radius = 10f;
  public float edgeSharpness;

  private void OnEnable()
  {
    Fow_Script.fowUnits.Add(this);
    Fow_Script2D.fowUnits.Add(this);
  }

  private void OnDisable()
  {
    Fow_Script.fowUnits.Remove(this);
    Fow_Script2D.fowUnits.Remove(this);
  }

  private void OnDestroy()
  {
    Fow_Script.fowUnits.Remove(this);
    Fow_Script2D.fowUnits.Remove(this);
  }

  private void Update()
  {
  }
}
