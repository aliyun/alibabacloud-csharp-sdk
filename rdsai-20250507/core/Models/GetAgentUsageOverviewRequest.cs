// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.RdsAi20250507.Models
{
    public class GetAgentUsageOverviewRequest : TeaModel {
        /// <summary>
        /// <para>The stacking dimension. Valid values: source, model, and usage_type. Default value: source.</para>
        /// 
        /// <b>Example:</b>
        /// <para>source</para>
        /// </summary>
        [NameInMap("GroupBy")]
        [Validation(Required=false)]
        public string GroupBy { get; set; }

        /// <summary>
        /// <para>The calendar month in YYYY-MM format. If omitted, the current month is queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-12</para>
        /// </summary>
        [NameInMap("Month")]
        [Validation(Required=false)]
        public string Month { get; set; }

    }

}
