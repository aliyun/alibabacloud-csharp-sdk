// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class GetEntityPortraitResponseBody : TeaModel {
        /// <summary>
        /// <para>The entity identifier.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c1a2b3c4d5e6f7890</para>
        /// </summary>
        [NameInMap("entityId")]
        [Validation(Required=false)]
        public string EntityId { get; set; }

        /// <summary>
        /// <para>The entity type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs.ack.cluster</para>
        /// </summary>
        [NameInMap("entityType")]
        [Validation(Required=false)]
        public string EntityType { get; set; }

        /// <summary>
        /// <para>The profile sections returned by cognitive dimension. Each section includes the original architecture text, extraction progress, and summary context. The original inspection text is not included here and can be obtained by querying evidence or reasoning.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;dimension&quot;:&quot;infrastructure&quot;,&quot;name&quot;:&quot;基础设施与运行底座&quot;,&quot;content&quot;:&quot;节点池使用按量付费弹性节点。&quot;,&quot;context&quot;:&quot;节点池使用按量付费弹性节点。&quot;,&quot;sourceDocuments&quot;:[{&quot;docSlug&quot;:&quot;vpc-plan&quot;,&quot;title&quot;:&quot;生产集群 VPC 规划&quot;,&quot;source&quot;:&quot;gitops&quot;,&quot;content&quot;:&quot;节点池使用按量付费弹性节点。&quot;}],&quot;extractionStatus&quot;:&quot;ready&quot;,&quot;structuredOutput&quot;:{&quot;nodePool&quot;:&quot;spot&quot;},&quot;isStale&quot;:false,&quot;refreshPaused&quot;:false,&quot;lastRefreshedAt&quot;:&quot;2026-12-01T06:00:00Z&quot;,&quot;unconsolidatedUpdates&quot;:[]}]</para>
        /// </summary>
        [NameInMap("sections")]
        [Validation(Required=false)]
        public List<GetEntityPortraitResponseBodySections> Sections { get; set; }
        public class GetEntityPortraitResponseBodySections : TeaModel {
            /// <summary>
            /// <para>The profile content, which is the same text as the context.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The node pool uses pay-as-you-go elastic nodes</para>
            /// </summary>
            [NameInMap("content")]
            [Validation(Required=false)]
            public string Content { get; set; }

            /// <summary>
            /// <para>The profile context after extraction and summarization. This is an empty string if the summary has not been generated.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The node pool uses pay-as-you-go elastic nodes</para>
            /// </summary>
            [NameInMap("context")]
            [Validation(Required=false)]
            public string Context { get; set; }

            /// <summary>
            /// <para>The dimension identifier.</para>
            /// 
            /// <b>Example:</b>
            /// <para>infrastructure</para>
            /// </summary>
            [NameInMap("dimension")]
            [Validation(Required=false)]
            public string Dimension { get; set; }

            /// <summary>
            /// <para>The extraction progress. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>none: No original architecture text is available.</description></item>
            /// <item><description>pending: The original text is saved, but fact extraction is not complete.</description></item>
            /// <item><description>extracting: Facts are extracted, but the summary is not up to date.</description></item>
            /// <item><description>ready: The summary is up to date.</description></item>
            /// <item><description>failed: The most recent summary refresh failed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>ready</para>
            /// </summary>
            [NameInMap("extractionStatus")]
            [Validation(Required=false)]
            public string ExtractionStatus { get; set; }

            /// <summary>
            /// <para>The fact types read for this dimension.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;observation&quot;]</para>
            /// </summary>
            [NameInMap("factTypes")]
            [Validation(Required=false)]
            public List<string> FactTypes { get; set; }

            /// <summary>
            /// <para>Specifies whether the profile is stale.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("isStale")]
            [Validation(Required=false)]
            public bool? IsStale { get; set; }

            /// <summary>
            /// <para>The memory watermark read by the profile. This is null if the profile has not been refreshed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T11:51:00Z</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>true</c>
            /// </summary>
            [NameInMap("lastMemorySeenAt")]
            [Validation(Required=false)]
            public string LastMemorySeenAt { get; set; }

            /// <summary>
            /// <para>The time of the last refresh. This is null if the profile has not been refreshed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T06:00:00Z</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>true</c>
            /// </summary>
            [NameInMap("lastRefreshedAt")]
            [Validation(Required=false)]
            public string LastRefreshedAt { get; set; }

            /// <summary>
            /// <para>The dimension name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Infrastructure and runtime foundation</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>Specifies whether the profile refresh is paused.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("refreshPaused")]
            [Validation(Required=false)]
            public bool? RefreshPaused { get; set; }

            /// <summary>
            /// <para>The original architecture documents written for this dimension. Multiple documents can exist for the same dimension. Inspection notes are not included here.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;docSlug&quot;:&quot;vpc-plan&quot;,&quot;title&quot;:&quot;生产集群 VPC 规划&quot;,&quot;source&quot;:&quot;gitops&quot;,&quot;content&quot;:&quot;节点池使用按量付费弹性节点。&quot;}]</para>
            /// </summary>
            [NameInMap("sourceDocuments")]
            [Validation(Required=false)]
            public List<GetEntityPortraitResponseBodySectionsSourceDocuments> SourceDocuments { get; set; }
            public class GetEntityPortraitResponseBodySectionsSourceDocuments : TeaModel {
                /// <summary>
                /// <para>The original architecture text at the time of writing.</para>
                /// 
                /// <b>Example:</b>
                /// <para>The node pool uses pay-as-you-go elastic nodes</para>
                /// </summary>
                [NameInMap("content")]
                [Validation(Required=false)]
                public string Content { get; set; }

                /// <summary>
                /// <para>The stable name of the architecture document within the dimension.</para>
                /// 
                /// <b>Example:</b>
                /// <para>vpc-plan</para>
                /// </summary>
                [NameInMap("docSlug")]
                [Validation(Required=false)]
                public string DocSlug { get; set; }

                /// <summary>
                /// <para>The source of the architecture document. This is null if no source is provided.</para>
                /// 
                /// <b>Example:</b>
                /// <para>gitops</para>
                /// 
                /// <b>if can be null:</b>
                /// <c>true</c>
                /// </summary>
                [NameInMap("source")]
                [Validation(Required=false)]
                public string Source { get; set; }

                /// <summary>
                /// <para>The title of the architecture document. This is null if no title is provided.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Production cluster VPC planning</para>
                /// 
                /// <b>if can be null:</b>
                /// <c>true</c>
                /// </summary>
                [NameInMap("title")]
                [Validation(Required=false)]
                public string Title { get; set; }

            }

            /// <summary>
            /// <para>The structured output. This is null if no structured results are available.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;nodePool&quot;:&quot;spot&quot;}</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>true</c>
            /// </summary>
            [NameInMap("structuredOutput")]
            [Validation(Required=false)]
            public Dictionary<string, object> StructuredOutput { get; set; }

            /// <summary>
            /// <para>The mental model tags, such as layer:arch and dim:security.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;layer:arch&quot;,&quot;dim:security&quot;]</para>
            /// </summary>
            [NameInMap("tags")]
            [Validation(Required=false)]
            public List<string> Tags { get; set; }

            /// <summary>
            /// <para>The updates that have not been consolidated into the profile.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;新增一条节点池说明&quot;]</para>
            /// </summary>
            [NameInMap("unconsolidatedUpdates")]
            [Validation(Required=false)]
            public List<string> UnconsolidatedUpdates { get; set; }

        }

        /// <summary>
        /// <para>The workspace.</para>
        /// 
        /// <b>Example:</b>
        /// <para>prod-cn-beijing</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}
