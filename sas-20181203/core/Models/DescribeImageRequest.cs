// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeImageRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the Container Registry Enterprise Edition instance. The ID is in the cri-xxx format.</para>
        /// <remarks>
        /// <para>You can obtain the instance ID by calling the ListInstance operation of Container Registry. The SAS asset ID returned by DescribeImageInstances is not applicable to this parameter.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cri-hfs6gaawhyu6****</para>
        /// </summary>
        [NameInMap("ImageInstanceId")]
        [Validation(Required=false)]
        public string ImageInstanceId { get; set; }

        /// <summary>
        /// <para>The region ID of the Container Registry Enterprise Enterprise instance.</para>
        /// <remarks>
        /// <para>The region ID must be the same as the region where the Enterprise Enterprise instance specified by ImageInstanceId is deployed, such as cn-hangzhou.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("ImageRegionId")]
        [Validation(Required=false)]
        public string ImageRegionId { get; set; }

        /// <summary>
        /// <para>The ID of the Container Registry Enterprise Edition repository. The ID is in the crr-xxx format.</para>
        /// <remarks>
        /// <para>You can obtain the repository ID by calling the ListRepository operation of Container Registry. The repository ID returned by DescribeImageInstances is not applicable to this parameter.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>crr-7i88t7lx3fmf****</para>
        /// </summary>
        [NameInMap("ImageRepoId")]
        [Validation(Required=false)]
        public string ImageRepoId { get; set; }

        /// <summary>
        /// <para>The tag of the image in the Container Registry Enterprise Edition repository.</para>
        /// <remarks>
        /// <para>You can obtain the image tag by calling the ListRepoTag operation of Container Registry. The server verifies that the tag exists in the specified repository.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1.8.0.15</para>
        /// </summary>
        [NameInMap("ImageTag")]
        [Validation(Required=false)]
        public string ImageTag { get; set; }

        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

    }

}
