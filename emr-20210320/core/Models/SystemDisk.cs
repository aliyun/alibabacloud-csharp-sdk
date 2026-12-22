// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class SystemDisk : TeaModel {
        /// <summary>
        /// <para>The disk category. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>cloud_efficiency: Ultra disk.</description></item>
        /// <item><description>cloud_ssd: Standard SSD.</description></item>
        /// <item><description>cloud_essd: ESSD.</description></item>
        /// <item><description>cloud: Basic disk.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cloud_essd</para>
        /// </summary>
        [NameInMap("Category")]
        [Validation(Required=false)]
        public string Category { get; set; }

        /// <summary>
        /// <para>The number of system cloud disks per node. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Count")]
        [Validation(Required=false)]
        public int? Count { get; set; }

        /// <summary>
        /// <para>The settings for the performance level (PL) when an ESSD is used as the system cloud disk. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>PL0: A single disk delivers up to 10,000 random read/write IOPS.</description></item>
        /// <item><description>PL1 (default): A single disk delivers up to 50,000 random read/write IOPS.</description></item>
        /// <item><description>PL2: A single disk delivers up to 100,000 random read/write IOPS.</description></item>
        /// <item><description>PL3: A single disk delivers up to 1,000,000 random read/write IOPS.</description></item>
        /// </list>
        /// <para>Default value: PL1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PL1</para>
        /// </summary>
        [NameInMap("PerformanceLevel")]
        [Validation(Required=false)]
        public string PerformanceLevel { get; set; }

        /// <summary>
        /// <para>The size of the disk. Unit: GB.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>60</para>
        /// </summary>
        [NameInMap("Size")]
        [Validation(Required=false)]
        public int? Size { get; set; }

    }

}
