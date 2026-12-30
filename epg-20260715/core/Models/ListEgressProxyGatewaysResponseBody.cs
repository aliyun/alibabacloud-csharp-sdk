// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.EPG20260715.Models
{
    public class ListEgressProxyGatewaysResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of egress proxy gateway instances.</para>
        /// </summary>
        [NameInMap("EgressProxyGateways")]
        [Validation(Required=false)]
        public List<ListEgressProxyGatewaysResponseBodyEgressProxyGateways> EgressProxyGateways { get; set; }
        public class ListEgressProxyGatewaysResponseBodyEgressProxyGateways : TeaModel {
            /// <summary>
            /// <para>The time when the egress proxy gateway instance was created. The time is displayed in UTC in the <c>YYYY-MM-DDThh:mm:ssZ</c> format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2022-07-02T02:49:05Z</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The ID of the default egress IP pool for the egress proxy gateway instance. Traffic that does not match any egress rules uses the default egress IP pool.</para>
            /// 
            /// <b>Example:</b>
            /// <para>eppool-gw80d96a96ca0b00****</para>
            /// </summary>
            [NameInMap("DefaultEgressProxyIpPoolId")]
            [Validation(Required=false)]
            public string DefaultEgressProxyIpPoolId { get; set; }

            /// <summary>
            /// <para>The description of the egress proxy gateway instance. The description must be 2 to 256 characters in length and can contain Chinese characters, letters, digits, commas (,), periods (.), semicolons (;), forward slashes (/), at signs (@), underscores (_), and hyphens (-).</para>
            /// 
            /// <b>Example:</b>
            /// <para>testEpg</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The ID of the egress proxy configuration associated with the egress proxy gateway instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>epc-uf609a6a8fdf9f4****</para>
            /// </summary>
            [NameInMap("EgressProxyConfigurationId")]
            [Validation(Required=false)]
            public string EgressProxyConfigurationId { get; set; }

            /// <summary>
            /// <para>The ID of the egress proxy gateway instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>epg-gw80bb6a94f835db****</para>
            /// </summary>
            [NameInMap("EgressProxyGatewayId")]
            [Validation(Required=false)]
            public string EgressProxyGatewayId { get; set; }

            /// <summary>
            /// <para>The name of the egress proxy gateway instance. The name must be 2 to 128 characters in length and must start with a letter or a Chinese character. It can contain Chinese characters, letters, digits, periods (.), underscores (_), and hyphens (-).</para>
            /// 
            /// <b>Example:</b>
            /// <para>testEpg</para>
            /// </summary>
            [NameInMap("EgressProxyGatewayName")]
            [Validation(Required=false)]
            public string EgressProxyGatewayName { get; set; }

            /// <summary>
            /// <para>The ID of the resource group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>rg-acfmypqurk****</para>
            /// </summary>
            [NameInMap("ResourceGroupId")]
            [Validation(Required=false)]
            public string ResourceGroupId { get; set; }

            /// <summary>
            /// <para>The status of the egress proxy gateway instance. Valid values:</para>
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
            /// <para>The list of tags.</para>
            /// </summary>
            [NameInMap("Tags")]
            [Validation(Required=false)]
            public List<ListEgressProxyGatewaysResponseBodyEgressProxyGatewaysTags> Tags { get; set; }
            public class ListEgressProxyGatewaysResponseBodyEgressProxyGatewaysTags : TeaModel {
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
            /// <para>The ID of the VPC to which the egress proxy gateway instance belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vpc-m5e03az9xwn6siqft****</para>
            /// </summary>
            [NameInMap("VpcId")]
            [Validation(Required=false)]
            public string VpcId { get; set; }

        }

        /// <summary>
        /// <para>The maximum number of entries returned for this request.</para>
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
        /// <item><description>If NextToken is empty, no subsequent query is required.</description></item>
        /// <item><description>If NextToken is returned, the value indicates the token used to start the next query.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>FFmyTO70tTpLG6I4FmYAXGKPd****</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>01A05AB6-3B8A-561C-8CC6-D061498BDEBC</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of egress proxy gateway instances that meet the query conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
