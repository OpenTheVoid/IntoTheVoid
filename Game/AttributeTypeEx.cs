// Decompiled with JetBrains decompiler
// Type: AttributeTypeEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;

#nullable disable
public static class AttributeTypeEx
{
  public static AttributeType[] Copy(this AttributeType[] self)
  {
    if (self == null)
      return (AttributeType[]) null;
    AttributeType[] attributeTypeArray = new AttributeType[self.Length];
    for (int index = 0; index < self.Length; ++index)
      attributeTypeArray[index] = self[index];
    return attributeTypeArray;
  }
}
