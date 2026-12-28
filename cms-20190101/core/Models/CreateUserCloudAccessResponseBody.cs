// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20190101.Models
{
    public class CreateUserCloudAccessResponseBody : TeaModel {
        /// <summary>
        /// <para>The business status code for this call. <c>200</c> indicates that the call succeeded.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The third-party cloud access record returned after a successful call.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public CreateUserCloudAccessResponseBodyData Data { get; set; }
        public class CreateUserCloudAccessResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The description provided when the access record was created.</para>
            /// 
            /// <b>Example:</b>
            /// <para>AWS business monitoring access</para>
            /// </summary>
            [NameInMap("CloudAccessDesc")]
            [Validation(Required=false)]
            public string CloudAccessDesc { get; set; }

            /// <summary>
            /// <para>The ID assigned by CloudMonitor to the new access record.</para>
            /// 
            /// <b>Example:</b>
            /// <para>uoo5ql3lmh1hnbditdlpsl3026</para>
            /// </summary>
            [NameInMap("CloudAccessId")]
            [Validation(Required=false)]
            public string CloudAccessId { get; set; }

            /// <summary>
            /// <para>The desensitized display value of the third-party cloud AccessKey ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>AKI***LE</para>
            /// </summary>
            [NameInMap("CloudAccessKeyIdDigest")]
            [Validation(Required=false)]
            public string CloudAccessKeyIdDigest { get; set; }

            /// <summary>
            /// <para>The desensitized display value of the third-party cloud AccessKey Secret.</para>
            /// 
            /// <b>Example:</b>
            /// <para>wJa***EY</para>
            /// </summary>
            [NameInMap("CloudAccessSecretDigest")]
            [Validation(Required=false)]
            public string CloudAccessSecretDigest { get; set; }

            /// <summary>
            /// <para>The identifier of the third-party cloud vendor specified when the access record was created.</para>
            /// 
            /// <b>Example:</b>
            /// <para>aws</para>
            /// </summary>
            [NameInMap("CloudType")]
            [Validation(Required=false)]
            public string CloudType { get; set; }

            /// <summary>
            /// <para>The identifier of the third-party cloud user corresponding to this access record.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123456</para>
            /// </summary>
            [NameInMap("CloudUserId")]
            [Validation(Required=false)]
            public string CloudUserId { get; set; }

            /// <summary>
            /// <para>The region ID of the Alibaba Cloud KMS master key used when the access record was created.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("KmsKeyRegion")]
            [Validation(Required=false)]
            public string KmsKeyRegion { get; set; }

            /// <summary>
            /// <para>The desensitized value of the Alibaba Cloud KMS master key ID used when the access record was created.</para>
            /// 
            /// <b>Example:</b>
            /// <para>d20***fe930</para>
            /// </summary>
            [NameInMap("KmsMainKeyId")]
            [Validation(Required=false)]
            public string KmsMainKeyId { get; set; }

        }

        /// <summary>
        /// <para>The result message for this call. <c>success</c> is returned if the call succeeds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>f12ab3e8-76a9-4f2b-8c10-2d31ae479006</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the call succeeded. <c>true</c> indicates success, and <c>false</c> indicates failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public string Success { get; set; }

    }

}
