// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class CreateAtomicIndexRequest : TeaModel {
        /// <summary>
        /// <para>必填，以 JSON 对象传入。以下示例使用事件事实表。示例 {&quot;Name&quot;:&quot;pay_amount&quot;,&quot;DisplayName&quot;:&quot;支付金额&quot;,&quot;BizEntityId&quot;:202,&quot;DataType&quot;:&quot;DOUBLE&quot;,&quot;Logics&quot;:[{&quot;ModelId&quot;:301,&quot;Expression&quot;:&quot;SUM(amount)&quot;,&quot;IsAccSum&quot;:true}]}。示例中的 ID、名称和表达式请替换为实际值。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Command")]
        [Validation(Required=false)]
        public CreateAtomicIndexRequestCommand Command { get; set; }
        public class CreateAtomicIndexRequestCommand : TeaModel {
            /// <summary>
            /// <para>必填，传当前业务板块中已上线的业务对象或业务活动 ID。选择业务对象时使用维度表，选择业务活动时使用事实表。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>223386</para>
            /// </summary>
            [NameInMap("BizEntityId")]
            [Validation(Required=false)]
            public long? BizEntityId { get; set; }

            /// <summary>
            /// <para>必填，指标结果的数据类型，例如 BIGINT 或 DOUBLE。须与计算结果和项目引擎相符。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>BIGINT</para>
            /// </summary>
            [NameInMap("DataType")]
            [Validation(Required=false)]
            public string DataType { get; set; }

            /// <summary>
            /// <para>选填，填写业务含义。</para>
            /// 
            /// <b>Example:</b>
            /// <para>c21c3ac0aa</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>必填，非空中文名，用于在产品界面展示和按名称检索。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>联调c21c3ac0aa</para>
            /// </summary>
            [NameInMap("DisplayName")]
            [Validation(Required=false)]
            public string DisplayName { get; set; }

            /// <summary>
            /// <para>必填，传非空数组。每个时效只配置一次。每项都须指定 IsAccSum，包括 false。</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("Logics")]
            [Validation(Required=false)]
            public List<CreateAtomicIndexRequestCommandLogics> Logics { get; set; }
            public class CreateAtomicIndexRequestCommandLogics : TeaModel {
                /// <summary>
                /// <para>必填，传基于本项来源字段的计算表达式，如 SUM(amount)。不要传完整 SELECT 语句。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SUM(rpc_amount)</para>
                /// </summary>
                [NameInMap("Expression")]
                [Validation(Required=false)]
                public string Expression { get; set; }

                /// <summary>
                /// <para>每条计算逻辑必填，传布尔值 true 或 false，表示结果能否累加。不可用省略代替 false。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("IsAccSum")]
                [Validation(Required=false)]
                public bool? IsAccSum { get; set; }

                /// <summary>
                /// <para>必填，业务对象选择其已关联的维度表，业务活动选择其已关联的事实表。传有查看权限的已提交逻辑表 ID。每种时效配置一条逻辑，不支持流式表。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223390</para>
                /// </summary>
                [NameInMap("ModelId")]
                [Validation(Required=false)]
                public long? ModelId { get; set; }

                /// <summary>
                /// <para>事件事实表可省略。流程事实表必填，传该表已提交的事件时间字段 ID。维度表和快照事实表必填，传统计周期标识字段 ID，并填写 TimeFormat。</para>
                /// 
                /// <b>Example:</b>
                /// <para>223393</para>
                /// </summary>
                [NameInMap("TimeColumnId")]
                [Validation(Required=false)]
                public long? TimeColumnId { get; set; }

                /// <summary>
                /// <para>维度表和快照事实表必填，写与 TimeColumnId 中数据一致的时间格式，如 yyyyMMdd。事件、流程事实表可省略。</para>
                /// 
                /// <b>Example:</b>
                /// <para>yyyy-MM-dd HH:mm:ss</para>
                /// </summary>
                [NameInMap("TimeFormat")]
                [Validation(Required=false)]
                public string TimeFormat { get; set; }

            }

            /// <summary>
            /// <para>选填，指标的业务口径说明，如“按订单实付金额统计，扣除退款”。不用于执行计算。</para>
            /// 
            /// <b>Example:</b>
            /// <para>汇总联调金额</para>
            /// </summary>
            [NameInMap("MetricDefinition")]
            [Validation(Required=false)]
            public string MetricDefinition { get; set; }

            /// <summary>
            /// <para>必填，传完整英文名。请使用符合命名规范的唯一英文名，后续表达式引用时使用英文名。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>c21c3ac0aa</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

        }

        /// <summary>
        /// <para>必填，操作所在的租户 ID。项目、业务板块及引用的模型必须属于该租户。后续查询和提交使用同一租户。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpTenantId")]
        [Validation(Required=false)]
        public long? OpTenantId { get; set; }

        /// <summary>
        /// <para>选填，实际操作用户的 ID 字符串。操作后查询异步结果时，须保持操作用户一致。</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpUserId")]
        [Validation(Required=false)]
        public string OpUserId { get; set; }

        /// <summary>
        /// <para>必填，传目标项目的正整数 ID。基础模式操作生产环境，标准模式操作开发环境，无需另传 Env。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7308813864180736</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public long? ProjectId { get; set; }

    }

}
