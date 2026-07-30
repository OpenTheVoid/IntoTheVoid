// Decompiled with JetBrains decompiler
// Type: Protos.SearchUserRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SearchUserRequest : 
  IMessage<SearchUserRequest>,
  IMessage,
  IEquatable<SearchUserRequest>,
  IDeepCloneable<SearchUserRequest>
{
  private static readonly MessageParser<SearchUserRequest> _parser = new MessageParser<SearchUserRequest>((Func<SearchUserRequest>) (() => new SearchUserRequest()));
  private UnknownFieldSet _unknownFields;
  public const int SearchKeyFieldNumber = 1;
  private string searchKey_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<SearchUserRequest> Parser => SearchUserRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes[1];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SearchUserRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public SearchUserRequest()
  {
  }

  [DebuggerNonUserCode]
  public SearchUserRequest(SearchUserRequest other)
    : this()
  {
    this.searchKey_ = other.searchKey_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SearchUserRequest Clone() => new SearchUserRequest(this);

  [DebuggerNonUserCode]
  public string SearchKey
  {
    get => this.searchKey_;
    set => this.searchKey_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SearchUserRequest);

  [DebuggerNonUserCode]
  public bool Equals(SearchUserRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.SearchKey != other.SearchKey) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.SearchKey.Length != 0)
      hashCode ^= this.SearchKey.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.SearchKey.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.SearchKey);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.SearchKey.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.SearchKey);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SearchUserRequest other)
  {
    if (other == null)
      return;
    if (other.SearchKey.Length != 0)
      this.SearchKey = other.SearchKey;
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
        this.SearchKey = input.ReadString();
    }
  }
}
