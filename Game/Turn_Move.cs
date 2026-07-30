// Decompiled with JetBrains decompiler
// Type: Turn_Move
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class Turn_Move : MonoBehaviour
{
  public int TurnX;
  public int TurnY;
  public int TurnZ;
  public int MoveX;
  public int MoveY;
  public int MoveZ;
  public bool World;

  private void Start()
  {
  }

  private void Update()
  {
    if (this.World)
    {
      this.transform.Rotate((float) this.TurnX * Time.deltaTime, (float) this.TurnY * Time.deltaTime, (float) this.TurnZ * Time.deltaTime, Space.World);
      this.transform.Translate((float) this.MoveX * Time.deltaTime, (float) this.MoveY * Time.deltaTime, (float) this.MoveZ * Time.deltaTime, Space.World);
    }
    else
    {
      this.transform.Rotate((float) this.TurnX * Time.deltaTime, (float) this.TurnY * Time.deltaTime, (float) this.TurnZ * Time.deltaTime, Space.Self);
      this.transform.Translate((float) this.MoveX * Time.deltaTime, (float) this.MoveY * Time.deltaTime, (float) this.MoveZ * Time.deltaTime, Space.Self);
    }
  }
}
