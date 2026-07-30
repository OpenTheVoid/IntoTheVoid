// Decompiled with JetBrains decompiler
// Type: Protos.SetCurrentTowerSquadResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SetCurrentTowerSquadResponse : 
  IMessage<SetCurrentTowerSquadResponse>,
  IMessage,
  IEquatable<SetCurrentTowerSquadResponse>,
  IDeepCloneable<SetCurrentTowerSquadResponse>
{
  private static readonly MessageParser<SetCurrentTowerSquadResponse> _parser = new MessageParser<SetCurrentTowerSquadResponse>((Func<SetCurrentTowerSquadResponse>) (() => new SetCurrentTowerSquadResponse()));
  private UnknownFieldSet _unknownFields;
  public const int SquadIdxFieldNumber = 1;
  private int squadIdx_;

  [DebuggerNonUserCode]
  public static MessageParser<SetCurrentTowerSquadResponse> Parser
  {
    get => SetCurrentTowerSquadResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[39];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SetCurrentTowerSquadResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public SetCurrentTowerSquadResponse()
  {
  }

  [DebuggerNonUserCode]
  public SetCurrentTowerSquadResponse(SetCurrentTowerSquadResponse other)
    : this()
  {
    this.squadIdx_ = other.squadIdx_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SetCurrentTowerSquadResponse Clone() => new SetCurrentTowerSquadResponse(this);

  [DebuggerNonUserCode]
  public int SquadIdx
  {
    get => this.squadIdx_;
    set => this.squadIdx_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SetCurrentTowerSquadResponse);

  [DebuggerNonUserCode]
  public bool Equals(SetCurrentTowerSquadResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.SquadIdx == other.SquadIdx && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.SquadIdx != 0)
      hashCode ^= this.SquadIdx.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.SquadIdx != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.SquadIdx);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.SquadIdx != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.SquadIdx);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SetCurrentTowerSquadResponse other)
  {
    if (other == null)
      return;
    if (other.SquadIdx != 0)
      this.SquadIdx = other.SquadIdx;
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
        this.SquadIdx = input.ReadInt32();
    }
  }
}
