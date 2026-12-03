// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Privatelink20200415.Models
{
    public class AddUserToVpcEndpointServiceRequest : TeaModel {
        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. You can use the client to generate the value, but you must make sure that it is unique among different requests. <b>ClientToken</b> can contain only ASCII characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0c593ea1-3bea-11e9-b96b-88e9fe637760</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform a dry run on the request. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: performs a dry run and does not add the account to the service whitelist. The system checks whether the required parameters are specified, the request format is valid, and the service limits are met. If the request fails the check, the corresponding error is returned. If the request passes the check, the <c>DryRunOperation</c> error code is returned.</description></item>
        /// <item><description><b>false</b> (default): sends a regular request. If the request passes the check, an HTTP 2xx status code is returned and the operation is performed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("DryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

        /// <summary>
        /// <para>The ID of the region where you want to add an account to the service whitelist. You can call the <a href="https://help.aliyun.com/document_detail/120468.html">DescribeRegions</a> operation to query region IDs.</para>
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
        /// <item><description><c>*</c>: grants permissions to all Alibaba Cloud accounts.</description></item>
        /// <item><description><c>acs:ram:*:&lt;Alibaba Cloud account UID&gt;:*</c> (the Alibaba Cloud account UID is the UID of the Alibaba Cloud account): grants permissions to a specified Alibaba Cloud account, including all RAM users, groups, and roles under the account. Currently, only authorization at the Alibaba Cloud account granularity is supported, and granular access control for RAM users, groups, or roles is not supported.</description></item>
        /// </list>
        /// <para>Specify either UserARN or UserId. We recommend that you use UserARN.</para>
        /// <remarks>
        /// <para>Notice: If the input for UserARN is an Alibaba Cloud account UID, the system will automatically transform it to the ARN format. For example, if you enter 1234567890, the system will automatically transform it to <c>acs:ram:*:1234567890:*</c>.</para>
        /// </remarks>
        /// <remarks>
        /// <para>Notice: If you specify the Settings for both UserId and UserARN, their semantics must be consistent. For example, if the UserId Settings is 1234567890 and you also specify the UserARN Settings, the UserARN Settings must be <c>acs:ram:*:1234567890:*</c> or 1234567890.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>acs:ram:<em>:1234567890:</em></para>
        /// </summary>
        [NameInMap("UserARN")]
        [Validation(Required=false)]
        public string UserARN { get; set; }

        /// <summary>
        /// <para>The service whitelist in UID format. Enter the UID of the Alibaba Cloud account.</para>
        /// <para>Specify either UserARN or UserId. We recommend that you use UserARN.</para>
        /// <remarks>
        /// <para>Notice: If both UserId and UserARN are specified, they must be semantically consistent. For example, if UserId is set to 1234567890 and UserARN is also specified, UserARN must be <c>acs:ram:*:1234567890:*</c> or 1234567890.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1234567890</para>
        /// </summary>
        [NameInMap("UserId")]
        [Validation(Required=false)]
        public long? UserId { get; set; }

    }

}
