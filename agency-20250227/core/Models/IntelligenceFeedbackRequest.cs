// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Agency20250227.Models
{
    public class IntelligenceFeedbackRequest : TeaModel {
        /// <summary>
        /// <para>The feedback information. This parameter is required when TargetStatus is set to 3 or 4.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Contacted the customer. The customer has placed an order</para>
        /// </summary>
        [NameInMap("FeedbackInfo")]
        [Validation(Required=false)]
        public string FeedbackInfo { get; set; }

        /// <summary>
        /// <para>The structured feedback in JSON format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;wechatcontact&quot;:&quot;No&quot;,&quot;employee_count&quot;:&quot;1&quot;,&quot;OVMaaS&quot;:&quot;1&quot;,&quot;rd_staff_count&quot;:&quot;1&quot;,&quot;OVCloud&quot;:&quot;1&quot;}</para>
        /// </summary>
        [NameInMap("FeedbackJson")]
        [Validation(Required=false)]
        public string FeedbackJson { get; set; }

        /// <summary>
        /// <para>The ID of the intelligence group.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12331</para>
        /// </summary>
        [NameInMap("GroupId")]
        [Validation(Required=false)]
        public long? GroupId { get; set; }

        /// <summary>
        /// <para>The ID of the associated opportunity.</para>
        /// 
        /// <b>Example:</b>
        /// <para>202610121123</para>
        /// </summary>
        [NameInMap("OpportunityId")]
        [Validation(Required=false)]
        public string OpportunityId { get; set; }

        /// <summary>
        /// <para>The name of the associated opportunity.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Cloud migration opportunity</para>
        /// </summary>
        [NameInMap("OpportunityName")]
        [Validation(Required=false)]
        public string OpportunityName { get; set; }

        /// <summary>
        /// <para>The target status. Valid values: 2: following up, 3: no intention, 4: intention.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("TargetStatus")]
        [Validation(Required=false)]
        public int? TargetStatus { get; set; }

    }

}
