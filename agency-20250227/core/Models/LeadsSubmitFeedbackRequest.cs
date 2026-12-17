// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Agency20250227.Models
{
    public class LeadsSubmitFeedbackRequest : TeaModel {
        /// <summary>
        /// <para>The feedback information. This parameter is required when NoIntentionReason is set to other.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Interested. The customer has placed an order</para>
        /// </summary>
        [NameInMap("FeedbackInfo")]
        [Validation(Required=false)]
        public string FeedbackInfo { get; set; }

        /// <summary>
        /// <para>The structured feedback JSON.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;wechatcontact&quot;:&quot;No&quot;,&quot;employee_count&quot;:&quot;1&quot;,&quot;OVMaaS&quot;:&quot;1&quot;,&quot;rd_staff_count&quot;:&quot;1&quot;,&quot;OVCloud&quot;:&quot;1&quot;}</para>
        /// </summary>
        [NameInMap("FeedbackJson")]
        [Validation(Required=false)]
        public string FeedbackJson { get; set; }

        /// <summary>
        /// <para>The lead ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12321</para>
        /// </summary>
        [NameInMap("LeadsId")]
        [Validation(Required=false)]
        public long? LeadsId { get; set; }

        /// <summary>
        /// <para>The target lead status. Valid values: 2: Following up. 3: No interest. 4: Interested.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("LeadsStatus")]
        [Validation(Required=false)]
        public int? LeadsStatus { get; set; }

        /// <summary>
        /// <para>The reason for no interest. This parameter is required when LeadsStatus is set to 3. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>refuse: The customer explicitly refuses contact.</description></item>
        /// <item><description>competitor: The customer already uses a competitor.</description></item>
        /// <item><description>closed: The customer&quot;s business is closed.</description></item>
        /// <item><description>unreachable: The customer cannot be reached.</description></item>
        /// <item><description>other: Other reasons.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>efuse</para>
        /// </summary>
        [NameInMap("NoIntentionReason")]
        [Validation(Required=false)]
        public string NoIntentionReason { get; set; }

    }

}
