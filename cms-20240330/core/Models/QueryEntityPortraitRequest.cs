// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class QueryEntityPortraitRequest : TeaModel {
        /// <summary>
        /// <para>Restricts retrieval to a single cognitive dimension. Valid values: user_input, infrastructure, compute, workload, delivery, dependency, security, resilience, and observability.</para>
        /// 
        /// <b>Example:</b>
        /// <para>infrastructure</para>
        /// </summary>
        [NameInMap("dimension")]
        [Validation(Required=false)]
        public string Dimension { get; set; }

        /// <summary>
        /// <para>The number of days to look back. Default value: 90.</para>
        /// 
        /// <b>Example:</b>
        /// <para>90</para>
        /// </summary>
        [NameInMap("lookbackDays")]
        [Validation(Required=false)]
        public int? LookbackDays { get; set; }

        /// <summary>
        /// <para>Specifies whether to return raw evidence chunks.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("needRawEvidence")]
        [Validation(Required=false)]
        public bool? NeedRawEvidence { get; set; }

        /// <summary>
        /// <para>Specifies whether to truncate results by time. If set to true, results are truncated by time. By default, results are only weighted by time sorting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("strictTimeFilter")]
        [Validation(Required=false)]
        public bool? StrictTimeFilter { get; set; }

        /// <summary>
        /// <para>The observed anomaly or issue to investigate.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Pods remain in the Pending state after the node pool is elastically scaled out</para>
        /// </summary>
        [NameInMap("symptom")]
        [Validation(Required=false)]
        public string Symptom { get; set; }

        /// <summary>
        /// <para>The token budget for the evidence text. Default value: 1500.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1500</para>
        /// </summary>
        [NameInMap("tokenBudget")]
        [Validation(Required=false)]
        public int? TokenBudget { get; set; }

    }

}
