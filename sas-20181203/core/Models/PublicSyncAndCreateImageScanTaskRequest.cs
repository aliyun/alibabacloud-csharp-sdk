// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class PublicSyncAndCreateImageScanTaskRequest : TeaModel {
        /// <summary>
        /// <para>The information about the image to be imported to the asset center. This parameter is in JSON format and contains the following fields:</para>
        /// <list type="bullet">
        /// <item><description><b>RegistryType</b>: The type of the image repository. Valid values:<list type="bullet">
        /// <item><description>acr: ACR Enterprise Edition</description></item>
        /// <item><description>defaultAcr: default ACR</description></item>
        /// <item><description>acrInner: internal ACR</description></item>
        /// <item><description>harbor: Harbor</description></item>
        /// <item><description>quay: Quay</description></item>
        /// <item><description>gitlab: GitLab</description></item>
        /// <item><description>dockerhub: Docker Hub</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><b>RepoId</b>: The ID of the image repository.</description></item>
        /// <item><description><b>InstanceId</b>: The ID of the ACR image repository instance, which is the ID of the ACR Enterprise instance (in the cri-xxx format). The server uses this ID to invoke the ACR Enterprise Edition GetRepository operation to verify the image repository. If the verification failed, IllegalParameter (HTTP 400, error code -101) is returned. Numeric IDs of other image repository types cannot pass this verification.</description></item>
        /// <item><description><b>RepoNamespace</b>: The namespace of the image repository.</description></item>
        /// <item><description><b>RegionId</b>: The region ID of the image.</description></item>
        /// <item><description><b>RepoName</b>: The name of the image repository.</description></item>
        /// <item><description><b>Digest</b>: The summary of the image.</description></item>
        /// <item><description><b>Tag</b>: The label of the image.</description></item>
        /// <item><description><b>CreateTime</b>: The UNIX timestamp when the image was created. Unit: milliseconds.</description></item>
        /// <item><description><b>UpdateTime</b>: The UNIX timestamp when the image was updated. Unit: milliseconds.</description></item>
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
        /// <para>The ID of the member accounts in the resource folder (Alibaba Cloud account).</para>
        /// <remarks>
        /// <para>You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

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
