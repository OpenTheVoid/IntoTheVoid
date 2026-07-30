// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.MadAtlas
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

public class MadAtlas : MonoBehaviour
{
  public Texture2D atlasTexture;
  public List<MadAtlas.Item> items = new List<MadAtlas.Item>();
  private Dictionary<string, MadAtlas.Item> map = new Dictionary<string, MadAtlas.Item>();

  public bool AddItem(MadAtlas.Item item)
  {
    if (this.map.ContainsKey(item.textureGUID))
      return false;
    this.items.Add(item);
    this.map.Add(item.textureGUID, item);
    return true;
  }

  public void AddItemRange(IEnumerable<MadAtlas.Item> items)
  {
    foreach (MadAtlas.Item obj in items)
      this.AddItem(obj);
  }

  public MadAtlas.Item GetItem(string guid)
  {
    this.Refresh();
    return this.map.ContainsKey(guid) ? this.map[guid] : (MadAtlas.Item) null;
  }

  public void ClearItems()
  {
    this.items.Clear();
    this.map.Clear();
  }

  public List<MadAtlas.Item> ListItems() => this.items;

  public List<string> ListItemNames()
  {
    return this.items.Select<MadAtlas.Item, string>((Func<MadAtlas.Item, string>) (item => item.name)).ToList<string>();
  }

  public List<string> ListItemGUIDs()
  {
    return this.items.Select<MadAtlas.Item, string>((Func<MadAtlas.Item, string>) (item => item.textureGUID)).ToList<string>();
  }

  private void Refresh()
  {
    if (this.map.Count == this.items.Count)
      return;
    this.map.Clear();
    foreach (MadAtlas.Item obj in this.items)
      this.map[obj.textureGUID] = obj;
  }

  [Serializable]
  public class Item
  {
    public string name;
    public Rect region;
    public int pixelsWidth;
    public int pixelsHeight;
    public string textureGUID;
  }
}
