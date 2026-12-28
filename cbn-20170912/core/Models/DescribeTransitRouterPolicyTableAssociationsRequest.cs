// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cbn20170912.Models
{
    public class DescribeTransitRouterPolicyTableAssociationsRequest : TeaModel {
        /// <summary>
        /// <para>The information about the filter conditions. You can specify up to five filter conditions at a time.</para>
        /// </summary>
        [NameInMap("Filter")]
        [Validation(Required=false)]
        public List<DescribeTransitRouterPolicyTableAssociationsRequestFilter> Filter { get; set; }
        public class DescribeTransitRouterPolicyTableAssociationsRequestFilter : TeaModel {
            /// <summary>
            /// <para>The filter condition. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>PolicyTableId</b>: the ID of the policy route table.</description></item>
            /// <item><description><b>AttachmentId</b>: the instance ID of the network connectivity instance.</description></item>
            /// <item><description><b>AssociationId</b>: the ID of the instance to associate with the policy route table.</description></item>
            /// </list>
            /// <para>By default, multiple filter conditions are evaluated by using the <b>AND</b> operator. Only the resources that match all filter conditions are returned.</para>
            /// <para>You can specify up to five filter conditions at a time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CenId</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The value of the filter condition.</para>
            /// <para>Specify the value based on the <b>Key</b>. You can specify multiple values for a <b>Key</b>. Multiple values are evaluated by using the <b>OR</b> operator. If a resource matches one of the values, the resource matches the filter condition.</para>
            /// <para>You can specify up to five values for a filter condition.</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public List<string> Value { get; set; }

        }

        /// <summary>
        /// <para>The number of entries to return per page in a paged query. Valid values: 1 to 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token for the next query. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>If <b>NextToken</b> is empty, it indicates that no next query is available.</description></item>
        /// <item><description>If <b>NextToken</b> returns a value, the value indicates the token used to start the next query.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>FFmyTO70tTpLG6I3FmYAXGKPd****</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

    }

}
