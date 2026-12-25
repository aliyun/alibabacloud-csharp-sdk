// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class RecipeSummary : TeaModel {
        /// <summary>
        /// <para>算法标签列表</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;grpo&quot;]</para>
        /// </summary>
        [NameInMap("AlgorithmLabel")]
        [Validation(Required=false)]
        public List<string> AlgorithmLabel { get; set; }

        /// <summary>
        /// <para>创建者用户 ID，用于审计及 Owner=mine 过滤，不作为权限依据。</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456789</para>
        /// </summary>
        [NameInMap("Creator")]
        [Validation(Required=false)]
        public string Creator { get; set; }

        /// <summary>
        /// <para>Recipe 描述</para>
        /// 
        /// <b>Example:</b>
        /// <para>GRPO training recipe for Qwen2.5-7B-Instruct</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>创建时间（UTC RFC 3339）</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-09-08T07:00:00Z</para>
        /// </summary>
        [NameInMap("GmtCreateTime")]
        [Validation(Required=false)]
        public string GmtCreateTime { get; set; }

        /// <summary>
        /// <para>修改时间（UTC RFC 3339）</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-09-08T09:30:00Z</para>
        /// </summary>
        [NameInMap("GmtModifyTime")]
        [Validation(Required=false)]
        public string GmtModifyTime { get; set; }

        /// <summary>
        /// <para>模型默认标记；列表可同时返回当前工作空间默认和公共官方默认。作业解析先使用当前工作空间默认，无匹配项再回退公共官方默认；所有读取仍须通过当前操作空间的 RAM 鉴权，其他空空间记录不因默认标记而公开。</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("IsDefaultRecipe")]
        [Validation(Required=false)]
        public bool? IsDefaultRecipe { get; set; }

        /// <summary>
        /// <para>所属模型名</para>
        /// 
        /// <b>Example:</b>
        /// <para>qwen</para>
        /// </summary>
        [NameInMap("Model")]
        [Validation(Required=false)]
        public string Model { get; set; }

        /// <summary>
        /// <para>Recipe 名称</para>
        /// 
        /// <b>Example:</b>
        /// <para>qwen-grpo</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>由 Source 推导（preset→platform，custom→user）。只有 Source=preset、OwnerType=platform 且持久化 WorkspaceId 为空共同满足时才是公共官方预置；OwnerType 或空空间单独出现都不足以公开记录。</para>
        /// 
        /// <b>Example:</b>
        /// <para>user</para>
        /// </summary>
        [NameInMap("OwnerType")]
        [Validation(Required=false)]
        public string OwnerType { get; set; }

        /// <summary>
        /// <para>Recipe ID（恒返回）</para>
        /// 
        /// <b>Example:</b>
        /// <para>recipe-20260908-qwen-grpo</para>
        /// </summary>
        [NameInMap("RecipeId")]
        [Validation(Required=false)]
        public string RecipeId { get; set; }

        /// <summary>
        /// <para>Recipe 类型元素列表，取值 train / eval；[&quot;train&quot;] 训练、[&quot;eval&quot;] 独立评测、[&quot;train&quot;,&quot;eval&quot;] 两者兼具</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;train&quot;]</para>
        /// </summary>
        [NameInMap("RecipeType")]
        [Validation(Required=false)]
        public List<string> RecipeType { get; set; }

        /// <summary>
        /// <para>来源，取值：preset（平台预置）/ custom（用户创建）</para>
        /// 
        /// <b>Example:</b>
        /// <para>custom</para>
        /// </summary>
        [NameInMap("Source")]
        [Validation(Required=false)]
        public string Source { get; set; }

        /// <summary>
        /// <para>持久化归属空间：custom 返回实际工作空间，公共官方预置返回空字符串。公共官方预置须同时满足 Source=preset、OwnerType=platform、WorkspaceId 为空；其他空空间记录不会公开。访问官方项时使用当前请求空间的 RAM 权限。</para>
        /// 
        /// <b>Example:</b>
        /// <para>ws-20210126170216-mtl37ge7gkvdz</para>
        /// </summary>
        [NameInMap("WorkspaceId")]
        [Validation(Required=false)]
        public string WorkspaceId { get; set; }

    }

}
