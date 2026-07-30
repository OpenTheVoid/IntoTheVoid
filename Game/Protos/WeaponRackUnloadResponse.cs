// Decompiled with JetBrains decompiler
// Type: Protos.WeaponRackUnloadResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;
using System.Collections.Generic;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class WeaponRackUnloadResponse : 
  IMessage<WeaponRackUnloadResponse>,
  IMessage,
  IEquatable<WeaponRackUnloadResponse>,
  IDeepCloneable<WeaponRackUnloadResponse>
{
  private static readonly MessageParser<WeaponRackUnloadResponse> _parser = new MessageParser<WeaponRackUnloadResponse>((Func<WeaponRackUnloadResponse>) (() => new WeaponRackUnloadResponse()));
  private UnknownFieldSet _unknownFields;
  public const int WeaponPlacementsFieldNumber = 1;
  private static readonly MapField<int, WeaponPlacement>.Codec _map_weaponPlacements_codec = new MapField<int, WeaponPlacement>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForMessage<WeaponPlacement>(18U, WeaponPlacement.Parser), 10U);
  private readonly MapField<int, WeaponPlacement> weaponPlacements_ = new MapField<int, WeaponPlacement>();

  [DebuggerNonUserCode]
  public static MessageParser<WeaponRackUnloadResponse> Parser => WeaponRackUnloadResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[193];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => WeaponRackUnloadResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public WeaponRackUnloadResponse()
  {
  }

  [DebuggerNonUserCode]
  public WeaponRackUnloadResponse(WeaponRackUnloadResponse other)
    : this()
  {
    this.weaponPlacements_ = other.weaponPlacements_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public WeaponRackUnloadResponse Clone() => new WeaponRackUnloadResponse(this);

  [DebuggerNonUserCode]
  public MapField<int, WeaponPlacement> WeaponPlacements => this.weaponPlacements_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as WeaponRackUnloadResponse);

  [DebuggerNonUserCode]
  public bool Equals(WeaponRackUnloadResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.WeaponPlacements.Equals(other.WeaponPlacements) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.WeaponPlacements.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.weaponPlacements_.WriteTo(output, WeaponRackUnloadResponse._map_weaponPlacements_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.weaponPlacements_.CalculateSize(WeaponRackUnloadResponse._map_weaponPlacements_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(WeaponRackUnloadResponse other)
  {
    if (other == null)
      return;
    this.weaponPlacements_.Add((IDictionary<int, WeaponPlacement>) other.weaponPlacements_);
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.weaponPlacements_.AddEntriesFrom(input, WeaponRackUnloadResponse._map_weaponPlacements_codec);
    }
  }
}
