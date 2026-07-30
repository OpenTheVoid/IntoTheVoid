// Decompiled with JetBrains decompiler
// Type: SingleCacheData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
public class SingleCacheData
{
  public int lv;
  public float[] numArray;
  public string[] desArray;
  public string[] convertArray;
  public string finalDes;

  public SingleCacheData(
    int lv,
    float[] numArray,
    string[] desArray,
    string[] convertArray,
    string des)
  {
    this.lv = lv;
    this.numArray = numArray;
    this.desArray = desArray;
    this.convertArray = convertArray;
    this.finalDes = des;
  }
}
