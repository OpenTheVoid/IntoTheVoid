// Decompiled with JetBrains decompiler
// Type: JahroConsole.Core.Registry.FavoritesGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace JahroConsole.Core.Registry;

internal class FavoritesGroup : SimpleGroup
{
  internal FavoritesGroup()
    : base("Favorites")
  {
    this.Foldout = true;
    this.LIFO = true;
  }

  internal void CommandFavoriteChanged(ConsoleCommandEntry entry, bool favorite)
  {
    if (favorite)
      this.AddCommandEntry(entry);
    else
      this.RemoveCommandEntry(entry);
  }
}
