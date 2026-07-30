// Decompiled with JetBrains decompiler
// Type: Protos.SceneRoomPlayerWeaponPlacementPush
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

public sealed class SceneRoomPlayerWeaponPlacementPush : 
  IMessage<SceneRoomPlayerWeaponPlacementPush>,
  IMessage,
  IEquatable<SceneRoomPlayerWeaponPlacementPush>,
  IDeepCloneable<SceneRoomPlayerWeaponPlacementPush>
{
  private static readonly MessageParser<SceneRoomPlayerWeaponPlacementPush> _parser = new MessageParser<SceneRoomPlayerWeaponPlacementPush>((Func<SceneRoomPlayerWeaponPlacementPush>) (() => new SceneRoomPlayerWeaponPlacementPush()));
  private UnknownFieldSet _unknownFields;
  public const int UIDFieldNumber = 1;
  private string uID_ = "";
  public const int WeaponPlacementFieldNumber = 2;
  private static readonly MapField<int, WeaponPlacementS>.Codec _map_weaponPlacement_codec = new MapField<int, WeaponPlacementS>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForMessage<WeaponPlacementS>(18U, WeaponPlacementS.Parser), 18U);
  private readonly MapField<int, WeaponPlacementS> weaponPlacement_ = new MapField<int, WeaponPlacementS>();
  public const int MRLevelFieldNumber = 3;
  private int mRLevel_;

  [DebuggerNonUserCode]
  public static MessageParser<SceneRoomPlayerWeaponPlacementPush> Parser
  {
    get => SceneRoomPlayerWeaponPlacementPush._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[121];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SceneRoomPlayerWeaponPlacementPush.Descriptor;
  }

  [DebuggerNonUserCode]
  public SceneRoomPlayerWeaponPlacementPush()
  {
  }

  [DebuggerNonUserCode]
  public SceneRoomPlayerWeaponPlacementPush(SceneRoomPlayerWeaponPlacementPush other)
    : this()
  {
    this.uID_ = other.uID_;
    this.weaponPlacement_ = other.weaponPlacement_.Clone();
    this.mRLevel_ = other.mRLevel_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SceneRoomPlayerWeaponPlacementPush Clone() => new SceneRoomPlayerWeaponPlacementPush(this);

  [DebuggerNonUserCode]
  public string UID
  {
    get => this.uID_;
    set => this.uID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public MapField<int, WeaponPlacementS> WeaponPlacement => this.weaponPlacement_;

  [DebuggerNonUserCode]
  public int MRLevel
  {
    get => this.mRLevel_;
    set => this.mRLevel_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other)
  {
    return this.Equals(other as SceneRoomPlayerWeaponPlacementPush);
  }

  [DebuggerNonUserCode]
  public bool Equals(SceneRoomPlayerWeaponPlacementPush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.UID != other.UID) && this.WeaponPlacement.Equals(other.WeaponPlacement) && this.MRLevel == other.MRLevel && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.UID.Length != 0)
      num ^= this.UID.GetHashCode();
    int hashCode = num ^ this.WeaponPlacement.GetHashCode();
    if (this.MRLevel != 0)
      hashCode ^= this.MRLevel.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.UID.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.UID);
    }
    this.weaponPlacement_.WriteTo(output, SceneRoomPlayerWeaponPlacementPush._map_weaponPlacement_codec);
    if (this.MRLevel != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.MRLevel);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.UID.Length != 0)
      num += 1 + CodedOutputStream.ComputeStringSize(this.UID);
    int size = num + this.weaponPlacement_.CalculateSize(SceneRoomPlayerWeaponPlacementPush._map_weaponPlacement_codec);
    if (this.MRLevel != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.MRLevel);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SceneRoomPlayerWeaponPlacementPush other)
  {
    if (other == null)
      return;
    if (other.UID.Length != 0)
      this.UID = other.UID;
    this.weaponPlacement_.Add((IDictionary<int, WeaponPlacementS>) other.weaponPlacement_);
    if (other.MRLevel != 0)
      this.MRLevel = other.MRLevel;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      switch (num)
      {
        case 10:
          this.UID = input.ReadString();
          continue;
        case 18:
          this.weaponPlacement_.AddEntriesFrom(input, SceneRoomPlayerWeaponPlacementPush._map_weaponPlacement_codec);
          continue;
        case 24:
          this.MRLevel = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
