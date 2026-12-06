// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class CreateNetworkLinkRequest : TeaModel {
        /// <summary>
        /// <para>The JSON request body. The name parameter specifies the connection name, type specifies the connection type, region specifies the region ID, and vpcId specifies the VPC ID. For the PASSTHROUGH type, provide passthroughProperties (vSwitchId and securityGroup). For the REVERSEACCESS type, provide reverseaccessProperties (target and zoneId).</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;name&quot;:&quot;example_link&quot;,&quot;type&quot;:&quot;PASSTHROUGH&quot;,&quot;region&quot;:&quot;cn-hangzhou&quot;,&quot;vpcId&quot;:&quot;vpc-example&quot;,&quot;passthroughProperties&quot;:{&quot;vSwitchId&quot;:&quot;vsw-example&quot;,&quot;securityGroup&quot;:&quot;sg-example&quot;}}</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public string Body { get; set; }

    }

}
