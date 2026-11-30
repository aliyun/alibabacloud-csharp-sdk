// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class CreatePipelineRequest : TeaModel {
        /// <summary>
        /// <para>The name of the pipeline.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test-pipeline</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The priority of the pipeline. Valid values: 1 to 10. Default value: 6. A larger value indicates a higher priority.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6</para>
        /// </summary>
        [NameInMap("Priority")]
        [Validation(Required=false)]
        public int? Priority { get; set; }

        /// <summary>
        /// <para>The type of the pipeline. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Standard: standard pipeline</description></item>
        /// <item><description>Boost: accelerated transcoding pipeline</description></item>
        /// <item><description>NarrowBandHDV2: Narrowband HD 2.0 pipeline</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Standard</para>
        /// </summary>
        [NameInMap("Speed")]
        [Validation(Required=false)]
        public string Speed { get; set; }

    }

}
