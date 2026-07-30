// Decompiled with JetBrains decompiler
// Type: PetSkinColorAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using Sirenix.Serialization;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
[CreateAssetMenu(fileName = "PetSkinColorAsset", menuName = "Game/Color/PetSkinColorAsset")]
public class PetSkinColorAsset : SerializedScriptableObject
{
  public PetSkinColorAsset.MaterialPropertyNames PropertyNames = new PetSkinColorAsset.MaterialPropertyNames();
  public List<PetSkinColorAsset.PetColorScheme> Schemes = new List<PetSkinColorAsset.PetColorScheme>(20);

  public PetSkinColorAsset.PetColorScheme GetColorScheme(int index)
  {
    if (this.Schemes == null || this.Schemes.Count == 0)
      return (PetSkinColorAsset.PetColorScheme) null;
    return index < 0 || index >= this.Schemes.Count ? (PetSkinColorAsset.PetColorScheme) null : this.Schemes[index];
  }

  public Color GetParticleColor(int index)
  {
    return this.Schemes == null || this.Schemes.Count == 0 || index < 0 || index >= this.Schemes.Count ? Color.clear : this.Schemes[index].ParticleColor;
  }

  public void ApplyToMaterial(int index, Material material)
  {
    this.GetColorScheme(index)?.Apply(material, this.PropertyNames);
  }

  public void ApplyToMaterial(int index, MaterialPropertyBlock block)
  {
    this.GetColorScheme(index)?.Apply(block, this.PropertyNames);
  }

  public void ApplyEmissionToMaterial(int index, MaterialPropertyBlock block)
  {
    this.GetColorScheme(index)?.ApplyEmission(block, this.PropertyNames);
  }

  public void SetScheme(
    int index,
    Color a,
    Color b,
    Color c,
    Color d,
    Color e,
    Color f,
    Color g)
  {
    if (index < 0 || index >= 20)
    {
      LogManager.LogError($"宠物颜色配置索引越界: index={index}, 合法范围[0,19]");
    }
    else
    {
      if (this.Schemes == null)
        this.Schemes = new List<PetSkinColorAsset.PetColorScheme>(20);
      while (this.Schemes.Count <= index)
        this.Schemes.Add(new PetSkinColorAsset.PetColorScheme()
        {
          Index = this.Schemes.Count
        });
      PetSkinColorAsset.PetColorScheme petColorScheme1 = this.Schemes[index];
      if (petColorScheme1 == null)
        petColorScheme1 = new PetSkinColorAsset.PetColorScheme()
        {
          Index = index
        };
      PetSkinColorAsset.PetColorScheme petColorScheme2 = petColorScheme1;
      petColorScheme2.ColorA = a;
      petColorScheme2.ColorB = b;
      petColorScheme2.ColorC = c;
      petColorScheme2.ColorD = d;
      petColorScheme2.ColorE = e;
      petColorScheme2.ColorF = f;
      petColorScheme2.ColorG = g;
      this.Schemes[index] = petColorScheme2;
    }
  }

  public void SetEmission(int index, Color emission)
  {
    if (index < 0 || index >= 20)
    {
      LogManager.LogError($"宠物颜色配置索引越界: index={index}, 合法范围[0,19]");
    }
    else
    {
      if (this.Schemes == null)
        this.Schemes = new List<PetSkinColorAsset.PetColorScheme>(20);
      while (this.Schemes.Count <= index)
        this.Schemes.Add(new PetSkinColorAsset.PetColorScheme()
        {
          Index = this.Schemes.Count
        });
      PetSkinColorAsset.PetColorScheme petColorScheme1 = this.Schemes[index];
      if (petColorScheme1 == null)
        petColorScheme1 = new PetSkinColorAsset.PetColorScheme()
        {
          Index = index
        };
      PetSkinColorAsset.PetColorScheme petColorScheme2 = petColorScheme1;
      petColorScheme2.EmissionColor = emission;
      this.Schemes[index] = petColorScheme2;
    }
  }

  public void SetParticleColor(int index, Color particle)
  {
    if (index < 0 || index >= 20)
    {
      LogManager.LogError($"宠物颜色配置索引越界: index={index}, 合法范围[0,19]");
    }
    else
    {
      if (this.Schemes == null)
        this.Schemes = new List<PetSkinColorAsset.PetColorScheme>(20);
      while (this.Schemes.Count <= index)
        this.Schemes.Add(new PetSkinColorAsset.PetColorScheme()
        {
          Index = this.Schemes.Count
        });
      PetSkinColorAsset.PetColorScheme petColorScheme1 = this.Schemes[index];
      if (petColorScheme1 == null)
        petColorScheme1 = new PetSkinColorAsset.PetColorScheme()
        {
          Index = index
        };
      PetSkinColorAsset.PetColorScheme petColorScheme2 = petColorScheme1;
      petColorScheme2.ParticleColor = particle;
      this.Schemes[index] = petColorScheme2;
    }
  }

  public void SetPropertyNames(PetSkinColorAsset.MaterialPropertyNames names)
  {
    if (names == null)
      return;
    this.PropertyNames = names;
  }

  [Serializable]
  public class MaterialPropertyNames
  {
    [OdinSerialize]
    public string ColorA = "_ColorA";
    [OdinSerialize]
    public string ColorB = "_ColorB";
    [OdinSerialize]
    public string ColorC = "_ColorC";
    [OdinSerialize]
    public string ColorD = "_ColorD";
    [OdinSerialize]
    public string ColorE = "_ColorE";
    [OdinSerialize]
    public string ColorF = "_ColorF";
    [OdinSerialize]
    public string ColorG = "_ColorG";
    [OdinSerialize]
    public string Emission = "_EmissionColor";
  }

  [Serializable]
  public class PetColorScheme
  {
    [OdinSerialize]
    public int Index;
    [OdinSerialize]
    public Color ColorA = Color.white;
    [OdinSerialize]
    public Color ColorB = Color.white;
    [OdinSerialize]
    public Color ColorC = Color.white;
    [OdinSerialize]
    public Color ColorD = Color.white;
    [OdinSerialize]
    public Color ColorE = Color.white;
    [OdinSerialize]
    public Color ColorF = Color.white;
    [OdinSerialize]
    public Color ColorG = Color.white;
    [OdinSerialize]
    [ColorUsage(true, true)]
    public Color EmissionColor = Color.black;
    [OdinSerialize]
    [ColorUsage(true, true)]
    public Color ParticleColor = Color.black;

    public void Apply(Material mat, PetSkinColorAsset.MaterialPropertyNames names)
    {
      if ((UnityEngine.Object) mat == (UnityEngine.Object) null || names == null)
        return;
      PetSkinColorAsset.PetColorScheme.TrySet(mat, names.ColorA, this.ColorA);
      PetSkinColorAsset.PetColorScheme.TrySet(mat, names.ColorB, this.ColorB);
      PetSkinColorAsset.PetColorScheme.TrySet(mat, names.ColorC, this.ColorC);
      PetSkinColorAsset.PetColorScheme.TrySet(mat, names.ColorD, this.ColorD);
      PetSkinColorAsset.PetColorScheme.TrySet(mat, names.ColorE, this.ColorE);
      PetSkinColorAsset.PetColorScheme.TrySet(mat, names.ColorF, this.ColorF);
      PetSkinColorAsset.PetColorScheme.TrySet(mat, names.ColorG, this.ColorG);
      PetSkinColorAsset.PetColorScheme.TrySet(mat, names.Emission, this.EmissionColor);
    }

    public void Apply(MaterialPropertyBlock mat, PetSkinColorAsset.MaterialPropertyNames names)
    {
      if (mat == null || names == null)
        return;
      PetSkinColorAsset.PetColorScheme.TrySet(mat, names.ColorA, this.ColorA);
      PetSkinColorAsset.PetColorScheme.TrySet(mat, names.ColorB, this.ColorB);
      PetSkinColorAsset.PetColorScheme.TrySet(mat, names.ColorC, this.ColorC);
      PetSkinColorAsset.PetColorScheme.TrySet(mat, names.ColorD, this.ColorD);
      PetSkinColorAsset.PetColorScheme.TrySet(mat, names.ColorE, this.ColorE);
      PetSkinColorAsset.PetColorScheme.TrySet(mat, names.ColorF, this.ColorF);
      PetSkinColorAsset.PetColorScheme.TrySet(mat, names.ColorG, this.ColorG);
    }

    public void ApplyEmission(
      MaterialPropertyBlock mat,
      PetSkinColorAsset.MaterialPropertyNames names)
    {
      PetSkinColorAsset.PetColorScheme.TrySet(mat, names.Emission, this.EmissionColor);
    }

    private static void TrySet(Material m, string prop, Color v)
    {
      if (string.IsNullOrEmpty(prop) || !m.HasProperty(prop))
        return;
      m.SetColor(prop, v);
    }

    private static void TrySet(MaterialPropertyBlock m, string prop, Color v)
    {
      if (string.IsNullOrEmpty(prop))
        return;
      m.SetColor(prop, v);
    }
  }
}
