// Decompiled with JetBrains decompiler
// Type: Protos.C_PickDrop
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class C_PickDrop : 
  IMessage<C_PickDrop>,
  IMessage,
  IEquatable<C_PickDrop>,
  IDeepCloneable<C_PickDrop>
{
  private static readonly MessageParser<C_PickDrop> _parser = new MessageParser<C_PickDrop>((Func<C_PickDrop>) (() => new C_PickDrop()));
  private UnknownFieldSet _unknownFields;
  public const int NetworkedIdFieldNumber = 1;
  private int networkedId_;

  [DebuggerNonUserCode]
  public static MessageParser<C_PickDrop> Parser => C_PickDrop._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[30];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => C_PickDrop.Descriptor;
  }

  [DebuggerNonUserCode]
  public C_PickDrop()
  {
  }

  [DebuggerNonUserCode]
  public C_PickDrop(C_PickDrop other)
    : this()
  {
    this.networkedId_ = other.networkedId_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public C_PickDrop Clone() => new C_PickDrop(this);

  [DebuggerNonUserCode]
  public int NetworkedId
  {
    get => this.networkedId_;
    set => this.networkedId_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as C_PickDrop);

  [DebuggerNonUserCode]
  public bool Equals(C_PickDrop other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.NetworkedId == other.NetworkedId && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.NetworkedId != 0)
      hashCode ^= this.NetworkedId.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.NetworkedId != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.NetworkedId);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.NetworkedId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.NetworkedId);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(C_PickDrop other)
  {
    if (other == null)
      return;
    if (other.NetworkedId != 0)
      this.NetworkedId = other.NetworkedId;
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
        this.NetworkedId = input.ReadInt32();
    }
  }
}
