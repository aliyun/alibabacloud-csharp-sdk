// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.EhpcInstant20230701.Models
{
    public class ListFirewallPoliciesRequest : TeaModel {
        /// <summary>
        /// <para>The filter conditions for the query.</para>
        /// </summary>
        [NameInMap("Filter")]
        [Validation(Required=false)]
        public ListFirewallPoliciesRequestFilter Filter { get; set; }
        public class ListFirewallPoliciesRequestFilter : TeaModel {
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
            /// <para>The name of the firewall.</para>
            /// 
            /// <b>Example:</b>
            /// <para>firewall1</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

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
        /// <para>The number of entries to return on each page for a paging query. Valid values: 1 to 100. Default value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

    }

}
