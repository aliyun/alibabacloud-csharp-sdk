// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class RecipeResource : TeaModel {
        /// <summary>
        /// <para>资源池类型，取值：train / eval / inference；留空则由存储层按所属槽位默认，训练子表的 TrainResource 必须为 train、InferenceResource 必须为 inference，评测子表的资源必须为 eval，不允许跨类型共享</para>
        /// 
        /// <b>Example:</b>
        /// <para>train</para>
        /// </summary>
        [NameInMap("ResourceType")]
        [Validation(Required=false)]
        public string ResourceType { get; set; }

        /// <summary>
        /// <para>资源规格 JSON 数组，采用 CustomJob 资源形状（扁平的 pod_count / ecs_spec / cpu / memory / gpu / gpu_type / shared_memory / quota_id）；原样透传，必填。当前由 Recipe 启动 RLJob 的路径只消费单个 train 规格、单一配额且不支持 ecs_spec，多规格 / 多配额 / ecs_spec 需待 RLJob 侧开放</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;PodCount&quot;:1,&quot;CPU&quot;:&quot;4&quot;,&quot;Memory&quot;:&quot;8Gi&quot;,&quot;GPU&quot;:&quot;1&quot;,&quot;GPUType&quot;:&quot;A100&quot;,&quot;QuotaId&quot;:&quot;quotag2uo09dyp40&quot;}]</para>
        /// </summary>
        [NameInMap("Specs")]
        [Validation(Required=false)]
        public List<RecipeSpec> Specs { get; set; }

    }

}
