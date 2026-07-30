// Decompiled with JetBrains decompiler
// Type: Protos.GetCurrentShowCharacterResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class GetCurrentShowCharacterResponse : 
  IMessage<GetCurrentShowCharacterResponse>,
  IMessage,
  IEquatable<GetCurrentShowCharacterResponse>,
  IDeepCloneable<GetCurrentShowCharacterResponse>
{
  private static readonly MessageParser<GetCurrentShowCharacterResponse> _parser = new MessageParser<GetCurrentShowCharacterResponse>((Func<GetCurrentShowCharacterResponse>) (() => new GetCurrentShowCharacterResponse()));
  private UnknownFieldSet _unknownFields;
  public const int CharacterIDFieldNumber = 1;
  private int characterID_;

  [DebuggerNonUserCode]
  public static MessageParser<GetCurrentShowCharacterResponse> Parser
  {
    get => GetCurrentShowCharacterResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[126];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetCurrentShowCharacterResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetCurrentShowCharacterResponse()
  {
  }

  [DebuggerNonUserCode]
  public GetCurrentShowCharacterResponse(GetCurrentShowCharacterResponse other)
    : this()
  {
    this.characterID_ = other.characterID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetCurrentShowCharacterResponse Clone() => new GetCurrentShowCharacterResponse(this);

  [DebuggerNonUserCode]
  public int CharacterID
  {
    get => this.characterID_;
    set => this.characterID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other)
  {
    return this.Equals(other as GetCurrentShowCharacterResponse);
  }

  [DebuggerNonUserCode]
  public bool Equals(GetCurrentShowCharacterResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.CharacterID == other.CharacterID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.CharacterID != 0)
      hashCode ^= this.CharacterID.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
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
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetCurrentShowCharacterResponse other)
  {
    if (other == null)
      return;
    if (other.CharacterID != 0)
      this.CharacterID = other.CharacterID;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 8U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.CharacterID = input.ReadInt32();
    }
  }
}
