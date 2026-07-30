// Decompiled with JetBrains decompiler
// Type: Protos.CheatSetSliceRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CheatSetSliceRequest : 
  IMessage<CheatSetSliceRequest>,
  IMessage,
  IEquatable<CheatSetSliceRequest>,
  IDeepCloneable<CheatSetSliceRequest>
{
  private static readonly MessageParser<CheatSetSliceRequest> _parser = new MessageParser<CheatSetSliceRequest>((Func<CheatSetSliceRequest>) (() => new CheatSetSliceRequest()));
  private UnknownFieldSet _unknownFields;
  public const int SliceIDFieldNumber = 1;
  private string sliceID_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<CheatSetSliceRequest> Parser => CheatSetSliceRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => CheatReflection.Descriptor.MessageTypes[16 /*0x10*/];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CheatSetSliceRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public CheatSetSliceRequest()
  {
  }

  [DebuggerNonUserCode]
  public CheatSetSliceRequest(CheatSetSliceRequest other)
    : this()
  {
    this.sliceID_ = other.sliceID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CheatSetSliceRequest Clone() => new CheatSetSliceRequest(this);

  [DebuggerNonUserCode]
  public string SliceID
  {
    get => this.sliceID_;
    set => this.sliceID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CheatSetSliceRequest);

  [DebuggerNonUserCode]
  public bool Equals(CheatSetSliceRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.SliceID != other.SliceID) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.SliceID.Length != 0)
      hashCode ^= this.SliceID.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.SliceID.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.SliceID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.SliceID.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.SliceID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CheatSetSliceRequest other)
  {
    if (other == null)
      return;
    if (other.SliceID.Length != 0)
      this.SliceID = other.SliceID;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.SliceID = input.ReadString();
    }
  }
}
