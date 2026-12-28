// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class GetInstallCodeForUuidRequest : TeaModel {
        /// <summary>
        /// <para>The UUID of the server for which you want to query the client installation code.</para>
        /// <remarks>
        /// <para>Invoke the <a href="~~DescribeCloudCenterInstances~~">DescribeCloudCenterInstances</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// <para>Note: This operation supports only third-party cloud vendor assets, such as assets from Tencent Cloud, Huawei Cloud, AWS, Azure, and Volcengine. The Vendor parameter of these assets cannot be ALIYUN, OUT, or IDC. If you pass the UUID of an Alibaba Cloud ECS instance, an on-premises IDC asset, or an OUT asset, the system returns IllegalParameter (HTTP 400, error code -101). You do not need to invoke the AddInstallCode operation to create an installation code in advance. If the asset does not have a valid installation code, the system automatically creates one.</para>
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
