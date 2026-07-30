// Decompiled with JetBrains decompiler
// Type: Protos.ChangeSquadResponse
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

public sealed class ChangeSquadResponse : 
  IMessage<ChangeSquadResponse>,
  IMessage,
  IEquatable<ChangeSquadResponse>,
  IDeepCloneable<ChangeSquadResponse>
{
  private static readonly MessageParser<ChangeSquadResponse> _parser = new MessageParser<ChangeSquadResponse>((Func<ChangeSquadResponse>) (() => new ChangeSquadResponse()));
  private UnknownFieldSet _unknownFields;
  public const int SquadIDFieldNumber = 1;
  private int squadID_;
  public const int SquadsFieldNumber = 2;
  private static readonly MapField<int, SquadEntity>.Codec _map_squads_codec = new MapField<int, SquadEntity>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForMessage<SquadEntity>(18U, SquadEntity.Parser), 18U);
  private readonly MapField<int, SquadEntity> squads_ = new MapField<int, SquadEntity>();
  public const int WheelsFieldNumber = 3;
  private static readonly MapField<int, SquadInWheel>.Codec _map_wheels_codec = new MapField<int, SquadInWheel>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForMessage<SquadInWheel>(18U, SquadInWheel.Parser), 26U);
  private readonly MapField<int, SquadInWheel> wheels_ = new MapField<int, SquadInWheel>();

  [DebuggerNonUserCode]
  public static MessageParser<ChangeSquadResponse> Parser => ChangeSquadResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[28];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ChangeSquadResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ChangeSquadResponse()
  {
  }

  [DebuggerNonUserCode]
  public ChangeSquadResponse(ChangeSquadResponse other)
    : this()
  {
    this.squadID_ = other.squadID_;
    this.squads_ = other.squads_.Clone();
    this.wheels_ = other.wheels_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ChangeSquadResponse Clone() => new ChangeSquadResponse(this);

  [DebuggerNonUserCode]
  public int SquadID
  {
    get => this.squadID_;
    set => this.squadID_ = value;
  }

  [DebuggerNonUserCode]
  public MapField<int, SquadEntity> Squads => this.squads_;

  [DebuggerNonUserCode]
  public MapField<int, SquadInWheel> Wheels => this.wheels_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ChangeSquadResponse);

  [DebuggerNonUserCode]
  public bool Equals(ChangeSquadResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.SquadID == other.SquadID && this.Squads.Equals(other.Squads) && this.Wheels.Equals(other.Wheels) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.SquadID != 0)
      num ^= this.SquadID.GetHashCode();
    int hashCode = num ^ this.Squads.GetHashCode() ^ this.Wheels.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.SquadID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.SquadID);
    }
    this.squads_.WriteTo(output, ChangeSquadResponse._map_squads_codec);
    this.wheels_.WriteTo(output, ChangeSquadResponse._map_wheels_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.SquadID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.SquadID);
    int size = num + this.squads_.CalculateSize(ChangeSquadResponse._map_squads_codec) + this.wheels_.CalculateSize(ChangeSquadResponse._map_wheels_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ChangeSquadResponse other)
  {
    if (other == null)
      return;
    if (other.SquadID != 0)
      this.SquadID = other.SquadID;
    this.squads_.Add((IDictionary<int, SquadEntity>) other.squads_);
    this.wheels_.Add((IDictionary<int, SquadInWheel>) other.wheels_);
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
          this.SquadID = input.ReadInt32();
          continue;
        case 18:
          this.squads_.AddEntriesFrom(input, ChangeSquadResponse._map_squads_codec);
          continue;
        case 26:
          this.wheels_.AddEntriesFrom(input, ChangeSquadResponse._map_wheels_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
