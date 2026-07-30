// Decompiled with JetBrains decompiler
// Type: ArtIsDark.ShaderKeywordsTool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

#nullable disable
namespace ArtIsDark;

public class ShaderKeywordsTool : MonoBehaviour
{
  public string[] _skipProperties = new string[21]
  {
    "surface",
    "ARB_precision_hint_fastest",
    "lambert",
    "surf",
    "skip_variants",
    ".",
    "target",
    "vert",
    "frag",
    "vertex",
    "gles",
    "glsl",
    "BlinnPhong",
    "exclude_renderers",
    "nomrt",
    "fragment",
    "geometry",
    "hull",
    "domain",
    "only_renderers",
    "enable_d3d11_debug_symbols"
  };
  public string[] _skipKeys = new string[23]
  {
    "#pragma",
    "shader_feature",
    "multi_compile",
    "addshadow",
    "fullforwardshadows",
    "tessellate:TessFunction",
    "exclude_path:deferred",
    "exclude_path:forward",
    "exclude_path:prepass",
    "noshadow",
    "noambient",
    "novertexlights",
    "nolightmap",
    "nodynlightmap",
    "nodirlightmap",
    "nofog",
    "nometa",
    "noforwardadd",
    "softvegetation",
    "interpolateview",
    "halfasview",
    "approxview",
    "dualforward"
  };
  public List<string> globalKeywordsFound = new List<string>();
  public int materialKeywordsFound;
  public int materialsFound;
  public string globalKeywords;
  private List<string> keywordsFound = new List<string>();
  public bool showProjectKeywords;
  public bool showProjectShaders;
  public List<ShaderKeywords> shaderKeywordsList = new List<ShaderKeywords>();

  protected void Awake()
  {
    int length1 = this._skipProperties.Length;
    for (int index = 0; index < length1; ++index)
      this._skipProperties[index] = this._skipProperties[index].ToLower();
    int length2 = this._skipKeys.Length;
    for (int index = 0; index < length2; ++index)
      this._skipKeys[index] = this._skipKeys[index].ToLower();
  }

  public void scanForKeywords()
  {
    this.globalKeywords = "";
    this.globalKeywordsFound.Clear();
    this.keywordsFound.Clear();
    this.shaderKeywordsList.Clear();
    this.materialsFound = 0;
    this.materialKeywordsFound = 0;
    List<string> list = ((IEnumerable<string>) Directory.GetFiles(Application.dataPath, "*.shader", SearchOption.AllDirectories)).ToList<string>();
    int count1 = list.Count;
    for (int index = 0; index < count1; ++index)
      this.findKeywords(list[index]);
    int count2 = this.globalKeywordsFound.Count;
    for (int index = 0; index < count2; ++index)
      this.globalKeywords = $"{this.globalKeywords}{this.globalKeywordsFound[index]} ";
    this.countMaterialKeywords();
  }

  private void findKeywords(string file)
  {
    string[] strArray1 = File.ReadAllLines(file);
    int length1 = strArray1.Length;
    this.keywordsFound.Clear();
    for (int index1 = 0; index1 < length1; ++index1)
    {
      string str = strArray1[index1];
      int startIndex = str.IndexOf("#pragma");
      if (startIndex != -1)
      {
        string s = str.Substring(startIndex, str.Length - startIndex).TrimStart().TrimEnd();
        if (!this.skipProperties(s))
        {
          string[] strArray2 = s.Split(' ', StringSplitOptions.None);
          int length2 = strArray2.Length;
          for (int index2 = 0; index2 < length2; ++index2)
          {
            if (!this.skipKeys(strArray2[index2]))
            {
              if (!this.keywordsFound.Contains(strArray2[index2]))
                this.keywordsFound.Add(strArray2[index2]);
              if (!this.globalKeywordsFound.Contains(strArray2[index2]))
                this.globalKeywordsFound.Add(strArray2[index2]);
            }
          }
        }
      }
    }
    if (this.keywordsFound.Count <= 0)
      return;
    ShaderKeywords shaderKeywords = new ShaderKeywords();
    this.shaderKeywordsList.Add(shaderKeywords);
    int startIndex1 = file.LastIndexOf("\\") + 1;
    shaderKeywords.shaderName = file.Substring(startIndex1, file.Length - startIndex1 - 7);
    int startIndex2 = file.IndexOf("/Assets") + 1;
    shaderKeywords.path = file.Substring(startIndex2, file.Length - startIndex2);
    int count = this.keywordsFound.Count;
    for (int index = 0; index < count; ++index)
      shaderKeywords.keywordsUsedList.Add(this.keywordsFound[index]);
  }

  public bool skipProperties(string s)
  {
    int length = this._skipProperties.Length;
    for (int index = 0; index < length; ++index)
    {
      if (s.ToLower().IndexOf(this._skipProperties[index]) != -1)
        return true;
    }
    return false;
  }

  public bool skipKeys(string s)
  {
    if (s == "_" || s == "__" || s == "___")
      return true;
    int length = this._skipKeys.Length;
    for (int index = 0; index < length; ++index)
    {
      if (s.ToLower().IndexOf(this._skipKeys[index]) != -1)
        return true;
    }
    return false;
  }

  public void countMaterialKeywords()
  {
    List<string> list = ((IEnumerable<string>) Directory.GetFiles(Application.dataPath, "*.mat", SearchOption.AllDirectories)).ToList<string>();
    int count = list.Count;
    for (int index = 0; index < count; ++index)
      this.checkMaterials(list[index], false);
  }

  public void removeMaterialKeywords()
  {
    List<string> list = ((IEnumerable<string>) Directory.GetFiles(Application.dataPath, "*.mat", SearchOption.AllDirectories)).ToList<string>();
    int count = list.Count;
    for (int index = 0; index < count; ++index)
      this.checkMaterials(list[index], true);
    this.materialsFound = 0;
    this.materialKeywordsFound = 0;
  }

  public void checkMaterials(string file, bool write)
  {
    bool flag = false;
    string[] contents = File.ReadAllLines(file);
    int length1 = contents.Length;
    for (int index1 = 0; index1 < length1; ++index1)
    {
      if (contents[index1].IndexOf("m_ShaderKeywords") != -1)
      {
        int num = contents[index1].IndexOf(":");
        if (num != -1 && contents[index1].Length > num + 1)
        {
          string str = contents[index1].Remove(num + 1);
          string[] strArray = contents[index1].TrimStart().TrimEnd().Split(' ', StringSplitOptions.None);
          int length2 = strArray.Length;
          for (int index2 = 1; index2 < length2; ++index2)
          {
            if (strArray[index2] != "" || strArray[index2] != " ")
            {
              if (this.globalKeywordsFound.Contains(strArray[index2]))
              {
                str = $"{str} {strArray[index2]}";
              }
              else
              {
                flag = true;
                ++this.materialKeywordsFound;
              }
            }
          }
          if (flag)
          {
            ++this.materialsFound;
            if (write)
              contents[index1] = str;
          }
        }
      }
    }
    if (!write)
      return;
    File.WriteAllLines(file, contents);
  }
}
