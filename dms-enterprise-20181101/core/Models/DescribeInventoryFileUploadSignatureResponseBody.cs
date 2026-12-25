// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class DescribeInventoryFileUploadSignatureResponseBody : TeaModel {
        /// <summary>
        /// <para>The OSS direct upload signature information.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public DescribeInventoryFileUploadSignatureResponseBodyData Data { get; set; }
        public class DescribeInventoryFileUploadSignatureResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The maximum file size allowed for uploads.</para>
            /// 
            /// <b>Example:</b>
            /// <para>209715200</para>
            /// </summary>
            [NameInMap("MaxFileSizeBytes")]
            [Validation(Required=false)]
            public long? MaxFileSizeBytes { get; set; }

            /// <summary>
            /// <para>The parameter set that specifies the derived key.</para>
            /// 
            /// <b>Example:</b>
            /// <para>eyJleHBpcmFxxx</para>
            /// </summary>
            [NameInMap("OssCredential")]
            [Validation(Required=false)]
            public string OssCredential { get; set; }

            /// <summary>
            /// <para>The time of the request in ISO 8601 format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20260617T093434Z</para>
            /// </summary>
            [NameInMap("OssDate")]
            [Validation(Required=false)]
            public string OssDate { get; set; }

            /// <summary>
            /// <para>The STS token used to upload files to OSS. The token is valid for 1 hour.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CAIS5QJ1q6Ft5xxx</para>
            /// </summary>
            [NameInMap("OssSecurityToken")]
            [Validation(Required=false)]
            public string OssSecurityToken { get; set; }

            /// <summary>
            /// <para>The description information used for signature authentication.</para>
            /// 
            /// <b>Example:</b>
            /// <para>6475cdb70e1a5xxx</para>
            /// </summary>
            [NameInMap("OssSignature")]
            [Validation(Required=false)]
            public string OssSignature { get; set; }

            /// <summary>
            /// <para>The signature version and algorithm.</para>
            /// 
            /// <b>Example:</b>
            /// <para>OSS4-HMAC-SHA256</para>
            /// </summary>
            [NameInMap("OssSignatureVersion")]
            [Validation(Required=false)]
            public string OssSignatureVersion { get; set; }

            /// <summary>
            /// <para>The policy content.</para>
            /// 
            /// <b>Example:</b>
            /// <para>eyJleHBpcxxx</para>
            /// </summary>
            [NameInMap("Policy")]
            [Validation(Required=false)]
            public string Policy { get; set; }

            /// <summary>
            /// <para>The path for file uploads.</para>
            /// 
            /// <b>Example:</b>
            /// <para>metaagent_inventory/xxx</para>
            /// </summary>
            [NameInMap("UploadDir")]
            [Validation(Required=false)]
            public string UploadDir { get; set; }

            /// <summary>
            /// <para>The destination address for file uploads.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://dms-metaagentxxx">https://dms-metaagentxxx</a></para>
            /// </summary>
            [NameInMap("UploadHost")]
            [Validation(Required=false)]
            public string UploadHost { get; set; }

        }

        /// <summary>
        /// <para>The error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>UnknownError</para>
        /// </summary>
        [NameInMap("ErrorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>UnknownError</para>
        /// </summary>
        [NameInMap("ErrorMessage")]
        [Validation(Required=false)]
        public string ErrorMessage { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>0C1CB646-1DE4-4AD0-B4A4-7D47DD52E931</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request was successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
