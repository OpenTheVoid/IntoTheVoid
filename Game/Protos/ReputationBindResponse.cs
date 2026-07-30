// Decompiled with JetBrains decompiler
// Type: Protos.ReputationBindResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ReputationBindResponse : 
  IMessage<ReputationBindResponse>,
  IMessage,
  IEquatable<ReputationBindResponse>,
  IDeepCloneable<ReputationBindResponse>
{
  private static readonly MessageParser<ReputationBindResponse> _parser = new MessageParser<ReputationBindResponse>((Func<ReputationBindResponse>) (() => new ReputationBindResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ReputationTypeFieldNumber = 1;
  private int reputationType_;

  [DebuggerNonUserCode]
  public static MessageParser<ReputationBindResponse> Parser => ReputationBindResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ReputationReflection.Descriptor.MessageTypes[7];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ReputationBindResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ReputationBindResponse()
  {
  }

  [DebuggerNonUserCode]
  public ReputationBindResponse(ReputationBindResponse other)
    : this()
  {
    this.reputationType_ = other.reputationType_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ReputationBindResponse Clone() => new ReputationBindResponse(this);

  [DebuggerNonUserCode]
  public int ReputationType
  {
    get => this.reputationType_;
    set => this.reputationType_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ReputationBindResponse);

  [DebuggerNonUserCode]
  public bool Equals(ReputationBindResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ReputationType == other.ReputationType && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.ReputationType != 0)
      hashCode ^= this.ReputationType.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.ReputationType != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.ReputationType);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.ReputationType != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ReputationType);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ReputationBindResponse other)
  {
    if (other == null)
      return;
    if (other.ReputationType != 0)
      this.ReputationType = other.ReputationType;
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
        this.ReputationType = input.ReadInt32();
    }
  }
}
