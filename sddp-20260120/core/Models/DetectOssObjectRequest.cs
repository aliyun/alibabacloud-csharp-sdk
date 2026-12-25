// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sddp20260120.Models
{
    public class DetectOssObjectRequest : TeaModel {
        /// <summary>
        /// <para>The name of the OSS bucket where the target object is located. Specify only the bucket name. Keep it consistent with the value used during submission when querying.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example-bucket</para>
        /// </summary>
        [NameInMap("BucketName")]
        [Validation(Required=false)]
        public string BucketName { get; set; }

        /// <summary>
        /// <para>The ID of the region where the bucket is located. It must be the same as the region where the API is called. Use the region used during task submission when querying.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-zhangjiakou</para>
        /// </summary>
        [NameInMap("BucketRegionId")]
        [Validation(Required=false)]
        public string BucketRegionId { get; set; }

        /// <summary>
        /// <para>The language of the request. Valid values: zh_cn for Simplified Chinese and en_us for American English.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh_cn</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The full name of the object in the bucket, including the directory prefix. The name is case-sensitive. Do not add oss:// or the bucket name. Keep it consistent with the value used during submission when querying.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>examples/devices.csv</para>
        /// </summary>
        [NameInMap("ObjectKey")]
        [Validation(Required=false)]
        public string ObjectKey { get; set; }

        /// <summary>
        /// <para>The ID of the detection result. Omit this parameter when submitting a new task. When querying, specify the ResultId returned by the first call. Do not specify RequestId.</para>
        /// 
        /// <b>Example:</b>
        /// <para>832bce4f-2bb5-40cb-9777-b4502ac955af</para>
        /// </summary>
        [NameInMap("ResultId")]
        [Validation(Required=false)]
        public string ResultId { get; set; }

        /// <summary>
        /// <para>The ID of the detection template. This parameter is required during submission and must be a positive integer. You can call ListTemplates, select a template available to the current account from the returned Items, and specify its Id. You can omit this parameter when querying. If specified, it must be the same as the value used during submission.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("TemplateId")]
        [Validation(Required=false)]
        public long? TemplateId { get; set; }

    }

}
