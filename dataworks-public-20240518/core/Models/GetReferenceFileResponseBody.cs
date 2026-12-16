// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class GetReferenceFileResponseBody : TeaModel {
        /// <summary>
        /// <para>The BFF response code. The string <c>200</c> indicates success.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The metadata of the reference file.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;FileName&quot;:&quot;knowledge.md&quot;,&quot;UploadingStatus&quot;:&quot;Uploaded&quot;}</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetReferenceFileResponseBodyData Data { get; set; }
        public class GetReferenceFileResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The temporary HTTPS download URL returned in the details query. The URL is valid for 5 minutes. This parameter may be empty if the file is not uploaded successfully.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://example.com/knowledge.md">https://example.com/knowledge.md</a></para>
            /// </summary>
            [NameInMap("ContentUrl")]
            [Validation(Required=false)]
            public string ContentUrl { get; set; }

            /// <summary>
            /// <para>The creation time. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1794787200000</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public long? CreateTime { get; set; }

            /// <summary>
            /// <para>The name of the reference file within the object, excluding the directory path.</para>
            /// 
            /// <b>Example:</b>
            /// <para>knowledge.md</para>
            /// </summary>
            [NameInMap("FileName")]
            [Validation(Required=false)]
            public string FileName { get; set; }

            /// <summary>
            /// <para>The actual size of the file in bytes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1024</para>
            /// </summary>
            [NameInMap("FileSize")]
            [Validation(Required=false)]
            public long? FileSize { get; set; }

            /// <summary>
            /// <para>The modification time. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1794787200000</para>
            /// </summary>
            [NameInMap("ModifyTime")]
            [Validation(Required=false)]
            public long? ModifyTime { get; set; }

            /// <summary>
            /// <para>The ID of the node or workflow.</para>
            /// 
            /// <b>Example:</b>
            /// <para>node-id</para>
            /// </summary>
            [NameInMap("ObjectId")]
            [Validation(Required=false)]
            public string ObjectId { get; set; }

            /// <summary>
            /// <para>The workspace ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>23620</para>
            /// </summary>
            [NameInMap("ProjectId")]
            [Validation(Required=false)]
            public long? ProjectId { get; set; }

            /// <summary>
            /// <para>The region ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-shanghai</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The upload status. Valid values: Uploading (in progress), Uploaded (succeeded), and Failed (failed).</para>
            /// 
            /// <b>Example:</b>
            /// <para>Uploaded</para>
            /// </summary>
            [NameInMap("UploadingStatus")]
            [Validation(Required=false)]
            public string UploadingStatus { get; set; }

        }

        /// <summary>
        /// <para>The BFF request result description. This parameter may be empty if the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0000-ABCD-1234</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
