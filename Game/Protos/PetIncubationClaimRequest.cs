// Decompiled with JetBrains decompiler
// Type: Protos.PetIncubationClaimRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class PetIncubationClaimRequest : 
  IMessage<PetIncubationClaimRequest>,
  IMessage,
  IEquatable<PetIncubationClaimRequest>,
  IDeepCloneable<PetIncubationClaimRequest>
{
  private static readonly MessageParser<PetIncubationClaimRequest> _parser = new MessageParser<PetIncubationClaimRequest>((Func<PetIncubationClaimRequest>) (() => new PetIncubationClaimRequest()));
  private UnknownFieldSet _unknownFields;
  public const int PetNameFieldNumber = 1;
  private string petName_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<PetIncubationClaimRequest> Parser
  {
    get => PetIncubationClaimRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => PetReflection.Descriptor.MessageTypes[4];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => PetIncubationClaimRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public PetIncubationClaimRequest()
  {
  }

  [DebuggerNonUserCode]
  public PetIncubationClaimRequest(PetIncubationClaimRequest other)
    : this()
  {
    this.petName_ = other.petName_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public PetIncubationClaimRequest Clone() => new PetIncubationClaimRequest(this);

  [DebuggerNonUserCode]
  public string PetName
  {
    get => this.petName_;
    set => this.petName_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as PetIncubationClaimRequest);

  [DebuggerNonUserCode]
  public bool Equals(PetIncubationClaimRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.PetName != other.PetName) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.PetName.Length != 0)
      hashCode ^= this.PetName.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.PetName.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.PetName);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.PetName.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.PetName);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(PetIncubationClaimRequest other)
  {
    if (other == null)
      return;
    if (other.PetName.Length != 0)
      this.PetName = other.PetName;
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
        this.PetName = input.ReadString();
    }
  }
}
