// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Privatelink20200415.Models
{
    public class RemoveUserFromVpcEndpointServiceRequest : TeaModel {
        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. You can use the client to generate the value, but you must make sure that the value is unique among different requests. <b>ClientToken</b> supports only ASCII characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0c593ea1-3bea-11e9-b96b-88e9fe637760</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform a dry run for the request. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>true</b>: The system performs a dry run without removing the user from the service whitelist. The system checks whether your AccessKey pair is valid, whether the Resource Access Management (RAM) user has the required authorization, and whether the required parameters are specified. If the request fails the dry run, the system returns the corresponding error. If the request passes the dry run, the system returns the <c>DryRunOperation</c> error code.</para>
        /// </description></item>
        /// <item><description><para><b>false</b> (default): The system sends a normal request. If the request passes the dry run, the system returns a 2xx HTTP status code and removes the user from the service whitelist.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("DryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

        /// <summary>
        /// <para>The region ID of the service whitelist to be removed. You can invoke the <a href="https://help.aliyun.com/document_detail/120468.html">DescribeRegions</a> operation to query region IDs.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eu-west-1</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The ID of the endpoint service.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>epsrv-hp3vpx8yqxblby3i****</para>
        /// </summary>
        [NameInMap("ServiceId")]
        [Validation(Required=false)]
        public string ServiceId { get; set; }

        /// <summary>
        /// <para>The service whitelist in ARN format. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><list type="bullet">
        /// <item><description></description></item>
        /// </list>
        /// </description></item>
        /// <item><description>acs:ram:<em>:<Alibaba Cloud account UID>:</em>
        /// Specify either UserARN or UserId. UserARN is recommended.</description></item>
        /// </list>
        /// <para>Note: If you enter an Alibaba Cloud account UID for UserARN, the system automatically converts it to the ARN format. For example, if you enter 1234567890, the system automatically converts it to acs:ram:<em>:1234567890:</em>.
        /// Note: If you specify both UserId and UserARN, they must be semantically consistent. For example, if UserId is set to 1234567890 and UserARN is also specified, UserARN must be acs:ram:<em>:1234567890:</em> or 1234567890.</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs:ram:<em>:1234567890:</em></para>
        /// </summary>
        [NameInMap("UserARN")]
        [Validation(Required=false)]
        public string UserARN { get; set; }

        /// <summary>
        /// <para>The service whitelist in UID format. Enter the UID of the Alibaba Cloud account from which you want to revoke authorization.
        /// Specify either UserARN or UserId. UserARN is recommended.</para>
        /// <para>Note: If you specify both UserId and UserARN, they must be semantically consistent. For example, if UserId is set to 1234567890 and UserARN is also specified, UserARN must be acs:ram:<em>:1234567890:</em> or 1234567890.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12345678</para>
        /// </summary>
        [NameInMap("UserId")]
        [Validation(Required=false)]
        public long? UserId { get; set; }

    }

}
