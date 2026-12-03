// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Privatelink20200415.Models
{
    public class ListVpcEndpointServiceUsersRequest : TeaModel {
        /// <summary>
        /// <para>The number of entries per page. Valid values: <b>1</b> to <b>1000</b>. Default value: <b>50</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token for the next query. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>If this is the first query or no next query is required, leave this parameter empty.</description></item>
        /// <item><description>If a next query is required, set this parameter to the <b>NextToken</b> value returned by the previous API call.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>caeba0bbb2be03f84eb48b699f0a4883</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The region ID of the endpoint service to query. You can call the <a href="https://help.aliyun.com/document_detail/120468.html">DescribeRegions</a> operation to obtain the region ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-huhehaote</para>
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
        /// <para>Retrieves the service whitelist by Alibaba Cloud account ARN. This parameter takes effect only when UserListType is set to UserARNs. If you do not specify this parameter, all service whitelist entries in the UserARN format are returned. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><list type="bullet">
        /// <item><description></description></item>
        /// </list>
        /// </description></item>
        /// <item><description>acs:ram:<em>:<Alibaba Cloud account UID>:</em>
        /// Note: If you enter an Alibaba Cloud account UID for UserARN, the system automatically converts it to the ARN format. For example, if you enter 1234567890, the system automatically converts it to acs:ram:<em>:1234567890:</em>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>acs:ram:<em>:1234567890:</em></para>
        /// </summary>
        [NameInMap("UserARN")]
        [Validation(Required=false)]
        public string UserARN { get; set; }

        /// <summary>
        /// <para>Retrieves the service whitelist by Alibaba Cloud account UID. This parameter takes effect only when UserListType is set to Users. If you do not specify this parameter, all service whitelist entries in the UID format are returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234567890</para>
        /// </summary>
        [NameInMap("UserId")]
        [Validation(Required=false)]
        public long? UserId { get; set; }

        /// <summary>
        /// <para>The type of the service whitelist. We recommend that you use UserARNs. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Users: Filters by user ID and returns the Users list. This is the default value.</description></item>
        /// <item><description>UserARNs: Filters by user ARN and returns the UserARNs list.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>UserARNs</para>
        /// </summary>
        [NameInMap("UserListType")]
        [Validation(Required=false)]
        public string UserListType { get; set; }

    }

}
