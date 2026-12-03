// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dm20151123.Models
{
    public class DedicatedIpChangeWarmupTypeRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the independent IP address, which is the same as the ID of the purchased instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dmipsg15cdc5517xxxxxx696b25f47xxx8627f</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public string Id { get; set; }

        /// <summary>
        /// <para>The warm-up method.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sysCusStream</para>
        /// </summary>
        [NameInMap("WarmupType")]
        [Validation(Required=false)]
        public string WarmupType { get; set; }

    }

}
