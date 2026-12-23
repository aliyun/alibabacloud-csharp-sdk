// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class CleanRoomRunOutput : TeaModel {
        /// <summary>
        /// <para>结果表在创建者目标 Paimon 库中的物理定位信息，仅在 status 为 PUBLISHED 且调用方为 Clean Room 创建者时返回。</para>
        /// </summary>
        [NameInMap("delivery")]
        [Validation(Required=false)]
        public CleanRoomOutputDelivery Delivery { get; set; }

        /// <summary>
        /// <para>输出表发布时间，Unix 毫秒时间戳，未发布时为空。</para>
        /// 
        /// <b>Example:</b>
        /// <para>1735689715000</para>
        /// </summary>
        [NameInMap("publishedAt")]
        [Validation(Required=false)]
        public long? PublishedAt { get; set; }

        /// <summary>
        /// <para>实际写入并校验通过的输出结果总行数。</para>
        /// 
        /// <b>Example:</b>
        /// <para>128</para>
        /// </summary>
        [NameInMap("recordCount")]
        [Validation(Required=false)]
        public long? RecordCount { get; set; }

        /// <summary>
        /// <para>输出表发布状态，取值：PUBLISHED（校验通过并已发布）、REJECTED（未通过行数等校验被拒绝）。</para>
        /// 
        /// <b>Example:</b>
        /// <para>PUBLISHED</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>分析定义中声明的逻辑输出表名。</para>
        /// 
        /// <b>Example:</b>
        /// <para>overlap_summary</para>
        /// </summary>
        [NameInMap("tableName")]
        [Validation(Required=false)]
        public string TableName { get; set; }

    }

}
