// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetStorageSuggestionEstimateSummaryRequest : TeaModel {
        /// <summary>
        /// <para>The number of days of inactivity before data is transitioned to long-term storage. A value of -1 indicates that this rule is disabled. At least one rule must be enabled for estimation.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>180</para>
        /// </summary>
        [NameInMap("dayToLongTerm")]
        [Validation(Required=false)]
        public int? DayToLongTerm { get; set; }

        /// <summary>
        /// <para>The number of days of inactivity before data is transitioned to infrequent access storage. A value of -1 indicates that this rule is disabled. If both rules are enabled, the long-term threshold must be greater than the infrequent access threshold.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("dayToLowFrequency")]
        [Validation(Required=false)]
        public int? DayToLowFrequency { get; set; }

        /// <summary>
        /// <para>The MaxCompute region ID. If omitted, the region in the request context is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("region")]
        [Validation(Required=false)]
        public string Region { get; set; }

        /// <summary>
        /// <para>The MaxCompute tenant ID. If omitted, the tenant in the request context is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234567890123456</para>
        /// </summary>
        [NameInMap("tenantId")]
        [Validation(Required=false)]
        public string TenantId { get; set; }

    }

}
