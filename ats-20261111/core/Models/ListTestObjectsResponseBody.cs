// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ATS20261111.Models
{
    public class ListTestObjectsResponseBody : TeaModel {
        /// <summary>
        /// <para>本次操作返回的业务数据，字段含义见下级参数。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public ListTestObjectsResponseBodyData Data { get; set; }
        public class ListTestObjectsResponseBodyData : TeaModel {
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
            public List<ListTestObjectsResponseBodyDataItems> Items { get; set; }
            public class ListTestObjectsResponseBodyDataItems : TeaModel {
                /// <summary>
                /// <para>当前对象或工作空间支持的操作能力。</para>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("Capabilities")]
                [Validation(Required=false)]
                public ListTestObjectsResponseBodyDataItemsCapabilities Capabilities { get; set; }
                public class ListTestObjectsResponseBodyDataItemsCapabilities : TeaModel {
                    /// <summary>
                    /// <para>测试对象所属类型，用于区分 Web 应用、服务、智能体或技能。</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>web_app</para>
                    /// </summary>
                    [NameInMap("ObjectType")]
                    [Validation(Required=false)]
                    public string ObjectType { get; set; }

                    /// <summary>
                    /// <para>是否支持基于该对象生成测试用例。</para>
                    /// <para>This parameter is required.</para>
                    /// </summary>
                    [NameInMap("SupportsCaseGeneration")]
                    [Validation(Required=false)]
                    public bool? SupportsCaseGeneration { get; set; }

                    /// <summary>
                    /// <para>是否支持通过对话发起测试。</para>
                    /// <para>This parameter is required.</para>
                    /// </summary>
                    [NameInMap("SupportsConversationTesting")]
                    [Validation(Required=false)]
                    public bool? SupportsConversationTesting { get; set; }

                    /// <summary>
                    /// <para>是否支持使用结构化测试任务。</para>
                    /// <para>This parameter is required.</para>
                    /// </summary>
                    [NameInMap("SupportsStructuredTesting")]
                    [Validation(Required=false)]
                    public bool? SupportsStructuredTesting { get; set; }

                }

                /// <summary>
                /// <para>对该条目内容或用途的说明。</para>
                /// 
                /// <b>Example:</b>
                /// <para>验证测试环境中的登录功能</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>引用内容的摘要，用于核对所引用的版本。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>b852c87ce9332466257a5514f3955783ab51372e707a6da8026cd14e8c865d9c</para>
                /// </summary>
                [NameInMap("Digest")]
                [Validation(Required=false)]
                public string Digest { get; set; }

                /// <summary>
                /// <para>名称。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>登录回归</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>修订版本。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Revision")]
                [Validation(Required=false)]
                public string Revision { get; set; }

                /// <summary>
                /// <para>测试对象引用。可从 ListTestObjects 获取。查询当前对象时使用类型和 ID，引用智能体快照时同时提供版本和摘要。</para>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("TestObjectRef")]
                [Validation(Required=false)]
                public ListTestObjectsResponseBodyDataItemsTestObjectRef TestObjectRef { get; set; }
                public class ListTestObjectsResponseBodyDataItemsTestObjectRef : TeaModel {
                    /// <summary>
                    /// <para>固定智能体快照的 SHA-256 摘要，须与 Revision 匹配。引用当前对象时省略。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>b852c87ce9332466257a5514f3955783ab51372e707a6da8026cd14e8c865d9c</para>
                    /// </summary>
                    [NameInMap("Digest")]
                    [Validation(Required=false)]
                    public string Digest { get; set; }

                    /// <summary>
                    /// <para>目标对象的 ID，可从 ListTestObjects 返回的同一引用中取得。</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>124f1851-aa33-5046-9089-7cbf1149338e</para>
                    /// </summary>
                    [NameInMap("Id")]
                    [Validation(Required=false)]
                    public string Id { get; set; }

                    /// <summary>
                    /// <para>测试对象所属类型，用于区分 Web 应用、服务、智能体或技能。</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>web_app</para>
                    /// </summary>
                    [NameInMap("ObjectType")]
                    [Validation(Required=false)]
                    public string ObjectType { get; set; }

                    /// <summary>
                    /// <para>测试对象引用类型。current_object 表示当前对象，agent_snapshot 表示指定版本的智能体快照。</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>current_object</para>
                    /// </summary>
                    [NameInMap("RefType")]
                    [Validation(Required=false)]
                    public string RefType { get; set; }

                    /// <summary>
                    /// <para>固定智能体快照的版本号。引用当前对象时省略。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("Revision")]
                    [Validation(Required=false)]
                    public long? Revision { get; set; }

                }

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
            /// <para>分页令牌。继续查询时沿用上一页返回的值，并保持筛选条件一致。</para>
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
