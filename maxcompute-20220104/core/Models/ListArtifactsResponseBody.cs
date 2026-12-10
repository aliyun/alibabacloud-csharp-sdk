// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListArtifactsResponseBody : TeaModel {
        /// <summary>
        /// <para>The artifact list and pagination information.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ListArtifactsResponseBodyData Data { get; set; }
        public class ListArtifactsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of artifacts.</para>
            /// </summary>
            [NameInMap("artifacts")]
            [Validation(Required=false)]
            public List<ListArtifactsResponseBodyDataArtifacts> Artifacts { get; set; }
            public class ListArtifactsResponseBodyDataArtifacts : TeaModel {
                /// <summary>
                /// <para>The artifact ID, which uniquely identifies an analysis artifact.</para>
                /// 
                /// <b>Example:</b>
                /// <para>01J5ZKQ8M7N2P4R6T8V0W2X4Y6</para>
                /// </summary>
                [NameInMap("artifactId")]
                [Validation(Required=false)]
                public string ArtifactId { get; set; }

                /// <summary>
                /// <para>The MIME type of the artifact content, such as text/markdown, text/csv, or application/json.</para>
                /// 
                /// <b>Example:</b>
                /// <para>text/markdown</para>
                /// </summary>
                [NameInMap("contentType")]
                [Validation(Required=false)]
                public string ContentType { get; set; }

                /// <summary>
                /// <para>The ID of the conversation in which the artifact was generated.</para>
                /// 
                /// <b>Example:</b>
                /// <para>123456789012****#cn-shanghai#1ee04bea-0488-46b6-b85b-827e3cd37e55</para>
                /// </summary>
                [NameInMap("conversationId")]
                [Validation(Required=false)]
                public string ConversationId { get; set; }

                /// <summary>
                /// <para>The title of the conversation in which the artifact was generated.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sales Trend Analysis for the Last 30 Days</para>
                /// </summary>
                [NameInMap("conversationTitle")]
                [Validation(Required=false)]
                public string ConversationTitle { get; set; }

                /// <summary>
                /// <para>The time when the artifact was created. The time is displayed in UTC and follows the RFC 3339 format, such as 2026-08-27T08:53:38.000Z.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-08-27T08:53:38.000Z</para>
                /// </summary>
                [NameInMap("createdAt")]
                [Validation(Required=false)]
                public string CreatedAt { get; set; }

                /// <summary>
                /// <para>The metadata of the artifact. The content varies based on the artifact type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;bytes&quot;:20480,&quot;sha256&quot;:&quot;a1b2c3d4e5f60718293a4b5c6d7e8f90123456789abcdef0123456789abcdef0&quot;,&quot;verified&quot;:true,&quot;runId&quot;:&quot;9f8e7d6c5b4a39281706f5e4d3c2b1a0&quot;,&quot;projectName&quot;:&quot;odps_project&quot;}</para>
                /// </summary>
                [NameInMap("metadata")]
                [Validation(Required=false)]
                public Dictionary<string, object> Metadata { get; set; }

                /// <summary>
                /// <para>The relative storage path of the artifact file, which is used to retrieve the artifact content.</para>
                /// 
                /// <b>Example:</b>
                /// <para>reports/sales-trend-analysis.md</para>
                /// </summary>
                [NameInMap("path")]
                [Validation(Required=false)]
                public string Path { get; set; }

                /// <summary>
                /// <para>The title of the artifact.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sales Trend Analysis Report for the Last 30 Days</para>
                /// </summary>
                [NameInMap("title")]
                [Validation(Required=false)]
                public string Title { get; set; }

                /// <summary>
                /// <para>The artifact type. Valid values: dataset, table, chart, dashboard, report, sql, python, maxframe, and udf.</para>
                /// 
                /// <b>Example:</b>
                /// <para>report</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

                /// <summary>
                /// <para>The time when the artifact was last updated. The time is displayed in UTC and follows the RFC 3339 format, such as 2026-08-27T08:53:38.000Z.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-08-27T08:53:38.000Z</para>
                /// </summary>
                [NameInMap("updatedAt")]
                [Validation(Required=false)]
                public string UpdatedAt { get; set; }

            }

            /// <summary>
            /// <para>The maximum number of entries to return for the current request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>50</para>
            /// </summary>
            [NameInMap("maxResults")]
            [Validation(Required=false)]
            public int? MaxResults { get; set; }

            /// <summary>
            /// <para>The pagination token for the next page. An empty string indicates that no more data is available.</para>
            /// 
            /// <b>Example:</b>
            /// <para>eyJvZmZzZXQiOjUwfQ==</para>
            /// </summary>
            [NameInMap("nextToken")]
            [Validation(Required=false)]
            public string NextToken { get; set; }

            /// <summary>
            /// <para>The UTF-8 body of the corresponding HTML or Markdown file returned when reportPath is specified. The maximum size of a single file is 1 MiB.</para>
            /// 
            /// <b>Example:</b>
            /// <h1>SQL AI Tuning Optimization Daily Report\n\nCheck SQL jobs that consume a large amount of resources</h1>
            /// </summary>
            [NameInMap("reportContent")]
            [Validation(Required=false)]
            public string ReportContent { get; set; }

            /// <summary>
            /// <para>Indicates whether the shared read permissions of the main account system task are used.</para>
            /// </summary>
            [NameInMap("sharedSystemTask")]
            [Validation(Required=false)]
            public bool? SharedSystemTask { get; set; }

        }

        /// <summary>
        /// <para>The error code. This field is not returned if the call is successful. If the call fails, a specific error code is returned to help identify the cause of the error.</para>
        /// 
        /// <b>Example:</b>
        /// <para>InvalidParameter</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message. This field is not returned if the call is successful. If the call fails, a human-readable error description is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The specified parameter is invalid.</para>
        /// </summary>
        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The business status code. This field is not returned if the call is successful. If the call fails, the corresponding HTTP error code is returned, such as 400, 403, 404, or 500.</para>
        /// 
        /// <b>Example:</b>
        /// <para>400</para>
        /// </summary>
        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        /// <summary>
        /// <para>The request ID, which uniquely identifies the request. You can use this ID for troubleshooting and log correlation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A3F5B7C9-1D2E-4F6A-8B9C-0D1E2F3A4B5C</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
