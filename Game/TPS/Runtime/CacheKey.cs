// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CacheKey
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace TPS.RunTime;

public struct CacheKey : IEquatable<CacheKey>
{
  private readonly int _templateHash;
  private readonly int _objectID;
  private readonly int _dynamicsID;
  private readonly int _networkID;
  private readonly int _skillIndex;
  private readonly int _contextHash;
  private readonly int _hashCode;

  public CacheKey(string template, AudioContext context)
  {
    this._templateHash = template != null ? template.GetHashCode() : 0;
    this._objectID = context.ObjectID;
    this._dynamicsID = context.DynamicsID;
    this._networkID = context.NetworkID;
    this._skillIndex = context.SkillIndex;
    this._contextHash = CacheKey.ComputeContextHash(context);
    this._hashCode = (((((17 * 31 /*0x1F*/ + this._templateHash) * 31 /*0x1F*/ + this._objectID) * 31 /*0x1F*/ + this._dynamicsID) * 31 /*0x1F*/ + this._networkID) * 31 /*0x1F*/ + this._skillIndex) * 31 /*0x1F*/ + this._contextHash;
  }

  private static int ComputeContextHash(AudioContext context)
  {
    int contextHash = ((17 * 31 /*0x1F*/ + context.FrameID) * 31 /*0x1F*/ + context.Index) * 31 /*0x1F*/ + context.MagazineIndex;
    if (!string.IsNullOrEmpty(context.CharacterName))
      contextHash = contextHash * 31 /*0x1F*/ + context.CharacterName.GetHashCode();
    if (!string.IsNullOrEmpty(context.KnotName))
      contextHash = contextHash * 31 /*0x1F*/ + context.KnotName.GetHashCode();
    if (context.SurfaceType.HasValue)
      contextHash = (int) (contextHash * 31 /*0x1F*/ + context.SurfaceType.Value);
    if (context.MaterialType.HasValue)
      contextHash = (int) (contextHash * 31 /*0x1F*/ + context.MaterialType.Value);
    return contextHash;
  }

  public bool Equals(CacheKey other)
  {
    return this._templateHash == other._templateHash && this._objectID == other._objectID && this._dynamicsID == other._dynamicsID && this._networkID == other._networkID && this._skillIndex == other._skillIndex && this._contextHash == other._contextHash;
  }

  public override bool Equals(object obj) => obj is CacheKey other && this.Equals(other);

  public override int GetHashCode() => this._hashCode;

  public static bool operator ==(CacheKey left, CacheKey right) => left.Equals(right);

  public static bool operator !=(CacheKey left, CacheKey right) => !left.Equals(right);
}
