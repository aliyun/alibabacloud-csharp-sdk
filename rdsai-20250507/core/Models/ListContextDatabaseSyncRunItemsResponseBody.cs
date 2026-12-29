// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.RdsAi20250507.Models
{
    public class ListContextDatabaseSyncRunItemsResponseBody : TeaModel {
        /// <summary>
        /// <para>The error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Example value</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The returned data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public ListContextDatabaseSyncRunItemsResponseBodyData Data { get; set; }
        public class ListContextDatabaseSyncRunItemsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The data list.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;SourceRecordId&quot;:&quot;sr-as1llqmkol****&quot;, &quot;ArtifactIndex&quot;:0, &quot;ProviderDocumentId&quot;:&quot;doc-1234567890&quot;, &quot;Title&quot;:&quot;Project plan&quot;}]</para>
            /// </summary>
            [NameInMap("Items")]
            [Validation(Required=false)]
            public List<ListContextDatabaseSyncRunItemsResponseBodyDataItems> Items { get; set; }
            public class ListContextDatabaseSyncRunItemsResponseBodyDataItems : TeaModel {
                /// <summary>
                /// <para>The document shard index.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("ArtifactIndex")]
                [Validation(Required=false)]
                public int? ArtifactIndex { get; set; }

                /// <summary>
                /// <para>The ContextDB document ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cd-as1llqmkol****</para>
                /// </summary>
                [NameInMap("CtxdbDocumentId")]
                [Validation(Required=false)]
                public string CtxdbDocumentId { get; set; }

                /// <summary>
                /// <para>The fine-grained execution status of the current synchronization item, which indicates the processing result of a single document in this run. Common valid values include uploaded, uploaded-pending-review, upload-accepted, upload-busy, metadata-updating, metadata-updated, migrated, failed, source-failed, replace, warning, deferred, resume, skip, skipped, unsupported, and cancelled.</para>
                /// 
                /// <b>Example:</b>
                /// <para>uploaded</para>
                /// </summary>
                [NameInMap("Decision")]
                [Validation(Required=false)]
                public string Decision { get; set; }

                /// <summary>
                /// <para>The aggregated display status of the current synchronization item. Known mappings include success, failure, processing, and skipped. Unknown Decision values are passed through as-is.</para>
                /// 
                /// <b>Example:</b>
                /// <para>success</para>
                /// </summary>
                [NameInMap("DecisionCategory")]
                [Validation(Required=false)]
                public string DecisionCategory { get; set; }

                /// <summary>
                /// <para>The item type. This field is returned only for source directory node items and is fixed to node. This field is not returned for document items.</para>
                /// 
                /// <b>Example:</b>
                /// <para>node</para>
                /// </summary>
                [NameInMap("ItemKind")]
                [Validation(Required=false)]
                public string ItemKind { get; set; }

                /// <summary>
                /// <para>The number of link hops, which indicates how many levels of intra-document links the document has passed through from the user-selected scope to be brought into the current synchronization. The value starts from 1, and the upper limit is determined by the linkDepth parameter in the datasource config. If the same document is linked by multiple paths, the minimum number of hops is used. Documents within the user-selected scope, including child documents expanded along the folder, are not brought in by links, and null is returned.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("LinkHop")]
                [Validation(Required=false)]
                public int? LinkHop { get; set; }

                /// <summary>
                /// <para>The document ID of the source parent document on the source side, which is the previous-hop document that contains the link in its body and brings this document into the current synchronization. This field is returned together with LinkHop. For documents within the user-selected scope, null is returned.</para>
                /// 
                /// <b>Example:</b>
                /// <para>doc-1234567890</para>
                /// </summary>
                [NameInMap("LinkParentProviderDocumentId")]
                [Validation(Required=false)]
                public string LinkParentProviderDocumentId { get; set; }

                /// <summary>
                /// <para>The stable identifier of the source node, which is the SHA-256 digest of the source node key. The identifier remains the same for the same source directory node across multiple runs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>bd2d3443092793b588b5f9bb5919e787939de4306cc0839cdd04d0cad579e08d</para>
                /// </summary>
                [NameInMap("NodeItemKey")]
                [Validation(Required=false)]
                public string NodeItemKey { get; set; }

                /// <summary>
                /// <para>The synchronization result of the source node. This field is returned only when result fields are available. It is not returned in the pending state.</para>
                /// </summary>
                [NameInMap("NodeResult")]
                [Validation(Required=false)]
                public ListContextDatabaseSyncRunItemsResponseBodyDataItemsNodeResult NodeResult { get; set; }
                public class ListContextDatabaseSyncRunItemsResponseBodyDataItemsNodeResult : TeaModel {
                    /// <summary>
                    /// <para>Indicates whether the destination node name is inconsistent with the source and is retained. A value of true indicates that the user has modified the name and this run does not overwrite it.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("DisplayNameConflict")]
                    [Validation(Required=false)]
                    public bool? DisplayNameConflict { get; set; }

                    /// <summary>
                    /// <para>Indicates whether the destination node location is inconsistent with the source and is retained. A value of true indicates that the user has moved the parent directory of the node and this run does not overwrite it.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("ParentConflict")]
                    [Validation(Required=false)]
                    public bool? ParentConflict { get; set; }

                    /// <summary>
                    /// <para>The ID of the corresponding node, such as a folder or document, in the destination knowledge base.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>ad8c944a-d286-48f1-a6c1-f1693371c0bb</para>
                    /// </summary>
                    [NameInMap("TargetNodeId")]
                    [Validation(Required=false)]
                    public string TargetNodeId { get; set; }

                    /// <summary>
                    /// <para>The destination node type. A value of FOLDER indicates a folder, and FILE indicates a document. This field is returned only when the write operation on the destination side is confirmed.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>FOLDER</para>
                    /// </summary>
                    [NameInMap("TargetNodeType")]
                    [Validation(Required=false)]
                    public string TargetNodeType { get; set; }

                }

                /// <summary>
                /// <para>The source document ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>doc-1234567890</para>
                /// </summary>
                [NameInMap("ProviderDocumentId")]
                [Validation(Required=false)]
                public string ProviderDocumentId { get; set; }

                /// <summary>
                /// <para>The processing reason or failure reason.</para>
                /// 
                /// <b>Example:</b>
                /// <para>The data source authorization has expired</para>
                /// </summary>
                [NameInMap("Reason")]
                [Validation(Required=false)]
                public string Reason { get; set; }

                /// <summary>
                /// <para>The size in bytes.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1048576</para>
                /// </summary>
                [NameInMap("SizeBytes")]
                [Validation(Required=false)]
                public long? SizeBytes { get; set; }

                /// <summary>
                /// <para>The source path.</para>
                /// 
                /// <b>Example:</b>
                /// <para>/R&amp;D documents/Project plan</para>
                /// </summary>
                [NameInMap("SourcePath")]
                [Validation(Required=false)]
                public string SourcePath { get; set; }

                /// <summary>
                /// <para>The source record ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>sr-as1llqmkol****</para>
                /// </summary>
                [NameInMap("SourceRecordId")]
                [Validation(Required=false)]
                public string SourceRecordId { get; set; }

                /// <summary>
                /// <para>The title.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Project plan</para>
                /// </summary>
                [NameInMap("Title")]
                [Validation(Required=false)]
                public string Title { get; set; }

                /// <summary>
                /// <para>The update time.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-09-23T10:00:00+08:00</para>
                /// </summary>
                [NameInMap("UpdatedAt")]
                [Validation(Required=false)]
                public string UpdatedAt { get; set; }

                /// <summary>
                /// <para>The node write status. A value of pending indicates that the write operation on the destination side is not yet confirmed. A value of settled indicates that a conclusion has been reached in this run.</para>
                /// 
                /// <b>Example:</b>
                /// <para>settled</para>
                /// </summary>
                [NameInMap("WriteState")]
                [Validation(Required=false)]
                public string WriteState { get; set; }

            }

            /// <summary>
            /// <para>The page number, starting from 1.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Page")]
            [Validation(Required=false)]
            public int? Page { get; set; }

            /// <summary>
            /// <para>The number of entries per page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of entries.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("Total")]
            [Validation(Required=false)]
            public int? Total { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public long? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Example value</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>id-001</para>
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
