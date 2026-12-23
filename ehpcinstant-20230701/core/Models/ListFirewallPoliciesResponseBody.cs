// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.EhpcInstant20230701.Models
{
    public class ListFirewallPoliciesResponseBody : TeaModel {
        /// <summary>
        /// <para>The firewall policy array.</para>
        /// </summary>
        [NameInMap("FirewallPolicies")]
        [Validation(Required=false)]
        public List<ListFirewallPoliciesResponseBodyFirewallPolicies> FirewallPolicies { get; set; }
        public class ListFirewallPoliciesResponseBodyFirewallPolicies : TeaModel {
            /// <summary>
            /// <para>The time when the firewall policy was created.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-11-25 16:25:31</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The description of the firewall policy.</para>
            /// 
            /// <b>Example:</b>
            /// <para>firewall1</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The ID of the firewall policy.</para>
            /// 
            /// <b>Example:</b>
            /// <para>fw-xxx</para>
            /// </summary>
            [NameInMap("FirewallPolicyId")]
            [Validation(Required=false)]
            public string FirewallPolicyId { get; set; }

            /// <summary>
            /// <para>The firewall policy name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>firewall1</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The status of the firewall policy.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Available</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The time when the firewall policy was updated.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-11-25 16:25:31</para>
            /// </summary>
            [NameInMap("UpdateTime")]
            [Validation(Required=false)]
            public string UpdateTime { get; set; }

        }

        /// <summary>
        /// <para>The page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>896D338C-E4F4-41EC-A154-D605E5DE****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of entries that meet the query conditions. This parameter is optional and is not returned by default.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
