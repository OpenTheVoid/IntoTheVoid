// Decompiled with JetBrains decompiler
// Type: CollisionTypeList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
public struct CollisionTypeList
{
  private int referenceID;
  public CollisionType[] list;

  public void SafeSetReferenceID(int id)
  {
    if (this.referenceID != 0)
      return;
    this.referenceID = id;
    if (this.list == null)
      this.list = new CollisionType[0];
    for (int index = 0; index < this.list.Length; ++index)
      this.list[index].SafeSetReferenceID(this.referenceID);
  }

  public CollisionTypeList Copy()
  {
    CollisionTypeList collisionTypeList = new CollisionTypeList();
    collisionTypeList.referenceID = this.referenceID;
    if (this.list == null)
      this.list = new CollisionType[0];
    collisionTypeList.list = new CollisionType[this.list.Length];
    for (int index = 0; index < this.list.Length; ++index)
      collisionTypeList.list[index] = this.list[index].Copy();
    return collisionTypeList;
  }

  public void Release()
  {
    for (int index = 0; index < this.list.Length; ++index)
      this.list[index].Release();
  }
}
