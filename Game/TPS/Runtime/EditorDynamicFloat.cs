// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EditorDynamicFloat
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime;

public class EditorDynamicFloat : EditorDynamicParams
{
  public EditorDynamicFloat(int hashKey, string parmasName)
  {
    this.hashKey = hashKey;
    this.parmasName = parmasName;
  }

  public float GetValue(int excelID, int uid)
  {
    return DynamicParamsPool.GetParams<float>(excelID, this.hashKey, uid);
  }
}
