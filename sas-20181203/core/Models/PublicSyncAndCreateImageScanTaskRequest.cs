// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class PublicSyncAndCreateImageScanTaskRequest : TeaModel {
        /// <summary>
        /// <para>The information about the images to be imported to the asset center. This parameter is in JSON format and contains the following fields:</para>
        /// <list type="bullet">
        /// <item><description><b>RegistryType</b>: The type of the image repository. Valid values:<list type="bullet">
        /// <item><description>acr</description></item>
        /// <item><description>harbor</description></item>
        /// <item><description>quay</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><b>RepoId</b>: The ID of the image repository.</description></item>
        /// <item><description><b>InstanceId</b>: The ID of the ACR instance.</description></item>
        /// <item><description><b>RepoNamespace</b>: The namespace of the image repository.</description></item>
        /// <item><description><b>RegionId</b>: The region ID of the image.</description></item>
        /// <item><description><b>RepoName</b>: The name of the image repository.</description></item>
        /// <item><description><b>Digest</b>: The digest of the image.</description></item>
        /// <item><description><b>Tag</b>: The tag of the image.</description></item>
        /// <item><description><b>CreateTime</b>: The timestamp when the image was created. Unit: milliseconds.</description></item>
        /// <item><description><b>UpdateTime</b>: The timestamp when the image was updated. Unit: milliseconds.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;registryType&quot;:&quot;acr&quot;,&quot;repoId&quot;:&quot;crr-red9kgqqi0fh75d5&quot;,&quot;instanceId&quot;:&quot;cri-1x2qtjd75ofqvfa8&quot;,&quot;repoNamespace&quot;:&quot;1125&quot;,&quot;regionId&quot;:&quot;cn-hangzhou&quot;,&quot;repoName&quot;:&quot;script1&quot;,&quot;digest&quot;:&quot;b1064a5007786b6f82a50772858e8156bc1e5fbddb7dd20af6922761ad197fe4&quot;,&quot;tag&quot;:&quot;v0113-ver2&quot;,&quot;createTime&quot;:1641267666666,&quot;updateTime&quot;:1641267909090}]</para>
        /// </summary>
        [NameInMap("Images")]
        [Validation(Required=false)]
        public string Images { get; set; }

        /// <summary>
        /// <para>The IP address of the access source.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1.2.X.X</para>
        /// </summary>
        [NameInMap("SourceIp")]
        [Validation(Required=false)]
        public string SourceIp { get; set; }

    }

}
