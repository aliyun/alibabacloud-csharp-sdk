// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ecd20200930.Models
{
    public class GetUploadBlindWatermarkLinkResponseBody : TeaModel {
        /// <summary>
        /// <para>The signed Object Storage Service (OSS) URL used to upload the file.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://examplebucket.oss-cn-hangzhou.aliyuncs.com/watermark-demo.png?OSSAccessKeyId=LTAI****&Expires=1893456000&Signature=">https://examplebucket.oss-cn-hangzhou.aliyuncs.com/watermark-demo.png?OSSAccessKeyId=LTAI****&amp;Expires=1893456000&amp;Signature=</a>****</para>
        /// </summary>
        [NameInMap("OssSignedUrl")]
        [Validation(Required=false)]
        public string OssSignedUrl { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A87DBB05-653A-5E4B-B72B-5F4A1E07****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
