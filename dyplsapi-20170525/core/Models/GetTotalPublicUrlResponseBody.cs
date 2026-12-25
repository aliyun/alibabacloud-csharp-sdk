// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dyplsapi20170525.Models
{
    public class GetTotalPublicUrlResponseBody : TeaModel {
        /// <summary>
        /// <para>The status code of the request.</para>
        /// <list type="bullet">
        /// <item><description>A value of OK indicates that the request is successful.</description></item>
        /// <item><description>For other error codes, see <a href="https://help.aliyun.com/document_detail/109196.html">Error codes</a>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The download URL of the recording file.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetTotalPublicUrlResponseBodyData Data { get; set; }
        public class GetTotalPublicUrlResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The download URL of the call recording.</para>
            /// <remarks>
            /// <para>The URL is valid for 30 days.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para><a href="http://secret-ab-reco****cn-shanghai.aliyuncs.com/10000008********_66647243838006067***************.mp3?Expires=1551******&OSSAccessKeyId=yourAccessKeyID&Signature=tK6Yq9KusU4n***************EA%3D">http://secret-ab-reco****cn-shanghai.aliyuncs.com/10000008********_66647243838006067***************.mp3?Expires=1551******&amp;OSSAccessKeyId=yourAccessKeyID&amp;Signature=tK6Yq9KusU4n***************EA%3D</a></para>
            /// </summary>
            [NameInMap("PhonePublicUrl")]
            [Validation(Required=false)]
            public string PhonePublicUrl { get; set; }

            /// <summary>
            /// <para>The download URL of the ringback tone recording.</para>
            /// <remarks>
            /// <para>The URL is valid for 30 days.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para><a href="http://secret-ab-reco****cn-shanghai.aliyuncs.com/10000008********_66647243838006067***************.mp3?Expires=1551******&OSSAccessKeyId=yourAccessKeyID&Signature=tK6Yq9KusU4n***************EA%3D">http://secret-ab-reco****cn-shanghai.aliyuncs.com/10000008********_66647243838006067***************.mp3?Expires=1551******&amp;OSSAccessKeyId=yourAccessKeyID&amp;Signature=tK6Yq9KusU4n***************EA%3D</a></para>
            /// </summary>
            [NameInMap("RingPublicUrl")]
            [Validation(Required=false)]
            public string RingPublicUrl { get; set; }

        }

        /// <summary>
        /// <para>The description of the status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1AB3CEF7-DCBE-488C-9C33-D180982CE031</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
