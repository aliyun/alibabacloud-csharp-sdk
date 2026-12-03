// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ATS20261111.Models
{
    public class StartSessionRunShrinkRequest : TeaModel {
        /// <summary>
        /// <para>与 Resume 恰选一项，携带用户本轮的新问题。</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string MessageShrink { get; set; }

        /// <summary>
        /// <para>本轮使用的工作空间资源引用，可省略。已解析的文档或图片使用 KnowledgeRefs。</para>
        /// </summary>
        [NameInMap("Resources")]
        [Validation(Required=false)]
        public string ResourcesShrink { get; set; }

        /// <summary>
        /// <para>与 Message 恰选一项，依据 GetSession 或 STATE_SNAPSHOT 的 PendingInterrupt 回复，使用新的 RunId。</para>
        /// </summary>
        [NameInMap("Resume")]
        [Validation(Required=false)]
        public string ResumeShrink { get; set; }

        /// <summary>
        /// <para>调用方为一轮生成并保存的 UUID。按该轮查询、取消或重试时复用。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>51c15571-98e4-432f-879a-b9a6dd7af590</para>
        /// </summary>
        [NameInMap("RunId")]
        [Validation(Required=false)]
        public string RunId { get; set; }

        /// <summary>
        /// <para>CreateSession 返回的 Data.SessionId。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>65b027f1-b896-4ca8-aabb-0c97be3592df</para>
        /// </summary>
        [NameInMap("SessionId")]
        [Validation(Required=false)]
        public string SessionId { get; set; }

        /// <summary>
        /// <para>从授权工作空间配置或 ListWorkspaces 取得的 UUID。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10508330-906a-4b02-94e8-665fe94085a1</para>
        /// </summary>
        [NameInMap("WorkspaceId")]
        [Validation(Required=false)]
        public string WorkspaceId { get; set; }

    }

}
