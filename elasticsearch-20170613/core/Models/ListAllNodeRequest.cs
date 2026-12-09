// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Elasticsearch20170613.Models
{
    public class ListAllNodeRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to return the monitoring information of the nodes. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>true: Returns the monitoring information. This is the default value.</para>
        /// </description></item>
        /// <item><description><para>false: Does not return the monitoring information.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("extended")]
        [Validation(Required=false)]
        public bool? Extended { get; set; }

    }

}
