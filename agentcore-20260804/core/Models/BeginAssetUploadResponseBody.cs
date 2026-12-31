// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class BeginAssetUploadResponseBody : TeaModel {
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
        /// <para>The upload information. It includes the assetId, uploadId, actual status, and contentType, as well as the uploadUrl, headers, and expiresAt for a valid UPLOADING session. When a Begin operation with a sourceETag reuses the current upload target, it may return PENDING, PROCESSING, or COMPLETED. In this case, the upload URL is not returned, and no further upload or confirmation is required. Determine whether the upload is complete based on the status. An explicit replay with the same clientToken and no sourceETag in the PENDING state still requires submitting the scheduling through CompleteAssetUpload. After the PUT upload is complete, you must pass this uploadId back to CompleteAssetUpload. The uploadUrl uniformly uses the public endpoint of Object Storage Service (OSS). No fixed upload method or fixed size limit is returned. The expiration of the signature does not indicate that the upload intent is invalid.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public BeginAssetUploadResponseBodyData Data { get; set; }
        public class BeginAssetUploadResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The stable ID of the asset to which this upload belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>asset-001</para>
            /// </summary>
            [NameInMap("assetId")]
            [Validation(Required=false)]
            public string AssetId { get; set; }

            /// <summary>
            /// <para>The MIME type of the original file after platform verification or inference. When the upload signature is returned, it is consistent with the Content-Type in the headers and must be carried as-is during the upload.</para>
            /// 
            /// <b>Example:</b>
            /// <para>application/pdf</para>
            /// </summary>
            [NameInMap("contentType")]
            [Validation(Required=false)]
            public string ContentType { get; set; }

            /// <summary>
            /// <para>The ISO 8601 UTC time. It is returned only with the uploadUrl of a valid UPLOADING session. You can obtain the refreshed signature when an idempotent replay of the client token (which must be explicitly provided and match the token saved by the most recent Begin operation) or source version deduplication hits a valid upload session. The expiration of the signature does not mean that the upload intent is expired.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-10-27T02:15:00Z</para>
            /// </summary>
            [NameInMap("expiresAt")]
            [Validation(Required=false)]
            public string ExpiresAt { get; set; }

            /// <summary>
            /// <para>The signed request headers that must be carried as-is during the upload. It is returned only with the uploadUrl of a valid UPLOADING session. It includes the Content-Type and the headers required for the non-overwrite constraint. Do not add, modify, or omit the headers that participate in the signature. Old upload URLs must not overwrite existing original file objects.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;Content-Type&quot;:&quot;application/pdf&quot;}</para>
            /// </summary>
            [NameInMap("headers")]
            [Validation(Required=false)]
            public Dictionary<string, string> Headers { get; set; }

            /// <summary>
            /// <para>The status of a newly registered upload is UPLOADING. An idempotent replay of the client token (which must be explicitly provided and match the token saved by the most recent Begin operation) or source version deduplication returns the actual status. A URL is issued only when the status is UPLOADING and the upload intent is valid. When a Begin operation with a sourceETag reuses the current upload target, it may return PENDING, PROCESSING, or COMPLETED, and no further upload or confirmation is required. A PENDING status submits the scheduling with the same taskKey without incrementing the processing generation. An explicit replay with the same clientToken and no sourceETag in the PENDING state still requires submitting the scheduling through CompleteAssetUpload. An identical version does not indicate that the processing is complete. If the idempotent match of the client token hits a FAILED status, the failed status is returned. If a new upload intent encounters a FAILED status or an expired upload intent, a new session is created according to the rules.</para>
            /// 
            /// <b>Example:</b>
            /// <para>UPLOADING</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The stable identifier of this upload session. It is required when you call CompleteAssetUpload after the PUT upload is complete. The current uploadId and processing generation are reused when the clientToken provided by the client matches the token saved by the most recent Begin operation and the canonicalized request is identical, or when a stable assetId and overwrite=true are specified and the sourceETag deduplication condition is met. Source version deduplication does not require a clientToken. Other valid new upload intents generate a new uploadId and internal original file path. If no clientToken is provided, cross-request retry idempotence is not guaranteed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>upload-001</para>
            /// </summary>
            [NameInMap("uploadId")]
            [Validation(Required=false)]
            public string UploadId { get; set; }

            /// <summary>
            /// <para>The short-term presigned PUT URL exclusively for the original file object of this asset. It uniformly uses the public endpoint of Object Storage Service (OSS) and is returned only when the status is UPLOADING and the upload intent is valid. An idempotent replay of the client token (which must be explicitly provided and match the token saved by the most recent Begin operation) or source version deduplication that hits a valid upload session refreshes the signature for the same object path. It is not used to overwrite an original file that has been confirmed as uploaded. It is not returned for PENDING, PROCESSING, COMPLETED, or FAILED statuses. Do not record it in common logs.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://example.com/tenants/1234567890123456/workspaces/ws-001/kb/kb-001/assets/asset-001/original/upload-001/source?signature=REDACTED">https://example.com/tenants/1234567890123456/workspaces/ws-001/kb/kb-001/assets/asset-001/original/upload-001/source?signature=REDACTED</a></para>
            /// </summary>
            [NameInMap("uploadUrl")]
            [Validation(Required=false)]
            public string UploadUrl { get; set; }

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
        /// <para>The description of the data masking result.</para>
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
        /// <para>Indicates whether the request is successful.</para>
        /// </summary>
        [NameInMap("success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
