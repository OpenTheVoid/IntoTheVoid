// Decompiled with JetBrains decompiler
// Type: Protos.ExplorationAreaRewardRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ExplorationAreaRewardRequest : 
  IMessage<ExplorationAreaRewardRequest>,
  IMessage,
  IEquatable<ExplorationAreaRewardRequest>,
  IDeepCloneable<ExplorationAreaRewardRequest>
{
  private static readonly MessageParser<ExplorationAreaRewardRequest> _parser = new MessageParser<ExplorationAreaRewardRequest>((Func<ExplorationAreaRewardRequest>) (() => new ExplorationAreaRewardRequest()));
  private UnknownFieldSet _unknownFields;
  public const int ExplorationAreaIDFieldNumber = 1;
  private int explorationAreaID_;

  [DebuggerNonUserCode]
  public static MessageParser<ExplorationAreaRewardRequest> Parser
  {
    get => ExplorationAreaRewardRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ExplorationReflection.Descriptor.MessageTypes[4];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ExplorationAreaRewardRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public ExplorationAreaRewardRequest()
  {
  }

  [DebuggerNonUserCode]
  public ExplorationAreaRewardRequest(ExplorationAreaRewardRequest other)
    : this()
  {
    this.explorationAreaID_ = other.explorationAreaID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ExplorationAreaRewardRequest Clone() => new ExplorationAreaRewardRequest(this);

  [DebuggerNonUserCode]
  public int ExplorationAreaID
  {
    get => this.explorationAreaID_;
    set => this.explorationAreaID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ExplorationAreaRewardRequest);

  [DebuggerNonUserCode]
  public bool Equals(ExplorationAreaRewardRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ExplorationAreaID == other.ExplorationAreaID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.ExplorationAreaID != 0)
      hashCode ^= this.ExplorationAreaID.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.ExplorationAreaID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.ExplorationAreaID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.ExplorationAreaID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ExplorationAreaID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ExplorationAreaRewardRequest other)
  {
    if (other == null)
      return;
    if (other.ExplorationAreaID != 0)
      this.ExplorationAreaID = other.ExplorationAreaID;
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
        this.ExplorationAreaID = input.ReadInt32();
    }
  }
}
