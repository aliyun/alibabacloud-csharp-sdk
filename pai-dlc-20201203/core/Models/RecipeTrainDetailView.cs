// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class RecipeTrainDetailView : TeaModel {
        /// <summary>
        /// <para>训练启动命令</para>
        /// 
        /// <b>Example:</b>
        /// <para>python -m verl.trainer.main_ppo</para>
        /// </summary>
        [NameInMap("Command")]
        [Validation(Required=false)]
        public string Command { get; set; }

        /// <summary>
        /// <para>训练子表行 ID，恒为具体解析出的行</para>
        /// 
        /// <b>Example:</b>
        /// <para>2001</para>
        /// </summary>
        [NameInMap("DetailId")]
        [Validation(Required=false)]
        public long? DetailId { get; set; }

        /// <summary>
        /// <para>训练子表的模板环境变量，map&lt;string,string&gt;，含值全量回显（不脱敏）；因此模板内不得存放凭据。为空表示模板不设环境变量；建作业时与请求 Envs 按 key 合并且同名以请求为准</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;PYTHONPATH&quot;:&quot;/workspace/verl&quot;}</para>
        /// </summary>
        [NameInMap("Envs")]
        [Validation(Required=false)]
        public Dictionary<string, string> Envs { get; set; }

        /// <summary>
        /// <para>训练镜像，digest 固定</para>
        /// 
        /// <b>Example:</b>
        /// <para>registry.example.com/rls/verl@sha256:0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef</para>
        /// </summary>
        [NameInMap("Image")]
        [Validation(Required=false)]
        public string Image { get; set; }

        /// <summary>
        /// <para>推理侧（rollout）镜像，digest 固定；仅 TrainerMode=SeparateAsync 时被建作业消费，为空表示模板未提供推理侧镜像</para>
        /// 
        /// <b>Example:</b>
        /// <para>registry.example.com/rls/sglang@sha256:0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef</para>
        /// </summary>
        [NameInMap("InferenceImage")]
        [Validation(Required=false)]
        public string InferenceImage { get; set; }

        /// <summary>
        /// <para>推理侧框架默认参数层，原始 JSON 对象回显；仅 TrainerMode=SeparateAsync 时参与合并并压过 TrainingParamsJson，其余形态下回显但不生效</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;actor_rollout_ref.rollout.name&quot;:&quot;sglang&quot;,&quot;trainer.disaggregated.enable&quot;:true}</para>
        /// </summary>
        [NameInMap("InferenceParamsJson")]
        [Validation(Required=false)]
        public Dictionary<string, object> InferenceParamsJson { get; set; }

        /// <summary>
        /// <para>已解析的推理侧资源池（inference 类型）；仅 TrainerMode=SeparateAsync 时被建作业消费，为空表示模板未提供推理侧资源</para>
        /// </summary>
        [NameInMap("InferenceResource")]
        [Validation(Required=false)]
        public RecipeResourceView InferenceResource { get; set; }

        /// <summary>
        /// <para>是否由平台显式发布为共享默认训练子表。解析先查当前工作空间默认，再回退官方预置发布的公共默认。false 为私有明细；其他空空间明细不会自动作为公共默认。继承仍需当前操作工作空间 RAM 权限。</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("IsDefaultDetail")]
        [Validation(Required=false)]
        public bool? IsDefaultDetail { get; set; }

        /// <summary>
        /// <para>子表所属模型名</para>
        /// 
        /// <b>Example:</b>
        /// <para>qwen</para>
        /// </summary>
        [NameInMap("Model")]
        [Validation(Required=false)]
        public string Model { get; set; }

        /// <summary>
        /// <para>配置渲染器，取值：hydra</para>
        /// 
        /// <b>Example:</b>
        /// <para>hydra</para>
        /// </summary>
        [NameInMap("Renderer")]
        [Validation(Required=false)]
        public string Renderer { get; set; }

        /// <summary>
        /// <para>预计运行时长（分钟）；0 表示模板不表态，作业不设运行时长上限</para>
        /// 
        /// <b>Example:</b>
        /// <para>120</para>
        /// </summary>
        [NameInMap("RuntimeMinutes")]
        [Validation(Required=false)]
        public int? RuntimeMinutes { get; set; }

        /// <summary>
        /// <para>默认 checkpoint 保存间隔步数；-1 表示不保存</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("SaveIntervalStepsDefault")]
        [Validation(Required=false)]
        public int? SaveIntervalStepsDefault { get; set; }

        /// <summary>
        /// <para>已解析的训练侧资源池</para>
        /// </summary>
        [NameInMap("TrainResource")]
        [Validation(Required=false)]
        public RecipeResourceView TrainResource { get; set; }

        /// <summary>
        /// <para>训推执行形态，取值：Sync / ColocateAsync / SeparateAsync</para>
        /// 
        /// <b>Example:</b>
        /// <para>Sync</para>
        /// </summary>
        [NameInMap("TrainerMode")]
        [Validation(Required=false)]
        public string TrainerMode { get; set; }

        /// <summary>
        /// <para>训练侧框架默认参数层，原始 JSON 对象回显</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;algorithm.adv_estimator&quot;:&quot;gae&quot;}</para>
        /// </summary>
        [NameInMap("TrainingParamsJson")]
        [Validation(Required=false)]
        public Dictionary<string, object> TrainingParamsJson { get; set; }

    }

}
