// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class InstanceType : TeaModel {
        /// <summary>
        /// <para>The CPU architecture. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>X86: x86 architecture.</description></item>
        /// <item><description>ARM: ARM architecture.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>X86</para>
        /// </summary>
        [NameInMap("CpuArchitecture")]
        [Validation(Required=false)]
        public string CpuArchitecture { get; set; }

        /// <summary>
        /// <para>The number of vCPU cores.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4</para>
        /// </summary>
        [NameInMap("CpuCore")]
        [Validation(Required=false)]
        public int? CpuCore { get; set; }

        /// <summary>
        /// <para>The instance type category. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>General-purpose: General-purpose.</description></item>
        /// <item><description>Compute-optimized: Compute-optimized.</description></item>
        /// <item><description>Memory-optimized: Memory-optimized.</description></item>
        /// <item><description>Big data: Big data.</description></item>
        /// <item><description>Local SSDs: Local SSD.</description></item>
        /// <item><description>High Clock Speed: High frequency.</description></item>
        /// <item><description>Enhanced: Enhanced.</description></item>
        /// <item><description>Shared: Shared.</description></item>
        /// <item><description>Compute-optimized with GPU: GPU computing.</description></item>
        /// <item><description>Visual Compute-optimized: Visual compute-optimized.</description></item>
        /// <item><description>Heterogeneous Service: Heterogeneous service.</description></item>
        /// <item><description>Compute-optimized with FPGA: FPGA-accelerated compute-optimized.</description></item>
        /// <item><description>Compute-optimized with NPU: NPU-accelerated compute-optimized.</description></item>
        /// <item><description>ECS Bare Metal: Elastic Compute Service Bare Metal Server.</description></item>
        /// <item><description>Super Computing Cluster: Super Computing Cluster.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Compute-optimized</para>
        /// </summary>
        [NameInMap("InstanceCategory")]
        [Validation(Required=false)]
        public string InstanceCategory { get; set; }

        /// <summary>
        /// <para>The ECS instance type. For more information, see ECS <a href="https://help.aliyun.com/document_detail/25378.html">instance families</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ecs.g6.large</para>
        /// </summary>
        [NameInMap("InstanceType")]
        [Validation(Required=false)]
        public string InstanceType_ { get; set; }

        /// <summary>
        /// <para>The instance type family to which the instance type belongs. For valid values, see the ECS documentation <a href="https://help.aliyun.com/document_detail/25621.html">DescribeInstanceTypeFamilies</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ecs.g6</para>
        /// </summary>
        [NameInMap("InstanceTypeFamily")]
        [Validation(Required=false)]
        public string InstanceTypeFamily { get; set; }

        /// <summary>
        /// <para>The number of local disks attached to the instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8</para>
        /// </summary>
        [NameInMap("LocalStorageAmount")]
        [Validation(Required=false)]
        public int? LocalStorageAmount { get; set; }

        /// <summary>
        /// <para>The capacity of a single local disk attached to the instance. Unit: GiB.</para>
        /// 
        /// <b>Example:</b>
        /// <para>40</para>
        /// </summary>
        [NameInMap("LocalStorageCapacity")]
        [Validation(Required=false)]
        public long? LocalStorageCapacity { get; set; }

        /// <summary>
        /// <para>The modification type of the instance type compared to the original instance type. A value of UPGRADE indicates an upgrade, and a value of DOWNGRADE indicates a downgrade.</para>
        /// 
        /// <b>Example:</b>
        /// <para>UPGRADE</para>
        /// </summary>
        [NameInMap("ModifyType")]
        [Validation(Required=false)]
        public string ModifyType { get; set; }

        /// <summary>
        /// <para>Specifies whether the instance type is I/O optimized. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: I/O optimized.</description></item>
        /// <item><description>false: Not I/O optimized.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Optimized")]
        [Validation(Required=false)]
        public bool? Optimized { get; set; }

    }

}
