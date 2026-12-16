// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class ListKnowledgePointsResponseBody : TeaModel {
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
        /// <para>The summaries of the knowledge points on the current page and the cursor for the next page.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public ListKnowledgePointsResponseBodyData Data { get; set; }
        public class ListKnowledgePointsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The summaries of the knowledge points that the caller has permission to read on the current page. You can use the KnowledgeBaseId, Type, and Id of each item directly in GetKnowledgePoint.</para>
            /// </summary>
            [NameInMap("KnowledgePoints")]
            [Validation(Required=false)]
            public List<ListKnowledgePointsResponseBodyDataKnowledgePoints> KnowledgePoints { get; set; }
            public class ListKnowledgePointsResponseBodyDataKnowledgePoints : TeaModel {
                /// <summary>
                /// <para>The read identifier of the current knowledge point. For GRAPH, it is the ID of the local graph entry node. For WIKI, it is the page ID. For KNOWLEDGE_CONTENT, it is the content ID. Use this value as is in GetKnowledgePoint without parsing or concatenation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>node-sales</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <para>The ID of the knowledge base to which the knowledge point belongs. This ID is used together with Type and Id to locate the knowledge point.</para>
                /// 
                /// <b>Example:</b>
                /// <para>12345678-1234-4234-8234-123456789abc</para>
                /// </summary>
                [NameInMap("KnowledgeBaseId")]
                [Validation(Required=false)]
                public string KnowledgeBaseId { get; set; }

                /// <summary>
                /// <para>The readable summary of the knowledge point. The summary is not guaranteed to contain the complete content. To obtain the details, call GetKnowledgePoint.</para>
                /// 
                /// <b>Example:</b>
                /// <para>The sales amount metric and its associated order table.</para>
                /// </summary>
                [NameInMap("Summary")]
                [Validation(Required=false)]
                public string Summary { get; set; }

                /// <summary>
                /// <para>The readable title of the knowledge point. For GRAPH, the entry node name is used.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sales amount</para>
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
            /// <para>The pagination cursor. Do not specify this parameter for the first page. For subsequent pages, pass the NextToken value from the previous response as is, and keep the knowledge base, type, and page size unchanged. An empty cursor indicates the end of the list. If the current page is empty but the cursor is not empty, continue querying.</para>
            /// 
            /// <b>Example:</b>
            /// <para>eyJvZmZzZXQiOjIwfQ</para>
            /// </summary>
            [NameInMap("NextToken")]
            [Validation(Required=false)]
            public string NextToken { get; set; }

        }

        /// <summary>
        /// <para>The maximum number of knowledge bases to return per page. Valid values: 1 to 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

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
        /// <para>The unique identifier of the request. You can use this ID to troubleshoot issues.</para>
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
