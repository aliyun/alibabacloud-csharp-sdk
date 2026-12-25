// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class RetrieveKnowledgePointsResponseBody : TeaModel {
        /// <summary>
        /// <para>The business error code. This field may be omitted if the request is successful. If the request fails, the common error response protocol is followed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>InvalidParameter</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The knowledge point summaries, relationship paths, candidates for ambiguous matches, and warnings for the current search.</para>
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
                /// <para>The candidate graph nodes when ambiguity exists. Each candidate carries a KnowledgeBaseId, Type, and Id for retrieving details, which does not indicate that the user has confirmed the selection.</para>
                /// </summary>
                [NameInMap("Candidates")]
                [Validation(Required=false)]
                public List<RetrieveKnowledgePointsResponseBodyDataAmbiguitiesCandidates> Candidates { get; set; }
                public class RetrieveKnowledgePointsResponseBodyDataAmbiguitiesCandidates : TeaModel {
                    /// <summary>
                    /// <para>The ID used to locate the knowledge point. Copy this value exactly as it appears in the search results and use it together with the corresponding KnowledgeBaseId and Type. Do not parse or convert this value.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>node-sales</para>
                    /// </summary>
                    [NameInMap("Id")]
                    [Validation(Required=false)]
                    public string Id { get; set; }

                    /// <summary>
                    /// <para>The ID of the knowledge base to which the knowledge point belongs. This parameter is used together with Type and Id to locate the knowledge point.</para>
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
                    /// <para>The category used to retrieve the knowledge point. Use GRAPH for the current focus objects and graph nodes.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>GRAPH</para>
                    /// </summary>
                    [NameInMap("Type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                }

                /// <summary>
                /// <para>The name or description of the unresolved referent in the query.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sales revenue</para>
                /// </summary>
                [NameInMap("Mention")]
                [Validation(Required=false)]
                public string Mention { get; set; }

            }

            /// <summary>
            /// <para>The object relationship paths matched in the current search. These paths do not correspond to the Results array by index, and the system does not guarantee that all relationships are exhaustively listed.</para>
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
                    /// <para>The Id of the source node in the Nodes array of the same path.</para>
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
                    /// <para>The Id of the destination node in the Nodes array of the same path.</para>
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
                    /// <para>The ID used to locate the knowledge point. Copy this value exactly as it appears in the search results and use it together with the corresponding KnowledgeBaseId and Type. Do not parse or convert this value.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>node-sales</para>
                    /// </summary>
                    [NameInMap("Id")]
                    [Validation(Required=false)]
                    public string Id { get; set; }

                    /// <summary>
                    /// <para>The ID of the knowledge base to which the knowledge point belongs. This parameter is used together with Type and Id to locate the knowledge point.</para>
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
                    /// <para>The category used to retrieve the knowledge point. Use GRAPH for the current focus objects and graph nodes.</para>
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
            /// <para>Knowledge point summaries ranked using a common relevance measure. The total number of results across knowledge bases does not exceed MaxResults. The results can include GRAPH, WIKI, and KNOWLEDGE_CONTENT.</para>
            /// </summary>
            [NameInMap("Results")]
            [Validation(Required=false)]
            public List<RetrieveKnowledgePointsResponseBodyDataResults> Results { get; set; }
            public class RetrieveKnowledgePointsResponseBodyDataResults : TeaModel {
                /// <summary>
                /// <para>The published business definition of the metric. This parameter is omitted if no reliable definition is available.</para>
                /// 
                /// <b>Example:</b>
                /// <para>The sum of the actual payment amounts of paid orders</para>
                /// </summary>
                [NameInMap("Definition")]
                [Validation(Required=false)]
                public string Definition { get; set; }

                /// <summary>
                /// <para>The published and verifiable complete calculation expression of the metric. This parameter is omitted if no reliable formula is available.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SUM(paid_amount)</para>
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
                /// <para>The ID used to locate the knowledge point. Copy this value exactly as it appears in the search results and use it together with the corresponding KnowledgeBaseId and Type. Do not parse or convert this value.</para>
                /// 
                /// <b>Example:</b>
                /// <para>node-sales</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <para>The ID of the knowledge base to which the knowledge point belongs. This parameter is used together with Type and Id to locate the knowledge point.</para>
                /// 
                /// <b>Example:</b>
                /// <para>12345678-1234-4234-8234-123456789abc</para>
                /// </summary>
                [NameInMap("KnowledgeBaseId")]
                [Validation(Required=false)]
                public string KnowledgeBaseId { get; set; }

                /// <summary>
                /// <para>The semantic context returned when a metric in the knowledge graph matches the query. The object can contain the following string fields: Definition (business definition), Expression (calculation expression), ExpressionDialect (expression dialect), and CalculationInstructions (calculation rules, such as deduplication rules and filter conditions). Only fields with values are returned. This object is omitted if no semantic information is available. The search summary may be incomplete. To view details, call GetKnowledgePoint by using the KnowledgeBaseId, Type, and Id from the result.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;Definition&quot;: &quot;The sum of the actual payment amounts of paid orders.&quot;, &quot;Expression&quot;: &quot;SUM(paid_amount)&quot;, &quot;ExpressionDialect&quot;: &quot;sql&quot;, &quot;CalculationInstructions&quot;: &quot;Only successfully paid orders are counted, and each order is counted once.&quot;}</para>
                /// </summary>
                [NameInMap("SemanticContext")]
                [Validation(Required=false)]
                public Dictionary<string, object> SemanticContext { get; set; }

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
                    /// <para>The full file name of the original document used for building, not the name of the current knowledge point snippet.</para>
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
                /// <para>The category used to retrieve the knowledge point. GRAPH indicates a local graph, WIKI indicates a topic page, and KNOWLEDGE_CONTENT indicates knowledge content.</para>
                /// 
                /// <b>Example:</b>
                /// <para>GRAPH</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The truncation, scope limitation, or degradation warnings for the current call. Use Code for programmatic judgment, and use Message only for human-readable explanations.</para>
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
                /// <para>The sanitized human-readable explanation of the current warning. Use Code for programmatic judgment instead of relying on the text.</para>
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
        /// <para>The human-readable explanation of the business error. This field may be omitted if the request is successful. When troubleshooting a failure, provide RequestId as well.</para>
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
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
