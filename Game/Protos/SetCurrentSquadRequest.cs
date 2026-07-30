// Decompiled with JetBrains decompiler
// Type: Protos.SetCurrentSquadRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SetCurrentSquadRequest : 
  IMessage<SetCurrentSquadRequest>,
  IMessage,
  IEquatable<SetCurrentSquadRequest>,
  IDeepCloneable<SetCurrentSquadRequest>
{
  private static readonly MessageParser<SetCurrentSquadRequest> _parser = new MessageParser<SetCurrentSquadRequest>((Func<SetCurrentSquadRequest>) (() => new SetCurrentSquadRequest()));
  private UnknownFieldSet _unknownFields;
  public const int SquadIDFieldNumber = 1;
  private int squadID_;

  [DebuggerNonUserCode]
  public static MessageParser<SetCurrentSquadRequest> Parser => SetCurrentSquadRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[11];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SetCurrentSquadRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public SetCurrentSquadRequest()
  {
  }

  [DebuggerNonUserCode]
  public SetCurrentSquadRequest(SetCurrentSquadRequest other)
    : this()
  {
    this.squadID_ = other.squadID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SetCurrentSquadRequest Clone() => new SetCurrentSquadRequest(this);

  [DebuggerNonUserCode]
  public int SquadID
  {
    get => this.squadID_;
    set => this.squadID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SetCurrentSquadRequest);

  [DebuggerNonUserCode]
  public bool Equals(SetCurrentSquadRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.SquadID == other.SquadID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.SquadID != 0)
      hashCode ^= this.SquadID.GetHashCode();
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
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.SquadID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.SquadID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SetCurrentSquadRequest other)
  {
    if (other == null)
      return;
    if (other.SquadID != 0)
      this.SquadID = other.SquadID;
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
        this.SquadID = input.ReadInt32();
    }
  }
}
