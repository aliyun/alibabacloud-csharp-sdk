// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class DataDisk : TeaModel {
        /// <summary>
        /// <para>The disk category. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>cloud_efficiency: ultra disk.</description></item>
        /// <item><description>cloud_ssd: standard SSD.</description></item>
        /// <item><description>cloud_essd: ESSD.</description></item>
        /// <item><description>cloud: basic disk.</description></item>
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
        /// <para>The number of disks.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("Count")]
        [Validation(Required=false)]
        public int? Count { get; set; }

        /// <summary>
        /// <para>The Settings for the performance level (PL) of the ESSD when it is used as a data cloud disk. Unlike a standard SSD, an ESSD allows you to specify different performance levels. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>PL0: Up to 10,000 random read/write IOPS per disk.</description></item>
        /// <item><description>PL1: Up to 50,000 random read/write IOPS per disk.</description></item>
        /// <item><description>PL2: Up to 100,000 random read/write IOPS per disk.</description></item>
        /// <item><description>PL3: Up to 1,000,000 random read/write IOPS per disk.</description></item>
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
        /// <para>The disk size, in GB.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>80</para>
        /// </summary>
        [NameInMap("Size")]
        [Validation(Required=false)]
        public int? Size { get; set; }

    }

}
