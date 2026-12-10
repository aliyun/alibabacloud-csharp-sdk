// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ATS20261111.Models
{
    public class GetTestObjectRequest : TeaModel {
        /// <summary>
        /// <para>请求 current_object 所选目标类型的功能覆盖与最近可见终态测试摘要。</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("IncludeOverviewMetrics")]
        [Validation(Required=false)]
        public bool? IncludeOverviewMetrics { get; set; }

        /// <summary>
        /// <para>测试对象引用。可从 ListTestObjects 获取。查询当前对象时使用类型和 ID，引用智能体快照时同时提供版本和摘要。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("TestObjectRef")]
        [Validation(Required=false)]
        public GetTestObjectRequestTestObjectRef TestObjectRef { get; set; }
        public class GetTestObjectRequestTestObjectRef : TeaModel {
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
            /// <para>agent</para>
            /// </summary>
            [NameInMap("ObjectType")]
            [Validation(Required=false)]
            public string ObjectType { get; set; }

            /// <summary>
            /// <para>测试对象引用类型。current_object 表示当前对象，agent_snapshot 表示指定版本的智能体快照。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>agent_snapshot</para>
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

        /// <summary>
        /// <para>工作空间 ID。使用目标工作空间的标识，可从 ListWorkspaces 的返回结果获取。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>de608ced-5ecb-5e84-bb6a-ce3147af80f9</para>
        /// </summary>
        [NameInMap("WorkspaceId")]
        [Validation(Required=false)]
        public string WorkspaceId { get; set; }

    }

}
