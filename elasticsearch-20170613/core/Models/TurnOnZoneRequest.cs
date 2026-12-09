// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Elasticsearch20170613.Models
{
    public class TurnOnZoneRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to drain traffic from the load balancer. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>false: uses the default policy.</description></item>
        /// <item><description>true: drains traffic from the load balancer.
        /// Default value: false.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("hpAlbZoneDrained")]
        [Validation(Required=false)]
        public bool? HpAlbZoneDrained { get; set; }

        /// <summary>
        /// <para>The zone of the instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou-i</para>
        /// </summary>
        [NameInMap("zone")]
        [Validation(Required=false)]
        public string Zone { get; set; }

    }

}
