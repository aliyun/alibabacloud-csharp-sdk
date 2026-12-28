// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class UpdateChunkResponseBody : TeaModel {
        /// <summary>
        /// <para>The stable result code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SUCCESS</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>For pure enable or disable operations, COMPLETED and the final state of each item are returned synchronously, indicating that the current write operation is complete. This does not change the original processing status of the asset or guarantee that concurrently published new results inherit the modifications. Polling is not required. When the content parameter is included, poll the current status returned by GetAsset until it reaches COMPLETED or FAILED. For the cause of failure, see lastError. GetAsset does not accept clientToken or return chunkUpdate. ACCEPTED does not indicate completion.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public UpdateChunkResponseBodyData Data { get; set; }
        public class UpdateChunkResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The target asset for processing.</para>
            /// 
            /// <b>Example:</b>
            /// <para>asset-001</para>
            /// </summary>
            [NameInMap("assetId")]
            [Validation(Required=false)]
            public string AssetId { get; set; }

            /// <summary>
            /// <para>The itemized results returned by UpdateChunk or UpdateChunks. Synchronous enable or disable operations directly return the final results. Asynchronous content editing returns the acceptance results, and idempotent replays return the recorded request results. You can query the current status of the document by calling GetAsset. GetAsset does not return this field. The itemized results are not represented by the top-level success parameter of the operation.</para>
            /// </summary>
            [NameInMap("chunkUpdate")]
            [Validation(Required=false)]
            public UpdateChunkResponseBodyDataChunkUpdate ChunkUpdate { get; set; }
            public class UpdateChunkResponseBodyDataChunkUpdate : TeaModel {
                /// <summary>
                /// <para>The clientToken of the original UpdateChunk request. This parameter is returned only for asynchronous content editing and is used for idempotent retries. GetAsset does not accept or return clientToken. Pure enable or disable operations do not create asynchronous receipts. If the same token is reused with different parameters within the same asset, IdempotencyConflict is returned.</para>
                /// 
                /// <b>Example:</b>
                /// <para>chunk-update-001</para>
                /// </summary>
                [NameInMap("clientToken")]
                [Validation(Required=false)]
                public string ClientToken { get; set; }

                /// <summary>
                /// <para>The reserved expiration time for retaining idempotent results. This parameter is not currently output and is not used as the basis for document status queries or automatic retries.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-11-03T02:05:00Z</para>
                /// </summary>
                [NameInMap("expiresAt")]
                [Validation(Required=false)]
                public string ExpiresAt { get; set; }

                /// <summary>
                /// <para>The number of failed items in this request. When asynchronous content editing is still in the ACCEPTED state, a value of 0 does not indicate that the modification is successful.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("failedCount")]
                [Validation(Required=false)]
                public int? FailedCount { get; set; }

                /// <summary>
                /// <para>The itemized results of the current UpdateChunk or UpdateChunks request. Synchronous enable or disable operations return SUCCEEDED or FAILED, and batch operations allow partial success. Content editing first returns ACCEPTED, and idempotent replays may return recorded processing results. You can determine whether the current document is completed by checking the status returned by GetAsset. The itemized results are independent of the top-level success parameter.</para>
                /// </summary>
                [NameInMap("results")]
                [Validation(Required=false)]
                public List<UpdateChunkResponseBodyDataChunkUpdateResults> Results { get; set; }
                public class UpdateChunkResponseBodyDataChunkUpdateResults : TeaModel {
                    /// <summary>
                    /// <para>The target sequence number for this modification.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("chunkSeq")]
                    [Validation(Required=false)]
                    public int? ChunkSeq { get; set; }

                    /// <summary>
                    /// <para>The desensitized reason for the failure. It does not contain internal task, execution, or physical storage identifiers.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>The target chunk does not exist</para>
                    /// </summary>
                    [NameInMap("failureReason")]
                    [Validation(Required=false)]
                    public string FailureReason { get; set; }

                    /// <summary>
                    /// <para>The status of the item. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>ACCEPTED: The content editing is accepted but not completed.</description></item>
                    /// <item><description>SUCCEEDED: The pure enable or disable operation has been written to the target determined at the beginning of the request, or the content editing has been published. It is not guaranteed that concurrently published new results inherit the enable or disable operations.</description></item>
                    /// <item><description>FAILED: The item is not completed.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>ACCEPTED</para>
                    /// </summary>
                    [NameInMap("status")]
                    [Validation(Required=false)]
                    public string Status { get; set; }

                    /// <summary>
                    /// <para>Indicates whether the item is successfully executed. This parameter is returned only in the final state. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>true: The status is SUCCEEDED.</description></item>
                    /// <item><description>false: The status is FAILED.
                    /// This parameter is not returned when the status is ACCEPTED. An accepted status does not indicate a successful write operation. This parameter is independent of the top-level success parameter that indicates request acceptance or query success.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("success")]
                    [Validation(Required=false)]
                    public bool? Success { get; set; }

                }

                /// <summary>
                /// <para>The number of chunks submitted in this request. The value is 1 for UpdateChunk and 1 to 100 for UpdateChunks.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("totalCount")]
                [Validation(Required=false)]
                public int? TotalCount { get; set; }

            }

            /// <summary>
            /// <para>The target knowledge base.</para>
            /// 
            /// <b>Example:</b>
            /// <para>kb-001</para>
            /// </summary>
            [NameInMap("knowledgeBaseId")]
            [Validation(Required=false)]
            public string KnowledgeBaseId { get; set; }

            /// <summary>
            /// <para>The desensitized summary of the current processing error.</para>
            /// </summary>
            [NameInMap("lastError")]
            [Validation(Required=false)]
            public UpdateChunkResponseBodyDataLastError LastError { get; set; }
            public class UpdateChunkResponseBodyDataLastError : TeaModel {
                /// <summary>
                /// <para>The stable product error code. It does not return internal task identifiers, stack traces, or storage addresses.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ProcessingFailed</para>
                /// </summary>
                [NameInMap("code")]
                [Validation(Required=false)]
                public string Code { get; set; }

                /// <summary>
                /// <para>The desensitized error summary that can be displayed to users.</para>
                /// 
                /// <b>Example:</b>
                /// <para>File parsing failed</para>
                /// </summary>
                [NameInMap("message")]
                [Validation(Required=false)]
                public string Message { get; set; }

            }

            /// <summary>
            /// <para>Indicates whether the published results are available after considering disabled items and tombstones.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("publishedResultAvailable")]
            [Validation(Required=false)]
            public bool? PublishedResultAvailable { get; set; }

            /// <summary>
            /// <para>The acceptance or execution result of UpdateChunk or UpdateChunks. The COMPLETED status in the synchronous response for enabling or disabling a chunk only indicates that the current write operation is complete and does not change the original processing status of the asset. The acceptance and idempotent replay results of asynchronous content editing do not represent the current status of the document. You can query the document status by calling GetAsset.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PENDING</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The update time in ISO 8601 UTC format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-10-27T02:05:00Z</para>
            /// </summary>
            [NameInMap("updatedAt")]
            [Validation(Required=false)]
            public string UpdatedAt { get; set; }

            /// <summary>
            /// <para>The target workspace.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ws-001</para>
            /// </summary>
            [NameInMap("workspaceId")]
            [Validation(Required=false)]
            public string WorkspaceId { get; set; }

        }

        /// <summary>
        /// <para>The actual HTTP status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The desensitized result description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request tracking ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>01A00000-0000-0000-0000-000000000001</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successfully processed or accepted. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: The request is successfully processed or accepted. For pure enable or disable operations, check the final result of each item. For content editing, wait for the asynchronous final state.</description></item>
        /// <item><description>false: The entire request is rejected due to token expiration, authentication failure, or resource status issues.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
