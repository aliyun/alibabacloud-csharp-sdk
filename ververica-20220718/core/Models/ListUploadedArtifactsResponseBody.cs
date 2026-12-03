// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class ListUploadedArtifactsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of uploaded artifacts.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public List<ListUploadedArtifactsResponseBodyData> Data { get; set; }
        public class ListUploadedArtifactsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The creation time. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1631608800000</para>
            /// </summary>
            [NameInMap("createTime")]
            [Validation(Required=false)]
            public long? CreateTime { get; set; }

            /// <summary>
            /// <para>The file name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>my-artifact.jar</para>
            /// </summary>
            [NameInMap("fileName")]
            [Validation(Required=false)]
            public string FileName { get; set; }

            /// <summary>
            /// <para>The remark.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Custom JAR package for real-time statistics jobs</para>
            /// </summary>
            [NameInMap("remark")]
            [Validation(Required=false)]
            public string Remark { get; set; }

            /// <summary>
            /// <para>The URI of the artifact in the storage system.</para>
            /// 
            /// <b>Example:</b>
            /// <para>oss://flink-fullymanaged-ws-123/artifacts/namespaces/test-default/2026-11-30T02-00-00Z/my-artifact.jar</para>
            /// </summary>
            [NameInMap("uri")]
            [Validation(Required=false)]
            public string Uri { get; set; }

        }

        /// <summary>
        /// <para>The error code. This parameter is not empty when the success parameter is false, and is empty when the success parameter is true.</para>
        /// 
        /// <b>Example:</b>
        /// <para>990301</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message. This parameter is not empty when the success parameter is false, and is empty when the success parameter is true.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The file does not exist</para>
        /// </summary>
        [NameInMap("errorMessage")]
        [Validation(Required=false)]
        public string ErrorMessage { get; set; }

        /// <summary>
        /// <para>The business status code, which is always 200. The success parameter indicates whether the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234567890</para>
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
