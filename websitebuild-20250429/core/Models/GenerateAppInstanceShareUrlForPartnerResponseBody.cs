// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class GenerateAppInstanceShareUrlForPartnerResponseBody : TeaModel {
        /// <summary>
        /// <para>The build status, original publish order ID, and conditionally returned share result of the PC share preview.</para>
        /// </summary>
        [NameInMap("Module")]
        [Validation(Required=false)]
        public GenerateAppInstanceShareUrlForPartnerResponseBodyModule Module { get; set; }
        public class GenerateAppInstanceShareUrlForPartnerResponseBodyModule : TeaModel {
            /// <summary>
            /// <para>Returned only when the status is READY. The expiration time of the share URL, which is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1797436800000</para>
            /// </summary>
            [NameInMap("ExpireTime")]
            [Validation(Required=false)]
            public long? ExpireTime { get; set; }

            /// <summary>
            /// <para>The build failure description returned when the status is FAILED. You can use this description to provide feedback to the customer about the failure.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The current preview build failed. Generate the share preview again</para>
            /// </summary>
            [NameInMap("FailureReason")]
            [Validation(Required=false)]
            public string FailureReason { get; set; }

            /// <summary>
            /// <para>The publish order ID of the current PC preview. Use this ID and the BizId of the same site to continue querying during the build process.</para>
            /// 
            /// <b>Example:</b>
            /// <para>801234567890123456</para>
            /// </summary>
            [NameInMap("PublishOrderId")]
            [Validation(Required=false)]
            public long? PublishOrderId { get; set; }

            /// <summary>
            /// <para>Returned only when the status is READY. The complete PC build preview URL that contains the access token. Protect the access URL and token, and do not write them to logs.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://preview.example.com/build/801234567890123456?token=demo-only">https://preview.example.com/build/801234567890123456?token=demo-only</a></para>
            /// </summary>
            [NameInMap("ShareUrl")]
            [Validation(Required=false)]
            public string ShareUrl { get; set; }

            /// <summary>
            /// <para>The build status. PUBLISHING indicates that the build is still in progress and you should continue to query by using the original ID. READY indicates that the preview is ready to be shared. FAILED indicates that the current build failed and you can read FailureReason for details.</para>
            /// 
            /// <b>Example:</b>
            /// <para>READY</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>Returned only when the status is READY. The temporary share short URL that points to the same build preview.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://share.example.com/p/7qQ92mn">https://share.example.com/p/7qQ92mn</a></para>
            /// </summary>
            [NameInMap("TempShortUrl")]
            [Validation(Required=false)]
            public string TempShortUrl { get; set; }

        }

        /// <summary>
        /// <para>The unique identifier of the current OpenAPI request, which is used to troubleshoot the call result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4F795B1E-6214-4B2F-8D98-308C1CD0A6DA</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
