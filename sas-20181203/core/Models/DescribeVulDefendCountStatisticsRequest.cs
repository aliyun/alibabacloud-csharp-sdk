// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeVulDefendCountStatisticsRequest : TeaModel {
        /// <summary>
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The type of vulnerability to query. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>app: application vulnerability</description></item>
        /// <item><description>emg: emergency vulnerability.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>emg</para>
        /// </summary>
        [NameInMap("VulType")]
        [Validation(Required=false)]
        public string VulType { get; set; }

    }

}
