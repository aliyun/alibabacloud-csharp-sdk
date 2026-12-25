// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class RecipeSpec : TeaModel {
        /// <summary>
        /// <para>单个 Pod 的 CPU 规格，Kubernetes quantity 字符串（如 &quot;4&quot;）</para>
        /// 
        /// <b>Example:</b>
        /// <para>4</para>
        /// </summary>
        [NameInMap("CPU")]
        [Validation(Required=false)]
        public string CPU { get; set; }

        /// <summary>
        /// <para>ECS 实例规格名称。当前启动 RLJob 时不支持此字段，请省略；非空值会返回 Recipe.InvalidParameter。示例仅说明名称格式。</para>
        /// 
        /// <b>Example:</b>
        /// <para>ecs.gn7i-c8g1.2xlarge</para>
        /// </summary>
        [NameInMap("EcsSpec")]
        [Validation(Required=false)]
        public string EcsSpec { get; set; }

        /// <summary>
        /// <para>单个 Pod 的 GPU 数量（如 &quot;1&quot;）</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("GPU")]
        [Validation(Required=false)]
        public string GPU { get; set; }

        /// <summary>
        /// <para>显卡类型（如 &quot;A100&quot;），支持值从既有配额 / 规格 API 获取</para>
        /// 
        /// <b>Example:</b>
        /// <para>A100</para>
        /// </summary>
        [NameInMap("GPUType")]
        [Validation(Required=false)]
        public string GPUType { get; set; }

        /// <summary>
        /// <para>单个 Pod 的内存规格，Kubernetes quantity 字符串（如 &quot;8Gi&quot;），指主机内存而非 GPU 显存</para>
        /// 
        /// <b>Example:</b>
        /// <para>8Gi</para>
        /// </summary>
        [NameInMap("Memory")]
        [Validation(Required=false)]
        public string Memory { get; set; }

        /// <summary>
        /// <para>该条目的 Pod 数量，缺省 1；仅当大于 0 时生效，否则由下游 RLJob 采用默认值 1</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PodCount")]
        [Validation(Required=false)]
        public int? PodCount { get; set; }

        /// <summary>
        /// <para>配额 ID；当前 RLJob 启动路径要求单一配额，多配额尚不支持</para>
        /// 
        /// <b>Example:</b>
        /// <para>quotag2uo09dyp40</para>
        /// </summary>
        [NameInMap("QuotaId")]
        [Validation(Required=false)]
        public string QuotaId { get; set; }

        /// <summary>
        /// <para>单个 Pod 的共享内存规格，Kubernetes quantity 字符串（如 &quot;4Gi&quot;）</para>
        /// 
        /// <b>Example:</b>
        /// <para>4Gi</para>
        /// </summary>
        [NameInMap("SharedMemory")]
        [Validation(Required=false)]
        public string SharedMemory { get; set; }

    }

}
