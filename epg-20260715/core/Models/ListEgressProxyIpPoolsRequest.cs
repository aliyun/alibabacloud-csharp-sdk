// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.EPG20260715.Models
{
    public class ListEgressProxyIpPoolsRequest : TeaModel {
        /// <summary>
        /// <para>Filters by egress proxy gateway ID.</para>
        /// </summary>
        [NameInMap("EgressProxyGatewayIds")]
        [Validation(Required=false)]
        public List<string> EgressProxyGatewayIds { get; set; }

        /// <summary>
        /// <para>Filters by egress proxy IP pool ID.</para>
        /// </summary>
        [NameInMap("EgressProxyIpPoolIds")]
        [Validation(Required=false)]
        public List<string> EgressProxyIpPoolIds { get; set; }

        /// <summary>
        /// <para>Filters by egress proxy IP pool name.</para>
        /// </summary>
        [NameInMap("EgressProxyIpPoolNames")]
        [Validation(Required=false)]
        public List<string> EgressProxyIpPoolNames { get; set; }

        /// <summary>
        /// <para>The maximum number of entries to return per page during paging. Valid values: 1 to 1000. Default value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token for the next query. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>For the first query or when no next query is required, leave this parameter empty.</description></item>
        /// <item><description>If a next query is required, set this parameter to the NextToken value returned from the previous API call.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>FFmyTO70tTpLG6I3FmYAXG****</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The number of entries to skip during paging. Default value: 0.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Skip")]
        [Validation(Required=false)]
        public int? Skip { get; set; }

        /// <summary>
        /// <para>Filters by the status of the egress proxy IP pool.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Available</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>Filters by tag.</para>
        /// </summary>
        [NameInMap("Tag")]
        [Validation(Required=false)]
        public List<ListEgressProxyIpPoolsRequestTag> Tag { get; set; }
        public class ListEgressProxyIpPoolsRequestTag : TeaModel {
            /// <summary>
            /// <para>The tag key. The key can be up to 128 characters in length, and cannot start with <c>aliyun</c> or <c>acs:</c>. It cannot contain <c>http://</c> or <c>https://</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>testKey</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The tag value. The value can be up to 256 characters in length, and cannot contain <c>http://</c> or <c>https://</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>testValue</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

    }

}
