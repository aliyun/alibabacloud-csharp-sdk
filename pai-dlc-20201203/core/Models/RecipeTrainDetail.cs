// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class RecipeTrainDetail : TeaModel {
        /// <summary>
        /// <para>训练启动命令（argv 形态）。选填：留空表示模板不表态，建作业时由 TrainingConfig 的 pai.entrypoint 或 TrainingParamsJson 里的字符串型 pai.entrypoint（模块形态）供给，全都缺则建作业返回 400 configuration.pai.entrypoint: nonempty argv required。填写时它是作业的 pai.entrypoint 来源，但参数层的字符串型 pai.entrypoint 优先（模块形态），此时 Command 存而不生效——模块形态的模板应当留空而不是填一个永远不执行的占位命令</para>
        /// 
        /// <b>Example:</b>
        /// <para>python -m verl.trainer.main_ppo</para>
        /// </summary>
        [NameInMap("Command")]
        [Validation(Required=false)]
        public string Command { get; set; }

        /// <summary>
        /// <para>模板环境变量，map&lt;string,string&gt;；建作业时与请求的 Envs 按 key 合并，同名以请求为准。禁止放入凭据；以 <em>PAI_PRIVATE_ENV</em> 开头的名字会被拒。缺省与传空对象均表示模板不设环境变量；平台占用的名字（如 HF_HOME、TMPDIR、RLS_ 前缀）不在创建时拦，但会在建作业时被拒</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;PYTHONPATH&quot;:&quot;/workspace/verl&quot;}</para>
        /// </summary>
        [NameInMap("Envs")]
        [Validation(Required=false)]
        public Dictionary<string, string> Envs { get; set; }

        /// <summary>
        /// <para>训练镜像。选填：留空表示模板不表态，建作业时由 JobSpecs[].Image 供给，两者都缺则建作业返回 400 JobSpecs.Image: must not be blank。填写时必须固定到 sha256 摘要（name@sha256:&lt;64 位十六进制&gt;）或显式 tag（name:tag）；裸镜像名（隐式 :latest）会被拒绝</para>
        /// 
        /// <b>Example:</b>
        /// <para>registry.example.com/rls/verl@sha256:0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef</para>
        /// </summary>
        [NameInMap("Image")]
        [Validation(Required=false)]
        public string Image { get; set; }

        /// <summary>
        /// <para>推理侧（rollout）镜像，出现时必须固定到 sha256 摘要（name@sha256:&lt;64 位十六进制&gt;）或显式 tag（name:tag）；仅 TrainerMode=DisaggregateAsync 时消费（构建 rollout 池），其余形态下存而不生效</para>
        /// 
        /// <b>Example:</b>
        /// <para>registry.example.com/rls/sglang@sha256:0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef</para>
        /// </summary>
        [NameInMap("InferenceImage")]
        [Validation(Required=false)]
        public string InferenceImage { get; set; }

        /// <summary>
        /// <para>推理侧框架默认参数层，原始 JSON 对象；在所有 Train 模式下恒参与合并（rollout 池本身仍只在 DisaggregateAsync 下构建），同名键压过 TrainingParamsJson（与请求侧 TrainingConfig &lt; RolloutConfig 的优先级一致），其余形态下存而不生效</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;actor_rollout_ref.rollout.name&quot;:&quot;sglang&quot;,&quot;trainer.disaggregated.enable&quot;:true,&quot;trainer.disaggregated.mode&quot;:&quot;full&quot;,&quot;trainer.train_mode&quot;:&quot;rl_training&quot;}</para>
        /// </summary>
        [NameInMap("InferenceParamsJson")]
        [Validation(Required=false)]
        public Dictionary<string, object> InferenceParamsJson { get; set; }

        /// <summary>
        /// <para>推理侧内联资源池；与 InferenceResourceId 二选一，必须为 inference 类型，仅 TrainerMode=SeparateAsync 时消费。规格形状与训练侧一致（Specs 的 pod_count 为 rollout 副本数），不得携带 quota_id，配额由 CreateRLJob.ResourceId 供给；引用既有池时须满足来源 Recipe 的工作空间范围和读取权限。</para>
        /// </summary>
        [NameInMap("InferenceResource")]
        [Validation(Required=false)]
        public RecipeResource InferenceResource { get; set; }

        /// <summary>
        /// <para>引用既有推理侧资源池行 ID；与 InferenceResource 二选一，仅 TrainerMode=SeparateAsync 时消费，不存在返回 Recipe.InvalidParameter（400），原有资源类型校验保持。该行须从当前租户及工作空间的来源 Recipe 或公共官方来源 Recipe 到达，同时通过本次 paidlc:CreateRecipe 与来源 paidlc:GetRecipe 鉴权；同一行的任一可读来源即可，无需 SourceRecipeId。</para>
        /// 
        /// <b>Example:</b>
        /// <para>1002</para>
        /// </summary>
        [NameInMap("InferenceResourceId")]
        [Validation(Required=false)]
        public long? InferenceResourceId { get; set; }

        /// <summary>
        /// <para>仅平台调用方可置 true，且仍须通过本次 WorkspaceId 的 RAM 鉴权。custom 发布的默认限其工作空间；官方 preset 发布的默认不绑定用户空间，作为公共官方回退。继承先查当前空间默认，再回退公共官方默认。false 为普通明细，不参加默认继承，但通过来源 Recipe 的读取鉴权后仍可按 ID 引用；其他空空间明细不会自动公开。</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("IsDefaultDetail")]
        [Validation(Required=false)]
        public bool? IsDefaultDetail { get; set; }

        /// <summary>
        /// <para>子表所属模型名；留空则继承主行 Model</para>
        /// 
        /// <b>Example:</b>
        /// <para>qwen</para>
        /// </summary>
        [NameInMap("Model")]
        [Validation(Required=false)]
        public string Model { get; set; }

        /// <summary>
        /// <para>配置渲染器，取值：hydra；一期仅实现 hydra，留空即默认</para>
        /// 
        /// <b>Example:</b>
        /// <para>hydra</para>
        /// </summary>
        [NameInMap("Renderer")]
        [Validation(Required=false)]
        public string Renderer { get; set; }

        /// <summary>
        /// <para>预计运行时长（分钟），须 &gt;= 0；0 与缺省均表示模板不表态，作业不设运行时长上限（无平台默认值）</para>
        /// 
        /// <b>Example:</b>
        /// <para>120</para>
        /// </summary>
        [NameInMap("RuntimeMinutes")]
        [Validation(Required=false)]
        public int? RuntimeMinutes { get; set; }

        /// <summary>
        /// <para>默认 checkpoint 保存间隔步数，须 &gt;= -1；-1 表示不保存</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("SaveIntervalStepsDefault")]
        [Validation(Required=false)]
        public int? SaveIntervalStepsDefault { get; set; }

        /// <summary>
        /// <para>训练侧内联资源池；与 TrainResourceId 二选一，内联资源必须为 train 类型。引用既有池时须满足来源 Recipe 的工作空间范围和读取权限。</para>
        /// </summary>
        [NameInMap("TrainResource")]
        [Validation(Required=false)]
        public RecipeResource TrainResource { get; set; }

        /// <summary>
        /// <para>引用既有训练侧资源池行 ID；与 TrainResource 二选一，不存在返回 Recipe.InvalidParameter（400），原有资源类型校验保持。该行须从当前租户及工作空间的来源 Recipe 或公共官方来源 Recipe 到达，同时通过本次 paidlc:CreateRecipe 与来源 paidlc:GetRecipe 鉴权；同一行的任一可读来源即可，无需 SourceRecipeId。</para>
        /// 
        /// <b>Example:</b>
        /// <para>1001</para>
        /// </summary>
        [NameInMap("TrainResourceId")]
        [Validation(Required=false)]
        public long? TrainResourceId { get; set; }

        /// <summary>
        /// <para>训推执行形态，取值：ColocateSync / DisaggregateAsync（旧拼写 Sync、ColocateAsync 归一为 ColocateSync，SeparateAsync 归一为 DisaggregateAsync）；DisaggregateAsync 的 rollout 侧由 InferenceImage + InferenceResource 供给，创建模板时不强制填写，缺失会在建作业时按可行动性归因到 RecipeId 或 JobSpecs。由调用方给定，平台不覆盖</para>
        /// 
        /// <b>Example:</b>
        /// <para>ColocateSync</para>
        /// </summary>
        [NameInMap("TrainerMode")]
        [Validation(Required=false)]
        public string TrainerMode { get; set; }

        /// <summary>
        /// <para>训练侧框架默认参数层，原始 JSON 对象；作为默认值层，创建时不做保留键校验，出现时必须是合法 JSON 对象。不含路径与实验名时，建作业的请求需自带这些键</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;algorithm.adv_estimator&quot;:&quot;gae&quot;,&quot;data.train_files&quot;:[&quot;/mnt/input/gsm8k/train.parquet&quot;]}</para>
        /// </summary>
        [NameInMap("TrainingParamsJson")]
        [Validation(Required=false)]
        public Dictionary<string, object> TrainingParamsJson { get; set; }

    }

}
