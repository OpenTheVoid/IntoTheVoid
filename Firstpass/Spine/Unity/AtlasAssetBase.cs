// Decompiled with JetBrains decompiler
// Type: Spine.Unity.AtlasAssetBase
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Spine.Unity;

public abstract class AtlasAssetBase : ScriptableObject
{
  public abstract Material PrimaryMaterial { get; }

  public abstract IEnumerable<Material> Materials { get; }

  public abstract int MaterialCount { get; }

  public abstract bool IsLoaded { get; }

  public abstract void Clear();

  public abstract Atlas GetAtlas();
}
