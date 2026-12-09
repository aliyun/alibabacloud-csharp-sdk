// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Elasticsearch20170613.Models
{
    public class WarmNodeConfiguration : TeaModel {
        /// <summary>
        /// <para>The number of cold data nodes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("amount")]
        [Validation(Required=false)]
        public long? Amount { get; set; }

        /// <summary>
        /// <para>The storage space of cold data nodes. Unit: GB.</para>
        /// 
        /// <b>Example:</b>
        /// <para>500</para>
        /// </summary>
        [NameInMap("disk")]
        [Validation(Required=false)]
        public long? Disk { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable cloud disk encryption for cold data nodes. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Enables cloud disk encryption.</description></item>
        /// <item><description>false: Does not enable cloud disk encryption.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("diskEncryption")]
        [Validation(Required=false)]
        public bool? DiskEncryption { get; set; }

        /// <summary>
        /// <para>The storage preference settings. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>high_availability: high availability (recommended)</description></item>
        /// <item><description>high_cost_performance: high cost performance</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>high_availability</para>
        /// </summary>
        [NameInMap("diskPreference")]
        [Validation(Required=false)]
        public string DiskPreference { get; set; }

        /// <summary>
        /// <para>The storage type of cold data nodes. Only cloud_efficiency (ultra disk) is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cloud_efficiency</para>
        /// </summary>
        [NameInMap("diskType")]
        [Validation(Required=false)]
        public string DiskType { get; set; }

        /// <summary>
        /// <para>The performance level (PL) of the ESSD. Required when the disk type of cold data nodes is ESSD. Valid values: PL1, PL2, and PL3.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PL1</para>
        /// </summary>
        [NameInMap("performanceLevel")]
        [Validation(Required=false)]
        public string PerformanceLevel { get; set; }

        /// <summary>
        /// <para>The node specifications of cold data nodes. For more information, see <a href="https://help.aliyun.com/document_detail/271718.html">Product specifications</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>elasticsearch.sn2ne.large</para>
        /// </summary>
        [NameInMap("spec")]
        [Validation(Required=false)]
        public string Spec { get; set; }

    }

}
