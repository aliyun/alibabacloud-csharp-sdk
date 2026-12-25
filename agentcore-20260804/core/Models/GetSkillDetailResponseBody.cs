// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class GetSkillDetailResponseBody : TeaModel {
        /// <summary>
        /// <para>The response data.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetSkillDetailResponseBodyData Data { get; set; }
        public class GetSkillDetailResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The JSON array string of business tags.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sample property value</para>
            /// </summary>
            [NameInMap("bizTags")]
            [Validation(Required=false)]
            public string BizTags { get; set; }

            /// <summary>
            /// <para>The description.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sample description to illustrate the purpose of the resource</para>
            /// </summary>
            [NameInMap("description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The display name of the skill. This value is null if not configured.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Code Review Assistant</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>true</c>
            /// </summary>
            [NameInMap("displayName")]
            [Validation(Required=false)]
            public string DisplayName { get; set; }

            /// <summary>
            /// <para>The total number of downloads.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("downloadCount")]
            [Validation(Required=false)]
            public long? DownloadCount { get; set; }

            /// <summary>
            /// <para>The draft pattern. HEAD indicates that the skill has a persistent draft, and VERSIONED indicates that each edit creates a draft with a version number. This is determined by the server, and the invoker determines the routing for What to do next based on this value.</para>
            /// 
            /// <b>Example:</b>
            /// <para>HEAD</para>
            /// </summary>
            [NameInMap("draftMode")]
            [Validation(Required=false)]
            public string DraftMode { get; set; }

            /// <summary>
            /// <para>Specifies whether the root data is editable.</para>
            /// </summary>
            [NameInMap("editable")]
            [Validation(Required=false)]
            public bool? Editable { get; set; }

            /// <summary>
            /// <para>The version being edited.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1.0.0</para>
            /// </summary>
            [NameInMap("editingVersion")]
            [Validation(Required=false)]
            public string EditingVersion { get; set; }

            /// <summary>
            /// <para>Specifies whether the skill is enabled.</para>
            /// </summary>
            [NameInMap("enable")]
            [Validation(Required=false)]
            public bool? Enable { get; set; }

            /// <summary>
            /// <para>The source tag.</para>
            /// 
            /// <b>Example:</b>
            /// <para>UPLOAD</para>
            /// </summary>
            [NameInMap("from")]
            [Validation(Required=false)]
            public string From { get; set; }

            /// <summary>
            /// <para>The label descriptions under the root data.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;stable&quot;:&quot;1.0.0&quot;}</para>
            /// </summary>
            [NameInMap("labelDescriptions")]
            [Validation(Required=false)]
            public Dictionary<string, string> LabelDescriptions { get; set; }

            /// <summary>
            /// <para>The label mapping.</para>
            /// </summary>
            [NameInMap("labels")]
            [Validation(Required=false)]
            public Dictionary<string, string> Labels { get; set; }

            /// <summary>
            /// <para>The name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>skill-example</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The number of online versions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("onlineCnt")]
            [Validation(Required=false)]
            public int? OnlineCnt { get; set; }

            /// <summary>
            /// <para>The resource owner.</para>
            /// 
            /// <b>Example:</b>
            /// <para>alice</para>
            /// </summary>
            [NameInMap("owner")]
            [Validation(Required=false)]
            public string Owner { get; set; }

            /// <summary>
            /// <para>The version under review.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1.0.0</para>
            /// </summary>
            [NameInMap("reviewingVersion")]
            [Validation(Required=false)]
            public string ReviewingVersion { get; set; }

            /// <summary>
            /// <para>The visibility scope.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PRIVATE</para>
            /// </summary>
            [NameInMap("scope")]
            [Validation(Required=false)]
            public string Scope { get; set; }

            /// <summary>
            /// <para>The update time. It is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1787671022000</para>
            /// </summary>
            [NameInMap("updateTime")]
            [Validation(Required=false)]
            public long? UpdateTime { get; set; }

            /// <summary>
            /// <para>The list of all version summaries.</para>
            /// </summary>
            [NameInMap("versions")]
            [Validation(Required=false)]
            public List<GetSkillDetailResponseBodyDataVersions> Versions { get; set; }
            public class GetSkillDetailResponseBodyDataVersions : TeaModel {
                /// <summary>
                /// <para>The version author.</para>
                /// 
                /// <b>Example:</b>
                /// <para>alice</para>
                /// </summary>
                [NameInMap("author")]
                [Validation(Required=false)]
                public string Author { get; set; }

                /// <summary>
                /// <para>The commit message.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Update documentation</para>
                /// </summary>
                [NameInMap("commitMsg")]
                [Validation(Required=false)]
                public string CommitMsg { get; set; }

                /// <summary>
                /// <para>The MD5 checksum of the skill content package for this version, used to verify content consistency.</para>
                /// 
                /// <b>Example:</b>
                /// <para>9e107d9d372bb6826bd81d3542a419d6</para>
                /// </summary>
                [NameInMap("contentMd5")]
                [Validation(Required=false)]
                public string ContentMd5 { get; set; }

                /// <summary>
                /// <para>The creation time. It is a UNIX timestamp in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1787671022000</para>
                /// </summary>
                [NameInMap("createTime")]
                [Validation(Required=false)]
                public long? CreateTime { get; set; }

                /// <summary>
                /// <para>The description.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample description to illustrate the purpose of the resource</para>
                /// </summary>
                [NameInMap("description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The number of downloads.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("downloadCount")]
                [Validation(Required=false)]
                public long? DownloadCount { get; set; }

                /// <summary>
                /// <para>The publish pipeline information.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;status&quot;:&quot;SUCCESS&quot;}</para>
                /// </summary>
                [NameInMap("publishPipelineInfo")]
                [Validation(Required=false)]
                public string PublishPipelineInfo { get; set; }

                /// <summary>
                /// <para>The status.</para>
                /// 
                /// <b>Example:</b>
                /// <para>READY</para>
                /// </summary>
                [NameInMap("status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>The update time. It is a UNIX timestamp in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1787671022000</para>
                /// </summary>
                [NameInMap("updateTime")]
                [Validation(Required=false)]
                public long? UpdateTime { get; set; }

                /// <summary>
                /// <para>The version number.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1.0.0</para>
                /// </summary>
                [NameInMap("version")]
                [Validation(Required=false)]
                public string Version { get; set; }

            }

            /// <summary>
            /// <para>The workspace ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ws-1234567890abcdef</para>
            /// </summary>
            [NameInMap("workspaceId")]
            [Validation(Required=false)]
            public string WorkspaceId { get; set; }

            /// <summary>
            /// <para>Specifies whether the current user has write permissions.</para>
            /// </summary>
            [NameInMap("writeable")]
            [Validation(Required=false)]
            public bool? Writeable { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A1B2C3D4-E5F6-47A8-90AB-CDEF12345678</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
