// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class PrivatePoolOptions : TeaModel {
        /// <summary>
        /// <para>The private pool capacity options for instance startup. After an elasticity assurance or capacity reservation takes effect, private pool capacity is generated for you to select when starting instances. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Open: open mode. The system automatically matches open private pool capacity. If no eligible private pool capacity is available, public pool resources are used. In this mode, you do not need to specify the PrivatePoolIds parameter.</description></item>
        /// <item><description>Target: targeted mode. The instance is started by using the specified private pool capacity. If the specified private pool capacity is unavailable, the instance fails to start. In this mode, you must specify a private pool ID, which means the PrivatePoolIds parameter is required.</description></item>
        /// <item><description>None: no private pool mode. The instance is started without using private pool capacity.
        /// Default value: None.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Open</para>
        /// </summary>
        [NameInMap("MatchCriteria")]
        [Validation(Required=false)]
        public string MatchCriteria { get; set; }

        /// <summary>
        /// <para>The list of private pool IDs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;eap-bp67acfmxazb4****&quot;]</para>
        /// </summary>
        [NameInMap("PrivatePoolIds")]
        [Validation(Required=false)]
        public List<string> PrivatePoolIds { get; set; }

    }

}
