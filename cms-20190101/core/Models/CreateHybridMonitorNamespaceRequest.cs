// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20190101.Models
{
    public class CreateHybridMonitorNamespaceRequest : TeaModel {
        /// <summary>
        /// <para>The description of the metric repository.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Metric repository for Alibaba Cloud services</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The name of the metric repository.</para>
        /// <para>Format: The name can contain only lowercase letters, digits, and hyphens (-).</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>aliyun</para>
        /// </summary>
        [NameInMap("Namespace")]
        [Validation(Required=false)]
        public string Namespace { get; set; }

        /// <summary>
        /// <para>The region where the monitoring data is stored.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("NamespaceRegion")]
        [Validation(Required=false)]
        public string NamespaceRegion { get; set; }

        /// <summary>
        /// <para>The storage solution for monitoring data. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>aliyun_prometheus: Monitoring data is stored in the Prometheus service.</description></item>
        /// </list>
        /// <remarks>
        /// <para>For more information about storage solutions for monitoring data, see <a href="https://help.aliyun.com/document_detail/2594921.html">Storage solutions for monitoring data in Hybrid Cloud Monitoring</a>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>aliyun_prometheus</para>
        /// </summary>
        [NameInMap("NamespaceType")]
        [Validation(Required=false)]
        public string NamespaceType { get; set; }

        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The data storage duration. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>cms.s1.large: Data is stored for 15 days.</description></item>
        /// <item><description>cms.s1.xlarge: Data is stored for 32 days.</description></item>
        /// <item><description>cms.s1.2xlarge: Data is stored for 63 days.</description></item>
        /// <item><description>cms.s1.3xlarge (default): Data is stored for 93 days.</description></item>
        /// <item><description>cms.s1.6xlarge: Data is stored for 185 days.</description></item>
        /// <item><description>cms.s1.12xlarge: Data is stored for 376 days.</description></item>
        /// </list>
        /// <para>For the prices of different storage duration specifications, see the <b>Price list</b> in <a href="https://help.aliyun.com/document_detail/223532.html">dashboard</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cms.s1.3xlarge</para>
        /// </summary>
        [NameInMap("Spec")]
        [Validation(Required=false)]
        public string Spec { get; set; }

    }

}
