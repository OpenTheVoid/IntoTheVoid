// Decompiled with JetBrains decompiler
// Type: Spine.Atlas
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

#nullable disable
namespace Spine;

public class Atlas : IEnumerable<AtlasRegion>, IEnumerable
{
  private readonly List<AtlasPage> pages = new List<AtlasPage>();
  private List<AtlasRegion> regions = new List<AtlasRegion>();
  private TextureLoader textureLoader;

  public IEnumerator<AtlasRegion> GetEnumerator()
  {
    return (IEnumerator<AtlasRegion>) this.regions.GetEnumerator();
  }

  IEnumerator IEnumerable.GetEnumerator() => (IEnumerator) this.regions.GetEnumerator();

  public Atlas(TextReader reader, string dir, TextureLoader textureLoader)
  {
    this.Load(reader, dir, textureLoader);
  }

  public Atlas(List<AtlasPage> pages, List<AtlasRegion> regions)
  {
    this.pages = pages;
    this.regions = regions;
    this.textureLoader = (TextureLoader) null;
  }

  private void Load(TextReader reader, string imagesDir, TextureLoader textureLoader)
  {
    this.textureLoader = textureLoader != null ? textureLoader : throw new ArgumentNullException(nameof (textureLoader), "textureLoader cannot be null.");
    string[] tuple = new string[4];
    AtlasPage page = (AtlasPage) null;
    while (true)
    {
      string path2 = reader.ReadLine();
      if (path2 != null)
      {
        if (path2.Trim().Length == 0)
          page = (AtlasPage) null;
        else if (page == null)
        {
          page = new AtlasPage();
          page.name = path2;
          if (Atlas.ReadTuple(reader, tuple) == 2)
          {
            page.width = int.Parse(tuple[0], (IFormatProvider) CultureInfo.InvariantCulture);
            page.height = int.Parse(tuple[1], (IFormatProvider) CultureInfo.InvariantCulture);
            Atlas.ReadTuple(reader, tuple);
          }
          page.format = (Format) Enum.Parse(typeof (Format), tuple[0], false);
          Atlas.ReadTuple(reader, tuple);
          page.minFilter = (TextureFilter) Enum.Parse(typeof (TextureFilter), tuple[0], false);
          page.magFilter = (TextureFilter) Enum.Parse(typeof (TextureFilter), tuple[1], false);
          string str = Atlas.ReadValue(reader);
          page.uWrap = TextureWrap.ClampToEdge;
          page.vWrap = TextureWrap.ClampToEdge;
          switch (str)
          {
            case "x":
              page.uWrap = TextureWrap.Repeat;
              break;
            case "y":
              page.vWrap = TextureWrap.Repeat;
              break;
            case "xy":
              page.uWrap = page.vWrap = TextureWrap.Repeat;
              break;
          }
          textureLoader.Load(page, Path.Combine(imagesDir, path2));
          this.pages.Add(page);
        }
        else
        {
          AtlasRegion atlasRegion = new AtlasRegion();
          atlasRegion.name = path2;
          atlasRegion.page = page;
          atlasRegion.rotate = bool.Parse(Atlas.ReadValue(reader));
          Atlas.ReadTuple(reader, tuple);
          int num1 = int.Parse(tuple[0], (IFormatProvider) CultureInfo.InvariantCulture);
          int num2 = int.Parse(tuple[1], (IFormatProvider) CultureInfo.InvariantCulture);
          Atlas.ReadTuple(reader, tuple);
          int num3 = int.Parse(tuple[0], (IFormatProvider) CultureInfo.InvariantCulture);
          int num4 = int.Parse(tuple[1], (IFormatProvider) CultureInfo.InvariantCulture);
          atlasRegion.u = (float) num1 / (float) page.width;
          atlasRegion.v = (float) num2 / (float) page.height;
          if (atlasRegion.rotate)
          {
            atlasRegion.u2 = (float) (num1 + num4) / (float) page.width;
            atlasRegion.v2 = (float) (num2 + num3) / (float) page.height;
          }
          else
          {
            atlasRegion.u2 = (float) (num1 + num3) / (float) page.width;
            atlasRegion.v2 = (float) (num2 + num4) / (float) page.height;
          }
          atlasRegion.x = num1;
          atlasRegion.y = num2;
          atlasRegion.width = Math.Abs(num3);
          atlasRegion.height = Math.Abs(num4);
          if (Atlas.ReadTuple(reader, tuple) == 4)
          {
            atlasRegion.splits = new int[4]
            {
              int.Parse(tuple[0], (IFormatProvider) CultureInfo.InvariantCulture),
              int.Parse(tuple[1], (IFormatProvider) CultureInfo.InvariantCulture),
              int.Parse(tuple[2], (IFormatProvider) CultureInfo.InvariantCulture),
              int.Parse(tuple[3], (IFormatProvider) CultureInfo.InvariantCulture)
            };
            if (Atlas.ReadTuple(reader, tuple) == 4)
            {
              atlasRegion.pads = new int[4]
              {
                int.Parse(tuple[0], (IFormatProvider) CultureInfo.InvariantCulture),
                int.Parse(tuple[1], (IFormatProvider) CultureInfo.InvariantCulture),
                int.Parse(tuple[2], (IFormatProvider) CultureInfo.InvariantCulture),
                int.Parse(tuple[3], (IFormatProvider) CultureInfo.InvariantCulture)
              };
              Atlas.ReadTuple(reader, tuple);
            }
          }
          atlasRegion.originalWidth = int.Parse(tuple[0], (IFormatProvider) CultureInfo.InvariantCulture);
          atlasRegion.originalHeight = int.Parse(tuple[1], (IFormatProvider) CultureInfo.InvariantCulture);
          Atlas.ReadTuple(reader, tuple);
          atlasRegion.offsetX = (float) int.Parse(tuple[0], (IFormatProvider) CultureInfo.InvariantCulture);
          atlasRegion.offsetY = (float) int.Parse(tuple[1], (IFormatProvider) CultureInfo.InvariantCulture);
          atlasRegion.index = int.Parse(Atlas.ReadValue(reader), (IFormatProvider) CultureInfo.InvariantCulture);
          this.regions.Add(atlasRegion);
        }
      }
      else
        break;
    }
  }

  private static string ReadValue(TextReader reader)
  {
    string str = reader.ReadLine();
    int num = str.IndexOf(':');
    return num != -1 ? str.Substring(num + 1).Trim() : throw new Exception("Invalid line: " + str);
  }

  private static int ReadTuple(TextReader reader, string[] tuple)
  {
    string str = reader.ReadLine();
    int num1 = str.IndexOf(':');
    if (num1 == -1)
      throw new Exception("Invalid line: " + str);
    int index = 0;
    int startIndex = num1 + 1;
    for (; index < 3; ++index)
    {
      int num2 = str.IndexOf(',', startIndex);
      if (num2 != -1)
      {
        tuple[index] = str.Substring(startIndex, num2 - startIndex).Trim();
        startIndex = num2 + 1;
      }
      else
        break;
    }
    tuple[index] = str.Substring(startIndex).Trim();
    return index + 1;
  }

  public void FlipV()
  {
    int index = 0;
    for (int count = this.regions.Count; index < count; ++index)
    {
      AtlasRegion region = this.regions[index];
      region.v = 1f - region.v;
      region.v2 = 1f - region.v2;
    }
  }

  public AtlasRegion FindRegion(string name)
  {
    int index = 0;
    for (int count = this.regions.Count; index < count; ++index)
    {
      if (this.regions[index].name == name)
        return this.regions[index];
    }
    return (AtlasRegion) null;
  }

  public void Dispose()
  {
    if (this.textureLoader == null)
      return;
    int index = 0;
    for (int count = this.pages.Count; index < count; ++index)
      this.textureLoader.Unload(this.pages[index].rendererObject);
  }
}
