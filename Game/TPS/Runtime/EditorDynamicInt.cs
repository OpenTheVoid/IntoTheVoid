// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EditorDynamicInt
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime;

public class EditorDynamicInt : EditorDynamicParams
{
  public EditorDynamicInt(int hashKey, string parmasName)
  {
    this.hashKey = hashKey;
    this.parmasName = parmasName;
  }

  public int GetValue(int excelID, int uid)
  {
    return DynamicParamsPool.GetParams<int>(excelID, this.hashKey, uid);
  }
}
