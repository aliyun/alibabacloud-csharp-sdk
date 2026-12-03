// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ATS20261111.Models
{
    public class ListSessionMessagesResponseBody : TeaModel {
        /// <summary>
        /// <para>本次操作返回的业务数据，字段含义见下级参数。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public ListSessionMessagesResponseBodyData Data { get; set; }
        public class ListSessionMessagesResponseBodyData : TeaModel {
            /// <summary>
            /// <para>是否还有下一页。为 true 时使用返回的 NextToken 继续查询。</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("HasMore")]
            [Validation(Required=false)]
            public bool? HasMore { get; set; }

            /// <summary>
            /// <para>本页查询返回的记录列表。</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("Items")]
            [Validation(Required=false)]
            public List<ListSessionMessagesResponseBodyDataItems> Items { get; set; }
            public class ListSessionMessagesResponseBodyDataItems : TeaModel {
                /// <summary>
                /// <para>创建时刻，示例使用 ISO 8601 格式。</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-11-11T00:00:00Z</para>
                /// </summary>
                [NameInMap("CreatedAt")]
                [Validation(Required=false)]
                public string CreatedAt { get; set; }

                /// <summary>
                /// <para>不透明字符串。适用于用户及服务端分配的助手消息标识。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>7a048d11-7db9-51e0-ae5d-2014369051d6</para>
                /// </summary>
                [NameInMap("MessageId")]
                [Validation(Required=false)]
                public string MessageId { get; set; }

                /// <summary>
                /// <para>角色。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>user</para>
                /// </summary>
                [NameInMap("Role")]
                [Validation(Required=false)]
                public string Role { get; set; }

                /// <summary>
                /// <para>运行 ID。</para>
                /// 
                /// <b>Example:</b>
                /// <para>1cf936e7-dad9-5e91-97aa-b50a6c958174</para>
                /// </summary>
                [NameInMap("RunId")]
                [Validation(Required=false)]
                public string RunId { get; set; }

                /// <summary>
                /// <para>仅补充输入消息携带，状态变化时按 InputId 更新对应消息。</para>
                /// </summary>
                [NameInMap("RuntimeInput")]
                [Validation(Required=false)]
                public ListSessionMessagesResponseBodyDataItemsRuntimeInput RuntimeInput { get; set; }
                public class ListSessionMessagesResponseBodyDataItemsRuntimeInput : TeaModel {
                    /// <summary>
                    /// <para>调用方提交的补充输入标识。</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>3be6bfba-66b0-524a-8e02-c5a88f5b71dc</para>
                    /// </summary>
                    [NameInMap("InputId")]
                    [Validation(Required=false)]
                    public string InputId { get; set; }

                    /// <summary>
                    /// <para>该输入在目标轮内的受理顺序，从 1 开始。</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("Ordinal")]
                    [Validation(Required=false)]
                    public long? Ordinal { get; set; }

                    /// <summary>
                    /// <para>服务端提供的处理说明，有值时返回。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>继续执行</para>
                    /// </summary>
                    [NameInMap("Reply")]
                    [Validation(Required=false)]
                    public string Reply { get; set; }

                    /// <summary>
                    /// <para>这条补充输入的处理状态。</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>accepted</para>
                    /// </summary>
                    [NameInMap("Status")]
                    [Validation(Required=false)]
                    public string Status { get; set; }

                }

                /// <summary>
                /// <para>文本。</para>
                /// 
                /// <b>Example:</b>
                /// <para>验证登录是否成功</para>
                /// </summary>
                [NameInMap("Text")]
                [Validation(Required=false)]
                public string Text { get; set; }

            }

            /// <summary>
            /// <para>单页最多返回的记录数。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("MaxResults")]
            [Validation(Required=false)]
            public int? MaxResults { get; set; }

            /// <summary>
            /// <para>HasMore 为 true 时返回。在同一会话或相同列表筛选条件下原样续页。</para>
            /// 
            /// <b>Example:</b>
            /// <para>eyJwYWdlIjoyfQ</para>
            /// </summary>
            [NameInMap("NextToken")]
            [Validation(Required=false)]
            public string NextToken { get; set; }

        }

        /// <summary>
        /// <para>请求的唯一标识，可用于定位本次调用。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>072a44b4-39bf-52c5-8427-55e9e2636c18</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
