// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dm20151123.Models
{
    public class DedicatedIpPoolCreateRequest : TeaModel {
        /// <summary>
        /// <para>Instance IDs of the purchased IP instances. Separate multiple IDs with commas (,). You can obtain instance IDs from the response of the DedicatedIpNonePoolList operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dmipsg15cdc5517xxxxxx696b25f47xxx86271,dmipsg15cdc5517xxxxxx696b25f47xxx86272</para>
        /// </summary>
        [NameInMap("BuyResourceIds")]
        [Validation(Required=false)]
        public string BuyResourceIds { get; set; }

        /// <summary>
        /// <para>The name of the IP address pool. The name must be 1 to 50 characters in length and can contain letters, digits, underscores (_), and hyphens (-). The name cannot be modified after the IP address pool is created.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demo-ip-pool</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

    }

}
