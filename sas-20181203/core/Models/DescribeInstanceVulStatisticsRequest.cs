// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeInstanceVulStatisticsRequest : TeaModel {
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The vulnerability types of serverless assets. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>sca</b>: middleware vulnerabilities</para>
        /// </description></item>
        /// <item><description><para><b>app</b>: scanner vulnerabilities</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>Serverless assets support only application vulnerability scanning.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>sca,app</para>
        /// </summary>
        [NameInMap("Types")]
        [Validation(Required=false)]
        public string Types { get; set; }

        /// <summary>
        /// <para>The UUID of the asset instance that you want to query.</para>
        /// <remarks>
        /// <para>You can call the <a href="~~DescribeCloudCenterInstances~~">DescribeCloudCenterInstances</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5b268326-273e-44fc-a0e3-9482435c****</para>
        /// </summary>
        [NameInMap("Uuid")]
        [Validation(Required=false)]
        public string Uuid { get; set; }

    }

}
