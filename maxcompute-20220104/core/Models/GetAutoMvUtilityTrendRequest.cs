// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetAutoMvUtilityTrendRequest : TeaModel {
        /// <summary>
        /// <para>The start date of the statistical period in yyyyMMdd format. The specified date is included.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20260101</para>
        /// </summary>
        [NameInMap("from")]
        [Validation(Required=false)]
        public string From { get; set; }

        /// <summary>
        /// <para>Specifies whether to display cumulative metrics. Daily values are always returned for costStorage. Default value: false.</para>
        /// </summary>
        [NameInMap("isAccumulate")]
        [Validation(Required=false)]
        public bool? IsAccumulate { get; set; }

        /// <summary>
        /// <para>The end date of the statistical period in yyyyMMdd format. The specified date is included and must not be earlier than from.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20260107</para>
        /// </summary>
        [NameInMap("to")]
        [Validation(Required=false)]
        public string To { get; set; }

        /// <summary>
        /// <para>The trend metric. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>count: the number of hits.</description></item>
        /// <item><description>savedCu: the saved compute units (CUs).</description></item>
        /// <item><description>savedCalculation: the saved computation volume.</description></item>
        /// <item><description>savedTime: the saved duration.</description></item>
        /// <item><description>costStorage: the occupied storage capacity.</description></item>
        /// <item><description>savedBill: the saved computation costs.
        /// Default value: count.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>count</para>
        /// </summary>
        [NameInMap("type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
