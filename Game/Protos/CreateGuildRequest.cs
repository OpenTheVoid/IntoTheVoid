// Decompiled with JetBrains decompiler
// Type: Protos.CreateGuildRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CreateGuildRequest : 
  IMessage<CreateGuildRequest>,
  IMessage,
  IEquatable<CreateGuildRequest>,
  IDeepCloneable<CreateGuildRequest>
{
  private static readonly MessageParser<CreateGuildRequest> _parser = new MessageParser<CreateGuildRequest>((Func<CreateGuildRequest>) (() => new CreateGuildRequest()));
  private UnknownFieldSet _unknownFields;
  public const int NameFieldNumber = 1;
  private string name_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<CreateGuildRequest> Parser => CreateGuildRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[14];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CreateGuildRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public CreateGuildRequest()
  {
  }

  [DebuggerNonUserCode]
  public CreateGuildRequest(CreateGuildRequest other)
    : this()
  {
    this.name_ = other.name_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CreateGuildRequest Clone() => new CreateGuildRequest(this);

  [DebuggerNonUserCode]
  public string Name
  {
    get => this.name_;
    set => this.name_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CreateGuildRequest);

  [DebuggerNonUserCode]
  public bool Equals(CreateGuildRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.Name != other.Name) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Name.Length != 0)
      hashCode ^= this.Name.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Name.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.Name);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Name.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Name);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CreateGuildRequest other)
  {
    if (other == null)
      return;
    if (other.Name.Length != 0)
      this.Name = other.Name;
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
        this.Name = input.ReadString();
    }
  }
}
