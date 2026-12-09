// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mse20190531.Models
{
    public class GetNacosSkillDetailResponseBody : TeaModel {
        /// <summary>
        /// <para>The version summaries, tags, enabled status, and ownership information of the skill.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetNacosSkillDetailResponseBodyData Data { get; set; }
        public class GetNacosSkillDetailResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The business category tags of the skill, returned as a JSON array string.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;Customer service&quot;,&quot;Knowledge base&quot;]</para>
            /// </summary>
            [NameInMap("BizTags")]
            [Validation(Required=false)]
            public string BizTags { get; set; }

            /// <summary>
            /// <para>The feature description of the skill.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Customer service knowledge query</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The cumulative number of downloads for all versions of the skill.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("DownloadCount")]
            [Validation(Required=false)]
            public long? DownloadCount { get; set; }

            /// <summary>
            /// <para>The draft mode. Valid values: VERSIONED and HEAD. VERSIONED indicates the numbered mode where each draft corresponds to a specific version number. HEAD indicates the workspace mode, which is a permanent draft workspace that overwrites in place and publishes version snapshots.</para>
            /// 
            /// <b>Example:</b>
            /// <para>HEAD</para>
            /// </summary>
            [NameInMap("DraftMode")]
            [Validation(Required=false)]
            public string DraftMode { get; set; }

            /// <summary>
            /// <para>The version identifier of the draft currently being edited.</para>
            /// 
            /// <b>Example:</b>
            /// <para>HEAD</para>
            /// </summary>
            [NameInMap("EditingVersion")]
            [Validation(Required=false)]
            public string EditingVersion { get; set; }

            /// <summary>
            /// <para>Specifies whether the entire skill is enabled, which is independent of the online status of a single version.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("Enable")]
            [Validation(Required=false)]
            public bool? Enable { get; set; }

            /// <summary>
            /// <para>The source tag of the skill, such as local.</para>
            /// 
            /// <b>Example:</b>
            /// <para>local</para>
            /// </summary>
            [NameInMap("From")]
            [Validation(Required=false)]
            public string From { get; set; }

            /// <summary>
            /// <para>The mapping from version aliases to version identifiers. latest indicates the current latest version.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;latest&quot;:&quot;0.0.1&quot;,&quot;stable&quot;:&quot;0.0.1&quot;}</para>
            /// </summary>
            [NameInMap("Labels")]
            [Validation(Required=false)]
            public Dictionary<string, string> Labels { get; set; }

            /// <summary>
            /// <para>The name of the skill.</para>
            /// 
            /// <b>Example:</b>
            /// <para>customer-service-skill</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The ID of the Nacos namespace to which the skill belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>550e8400-e29b-41d4-a716-446655440000</para>
            /// </summary>
            [NameInMap("NamespaceId")]
            [Validation(Required=false)]
            public string NamespaceId { get; set; }

            /// <summary>
            /// <para>The number of versions of the skill that are currently online.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("OnlineCnt")]
            [Validation(Required=false)]
            public int? OnlineCnt { get; set; }

            /// <summary>
            /// <para>The identity identifier of the skill owner.</para>
            /// 
            /// <b>Example:</b>
            /// <para>user123</para>
            /// </summary>
            [NameInMap("Owner")]
            [Validation(Required=false)]
            public string Owner { get; set; }

            /// <summary>
            /// <para>The version identifier of the working version submitted for review. To determine whether it is still under review, check the Status of the version.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.0.2</para>
            /// </summary>
            [NameInMap("ReviewingVersion")]
            [Validation(Required=false)]
            public string ReviewingVersion { get; set; }

            /// <summary>
            /// <para>The visibility of the skill. Valid values: PUBLIC and PRIVATE.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PRIVATE</para>
            /// </summary>
            [NameInMap("Scope")]
            [Validation(Required=false)]
            public string Scope { get; set; }

            /// <summary>
            /// <para>The last update time of the skill. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1760000001000</para>
            /// </summary>
            [NameInMap("UpdateTime")]
            [Validation(Required=false)]
            public long? UpdateTime { get; set; }

            /// <summary>
            /// <para>The summary information of each version of the skill.</para>
            /// </summary>
            [NameInMap("Versions")]
            [Validation(Required=false)]
            public List<GetNacosSkillDetailResponseBodyDataVersions> Versions { get; set; }
            public class GetNacosSkillDetailResponseBodyDataVersions : TeaModel {
                /// <summary>
                /// <para>The author identifier of the version.</para>
                /// 
                /// <b>Example:</b>
                /// <para>user123</para>
                /// </summary>
                [NameInMap("Author")]
                [Validation(Required=false)]
                public string Author { get; set; }

                /// <summary>
                /// <para>The change description provided when the version is committed.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Update customer service knowledge query description</para>
                /// </summary>
                [NameInMap("CommitMsg")]
                [Validation(Required=false)]
                public string CommitMsg { get; set; }

                /// <summary>
                /// <para>The creation time of the version. The value is a UNIX timestamp in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1760000000000</para>
                /// </summary>
                [NameInMap("CreateTime")]
                [Validation(Required=false)]
                public long? CreateTime { get; set; }

                /// <summary>
                /// <para>The feature description of the skill for the version.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Customer service knowledge query</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The cumulative number of downloads for the version.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("DownloadCount")]
                [Validation(Required=false)]
                public long? DownloadCount { get; set; }

                /// <summary>
                /// <para>The JSON string of the release pipeline information, including the review status and scan results. This field may not be returned.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;status&quot;:&quot;APPROVED&quot;,&quot;pipeline&quot;:[]}</para>
                /// </summary>
                [NameInMap("PublishPipelineInfo")]
                [Validation(Required=false)]
                public string PublishPipelineInfo { get; set; }

                /// <summary>
                /// <para>The version status. Valid values: draft, reviewing, reviewed, online, and offline. The value reviewed indicates that the review is complete. For the review result, refer to PublishPipelineInfo.</para>
                /// 
                /// <b>Example:</b>
                /// <para>online</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>The last update time of the version. The value is a UNIX timestamp in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1760000001000</para>
                /// </summary>
                [NameInMap("UpdateTime")]
                [Validation(Required=false)]
                public long? UpdateTime { get; set; }

                /// <summary>
                /// <para>The identifier of the skill version.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0.0.1</para>
                /// </summary>
                [NameInMap("Version")]
                [Validation(Required=false)]
                public string Version { get; set; }

            }

            /// <summary>
            /// <para>Specifies whether the current caller identity can modify the skill.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("Writeable")]
            [Validation(Required=false)]
            public bool? Writeable { get; set; }

        }

        /// <summary>
        /// <para>The unique identifier of the request, which is used for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>01A21B08-0DD9-56B1-8946-3A0BB16A113E</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
