// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AIDeepSign20260511.Models
{
    public class ListOssObjectRequest : TeaModel {
        /// <summary>
        /// <para>The name of the user&quot;s OSS bucket. You must authorize the service-linked role AliyunServiceRoleForAIDeepSign to access the bucket in advance.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example-bucket</para>
        /// </summary>
        [NameInMap("BucketName")]
        [Validation(Required=false)]
        public string BucketName { get; set; }

        /// <summary>
        /// <para>The region of the user&quot;s OSS bucket. It must match the actual region of the bucket.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("BucketRegionId")]
        [Validation(Required=false)]
        public string BucketRegionId { get; set; }

        /// <summary>
        /// <para>The prefix of the input directory. Valid values are ai-deepsign/ or its subdirectories. If the trailing slash is omitted, the service appends it before querying. The maximum length after appending is 1,023 UTF-8 bytes.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ai-deepsign/images/</para>
        /// </summary>
        [NameInMap("SourcePrefix")]
        [Validation(Required=false)]
        public string SourcePrefix { get; set; }

    }

}
