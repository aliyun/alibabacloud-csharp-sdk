// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Bailian20231229.Models
{
    public class ApplyTempStorageLeaseResponseBody : TeaModel {
        /// <summary>
        /// <para>The error status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DataCenter.FileTooLarge</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The business data field.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public ApplyTempStorageLeaseResponseBodyData Data { get; set; }
        public class ApplyTempStorageLeaseResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The HTTP parameters used to upload the file.</para>
            /// </summary>
            [NameInMap("Param")]
            [Validation(Required=false)]
            public ApplyTempStorageLeaseResponseBodyDataParam Param { get; set; }
            public class ApplyTempStorageLeaseResponseBodyDataParam : TeaModel {
                /// <summary>
                /// <para>The key-value pairs to be included in the HTTP header. Both keys and values are strings.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Content-Type: application/json</para>
                /// </summary>
                [NameInMap("Headers")]
                [Validation(Required=false)]
                public object Headers { get; set; }

                /// <summary>
                /// <para>The HTTP method. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>PUT</description></item>
                /// <item><description>POST</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>PUT</para>
                /// </summary>
                [NameInMap("Method")]
                [Validation(Required=false)]
                public string Method { get; set; }

                /// <summary>
                /// <para>The authorized URL for uploading the file.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://bailian-datahub-data-origin-prod.oss-cn-hangzhou.aliyuncs.com/1005426495169178/10024405/68abd1dea7b6404d8f7d7b9f7fbd332d.1716698936847.pdf?Expires=1716699536&OSSAccessKeyId=TestID&Signature=HfwPUZo4pR6DatSDym0zFKVh9Wg%3D">https://bailian-datahub-data-origin-prod.oss-cn-hangzhou.aliyuncs.com/1005426495169178/10024405/68abd1dea7b6404d8f7d7b9f7fbd332d.1716698936847.pdf?Expires=1716699536&amp;OSSAccessKeyId=TestID&amp;Signature=HfwPUZo4pR6DatSDym0zFKVh9Wg%3D</a></para>
                /// </summary>
                [NameInMap("Url")]
                [Validation(Required=false)]
                public string Url { get; set; }

            }

            /// <summary>
            /// <para>The unique ID of the lease. This parameter is required when you retrieve the uploaded file in the application.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1e6a159107384782be5e45ac4759b247.1719325231035</para>
            /// </summary>
            [NameInMap("TempStorageLeaseId")]
            [Validation(Required=false)]
            public string TempStorageLeaseId { get; set; }

        }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>User not authorized to operate on the specified resource</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>778C0B3B-xxxx-5FC1-A947-36EDD13606AB</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The status code returned by the API operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>Indicates whether the API operation is successful.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
