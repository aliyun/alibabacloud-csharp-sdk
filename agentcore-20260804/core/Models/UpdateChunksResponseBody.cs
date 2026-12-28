// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class UpdateChunksResponseBody : TeaModel {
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
        /// <para>A synchronous return value of COMPLETED indicates that the current write operation is complete, which does not change the original processing status of the asset. SUCCEEDED or FAILED is returned for each item. Partial success is allowed. Atomicity of the entire batch or inheritance of the current modification by concurrently published new results is not guaranteed. Polling is not required.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public UpdateChunksResponseBodyData Data { get; set; }
        public class UpdateChunksResponseBodyData : TeaModel {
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
            /// <para>The item-by-item results returned by UpdateChunk or UpdateChunks. Synchronous enablement or disablement directly returns the final results. Asynchronous content editing returns the acceptance results, and idempotent replay returns the recorded request results. The current status of the document is queried by using GetAsset. GetAsset does not return this field. The item-by-item results are not represented by the top-level success of the operation.</para>
            /// </summary>
            [NameInMap("chunkUpdate")]
            [Validation(Required=false)]
            public UpdateChunksResponseBodyDataChunkUpdate ChunkUpdate { get; set; }
            public class UpdateChunksResponseBodyDataChunkUpdate : TeaModel {
                /// <summary>
                /// <para>Only asynchronous content editing returns the clientToken of the original UpdateChunk for idempotent retries. GetAsset does not receive or return clientToken. Pure enablement or disablement does not create asynchronous receipts. Reusing the same token for different parameters within the same asset returns IdempotencyConflict.</para>
                /// 
                /// <b>Example:</b>
                /// <para>chunk-update-001</para>
                /// </summary>
                [NameInMap("clientToken")]
                [Validation(Required=false)]
                public string ClientToken { get; set; }

                /// <summary>
                /// <para>The reserved expiration time for idempotent result retention. This field is not currently output and is not used as the basis for document status queries or automatic retries.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-11-03T02:05:00Z</para>
                /// </summary>
                [NameInMap("expiresAt")]
                [Validation(Required=false)]
                public string ExpiresAt { get; set; }

                /// <summary>
                /// <para>The number of FAILED items in the current request. When asynchronous content editing is still ACCEPTED, 0 cannot be considered as a successful modification.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("failedCount")]
                [Validation(Required=false)]
                public int? FailedCount { get; set; }

                /// <summary>
                /// <para>The item-by-item results of the current UpdateChunk or UpdateChunks request. Pure enablement or disablement synchronously returns SUCCEEDED or FAILED, and partial success is allowed for batches. Content editing first returns ACCEPTED, and idempotent replay may return recorded processing results. Whether the current document is complete is determined by the status in GetAsset. The item-by-item results are independent of the top-level success.</para>
                /// </summary>
                [NameInMap("results")]
                [Validation(Required=false)]
                public List<UpdateChunksResponseBodyDataChunkUpdateResults> Results { get; set; }
                public class UpdateChunksResponseBodyDataChunkUpdateResults : TeaModel {
                    /// <summary>
                    /// <para>The target sequence number for the current update.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("chunkSeq")]
                    [Validation(Required=false)]
                    public int? ChunkSeq { get; set; }

                    /// <summary>
                    /// <para>The desensitized reason for failure. It does not contain internal task, execution, or physical storage identifiers.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>The target chunk does not exist</para>
                    /// </summary>
                    [NameInMap("failureReason")]
                    [Validation(Required=false)]
                    public string FailureReason { get; set; }

                    /// <summary>
                    /// <para>ACCEPTED indicates that the content editing has been accepted but not completed. SUCCEEDED indicates that pure enablement or disablement has been written to the target determined at the start of the request, or the content editing has been published. It is not guaranteed that concurrently published new results inherit the enablement or disablement. FAILED indicates that the item is not completed.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>SUCCEEDED</para>
                    /// </summary>
                    [NameInMap("status")]
                    [Validation(Required=false)]
                    public string Status { get; set; }

                    /// <summary>
                    /// <para>Indicates whether the item is executed successfully. Returned only in the final state. The value is true for SUCCEEDED and false for FAILED. This field is not returned for ACCEPTED, and an accepted state cannot be considered a successful write. This field is independent of the top-level success that indicates request acceptance or query success.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("success")]
                    [Validation(Required=false)]
                    public bool? Success { get; set; }

                }

                /// <summary>
                /// <para>The number of chunks submitted in the current request. The value is 1 for UpdateChunk, and 1 to 100 for UpdateChunks.</para>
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
            public UpdateChunksResponseBodyDataLastError LastError { get; set; }
            public class UpdateChunksResponseBodyDataLastError : TeaModel {
                /// <summary>
                /// <para>The stable product error code. It does not return internal task identifiers, stacks, or storage addresses.</para>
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
            /// <para>The availability of published results after considering disablement and tombstoning.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("publishedResultAvailable")]
            [Validation(Required=false)]
            public bool? PublishedResultAvailable { get; set; }

            /// <summary>
            /// <para>The acceptance or execution result of UpdateChunk or UpdateChunks. A synchronous response of COMPLETED for chunk enablement or disablement only indicates that the current write operation is complete, which does not change the original processing status of the asset. The acceptance and idempotent replay results of asynchronous content editing do not represent the current status of the document. Query the document status by using GetAsset.</para>
            /// 
            /// <b>Example:</b>
            /// <para>COMPLETED</para>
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
        /// <para>Indicates whether the request is successful. A value of true indicates that the request has been processed, but not that every item is successful. Check results and failedCount. A value of false indicates that the entire request is rejected due to token expiration or resource status.</para>
        /// </summary>
        [NameInMap("success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
