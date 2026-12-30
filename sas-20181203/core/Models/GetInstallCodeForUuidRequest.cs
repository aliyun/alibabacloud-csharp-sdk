// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class GetInstallCodeForUuidRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the member account in the resource directory (Alibaba Cloud account).</para>
        /// <remarks>
        /// <para>Invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The UUID of the server for which you want to query the client installation code.</para>
        /// <remarks>
        /// <para>Invoke the <a href="~~DescribeCloudCenterInstances~~">DescribeCloudCenterInstances</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// <para>Note: This operation only supports third-party cloud provider assets (assets whose Vendor is not ALIYUN, OUT, or IDC, such as Tencent Cloud, Huawei Cloud, AWS, Azure, and Volcengine). If you pass the UUID of an Alibaba Cloud ECS, on-premises IDC, or OUT asset, the system returns IllegalParameter (HTTP 400, error code -101). You do not need to invoke AddInstallCode to create an installation code in advance. If the asset does not have a valid installation code, the system automatically creates one.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eae0b46e-2155-422e-9565-ecc52c69****</para>
        /// </summary>
        [NameInMap("Uuid")]
        [Validation(Required=false)]
        public string Uuid { get; set; }

    }

}
