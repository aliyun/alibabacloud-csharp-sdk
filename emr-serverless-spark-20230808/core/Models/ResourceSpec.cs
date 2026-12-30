// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr_serverless_spark20230808.Models
{
    public class ResourceSpec : TeaModel {
        /// <summary>
        /// <para>cu 数，目前 1cu = 1c4g。</para>
        /// 
        /// <b>Example:</b>
        /// <para>4</para>
        /// </summary>
        [NameInMap("cu")]
        [Validation(Required=false)]
        public int? Cu { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("gpu")]
        [Validation(Required=false)]
        public int? Gpu { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("gpuMachineNum")]
        [Validation(Required=false)]
        public int? GpuMachineNum { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>ecs.gn7i-c32g1.8xlarge</para>
        /// </summary>
        [NameInMap("instanceTypeId")]
        [Validation(Required=false)]
        public string InstanceTypeId { get; set; }

        /// <summary>
        /// <para>队列配额的绝对值上限；不传时后端回落到 cu。</para>
        /// 
        /// <b>Example:</b>
        /// <para>4</para>
        /// </summary>
        [NameInMap("maxCu")]
        [Validation(Required=false)]
        public int? MaxCu { get; set; }

    }

}
