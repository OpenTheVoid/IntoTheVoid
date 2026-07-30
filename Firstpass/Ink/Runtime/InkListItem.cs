// Decompiled with JetBrains decompiler
// Type: Ink.Runtime.InkListItem
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Ink.Runtime;

public struct InkListItem
{
  public readonly string originName;
  public readonly string itemName;

  public InkListItem(string originName, string itemName)
  {
    this.originName = originName;
    this.itemName = itemName;
  }

  public InkListItem(string fullName)
  {
    string[] strArray = fullName.Split('.', StringSplitOptions.None);
    this.originName = strArray[0];
    this.itemName = strArray[1];
  }

  public static InkListItem Null => new InkListItem((string) null, (string) null);

  public bool isNull => this.originName == null && this.itemName == null;

  public string fullName => $"{this.originName ?? "?"}.{this.itemName}";

  public override string ToString() => this.fullName;

  public override bool Equals(object obj)
  {
    return obj is InkListItem inkListItem && inkListItem.itemName == this.itemName && inkListItem.originName == this.originName;
  }

  public override int GetHashCode()
  {
    int num = 0;
    int hashCode = this.itemName.GetHashCode();
    if (this.originName != null)
      num = this.originName.GetHashCode();
    return num + hashCode;
  }
}
