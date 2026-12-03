// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ATS20261111.Models
{
    public class SubmitSessionRunInputRequest : TeaModel {
        /// <summary>
        /// <para>每条新补充使用新的不透明字符串，1–160 字符，首尾无空白。同一次补充重试时沿用原值，支持 msg-UUID。含 U+0000–U+001F、U+007F 控制字符或会触发脱敏的凭证内容时返回 InvalidParameter。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>msg-9f151528-79cc-48d6-9ea3-004fb2437235</para>
        /// </summary>
        [NameInMap("InputId")]
        [Validation(Required=false)]
        public string InputId { get; set; }

        /// <summary>
        /// <para>最多 10 项。每项传 KnowledgeBaseId，另从 FileId 或 DirectoryPath 中恰选一项。</para>
        /// </summary>
        [NameInMap("KnowledgeRefs")]
        [Validation(Required=false)]
        public List<SubmitSessionRunInputRequestKnowledgeRefs> KnowledgeRefs { get; set; }
        public class SubmitSessionRunInputRequestKnowledgeRefs : TeaModel {
            /// <summary>
            /// <para>相对于知识库根目录的路径。</para>
            /// 
            /// <b>Example:</b>
            /// <para>regression/login</para>
            /// </summary>
            [NameInMap("DirectoryPath")]
            [Validation(Required=false)]
            public string DirectoryPath { get; set; }

            /// <summary>
            /// <para>文件 ID。</para>
            /// 
            /// <b>Example:</b>
            /// <para>e558484f-2726-5c7c-8d7f-917dec4c80eb</para>
            /// </summary>
            [NameInMap("FileId")]
            [Validation(Required=false)]
            public string FileId { get; set; }

            /// <summary>
            /// <para>知识库 ID。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>bb8ffd40-5fad-5833-872b-13cd89778b3e</para>
            /// </summary>
            [NameInMap("KnowledgeBaseId")]
            [Validation(Required=false)]
            public string KnowledgeBaseId { get; set; }

        }

        /// <summary>
        /// <para>本次补充消息，只传用户输入的 Text。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public SubmitSessionRunInputRequestMessage Message { get; set; }
        public class SubmitSessionRunInputRequestMessage : TeaModel {
            /// <summary>
            /// <para>用户的非空白补充内容，最多 200000 个字符，并受当前部署输入上限约束。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>验证登录是否成功</para>
            /// </summary>
            [NameInMap("Text")]
            [Validation(Required=false)]
            public string Text { get; set; }

        }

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
