// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.EPG20260715.Models
{
    public class ListEgressProxyGatewaysRequest : TeaModel {
        /// <summary>
        /// <para>The IDs of the egress proxy configurations.</para>
        /// </summary>
        [NameInMap("EgressProxyConfigurationIds")]
        [Validation(Required=false)]
        public List<string> EgressProxyConfigurationIds { get; set; }

        /// <summary>
        /// <para>The IDs of the egress proxy gateway instances.</para>
        /// </summary>
        [NameInMap("EgressProxyGatewayIds")]
        [Validation(Required=false)]
        public List<string> EgressProxyGatewayIds { get; set; }

        /// <summary>
        /// <para>The names of the egress proxy gateway instances.</para>
        /// </summary>
        [NameInMap("EgressProxyGatewayNames")]
        [Validation(Required=false)]
        public List<string> EgressProxyGatewayNames { get; set; }

        /// <summary>
        /// <para>The maximum number of entries to return per page during paging for a paged query. Valid values: 1 to 1000. Default value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token used to retrieve the next page of results. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Leave this parameter empty for the first query or when no subsequent query is required.</description></item>
        /// <item><description>If a subsequent query is required, set this parameter to the NextToken value returned from the previous API call.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>FFmyTO70tTpLG6I4FmYAXGKPd****</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The ID of the resource group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-acfm4jcyx5e****</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The number of entries to skip during paging for a paged query. The value must be greater than or equal to 0. Default value: 0.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("Skip")]
        [Validation(Required=false)]
        public int? Skip { get; set; }

        /// <summary>
        /// <para>Filters the results by the instance status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>Provisioning</b>: The instance is being created.</para>
        /// </description></item>
        /// <item><description><para><b>Active</b>: The instance is running.</para>
        /// </description></item>
        /// <item><description><para><b>Configuring</b>: The instance is being reconfigured.</para>
        /// </description></item>
        /// <item><description><para><b>Inactive</b>: The instance is stopped.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Active</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The list of tags used to filter the results.</para>
        /// </summary>
        [NameInMap("Tag")]
        [Validation(Required=false)]
        public List<ListEgressProxyGatewaysRequestTag> Tag { get; set; }
        public class ListEgressProxyGatewaysRequestTag : TeaModel {
            /// <summary>
            /// <para>The tag key. The key can be up to 128 characters in length. It cannot start with <c>aliyun</c> or <c>acs:</c>, and cannot contain <c>http://</c> or <c>https://</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>testKey</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The tag value. The value can be up to 256 characters in length and cannot contain <c>http://</c> or <c>https://</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>testValue</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The IDs of the virtual private clouds (VPCs) to which the instances belong.</para>
        /// </summary>
        [NameInMap("VpcIds")]
        [Validation(Required=false)]
        public List<string> VpcIds { get; set; }

    }

}
