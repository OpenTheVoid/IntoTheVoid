// Decompiled with JetBrains decompiler
// Type: Protos.CheatChangeUserCampRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CheatChangeUserCampRequest : 
  IMessage<CheatChangeUserCampRequest>,
  IMessage,
  IEquatable<CheatChangeUserCampRequest>,
  IDeepCloneable<CheatChangeUserCampRequest>
{
  private static readonly MessageParser<CheatChangeUserCampRequest> _parser = new MessageParser<CheatChangeUserCampRequest>((Func<CheatChangeUserCampRequest>) (() => new CheatChangeUserCampRequest()));
  private UnknownFieldSet _unknownFields;
  public const int CampIDFieldNumber = 1;
  private int campID_;

  [DebuggerNonUserCode]
  public static MessageParser<CheatChangeUserCampRequest> Parser
  {
    get => CheatChangeUserCampRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => CheatReflection.Descriptor.MessageTypes[63 /*0x3F*/];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CheatChangeUserCampRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public CheatChangeUserCampRequest()
  {
  }

  [DebuggerNonUserCode]
  public CheatChangeUserCampRequest(CheatChangeUserCampRequest other)
    : this()
  {
    this.campID_ = other.campID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CheatChangeUserCampRequest Clone() => new CheatChangeUserCampRequest(this);

  [DebuggerNonUserCode]
  public int CampID
  {
    get => this.campID_;
    set => this.campID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CheatChangeUserCampRequest);

  [DebuggerNonUserCode]
  public bool Equals(CheatChangeUserCampRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.CampID == other.CampID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.CampID != 0)
      hashCode ^= this.CampID.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.CampID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.CampID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.CampID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.CampID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CheatChangeUserCampRequest other)
  {
    if (other == null)
      return;
    if (other.CampID != 0)
      this.CampID = other.CampID;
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
        this.CampID = input.ReadInt32();
    }
  }
}
