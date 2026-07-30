// Decompiled with JetBrains decompiler
// Type: Protos.CheatAddEquipmentExpRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CheatAddEquipmentExpRequest : 
  IMessage<CheatAddEquipmentExpRequest>,
  IMessage,
  IEquatable<CheatAddEquipmentExpRequest>,
  IDeepCloneable<CheatAddEquipmentExpRequest>
{
  private static readonly MessageParser<CheatAddEquipmentExpRequest> _parser = new MessageParser<CheatAddEquipmentExpRequest>((Func<CheatAddEquipmentExpRequest>) (() => new CheatAddEquipmentExpRequest()));
  private UnknownFieldSet _unknownFields;
  public const int TypeFieldNumber = 1;
  private CheatType type_;
  public const int CharacterIDFieldNumber = 2;
  private long characterID_;
  public const int ValueFieldNumber = 3;
  private long value_;

  [DebuggerNonUserCode]
  public static MessageParser<CheatAddEquipmentExpRequest> Parser
  {
    get => CheatAddEquipmentExpRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CheatReflection.Descriptor.MessageTypes[4];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CheatAddEquipmentExpRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public CheatAddEquipmentExpRequest()
  {
  }

  [DebuggerNonUserCode]
  public CheatAddEquipmentExpRequest(CheatAddEquipmentExpRequest other)
    : this()
  {
    this.type_ = other.type_;
    this.characterID_ = other.characterID_;
    this.value_ = other.value_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CheatAddEquipmentExpRequest Clone() => new CheatAddEquipmentExpRequest(this);

  [DebuggerNonUserCode]
  public CheatType Type
  {
    get => this.type_;
    set => this.type_ = value;
  }

  [DebuggerNonUserCode]
  public long CharacterID
  {
    get => this.characterID_;
    set => this.characterID_ = value;
  }

  [DebuggerNonUserCode]
  public long Value
  {
    get => this.value_;
    set => this.value_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CheatAddEquipmentExpRequest);

  [DebuggerNonUserCode]
  public bool Equals(CheatAddEquipmentExpRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Type == other.Type && this.CharacterID == other.CharacterID && this.Value == other.Value && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    if (this.Type != CheatType.Empty)
      hashCode1 ^= this.Type.GetHashCode();
    long characterId;
    if (this.CharacterID != 0L)
    {
      int num = hashCode1;
      characterId = this.CharacterID;
      int hashCode2 = characterId.GetHashCode();
      hashCode1 = num ^ hashCode2;
    }
    if (this.Value != 0L)
    {
      int num = hashCode1;
      characterId = this.Value;
      int hashCode3 = characterId.GetHashCode();
      hashCode1 = num ^ hashCode3;
    }
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Type != CheatType.Empty)
    {
      output.WriteRawTag((byte) 8);
      output.WriteEnum((int) this.Type);
    }
    if (this.CharacterID != 0L)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt64(this.CharacterID);
    }
    if (this.Value != 0L)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt64(this.Value);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Type != CheatType.Empty)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.Type);
    if (this.CharacterID != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.CharacterID);
    if (this.Value != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.Value);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CheatAddEquipmentExpRequest other)
  {
    if (other == null)
      return;
    if (other.Type != CheatType.Empty)
      this.Type = other.Type;
    if (other.CharacterID != 0L)
      this.CharacterID = other.CharacterID;
    if (other.Value != 0L)
      this.Value = other.Value;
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
          this.Type = (CheatType) input.ReadEnum();
          continue;
        case 16 /*0x10*/:
          this.CharacterID = input.ReadInt64();
          continue;
        case 24:
          this.Value = input.ReadInt64();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
