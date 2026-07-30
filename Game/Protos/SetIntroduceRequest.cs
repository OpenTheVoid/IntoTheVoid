// Decompiled with JetBrains decompiler
// Type: Protos.SetIntroduceRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SetIntroduceRequest : 
  IMessage<SetIntroduceRequest>,
  IMessage,
  IEquatable<SetIntroduceRequest>,
  IDeepCloneable<SetIntroduceRequest>
{
  private static readonly MessageParser<SetIntroduceRequest> _parser = new MessageParser<SetIntroduceRequest>((Func<SetIntroduceRequest>) (() => new SetIntroduceRequest()));
  private UnknownFieldSet _unknownFields;
  public const int IntroduceFieldNumber = 1;
  private string introduce_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<SetIntroduceRequest> Parser => SetIntroduceRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ProfileReflection.Descriptor.MessageTypes[15];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SetIntroduceRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public SetIntroduceRequest()
  {
  }

  [DebuggerNonUserCode]
  public SetIntroduceRequest(SetIntroduceRequest other)
    : this()
  {
    this.introduce_ = other.introduce_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SetIntroduceRequest Clone() => new SetIntroduceRequest(this);

  [DebuggerNonUserCode]
  public string Introduce
  {
    get => this.introduce_;
    set => this.introduce_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SetIntroduceRequest);

  [DebuggerNonUserCode]
  public bool Equals(SetIntroduceRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.Introduce != other.Introduce) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Introduce.Length != 0)
      hashCode ^= this.Introduce.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Introduce.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.Introduce);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Introduce.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Introduce);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SetIntroduceRequest other)
  {
    if (other == null)
      return;
    if (other.Introduce.Length != 0)
      this.Introduce = other.Introduce;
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
        this.Introduce = input.ReadString();
    }
  }
}
