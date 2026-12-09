// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mse20190531.Models
{
    public class ListNacosSkillsResponseBody : TeaModel {
        /// <summary>
        /// <para>The total number of skills that match the query conditions, the page number, and the summary list of the current page.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public ListNacosSkillsResponseBodyData Data { get; set; }
        public class ListNacosSkillsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The summary information of the skills on the current page.</para>
            /// </summary>
            [NameInMap("PageItems")]
            [Validation(Required=false)]
            public List<ListNacosSkillsResponseBodyDataPageItems> PageItems { get; set; }
            public class ListNacosSkillsResponseBodyDataPageItems : TeaModel {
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
                /// <para>The functional description of the skill.</para>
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
                /// <para>The draft mode. Valid values: VERSIONED (numbered draft mode, where each draft corresponds to a specific version number) and HEAD (workspace mode, which uses a permanent draft workspace for in-place overwriting and publishing version snapshots).</para>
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
                /// <para>Indicates whether the entire skill is enabled. This is independent of the online status of a single version.</para>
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
                /// <para>The version identifier of the working version submitted for review. To determine whether it is still under review, check the Status of this version.</para>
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
                /// <para>The time when the skill was last updated. The value is a UNIX timestamp in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1760000001000</para>
                /// </summary>
                [NameInMap("UpdateTime")]
                [Validation(Required=false)]
                public long? UpdateTime { get; set; }

                /// <summary>
                /// <para>Indicates whether the current caller identity can modify this skill.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("Writeable")]
                [Validation(Required=false)]
                public bool? Writeable { get; set; }

            }

            /// <summary>
            /// <para>The page number of the current result page, which corresponds to the PageNo request parameter.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("PageNumber")]
            [Validation(Required=false)]
            public int? PageNumber { get; set; }

            /// <summary>
            /// <para>The total number of pages for the results that match the query conditions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("PagesAvailable")]
            [Validation(Required=false)]
            public int? PagesAvailable { get; set; }

            /// <summary>
            /// <para>The total number of skills that match the query conditions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>21</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The maximum number of records for a single request. This field is provided only when the backend returns it.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token used to query subsequent data. This field is provided only when the backend returns it.</para>
        /// 
        /// <b>Example:</b>
        /// <para>next-page-token</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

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
