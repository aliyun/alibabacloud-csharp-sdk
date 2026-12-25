// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class GetChunkMediaUrlResponseBody : TeaModel {
        /// <summary>
        /// <para>The result code of the request. Returns SUCCESS if the request is successful, or the corresponding error code if the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SUCCESS</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The media download information returned when the request is successful, including the signed download URL, URL expiration time, and MIME type of the media file.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetChunkMediaUrlResponseBodyData Data { get; set; }
        public class GetChunkMediaUrlResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The MIME type of the downloaded file. The value is image/png for images and representative video frames, audio/mp4 for audio clips, and video/mp4 for video clips.</para>
            /// 
            /// <b>Example:</b>
            /// <para>image/png</para>
            /// </summary>
            [NameInMap("contentType")]
            [Validation(Required=false)]
            public string ContentType { get; set; }

            /// <summary>
            /// <para>The expiration time of the download URL in RFC 3339 format. The trailing Z indicates the UTC time zone. The URL is valid for up to 15 minutes from the time it is signed. After the URL expires, call this operation again with a valid mediaToken.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-16T02:15:00Z</para>
            /// </summary>
            [NameInMap("expiresAt")]
            [Validation(Required=false)]
            public string ExpiresAt { get; set; }

            /// <summary>
            /// <para>The temporary signed URL of the media file. Send an HTTPS GET request by using the full URL and retain all signature parameters. The bandwidth limit for each download connection is 1 MB/s. Do not publicly share or persistently store this URL.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://example.com/media/frame.png?x-oss-signature=">https://example.com/media/frame.png?x-oss-signature=</a>****</para>
            /// </summary>
            [NameInMap("mediaUrl")]
            [Validation(Required=false)]
            public string MediaUrl { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code of the request. Returns 200 if the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The description of the request result. Returns success if the request is successful, or an error message if the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request. Provide this ID when you troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A23AD6DE-D1F6-54D7-B3C6-7E0653A61D5C</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the download URL is successfully obtained. A value of true indicates success, and a value of false indicates failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
