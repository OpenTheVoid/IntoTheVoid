// Decompiled with JetBrains decompiler
// Type: Protos.CharacterRareUpResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CharacterRareUpResponse : 
  IMessage<CharacterRareUpResponse>,
  IMessage,
  IEquatable<CharacterRareUpResponse>,
  IDeepCloneable<CharacterRareUpResponse>
{
  private static readonly MessageParser<CharacterRareUpResponse> _parser = new MessageParser<CharacterRareUpResponse>((Func<CharacterRareUpResponse>) (() => new CharacterRareUpResponse()));
  private UnknownFieldSet _unknownFields;
  public const int CharacterIDFieldNumber = 1;
  private int characterID_;
  public const int RareLvFieldNumber = 2;
  private int rareLv_;
  public const int RareIndexFieldNumber = 3;
  private int rareIndex_;

  [DebuggerNonUserCode]
  public static MessageParser<CharacterRareUpResponse> Parser => CharacterRareUpResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[119];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CharacterRareUpResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public CharacterRareUpResponse()
  {
  }

  [DebuggerNonUserCode]
  public CharacterRareUpResponse(CharacterRareUpResponse other)
    : this()
  {
    this.characterID_ = other.characterID_;
    this.rareLv_ = other.rareLv_;
    this.rareIndex_ = other.rareIndex_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CharacterRareUpResponse Clone() => new CharacterRareUpResponse(this);

  [DebuggerNonUserCode]
  public int CharacterID
  {
    get => this.characterID_;
    set => this.characterID_ = value;
  }

  [DebuggerNonUserCode]
  public int RareLv
  {
    get => this.rareLv_;
    set => this.rareLv_ = value;
  }

  [DebuggerNonUserCode]
  public int RareIndex
  {
    get => this.rareIndex_;
    set => this.rareIndex_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CharacterRareUpResponse);

  [DebuggerNonUserCode]
  public bool Equals(CharacterRareUpResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.CharacterID == other.CharacterID && this.RareLv == other.RareLv && this.RareIndex == other.RareIndex && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.CharacterID != 0)
    {
      int num2 = hashCode1;
      num1 = this.CharacterID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.RareLv != 0)
    {
      int num3 = hashCode1;
      num1 = this.RareLv;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.RareIndex != 0)
    {
      int num4 = hashCode1;
      num1 = this.RareIndex;
      int hashCode4 = num1.GetHashCode();
      hashCode1 = num4 ^ hashCode4;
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
    if (this.CharacterID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.CharacterID);
    }
    if (this.RareLv != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.RareLv);
    }
    if (this.RareIndex != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.RareIndex);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.CharacterID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.CharacterID);
    if (this.RareLv != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.RareLv);
    if (this.RareIndex != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.RareIndex);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CharacterRareUpResponse other)
  {
    if (other == null)
      return;
    if (other.CharacterID != 0)
      this.CharacterID = other.CharacterID;
    if (other.RareLv != 0)
      this.RareLv = other.RareLv;
    if (other.RareIndex != 0)
      this.RareIndex = other.RareIndex;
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
          this.CharacterID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.RareLv = input.ReadInt32();
          continue;
        case 24:
          this.RareIndex = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
