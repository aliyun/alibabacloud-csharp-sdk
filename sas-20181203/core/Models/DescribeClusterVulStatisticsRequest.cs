// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeClusterVulStatisticsRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the container cluster.</para>
        /// <remarks>
        /// <para>Note: This parameter is actually required. If it is not provided, the API returns error code -101 (HTTP 400) with the error message &quot;illegal parameter, param is clusterId&quot;.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>c471f0f61b9c04f8380556e922cf1****</para>
        /// </summary>
        [NameInMap("ClusterId")]
        [Validation(Required=false)]
        public string ClusterId { get; set; }

        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The type of vulnerability that you want to query. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>cve</b>: Linux software vulnerabilities</description></item>
        /// <item><description><b>app</b>: application vulnerabilities</description></item>
        /// <item><description><b>sca</b>: software composition analysis (SCA) vulnerabilities</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>cve,app,sca</para>
        /// </summary>
        [NameInMap("Types")]
        [Validation(Required=false)]
        public string Types { get; set; }

    }

}
