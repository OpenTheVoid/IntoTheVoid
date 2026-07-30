// Decompiled with JetBrains decompiler
// Type: Protos.ChangeRogueSquadRequest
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

public sealed class ChangeRogueSquadRequest : 
  IMessage<ChangeRogueSquadRequest>,
  IMessage,
  IEquatable<ChangeRogueSquadRequest>,
  IDeepCloneable<ChangeRogueSquadRequest>
{
  private static readonly MessageParser<ChangeRogueSquadRequest> _parser = new MessageParser<ChangeRogueSquadRequest>((Func<ChangeRogueSquadRequest>) (() => new ChangeRogueSquadRequest()));
  private UnknownFieldSet _unknownFields;
  public const int LevelIDFieldNumber = 1;
  private int levelID_;
  public const int SquadsFieldNumber = 2;
  private static readonly MapField<int, SquadEntity>.Codec _map_squads_codec = new MapField<int, SquadEntity>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForMessage<SquadEntity>(18U, SquadEntity.Parser), 18U);
  private readonly MapField<int, SquadEntity> squads_ = new MapField<int, SquadEntity>();

  [DebuggerNonUserCode]
  public static MessageParser<ChangeRogueSquadRequest> Parser => ChangeRogueSquadRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[151];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ChangeRogueSquadRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public ChangeRogueSquadRequest()
  {
  }

  [DebuggerNonUserCode]
  public ChangeRogueSquadRequest(ChangeRogueSquadRequest other)
    : this()
  {
    this.levelID_ = other.levelID_;
    this.squads_ = other.squads_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ChangeRogueSquadRequest Clone() => new ChangeRogueSquadRequest(this);

  [DebuggerNonUserCode]
  public int LevelID
  {
    get => this.levelID_;
    set => this.levelID_ = value;
  }

  [DebuggerNonUserCode]
  public MapField<int, SquadEntity> Squads => this.squads_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ChangeRogueSquadRequest);

  [DebuggerNonUserCode]
  public bool Equals(ChangeRogueSquadRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.LevelID == other.LevelID && this.Squads.Equals(other.Squads) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.LevelID != 0)
      num ^= this.LevelID.GetHashCode();
    int hashCode = num ^ this.Squads.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.LevelID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.LevelID);
    }
    this.squads_.WriteTo(output, ChangeRogueSquadRequest._map_squads_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.LevelID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.LevelID);
    int size = num + this.squads_.CalculateSize(ChangeRogueSquadRequest._map_squads_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ChangeRogueSquadRequest other)
  {
    if (other == null)
      return;
    if (other.LevelID != 0)
      this.LevelID = other.LevelID;
    this.squads_.Add((IDictionary<int, SquadEntity>) other.squads_);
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
        case 8:
          this.LevelID = input.ReadInt32();
          continue;
        case 18:
          this.squads_.AddEntriesFrom(input, ChangeRogueSquadRequest._map_squads_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
