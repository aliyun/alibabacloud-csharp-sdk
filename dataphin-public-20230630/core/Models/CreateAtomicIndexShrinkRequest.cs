// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class CreateAtomicIndexShrinkRequest : TeaModel {
        /// <summary>
        /// <para>必填，以 JSON 对象传入。以下示例使用事件事实表。示例 {&quot;Name&quot;:&quot;pay_amount&quot;,&quot;DisplayName&quot;:&quot;支付金额&quot;,&quot;BizEntityId&quot;:202,&quot;DataType&quot;:&quot;DOUBLE&quot;,&quot;Logics&quot;:[{&quot;ModelId&quot;:301,&quot;Expression&quot;:&quot;SUM(amount)&quot;,&quot;IsAccSum&quot;:true}]}。示例中的 ID、名称和表达式请替换为实际值。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Command")]
        [Validation(Required=false)]
        public string CommandShrink { get; set; }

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
