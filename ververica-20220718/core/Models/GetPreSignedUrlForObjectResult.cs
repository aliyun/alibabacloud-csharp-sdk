// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class GetPreSignedUrlForObjectResult : TeaModel {
        /// <summary>
        /// <para>The JAR storage path.</para>
        /// 
        /// <b>Example:</b>
        /// <para>oss://bucket/udfCollection.jar</para>
        /// </summary>
        [NameInMap("jarUrl")]
        [Validation(Required=false)]
        public string JarUrl { get; set; }

        /// <summary>
        /// <para>The presigned URL.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://example-bucket.oss-cn-hangzhou.aliyuncs.com/example.jar?OSSAccessKeyId=LTAI5tDemo****Key1234&Expires=1794225600&Signature=demo****signature">https://example-bucket.oss-cn-hangzhou.aliyuncs.com/example.jar?OSSAccessKeyId=LTAI5tDemo****Key1234&amp;Expires=1794225600&amp;Signature=demo****signature</a></para>
        /// </summary>
        [NameInMap("preSignedUrl")]
        [Validation(Required=false)]
        public string PreSignedUrl { get; set; }

    }

}
