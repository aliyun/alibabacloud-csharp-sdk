// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class RetrieveKnowledgePointsResponseBody : TeaModel {
        /// <summary>
        /// <para>The business error code. This field may be omitted on success. Failures follow the standard error response format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>InvalidParameter</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The knowledge point summaries, relationship paths, candidates for ambiguous matches, and warnings for this search.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public RetrieveKnowledgePointsResponseBodyData Data { get; set; }
        public class RetrieveKnowledgePointsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The ambiguity descriptions and candidate objects returned when the target is not yet confirmed.</para>
            /// </summary>
            [NameInMap("Ambiguities")]
            [Validation(Required=false)]
            public List<RetrieveKnowledgePointsResponseBodyDataAmbiguities> Ambiguities { get; set; }
            public class RetrieveKnowledgePointsResponseBodyDataAmbiguities : TeaModel {
                /// <summary>
                /// <para>Candidate graph nodes for an ambiguous match. For each candidate, use its <c>KnowledgeBaseId</c>, <c>Type</c>, and <c>Id</c> to read its details. The presence of a candidate does not indicate that the user selected it.</para>
                /// </summary>
                [NameInMap("Candidates")]
                [Validation(Required=false)]
                public List<RetrieveKnowledgePointsResponseBodyDataAmbiguitiesCandidates> Candidates { get; set; }
                public class RetrieveKnowledgePointsResponseBodyDataAmbiguitiesCandidates : TeaModel {
                    /// <summary>
                    /// <para>The ID used to locate the knowledge point. Copy it exactly as shown in the search results and use it with the associated <c>KnowledgeBaseId</c> and <c>Type</c>. Do not parse or convert it.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>node-sales</para>
                    /// </summary>
                    [NameInMap("Id")]
                    [Validation(Required=false)]
                    public string Id { get; set; }

                    /// <summary>
                    /// <para>The ID of the knowledge base that contains the knowledge point. Use it with <c>Type</c> and <c>Id</c> to locate the knowledge point.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>12345678-1234-4234-8234-123456789abc</para>
                    /// </summary>
                    [NameInMap("KnowledgeBaseId")]
                    [Validation(Required=false)]
                    public string KnowledgeBaseId { get; set; }

                    /// <summary>
                    /// <para>The display title of the current knowledge point.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Sales revenue</para>
                    /// </summary>
                    [NameInMap("Title")]
                    [Validation(Required=false)]
                    public string Title { get; set; }

                    /// <summary>
                    /// <para>The category used to read the knowledge point. Use <c>GRAPH</c> for current focus objects and graph nodes.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>GRAPH</para>
                    /// </summary>
                    [NameInMap("Type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                }

                /// <summary>
                /// <para>The name or description in the query whose referenced object has yet to be identified.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sales revenue</para>
                /// </summary>
                [NameInMap("Mention")]
                [Validation(Required=false)]
                public string Mention { get; set; }

            }

            /// <summary>
            /// <para>The relationship paths between objects matched by this search. Path indexes do not correspond to indexes in <c>Results</c>. The search may return only some of the relationships.</para>
            /// </summary>
            [NameInMap("Paths")]
            [Validation(Required=false)]
            public List<RetrieveKnowledgePointsResponseBodyDataPaths> Paths { get; set; }
            public class RetrieveKnowledgePointsResponseBodyDataPaths : TeaModel {
                /// <summary>
                /// <para>The directed relationships that connect the nodes in the Nodes array of the current path.</para>
                /// </summary>
                [NameInMap("Edges")]
                [Validation(Required=false)]
                public List<RetrieveKnowledgePointsResponseBodyDataPathsEdges> Edges { get; set; }
                public class RetrieveKnowledgePointsResponseBodyDataPathsEdges : TeaModel {
                    /// <summary>
                    /// <para>The <c>Id</c> of the start node in <c>Nodes</c> for this path.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>node-sales</para>
                    /// </summary>
                    [NameInMap("FromId")]
                    [Validation(Required=false)]
                    public string FromId { get; set; }

                    /// <summary>
                    /// <para>The public relationship type directed from the source node to the destination node. For example, CALCULATED_FROM indicates that the source node is calculated based on the destination node. You cannot infer the complete formula solely based on the relationship type.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>CALCULATED_FROM</para>
                    /// </summary>
                    [NameInMap("RelationType")]
                    [Validation(Required=false)]
                    public string RelationType { get; set; }

                    /// <summary>
                    /// <para>The <c>Id</c> of the end node in <c>Nodes</c> for this path.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>node-orders</para>
                    /// </summary>
                    [NameInMap("ToId")]
                    [Validation(Required=false)]
                    public string ToId { get; set; }

                }

                /// <summary>
                /// <para>The graph nodes in the current relationship path. You can retrieve the details of each node by using its KnowledgeBaseId, Type, and Id.</para>
                /// </summary>
                [NameInMap("Nodes")]
                [Validation(Required=false)]
                public List<RetrieveKnowledgePointsResponseBodyDataPathsNodes> Nodes { get; set; }
                public class RetrieveKnowledgePointsResponseBodyDataPathsNodes : TeaModel {
                    /// <summary>
                    /// <para>The ID used to locate the knowledge point. Copy it exactly as shown in the search results and use it with the associated <c>KnowledgeBaseId</c> and <c>Type</c>. Do not parse or convert it.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>node-sales</para>
                    /// </summary>
                    [NameInMap("Id")]
                    [Validation(Required=false)]
                    public string Id { get; set; }

                    /// <summary>
                    /// <para>The ID of the knowledge base that contains the knowledge point. Use it with <c>Type</c> and <c>Id</c> to locate the knowledge point.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>12345678-1234-4234-8234-123456789abc</para>
                    /// </summary>
                    [NameInMap("KnowledgeBaseId")]
                    [Validation(Required=false)]
                    public string KnowledgeBaseId { get; set; }

                    /// <summary>
                    /// <para>The display title of the current knowledge point.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Sales revenue</para>
                    /// </summary>
                    [NameInMap("Title")]
                    [Validation(Required=false)]
                    public string Title { get; set; }

                    /// <summary>
                    /// <para>The category used to read the knowledge point. Use <c>GRAPH</c> for current focus objects and graph nodes.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>GRAPH</para>
                    /// </summary>
                    [NameInMap("Type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                }

            }

            /// <summary>
            /// <para>Knowledge point summaries ranked by relevance across all knowledge bases. The total number of results does not exceed <c>MaxResults</c>. Results can include <c>GRAPH</c>, <c>WIKI</c>, and <c>KNOWLEDGE_CONTENT</c>.</para>
            /// </summary>
            [NameInMap("Results")]
            [Validation(Required=false)]
            public List<RetrieveKnowledgePointsResponseBodyDataResults> Results { get; set; }
            public class RetrieveKnowledgePointsResponseBodyDataResults : TeaModel {
                /// <summary>
                /// <para>The published business definition of the metric. This parameter is omitted if no reliable definition is available.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Distinct count by refund order number.</para>
                /// </summary>
                [NameInMap("Definition")]
                [Validation(Required=false)]
                public string Definition { get; set; }

                /// <summary>
                /// <para>The published and verifiable complete calculation expression of the metric. This parameter is omitted if no reliable formula is available.</para>
                /// 
                /// <b>Example:</b>
                /// <para>COUNT(DISTINCT refund_id)</para>
                /// </summary>
                [NameInMap("Expression")]
                [Validation(Required=false)]
                public string Expression { get; set; }

                /// <summary>
                /// <para>The explicitly annotated expression dialect of the published definition. This parameter is omitted if no dialect is annotated.</para>
                /// 
                /// <b>Example:</b>
                /// <para>sql</para>
                /// </summary>
                [NameInMap("ExpressionDialect")]
                [Validation(Required=false)]
                public string ExpressionDialect { get; set; }

                /// <summary>
                /// <para>The ID used to locate the knowledge point. Copy it exactly as shown in the search results and use it with the associated <c>KnowledgeBaseId</c> and <c>Type</c>. Do not parse or convert it.</para>
                /// 
                /// <b>Example:</b>
                /// <para>node-sales</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <para>The ID of the knowledge base that contains the knowledge point. Use it with <c>Type</c> and <c>Id</c> to locate the knowledge point.</para>
                /// 
                /// <b>Example:</b>
                /// <para>12345678-1234-4234-8234-123456789abc</para>
                /// </summary>
                [NameInMap("KnowledgeBaseId")]
                [Validation(Required=false)]
                public string KnowledgeBaseId { get; set; }

                /// <summary>
                /// <para>The download information of the uploaded original documents explicitly associated with the current content. This parameter is omitted if no reliable source is available or if the caller lacks read permissions for the original files. The ability to retrieve a knowledge point does not imply the permission to download the complete original file.</para>
                /// </summary>
                [NameInMap("Sources")]
                [Validation(Required=false)]
                public List<RetrieveKnowledgePointsResponseBodyDataResultsSources> Sources { get; set; }
                public class RetrieveKnowledgePointsResponseBodyDataResultsSources : TeaModel {
                    /// <summary>
                    /// <para>The temporary HTTPS download URL of the original file, valid for 2 hours. This URL is returned only when the source can be reliably located and the caller has read permissions for the original file. Do not forward this URL publicly or store it for long-term use.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para><a href="https://example.com/sales-policy.pdf">https://example.com/sales-policy.pdf</a></para>
                    /// </summary>
                    [NameInMap("DownloadUrl")]
                    [Validation(Required=false)]
                    public string DownloadUrl { get; set; }

                    /// <summary>
                    /// <para>The expiration time of the download URL, as a UNIX timestamp in milliseconds.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1794376800000</para>
                    /// </summary>
                    [NameInMap("ExpirationTime")]
                    [Validation(Required=false)]
                    public long? ExpirationTime { get; set; }

                    /// <summary>
                    /// <para>The full file name of the original document used to build the knowledge base. This field does not give the name of the current knowledge point snippet.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Sales_policy.pdf</para>
                    /// </summary>
                    [NameInMap("FileName")]
                    [Validation(Required=false)]
                    public string FileName { get; set; }

                }

                /// <summary>
                /// <para>The readable summary of the knowledge point. The summary is not guaranteed to contain the complete content. To obtain details, call GetKnowledgePoint.</para>
                /// 
                /// <b>Example:</b>
                /// <para>The sales revenue metric and its associated order table</para>
                /// </summary>
                [NameInMap("Summary")]
                [Validation(Required=false)]
                public string Summary { get; set; }

                /// <summary>
                /// <para>The display title of the current knowledge point.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sales revenue</para>
                /// </summary>
                [NameInMap("Title")]
                [Validation(Required=false)]
                public string Title { get; set; }

                /// <summary>
                /// <para>The read category of the knowledge point. GRAPH indicates a local graph, WIKI indicates a topic page, and KNOWLEDGE_CONTENT indicates knowledge content.</para>
                /// 
                /// <b>Example:</b>
                /// <para>GRAPH</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>Warnings about truncation, scope restrictions, or degraded operation for this request. Use <c>Code</c> for programmatic checks. <c>Message</c> provides a human-readable explanation.</para>
            /// </summary>
            [NameInMap("Warnings")]
            [Validation(Required=false)]
            public List<RetrieveKnowledgePointsResponseBodyDataWarnings> Warnings { get; set; }
            public class RetrieveKnowledgePointsResponseBodyDataWarnings : TeaModel {
                /// <summary>
                /// <para>The truncation or degradation warning code. For example, CONTENT_TRUNCATED indicates that the content is truncated, and SOURCE_UNAVAILABLE indicates that the original file download is temporarily unavailable.</para>
                /// 
                /// <b>Example:</b>
                /// <para>CONTENT_TRUNCATED</para>
                /// </summary>
                [NameInMap("Code")]
                [Validation(Required=false)]
                public string Code { get; set; }

                /// <summary>
                /// <para>A sanitized, human-readable explanation of the warning. Use <c>Code</c> for programmatic checks.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Some content exceeded the length limit and was truncated</para>
                /// </summary>
                [NameInMap("Message")]
                [Validation(Required=false)]
                public string Message { get; set; }

            }

        }

        /// <summary>
        /// <para>The human-readable description of the business error. This field may be omitted on success. Include <c>RequestId</c> when troubleshooting a failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The request parameters are invalid.</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request, which can be used to troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>00000000-0000-4000-8000-000000000001</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
