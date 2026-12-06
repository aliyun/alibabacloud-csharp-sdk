// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetAutoMvUtilityTrendByProjectRequest : TeaModel {
        /// <summary>
        /// <para>The start date of the statistical period in yyyyMMdd format, inclusive.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20260101</para>
        /// </summary>
        [NameInMap("from")]
        [Validation(Required=false)]
        public string From { get; set; }

        /// <summary>
        /// <para>Specifies whether to display cumulative metrics. For costStorage, daily values are always returned.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("isAccumulate")]
        [Validation(Required=false)]
        public bool? IsAccumulate { get; set; }

        /// <summary>
        /// <para>The end date of the statistical period in yyyyMMdd format, inclusive. This date cannot be earlier than the value of from.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20260107</para>
        /// </summary>
        [NameInMap("to")]
        [Validation(Required=false)]
        public string To { get; set; }

        /// <summary>
        /// <para>The trend metric. Valid values: count: the number of hits. savedCu: the saved CUs. savedCalculation: the saved compute volume. savedTime: the saved duration. costStorage: the occupied storage capacity. savedBill: the saved compute costs.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>count</para>
        /// </summary>
        [NameInMap("type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
