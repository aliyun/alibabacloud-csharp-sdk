// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dm20151123.Models
{
    public class DedicatedIpPoolUpdateRequest : TeaModel {
        /// <summary>
        /// <para>Instance IDs of the purchased IP instances. Separate multiple IDs with commas. Instance IDs are returned by the DedicatedIpNonePoolList operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dmipsg15cdc5517xxxxxx696b25f47xxx86271,dmipsg15cdc5517xxxxxx696b25f47xxx86272</para>
        /// </summary>
        [NameInMap("BuyResourceIds")]
        [Validation(Required=false)]
        public string BuyResourceIds { get; set; }

        /// <summary>
        /// <para>The ID of the IP address pool.</para>
        /// 
        /// <b>Example:</b>
        /// <para>55xxxcff-ff22-4c00-854b-8997xxxxxx3a</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public string Id { get; set; }

        /// <summary>
        /// <para>Specifies whether to update the associated IP addresses. Set the value to true.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("UpdateResource")]
        [Validation(Required=false)]
        public bool? UpdateResource { get; set; }

    }

}
