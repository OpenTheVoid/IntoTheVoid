// Decompiled with JetBrains decompiler
// Type: Protos.CharacterSquadInfoResponse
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

public sealed class CharacterSquadInfoResponse : 
  IMessage<CharacterSquadInfoResponse>,
  IMessage,
  IEquatable<CharacterSquadInfoResponse>,
  IDeepCloneable<CharacterSquadInfoResponse>
{
  private static readonly MessageParser<CharacterSquadInfoResponse> _parser = new MessageParser<CharacterSquadInfoResponse>((Func<CharacterSquadInfoResponse>) (() => new CharacterSquadInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int CurrentSquadIDFieldNumber = 1;
  private int currentSquadID_;
  public const int SquadInfoFieldNumber = 2;
  private static readonly FieldCodec<CharacterSquadFormat> _repeated_squadInfo_codec = FieldCodec.ForMessage<CharacterSquadFormat>(18U, CharacterSquadFormat.Parser);
  private readonly RepeatedField<CharacterSquadFormat> squadInfo_ = new RepeatedField<CharacterSquadFormat>();

  [DebuggerNonUserCode]
  public static MessageParser<CharacterSquadInfoResponse> Parser
  {
    get => CharacterSquadInfoResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[22];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CharacterSquadInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public CharacterSquadInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public CharacterSquadInfoResponse(CharacterSquadInfoResponse other)
    : this()
  {
    this.currentSquadID_ = other.currentSquadID_;
    this.squadInfo_ = other.squadInfo_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CharacterSquadInfoResponse Clone() => new CharacterSquadInfoResponse(this);

  [DebuggerNonUserCode]
  public int CurrentSquadID
  {
    get => this.currentSquadID_;
    set => this.currentSquadID_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<CharacterSquadFormat> SquadInfo => this.squadInfo_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CharacterSquadInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(CharacterSquadInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.CurrentSquadID == other.CurrentSquadID && this.squadInfo_.Equals(other.squadInfo_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.CurrentSquadID != 0)
      num ^= this.CurrentSquadID.GetHashCode();
    int hashCode = num ^ this.squadInfo_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.CurrentSquadID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.CurrentSquadID);
    }
    this.squadInfo_.WriteTo(output, CharacterSquadInfoResponse._repeated_squadInfo_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.CurrentSquadID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.CurrentSquadID);
    int size = num + this.squadInfo_.CalculateSize(CharacterSquadInfoResponse._repeated_squadInfo_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CharacterSquadInfoResponse other)
  {
    if (other == null)
      return;
    if (other.CurrentSquadID != 0)
      this.CurrentSquadID = other.CurrentSquadID;
    this.squadInfo_.Add((IEnumerable<CharacterSquadFormat>) other.squadInfo_);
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
          this.CurrentSquadID = input.ReadInt32();
          continue;
        case 18:
          this.squadInfo_.AddEntriesFrom(input, CharacterSquadInfoResponse._repeated_squadInfo_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
