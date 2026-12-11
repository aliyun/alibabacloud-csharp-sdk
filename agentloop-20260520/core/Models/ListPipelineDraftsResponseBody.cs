// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class ListPipelineDraftsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of draft summaries.</para>
        /// </summary>
        [NameInMap("drafts")]
        [Validation(Required=false)]
        public List<ListPipelineDraftsResponseBodyDrafts> Drafts { get; set; }
        public class ListPipelineDraftsResponseBodyDrafts : TeaModel {
            /// <summary>
            /// <para>The time when the draft was created. The time is in the UTC RFC 3339 format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-10T02:00:00Z</para>
            /// </summary>
            [NameInMap("createTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The unique identifier of the draft. For published snapshots, the value is in the published:<pipelineName> format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>published:my-pipeline</para>
            /// </summary>
            [NameInMap("draftId")]
            [Validation(Required=false)]
            public string DraftId { get; set; }

            /// <summary>
            /// <para>The draft type. Valid values: DRAFT and PUBLISHED.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PUBLISHED</para>
            /// </summary>
            [NameInMap("draftType")]
            [Validation(Required=false)]
            public string DraftType { get; set; }

            /// <summary>
            /// <para>The name of the associated pipeline. An empty string is returned for newly created drafts.</para>
            /// 
            /// <b>Example:</b>
            /// <para>my-pipeline</para>
            /// </summary>
            [NameInMap("pipelineName")]
            [Validation(Required=false)]
            public string PipelineName { get; set; }

            /// <summary>
            /// <para>The lightweight JSON summary used to display the draft, which includes information such as the source, number of fields, and time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;rowModel&quot;:&quot;trace&quot;,&quot;sourceProject&quot;:&quot;demo-project&quot;,&quot;sourceLogstore&quot;:&quot;demo-logstore&quot;,&quot;modeKey&quot;:&quot;create&quot;,&quot;totalFields&quot;:0,&quot;pickerRecordCount&quot;:0,&quot;previewNames&quot;:&quot;&quot;,&quot;hasEntryState&quot;:false,&quot;createdAt&quot;:1796868000000,&quot;updatedAt&quot;:1796868300000}</para>
            /// </summary>
            [NameInMap("summary")]
            [Validation(Required=false)]
            public object Summary { get; set; }

            /// <summary>
            /// <para>The time when the draft was last saved. The time is in the UTC RFC 3339 format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-10T02:05:00Z</para>
            /// </summary>
            [NameInMap("updateTime")]
            [Validation(Required=false)]
            public string UpdateTime { get; set; }

        }

        /// <summary>
        /// <para>The maximum number of results returned in this request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The reserved token for the next page. The current version always returns an empty string.</para>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;&quot;</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9ACFB10A-1B2C-3D4E-5F6G-7H8I9J0K1L2M</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
